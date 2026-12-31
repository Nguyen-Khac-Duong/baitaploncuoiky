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
using testtttt88.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Uow;

namespace testtttt88;

internal sealed class LocalAdminPasswordService(
    IWebHostEnvironment environment,
    IServiceScopeFactory scopes,
    ILogger<LocalAdminPasswordService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var path = Path.GetFullPath(Path.Combine(environment.ContentRootPath, "../../../admin.local.txt"));
        DateTime? processed = null;
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(2));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                if (!File.Exists(path))
                {
                    processed = null;
                    continue;
                }

                var modified = File.GetLastWriteTimeUtc(path);
                if (modified == processed || DateTime.UtcNow - modified < TimeSpan.FromMilliseconds(500))
                    continue;

                var lines = await File.ReadAllLinesAsync(path, stoppingToken);
                if (modified != File.GetLastWriteTimeUtc(path))
                    continue;

                const string prefix = "Mật khẩu: ";
                var entries = lines.Where(line => line.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
                if (entries.Length != 1 || string.IsNullOrWhiteSpace(entries[0][prefix.Length..]))
                    logger.LogWarning("admin.local.txt cần đúng một dòng Mật khẩu: <giá trị>");
                else
                    await ApplyAsync(entries[0][prefix.Length..]);

                processed = modified;
            }
            catch (IOException)
            {
                // An editor may temporarily lock or replace the file during a save.
            }
            catch (Exception error) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning("Không thể đồng bộ admin.local.txt ({ErrorType})", error.GetType().Name);
                await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
            }
        }
    }

    private async Task ApplyAsync(string password)
    {
        using var scope = scopes.CreateScope();
        var services = scope.ServiceProvider;
        using var unit = services.GetRequiredService<IUnitOfWorkManager>().Begin(isTransactional: true);
        var db = await services.GetRequiredService<IDbContextProvider<testtttt88DbContext>>().GetDbContextAsync();
        var connection = new SqlConnectionStringBuilder(db.Database.GetConnectionString());
        if (!string.Equals(connection.DataSource, @".\SQLEXPRESS", StringComparison.OrdinalIgnoreCase)
            || connection.InitialCatalog != "testtttt88")
        {
            logger.LogWarning("Bỏ qua admin.local.txt vì không dùng SQL Express local của dự án.");
            return;
        }

        var manager = services.GetRequiredService<IdentityUserManager>();
        var admin = await manager.FindByNameAsync("admin");
        if (admin == null || admin.TenantId != null || !await manager.IsInRoleAsync(admin, "admin"))
        {
            logger.LogWarning("Không tìm thấy quản trị viên sàn admin.");
            return;
        }

        if (!await manager.CheckPasswordAsync(admin, password))
        {
            // Only this private scope may use a local numeric PIN like the existing 111111.
            if (password.Length is >= 6 and <= 32 && password.All(char.IsAsciiDigit))
            {
                var standard = manager.PasswordValidators.FirstOrDefault(v =>
                    v.GetType() == typeof(Microsoft.AspNetCore.Identity.PasswordValidator<IdentityUser>));
                if (standard != null)
                    manager.PasswordValidators.Remove(standard);
            }
            var token = await manager.GeneratePasswordResetTokenAsync(admin);
            var result = await manager.ResetPasswordAsync(admin, token, password);
            if (!result.Succeeded)
            {
                logger.LogWarning("Mật khẩu admin không đổi: {Reasons}",
                    string.Join(", ", result.Errors.Select(e => e.Code)));
                return;
            }
            if (!(await manager.ResetAccessFailedCountAsync(admin)).Succeeded)
                throw new InvalidOperationException("Không thể đặt lại bộ đếm đăng nhập.");
        }

        await unit.CompleteAsync();
        logger.LogInformation("Đã đồng bộ admin.local.txt với tài khoản admin local.");
    }
}
