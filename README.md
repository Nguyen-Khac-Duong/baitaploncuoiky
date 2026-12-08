# 🛒 Hệ Thống Sàn Thương Mại Điện Tử Đa Gian Hàng, Ví KDpay & Vận Chuyển KDExpress (`testtttt88`)

> **Giải pháp Multi-vendor Marketplace hoàn chỉnh** tích hợp **Cổng Ví Điện Tử KDpay (Rút tiền 3 tầng)** và **Hệ thống Vận Chuyển KDExpress (Web Bưu Cục + App Shipper Mobile)**.  
> **Công nghệ:** ASP.NET Core 10 + ABP Framework (DDD 4 Tầng) · Angular 18+ (Standalone + Signals) · SQL Server · OpenIddict OAuth · Google Gemini AI · Vitest (`47/47` Spec)

---

## 🌟 TỔNG QUAN 6 PHÂN HỆ CHÍNH

1. **Cổng Khách Hàng (`/cua-hang`, `/gio-hang`, `/thanh-toan`, `/don-hang-cua-toi`, `/tai-khoan`, `/shop/:slug`):**
   - Mua sắm đa gian hàng, tìm kiếm & lọc danh mục cây cha-con, xem trang gian hàng riêng theo `slug`, áp mã giảm giá (**Voucher Sàn + Voucher Shop**).
   - Đặt hàng tách đơn tự động (**Split Order**: `DonHangTong` $\rightarrow$ nhiều `DonHang` theo từng Shop), 3 phương thức thanh toán (**COD**, **VietQR**, **Ví KDpay**), xử lý xung đột tồn kho (`AbpDbConcurrencyException`), hủy đơn hoàn tiền tự động, đổi trả trong 7 ngày, đánh giá 1–5★ kèm ảnh, thông báo `buyer` và **Gemini AI Chatbot**.
2. **Kênh Người Bán (`/seller` — Phân quyền 2 tầng `Owner` & `ShopStaff`):**
   - **Chủ Shop (`Owner`):** Toàn quyền quản lý kho hàng, đơn hàng, voucher shop, đánh giá, **Nhân viên Shop (`/seller/nhan-vien`)**, **Ví Doanh Thu & Đối soát Escrow (`/seller/vi-tien`)**, và cài đặt ngân hàng thụ hưởng (`/seller/cai-dat`).
   - **Nhân viên Shop (`ShopStaff`):** Tài khoản vận hành độc lập (bị chặn khỏi `/cua-hang`, `/vi-kdpay`, `/seller/vi-tien`, `/seller/nhan-vien`, `/seller/cai-dat`), xử lý đơn hàng (ghi vết `NguoiXuLy`), xuất file CSV gửi ĐVVC, thêm/sửa sản phẩm (không được xóa), trả lời đánh giá và tự đổi mật khẩu.
3. **Cổng Quản Trị Sàn (`/admin` — Role `admin`):**
   - Phê duyệt/khóa gian hàng & điều chỉnh `%` hoa hồng (`/admin/gian-hang`).
   - **Kiểm duyệt Sản phẩm (`/admin/san-pham`):** Lọc theo Gian hàng/trạng thái, gỡ ẩn sản phẩm vi phạm hoặc khôi phục (tách quyền không chỉnh sửa trực tiếp hàng của Shop).
   - **Giám sát Đơn hàng & Audit Log (`/admin/don-hang`):** Lọc theo Gian hàng, đối soát tài chính Escrow, xem Timeline nhật ký thao tác (`NhatKyHoatDongShop`).
   - **Quản lý Đối tác ĐVVC (`/admin/van-chuyen`):** Xem & khóa/mở tài khoản `CarrierLead` / `CarrierShipper`.
   - Quản lý cây danh mục (`/admin/danh-muc`), Voucher sàn (`/admin/voucher`), Duyệt lệnh rút tiền `>= 50M` (`/admin/rut-tien`), Quản lý tài khoản (`/admin/tai-khoan`).
