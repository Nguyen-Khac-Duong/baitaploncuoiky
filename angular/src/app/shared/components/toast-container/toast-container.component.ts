import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ThongBaoService } from '../../../he-thong/dich-vu/thong-bao.service';

@Component({
  selector: 'app-toast-container',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="toast-container">
      @for (toast of thongBaoService.danhSachToast(); track toast.id) {
        <div class="toast-item" [ngClass]="toast.loai">
          <div class="toast-icon">
            @switch (toast.loai) {
              @case ('success') { <span>✅</span> }
              @case ('error') { <span>❌</span> }
              @case ('warning') { <span>⚠️</span> }
              @case ('info') { <span>ℹ️</span> }
            }
          </div>
          <div class="toast-content">
            @if (toast.tieuDe) {
              <div class="toast-title">{{ toast.tieuDe }}</div>
            }
            <div class="toast-message">{{ toast.noiDung }}</div>
          </div>
          <button class="toast-close" (click)="thongBaoService.dongToast(toast.id)" title="Đóng">✕</button>
        </div>
      }
    </div>
  `,
  styles: [`
    .toast-container {
      position: fixed;
      top: 76px;
      right: 24px;
      z-index: 99999;
      display: flex;
      flex-direction: column;
      gap: 12px;
      pointer-events: none;
      max-width: 420px;
      width: calc(100vw - 48px);
    }

    .toast-item {
      pointer-events: auto;
      display: flex;
      align-items: center;
      gap: 12px;
      padding: 14px 18px;
      border-radius: 12px;
      background: #ffffff;
      color: #1e293b;
      box-shadow: 0 12px 30px -4px rgba(0, 0, 0, 0.22), 0 6px 12px -4px rgba(0, 0, 0, 0.1);
      border: 1px solid rgba(0, 0, 0, 0.08);
      border-left: 6px solid #64748b;
      animation: toastSlideIn 0.3s cubic-bezier(0.16, 1, 0.3, 1);
      transition: all 0.2s ease;

      :host-context(.dark) & {
        background: #1e293b;
        color: #f8fafc;
        border-color: #334155;
      }

      &.success {
        border-left-color: #10b981;
      }
      &.error {
        border-left-color: #ef4444;
      }
      &.warning {
        border-left-color: #f59e0b;
      }
      &.info {
        border-left-color: #3b82f6;
      }

      .toast-icon {
        font-size: 20px;
        display: flex;
        align-items: center;
        justify-content: center;
      }

      .toast-content {
        flex: 1;
        font-size: 13.5px;
        line-height: 1.4;

        .toast-title {
          font-weight: 700;
          margin-bottom: 2px;
        }

        .toast-message {
          color: var(--text-secondary, #64748b);
        }
      }

      .toast-close {
        background: transparent;
        border: none;
        color: var(--text-muted, #94a3b8);
        cursor: pointer;
        padding: 4px;
        font-size: 14px;
        line-height: 1;
        border-radius: 4px;
        transition: color 0.2s;

        &:hover {
          color: var(--text-primary, #1e293b);
        }
      }
    }

    @keyframes toastSlideIn {
      from {
        opacity: 0;
        transform: translateX(50px) scale(0.9);
      }
      to {
        opacity: 1;
        transform: translateX(0) scale(1);
      }
    }
  `]
})
export class ToastContainerComponent {
  readonly thongBaoService = inject(ThongBaoService);
}
