# Tasks: RM-006 — Quản Lý Đơn Hàng & Đơn hàng của tôi

**Input**: `/specs/006-rm-006-quan-ly-don-hang/` | **Status**: Completed (v2 Seller Upgrade) | **Branch**: `006-rm-006-quan-ly-don-hang`

---

## Phase 1: Backend & Buyer Order Lifecycle (Đã hoàn thành)
- [x] T001 Cài đặt `HuyDonHangAsync` hoàn kho, trừ Escrow và hoàn tiền Ví KDpay (`HoanTienHuyDonAsync`).
- [x] T002 Chặn Buyer tự hủy khi đơn ở trạng thái `dang_giao` hoặc đang trả hàng.
- [x] T003 Cài đặt `XacNhanDaNhanHangAsync` chuyển `hoan_thanh`, gắn cờ `DaQuyetToan` và quyết toán Escrow sang Ví Shop.
- [x] T004 Cập nhật `DonHangCuaToiComponent` chỉ hiển thị nút Hủy Đơn Hàng khi `dh.trangThai === 'cho_xu_ly'`.

## Phase 2: Nâng cấp Quản lý Đơn hàng Seller `/seller/don-hang` (v2)
- [x] T005 [Backend] Trong `DonHangAppService.DoiTrangThaiAsync`, chặn chuyển trạng thái ngược đối với đơn đã `hoan_thanh`, `da_huy` hoặc `tra_hang`.
- [x] T006 [Frontend] Nâng cấp `SellerDonHangComponent`: thêm 6 tab trạng thái có badge đếm số lượng và hỗ trợ `?tab=...` từ URL.
- [x] T007 [Frontend] Thêm ô tìm kiếm nhanh theo Mã đơn / Tên khách / SĐT trên `/seller/don-hang`.
- [x] T008 [Frontend] Thêm Modal Chi tiết đơn hàng & nút In phiếu giao hàng (`window.print()`) cho Seller.


## KDExpress · Phạm vi bổ sung

- [ ] Tách trạng thái đơn, vận chuyển, thanh toán, COD, đối soát và trả hàng. Hiển thị hành trình có thời gian, lần giao và nhánh hoàn. Khách chỉ đọc sự kiện công khai của mình.
- [ ] Kiểm tra các ca nghiệm thu liên quan và cập nhật checklist chung. [Mục 01](../../docs/kdexpress-checklist.md#k01) · [Mục 02](../../docs/kdexpress-checklist.md#k02)
