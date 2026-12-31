import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzIconModule } from 'ng-zorro-antd/icon';

import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { SellerStateService } from '../services/seller-state.service';
import { SanPham } from '../../shared/mo-hinh/du-lieu.model';
import { trichXuatThongBaoLoi } from '../../he-thong/tien-ich/loi-api.helper';

@Component({
  selector: 'app-seller-san-pham',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    NzTableModule,
    NzTagModule,
    NzButtonModule,
    NzModalModule,
    NzInputModule,
    NzInputNumberModule,
    NzSelectModule,
    NzIconModule
  ],
  templateUrl: './seller-san-pham.component.html',
  styleUrl: './seller-san-pham.component.scss'
})
export class SellerSanPhamComponent implements OnInit {
  private readonly duLieuService = inject(DuLieuService);
  readonly sellerState = inject(SellerStateService);
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly message = inject(NzMessageService);

  readonly danhSach = signal<SanPham[]>([]);
  readonly dangTai = signal<boolean>(true);
  readonly cayDanhMuc = this.duLieuService.cayDanhMucSignal;
  readonly tuKhoa = signal<string>('');
  readonly danhMucLoc = signal<string>('all');
  readonly mucTonLoc = signal<'all' | 'in_stock' | 'low_stock' | 'out_of_stock'>('all');

  readonly soSapHet = computed(() => this.danhSach().filter(x => x.soLuongTon > 0 && x.soLuongTon <= 5).length);
  readonly soHetHang = computed(() => this.danhSach().filter(x => x.soLuongTon <= 0).length);
  readonly danhSachLoc = computed(() => {
    const kw = this.tuKhoa().trim().toLowerCase();
    const dm = this.danhMucLoc();
    const ton = this.mucTonLoc();

    return this.danhSach().filter(sp => {
      const matchKw = !kw || sp.ten.toLowerCase().includes(kw) || (sp.maSp || '').toLowerCase().includes(kw);
      const matchDm = dm === 'all' || sp.danhMuc === dm;
      let matchTon = true;
      if (ton === 'in_stock') matchTon = sp.soLuongTon > 5;
      else if (ton === 'low_stock') matchTon = sp.soLuongTon <= 5;
      else if (ton === 'out_of_stock') matchTon = sp.soLuongTon <= 0;
      return matchKw && matchDm && matchTon;
    });
  });

