# Feature Specification: RM-018 — Phân Quyền 7 Vai Trò RBAC, Giám Sát Sàn & Đối Tác ĐVVC

**Feature Branch**: `018-rm-018-phan-quyen-giam-sat-san` | **RM ID**: `RM-018` | **Status**: Completed  
**Mục tiêu:** Chuẩn hóa ma trận phân quyền đầy đủ 7 vai trò (`Guest`, `Buyer`, `Shop Owner`, `Shop Staff`, `CarrierLead`, `CarrierShipper`, `Platform Admin`), hoàn thiện phân hệ Giám sát Sàn cho Admin và phủ 100% unit spec kiểm thử phân quyền trên Frontend.

---

## 1. Ma Trận Phân Quyền Đầy Đủ Các Vai Trò (7 Roles RBAC)

| Vai trò (Role) | Mã / Claim Hệ thống | Cổng Truy Cập Chính | Route Guards Bảo Vệ | Quyền Hạn Cốt Lõi | Vùng Cấm / Chặn Chéo |
|---|---|---|---|---|---|
| **Guest** (Khách vãng lai) | Chưa đăng nhập | `/cua-hang`, `/san-pham/:id`, `/shop/:slug`, `/dang-nhap` | `buyerPortalGuard` (cho qua) | Xem sản phẩm, tìm kiếm, xem đánh giá, dùng Chatbot AI | Bị đẩy về `/dang-nhap` khi vào `/don-hang-cua-toi`, `/tai-khoan`, `/vi-kdpay`, `/seller/*`, `/admin/*` |
| **Buyer** (Khách mua hàng) | `vaiTro = 'khach_hang'` | `/cua-hang`, `/gio-hang`, `/thanh-toan`, `/don-hang-cua-toi`, `/vi-kdpay`, `/tai-khoan` | `buyerPortalGuard`, `khachHangGuard`, `sellerGuard` (để đăng ký mở shop) | Mua hàng, áp Voucher, thanh toán COD/VietQR/KDpay, hủy đơn khi chờ xử lý, xác nhận nhận hàng, đổi trả 7 ngày, đánh giá 1-5★, rút tiền 3 tầng, đăng ký mở gian hàng | Bị chặn khỏi `/admin/*` (`adminGuard`), không gọi được API Admin/ĐVVC |
| **Shop Owner** (Chủ gian hàng) | `CuaHang.ChuSoHuuId == userId` (`VaiTroTrongShop = 'Owner'`) | `/seller/tong-quan`, `/seller/san-pham`, `/seller/don-hang`, `/seller/voucher`, `/seller/danh-gia`, `/seller/nhan-vien`, `/seller/vi-tien`, `/seller/cai-dat`, `/vi-kdpay` | `sellerGuard`, `ownerGuard`, `khachHangGuard`, `buyerPortalGuard` | Toàn quyền quản lý kho SP shop, xử lý đơn hàng, phát hành voucher shop, trả lời đánh giá, tạo/khóa/xóa `ShopStaff`, đối soát Ví Escrow & cài đặt ngân hàng; vẫn mua sắm shop khác (bị chặn tự mua SP của chính shop mình) | Bị chặn khỏi `/admin/*`; không tự xác nhận giao thành công thay Shipper |
| **Shop Staff** (Nhân viên Shop) | Role `ShopStaff` (`NhanVienCuaHang.VaiTro = 'Staff'`) | `/seller/tong-quan`, `/seller/don-hang`, `/seller/san-pham`, `/seller/danh-gia`, `/seller/voucher` | `sellerGuard` (qua), `ownerGuard` (chặn), `khachHangGuard` (chặn), `buyerPortalGuard` (chặn) | Xử lý đơn hàng (ghi `NguoiXuLy`), xuất CSV ĐVVC, thêm/sửa SP & tồn kho, phản hồi đánh giá, xem voucher, tự đổi mật khẩu | Cấm `/seller/vi-tien`, `/seller/nhan-vien`, `/seller/cai-dat`, cấm xóa SP, cấm ra `/cua-hang` mua sắm hoặc dùng `/vi-kdpay` |
| **CarrierLead** (Trưởng bưu cục ĐVVC) | Role `CarrierLead` (`NhanVienVanChuyen`) | `/van-chuyen` | Tự quản lý phiên trên `/van-chuyen`; bị chặn tại `sellerGuard`, `khachHangGuard`, `buyerPortalGuard`, `adminGuard` | Đăng ký bưu cục ĐVVC, import CSV tạo vận đơn hàng loạt, tạo/khóa/mở/đổi mật khẩu/xóa Shipper thuộc bưu cục, gán Shipper cho đơn, xem/in tem phiếu `CODE128` | Cấm mua bán trên sàn (`/cua-hang`, `/seller`, `/vi-kdpay`), đăng xuất giữ tại cổng `/van-chuyen` |
| **CarrierShipper** (Tài xế giao nhận ĐVVC) | Role `CarrierShipper` (`NhanVienVanChuyen`) | `/shipper` | Tự quản lý phiên Mobile trên `/shipper`; bị chặn tại `sellerGuard`, `khachHangGuard`, `buyerPortalGuard`, `adminGuard` | Xem kiện chờ lấy & đang giao, quét mã `CODE128`/QR xác nhận lấy hàng (`PICKED_UP`), giao thành công kèm ảnh POD (`DELIVERED` -> quyết toán Escrow), báo giao lỗi/hoàn hàng (`RETRY_DELIVERY`/`DELIVERY_FAILED`), nộp tiền COD | Không thấy Shipper khác, không tạo tài khoản Shipper, cấm vào sàn/Seller/Admin |
| **Platform Admin** (Quản trị viên sàn) | Role `admin` (`vaiTro = 'admin'`) | `/admin/tong-quan`, `/admin/danh-muc`, `/admin/gian-hang`, `/admin/san-pham`, `/admin/don-hang`, `/admin/van-chuyen`, `/admin/voucher`, `/admin/rut-tien`, `/admin/tai-khoan` | `adminGuard`; bị chặn ở `sellerGuard`, `khachHangGuard` | Phê duyệt/khóa Shop & chỉnh `%` hoa hồng, duyệt/khôi phục SP vi phạm (không sửa giá/tồn kho thay Shop), giám sát toàn bộ đơn hàng & Timeline Audit Log, quản lý/khóa tài khoản đối tác ĐVVC, duyệt rút tiền `>= 50M`, quản lý danh mục/voucher sàn/tài khoản | Cấm tham gia mua sắm (`khachHangGuard`) hoặc mở gian hàng (`sellerGuard`) để đảm bảo trung lập nền tảng |