4. **Cổng Ví Điện Tử KDpay (`/vi-kdpay`):**
   - Kích hoạt ví tường minh, mã PIN 6 số (chống brute-force khóa 5 phút nếu sai 5 lần), nạp tiền VietQR, hoàn tiền hủy/trả đơn và **quy trình rút tiền 3 tầng bảo mật**: `< 10M` (PIN), `10M–<50M` (PIN + Email OTP Gmail SMTP), `>= 50M` hoặc vượt hạn mức ngày (PIN + Email OTP $\rightarrow$ Admin duyệt).
5. **Hệ Thống Vận Chuyển Độc Lập KDExpress (`/van-chuyen` & `/shipper`):**
   - **Web Trưởng Bưu Cục (`/van-chuyen` — Role `CarrierLead`):** Đăng ký/đăng nhập bưu cục (`J&T Express`, `GHN`, `Viettel Post`), import CSV cấp mã vận đơn hàng loạt, tạo/khóa/mở/cấp lại mật khẩu Shipper, điều phối Shipper cho đơn, in tem phiếu `CODE128` (`jsbarcode`).
   - **App Shipper Mobile (`/shipper` — Role `CarrierShipper`):** Mobile shell 4 tab (`Lấy hàng`, `Quét mã`, `Giao hàng`, `Thu hộ COD`), quét mã vạch `CODE128`/QR (`html5-qrcode` + Web Audio API + chống quét đúp 2s + quét ảnh tem), chụp ảnh bằng chứng giao hàng (**POD**), báo hẹn giao lại (`RETRY_DELIVERY`) hoặc hoàn hàng (`DELIVERY_FAILED`), và nộp tiền mặt COD cuối ngày (`NopTienCodAsync`).
6. **Hệ Thống Kiểm Thử & Spec-Kit (`47/47` Angular Unit Spec + `18` Spec-Kit RM-001..RM-018):**
   - Toàn bộ 47/47 unit spec Angular (41 Component + 6 Guard/Service/Interceptor) kiểm thử đầy đủ ma trận phân quyền 7 vai trò tại [`xac-thuc.guard.spec.ts`](angular/src/app/he-thong/bao-ve/xac-thuc.guard.spec.ts) và [`xac-thuc.service.spec.ts`](angular/src/app/he-thong/dich-vu/xac-thuc.service.spec.ts).

---

## 🔐 MA TRẬN PHÂN QUYỀN ĐẦY ĐỦ 7 VAI TRÒ (RBAC)

| Vai trò | Định danh / Claim | Route Được Phép | Route Guards (`xac-thuc.guard.ts`) | Quyền Chính & Tách Quyền |
| :--- | :--- | :--- | :--- | :--- |
| **Guest** (Khách vãng lai) | Chưa có Token | `/cua-hang`, `/san-pham/:id`, `/shop/:slug`, `/dang-nhap`, `/dang-ky` | `buyerPortalGuard` | Xem sản phẩm, đánh giá, Chatbot AI; bị đẩy về `/dang-nhap` ở mọi route yêu cầu đăng nhập |
| **Buyer** (Khách hàng) | `vaiTro = 'khach_hang'` | `/cua-hang`, `/gio-hang`, `/thanh-toan`, `/don-hang-cua-toi`, `/vi-kdpay`, `/tai-khoan`, `/seller/dang-ky` | `buyerPortalGuard`, `khachHangGuard`, `sellerGuard` | Mua sắm, áp voucher, thanh toán, đổi trả, đánh giá, dùng Ví KDpay, đăng ký mở gian hàng; bị chặn khỏi `/admin/*` |
| **Shop Owner** (Chủ Shop) | `CuaHang.ChuSoHuuId == userId` (`Owner`) | `/seller/*` (đầy đủ 9 màn), `/vi-kdpay`, cổng mua sắm (shop khác) | `sellerGuard`, `ownerGuard`, `khachHangGuard`, `buyerPortalGuard` | Quản lý SP, đơn hàng, voucher, nhân viên `Staff`, Ví Escrow, cài đặt ngân hàng; chặn tự mua SP shop mình |
| **Shop Staff** (Nhân viên Shop) | Role `ShopStaff` (`Staff`) | `/seller/tong-quan`, `/seller/don-hang`, `/seller/san-pham`, `/seller/danh-gia`, `/seller/voucher` | `sellerGuard` (qua), `ownerGuard` / `khachHangGuard` / `buyerPortalGuard` (chặn) | Xử lý đơn (ghi `NguoiXuLy`), xuất CSV ĐVVC, sửa kho SP, trả lời đánh giá; **cấm** xóa SP, xem ví/nhân sự/cài đặt và mua sắm |
| **CarrierLead** (Trưởng bưu cục) | Role `CarrierLead` | `/van-chuyen` | Tự xác thực tại cổng `/van-chuyen`; bị chặn ở `sellerGuard`, `khachHangGuard`, `buyerPortalGuard`, `adminGuard` | Nhập CSV cấp vận đơn, quản lý đội Shipper, gán đơn, in tem `CODE128`; đăng xuất giữ tại `/van-chuyen` |
| **CarrierShipper** (Tài xế) | Role `CarrierShipper` | `/shipper` | Tự xác thực tại app `/shipper`; bị chặn ở `sellerGuard`, `khachHangGuard`, `buyerPortalGuard`, `adminGuard` | Quét lấy hàng, giao hàng POD, báo giao lỗi/hoàn hàng, nộp COD; đăng xuất giữ tại `/shipper` |
| **Platform Admin** (Quản trị sàn) | Role `admin` | `/admin/*` (9 phân hệ quản trị & giám sát), xem `/cua-hang` chế độ giám sát | `adminGuard`; bị chặn ở `sellerGuard`, `khachHangGuard` | Duyệt Shop/Hoa hồng, gỡ/khôi phục SP, giám sát đơn & Audit Log, khóa ĐVVC, duyệt rút `>= 50M`; **cấm** mua/bán hoặc tự sửa SP của Shop |

