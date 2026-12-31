import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ShipperAppComponent } from './shipper-app.component';
import { DuLieuService } from '../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../he-thong/dich-vu/xac-thuc.service';
import { DonHang, NguoiDung, NhanVienVanChuyen } from '../shared/mo-hinh/du-lieu.model';

describe('ShipperAppComponent', () => {
  let component: ShipperAppComponent;
  let fixture: ComponentFixture<ShipperAppComponent>;

  const mockOrders: DonHang[] = [
    {
      id: 'dh-1',
      maDon: 'DH001',
      tenKhachHang: 'Lê Văn C',
      soDienThoai: '0909888777',
      diaChi: 'Đà Nẵng',
      tongTien: 300000,
      trangThai: 'cho_lay_hang',
      ngayTao: '2026-12-01T08:00:00Z',
      chiTiet: []
    }
  ];

  const duLieuMock = {
    dieuPhoi: vi.fn(() => of(1)),
    getCarrierProfile: vi.fn(() => of<NhanVienVanChuyen | null>(null)),
    getShipperOrders: vi.fn(() => of(mockOrders)),
    quetLayHang: vi.fn(() => of(mockOrders[0])),
    uploadHinhAnh: vi.fn(() => of({ url: '/pod.jpg' })),
    xuLyWebhookVanChuyen: vi.fn(() => of(mockOrders[0])),
    nopTienCod: vi.fn(() => of(1))
  };

  const xacThucMock = {
    daDangNhap: vi.fn(() => true),
    isCarrierShipper: vi.fn(() => true),
    currentUser: signal<NguoiDung | null>(null),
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
      imports: [ShipperAppComponent],
      providers: [
        provideRouter([]),
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: XacThucService, useValue: xacThucMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ShipperAppComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo ShipperAppComponent và nạp danh sách đơn của shipper', () => {
    expect(component).toBeTruthy();
    expect(duLieuMock.getShipperOrders).toHaveBeenCalled();
    expect(component.donChoLay().length).toBe(1);
  });

  it('loại đơn trả trước, không lập phiếu trùng và tính đúng nợ còn lại', () => {
    const done: DonHang = { ...mockOrders[0], trangThai: 'hoan_thanh', daNopCod: false };
    component.danhSach.set([
      { ...done, phuongThucThanhToan: 'ChuyenKhoan' },
      { ...done, phuongThucThanhToan: 'KDpay' },
      { ...done, phuongThucThanhToan: 'COD', trangThai: 'yeu_cau_tra_hang', changVanChuyen: 'DELIVERED', phieuCod: 'P1', codDaNhan: 100000 },
      { ...done, phuongThucThanhToan: 'COD', daNopCod: true }
    ]);
    expect(component.tongCodChuaNop()).toBe(200000);
    expect(component.choLapPhieu()).toEqual([]);
  });

  it('nên tính tổng tiền thu hộ COD chưa nộp và nộp tiền COD về bưu cục cho CarrierShipper', () => {
    component.danhSach.set([
      {
        ...mockOrders[0],
        trangThai: 'hoan_thanh',
        daThanhToan: false,
        phuongThucThanhToan: 'COD',
        daNopCod: false
      }
    ]);
    duLieuMock.nopTienCod.mockReturnValueOnce(of(1));

    expect(component.tongCodChuaNop()).toBe(300000);
    component.nopTienCodVeBuuCuc(component.choLapPhieu()[0]);
    expect(duLieuMock.nopTienCod).toHaveBeenCalledWith({
      donHangIds: ['dh-1'],
      shipperId: undefined
    });

    component.dangXuat();
    expect(xacThucMock.dangXuat).toHaveBeenCalledWith(true);
    expect(component.danhSach()).toEqual([]);
  });
  it('tách trách nhiệm giữ kiện khỏi tiền COD đã thu và nộp riêng từng đơn', () => {
    const cash: DonHang = { ...mockOrders[0], trangThai: 'hoan_thanh', changVanChuyen: 'DELIVERED',
      phuongThucThanhToan: 'COD', tongTien: 5000000, daNopCod: false, trachNhiem: -5000000 };
    const other = { ...cash, id: 'other', tongTien: 100000, trachNhiem: -100000 };
    component.danhSach.set([cash, other, { ...mockOrders[0], id: 'held', trangThai: 'dang_giao',
      changVanChuyen: 'OUT', trachNhiem: -200000 }]);
    expect(component.trachNhiem()).toBe(-5300000);
    expect(component.tongCodChuaNop()).toBe(5100000);
    duLieuMock.nopTienCod.mockReturnValueOnce(of(1));
    component.nopTienCodVeBuuCuc(other);
    expect(duLieuMock.nopTienCod).toHaveBeenCalledWith(expect.objectContaining({ donHangIds: ['other'] }));
  });

  it('không mở giao thành công khi kiện chưa xuất, nhận đúng kiện hoàn', () => {
    const sheet = vi.spyOn(component, 'moSheetThanhCong');
    const order: DonHang = { ...mockOrders[0], maVanDon: 'K1', trangThai: 'dang_giao', changVanChuyen: 'WAREHOUSE' };
    component.danhSach.set([order]);
    component.cheDoQuet.set('delivery');
    component.maQuetThuCong.setValue('K1');
    component.xuLyMaQuetThuCong();
    expect(sheet).not.toHaveBeenCalled();
    const returned = { ...order, maVanDon: 'K2', changVanChuyen: 'RETURN_OUT_WAIT' };
    component.danhSach.set([returned]);
    component.cheDoQuet.set('handover');
    component.maQuetThuCong.setValue('k2');
    component.xuLyMaQuetThuCong();
    expect(duLieuMock.dieuPhoi).toHaveBeenCalledWith([returned], 'RETURN_OUT');
  });
  it('chỉ gửi lý do hợp lệ cho đúng kiện lấy thất bại', () => {
    duLieuMock.dieuPhoi.mockClear();
    component.baoLoiKien.set(mockOrders[0].id);
    component.lyDoLay.setValue('   ');
    component.baoLayThatBai(mockOrders[0]);
    expect(duLieuMock.dieuPhoi).not.toHaveBeenCalled();
    component.lyDoLay.setValue('Shop đóng cửa');
    component.baoLayThatBai(mockOrders[0]);
    expect(duLieuMock.dieuPhoi).toHaveBeenCalledWith([mockOrders[0]], 'PICKUP_FAILED', 0, 'Shop đóng cửa');
  });
  it('tách nhóm lấy khi hai shop trùng tên hoặc khác địa chỉ kho', () => {
    const row: DonHang = { ...mockOrders[0], tenCuaHang: 'Test', trangThai: 'cho_lay_hang', cuaHangId: 'a', diaChiShop: 'Kho 1' };
    component.danhSach.set([row, { ...row, id: 'b', cuaHangId: 'b' }, { ...row, id: 'c', diaChiShop: 'Kho 2' }]);
    expect(component.nhomShopLayHang().length).toBe(3);
  });
  it('lấy hai kiện đã chọn và để lại kiện thứ ba tại shop', () => {
    const orders: DonHang[] = ['K1','K2','K3'].map(id => ({...mockOrders[0], id, maVanDon: id}));
    duLieuMock.quetLayHang.mockClear();
    component.chonLay('K1');
    component.chonLay('K3');
    component.xacNhanLayTatCaShop({ tenShop: 'Test', diaChiShop: 'Kho', orders });
    expect(duLieuMock.quetLayHang).toHaveBeenCalledTimes(2);
    expect(duLieuMock.quetLayHang).not.toHaveBeenCalledWith(expect.objectContaining({maVanDon:'K2'}));
  });
  it('hiển thị riêng từng kiện và ba tab cho COD lấy', () => {
    component.profile.set({ id:'pickup', nguoiDungId:'driver', nhiemVu:'PICKUP', hoTen:'Nguyễn Khắc Dương',
      email:'', donViVanChuyen:'KDExpress', vaiTro:'CarrierShipper', dangHoatDong:true, creationTime:'' });
    const row = {...mockOrders[0], maDon:'DH2612310927294E79C8', maVanDon:'KDE261231ABE485',
      tenCuaHang:'Cửa hàng Hà Nội', diaChiShop:'24 đường Nguyễn Trãi, Thanh Xuân, Hà Nội'};
    component.danhSach.set([row, {...row, id:'other', maVanDon:'KDE261231337766'}]);
    component.tab.set('lay_hang');
    fixture.detectChanges();
    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelectorAll('.parcel')).toHaveLength(2);
    expect(el.querySelectorAll('.bottom-nav button')).toHaveLength(3);
    el.querySelector<HTMLButtonElement>('.mini-row button')!.click();
    fixture.detectChanges();
    expect(el.querySelectorAll('.parcel.selected')).toHaveLength(1);
  });
});
