# Tasks: RM-018 — Phân Quyền 7 Vai Trò RBAC, Giám Sát Sàn & Phủ Spec Đầy Đủ

**Input**: `/specs/018-rm-018-phan-quyen-giam-sat-san/` | **Status**: Completed | **Branch**: `018-rm-018-phan-quyen-giam-sat-san`

---

## Phase 1: Backend Supervision & Carrier Partner Management
- [x] T001 Tách quyền kiểm duyệt sản phẩm Admin (chặn sửa sản phẩm Shop trong `SanPhamAppService.UpdateAsync`, thêm `GetAdminAllListAsync` và `KhoiPhucSanPhamAsync`).
- [x] T002 Bổ sung giám sát tài chính Escrow (`GetAdminFinancialSummaryAsync`), lọc theo Shop và Nhật ký kiểm toán đơn hàng (`GetNhatKyDonHangAsync`).
- [x] T003 Bổ sung `GetAllCarriersForAdminAsync` & `AdminToggleCarrierStatusAsync` trên `NhanVienVanChuyenAppService` cùng migration `Added_Shop_And_Order_AuditLog`.

## Phase 2: Frontend Supervision UI & RBAC Separation
- [x] T004 Xây dựng màn hình `AdminVanChuyenComponent` (`/admin/van-chuyen`), cập nhật `SanPhamComponent` (`/admin/san-pham`) và `DonHangComponent` (`/admin/don-hang`).
- [x] T005 Sửa `dangXuat(khongChuyenHuong = true)` trên `/van-chuyen` & `/shipper`, bỏ nút chuyển về sàn, bổ sung `effect()` reset `SellerStateService` khi đổi user.

## Phase 3: Full Role Unit Specs (47/47 `.spec.ts`) & Tài liệu Cấu trúc
- [x] T006 Viết 6 file `.spec.ts` còn thiếu (`xac-thuc.guard.spec.ts`, `xac-thuc.service.spec.ts`, `seller-state.service.spec.ts`, `xac-thuc.interceptor.spec.ts`, `thong-bao.service.spec.ts`, `gemini.service.spec.ts`).
- [x] T007 Bổ sung test case theo từng Role vào `khung-seller.component.spec.ts`, `khung-khach-hang.component.spec.ts`, `don-hang.component.spec.ts`, `van-chuyen-portal.component.spec.ts`, `shipper-app.component.spec.ts`.
- [x] T008 Đồng bộ `README.md`, `CAU_TRUC_THU_MUC.md` và `docs/roadmap.md` với toàn bộ cấu trúc cây thư mục thực tế.


## KDExpress · Phạm vi bổ sung

- [ ] Ràng buộc theo ID bưu cục, shop và nhiệm vụ. Không dựa riêng vào tên hãng. Chặn người nộp tự duyệt và truy cập chéo đơn, ảnh, báo cáo, API và kênh thời gian thực.
- [ ] Kiểm tra các ca nghiệm thu liên quan và cập nhật checklist chung. [Mục 01](../../docs/kdexpress-checklist.md#k01) · [Mục 12](../../docs/kdexpress-checklist.md#k12)

Đã kiểm tra quyền truy cập sổ tài chính và ảnh lấy hàng mới. Chưa chuyển đổi ảnh cũ. [Bằng chứng ngày 31/12](../../docs/kdexpress-checklist.md#kd3112).
