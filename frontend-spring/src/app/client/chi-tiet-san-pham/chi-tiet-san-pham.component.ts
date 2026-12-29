import { Component, DestroyRef, OnInit, inject, signal, computed } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { filter, map, switchMap } from 'rxjs';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { ThongBaoService } from '../../he-thong/dich-vu/thong-bao.service';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { SanPham, CuaHang, DanhGiaSanPham, ThongKeDanhGia, VoucherItem } from '../../shared/mo-hinh/du-lieu.model';

@Component({
  selector: 'app-chi-tiet-san-pham',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './chi-tiet-san-pham.component.html',
  styleUrl: './chi-tiet-san-pham.component.scss'
})
export class ChiTietSanPhamComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  readonly duLieuService = inject(DuLieuService);
  private readonly thongBaoService = inject(ThongBaoService);
  private readonly xacThucService = inject(XacThucService);

  readonly dangTai = signal<boolean>(true);
  readonly sanPham = signal<SanPham | null>(null);
  readonly cuaHang = signal<CuaHang | null>(null);
  readonly sanPhamLienQuan = signal<SanPham[]>([]);
  readonly soLuongMua = signal<number>(1);
  readonly tabHienTai = signal<'mota' | 'baohanh' | 'danhgia'>('mota');

  // Voucher khuyến mãi
  readonly danhSachVoucherHienThi = signal<VoucherItem[]>([]);

  // Đánh giá sản phẩm
  readonly danhSachDanhGia = signal<DanhGiaSanPham[]>([]);
  readonly thongKeDanhGia = signal<ThongKeDanhGia | null>(null);
  readonly locSoSao = signal<number | 'all' | 'anh'>('all');

  readonly danhGiaHienThi = computed(() => {
    const list = this.danhSachDanhGia();
    const loc = this.locSoSao();
    if (loc === 'all') return list;
    if (loc === 'anh') return list.filter(x => !!x.hinhAnh);
    return list.filter(x => x.soSao === loc);
  });

  // Kiểm tra quyền sở hữu gian hàng: Chặn người bán tự mua sản phẩm của chính mình
  readonly laSanPhamCuaToi = computed(() => {
    const sp = this.sanPham();
    return this.duLieuService.laSanPhamCuaShopToi(sp);
  });

  ngOnInit(): void {
    this.route.paramMap
      .pipe(
        map(params => params.get('id')),
        filter((id): id is string => !!id),
        switchMap(id => {
          this.dangTai.set(true);
          this.soLuongMua.set(1);
          return this.duLieuService.getSanPhamById(id);
        }),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: (sp) => {
          this.sanPham.set(sp);
          this.dangTai.set(false);
          this.khoiTaoChiTietSauKhiTai(sp);
        },
        error: () => {
          this.dangTai.set(false);
          this.thongBaoService.thatBai('Không tìm thấy sản phẩm hoặc sản phẩm đã ngừng kinh doanh.', 'Lỗi tải dữ liệu');
          this.router.navigate(['/cua-hang']);
        }
      });
  }

  taiChiTietSanPham(id: string): void {
    this.dangTai.set(true);
    this.soLuongMua.set(1);

    this.duLieuService.getSanPhamById(id).subscribe({
      next: (sp) => {
        this.sanPham.set(sp);
        this.dangTai.set(false);
        this.khoiTaoChiTietSauKhiTai(sp);
      },
      error: () => {
        this.dangTai.set(false);
        this.thongBaoService.thatBai('Không thể tải thông tin sản phẩm!', 'Lỗi');
      }
    });
  }

  private khoiTaoChiTietSauKhiTai(sp: SanPham): void {
    // Tải thông tin gian hàng
    if (sp.cuaHangSlug) {
      this.taiThongTinShopTheoSlug(sp.cuaHangSlug);
    } else if (sp.cuaHangId) {
      this.taiThongTinShopTheoId(sp.cuaHangId);
    }

    // Tải đánh giá sản phẩm thực tế
    this.taiDanhGia(sp.id);

    // Tải voucher khả dụng của Shop và Sàn
    if (sp.cuaHangId) {
      this.duLieuService.getDanhSachVoucherShop(sp.cuaHangId).subscribe({
        next: (shopVouchers) => {
          this.duLieuService.getDanhSachVoucherSan().subscribe({
            next: (sanVouchers) => {
              const combined = [...(shopVouchers || []), ...(sanVouchers || [])];
              this.danhSachVoucherHienThi.set(combined);
            },
            error: () => this.danhSachVoucherHienThi.set(shopVouchers || [])
          });
        },
        error: () => {
          this.duLieuService.getDanhSachVoucherSan().subscribe({
            next: (sanVouchers) => this.danhSachVoucherHienThi.set(sanVouchers || [])
          });
        }
      });
    }

    // Tải danh sách sản phẩm liên quan (cùng danh mục)
    this.duLieuService.getDanhSachSanPham().subscribe({
      next: (allProds) => {
        const related = allProds
          .filter(item => item.id !== sp.id && (item.danhMuc === sp.danhMuc || item.cuaHangId === sp.cuaHangId))
          .slice(0, 4);
        this.sanPhamLienQuan.set(related);
      }
    });
  }

  private taiThongTinShopTheoSlug(slug: string): void {
    this.duLieuService.getCuaHangBySlug(slug).subscribe({
      next: (shop) => this.cuaHang.set(shop),
      error: () => console.warn('Không thể tải thông tin gian hàng theo slug:', slug)
    });
  }

  private taiThongTinShopTheoId(id: string): void {
    this.duLieuService.getCuaHangById(id).subscribe({
      next: (shop) => this.cuaHang.set(shop),
      error: () => console.warn('Không thể tải thông tin gian hàng theo id:', id)
    });
  }

  taiDanhGia(spId: string): void {
    this.duLieuService.getDanhGiaTheoSanPham(spId).subscribe({
      next: (list) => this.danhSachDanhGia.set(list),
      error: (e) => console.warn('Lỗi tải đánh giá sản phẩm:', e)
    });

    this.duLieuService.getThongKeDanhGiaTheoSanPham(spId).subscribe({
      next: (tk) => this.thongKeDanhGia.set(tk),
      error: (e) => console.warn('Lỗi tải thống kê đánh giá:', e)
    });
  }

  tangSoLuong(): void {
    const sp = this.sanPham();
    if (sp && this.soLuongMua() < sp.soLuongTon) {
      this.soLuongMua.update(n => n + 1);
    }
  }

  giamSoLuong(): void {
    if (this.soLuongMua() > 1) {
      this.soLuongMua.update(n => n - 1);
    }
  }

  themVaoGio(): void {
    const sp = this.sanPham();
    if (!sp) return;

    if (this.laSanPhamCuaToi()) {
      this.thongBaoService.canhBao(
        'Bạn là chủ gian hàng này, không thể tự mua sản phẩm của chính mình!',
        'Không thể mua hàng'
      );
      return;
    }

    if (this.xacThucService.laAdmin()) {
      this.thongBaoService.canhBao(
        'Tài khoản Quản Trị Viên Sàn (Admin) không tham gia mua hàng! Vui lòng dùng tài khoản Người Mua.',
        'Chế độ Admin'
      );
      return;
    }

    const thanhCong = this.duLieuService.themVaoGioHang(sp, this.soLuongMua());
    if (thanhCong) {
      this.thongBaoService.thanhCong(`Đã thêm ${this.soLuongMua()} x "${sp.ten}" vào giỏ hàng!`, 'Giỏ hàng');
    } else {
      this.thongBaoService.canhBao('Số lượng vượt quá tồn kho khả dụng!', 'Kho hàng');
    }
  }

  muaNgay(): void {
    const sp = this.sanPham();
    if (!sp) return;

    if (this.laSanPhamCuaToi()) {
      this.thongBaoService.canhBao(
        'Bạn là chủ gian hàng này, không thể tự mua sản phẩm của chính mình!',
        'Không thể mua hàng'
      );
      return;
    }

    if (this.xacThucService.laAdmin()) {
      this.thongBaoService.canhBao(
        'Tài khoản Quản Trị Viên Sàn (Admin) không tham gia mua hàng! Vui lòng dùng tài khoản Người Mua.',
        'Chế độ Admin'
      );
      return;
    }

    const thanhCong = this.duLieuService.themVaoGioHang(sp, this.soLuongMua());
    if (thanhCong) {
      this.router.navigate(['/gio-hang']);
    } else {
      this.thongBaoService.canhBao('Số lượng vượt quá tồn kho khả dụng!', 'Kho hàng');
    }
  }

  diDenShop(): void {
    const sp = this.sanPham();
    const shop = this.cuaHang();
    const slug = sp?.cuaHangSlug || shop?.slug;

    if (slug) {
      this.router.navigate(['/shop', slug]);
    } else if (sp?.cuaHangId) {
      this.duLieuService.getCuaHangById(sp.cuaHangId).subscribe({
        next: (res) => {
          if (res?.slug) {
            this.router.navigate(['/shop', res.slug]);
          }
        }
      });
    }
  }

  saoChepMaVoucher(ma: string, tieuDe: string): void {
    if (typeof navigator !== 'undefined' && navigator.clipboard) {
      navigator.clipboard.writeText(ma).then(() => {
        this.thongBaoService.thanhCong(`Đã sao chép mã '${ma}' (${tieuDe})! Áp dụng tại Giỏ hàng để nhận ưu đãi.`, 'Sao chép Voucher');
      }).catch(() => {
        this.thongBaoService.thongTin(`Mã voucher: ${ma}`, 'Voucher');
      });
    } else {
      this.thongBaoService.thongTin(`Mã voucher: ${ma}`, 'Voucher');
    }
  }

  formatTien(gia: number): string {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(gia);
  }
}

