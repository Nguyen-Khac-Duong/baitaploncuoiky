import { Component, computed, inject, input, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { DuLieuService } from '../he-thong/dich-vu/du-lieu.service';
import { ButToan } from '../shared/models/kd-express';

@Component({
  selector: 'app-bien-nhan-cod',
  standalone: true,
  imports: [DatePipe, DecimalPipe],
  styles: [`
    button { cursor:pointer; color:#1744a5; background:white; border:1px solid #bacbef; border-radius:6px; padding:5px 10px }
    dialog { width:min(440px,94vw); border:0; border-radius:14px; padding:24px; text-align:left; color:#172644; white-space:normal; overflow-wrap:anywhere }
    dialog::backdrop { background:#12234280 }
    article { border-top:1px dashed #b4bed0; padding:10px 0 }
    small { display:block; color:#485a75 }
  `],
  template: `
    <button type="button" (click)="mo(hop)" [disabled]="dangTai()">Biên nhận COD</button>
    <dialog #hop aria-label="Biên nhận COD">
      <section #noiDung>
        <h3>KDExpress · Biên nhận COD</h3>
        @if (dong()[0]; as dau) {
          <p>Đơn {{ dau.maDon }} · Phiếu {{ dau.chungTu }}</p>
          <small>Người nộp · {{ dau.shipperId }}</small>
          @for (b of dong(); track b.id) {
            <article>
              {{ b.creationTime | date:'dd/MM/yyyy HH:mm:ss' }} ·
              @if (b.loai === 'RECEIVE') {
                <strong>Đã nhận {{ b.quyCod | number }} đ</strong>
                <small>Mã giao dịch · {{ b.id }}</small>
              } @else if (b.loai === 'EXCESS' || b.loai === 'EXCESS_RETURN') {
                {{ b.loai === 'EXCESS' ? 'Tiền thừa tạm giữ' : 'Đã trả tiền thừa' }} · {{ b.quyCod | number }} đ
              } @else { Lập phiếu, chưa thu tiền }
            </article>
          }
          <p><strong>Đã nhận cho đơn này · {{ tong() | number }} đ</strong></p>
        }
      </section>
      @if (loi()) { <p role="alert">{{ loi() }}</p> }
      @if (tong() > 0) { <button type="button" (click)="inPhieu(noiDung)">In biên nhận</button> }
      <button type="button" (click)="hop.close()">Đóng</button>
    </dialog>
  `
})
export class BienNhanCodComponent {
  readonly donHangId = input.required<string>();
  readonly dong = signal<ButToan[]>([]);
  readonly dangTai = signal(false);
  readonly loi = signal('');
  readonly tong = computed(() => this.dong().reduce((s, b) => s + (b.loai === 'RECEIVE' ? b.quyCod : 0), 0));
  private readonly api = inject(DuLieuService);

  mo(hop: HTMLDialogElement): void {
    if (this.dangTai()) return;
    this.dangTai.set(true);
    this.dong.set([]);
    this.loi.set('');
    this.api.bienNhanCod(this.donHangId()).subscribe({
      next: rows => {
        this.dangTai.set(false);
        this.dong.set(rows);
        if (!rows.length) this.loi.set('Không có chứng từ cho đơn này.');
        hop.showModal();
      },
      error: () => {
        this.dangTai.set(false);
        this.loi.set('Không tải được biên nhận. Vui lòng thử lại.');
        hop.showModal();
      }
    });
  }

  inPhieu(section: HTMLElement): void {
    const win = window.open('', '_blank', 'width=560,height=720');
    if (!win) {
      this.loi.set('Hãy cho phép mở cửa sổ in trong trình duyệt.');
      return;
    }
    win.document.title = 'KDExpress - Biên nhận COD';
    win.document.body.style.cssText = 'font:16px/1.7 sans-serif; white-space:pre-wrap; overflow-wrap:anywhere';
    win.document.body.textContent = section.innerText;
    win.onafterprint = () => win.close();
    win.print();
  }
}
