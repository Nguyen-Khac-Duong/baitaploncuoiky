import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzSelectModule } from 'ng-zorro-antd/select';

import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { SellerStateService } from '../services/seller-state.service';
import { layThongTinVaiTroLog } from '../services/nhat-ky-helper';
import { DonHang, NhatKyHoatDongShop, TrangThaiDonHang } from '../../shared/mo-hinh/du-lieu.model';
import { trichXuatThongBaoLoi } from '../../he-thong/tien-ich/loi-api.helper';

@Component({
  selector: 'app-seller-don-hang',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzTableModule,
    NzTagModule,
    NzButtonModule,
    NzIconModule,
    NzModalModule,
    NzInputModule,
    NzCheckboxModule,
    NzSelectModule
  ],
  template: `
    <div class="seller-page-container">
      <div class="page-header">
        <div>
          <h2>📑 Đơn Hàng Cần Đóng Gói & Vận Chuyển</h2>
          <p class="desc">Tiếp nhận đơn hàng của khách, đóng gói và xác nhận giao hàng để quyết toán doanh thu Escrow.</p>
        </div>
        <div style="display: flex; gap: 8px; flex-wrap: wrap;">
          <button nz-button nzType="default" (click)="taiDanhSach()">
            <span nz-icon nzType="reload"></span> Làm mới
          </button>
        </div>
      </div>

      <!-- THANH TAB TRẠNG THÁI & TÌM KIẾM -->
      <div style="background: #fff; padding: 14px 16px; border-radius: 10px; border: 1px solid #e2e8f0; display: flex; flex-wrap: wrap; gap: 12px; align-items: center; justify-content: space-between;">
        <div style="display: flex; flex-wrap: wrap; gap: 8px;">
          <button nz-button nzSize="small" [nzType]="tabLoc() === 'all' ? 'primary' : 'default'" (click)="tabLoc.set('all')">
            Tất cả ({{ danhSach().length }})
          </button>
          <button nz-button nzSize="small" [nzType]="tabLoc() === 'cho_xu_ly' ? 'primary' : 'default'" (click)="tabLoc.set('cho_xu_ly')">
            Chờ xác nhận ({{ demTrangThai('cho_xu_ly') }})
          </button>
          <button nz-button nzSize="small" [nzType]="tabLoc() === 'cho_lay_hang' ? 'primary' : 'default'" (click)="tabLoc.set('cho_lay_hang')">
            📦 Chờ lấy hàng ({{ demTrangThai('cho_lay_hang') }})
          </button>
          <button nz-button nzSize="small" [nzType]="tabLoc() === 'dang_giao' ? 'primary' : 'default'" (click)="tabLoc.set('dang_giao')">
            Đang giao ({{ demTrangThai('dang_giao') }})
          </button>
          <button nz-button nzSize="small" [nzType]="tabLoc() === 'yeu_cau_tra_hang' ? 'primary' : 'default'" (click)="tabLoc.set('yeu_cau_tra_hang')">
            Chờ duyệt trả ({{ demTrangThai('yeu_cau_tra_hang') }})
          </button>
          <button nz-button nzSize="small" [nzType]="tabLoc() === 'hoan_thanh' ? 'primary' : 'default'" (click)="tabLoc.set('hoan_thanh')">
            Hoàn thành ({{ demTrangThai('hoan_thanh') }})
          </button>
          <button nz-button nzSize="small" [nzType]="tabLoc() === 'da_huy_tra' ? 'primary' : 'default'" (click)="tabLoc.set('da_huy_tra')">
            Đã hủy / Đã trả ({{ demHuyTra() }})
          </button>
        </div>

        <input nz-input [ngModel]="tuKhoa()" (ngModelChange)="tuKhoa.set($event)" placeholder="Tìm mã đơn, mã vận đơn, tên khách, SĐT..." style="width: 260px;" />
      </div>

      <!-- THANH THAO TÁC HÀNG LOẠT (RM-015) -->
      <div style="background: #f8fafc; padding: 12px 16px; border-radius: 10px; border: 1px dashed #cbd5e1; display: flex; flex-wrap: wrap; gap: 12px; align-items: center; justify-content: space-between;">
        <div style="display: flex; align-items: center; gap: 10px; flex-wrap: wrap;">
          <span style="font-weight: 600; color: #334155;">🚚 ĐVVC:</span>
          <nz-select [(ngModel)]="donViVanChuyenMacDinh" style="width: 190px;" nzSize="small">
            <nz-option nzValue="J&T Express" nzLabel="J&T Express"></nz-option>
            <nz-option nzValue="Giao Hàng Nhanh (GHN)" nzLabel="Giao Hàng Nhanh (GHN)"></nz-option>
            <nz-option nzValue="Viettel Post" nzLabel="Viettel Post"></nz-option>
          </nz-select>
          <span style="font-size: 13px; color: #64748b;">Đã chọn: <strong>{{ selectedIds().size }}</strong> đơn</span>
        </div>

        <div style="display: flex; gap: 8px; flex-wrap: wrap;">
          <button
            nz-button
            nzType="primary"
            nzSize="small"
            [nzLoading]="dangTaoVanDon"
            [disabled]="soDonChoXuLyDaChon() === 0"
            (click)="taoVanDonHangLoat()"
          >
            📦 Tạo Vận Đơn Hàng Loạt ({{ soDonChoXuLyDaChon() }})
          </button>
          <button
            nz-button
            nzType="default"
            nzSize="small"
            (click)="xuatFileCsvDvvc()"
          >
            📥 Xuất File CSV Gửi ĐVVC
          </button>
          @if (selectedIds().size > 0) {
            <button nz-button nzType="text" nzSize="small" (click)="boChonTatCa()">Bỏ chọn</button>
          }
        </div>
      </div>

      <div class="table-card">
        <nz-table #orderTable [nzData]="danhSachLoc()" [nzLoading]="dangTai()" [nzBordered]="true" [nzPageSize]="10">
          <thead>
            <tr>
              <th
                nzWidth="44px"
                [nzChecked]="isAllChecked(orderTable.data)"
                [nzIndeterminate]="isIndeterminate(orderTable.data)"
                (nzCheckedChange)="onAllChecked(orderTable.data, $event)"
              ></th>
              <th>Mã Đơn Con</th>
              <th>Khách Hàng & Giao Nhận</th>
              <th>Sản Phẩm Đặt</th>
              <th>Dòng Tiền Shop</th>
              <th>Trạng Thái</th>
              <th>Thao Tác Xử Lý</th>
            </tr>
          </thead>
          <tbody>
            @for (dh of orderTable.data; track dh.id) {
              <tr>
                <td
                  [nzChecked]="selectedIds().has(dh.id)"
                  (nzCheckedChange)="onItemChecked(dh.id, $event)"
                ></td>
                <td>
                  <div class="font-bold">#{{ dh.maDon }}</div>
                  <small class="text-muted">{{ dh.ngayTao | date:'dd/MM/yyyy HH:mm' }}</small>
                  @if (dh.donHangTongId) {
                    <div><nz-tag nzColor="purple">Đơn tổng: #{{ dh.maDonTong || dh.donHangTongId.substring(0, 8) }}</nz-tag></div>
                  }
                  @if (dh.maVanDon) {
                    <div style="margin-top: 4px;">
                      <nz-tag nzColor="cyan">🚚 {{ dh.donViVanChuyen || 'ĐVVC' }}: {{ dh.maVanDon }}</nz-tag>
                    </div>
                  }
                  @if (dh.nguoiXuLy) {
                    <div style="margin-top: 2px;">
                      <small style="color: #475569;">👤 Xử lý: <strong>{{ dh.nguoiXuLy }}</strong></small>
                    </div>
                  }
                </td>
                <td>
                  <div class="font-bold">{{ dh.tenKhachHang }}</div>
                  <div>📞 {{ dh.soDienThoai }}</div>
                  <small class="text-muted">📍 {{ dh.diaChi }}</small>
                </td>
                <td>
                  <ul class="order-items-list">
                    @for (ct of dh.chiTiet; track ct.sanPhamId) {
                      <li>
                        {{ ct.tenSanPham }} × <strong>{{ ct.soLuong }}</strong>
                        <span class="item-price">({{ formatTien(ct.thanhTien) }})</span>
                      </li>
                    }
                  </ul>
                </td>
                <td>
                  <div>Tiền hàng: <strong>{{ formatTien(dh.tienHang || dh.tongTien) }}</strong></div>
                  <small class="text-danger">Hoa hồng sàn: -{{ formatTien(dh.tienHoaHongSan) }}</small>
                  <div class="text-success font-bold">Shop thực nhận: {{ formatTien(dh.thucNhanCuaShop || dh.tongTien) }}</div>
                </td>
                <td>
                  <nz-tag [nzColor]="layMauTrangThai(dh.trangThai)">
                    {{ layTenTrangThai(dh.trangThai) }}
                  </nz-tag>
                  @if (dh.lyDoTraHang) {
                    <div class="return-note-cell">
                      <small><strong>Lý do:</strong> {{ dh.lyDoTraHang }}</small>
                    </div>
                  }
                </td>
                <td>
                  <div class="status-actions">
                    @if (dh.trangThai === 'cho_xu_ly') {
                      <button nz-button nzSize="small" nzType="primary" (click)="taoVanDonDonLe(dh)">
                        📦 Tạo Vận Đơn
                      </button>
                      <button nz-button nzSize="small" nzDanger (click)="chuyenTrangThai(dh, 'da_huy')">
                        ✕ Hủy Đơn
                      </button>
                    } @else if (dh.trangThai === 'cho_lay_hang') {
                      <span style="color: #0284c7; font-size: 12px; font-weight: 600;">⏳ Chờ Shipper ĐVVC lấy hàng</span>
                    } @else if (dh.trangThai === 'dang_giao') {
                      @if (dh.maVanDon) {
                        <span style="color: #d97706; font-size: 12px; font-weight: 600;">🚚 Shipper ĐVVC đang giao</span>
                        @if (dh.ghiChuVanChuyen) {
                          <small style="color: #b45309;">{{ dh.ghiChuVanChuyen }}</small>
                        }
                      } @else {
                        <button nz-button nzSize="small" nzType="primary" style="background: #10b981; border-color: #10b981;" (click)="chuyenTrangThai(dh, 'hoan_thanh')">
                          ✅ Hoàn Tất
                        </button>
                      }
                    } @else if (dh.trangThai === 'yeu_cau_tra_hang') {
                      <button nz-button nzSize="small" nzType="primary" nzDanger (click)="moModalDuyetTraHang(dh)">
                        ↩️ Duyệt Trả Hàng
                      </button>
                    } @else {
                      <span class="text-muted"><small>Đã đóng</small></span>
                    }
                    <button nz-button nzSize="small" nzType="default" (click)="moModalChiTiet(dh)">
                      🖨️ Chi tiết / In phiếu
                    </button>
                  </div>
                </td>
              </tr>
            }
          </tbody>
        </nz-table>
      </div>

      <!-- MODAL XÉT DUYỆT TRẢ HÀNG / HOÀN TIỀN -->
      <nz-modal
        [(nzVisible)]="hienModalDuyet"
        nzTitle="↩️ Xét Duyệt Yêu Cầu Trả Hàng & Hoàn Tiền"
        (nzOnCancel)="hienModalDuyet = false"
        [nzFooter]="null"
        [nzWidth]="560"
      >
        <ng-container *nzModalContent>
          @if (dhDangXetDuyet) {
            <div class="review-return-box">
              <div class="order-summary-row">
                <div><strong>Mã đơn:</strong> #{{ dhDangXetDuyet.maDon }}</div>
                <div><strong>Khách hàng:</strong> {{ dhDangXetDuyet.tenKhachHang }} ({{ dhDangXetDuyet.soDienThoai }})</div>
                <div><strong>Số tiền hoàn trả:</strong> <span class="text-danger font-bold">{{ formatTien(dhDangXetDuyet.tongTien) }}</span></div>
              </div>

              <div class="customer-claim">
                <div class="claim-title">Lý do khách hàng yêu cầu hoàn trả:</div>
                <div class="claim-reason">{{ dhDangXetDuyet.lyDoTraHang }}</div>
                @if (dhDangXetDuyet.ghiChuTraHang) {
                  <div class="claim-desc">{{ dhDangXetDuyet.ghiChuTraHang }}</div>
                }
                @if (dhDangXetDuyet.hinhAnhTraHang) {
                  <div class="claim-img">
                    <img [src]="dhDangXetDuyet.hinhAnhTraHang" alt="Ảnh bằng chứng khách gửi" />
                  </div>
                }
              </div>

              <div class="form-group">
                <label>Lời nhắn / Phản hồi của Shop gửi tới khách:</label>
                <textarea
                  nz-input
                  rows="3"
                  [(ngModel)]="noiDungPhanHoiShop"
                  placeholder="Ví dụ: Shop đồng ý nhận lại hàng, shipper sẽ qua lấy... hoặc Lý do từ chối..."
                ></textarea>
              </div>

              <div class="modal-footer-btns">
                <button nz-button nzType="default" (click)="hienModalDuyet = false">Đóng</button>
                <button
                  nz-button
                  nzDanger
                  [nzLoading]="dangXuLyTraHang"
                  (click)="xacNhanXuLyTraHang(false)"
                >
                  ✕ Từ Chối Yêu Cầu
                </button>
                <button
                  nz-button
                  nzType="primary"
                  style="background: #10b981; border-color: #10b981;"
                  [nzLoading]="dangXuLyTraHang"
                  (click)="xacNhanXuLyTraHang(true)"
                >
                  ✓ Chấp Nhận & Hoàn Tiền
                </button>
              </div>
            </div>
          }
        </ng-container>
      </nz-modal>

      <!-- MODAL CHI TIẾT ĐƠN HÀNG & IN PHIẾU GIAO HÀNG -->
      <nz-modal
        [(nzVisible)]="hienModalChiTiet"
        nzTitle="📦 Chi Tiết Đơn Hàng & Nhật Ký Xử Lý"
        (nzOnCancel)="hienModalChiTiet = false"
        [nzFooter]="null"
        [nzWidth]="740"
      >
        <ng-container *nzModalContent>
          @if (dhChiTiet) {
            <div style="display: flex; flex-direction: column; gap: 12px;">
              <div style="background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 8px; padding: 12px; display: grid; grid-template-columns: 1fr 1fr; gap: 8px; font-size: 13px;">
                <div><strong>Mã đơn:</strong> #{{ dhChiTiet.maDon }}</div>
                <div><strong>Ngày đặt:</strong> {{ dhChiTiet.ngayTao | date:'dd/MM/yyyy HH:mm' }}</div>
                <div><strong>Người nhận:</strong> {{ dhChiTiet.tenKhachHang }}</div>
                <div><strong>Điện thoại:</strong> {{ dhChiTiet.soDienThoai }}</div>
                @if (dhChiTiet.maVanDon) {
                  <div><strong>ĐVVC:</strong> {{ dhChiTiet.donViVanChuyen }}</div>
                  <div><strong>Mã vận đơn:</strong> <code>{{ dhChiTiet.maVanDon }}</code></div>
                }
                @if (dhChiTiet.nguoiXuLy) {
                  <div style="grid-column: 1 / -1;"><strong>Nhân viên xử lý:</strong> {{ dhChiTiet.nguoiXuLy }}</div>
                }
                <div style="grid-column: 1 / -1;"><strong>Địa chỉ:</strong> {{ dhChiTiet.diaChi }}</div>
                @if (dhChiTiet.ghiChu) {
                  <div style="grid-column: 1 / -1;"><strong>Ghi chú:</strong> {{ dhChiTiet.ghiChu }}</div>
                }
              </div>

              <div style="border: 1px solid #e2e8f0; border-radius: 8px; overflow: hidden;">
                <table style="width: 100%; border-collapse: collapse; font-size: 13px;">
                  <thead style="background: #f1f5f9;">
                    <tr>
                      <th style="padding: 8px 10px; text-align: left;">Sản phẩm</th>
                      <th style="padding: 8px 10px; text-align: center;">SL</th>
                      <th style="padding: 8px 10px; text-align: right;">Thành tiền</th>
                    </tr>
                  </thead>
                  <tbody>
                    @for (ct of dhChiTiet.chiTiet; track ct.sanPhamId) {
                      <tr style="border-top: 1px solid #e2e8f0;">
                        <td style="padding: 8px 10px;">{{ ct.tenSanPham }}</td>
                        <td style="padding: 8px 10px; text-align: center;">{{ ct.soLuong }}</td>
                        <td style="padding: 8px 10px; text-align: right;">{{ formatTien(ct.thanhTien) }}</td>
                      </tr>
                    }
                  </tbody>
                </table>
              </div>

              <div style="background: #f0fdf4; border: 1px solid #bbf7d0; border-radius: 8px; padding: 12px; font-size: 13.5px; display: flex; justify-content: space-between; align-items: center;">
                <div>
                  <div>Tiền hàng: <strong>{{ formatTien(dhChiTiet.tienHang || dhChiTiet.tongTien) }}</strong></div>
                  <small style="color: #dc2626;">Hoa hồng sàn: -{{ formatTien(dhChiTiet.tienHoaHongSan) }}</small>
                </div>
                <div style="text-align: right;">
                  <div style="color: #64748b; font-size: 12px;">Shop thực nhận</div>
                  <strong style="color: #15803d; font-size: 17px;">{{ formatTien(dhChiTiet.thucNhanCuaShop || dhChiTiet.tongTien) }}</strong>
                </div>
              </div>

              <!-- NHẬT KÝ ĐƠN HÀNG TỪ ĐẦU ĐẾN ĐUÔI -->
              <div style="border: 1px solid #e2e8f0; border-radius: 10px; padding: 14px; background: #ffffff;">
                <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px;">
                  <div>
                    <strong style="font-size: 14px; color: #0f172a;">📜 Nhật Ký Xử Lý Đơn Hàng (Từ Đầu Đến Đuôi)</strong>
                    <div style="font-size: 12px; color: #64748b;">Ghi nhận bất biến toàn bộ thao tác của Khách, Nhân viên, Chủ shop & ĐVVC</div>
                  </div>
                  <button nz-button nzSize="small" nzType="default" [nzLoading]="dangTaiNhatKy()" (click)="taiNhatKyDonHang(dhChiTiet.id)">
                    🔄 Tải lại
                  </button>
                </div>

                @if (dangTaiNhatKy()) {
                  <div style="padding: 14px; text-align: center; color: #64748b; font-size: 13px;">Đang tải nhật ký đơn hàng...</div>
                } @else if (nhatKyDonHang().length === 0) {
                  <div style="padding: 12px; text-align: center; color: #94a3b8; font-size: 13px;">Chưa có dữ liệu nhật ký.</div>
                } @else {
                  <div class="order-audit-timeline">
                    @for (log of nhatKyDonHang(); track log.id + log.creationTime; let last = $last) {
                      <div class="audit-step" [class.last-step]="last">
                        <div class="audit-rail">
                          <span class="audit-dot" [style.background]="layThongTinVaiTroLog(log.vaiTroNguoiThucHien).mauCham"></span>
                          @if (!last) {
                            <span class="audit-line"></span>
                          }
                        </div>
                        <div class="audit-body">
                          <div class="audit-head">
                            <strong style="color: #0f172a; font-size: 13px;">{{ log.tieuDe }}</strong>
                            <span style="font-size: 11.5px; color: #64748b;">{{ log.creationTime | date:'dd/MM/yyyy HH:mm:ss' }}</span>
                          </div>
                          <div style="display: flex; align-items: center; gap: 6px; flex-wrap: wrap; margin: 4px 0;">
                            <nz-tag [nzColor]="layThongTinVaiTroLog(log.vaiTroNguoiThucHien).mauTag" style="margin: 0; font-size: 11px;">
                              {{ layThongTinVaiTroLog(log.vaiTroNguoiThucHien).nhan }}
                            </nz-tag>
                            <span style="font-size: 12.5px; font-weight: 600; color: #334155;">{{ log.tenNguoiThucHien }}</span>
                          </div>
                          <div style="font-size: 12.5px; color: #475569; line-height: 1.45;">{{ log.moTa }}</div>
                        </div>
                      </div>
                    }
                  </div>
                }
              </div>

              <div style="display: flex; justify-content: flex-end; gap: 10px; margin-top: 4px;">
                <button nz-button nzType="default" (click)="hienModalChiTiet = false">Đóng</button>
              </div>
            </div>
          }
        </ng-container>
      </nz-modal>
    </div>
  `,
  styles: [`
    .seller-page-container {
      display: flex;
      flex-direction: column;
      gap: 1.5rem;
    }
    .page-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      h2 {
        margin: 0 0 6px 0;
        font-size: 22px;
        font-weight: 700;
        color: var(--text-primary, #1e293b);
      }
      .desc {
        margin: 0;
        color: var(--text-secondary, #64748b);
      }
    }
    .table-card {
      background: var(--bg-card, #ffffff);
      border-radius: 12px;
      padding: 20px;
      box-shadow: 0 2px 8px rgba(0, 0, 0, 0.05);
      border: 1px solid var(--border-color, #e2e8f0);
    }
    .order-items-list {
      list-style: none;
      padding: 0;
      margin: 0;
      font-size: 13px;
      li {
        margin-bottom: 4px;
        .item-price {
          color: var(--text-secondary, #64748b);
          font-size: 12px;
        }
      }
    }
    .status-actions {
      display: flex;
      flex-direction: column;
      gap: 6px;
    }
    .return-note-cell {
      margin-top: 4px;
      color: #c2410c;
    }
    .review-return-box {
      display: flex;
      flex-direction: column;
      gap: 16px;

      .order-summary-row {
        background: #f8fafc;
        border: 1px solid #e2e8f0;
        border-radius: 8px;
        padding: 12px;
        font-size: 13px;
        display: flex;
        flex-direction: column;
        gap: 4px;
      }

      .customer-claim {
        background: #fffbeb;
        border: 1px solid #fde68a;
        border-radius: 8px;
        padding: 12px;

        .claim-title {
          font-weight: 700;
          color: #92400e;
          font-size: 13px;
          margin-bottom: 4px;
        }

        .claim-reason {
          font-weight: 600;
          color: #b45309;
          font-size: 14px;
        }

        .claim-desc {
          margin-top: 6px;
          font-size: 13px;
          color: #78350f;
        }

        .claim-img {
          margin-top: 8px;
          img {
            max-width: 140px;
            max-height: 90px;
            border-radius: 6px;
            object-fit: cover;
          }
        }
      }

      .form-group {
        display: flex;
        flex-direction: column;
        gap: 6px;

        label {
          font-weight: 600;
          font-size: 13px;
        }
      }

      .modal-footer-btns {
        display: flex;
        justify-content: flex-end;
        gap: 10px;
        margin-top: 10px;
      }
    }
    .order-audit-timeline {
      display: flex;
      flex-direction: column;
      max-height: 300px;
      overflow-y: auto;
      padding-right: 4px;
    }
    .audit-step {
      display: flex;
      gap: 12px;
      min-height: 54px;
    }
    .audit-rail {
      display: flex;
      flex-direction: column;
      align-items: center;
      width: 14px;
      flex-shrink: 0;
      padding-top: 4px;
    }
    .audit-dot {
      width: 10px;
      height: 10px;
      border-radius: 50%;
      flex-shrink: 0;
    }
    .audit-line {
      width: 2px;
      flex: 1;
      background: #e2e8f0;
      margin-top: 4px;
    }
    .audit-body {
      flex: 1;
      padding-bottom: 12px;
      border-bottom: 1px dashed #f1f5f9;
      margin-bottom: 8px;
    }
    .audit-step.last-step .audit-body {
      border-bottom: none;
      margin-bottom: 0;
      padding-bottom: 2px;
    }
    .audit-head {
      display: flex;
      justify-content: space-between;
      align-items: center;
      gap: 8px;
      flex-wrap: wrap;
    }
  `]
})
export class SellerDonHangComponent implements OnInit {
  private readonly duLieuService = inject(DuLieuService);
  readonly sellerState = inject(SellerStateService);
  private readonly route = inject(ActivatedRoute);
  private readonly message = inject(NzMessageService);

