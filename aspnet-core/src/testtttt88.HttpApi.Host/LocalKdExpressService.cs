using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using testtttt88.DonHangs;
using testtttt88.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Uow;

namespace testtttt88;

internal sealed class LocalKdExpressService(IWebHostEnvironment env, IServiceScopeFactory scopes,
    ILogger<LocalKdExpressService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var file = Path.GetFullPath(Path.Combine(env.ContentRootPath, "../../../kdexpress.local.txt"));
        DateTime? applied = null;
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(3));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            if (!File.Exists(file)) continue;
            var stamp = File.GetLastWriteTimeUtc(file);
            if (stamp == applied || DateTime.UtcNow - stamp < TimeSpan.FromMilliseconds(500)) continue;
            try
            {
                var rows = await File.ReadAllLinesAsync(file, stoppingToken);
                if (File.GetLastWriteTimeUtc(file) != stamp) continue;
                var logins = rows.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Split('=', 2))
                    .ToDictionary(x => x[0].Trim(), x => x[1].Trim());
                var names = new[] { "buucuc", "codlay", "codgiao" };
                if (logins.Count != 3 || names.Any(n => !logins.TryGetValue(n, out var value) || value.Length is < 6 or > 64))
                    throw new InvalidOperationException("Cần ba tài khoản KDExpress.");
                using var scope = scopes.CreateScope();
                var services = scope.ServiceProvider;
                using var unit = services.GetRequiredService<IUnitOfWorkManager>().Begin(isTransactional: true);
                var db = await services.GetRequiredService<IDbContextProvider<testtttt88DbContext>>().GetDbContextAsync();
                var connection = new SqlConnectionStringBuilder(db.Database.GetConnectionString());
                if (!env.IsDevelopment() || !string.Equals(connection.DataSource, @".\SQLEXPRESS", StringComparison.OrdinalIgnoreCase)
                    || connection.InitialCatalog != "testtttt88") return;
                var repo = services.GetRequiredService<IRepository<NhanVienVanChuyen, Guid>>();
                var profiles = await repo.GetListAsync();
                if (profiles.Count(x => x.VaiTro == NhanVienVanChuyen.RoleLead) > 1)
                    throw new InvalidOperationException("Có nhiều bưu cục.");
                var users = services.GetRequiredService<IdentityUserManager>();
                var roles = services.GetRequiredService<IdentityRoleManager>();
                var standard = users.PasswordValidators.FirstOrDefault(v =>
                    v.GetType() == typeof(Microsoft.AspNetCore.Identity.PasswordValidator<IdentityUser>));
                if (standard != null) users.PasswordValidators.Remove(standard);
                static void Check(Microsoft.AspNetCore.Identity.IdentityResult result)
                {
                    if (!result.Succeeded) throw new InvalidOperationException(string.Join(", ", result.Errors.Select(x => x.Code)));
                }
                async Task<NhanVienVanChuyen> Sync(string login, string label, string duty, Guid? office, NhanVienVanChuyen? profile)
                {
                    var role = office == null ? NhanVienVanChuyen.RoleLead : NhanVienVanChuyen.RoleShipper;
                    var taken = await users.FindByNameAsync(login);
                    if (taken != null && taken.Id != profile?.NguoiDungId) throw new InvalidOperationException("Trùng tài khoản.");
                    if (!await roles.RoleExistsAsync(role)) Check(await roles.CreateAsync(new IdentityRole(Guid.NewGuid(), role)));
                    IdentityUser user;
                    if (profile == null)
                    {
                        var email = login + "@kdexpress.test";
                        user = new IdentityUser(Guid.NewGuid(), login, email) { Name = label };
                        Check(await users.CreateAsync(user, logins[login]));
                        Check(await users.AddToRoleAsync(user, role));
                        profile = new NhanVienVanChuyen(Guid.NewGuid(), user.Id, label, email, "KDExpress", role, office);
                        profile.SetProperty("KdeDuty", duty);
                        await repo.InsertAsync(profile);
                    }
                    else
                    {
                        user = await users.GetByIdAsync(profile.NguoiDungId);
                        if (user.TenantId != null || !await users.IsInRoleAsync(user, role) ||
                            await users.IsInRoleAsync(user, "admin") || profile.LeadId != office || profile.VaiTro != role)
                            throw new InvalidOperationException("Sai vai trò.");
                        if (user.UserName != login) Check(await users.SetUserNameAsync(user, login));
                        if (!await users.CheckPasswordAsync(user, logins[login]))
                        {
                            var token = await users.GeneratePasswordResetTokenAsync(user);
                            Check(await users.ResetPasswordAsync(user, token, logins[login]));
                            Check(await users.ResetAccessFailedCountAsync(user));
                        }
                        if (profile.Duty() != duty || profile.MatKhauMaHoa != null)
                        {
                            profile.SetProperty("KdeDuty", duty);
                            profile.MatKhauMaHoa = null;
                            await repo.UpdateAsync(profile);
                        }
                    }
                    return profile;
                }
                var existing = profiles.SingleOrDefault(x => x.VaiTro == NhanVienVanChuyen.RoleLead);
                var drivers = profiles.Where(x => x.LeadId == existing?.Id && x.VaiTro == NhanVienVanChuyen.RoleShipper).ToList();
                var pickup = drivers.SingleOrDefault(x => x.Duty() == KdExpressManager.PickupDuty);
                var delivery = drivers.SingleOrDefault(x => x != pickup);
                var lead = await Sync("buucuc", "Bưu cục KDExpress", "OFFICE", null, existing);
                await Sync("codgiao", "COD giao", KdExpressManager.DeliveryDuty, lead.Id, delivery);
                await Sync("codlay", "COD lấy", KdExpressManager.PickupDuty, lead.Id, pickup);
                await unit.CompleteAsync();
                applied = stamp;
                logger.LogInformation("Đã đồng bộ ba tài khoản KDExpress local.");
            }
            catch (IOException) { }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning("Chưa đồng bộ KDExpress local ({Error}). Kiểm tra tài khoản và cấu hình.", ex.GetType().Name);
            }
        }
    }
}
