# 🛒 Hệ Thống Sàn Thương Mại Điện Tử Đa Gian Hàng, Ví KDpay & Vận Chuyển KDExpress (`testtttt88`)

> **Giải pháp Multi-vendor Marketplace hoàn chỉnh** tích hợp **Cổng Ví Điện Tử KDpay** và **Hệ thống Vận Chuyển KDExpress (Web Bưu Cục + App Shipper Mobile)**.  
> **Công nghệ:** ASP.NET Core ABP Framework (DDD 4 Tầng) + Angular 18+ (Standalone + Signals) + SQL Server + Google Gemini AI

---

## 🌟 TỔNG QUAN HỆ THỐNG

Hệ thống được thiết kế tách biệt rõ ràng theo từng phân hệ và vai trò thực tế:

1. **Cổng Khách Hàng (`/cua-hang`, `/gio-hang`, `/thanh-toan`, `/don-hang-cua-toi`):**
   - Mua sắm đa gian hàng, tìm kiếm & lọc danh mục cây cha-con, áp mã giảm giá (Voucher Sàn + Voucher Shop), đặt hàng tách đơn (**Split Order**: `DonHangTong` -> nhiều `DonHang` theo từng Shop), thanh toán COD / VietQR / Ví KDpay, xử lý xung đột tồn kho (`AbpDbConcurrencyException`), đổi trả/hoàn tiền trong 7 ngày, đánh giá sản phẩm kèm ảnh, thông báo thời gian thực và **Gemini AI Chatbot**.
2. **Kênh Người Bán (`/seller` — Phân quyền 2 tầng `Owner` & `ShopStaff`):**
   - **Chủ Shop (`Owner`):** Toàn quyền quản lý sản phẩm, đơn hàng, voucher, đánh giá, **Nhân viên Shop (`/seller/nhan-vien`)**, **Ví Doanh Thu & Đối soát Escrow (`/seller/vi-tien`)**, và cài đặt ngân hàng (`/seller/cai-dat`).
   - **Nhân viên Shop (`ShopStaff`):** Tài khoản nội bộ chuyên biệt (bị chặn khỏi sàn mua sắm & ví cá nhân/ví Shop), xử lý đơn hàng (ghi nhận `NguoiXuLy`), tạo vận đơn/xuất CSV, in phiếu, quản lý kho (không được xóa sản phẩm), trả lời đánh giá và tự đổi mật khẩu đồng bộ về cho Chủ Shop.
3. **Cổng Quản Trị Sàn (`/admin`):**
   - Phê duyệt / tạm khóa gian hàng, cấu hình hoa hồng sàn, quản lý cây danh mục, voucher toàn sàn, giám sát toàn bộ đơn hàng và duyệt rút tiền cấp 3 (> 50 triệu VNĐ).
4. **Cổng Ví Điện Tử KDpay (`/vi-kdpay`):**
   - Kích hoạt ví, mã PIN 6 số, nạp tiền, thanh toán đơn hàng, hoàn tiền tự động khi hủy/trả hàng và **quy trình rút tiền 3 tầng bảo mật** (PIN < 10M, PIN + OTP Email 10M–50M, Admin duyệt > 50M).
5. **Hệ Thống Vận Chuyển Độc Lập KDExpress (`/van-chuyen` & `/shipper`):**
   - **Web Trưởng Bưu Cục (`/van-chuyen` — Role `CarrierLead`):** Đăng ký/đăng nhập bưu cục (`J&T Express`, `GHN`, `Viettel Post`), import file CSV từ Shop để cấp mã vận đơn hàng loạt, quản lý & điều phối tài xế Shipper, in/tải tem phiếu gửi hàng chuẩn **CODE128** (`jsbarcode`).
   - **App Shipper Mobile (`/shipper` — Role `CarrierShipper`):** Giao diện điện thoại 4 tab (**Lấy hàng**, **Quét mã**, **Giao hàng**, **Thu hộ COD**), quét mã vạch `CODE128` / QR liên tục qua camera (`html5-qrcode` + Web Audio API + chống quét đúp 2s + quét ảnh tem), xem Bill chi tiết, chụp ảnh bằng chứng giao hàng (**POD**), xử lý giao thất bại (hẹn giao lại / hoàn hàng tự hoàn kho & hoàn tiền), và nộp tiền mặt COD cuối ngày.

---