  readonly danhSach = signal<DonHang[]>([]);
  readonly dangTai = signal<boolean>(true);
  readonly tabLoc = signal<string>('all');
  readonly tuKhoa = signal<string>('');

  readonly danhSachLoc = computed(() => {
    const tab = this.tabLoc();
    const kw = this.tuKhoa().trim().toLowerCase();

    return this.danhSach().filter(dh => {
      let matchTab = true;
      if (tab === 'da_huy_tra') {
        matchTab = dh.trangThai === 'da_huy' || dh.trangThai === 'tra_hang' || dh.trangThai === 'tu_choi_tra_hang';
      } else if (tab !== 'all') {
        matchTab = dh.trangThai === tab;
      }

      const matchKw = !kw ||
        dh.maDon.toLowerCase().includes(kw) ||
        (dh.maVanDon || '').toLowerCase().includes(kw) ||
        dh.tenKhachHang.toLowerCase().includes(kw) ||
        (dh.soDienThoai || '').includes(kw);

      return matchTab && matchKw;
    });
  });

  readonly selectedIds = signal<Set<string>>(new Set());
  donViVanChuyenMacDinh = 'J&T Express';
  dangTaoVanDon = false;
  dangGiaLapWebhook = false;

  readonly soDonChoXuLyDaChon = computed(() => {
    const ids = this.selectedIds();
    return this.danhSach().filter(dh => ids.has(dh.id) && dh.trangThai === 'cho_xu_ly').length;
  });