---

## 🛠️ KIẾN TRÚC & CÔNG NGHỆ

```text
[ Angular 18+ Standalone + Signals ] <---> [ ASP.NET Core 10 + ABP Web API ] <---> [ SQL Server ]
  ├── Buyer Portal (/cua-hang, /gio-hang)          ├── Domain (Entities, Domain Managers, Seeders)
  ├── Seller Center (/seller/*)                    ├── Application.Contracts (DTOs, Interfaces, Permissions)
  ├── Admin Supervision (/admin/*)                 ├── Application (AppServices, RBAC, ObjectMapper)
  ├── KDpay Wallet (/vi-kdpay)                     └── EntityFrameworkCore (DbContext, 19 Migrations)
  └── KDExpress (/van-chuyen, /shipper)
```

- **Backend (`aspnet-core`):** Tuân thủ DDD 4 tầng chuẩn ABP Framework (`FullAuditedAggregateRoot<Guid>`, Logic bất biến nằm ở `*Manager`, lỗi nghiệp vụ ném `UserFriendlyException`, phân quyền qua `[Authorize]` & vai trò thực tế).
- **Frontend (`angular`):** Angular 18+ Standalone Components (`ng-zorro-antd`), quản lý state bằng Signals (`signal`, `computed`, `effect`), Reactive Forms, kỷ luật TypeScript không `any`, thư viện bổ trợ `jsbarcode`, `html5-qrcode`, `@google/genai`.

---

## 📋 DANH MỤC 18 PHÂN HỆ (SPEC-KIT & ROADMAP)

Toàn bộ bộ tài liệu 7 file chuẩn Spec-Kit (`spec.md`, `plan.md`, `tasks.md`, `data-model.md`, `research.md`, `quickstart.md`, `analysis.md`) cho 18 phân hệ nằm trong `specs/` và được tổng hợp tại [`docs/roadmap.md`](docs/roadmap.md):

