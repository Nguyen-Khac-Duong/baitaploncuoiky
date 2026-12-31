using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace testtttt88.DonHangs;

public partial class DonHangAppService
{
    private async Task<NhanVienVanChuyen> OfficeAsync(bool requireLead = false)
    {
        var leads = await _carrierRepo.GetListAsync(x => x.DangHoatDong && x.VaiTro == NhanVienVanChuyen.RoleLead);
        if (leads.Count != 1 || (requireLead && leads[0].NguoiDungId != CurrentUser.GetId()))
            throw new UserFriendlyException("Cần một bưu cục trung tâm hoạt động và đúng quyền truy cập.");
        return leads[0];
    }

    [Authorize]
    public async Task<BangCuocDto> GetBangCuocAsync()
        => ObjectMapper.Map<BangCuoc, BangCuocDto>(BangCuoc.Read(await OfficeAsync(true)));

    [Authorize]
    public async Task<BangCuocDto> LuuBangCuocAsync(BangCuocDto input)
    {
        var lead = await OfficeAsync(true);
        var rates = ObjectMapper.Map<BangCuocDto, BangCuoc>(input);
        rates.Publish(lead, Clock.Now);
        await _carrierRepo.UpdateAsync(lead);
        return ObjectMapper.Map<BangCuoc, BangCuocDto>(rates);
    }

    [Authorize]
    public async Task<List<CuocKienDto>> BaoGiaAsync(BaoGiaInput input)
    {
        var rates = BangCuoc.Read(await OfficeAsync());
        var ids = input.ChiTiet.Select(i => i.SanPhamId).Distinct().ToList();
        var products = await _sanPhamRepository.GetListAsync(x => ids.Contains(x.Id));
        if (ids.Count != products.Count || input.ChiTiet.Any(x => x.SoLuong <= 0))
            throw new UserFriendlyException("Kiểm tra sản phẩm và số lượng.");
        var quantities = input.ChiTiet.GroupBy(i => i.SanPhamId).ToDictionary(g => g.Key, g => g.Sum(x => x.SoLuong));
        var result = new List<CuocKienDto>();
        foreach (var group in products.GroupBy(x => x.CuaHangId))
        {
            var shop = group.Key == Guid.Empty ? await _cuaHangRepository.FirstOrDefaultAsync()
                : await _cuaHangRepository.FindAsync(group.Key);
            if (shop == null) throw new UserFriendlyException("Không tìm thấy địa chỉ shop.");
            var quote = rates.Quote(shop.DiaChi, input.DiaChi, group.Select(x => (x, quantities[x.Id])), input.GiaoNhanh);
            var dto = ObjectMapper.Map<CuocKien, CuocKienDto>(quote);
            dto.CuaHangId = shop.Id;
            dto.TenShop = shop.Ten;
            dto.PhienBan = rates.PhienBan;
            result.Add(dto);
        }
        return result;
    }
}