## 🛠️ KIẾN TRÚC & CÔNG NGHỆ

```text
[ Angular 18+ Standalone + Signals ] <---> [ ASP.NET Core ABP Web API ] <---> [ SQL Server ]
  ├── Client / Buyer Portal (/)                    ├── Domain (Entities, Managers)
  ├── Seller Center (/seller)                      ├── Application.Contracts (DTOs, Interfaces)
  ├── Admin Portal (/admin)                        ├── Application (AppServices, RBAC)
  ├── KDpay Wallet (/vi-kdpay)                     └── EntityFrameworkCore (DbContext, Migrations)
  └── KDExpress (/van-chuyen, /shipper)
```

- **Backend (ASP.NET Core ABP Framework — DDD 4 tầng):**
  - Toàn bộ thực thể nghiệp vụ kế thừa `FullAuditedAggregateRoot<Guid>` (Audit Log + Soft Delete).
  - Logic bất biến & đối soát nằm trong Domain Managers (`SanPhamManager`, `DonHangManager`, `ViCuaHangManager`, `ViKDpayManager`, `DanhGiaManager`).
  - Bảo mật tách quyền nghiêm ngặt theo Role (`admin`, `ShopStaff`, `CarrierLead`, `CarrierShipper`) và ném `UserFriendlyException` chuẩn hóa.
- **Frontend (Angular 18+ Standalone):**
  - **Angular Signals** (`signal`, `computed`, `effect`) kết hợp RxJS, **Reactive Forms**, không dùng `any`.
  - Route Guards: `adminGuard`, `sellerGuard`, `ownerGuard`, `khachHangGuard`, `buyerPortalGuard`.
  - Thư viện chuyên dụng: `ng-zorro-antd`, `@google/genai`, `jsbarcode`, `html5-qrcode`.

---

## 📋 DANH MỤC 17 PHÂN HỆ (SPEC-KIT & ROADMAP)

Toàn bộ tài liệu đặc tả đầy đủ 7 file (`spec.md`, `plan.md`, `tasks.md`, `data-model.md`, `research.md`, `quickstart.md`, `analysis.md`) cho từng phân hệ nằm trong thư mục `specs/` và được tổng hợp tại [docs/roadmap.md](docs/roadmap.md):

| Mã RM | Phân hệ | Thư mục Spec | Trạng thái |
| :--- | :--- | :--- | :--- |
| **RM-001** | Đăng nhập & Đăng ký | [`specs/001-rm-001-dang-nhap`](specs/001-rm-001-dang-nhap/spec.md) | ✅ Xong |
| **RM-002** | Khung giao diện & Bộ lọc phân quyền | [`specs/002-rm-002-khung-giao-dien`](specs/002-rm-002-khung-giao-dien/spec.md) | ✅ Xong |
| **RM-003** | Cửa hàng & Danh mục sản phẩm | [`specs/003-rm-003-cua-hang`](specs/003-rm-003-cua-hang/spec.md) | ✅ Xong |
| **RM-004** | Quản lý Sản phẩm (CRUD & Upload) | [`specs/004-rm-004-quan-ly-san-pham`](specs/004-rm-004-quan-ly-san-pham/spec.md) | ✅ Xong |
| **RM-005** | Giỏ hàng, Voucher & Split Order | [`specs/005-rm-005-gio-hang`](specs/005-rm-005-gio-hang/spec.md) | ✅ Xong |
| **RM-006** | Quản lý Đơn hàng & Đơn hàng của tôi | [`specs/006-rm-006-quan-ly-don-hang`](specs/006-rm-006-quan-ly-don-hang/spec.md) | ✅ Xong |
| **RM-007** | Tổng quan Báo cáo & Trợ lý ảo AI | [`specs/007-rm-007-tong-quan-ai`](specs/007-rm-007-tong-quan-ai/spec.md) | ✅ Xong |
| **RM-008** | Kênh Người Bán & Quản lý Gian hàng | [`specs/008-rm-008-kenh-nguoi-ban`](specs/008-rm-008-kenh-nguoi-ban/spec.md) | ✅ Xong |
| **RM-009** | Ví Doanh Thu & Đối Soát Escrow Shop | [`specs/009-rm-009-vi-tien-escrow`](specs/009-rm-009-vi-tien-escrow/spec.md) | ✅ Xong |
| **RM-010** | Yêu Cầu Trả Hàng & Hoàn Tiền | [`specs/010-rm-010-tra-hang-hoan-tien`](specs/010-rm-010-tra-hang-hoan-tien/spec.md) | ✅ Xong |
| **RM-011** | Đánh Giá & Nhận Xét Sản Phẩm | [`specs/011-rm-011-danh-gia-san-pham`](specs/011-rm-011-danh-gia-san-pham/spec.md) | ✅ Xong |
| **RM-012** | Hệ Thống Thông Báo Đa Kênh | [`specs/012-rm-012-he-thong-thong-bao`](specs/012-rm-012-he-thong-thong-bao/spec.md) | ✅ Xong |
| **RM-013** | Quản Trị Hệ Thống Sàn (Admin) | [`specs/013-rm-013-quan-tri-san-admin`](specs/013-rm-013-quan-tri-san-admin/spec.md) | ✅ Xong |
| **RM-014** | Cổng Ví Điện Tử KDpay & Rút Tiền 3 Tầng | [`specs/014-rm-014-vi-kdpay`](specs/014-rm-014-vi-kdpay/spec.md) | ✅ Xong |
| **RM-015** | Vận Đơn J&T & Xử Lý Đơn Hàng Hàng Loạt | [`specs/015-rm-015-van-don-hang-loat`](specs/015-rm-015-van-don-hang-loat/spec.md) | ✅ Xong |
| **RM-016** | Phân Quyền Nhân Viên Shop (Owner & Staff) | [`specs/016-rm-016-nhan-vien-shop`](specs/016-rm-016-nhan-vien-shop/spec.md) | ✅ Xong |
| **RM-017** | KDExpress Portal & App Shipper Mobile | [`specs/017-rm-017-app-shipper`](specs/017-rm-017-app-shipper/spec.md) | ✅ Xong |