  isAllChecked(data: readonly DonHang[]): boolean {
    return data.length > 0 && data.every(dh => this.selectedIds().has(dh.id));
  }

  isIndeterminate(data: readonly DonHang[]): boolean {
    const selectedCount = data.filter(dh => this.selectedIds().has(dh.id)).length;
    return selectedCount > 0 && selectedCount < data.length;
  }

  onAllChecked(data: readonly DonHang[], checked: boolean): void {
    this.selectedIds.update(set => {
      const next = new Set(set);
      data.forEach(dh => {
        if (checked) next.add(dh.id);
        else next.delete(dh.id);
      });
      return next;
    });
  }

  onItemChecked(id: string, checked: boolean): void {
    this.selectedIds.update(set => {
      const next = new Set(set);
      if (checked) next.add(id);
      else next.delete(id);
      return next;
    });
  }

  boChonTatCa(): void {
    this.selectedIds.set(new Set());
  }

  taoVanDonDonLe(dh: DonHang): void {
    this.dangTaoVanDon = true;
    this.duLieuService.taoVanDonHangLoat({
      donHangIds: [dh.id],
      donViVanChuyen: this.donViVanChuyenMacDinh
    }).subscribe({
      next: (res) => {
        this.dangTaoVanDon = false;
        const mvd = res[0]?.maVanDon || '';
        this.message.success(`Đã tạo vận đơn ${this.donViVanChuyenMacDinh}: ${mvd}`);
        this.taiDanhSach();
      },
      error: (err) => {
        this.dangTaoVanDon = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Không thể tạo vận đơn!'));
      }
    });
  }

