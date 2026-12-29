import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ThongBaoService } from '../../../he-thong/dich-vu/thong-bao.service';

@Component({
  selector: 'app-toast-container',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './toast-container.component.html',
  styleUrl: './toast-container.component.scss'
})
export class ToastContainerComponent {
  readonly thongBaoService = inject(ThongBaoService);
}
