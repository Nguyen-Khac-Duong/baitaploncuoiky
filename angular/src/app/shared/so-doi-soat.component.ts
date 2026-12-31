import { Component, computed, inject, input, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { toSignal } from '@angular/core/rxjs-interop';
import { DuLieuService } from '../he-thong/dich-vu/du-lieu.service';
import { ButToan } from './models/kd-express';

export function tongSo(rows: readonly ButToan[]) {
  const total = { sent: 0, received: 0, shop: 0, commission: 0, subsidy: 0, freight: 0, cash: 0, debt: 0,
    losses: 0, collected: 0, surplus: 0, returned: 0, paid: 0 };
  for (const row of rows) {
    total.sent += Math.max(0, row.chuyenSan ?? 0);
    total.received += Math.max(0, -(row.chuyenSan ?? 0));
    total.shop += row.tienShop;
    total.commission += row.hoaHong;
    total.subsidy += row.taiTro;
    total.freight += row.cuoc;
    total.cash += row.quyCod;
    total.debt += row.noShipper;
    total.collected += row.thuBoiThuong ?? 0;
    if (['LOSS', 'LOSS_STOCK'].includes(row.loai)) total.losses += row.tienShop;
    if (['EXCESS', 'EXCESS_RETURN'].includes(row.loai)) total.surplus += row.quyCod;
    if (row.loai === 'RETURN_FEE') total.returned += row.cuoc;
    if (row.loai === 'PAY') total.paid += row.tienShop;
  }
  return total;
}

const localDate = new Intl.DateTimeFormat('sv-SE', {timeZone:'Asia/Ho_Chi_Minh'});
export function trongKy(time: string, day: string, length: number) {
  if (!day) return true;
  const date = new Date(time);
  return Number.isFinite(date.valueOf()) && localDate.format(date).startsWith(day.slice(0, length));
}

@Component({
  selector: 'app-so-doi-soat',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  styles: [`
    details { margin:16px 0;background:white;border:1px solid #d9e2ee;border-radius:12px;padding:16px;color:#233855 }
    summary { cursor:pointer;font-weight:700 }
    .filters, .totals {display:flex;gap:12px;flex-wrap:wrap;align-items:end;margin:14px 0}
    input,select,button {display:block;padding:7px;border:1px solid #bbcbe0;background:white;border-radius:6px;max-width:100%}
    button {background:#17488d;color:white;cursor:pointer}
    .totals span {flex:1 1 165px;background:#f4f7fb;padding:10px;border-radius:8px}
    b {display:block} table {width:100%;white-space:nowrap} td,th {padding:8px;text-align:right;border-bottom:1px solid #dee7f3}
    th {position:sticky;top:0;background:#eef4ff}
  `],
  template: `
    <details #panel (toggle)="panel.open && !rows() && load()">
      <summary>Báo cáo đối soát theo kỳ</summary>
      <div class="filters">
        <label>Kỳ<select [formControl]="period"><option [ngValue]="10">Ngày</option><option [ngValue]="7">Tháng</option><option [ngValue]="4">Năm</option></select></label>
        <label>Ngày trong kỳ<input type="date" [formControl]="date"></label>
        <button (click)="date.reset('')">Toàn bộ thời gian</button>
        <label>Shop<select [formControl]="shop"><option value="">Tất cả</option>
          @for (entry of stores(); track entry[0]) {<option [value]="entry[0]">{{entry[1]}}</option>}
        </select></label>
        <label>Đơn hoặc chứng từ<input type="search" [formControl]="search"></label>
        <button [disabled]="busy()" (click)="load()">Tải lại</button>
      </div>
      @if (busy()) { <p>Đang tải sổ…</p> }
      @else if (error()) { <p role="alert">Không tải được sổ. Kiểm tra quyền truy cập và thử lại.</p> }
      @else if (rows()) {
        <p>Ngày ghi sổ theo giờ Việt Nam. Tổng tính trên các dòng đang lọc, đơn vị đồng.</p>
        <div class="totals">
          @if (!carrier()) {
          <span>Đã chi shop<b>{{t().paid | number}}</b></span>
          <span>Shop sau điều chỉnh<b>{{t().shop | number}}</b></span>
          <span>Hoa hồng<b>{{t().commission | number}}</b></span>
          }
          <span>Bồi thường cho shop<b>{{t().losses | number}}</b></span>
          @if (!owner()) {
            @if (!carrier()) {
            <span>Sàn tài trợ<b>{{t().subsidy | number}}</b></span>
            <span>Hoa hồng sau tài trợ<b>{{t().commission - t().subsidy | number}}</b></span>
            }
            <span>KDExpress chuyển sàn<b>{{t().sent | number}}</b></span>
            <span>Sàn trả KDExpress<b>{{t().received | number}}</b></span>
            <span>Cước ròng<b>{{t().freight | number}}</b></span>
            <span>Trong đó cước hoàn<b>{{t().returned | number}}</b></span>
            <span>Biến động quỹ COD<b>{{t().cash | number}}</b></span>
            <span>Biến động nợ COD<b>{{t().debt | number}}</b></span>
            <span>Biến động tiền thừa<b>{{t().surplus | number}}</b></span>
            <span>Thu bồi thường<b>{{t().collected | number}}</b></span>
          }
        </div>
        @if (!filtered().length) { <p>Không có chứng từ phù hợp.</p> }
        @else {
          <div style="overflow:auto;max-height:360px"><table>
            <thead><tr><th>Thời gian</th><th>Shop</th><th>Đơn</th><th>Loại</th><th>Chứng từ</th>@if (!carrier()) {<th>Shop ±</th><th>Hoa hồng ±</th>}
              @if (!owner()) {@if (!carrier()) {<th>Tài trợ ±</th>}<th>Chuyển sàn ±</th><th>Cước ±</th><th>Quỹ COD ±</th><th>Nợ COD ±</th><th>Thu bồi thường</th>}
            </tr></thead>
            <tbody>@for (r of filtered(); track r.id) {
              <tr><td>{{r.creationTime | date:'dd/MM/yyyy HH:mm':'+0700'}}</td><td>{{r.tenShop || r.cuaHangId}}</td>
              <td>{{r.maDon}}</td><td>{{r.loai}}</td><td>{{r.chungTu}}</td>@if (!carrier()) {<td>{{r.tienShop | number}}</td><td>{{r.hoaHong | number}}</td>}
              @if (!owner()) {@if (!carrier()) {<td>{{r.taiTro | number}}</td>}<td>{{r.chuyenSan | number}}</td><td>{{r.cuoc | number}}</td><td>{{r.quyCod | number}}</td><td>{{r.noShipper | number}}</td><td>{{r.thuBoiThuong | number}}</td>}
              </tr>
            }</tbody>
          </table></div>
        }
      }
    </details>
  `
})
export class SoDoiSoatComponent {
  private readonly api = inject(DuLieuService);
  readonly owner = input(false);
  readonly carrier = input(false);
  readonly rows = signal<ButToan[] | null>(null);
  readonly error = signal(false);
  readonly busy = signal(false);
  readonly period = new FormControl(7, { nonNullable: true });
  readonly date = new FormControl(localDate.format(new Date()), { nonNullable: true });
  readonly shop = new FormControl('', { nonNullable: true });
  readonly search = new FormControl('', { nonNullable: true });
  private readonly span = toSignal(this.period.valueChanges, { initialValue: 7 });
  private readonly day = toSignal(this.date.valueChanges, { initialValue: this.date.value });
  private readonly shopId = toSignal(this.shop.valueChanges, { initialValue: '' });
  private readonly keyword = toSignal(this.search.valueChanges, { initialValue: '' });
  readonly stores = computed(() => Array.from(new Map((this.rows() ?? []).map(r =>
    [r.cuaHangId, r.tenShop || r.cuaHangId] as const))));
  readonly filtered = computed(() => {
    const term = this.keyword().trim().toLowerCase();
    return (this.rows() ?? []).filter(r => (!this.shopId() || this.shopId() === r.cuaHangId) &&
      trongKy(r.creationTime, this.day(), this.span()) && (r.maDon + ' ' + r.chungTu).toLowerCase().includes(term));
  });
  readonly t = computed(() => tongSo(this.filtered()));
  load(): void {
    if (this.busy()) return;
    this.busy.set(true);
    this.error.set(false);
    (this.owner() ? this.api.soDoiSoatShop() : this.api.soVanChuyen()).subscribe({
      next: rows => { this.rows.set(rows); this.busy.set(false); },
      error: () => { this.rows.set(null); this.error.set(true); this.busy.set(false); }
    });
  }
}