  taoVanDonHangLoat(): void {
    const ids = this.danhSach()
      .filter(dh => this.selectedIds().has(dh.id) && dh.trangThai === 'cho_xu_ly')
      .map(dh => dh.id);
    if (ids.length === 0) return;

    this.dangTaoVanDon = true;
    this.duLieuService.taoVanDonHangLoat({
      donHangIds: ids,
      donViVanChuyen: this.donViVanChuyenMacDinh
    }).subscribe({
      next: (res) => {
        this.dangTaoVanDon = false;
        this.boChonTatCa();
        this.message.success(`Đã tạo thành công ${res.length} mã vận đơn ${this.donViVanChuyenMacDinh}!`);
        this.taiDanhSach();
      },
      error: (err) => {
        this.dangTaoVanDon = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi tạo vận đơn hàng loạt!'));
      }
    });
  }

  xuatFileCsvDvvc(): void {
    const ids = this.selectedIds();
    const list = ids.size > 0
      ? this.danhSach().filter(dh => ids.has(dh.id))
      : this.danhSach().filter(dh => dh.trangThai === 'cho_xu_ly' || dh.trangThai === 'cho_lay_hang');

    if (list.length === 0) {
      this.message.warning('Không có đơn hàng nào để xuất file CSV!');
      return;
    }

    const esc = (v: string | number | undefined | null): string => {
      const s = String(v ?? '').replace(/"/g, '""');
      return `"${s}"`;
    };

    const header = ['MaDonHang', 'MaVanDon', 'DVVC', 'TenNguoiNhan', 'SDT', 'DiaChi', 'SanPham', 'TongSL', 'TienThuHoCOD', 'GhiChu'];
    const rows = list.map(dh => {
      const spText = dh.chiTiet.map(ct => `${ct.tenSanPham} x${ct.soLuong}`).join('; ');
      const tongSl = dh.chiTiet.reduce((sum, ct) => sum + ct.soLuong, 0);
      const cod = dh.daThanhToan ? 0 : dh.tongTien;
      return [
        esc(dh.maDon),
        esc(dh.maVanDon || ''),
        esc(dh.donViVanChuyen || this.donViVanChuyenMacDinh),
        esc(dh.tenKhachHang),
        esc(dh.soDienThoai),
        esc(dh.diaChi),
        esc(spText),
        esc(tongSl),
        esc(cod),
        esc(dh.ghiChu || '')
      ].join(',');
    });

    const csvContent = '\uFEFF' + [header.join(','), ...rows].join('\r\n');
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const fileName = `don-hang-gui-dvvc-${new Date().toISOString().slice(0, 10)}.csv`;
    const a = document.createElement('a');
    a.href = url;
    a.download = fileName;
    a.click();
    URL.revokeObjectURL(url);

    this.duLieuService.ghiNhanXuatCsv({
      donHangIds: list.map(dh => dh.id),
      donViVanChuyen: this.donViVanChuyenMacDinh,
      tenFile: fileName
    }).subscribe({
      next: () => {
        this.taiDanhSach();
      },
      error: () => {
        // Không chặn trải nghiệm tải CSV nếu ghi log tạm thời lỗi
      }
    });

    this.message.success(`Đã xuất & ghi nhận chốt ${list.length} đơn ra file CSV! Hãy upload lên Web Bưu Cục ĐVVC (/van-chuyen).`);
  }

  giaLapWebhook(dh: DonHang, suKien: 'PICKED_UP' | 'DELIVERED' | 'DELIVERY_FAILED'): void {
    if (!dh.maVanDon) {
      this.message.warning('Đơn hàng này chưa có Mã vận đơn!');
      return;
    }

    this.dangGiaLapWebhook = true;
    this.duLieuService.xuLyWebhookVanChuyen({
      maVanDon: dh.maVanDon,
      suKien
    }).subscribe({
      next: () => {
        this.dangGiaLapWebhook = false;
        const msgMap: Record<string, string> = {
          PICKED_UP: `J&T đã lấy hàng cho vận đơn ${dh.maVanDon} -> Đang giao hàng!`,
          DELIVERED: `Webhook Giao thành công ${dh.maVanDon} -> Đã quyết toán Escrow vào ví Shop!`,
          DELIVERY_FAILED: `Webhook Giao thất bại ${dh.maVanDon} -> Đã hoàn kho và hủy đơn!`
        };
        this.message.success(msgMap[suKien]);
        this.taiDanhSach();
        this.sellerState.taiDuLieuPhu();
      },
      error: (err) => {
        this.dangGiaLapWebhook = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi giả lập Webhook vận chuyển!'));
      }
    });
  }

  demTrangThai(trangThai: string): number {
    return this.danhSach().filter(x => x.trangThai === trangThai).length;
  }

  demHuyTra(): number {
    return this.danhSach().filter(x => x.trangThai === 'da_huy' || x.trangThai === 'tra_hang' || x.trangThai === 'tu_choi_tra_hang').length;
  }

  // Chi tiết đơn hàng & Nhật ký xử lý
  hienModalChiTiet: boolean = false;
  dhChiTiet: DonHang | null = null;
  readonly nhatKyDonHang = signal<NhatKyHoatDongShop[]>([]);
  readonly dangTaiNhatKy = signal<boolean>(false);
  readonly layThongTinVaiTroLog = layThongTinVaiTroLog;

  moModalChiTiet(dh: DonHang): void {
    this.dhChiTiet = dh;
    this.hienModalChiTiet = true;
    this.taiNhatKyDonHang(dh.id);
  }

  taiNhatKyDonHang(donHangId: string): void {
    this.dangTaiNhatKy.set(true);
    this.nhatKyDonHang.set([]);
    this.duLieuService.getNhatKyDonHang(donHangId).subscribe({
      next: (logs) => {
        this.nhatKyDonHang.set(logs);
        this.dangTaiNhatKy.set(false);
      },
      error: (err) => {
        this.dangTaiNhatKy.set(false);
        this.message.error(trichXuatThongBaoLoi(err, 'Không thể tải nhật ký đơn hàng!'));
      }
    });
  }

  // Xử lý hoàn trả
  hienModalDuyet: boolean = false;
  dhDangXetDuyet: DonHang | null = null;
  noiDungPhanHoiShop: string = '';
  dangXuLyTraHang: boolean = false;

  ngOnInit(): void {
    this.route.queryParamMap.subscribe(params => {
      const tab = params.get('tab');
      if (tab) {
        this.tabLoc.set(tab);
      }
    });
    this.taiDanhSach();
  }

  taiDanhSach(): void {
    this.dangTai.set(true);
    this.duLieuService.getMyStoreOrders().subscribe({
      next: (orders) => {
        this.danhSach.set(orders);
        this.dangTai.set(false);
      },
      error: (err) => {
        this.dangTai.set(false);
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi nạp danh sách đơn hàng!'));
      }
    });
  }

  moModalDuyetTraHang(dh: DonHang): void {
    this.dhDangXetDuyet = dh;
    this.noiDungPhanHoiShop = 'Shop đã tiếp nhận và đồng ý hoàn tiền cho bạn. Đơn vị vận chuyển sẽ liên hệ để thu hồi sản phẩm ạ.';
    this.hienModalDuyet = true;
  }

  xacNhanXuLyTraHang(dongY: boolean): void {
    if (!this.dhDangXetDuyet) return;

    const actionText = dongY ? 'chấp nhận trả hàng và hoàn tiền' : 'từ chối yêu cầu trả hàng';
    if (!confirm(`Bạn có chắc chắn muốn ${actionText} cho đơn #${this.dhDangXetDuyet.maDon}?`)) {
      return;
    }

    this.dangXuLyTraHang = true;
    this.duLieuService.xuLyTraHang(this.dhDangXetDuyet.id, {
      dongY,
      phanHoi: this.noiDungPhanHoiShop.trim() || undefined
    }).subscribe({
      next: () => {
        this.dangXuLyTraHang = false;
        this.hienModalDuyet = false;
        this.message.success(dongY ? 'Đã duyệt hoàn tiền thành công! Hàng đã được cộng lại kho.' : 'Đã từ chối yêu cầu trả hàng.');
        this.taiDanhSach();
        this.sellerState.taiDuLieuPhu();
      },
      error: (err) => {
        this.dangXuLyTraHang = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi xử lý yêu cầu hoàn trả!'));
      }
    });
  }

  chuyenTrangThai(dh: DonHang, trangThaiMoi: TrangThaiDonHang): void {
    const textConfirm = trangThaiMoi === 'dang_giao' 
      ? `Xác nhận bạn đã đóng gói và gửi đơn hàng #${dh.maDon} cho đơn vị vận chuyển?`
      : (trangThaiMoi === 'hoan_thanh' 
        ? `Xác nhận giao thành công đơn #${dh.maDon}? Tiền bán hàng sẽ được quyết toán vào Số Dư Khả Dụng của bạn!`
        : `Bạn có chắc chắn muốn hủy đơn hàng #${dh.maDon}? Hàng sẽ được hoàn kho.`);

    if (!confirm(textConfirm)) return;

    this.duLieuService.doiTrangThaiDonHang(dh.id, trangThaiMoi).subscribe({
      next: () => {
        this.message.success(`Đã cập nhật trạng thái đơn #${dh.maDon} thành công!`);
        this.taiDanhSach();
        this.sellerState.taiDuLieuPhu();
      },
      error: (err) => this.message.error(trichXuatThongBaoLoi(err, 'Lỗi đổi trạng thái đơn hàng!'))
    });
  }

  formatTien(gia: number | undefined | null): string {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(gia || 0);
  }

  layTenTrangThai(trangThai: string): string {
    const map: Record<string, string> = {
      cho_xu_ly: 'Chờ xử lý',
      cho_lay_hang: '📦 Chờ ĐVVC lấy hàng',
      dang_giao: 'Đang giao hàng',
      hoan_thanh: 'Hoàn thành',
      da_huy: 'Đã hủy',
      yeu_cau_tra_hang: '⏳ Chờ Duyệt Trả Hàng',
      tra_hang: '↩️ Đã Hoàn Tiền',
      tu_choi_tra_hang: '❌ Từ Chối Trả Hàng'
    };
    return map[trangThai] || trangThai;
  }

  layMauTrangThai(trangThai: string): string {
    switch (trangThai) {
      case 'cho_xu_ly': return 'processing';
      case 'cho_lay_hang': return 'cyan';
      case 'dang_giao': return 'warning';
      case 'hoan_thanh': return 'success';
      case 'da_huy': return 'error';
      case 'yeu_cau_tra_hang': return 'magenta';
      case 'tra_hang': return 'purple';
      case 'tu_choi_tra_hang': return 'error';
      default: return 'default';
    }
  }
}