  hienModal: boolean = false;
  dangSua: SanPham | null = null;
  dangLuu: boolean = false;
  dangUpload: boolean = false;
  form!: FormGroup;

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;
    const file = input.files[0];
    if (file.size > 10 * 1024 * 1024) {
      this.message.warning('Dung lượng ảnh tối đa là 10MB!');
      return;
    }
    this.dangUpload = true;
    this.duLieuService.uploadHinhAnh(file).subscribe({
      next: (res) => {
        this.dangUpload = false;
        this.form.patchValue({ hinhAnh: res.url });
        this.message.success('Tải ảnh sản phẩm lên thành công!');
      },
      error: (err) => {
        this.dangUpload = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi tải ảnh lên máy chủ!'));
      }
    });
  }

  ngOnInit(): void {
    this.route.queryParamMap.subscribe(params => {
      const f = params.get('filter');
      if (f === 'low_stock' || f === 'out_of_stock' || f === 'in_stock') {
        this.mucTonLoc.set(f);
      }
    });
    this.khoiTaoForm();
    this.taiDanhSach();
  }

  dieuChinhTonNhanh(sp: SanPham, delta: number): void {
    const nextQty = Math.max(0, sp.soLuongTon + delta);
    this.duLieuService.capNhatTonKhoNhanh(sp.id, nextQty).subscribe({
      next: (updated) => {
        this.danhSach.update(list => list.map(x => (x.id === sp.id ? updated : x)));
        this.message.success(`Đã cập nhật tồn kho "${sp.ten}": ${updated.soLuongTon} chiếc`);
        this.sellerState.taiDuLieuPhu();
      },
      error: (err) => {
        this.message.error(trichXuatThongBaoLoi(err, 'Không thể cập nhật nhanh tồn kho!'));
      }
    });
  }

  khoiTaoForm(): void {
    this.form = this.fb.group({
      maSp: ['', [Validators.required, Validators.maxLength(32)]],
      ten: ['', [Validators.required, Validators.maxLength(256)]],
      gia: [0, [Validators.required, Validators.min(1000)]],
      gram: [null, [Validators.required, Validators.min(1), Validators.max(1000000), Validators.pattern(/^\d+$/)]],
      daiCm: [null, [Validators.required, Validators.min(1), Validators.max(1000), Validators.pattern(/^\d+$/)]],
      rongCm: [null, [Validators.required, Validators.min(1), Validators.max(1000), Validators.pattern(/^\d+$/)]],
      caoCm: [null, [Validators.required, Validators.min(1), Validators.max(1000), Validators.pattern(/^\d+$/)]],
      soLuongTon: [10, [Validators.required, Validators.min(0)]],
      danhMuc: ['Điện thoại', [Validators.required]],
      hinhAnh: [''],
      moTa: ['']
    });
  }

  taiDanhSach(): void {
    this.dangTai.set(true);
    this.duLieuService.getMyStoreProducts().subscribe({
      next: (prods) => {
        this.danhSach.set(prods);
        this.dangTai.set(false);
      },
      error: (err) => {
        this.dangTai.set(false);
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi nạp sản phẩm của shop!'));
      }
    });
  }

  moModalThem(): void {
    this.dangSua = null;
    this.form.reset({
      maSp: 'SP' + Math.floor(100000 + Math.random() * 900000),
      ten: '',
      gia: 100000,
      gram: null,
      daiCm: null,
      rongCm: null,
      caoCm: null,
      soLuongTon: 10,
      danhMuc: 'Điện thoại',
      hinhAnh: '',
      moTa: ''
    });
    this.hienModal = true;
  }

  moModalSua(sp: SanPham): void {
    this.dangSua = sp;
    this.form.patchValue({
      maSp: sp.maSp,
      ten: sp.ten,
      gia: sp.gia,
      gram: sp.gram ?? null,
      daiCm: sp.daiCm ?? null,
      rongCm: sp.rongCm ?? null,
      caoCm: sp.caoCm ?? null,
      soLuongTon: sp.soLuongTon,
      danhMuc: sp.danhMuc,
      hinhAnh: sp.hinhAnh || '',
      moTa: sp.moTa || ''
    });
    this.hienModal = true;
  }

  luuSanPham(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.message.warning('Vui lòng điền đầy đủ thông tin hợp lệ!');
      return;
    }

    this.dangLuu = true;
    const shop = this.sellerState.cuaHang();
    const selectedTen = this.form.value.danhMuc;
    let danhMucId: string | undefined;
    for (const parent of this.cayDanhMuc()) {
      if (parent.ten === selectedTen) {
        danhMucId = parent.id;
        break;
      }
      const child = parent.children?.find(c => c.ten === selectedTen);
      if (child) {
        danhMucId = child.id;
        break;
      }
    }

    const val = {
      ...this.form.value,
      cuaHangId: shop?.id,
      danhMucId
    };

    if (this.dangSua) {
      this.duLieuService.capNhatThongTinSanPham(this.dangSua.id, val).subscribe({
        next: () => {
          this.dangLuu = false;
          this.hienModal = false;
          this.message.success('Cập nhật sản phẩm thành công!');
          this.taiDanhSach();
        },
        error: (err) => {
          this.dangLuu = false;
          this.message.error(trichXuatThongBaoLoi(err, 'Lỗi cập nhật sản phẩm!'));
        }
      });
    } else {
      this.duLieuService.themSanPham(val).subscribe({
        next: () => {
          this.dangLuu = false;
          this.hienModal = false;
          this.message.success('Thêm sản phẩm mới vào kho thành công!');
          this.taiDanhSach();
        },
        error: (err) => {
          this.dangLuu = false;
          this.message.error(trichXuatThongBaoLoi(err, 'Lỗi tạo sản phẩm mới!'));
        }
      });
    }
  }

  xoaSp(id: string): void {
    if (!confirm('Bạn có chắc chắn muốn xóa sản phẩm này khỏi gian hàng?')) return;
    this.duLieuService.xoaSanPham(id).subscribe({
      next: () => {
        this.message.success('Đã xóa sản phẩm khỏi kho!');
        this.taiDanhSach();
      },
      error: (err) => this.message.error(trichXuatThongBaoLoi(err, 'Lỗi xóa sản phẩm!'))
    });
  }

  dinhDangSo(val: number | string | null | undefined): string {
    if (val === null || val === undefined || val === '') return '';
    const num = typeof val === 'number' ? val : parseInt(String(val).replace(/\D/g, ''), 10);
    if (isNaN(num)) return '';
    return num.toString().replace(/\B(?=(\d{3})+(?!\d))/g, '.');
  }

  onTienInput(event: Event, controlName: string): void {
    const input = event.target as HTMLInputElement;
    const originalValue = input.value;
    const selectionStart = input.selectionStart || originalValue.length;

    // Đếm số lượng chữ số nằm trước con trỏ
    const digitsBeforeCursor = originalValue.slice(0, selectionStart).replace(/\D/g, '').length;

    let raw = originalValue.replace(/\D/g, '');
    if (raw.length > 1 && raw.startsWith('0')) {
      raw = raw.replace(/^0+/, '');
    }

    const num = raw ? parseInt(raw, 10) : 0;
    this.form.get(controlName)?.setValue(num, { emitEvent: false });
    this.form.get(controlName)?.markAsDirty();

    const formatted = raw ? raw.replace(/\B(?=(\d{3})+(?!\d))/g, '.') : '';
    input.value = formatted;

    // Căn chỉnh vị trí con trỏ chính xác sau khi thêm dấu chấm
    let newCursorPos = formatted.length;
    if (digitsBeforeCursor < raw.length) {
      let digitCount = 0;
      for (let i = 0; i < formatted.length; i++) {
        if (/\d/.test(formatted[i])) {
          digitCount++;
        }
        if (digitCount === digitsBeforeCursor) {
          newCursorPos = i + 1;
          break;
        }
      }
    }
    input.setSelectionRange(newCursorPos, newCursorPos);
  }

  formatTien(gia: number | undefined | null): string {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(gia || 0);
  }
}