---

## 📁 CẤU TRÚC THƯ MỤC DỰ ÁN

```text
testtttt88/
├── angular/                                  # Frontend Angular 18+
│   └── src/app/
│       ├── admin/                            # Cổng Quản trị Sàn (/admin)
│       ├── auth/                             # Đăng nhập & Đăng ký (/dang-nhap)
│       ├── client/                           # Cổng Khách hàng & Ví KDpay (/cua-hang, /vi-kdpay)
│       ├── components/chat-bot/              # Widget Trợ lý Gemini AI
│       ├── he-thong/                         # Services, Guards RBAC, Helpers
│       ├── seller/                           # Kênh Người Bán (/seller/*, /seller/nhan-vien)
│       ├── shared/                           # Models & Components dùng chung
│       └── van-chuyen/                       # Cổng KDExpress (/van-chuyen) & App Shipper (/shipper)
├── aspnet-core/                              # Backend ASP.NET Core ABP
│   └── src/
│       ├── testtttt88.Domain/                # Entities & Domain Managers
│       ├── testtttt88.Application.Contracts/ # DTOs & AppService Interfaces
│       ├── testtttt88.Application/           # AppServices & Business Logic
│       ├── testtttt88.EntityFrameworkCore/   # DbContext & EF Core Migrations
│       ├── testtttt88.HttpApi/               # Controllers (Upload...)
│       └── testtttt88.HttpApi.Host/          # API Host & Swagger UI
├── docs/roadmap.md                           # Lộ trình 17 phân hệ RM-001 -> RM-017
├── specs/                                    # Bộ tài liệu Spec-Kit 001 -> 017
└── AGENTS.md                                 # Quy chuẩn kiến trúc bắt buộc
```

---

## ⚡ HƯỚNG DẪN CÀI ĐẶT & CHẠY ỨNG DỤNG

### 1. Cập nhật Database & Khởi chạy Backend
```bash
cd aspnet-core/src/testtttt88.EntityFrameworkCore
dotnet ef database update

cd ../testtttt88.HttpApi.Host
dotnet run
```
- **API & Swagger UI:** `https://localhost:44351/swagger`

### 2. Cài đặt & Khởi chạy Frontend
```bash
cd angular
npm install --legacy-peer-deps
npm start
```
- **Sàn Mua Sắm & Seller & Admin:** `http://localhost:4200`
- **Cổng Bưu Cục KDExpress (`CarrierLead`):** `http://localhost:4200/van-chuyen`
- **App Điện Thoại Shipper (`CarrierShipper`):** `http://localhost:4200/shipper`
