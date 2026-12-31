import { TestBed } from '@angular/core/testing';
import { describe, it, expect, vi } from 'vitest';
import { of, throwError } from 'rxjs';
import { BienNhanCodComponent } from './bien-nhan-cod.component';
import { DuLieuService } from '../he-thong/dich-vu/du-lieu.service';

describe('Biên nhận COD', () => {
  it('chỉ cộng thực nhận và xóa dữ liệu cũ khi tải lại thất bại', () => {
    const bienNhanCod = vi.fn().mockReturnValueOnce(of([
      { loai: 'SUBMIT', quyCod: 0 },
      { loai: 'RECEIVE', quyCod: 1000000 },
      { loai: 'RECEIVE', quyCod: 30000 }
    ])).mockReturnValueOnce(throwError(() => new Error('offline')));
    TestBed.configureTestingModule({
      imports: [BienNhanCodComponent],
      providers: [{ provide: DuLieuService, useValue: { bienNhanCod } }]
    });
    const fixture = TestBed.createComponent(BienNhanCodComponent);
    fixture.componentRef.setInput('donHangId', 'DH1');
    const component = fixture.componentInstance;
    const dialog = document.createElement('dialog');
    dialog.showModal = vi.fn();
    component.mo(dialog);
    expect(bienNhanCod).toHaveBeenCalledWith('DH1');
    expect(component.tong()).toBe(1030000);
    component.mo(dialog);
    expect(component.tong()).toBe(0);
    expect(component.loi()).toContain('Không tải được');
  });
});