| Mã RM | Phân hệ | Thư mục Spec | Trạng thái |
| :--- | :--- | :--- | :--- |
| **RM-001** | Đăng nhập & Đăng ký | [`specs/001-rm-001-dang-nhap`](specs/001-rm-001-dang-nhap/spec.md) | ✅ Xong |
| **RM-002** | Khung giao diện & Bộ lọc phân quyền | [`specs/002-rm-002-khung-giao-dien`](specs/002-rm-002-khung-giao-dien/spec.md) | ✅ Xong |
| **RM-003** | Cửa hàng & Danh mục sản phẩm | [`specs/003-rm-003-cua-hang`](specs/003-rm-003-cua-hang/spec.md) | ✅ Xong |
| **RM-004** | Quản lý Sản phẩm (Admin & Kiểm duyệt) | [`specs/004-rm-004-quan-ly-san-pham`](specs/004-rm-004-quan-ly-san-pham/spec.md) | ✅ Xong |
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
| **RM-015** | Vận Đơn & Xử Lý Đơn Hàng Loạt | [`specs/015-rm-015-van-don-hang-loat`](specs/015-rm-015-van-don-hang-loat/spec.md) | ✅ Xong |
| **RM-016** | Phân Quyền Nhân Viên Shop (`Owner` & `Staff`) | [`specs/016-rm-016-nhan-vien-shop`](specs/016-rm-016-nhan-vien-shop/spec.md) | ✅ Xong |
| **RM-017** | KDExpress Portal (`/van-chuyen`) & App Shipper (`/shipper`) | [`specs/017-rm-017-app-shipper`](specs/017-rm-017-app-shipper/spec.md) | ✅ Xong |
| **RM-018** | Phân Quyền 7 Vai Trò RBAC, Giám Sát Sàn & Phủ Spec 47/47 | [`specs/018-rm-018-phan-quyen-giam-sat-san`](specs/018-rm-018-phan-quyen-giam-sat-san/spec.md) | ✅ Xong |

---

## 📁 CẤU TRÚC THƯ MỤC CHI TIẾT ĐẦY ĐỦ

