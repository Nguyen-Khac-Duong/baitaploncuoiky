import { Component, computed, inject, input, output, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzMessageService } from 'ng-zorro-antd/message';
import { DuLieuService } from '../he-thong/dich-vu/du-lieu.service';
import { trichXuatThongBaoLoi } from '../he-thong/tien-ich/loi-api.helper';
import { DonHang } from './mo-hinh/du-lieu.model';

@Component({
  selector: 'app-bang-ke',
  standalone: true,
  imports: [DecimalPipe, ReactiveFormsModule],
  styles: [`
    button { border:1px solid #b9cbe6; color:#164a94; border-radius:7px; padding:6px 12px; background:white; cursor:pointer; }
    button.primary { background:#164a94; color:white; }
    button:disabled { opacity:.5; cursor:default; }
    dialog { width:min(800px,95vw); max-height:85vh; margin:auto; border:0; border-radius:15px; padding:24px; color:#142338; }
    dialog::backdrop { background:#10213380; }
    h3 { font-weight:700; }
    section { overflow:auto; max-height:44vh; }
    table { width:100%; white-space:nowrap; }
    th,td { padding:10px; text-align:right; border-bottom:1px solid #dae3f0; }
    td:first-child { text-align:left; }
    footer { display:flex; flex-wrap:wrap; gap:8px; margin-top:18px; }
    input { flex:1; border:1px solid #b9cbe6; padding:8px; border-radius:6px; }
  `],
  template: `
    <button type="button" (click)="open(panel)" [disabled]="busy()">Bảng kê · {{ label() }}</button>
    <dialog #panel>
      <h3>{{ phien() }}</h3>
      <p>{{ label() }} · {{ rows().length }} đơn · Shop thực nhận {{ total() | number }} đ</p>
      <section><table>
        <thead><tr><th>Đơn</th><th>Khách trả</th><th>Shop nhận</th><th>Hoa hồng</th><th>Sàn tài trợ</th><th>Cước gốc</th><th>KDExpress tài trợ</th><th>Cước ròng</th></tr></thead>
        <tbody>
          @for (d of rows(); track d.id) {
            <tr><td>{{ d.maDon }}</td><td>{{ d.tongTien | number }}</td><td>{{ d.thucNhanCuaShop | number }}</td>
            <td>{{ d.tienHoaHongSan | number }}</td><td>{{ d.taiTroSan | number }}</td><td>{{ d.phiVanChuyen | number }}</td><td>{{ d.taiTroExpress | number }}</td><td>{{ (d.phiVanChuyen ?? 0) - (d.taiTroExpress ?? 0) | number }}</td></tr>
          }
        </tbody>
      </table></section>
      <footer>
        @if (role() === 'shop' && status() === 'CHO_XAC_NHAN') {
          <button class="primary" [disabled]="busy()" (click)="act('APPROVE', panel)">Xác nhận và nhận tiền từ sàn</button>
          <input [formControl]="reason" placeholder="Lý do khiếu nại" maxlength="500"/>
          <button [disabled]="busy() || reason.invalid" (click)="act('DISPUTE',panel)">Khiếu nại</button>
        }
        @if (role() === 'shop' && (status() === 'KHIEU_NAI' || status() === 'DA_CHOT' || status() === 'CHO_XAC_NHAN')) {
          @if (status() === 'DA_CHOT') {
            <button class="primary" [disabled]="busy()" (click)="act('PAY',panel)">Nhận tiền từ sàn</button>
          }
          <input [formControl]="reason" placeholder="Lý do hủy bảng kê" maxlength="500"/>
          <button [disabled]="busy() || reason.invalid" (click)="act('VOID',panel)">Hủy bảng kê</button>
        }
        <button (click)="excel()">Xuất Excel</button>
        <button (click)="download()">Xuất CSV</button>
        <button (click)="panel.close()">Đóng</button>
      </footer>
    </dialog>
  `
})
export class BangKeComponent {
  private readonly service = inject(DuLieuService);
  private readonly message = inject(NzMessageService);
  readonly phien = input.required<string>();
  readonly state = input<string>();
  readonly role = input.required<'shop' | 'office' | 'admin'>();
  readonly updated = output<void>();
  readonly rows = signal<DonHang[]>([]);
  readonly busy = signal(false);
  readonly reason = new FormControl('', { nonNullable:true, validators:[Validators.required, Validators.pattern(/.*\S.*/), Validators.maxLength(500)] });
  readonly status = computed(() => this.rows()[0]?.tinhTrangDoiSoat ?? this.state());
  readonly total = computed(() => this.rows().reduce((s,d) => s + (d.thucNhanCuaShop ?? 0), 0));
  readonly label = computed(() => {
    switch (this.status()) {
      case 'DA_CHOT': return 'Đã chốt';
      case 'DA_TRA': return 'Đã trả';
      case 'KHIEU_NAI': return 'Khiếu nại';
      case 'DA_HUY': return 'Đã hủy';
      default: return 'Chờ xác nhận';
    }
  });

  open(panel: HTMLDialogElement): void {
    this.busy.set(true);
    this.reason.reset();
    this.service.bangKe(this.phien()).subscribe({
      next: rows => { this.rows.set(rows); this.busy.set(false); panel.showModal(); },
      error: err => this.failed(err)
    });
  }

  act(action: string, panel: HTMLDialogElement): void {
    if (this.busy() || !this.rows().length) return;
    this.busy.set(true);
    this.service.dieuPhoi(this.rows(), action, 0, this.reason.value.trim()).subscribe({
      next: () => {
        this.busy.set(false);
        panel.close();
        this.rows.set([]);
        this.updated.emit();
        this.message.success('Đã cập nhật phiên đối soát');
      },
      error: err => this.failed(err)
    });
  }

  private failed(err: unknown): void {
    this.busy.set(false);
    this.message.error(trichXuatThongBaoLoi(err, 'Không thể xử lý bảng kê'));
  }

  excel(): void {
    this.service.excelBangKe(this.phien()).subscribe({
      next: blob => {
        const link = document.createElement('a');
        link.href = URL.createObjectURL(blob);
        link.download = this.phien() + '.xlsx';
        link.click();
        URL.revokeObjectURL(link.href);
      },
      error: () => this.message.error('Không tải được bảng kê Excel')
    });
  }

  download(): void {
    const lines = this.rows().map(d => [d.maDon,d.tongTien,d.thucNhanCuaShop,d.tienHoaHongSan,d.taiTroSan,d.phiVanChuyen,d.taiTroExpress ?? 0,(d.phiVanChuyen ?? 0) - (d.taiTroExpress ?? 0)].join(','));
    const href = URL.createObjectURL(new Blob(['\uFEFFĐơn,Khách trả,Shop nhận,Hoa hồng,Sàn tài trợ,Cước gốc,KDExpress tài trợ,Cước ròng\r\n'+lines.join('\r\n')], { type:'text/csv;charset=utf-8' }));
    const a = document.createElement('a');
    a.href = href;
    a.download = this.phien() + '.csv';
    a.click();
    URL.revokeObjectURL(href);
  }
}
