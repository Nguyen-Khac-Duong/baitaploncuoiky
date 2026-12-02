using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace testtttt88.ViKDpays;

public interface IViKDpayAppService : IApplicationService
{
    Task<ViKDpayDto> GetMyWalletAsync();
    Task<ViKDpayDto> KichHoatViAsync(KichHoatViKDpayInputDto input);
    Task<ViKDpayDto> ThietLapPinAsync(ThietLapPinKDpayInputDto input);
    Task<ViKDpayDto> DoiPinAsync(DoiPinKDpayInputDto input);
    Task<ViKDpayDto> DatLaiPinBangMatKhauAsync(DatLaiPinBangMatKhauInputDto input);
    Task<KetQuaGuiOtpDto> GuiOtpRutTienAsync(decimal soTien);
    Task<ViKDpayDto> NapTienAsync(NapTienKDpayInputDto input);
    Task<ViKDpayDto> RutTienAsync(RutTienKDpayInputDto input);
    Task<List<GiaoDichKDpayDto>> GetLichSuGiaoDichAsync(string? loai = null);
}