```text
testtttt88/
├── README.md                                          # Tài liệu tổng quan, ma trận phân quyền 7 role & hướng dẫn chạy/test
├── AGENTS.md                                          # Quy tắc kiến trúc DDD 4 tầng & Angular Signals cho AI Agent
├── CAU_TRUC_THU_MUC.md                                # Sơ đồ chi tiết cây thư mục & phân bổ file toàn dự án
├── swagger.json                                       # Đặc tả OpenAPI / Swagger API
├── .agents/                                           # Rules & Skills nội bộ (Graphify AST Impact Analysis, Ponytail)
│   ├── rules/ponytail.md
│   └── skills/
│       ├── plugin.json
│       ├── graphify/SKILL.md
│       └── ponytail*/SKILL.md
├── .specify/                                          # Bộ công cụ & template Spec-Kit
├── docs/
│   └── roadmap.md                                     # Lộ trình tổng hợp 18 phân hệ (RM-001 -> RM-018)
├── specs/                                             # Bộ tài liệu đặc tả 18 phân hệ (mỗi mục gồm 7 file chuẩn Spec-Kit)
│   ├── 001-rm-001-dang-nhap/ ... 017-rm-017-app-shipper/
│   └── 018-rm-018-phan-quyen-giam-sat-san/            # Ma trận RBAC 7 vai trò, Giám sát sàn & Spec 47/47
│
├── aspnet-core/                                       # BACKEND: ASP.NET Core 10 + ABP Framework (DDD 4 Tầng)
│   ├── testtttt88.slnx
│   ├── common.props
│   ├── NuGet.Config
│   ├── src/
│   │   ├── testtttt88.Domain.Shared/                  # Hằng số, Error Codes, MultiTenancy, Localization (24 file ngôn ngữ)
│   │   │   ├── testtttt88DomainErrorCodes.cs
│   │   │   ├── testtttt88DomainSharedModule.cs
│   │   │   ├── testtttt88GlobalFeatureConfigurator.cs
│   │   │   ├── testtttt88ModuleExtensionConfigurator.cs
│   │   │   ├── Localization/testtttt88Resource.cs & json (en, vi, ...)
│   │   │   └── MultiTenancy/MultiTenancyConsts.cs
│   │   │
│   │   ├── testtttt88.Domain/                         # TẦNG 1: DOMAIN CORE (Entities, Domain Managers, Data Seeders)
│   │   │   ├── testtttt88Consts.cs
│   │   │   ├── testtttt88DomainModule.cs
│   │   │   ├── CuaHangs/
│   │   │   │   ├── CuaHang.cs                         # Gian hàng, Slug, Hoa hồng, Chủ sở hữu
│   │   │   │   ├── CuaHangManager.cs
│   │   │   │   ├── NhanVienCuaHang.cs                 # Tài khoản phụ ShopStaff gắn theo CuaHangId
│   │   │   │   ├── NhatKyHoatDongShop.cs              # Nhật ký thao tác Audit Trail (Shop, Staff, ĐVVC, Admin)
│   │   │   │   └── NhatKyHoatDongShopManager.cs
│   │   │   ├── DanhMucs/
│   │   │   │   ├── DanhMuc.cs                         # Cây danh mục ngành hàng cha-con
│   │   │   │   └── DanhMucManager.cs
│   │   │   ├── SanPhams/
│   │   │   │   ├── SanPham.cs                         # Sản phẩm (gắn CuaHangId, DanhMucId, SoftDelete)
│   │   │   │   └── SanPhamManager.cs
│   │   │   ├── DonHangs/
│   │   │   │   ├── DonHangTong.cs                     # Master Order tổng hợp khi đặt đa gian hàng
│   │   │   │   ├── DonHang.cs                         # Sub-Order theo từng Shop (Escrow, Hoàn trả, POD, COD, Shipper)
│   │   │   │   ├── ChiTietDonHang.cs                  # Dòng chi tiết mặt hàng trong đơn
│   │   │   │   ├── NhanVienVanChuyen.cs               # Tài khoản đối tác ĐVVC (CarrierLead / CarrierShipper)
│   │   │   │   └── DonHangManager.cs
│   │   │   ├── DanhGias/
│   │   │   │   ├── DanhGiaSanPham.cs                  # Đánh giá 1-5★, ảnh thực tế, Shop phản hồi
│   │   │   │   └── DanhGiaManager.cs
│   │   │   ├── Vouchers/
│   │   │   │   ├── Voucher.cs                         # Voucher toàn sàn & Voucher gian hàng
│   │   │   │   └── VoucherManager.cs
│   │   │   ├── ViCuaHangs/
│   │   │   │   ├── ViCuaHang.cs                       # Ví Gian hàng (Khả dụng, Tạm giữ Escrow)
│   │   │   │   ├── GiaoDichVi.cs                      # Ledger biến động ví gian hàng
│   │   │   │   ├── YeuCauRutTien.cs                   # Lệnh rút tiền chờ đối soát / duyệt >= 50M
│   │   │   │   └── ViCuaHangManager.cs
│   │   │   ├── ViKDpays/
│   │   │   │   ├── ViKDpay.cs                         # Ví điện tử KDpay (Mã PIN 6 số, khóa sai 5 lần, hạn mức ngày)
│   │   │   │   ├── GiaoDichKDpay.cs                   # Biến động nạp, thanh toán, hoàn tiền, rút 3 tầng
│   │   │   │   └── ViKDpayManager.cs
│   │   │   ├── ThongBaos/
│   │   │   │   └── ThongBao.cs                        # Thông báo phân lập DoiTuong ('buyer' / 'seller')
│   │   │   ├── OpenIddict/OpenIddictDataSeedContributor.cs
│   │   │   ├── Settings/                              # testtttt88Settings.cs & testtttt88SettingDefinitionProvider.cs
│   │   │   └── Data/                                  # ShopDataSeederContributor.cs, DanhMucDataSeederContributor.cs, DbMigrator contracts
│   │   │
│   │   ├── testtttt88.Application.Contracts/          # TẦNG 2: HỢP ĐỒNG DTOs, INTERFACES & PERMISSIONS
│   │   │   ├── CuaHangs/                              # CuaHangDto, ICuaHangAppService, NhanVienCuaHangDto, INhanVienCuaHangAppService, NhatKyHoatDongShopDto
│   │   │   ├── DanhMucs/                              # DanhMucDto, IDanhMucAppService
│   │   │   ├── SanPhams/                              # SanPhamDto, CreateUpdateSanPhamDto, ISanPhamAppService
│   │   │   ├── DonHangs/                              # DonHangDto, ChiTietDonHangDto, IDonHangAppService, INhanVienVanChuyenAppService
│   │   │   ├── DanhGias/                              # DanhGiaDto, IDanhGiaAppService
│   │   │   ├── Vouchers/                              # VoucherDto, IVoucherAppService
│   │   │   ├── ViCuaHangs/                            # ViCuaHangDto, IViCuaHangAppService
│   │   │   ├── ViKDpays/                              # ViKDpayDto, IViKDpayAppService
│   │   │   ├── ThongBaos/                             # ThongBaoDto, IThongBaoAppService
│   │   │   └── Permissions/                           # testtttt88Permissions.cs & testtttt88PermissionDefinitionProvider.cs
│   │   │
│   │   ├── testtttt88.Application/                    # TẦNG 3: APPLICATION SERVICES & RBAC LOGIC
│   │   │   ├── testtttt88AppService.cs & testtttt88ApplicationMappers.cs & testtttt88ApplicationModule.cs
│   │   │   ├── CuaHangs/CuaHangAppService.cs & NhanVienCuaHangAppService.cs
│   │   │   ├── DanhMucs/DanhMucAppService.cs
│   │   │   ├── SanPhams/SanPhamAppService.cs          # Chặn Admin UpdateAsync; hỗ trợ GetAdminAllListAsync & KhoiPhucSanPhamAsync
│   │   │   ├── DonHangs/DonHangAppService.cs & NhanVienVanChuyenAppService.cs
│   │   │   ├── DanhGias/DanhGiaAppService.cs
│   │   │   ├── Vouchers/VoucherAppService.cs
│   │   │   ├── ViCuaHangs/ViCuaHangAppService.cs
│   │   │   ├── ViKDpays/ViKDpayAppService.cs
│   │   │   └── ThongBaos/ThongBaoAppService.cs
│   │   │
│   │   ├── testtttt88.EntityFrameworkCore/            # TẦNG 4: INFRASTRUCTURE (DbContext, Fluent API, Migrations)
│   │   │   ├── EntityFrameworkCore/                   # testtttt88DbContext.cs, Factory, SchemaMigrator, EntityExtensionMappings
│   │   │   └── Migrations/                            # 19 Migration EF Core (Initial -> Added_Shop_And_Order_AuditLog) + ModelSnapshot
│   │   │
│   │   ├── testtttt88.HttpApi/                        # Controllers tùy biến (TepTinController.cs upload ảnh/POD, testtttt88Controller.cs)
│   │   ├── testtttt88.HttpApi.Client/                 # HTTP Client Proxy module
│   │   ├── testtttt88.DbMigrator/                     # Console tool chạy EF Core Migration & Data Seed
│   │   └── testtttt88.HttpApi.Host/                   # Web API Host, OpenIddict, Auth/GoogleExtensionGrant.cs, HomeController.cs, appsettings*.json, wwwroot/uploads/
│   │
│   └── test/                                          # BACKEND TEST PROJECTS (xUnit + Shouldly)
│       ├── testtttt88.TestBase/                       # FakeCurrentPrincipalAccessor.cs, TestDataSeedContributor.cs
│       ├── testtttt88.Domain.Tests/                   # DonHangManagerTests.cs, SanPhamManagerTests.cs, SampleDomainTests.cs
│       ├── testtttt88.Application.Tests/              # SampleAppServiceTests.cs
│       ├── testtttt88.EntityFrameworkCore.Tests/      # EfCoreDonHangManagerTests.cs, EfCoreSanPhamManagerTests.cs, EfCoreSampleAppServiceTests.cs
│       └── testtttt88.HttpApi.Client.ConsoleTestApp/
│
└── angular/                                           # FRONTEND: Angular 18+ Standalone, Signals & Vitest (47/47 Specs)
    ├── angular.json                                   # Cấu hình build & assets (@ant-design/icons-angular inline-svg)
    ├── package.json & tsconfig*.json & vitest.config.ts
    ├── .eslintrc.json & .prettierrc & start.ps1
    └── src/
        ├── main.ts & index.html & styles.scss         # Theme Light/Dark, Glass Tokens & Solid Dropdown Overrides
        ├── test-setup.ts                              # Thiết lập môi trường Vitest + Angular TestBed
        ├── environments/                              # environment.ts & environment.prod.ts
        ├── assets/images/                             # Hình ảnh logo & tài nguyên tĩnh
        └── app/
            ├── app.component.ts & .spec.ts
            ├── app.config.ts & app.routes.ts & route.provider.ts
            │
            ├── he-thong/                              # 🛡️ HẠ TẦNG AUTH, GUARDS, INTERCEPTOR & SERVICES (100% có .spec.ts)
            │   ├── bao-ve/
            │   │   ├── xac-thuc.guard.ts              # 5 Guards: adminGuard, sellerGuard, ownerGuard, khachHangGuard, buyerPortalGuard
            │   │   └── xac-thuc.guard.spec.ts         # Spec ma trận kiểm thử đầy đủ 7 Vai trò
            │   ├── chan-bat/
            │   │   ├── xac-thuc.interceptor.ts        # Tự động gắn Authorization: Bearer <token> về API Backend
            │   │   └── xac-thuc.interceptor.spec.ts
            │   ├── dich-vu/
            │   │   ├── xac-thuc.service.ts & .spec.ts # Auth OpenIddict, Google Grant, Role predicates (6 roles), Sổ địa chỉ
            │   │   ├── du-lieu.service.ts & .spec.ts  # Client REST API Gateway cho toàn bộ phân hệ
            │   │   ├── giao-dien.service.ts & .spec.ts# Theme Sáng/Tối reactive signal
            │   │   └── thong-bao.service.ts & .spec.ts# Hệ thống toast notification
            │   └── tien-ich/loi-api.helper.ts         # Chuẩn hóa trích xuất thông báo lỗi ABP
            │
            ├── auth/                                  # 🔐 ĐĂNG NHẬP & ĐĂNG KÝ ĐA VAI TRÒ
            │   └── dang-nhap/dang-nhap.component.{ts,html,scss,spec.ts}
            │
            ├── client/                                # 🛒 CỔNG KHÁCH HÀNG & VÍ KDPAY
            │   ├── layout/khung-khach-hang.component.{ts,html,scss,spec.ts}
            │   ├── cua-hang/cua-hang.component.{ts,html,scss,spec.ts}
            │   ├── chi-tiet-san-pham/chi-tiet-san-pham.component.{ts,html,scss,spec.ts}
            │   ├── chi-tiet-shop/chi-tiet-shop.component.{ts,html,scss,spec.ts}
            │   ├── gio-hang/gio-hang.component.{ts,html,scss,spec.ts}
            │   ├── thanh-toan/thanh-toan.component.{ts,html,scss,spec.ts}
            │   ├── don-hang-cua-toi/don-hang-cua-toi.component.{ts,html,scss,spec.ts}
            │   ├── tai-khoan/tai-khoan.component.{ts,html,scss,spec.ts}
            │   └── vi-kdpay/vi-kdpay.component.{ts,html,scss,spec.ts}
            │
            ├── seller/                                # 🏪 KÊNH NGƯỜI BÁN (OWNER & SHOPSTAFF)
            │   ├── seller.component.{ts,html,scss,spec.ts}
            │   ├── layout/khung-seller.component.{ts,html,scss,spec.ts}
            │   ├── services/
            │   │   ├── seller-state.service.ts & .spec.ts  # Signal phân quyền Owner/Staff & auto reset khi đổi tài khoản
            │   │   └── nhat-ky-helper.ts                   # Helper định dạng Timeline Nhật ký hoạt động
            │   ├── tong-quan/seller-tong-quan.component.{ts,html,scss,spec.ts}
            │   ├── san-pham/seller-san-pham.component.{ts,html,scss,spec.ts}
            │   ├── don-hang/seller-don-hang.component.{ts,html,scss,spec.ts}
            │   ├── voucher/seller-voucher.component.{ts,html,scss,spec.ts}
            │   ├── danh-gia/seller-danh-gia.component.{ts,html,scss,spec.ts}
            │   ├── nhan-vien/seller-nhan-vien.component.{ts,html,scss,spec.ts}
            │   ├── vi-tien/seller-vi-tien.component.{ts,html,scss,spec.ts}
            │   ├── cai-dat/seller-cai-dat.component.{ts,html,scss,spec.ts}
            │   └── dang-ky/seller-dang-ky.component.{ts,html,scss,spec.ts}
            │
            ├── admin/                                 # 👑 CỔNG QUẢN TRỊ & GIÁM SÁT SÀN (PLATFORM ADMIN)
            │   ├── components/
            │   │   ├── header/header.component.{ts,html,scss,spec.ts}
            │   │   └── sidebar/sidebar.component.{ts,html,scss,spec.ts}
            │   ├── layout/khung-chinh.component.{ts,html,scss,spec.ts}
            │   ├── tong-quan/tong-quan.component.{ts,html,scss,spec.ts}
            │   ├── danh-muc/danh-muc.component.{ts,html,scss,spec.ts}
            │   ├── gian-hang/gian-hang.component.{ts,html,scss,spec.ts}
            │   ├── san-pham/san-pham.component.{ts,html,scss,spec.ts}
            │   ├── don-hang/don-hang.component.{ts,html,scss,spec.ts}
            │   ├── van-chuyen/admin-van-chuyen.component.{ts,html,scss,spec.ts}
            │   ├── voucher/admin-voucher.component.{ts,html,scss,spec.ts}
            │   ├── rut-tien/rut-tien.component.{ts,html,scss,spec.ts}
            │   └── tai-khoan/tai-khoan.component.{ts,html,scss,spec.ts}
            │
            ├── van-chuyen/                            # 🚚 CỔNG KDEXPRESS (CARRIERLEAD & CARRIERSHIPPER)
            │   ├── van-chuyen-portal.component.{ts,html,scss,spec.ts}   # Web Bưu Cục (/van-chuyen)
            │   └── shipper-app.component.{ts,html,scss,spec.ts}         # App Shipper Mobile (/shipper)
            │
            ├── components/chat-bot/chat-bot.component.{ts,html,css,spec.ts}
            ├── services/
            │   ├── gemini.service.ts & .spec.ts
            │   └── mock-products.ts
            ├── shared/
            │   ├── mo-hinh/du-lieu.model.ts           # Toàn bộ TypeScript Interfaces (không dùng any)
            │   └── components/toast-container/toast-container.component.{ts,html,scss,spec.ts}
            └── home/                                  # Route phụ trợ mặc định của ABP
                └── home.routes.ts & home.component.{ts,html,scss,spec.ts}
```