---

## 2. User Stories Bổ Sung & Kiểm Định Tách Quyền

### US1 — Kiểm Duyệt Sản Phẩm Đúng Vai Trò (`/admin/san-pham`)
- **Tách quyền Admin vs Shop:** Platform Admin chỉ đóng vai trò **kiểm duyệt, gỡ/ẩn sản phẩm vi phạm (`DeleteAsync`) và khôi phục (`KhoiPhucSanPhamAsync`)**, lọc theo Gian hàng (`shopFilterControl`) và trạng thái (`active`/`hidden`); Backend chặn `SanPhamAppService.UpdateAsync` nếu tài khoản Admin cố chỉnh sửa thông tin sản phẩm thuộc quyền sở hữu của Shop.

### US2 — Giám Sát Đơn Hàng & Nhật Ký Kiểm Toán Toàn Sàn (`/admin/don-hang`)
- Hiển thị đầy đủ đơn hàng các gian hàng, bộ lọc theo **Gian hàng** + **Trạng thái**, đối soát dòng tiền Escrow/hoa hồng và mở Timeline `NhatKyHoatDongShop` để truy vết toàn bộ lịch sử thao tác từ Shop Owner, Shop Staff đến ĐVVC.

### US3 — Quản Lý Đối Tác Vận Chuyển Toàn Sàn (`/admin/van-chuyen`)
- Cho phép Admin xem toàn bộ `CarrierLead` và `CarrierShipper` qua API `carriers-for-admin`, lọc theo vai trò/đơn vị vận chuyển/trạng thái và khóa hoặc mở khóa tài khoản ĐVVC vi phạm (`adminToggleCarrierStatus`).

### US4 — Phủ Đầy Đủ Test Spec Tất Cả Vai Trò (47/47 Spec Angular)
- Viết bổ sung toàn bộ unit spec cho **RBAC Guards (`xac-thuc.guard.spec.ts`)**, **Auth & Role Service (`xac-thuc.service.spec.ts`)**, **Seller State (`seller-state.service.spec.ts`)**, **Auth HTTP Interceptor (`xac-thuc.interceptor.spec.ts`)**, **Toast (`thong-bao.service.spec.ts`)**, **AI (`gemini.service.spec.ts`)** và các kịch bản chuyên biệt từng role trong component spec.

## Mở rộng KDExpress · Chưa nghiệm thu

Ràng buộc theo ID bưu cục, shop và nhiệm vụ. Không dựa riêng vào tên hãng. Chặn người nộp tự duyệt và truy cập chéo đơn, ảnh, báo cáo, API và kênh thời gian thực.

[Mục 01](../../docs/kdexpress-checklist.md#k01) · [Mục 12](../../docs/kdexpress-checklist.md#k12) · [Các việc cần làm](tasks.md)

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-018 — Phân quyền và giám sát**

Buyer, owner, ShopStaff, admin, CarrierLead, CarrierShipper; PICKUP/DELIVERY là nhiệm vụ shipper. Owner có quyền buyer; carrier không thấy hoa hồng/shop thực nhận hoặc được tự trả shop.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
Application.Contracts/Permissions; angular/src/app/he-thong/bao-ve

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
