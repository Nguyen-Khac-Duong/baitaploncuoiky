import { Component, DestroyRef, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { DuLieuService } from '../he-thong/dich-vu/du-lieu.service';

@Component({
  selector: 'app-anh-kien', standalone: true,
  template: `
    <button type="button" [disabled]="loading()" (click)="open()">Ảnh {{pickup() ? 'lấy' : 'giao'}} hàng</button>
    @if (error()) { <span role="alert">Không thể mở ảnh</span> }
    @if (url()) {
      <dialog open style="position:fixed;inset:0;z-index:1100;margin:auto;max-width:94vw">
        <button type="button" (click)="close()">Đóng</button>
        <img [src]="url()" alt="Ảnh xác nhận vận đơn" style="display:block;max-width:85vw;max-height:72vh">
      </dialog>
    }
  `
})
export class AnhKienComponent {
  readonly orderId = input.required<string>();
  readonly pickup = input(false);
  readonly loading = signal(false);
  readonly error = signal(false);
  readonly url = signal('');
  private readonly api = inject(DuLieuService);
  private readonly destroy = inject(DestroyRef);
  constructor() { this.destroy.onDestroy(() => this.close()); }
  close(): void {
    if (this.url()) URL.revokeObjectURL(this.url());
    this.url.set('');
  }
  open(): void {
    this.close();
    this.loading.set(true);
    this.error.set(false);
    this.api.anhKien(this.orderId(), this.pickup()).pipe(takeUntilDestroyed(this.destroy)).subscribe({
      next: blob => { this.url.set(URL.createObjectURL(blob)); this.loading.set(false); },
      error: () => { this.error.set(true); this.loading.set(false); }
    });
  }
}