---

## ⚡ HƯỚNG DẪN CÀI ĐẶT, CHẠY & KIỂM THỬ

### 1. Cập nhật Database & Khởi chạy Backend (.NET)
```bash
cd aspnet-core/src/testtttt88.EntityFrameworkCore
dotnet ef database update

cd ../testtttt88.HttpApi.Host
dotnet run
```
- **API & Swagger UI:** `https://localhost:44351/swagger`

### 2. Cài đặt & Khởi chạy Frontend (Angular)
```bash
cd angular
npm install --legacy-peer-deps
npm start
```
- **Sàn Mua Sắm & Seller & Admin:** `http://localhost:4200`
- **Cổng Bưu Cục KDExpress (`CarrierLead`):** `http://localhost:4200/van-chuyen`
- **App Điện Thoại Shipper (`CarrierShipper`):** `http://localhost:4200/shipper`

### 3. Chạy Kiểm Thử & Kiểm Tra Chất Lượng Code
```bash
# Kiểm thử đơn vị Frontend (Vitest — 47/47 spec files)
cd angular
npx ng test --watch=false

# Kiểm tra lint TypeScript & Template Angular
npx ng lint

# Build Frontend kiểm tra lỗi biên dịch
npx ng build --configuration=development

# Build Backend kiểm tra lỗi biên dịch .NET
cd ../aspnet-core
dotnet build src/testtttt88.HttpApi.Host/testtttt88.HttpApi.Host.csproj --no-restore
```
