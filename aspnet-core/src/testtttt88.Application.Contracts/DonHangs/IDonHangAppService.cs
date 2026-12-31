using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using testtttt88.CuaHangs;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace testtttt88.DonHangs;

public interface IDonHangAppService : IApplicationService
{
    Task<List<DonHangDto>> GetListAsync();
    Task<PagedResultDto<DonHangDto>> GetPagedListAsync(GetDonHangListFilterDto input);
    Task<PagedResultDto<DonHangDto>> GetMyStoreOrdersAsync(GetDonHangListFilterDto input);
    Task<DonHangDto> GetAsync(Guid id);
    Task<List<DonHangDto>> GetByNguoiDungAsync(string? nguoiDungId = null, string? soDienThoai = null);
    Task<List<DonHangTongDto>> GetDonHangTongByNguoiDungAsync(string? nguoiDungId = null);
    Task<DonHangDto> CreateAsync(CreateDonHangDto input);
    Task<DonHangTongDto> TaoDonHangTongAsync(CreateDonHangDto input);
    Task<DonHangTongDto> XacNhanThanhToanVietQrAsync(Guid donHangTongId);
    Task<bool> HuyDonHangTongAsync(Guid donHangTongId);
    Task<DonHangDto> DoiTrangThaiAsync(Guid id, DoiTrangThaiDonHangDto input);
    Task<List<DonHangDto>> TaoVanDonHangLoatAsync(TaoVanDonHangLoatDto input);
    Task<List<DonHangDto>> TaoVanDonTuMaDonAsync(TaoVanDonTuMaDonDto input);
    Task<List<DonHangDto>> GetShipperOrdersAsync(string? donViVanChuyen = null);
    Task<Volo.Abp.Content.IRemoteStreamContent> GetAnhKienAsync(Guid donHangId, bool layHang);
    Task<DonHangDto> QuetLayHangAsync(QuetLayHangDto input);
    Task<BangCuocDto> GetBangCuocAsync();
    Task<BangCuocDto> LuuBangCuocAsync(BangCuocDto input);
    Task<List<CuocKienDto>> BaoGiaAsync(BaoGiaInput input);
    Task<List<ButToanDto>> GetSoVanChuyenAsync();
    Task<List<ButToanDto>> GetSoDoiSoatShopAsync();
    Task<List<ButToanDto>> GetBienNhanCodAsync(Guid donHangId);
    Task<Volo.Abp.Content.IRemoteStreamContent> GetExcelBangKeAsync(string phien);
    Task<List<DonHangDto>> GetBangKeAsync(string phien);
    Task<int> DieuPhoiAsync(DieuPhoiDto input);
    Task<int> NopTienCodAsync(NopTienCodDto input);
    Task<DonHangDto> XuLyWebhookVanChuyenAsync(WebhookVanChuyenDto input);
    Task<DonHangDto> HuyDonHangAsync(Guid id, HuyDonHangInputDto input);
    Task<DonHangDto> XacNhanDaNhanHangAsync(Guid id);
    Task<DonHangDto> YeuCauTraHangAsync(Guid id, YeuCauTraHangDto input);
    Task<DonHangDto> XuLyTraHangAsync(Guid id, XuLyTraHangDto input);
    Task<ThongKeDashboardDto> GetThongKeDashboardAsync();
    Task<ThongKeDashboardDto> GetThongKeMyStoreAsync();
    Task<List<NhatKyHoatDongShopDto>> GetNhatKyDonHangAsync(Guid donHangId);
    Task<int> GhiNhanXuatCsvAsync(GhiNhanXuatCsvDonHangDto input);
}
