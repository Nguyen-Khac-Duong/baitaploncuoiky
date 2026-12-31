using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;
using testtttt88.DonHangs;
using testtttt88.SanPhams;

namespace testtttt88;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
public partial class SanPhamToDtoMapper : MapperBase<SanPham, SanPhamDto>
{
    [MapProperty(nameof(SanPham.CreationTime), nameof(SanPhamDto.NgayTao))]
    public override partial SanPhamDto Map(SanPham source);

    [MapProperty(nameof(SanPham.CreationTime), nameof(SanPhamDto.NgayTao))]
    public override partial void Map(SanPham source, SanPhamDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
public partial class DonHangToDtoMapper : MapperBase<DonHang, DonHangDto>
{
    [MapProperty(nameof(DonHang.CreationTime), nameof(DonHangDto.NgayTao))]
    public override partial DonHangDto Map(DonHang source);

    [MapProperty(nameof(DonHang.CreationTime), nameof(DonHangDto.NgayTao))]
    public override partial void Map(DonHang source, DonHangDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
public partial class ChiTietDonHangToDtoMapper : MapperBase<ChiTietDonHang, ChiTietDonHangDto>
{
    public override partial ChiTietDonHangDto Map(ChiTietDonHang source);
    public override partial void Map(ChiTietDonHang source, ChiTietDonHangDto destination);
}



[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
public partial class BangCuocToBangCuocDtoMapper : MapperBase<BangCuoc, BangCuocDto>
{
    public override partial BangCuocDto Map(BangCuoc source);
    public override partial void Map(BangCuoc source, BangCuocDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
public partial class BangCuocDtoToBangCuocMapper : MapperBase<BangCuocDto, BangCuoc>
{
    public override partial BangCuoc Map(BangCuocDto source);
    public override partial void Map(BangCuocDto source, BangCuoc destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
public partial class CuocKienToCuocKienDtoMapper : MapperBase<CuocKien, CuocKienDto>
{
    public override partial CuocKienDto Map(CuocKien source);
    public override partial void Map(CuocKien source, CuocKienDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
public partial class ButToanMapper : MapperBase<ButToanVanChuyen, ButToanDto>
{
    public override partial ButToanDto Map(ButToanVanChuyen source);
    public override partial void Map(ButToanVanChuyen source, ButToanDto destination);
}

