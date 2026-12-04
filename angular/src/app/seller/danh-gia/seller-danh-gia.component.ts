import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzGridModule } from 'ng-zorro-antd/grid';
import { NzStatisticModule } from 'ng-zorro-antd/statistic';

import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { SellerStateService } from '../services/seller-state.service';
import { DanhGiaSanPham } from '../../shared/mo-hinh/du-lieu.model';
import { trichXuatThongBaoLoi } from '../../he-thong/tien-ich/loi-api.helper';

@Component({
  selector: 'app-seller-danh-gia',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzTableModule,
    NzTagModule,
    NzButtonModule,
    NzModalModule,
    NzInputModule,
    NzIconModule,
    NzCardModule,
    NzGridModule,
    NzStatisticModule
  ],
  templateUrl: './seller-danh-gia.component.html',
  styleUrl: './seller-danh-gia.component.scss'
})
export class SellerDanhGiaComponent implements OnInit {
  private readonly duLieuService = inject(DuLieuService);
  private readonly message = inject(NzMessageService);
  readonly sellerState = inject(SellerStateService);

  readonly danhSach = signal<DanhGiaSanPham[]>([]);
  readonly dangTai = signal<boolean>(true);
  readonly locTab = signal<'all' | 'chua_tl' | 'hoan_tra' | 'tieu_cuc'>('all');

  hienModalPhanHoi: boolean = false;
  dangLuuPhanHoi: boolean = false;
  danhGiaDangChon: DanhGiaSanPham | null = null;
  noiDungPhanHoi: string = '';

  readonly diemTrungBinh = computed(() => {
    const list = this.danhSach();
    if (!list.length) return 5.0;
    return Math.round((list.reduce((acc, x) => acc + x.soSao, 0) / list.length) * 10) / 10;
  });

  readonly soChuaPhanHoi = computed(() => {
    return this.danhSach().filter(x => !x.phanHoiShop).length;
  });

  readonly soDonHoanTra = computed(() => {
    return this.danhSach().filter(x => x.donHangCoHoanTra).length;
  });

  readonly soTieuCuc = computed(() => {
    return this.danhSach().filter(x => x.soSao <= 2).length;
  });

  readonly danhSachHienThi = computed(() => {
    const tab = this.locTab();
    const list = this.danhSach();
    switch (tab) {
      case 'chua_tl': return list.filter(x => !x.phanHoiShop);
      case 'hoan_tra': return list.filter(x => x.donHangCoHoanTra);
      case 'tieu_cuc': return list.filter(x => x.soSao <= 2);
      default: return list;
    }
  });

  ngOnInit(): void {
    this.taiDanhSach();
  }

  taiDanhSach(): void {
    this.dangTai.set(true);
    this.duLieuService.getDanhGiaTheoShop().subscribe({
      next: (data) => {
        this.danhSach.set(data);
        this.dangTai.set(false);
      },
      error: (e) => {
        this.dangTai.set(false);
        this.message.error(trichXuatThongBaoLoi(e, 'Lỗi nạp danh sách đánh giá của shop!'));
      }
    });
  }

  moModalPhanHoi(dg: DanhGiaSanPham): void {
    this.danhGiaDangChon = dg;
    this.noiDungPhanHoi = dg.phanHoiShop || '';
    this.hienModalPhanHoi = true;
  }

  dungMau(loai: number): void {
    if (loai === 1) {
      this.noiDungPhanHoi = 'Dạ Shop chân thành cảm ơn bạn đã tin tưởng và đánh giá 5 sao cho sản phẩm! Chúc bạn luôn có những trải nghiệm tuyệt vời cùng Shop ạ ❤️';
    } else if (loai === 2) {
      this.noiDungPhanHoi = 'Dạ Shop thành thật xin lỗi bạn vì sự cố xảy ra với đơn hàng này. Shop đã tiếp nhận ý kiến đóng góp và luôn sẵn sàng hỗ trợ bạn đổi trả/bảo hành chu đáo nhất ạ!';
    } else if (loai === 3) {
      this.noiDungPhanHoi = 'Dạ Shop cảm ơn phản hồi của bạn. Nếu bạn cần hỗ trợ thêm về hướng dẫn sử dụng hay bảo hành sản phẩm, bạn đừng ngần ngại nhắn tin cho Shop ngay nhé!';
    }
  }

  guiPhanHoi(): void {
    if (!this.danhGiaDangChon) return;
    if (!this.noiDungPhanHoi.trim()) {
      this.message.warning('Vui lòng nhập nội dung phản hồi!');
      return;
    }

    this.dangLuuPhanHoi = true;
    this.duLieuService.shopPhanHoiDanhGia(this.danhGiaDangChon.id, this.noiDungPhanHoi.trim()).subscribe({
      next: () => {
        this.dangLuuPhanHoi = false;
        this.hienModalPhanHoi = false;
        this.message.success('Đã gửi phản hồi đánh giá thành công!');
        this.taiDanhSach();
      },
      error: (e) => {
        this.dangLuuPhanHoi = false;
        this.message.error(trichXuatThongBaoLoi(e, 'Lỗi gửi phản hồi đánh giá!'));
      }
    });
  }
}

