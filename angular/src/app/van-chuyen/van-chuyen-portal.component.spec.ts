import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { NzMessageService } from 'ng-zorro-antd/message';
import { VanChuyenPortalComponent } from './van-chuyen-portal.component';
import { DuLieuService } from '../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../he-thong/dich-vu/xac-thuc.service';
import { DonHang, NhanVienVanChuyen } from '../shared/mo-hinh/du-lieu.model';

describe('VanChuyenPortalComponent', () => {
  let component: VanChuyenPortalComponent;
  let fixture: ComponentFixture<VanChuyenPortalComponent>;

  const mockOrders: DonHang[] = [
    {
      id: 'dh-1',
      maDon: 'DH002',
      tenKhachHang: 'Phạm Thị D',
      soDienThoai: '0911222333',
      diaChi: 'Cần Thơ',
      tongTien: 450000,
      trangThai: 'cho_lay_hang',
      ngayTao: '2026-12-01T09:00:00Z',
      chiTiet: []
    }
  ];

  const duLieuMock = {
    dieuPhoi: vi.fn(() => of(1)),
    dangKyLeadVanChuyen: vi.fn(() => of(null)),
    soVanChuyen: vi.fn(() => of([])),
    getCarrierProfile: vi.fn(() => of<NhanVienVanChuyen | null>(null)),
    getShipperOrders: vi.fn(() => of(mockOrders)),
    getMyShippers: vi.fn(() => of<NhanVienVanChuyen[]>([])),
    ganShipperChoDon: vi.fn(() => of(mockOrders[0])),
    taoShipper: vi.fn(() => of(null)),
    datLaiMatKhauShipper: vi.fn(() => of(void 0)),
    doiTrangThaiShipper: vi.fn(() => of<NhanVienVanChuyen | null>(null)),
    xoaShipper: vi.fn(() => of(void 0)),
    taoVanDonTuMaDon: vi.fn(() => of(mockOrders))
  };

  const xacThucMock = {
    daDangNhap: vi.fn(() => true),
    isCarrierLead: vi.fn(() => true),
    dangNhap: vi.fn(() => of(true)),
    dangXuat: vi.fn()
  };

  const messageMock = {
    success: vi.fn(),
    warning: vi.fn(),
    error: vi.fn()
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    await TestBed.configureTestingModule({
      imports: [VanChuyenPortalComponent],
      providers: [
        provideRouter([]),
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: XacThucService, useValue: xacThucMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(VanChuyenPortalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo VanChuyenPortalComponent và nạp danh sách vận đơn', () => {
    expect(component).toBeTruthy();
    expect(duLieuMock.getShipperOrders).toHaveBeenCalled();
    expect(duLieuMock.getMyShippers).toHaveBeenCalled();
    expect(component.danhSach().length).toBe(1);
    expect(component.dangTai()).toBe(false);
  });

  it('nên cho phép Trưởng Bưu Cục (CarrierLead) gán Shipper, khóa Shipper và đăng xuất tại chỗ', () => {
    const shipper: NhanVienVanChuyen = {
      id: 'nv-sp-1',
      nguoiDungId: 'u-sp-1',
      hoTen: 'Nguyễn Shipper',
      email: 'shipper1@jt.vn',
      donViVanChuyen: 'J&T Express',
      vaiTro: 'CarrierShipper',
      dangHoatDong: true,
      creationTime: '2026-12-01T09:00:00Z'
    };
    duLieuMock.ganShipperChoDon.mockReturnValueOnce(
      of({ ...mockOrders[0], shipperId: 'u-sp-1', tenShipper: 'Nguyễn Shipper' })
    );
    duLieuMock.doiTrangThaiShipper.mockReturnValueOnce(
      of({ ...shipper, dangHoatDong: false })
    );

    component.danhSachShipper.set([shipper]);
    component.ganShipper(mockOrders[0], 'nv-sp-1');
    expect(duLieuMock.ganShipperChoDon).toHaveBeenCalledWith({
      donHangId: 'dh-1',
      shipperNhanVienId: 'nv-sp-1'
    });
    expect(component.danhSach()[0].tenShipper).toBe('Nguyễn Shipper');

    component.doiTrangThaiShipper(shipper);
    expect(duLieuMock.doiTrangThaiShipper).toHaveBeenCalledWith('nv-sp-1');
    expect(component.danhSachShipper()[0].dangHoatDong).toBe(false);

    component.dangXuat();
    expect(xacThucMock.dangXuat).toHaveBeenCalledWith(true);
    expect(component.danhSach()).toEqual([]);
  });
  it('tách kho hoàn khi nhập bằng mã và từ chối kiện đã nhập', () => {
    const row: DonHang = { ...mockOrders[0], maVanDon: 'K1', changVanChuyen: 'RETURN_IN_WAIT' };
    const move = vi.spyOn(component, 'dieuPhoi').mockImplementation(() => undefined);
    component.danhSach.set([row]);
    component.maNhap.setValue(' k1 ');
    component.quetNhapKho();
    expect(move).toHaveBeenCalledWith(row, 'RETURN_IN');
    component.danhSach.set([{ ...row, changVanChuyen: 'RETURN_STOCK' }]);
    component.maNhap.setValue('K1');
    component.quetNhapKho();
    expect(move).toHaveBeenCalledTimes(1);
  });
  it('lọc tuổi tồn theo lần nhập kho, không tính thời gian đơn đi giao', () => {
    const row: DonHang = { ...mockOrders[0], changVanChuyen: 'WAREHOUSE',
      nhapKhoLuc: new Date(Date.now() - 25 * 3600000).toISOString() };
    component.danhSach.set([row, { ...row, id: 'out', changVanChuyen: 'OUT' },
      { ...row, id: 'held', ngoaiLeKho: 'Đang xác minh' }]);
    component.locKho.set('WAREHOUSE');
    component.tuoiKho.set(24);
    expect(component.danhSachLoc()).toEqual([row]);
    component.tuoiKho.set(48);
    expect(component.danhSachLoc()).toEqual([]);
    component.tuoiKho.set(12);
    component.locKho.set('HOLD');
    expect(component.danhSachLoc().map(x => x.id)).toEqual(['held']);
  });
  it('kiểm kê giữ kiện chờ xuất trong kho, loại kiện chờ nhập và phát hiện trùng', () => {
    component.danhSach.set(['OUT_WAIT','RETURN_OUT_WAIT','WAREHOUSE','RETURN_STOCK','IN_WAIT','OUT']
      .map((changVanChuyen, i) => ({ ...mockOrders[0], changVanChuyen, maVanDon: 'K' + i })));
    component.maKiemKe.setValue('k0 K1 K1,K2 K4');
    expect(component.kiemKe()).toEqual({ expected: 4, counted: 4, duplicate: ['K1'], missing: ['K3'], extra: ['K4'] });
  });
  it('giữ lại các mã chưa được cấp khi nhập lô hỗn hợp', () => {
    const row = { maDon: 'DH002', tenKhachHang: '', soDienThoai: '', diaChi: '', cod: '100' };
    component.csvRows.set([row, { ...row, maDon: 'DH003' }]);
    component.taoVanDonTuCsv();
    expect(component.csvRows().map(r => r.maDon)).toEqual(['DH003']);
  });
  it('tách COD giữ hộ, cước dự kiến và cước đã chốt sau hoàn', () => {
    const d: DonHang = { ...mockOrders[0], trangThai: 'hoan_thanh', phieuCod: 'P1', maVanDon: 'KDE11',
      thucNhanCuaShop: 400000, tienHoaHongSan: 20000, phiVanChuyen: 30000, taiTroExpress: 5000 };
    component.danhSach.set([d]);
    const line = { id:'1', creationTime:'', donHangId:d.id, maDon:d.maDon, loai:'DELIVERED', chungTu:'P1',
      noShipper:450000, quyCod:0, traTruoc:0, tienShop:0, hoaHong:0, taiTro:0, cuoc:0 };
    component.so.set([line, {...line, id:'2', loai:'SUBMIT', noShipper:0}]);
    expect(component.tong()).toMatchObject({no:450000, quy:0, duKien:25000, traSan:0, sanTra:0, rong:0});
    expect(component.choKiem()).toHaveLength(1);
    component.danhSach.set([{...d, daNopCod:true, daQuyetToan:true}]);
    component.so.update(rows => [...rows,
      {...line, id:'3', loai:'RECEIVE', noShipper:-450000, quyCod:450000},
      {...line, id:'4', loai:'PAY', noShipper:0, quyCod:-450000, cuoc:25000},
      {...line, id:'5', loai:'REFUND', noShipper:0, cuoc:-25000},
      {...line, id:'6', loai:'RETURN_FEE', noShipper:0, cuoc:15000},
      {...line, id:'7', loai:'LOSS', noShipper:0, tienShop:10000},
      {...line, id:'8', loai:'LOSS_RECEIVE', noShipper:0, thuBoiThuong:3000}]);
    expect(component.tong()).toMatchObject({no:0, quy:0, daNhan:450000, duKien:0, traSan:0, cuoc:0, hoan:15000, rong:8000});
    expect(component.choKiem()).toHaveLength(0);
    component.timSo.setValue('kde11');
    expect(component.lichSu()).toHaveLength(8);
    component.timSo.setValue('không tồn tại');
    expect(component.lichSu()).toHaveLength(0);
  });
  it('đề xuất đúng phần COD còn thiếu và loại phiếu đã nhận đủ sau khi tải lại', () => {
    const d: DonHang = { ...mockOrders[0], maVanDon:'KDE1', phieuCod:'P1', tongTien:5830000, codDaNhan:60000, trangThai:'hoan_thanh' };
    component.danhSach.set([d]);
    component.moKiemDem(d);
    expect(component.nhanTien.value).toBe(5770000);
    expect(component.choKiem()).toHaveLength(1);
    duLieuMock.getShipperOrders.mockReturnValueOnce(of([{...d, daNopCod:true, codDaNhan:5830000}]));
    component.dieuPhoi(d, 'RECEIVE', component.nhanTien.value);
    expect(component.choKiem()).toHaveLength(0);
    expect(component.phieu()).toBeNull();
  });
  it('tách tiền phải chuyển sàn và cước sàn phải trả khi freeship', () => {
    const d: DonHang = {...mockOrders[0], trangThai:'hoan_thanh', changVanChuyen:'DELIVERED',
      phuongThucThanhToan:'COD', tongTien:1000000, phiVanChuyen:30000, daNopCod:true};
    component.danhSach.set([d, {...d, id:'paid', phuongThucThanhToan:'ChuyenKhoan', daThanhToan:true},
      {...d, id:'cleared', daChotVanChuyen:true}, {...d, id:'pending', daNopCod:false}]);
    expect(component.tong()).toMatchObject({traSan:970000, sanTra:30000, duKien:90000});
    expect(component.choChot()).toHaveLength(2);
  });
});
