using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Content;
using Volo.Abp.Data;
using Volo.Abp.Users;
using Volo.Abp.Domain.Repositories;

namespace testtttt88.DonHangs;

public partial class DonHangAppService
{
    private static string ProofFolder => Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "KDProofs");

    private async Task SaveProofAsync(DonHang order, bool pickup, string? data)
    {
        if (string.IsNullOrWhiteSpace(data)) return;
        var (bytes, extension) = KdExpressManager.DecodeProof(data);
        var key = GuidGenerator.Create().ToString("N") + extension;
        Directory.CreateDirectory(ProofFolder);
        var path = Path.Combine(ProofFolder, key);
        if (CurrentUnitOfWork != null)
            CurrentUnitOfWork.Failed += (_, _) => File.Delete(path);
        await File.WriteAllBytesAsync(path, bytes);
        order.SetProperty(pickup ? "KdePickupProof" : "KdeDeliveryProof", key);
        order.SetProperty(pickup ? "KdePickupPhotographer" : "KdeDeliveryPhotographer", CurrentUser.GetId().ToString());
    }

    [Authorize]
    public async Task<IRemoteStreamContent> GetAnhKienAsync(Guid donHangId, bool layHang)
    {
        var order = await _donHangRepository.GetAsync(donHangId);
        var user = CurrentUser.GetId();
        if (!CurrentUser.IsInRole("admin") &&
            !await _cuaHangRepository.AnyAsync(x => x.Id == order.CuaHangId && x.ChuSoHuuId == user))
        {
            var actor = await _carrierRepo.FirstOrDefaultAsync(x => x.NguoiDungId == user && x.DangHoatDong);
            if (actor == null || order.Office() != (actor.VaiTro == NhanVienVanChuyen.RoleLead ? actor.Id : actor.LeadId)
                || order.Office() == null || (actor.VaiTro != NhanVienVanChuyen.RoleLead &&
                    (actor.VaiTro != NhanVienVanChuyen.RoleShipper || order.ShipperId != user ||
                     order.GetProperty<string>(layHang ? "KdePickupPhotographer" : "KdeDeliveryPhotographer") != user.ToString())))
                throw new UserFriendlyException("Không có quyền xem ảnh kiện hàng.");
        }
        var key = order.GetProperty<string>(layHang ? "KdePickupProof" : "KdeDeliveryProof");
        if (key == null || Path.GetFileName(key) != key || !Guid.TryParseExact(Path.GetFileNameWithoutExtension(key), "N", out _)
            || !File.Exists(Path.Combine(ProofFolder, key)))
            throw new UserFriendlyException("Không tìm thấy ảnh kiện hàng.");
        return new RemoteStreamContent(File.OpenRead(Path.Combine(ProofFolder, key)), key,
            key.EndsWith(".png", StringComparison.Ordinal) ? "image/png" : "image/jpeg");
    }
}
