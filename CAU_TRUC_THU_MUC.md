# 🏸 CẤU TRÚC THƯ MỤC DỰ ÁN `testtttt88` (MULTI-VENDOR MARKETPLACE)

> **Dự án:** Hệ thống Sàn Thương Mại Điện Tử Đa Gian Hàng, Ví KDpay & Vận Chuyển KDExpress  
> **Kiến trúc:** ASP.NET Core 10 + ABP Framework (DDD 4 Tầng) · Angular 18+ Standalone + Signals · Vitest (`47/47` Specs)

```text
testtttt88/
├── README.md                                          [CẬP NHẬT] Tổng quan 6 phân hệ, Ma trận 7 Role RBAC, Cấu trúc & Hướng dẫn chạy
├── AGENTS.md                                          Quy chuẩn kiến trúc bắt buộc (DDD 4 tầng + Angular Signals + no-any)
├── CAU_TRUC_THU_MUC.md                                [CẬP NHẬT] Bản đồ cấu trúc thư mục đầy đủ và chính xác của toàn dự án
├── swagger.json                                       Đặc tả API OpenAPI Backend
│
├── .agents/                                           Cấu hình Skill & Rule cho AI Agent
│   ├── rules/ponytail.md
│   └── skills/
│       ├── plugin.json
│       ├── graphify/SKILL.md                          Đồ thị tri thức phụ thuộc (Impact Analysis)
│       └── ponytail*, ponytail-audit, ponytail-review, ponytail-debt, ponytail-gain, ponytail-help/
│
├── .specify/                                          Bộ preset, template và script quản lý Spec-Kit
│
├── docs/
│   └── roadmap.md                                     Lộ trình phát triển 18 phân hệ (RM-001 -> RM-018)
│
├── specs/                                             📋 THƯ MỤC ĐẶC TẢ SPEC-KIT (18 PHÂN HỆ x 7 FILE)
│   ├── 001-rm-001-dang-nhap/                          Đăng nhập & Đăng ký đa vai trò
│   ├── 002-rm-002-khung-giao-dien/                    3 Shell Layouts & RBAC Guards
│   ├── 003-rm-003-cua-hang/                           Catalog đa gian hàng, trang shop riêng & chi tiết SP
│   ├── 004-rm-004-quan-ly-san-pham/                   Quản trị & kiểm duyệt sản phẩm theo CuaHangId
│   ├── 005-rm-005-gio-hang/                           Giỏ hàng đa shop, Voucher & Split Order
│   ├── 006-rm-006-quan-ly-don-hang/                   Vòng đời đơn hàng (Buyer / Seller / Admin)
│   ├── 007-rm-007-tong-quan-ai/                       Dashboard tổng quan & Trợ lý ảo Gemini AI
│   ├── 008-rm-008-kenh-nguoi-ban/                     Kênh Người Bán (Seller Center)
│   ├── 009-rm-009-vi-tien-escrow/                     Ví doanh thu gian hàng & Quỹ tạm giữ Escrow
│   ├── 010-rm-010-tra-hang-hoan-tien/                 Quy trình khiếu nại, trả hàng & hoàn tiền 7 ngày
│   ├── 011-rm-011-danh-gia-san-pham/                  Đánh giá 1–5★ kèm ảnh & Shop phản hồi
│   ├── 012-rm-012-he-thong-thong-bao/                 Thông báo đa kênh tách biệt Buyer vs Seller
│   ├── 013-rm-013-quan-tri-san-admin/                 Quản trị danh mục, duyệt gian hàng, hoa hồng & duyệt rút >= 50M
│   ├── 014-rm-014-vi-kdpay/                           Ví điện tử KDpay & rút tiền 3 tầng bảo mật
│   ├── 015-rm-015-van-don-hang-loat/                  Tạo vận đơn & xuất file gửi ĐVVC hàng loạt
│   ├── 016-rm-016-nhan-vien-shop/                     Phân quyền 2 cấp Seller Owner & ShopStaff
│   ├── 017-rm-017-app-shipper/                        KDExpress Web Bưu Cục (CarrierLead) & App Shipper Mobile (CarrierShipper)
│   └── 018-rm-018-phan-quyen-giam-sat-san/            [MỚI] Ma trận 7 Role RBAC, Giám sát Sàn & Đối tác ĐVVC, Spec 47/47
│
├── aspnet-core/                                       ⚙️ BACKEND: ASP.NET Core 10 + ABP Framework (DDD 4 Tầng)
│   ├── testtttt88.slnx
│   ├── common.props
│   ├── NuGet.Config
│   ├── src/
│   │   ├── testtttt88.Domain.Shared/                  Constants, DomainErrorCodes, MultiTenancy, Localization/*.json
│   │   ├── testtttt88.Domain/                         ⭐ TẦNG 1: DOMAIN CORE
│   │   │   ├── CuaHangs/                              CuaHang.cs, CuaHangManager.cs, NhanVienCuaHang.cs, NhatKyHoatDongShop.cs, NhatKyHoatDongShopManager.cs
│   │   │   ├── DanhMucs/                              DanhMuc.cs, DanhMucManager.cs
│   │   │   ├── SanPhams/                              SanPham.cs, SanPhamManager.cs
│   │   │   ├── DonHangs/                              DonHangTong.cs, DonHang.cs, ChiTietDonHang.cs, NhanVienVanChuyen.cs, DonHangManager.cs
│   │   │   ├── DanhGias/                              DanhGiaSanPham.cs, DanhGiaManager.cs
│   │   │   ├── Vouchers/                              Voucher.cs, VoucherManager.cs
│   │   │   ├── ViCuaHangs/                            ViCuaHang.cs, GiaoDichVi.cs, YeuCauRutTien.cs, ViCuaHangManager.cs
│   │   │   ├── ViKDpays/                              ViKDpay.cs, GiaoDichKDpay.cs, ViKDpayManager.cs
│   │   │   ├── ThongBaos/                             ThongBao.cs
│   │   │   ├── OpenIddict/                            OpenIddictDataSeedContributor.cs
│   │   │   ├── Settings/                              testtttt88Settings.cs, testtttt88SettingDefinitionProvider.cs
│   │   │   └── Data/                                  ShopDataSeederContributor.cs, DanhMucDataSeederContributor.cs, DbSchemaMigrator
│   │   │
│   │   ├── testtttt88.Application.Contracts/          ⭐ TẦNG 2: CONTRACTS (DTOs, Interfaces, Permissions)
│   │   │   ├── CuaHangs/                              CuaHangDto, ICuaHangAppService, NhanVienCuaHangDto, INhanVienCuaHangAppService, NhatKyHoatDongShopDto
│   │   │   ├── DanhMucs/                              DanhMucDto, IDanhMucAppService
│   │   │   ├── SanPhams/                              SanPhamDto, CreateUpdateSanPhamDto, ISanPhamAppService
│   │   │   ├── DonHangs/                              DonHangDto, ChiTietDonHangDto, IDonHangAppService, INhanVienVanChuyenAppService
│   │   │   ├── DanhGias/                              DanhGiaDto, IDanhGiaAppService
│   │   │   ├── Vouchers/                              VoucherDto, IVoucherAppService
│   │   │   ├── ViCuaHangs/                            ViCuaHangDto, IViCuaHangAppService
│   │   │   ├── ViKDpays/                              ViKDpayDto, IViKDpayAppService
│   │   │   ├── ThongBaos/                             ThongBaoDto, IThongBaoAppService
│   │   │   └── Permissions/                           testtttt88Permissions.cs, testtttt88PermissionDefinitionProvider.cs
│   │   │
│   │   ├── testtttt88.Application/                    ⭐ TẦNG 3: APPLICATION SERVICES (Business & RBAC Enforcement)
│   │   │   ├── CuaHangs/                              CuaHangAppService.cs, NhanVienCuaHangAppService.cs
│   │   │   ├── DanhMucs/                              DanhMucAppService.cs
│   │   │   ├── SanPhams/                              SanPhamAppService.cs
│   │   │   ├── DonHangs/                              DonHangAppService.cs, NhanVienVanChuyenAppService.cs
│   │   │   ├── DanhGias/                              DanhGiaAppService.cs
│   │   │   ├── Vouchers/                              VoucherAppService.cs
│   │   │   ├── ViCuaHangs/                            ViCuaHangAppService.cs
│   │   │   ├── ViKDpays/                              ViKDpayAppService.cs
│   │   │   └── ThongBaos/                             ThongBaoAppService.cs
│   │   │
│   │   ├── testtttt88.EntityFrameworkCore/            ⭐ TẦNG 4: INFRASTRUCTURE (DbContext & 19 EF Core Migrations)
│   │   │   ├── EntityFrameworkCore/                   testtttt88DbContext.cs, Factory, SchemaMigrator, Module
│   │   │   └── Migrations/                            20260925_Initial -> 20261202_Added_Shop_And_Order_AuditLog
│   │   │
│   │   ├── testtttt88.HttpApi/                        Controllers/TepTinController.cs, testtttt88Controller.cs
│   │   ├── testtttt88.HttpApi.Client/                 testtttt88HttpApiClientModule.cs
│   │   ├── testtttt88.DbMigrator/                     Program.cs, DbMigratorHostedService.cs
│   │   └── testtttt88.HttpApi.Host/                   Program.cs, Auth/GoogleExtensionGrant.cs, HomeController.cs, appsettings*.json
│   │
│   └── test/                                          🧪 BACKEND TEST PROJECTS
│       ├── testtttt88.TestBase/                       FakeCurrentPrincipalAccessor.cs, TestDataSeedContributor.cs
│       ├── testtttt88.Domain.Tests/                   DonHangManagerTests.cs, SanPhamManagerTests.cs, SampleDomainTests.cs
│       ├── testtttt88.Application.Tests/              SampleAppServiceTests.cs
│       ├── testtttt88.EntityFrameworkCore.Tests/      EfCoreDonHangManagerTests.cs, EfCoreSanPhamManagerTests.cs, EfCoreSampleAppServiceTests.cs
│       └── testtttt88.HttpApi.Client.ConsoleTestApp/
│
└── angular/                                           🎨 FRONTEND: Angular 18+ Standalone + Signals + Vitest (47/47 Specs)
    ├── angular.json                                   Asset inline-svg NG-ZORRO & cấu hình build
    ├── package.json, tsconfig*.json, vitest.config.ts
    └── src/
        ├── main.ts, index.html, styles.scss, test-setup.ts
        ├── environments/                              environment.ts, environment.prod.ts
        ├── assets/images/                             Logo & ảnh giao diện
        └── app/
            ├── app.component.{ts,spec.ts}, app.config.ts, app.routes.ts, route.provider.ts
            │
            ├── he-thong/                              🛡️ GUARDS RBAC, INTERCEPTOR & SERVICES DÙNG CHUNG
            │   ├── bao-ve/
            │   │   ├── xac-thuc.guard.ts              adminGuard, sellerGuard, ownerGuard, khachHangGuard, buyerPortalGuard
            │   │   └── xac-thuc.guard.spec.ts         [MỚI] Kiểm thử ma trận phân quyền đầy đủ 7 vai trò
            │   ├── chan-bat/
            │   │   ├── xac-thuc.interceptor.ts        Gắn Bearer Token cho HTTP API
            │   │   └── xac-thuc.interceptor.spec.ts   [MỚI]
            │   ├── dich-vu/
            │   │   ├── xac-thuc.service.{ts,spec.ts}  [BỔ SUNG SPEC] Xác thực OAuth, 6 role checks, Sổ địa chỉ
            │   │   ├── du-lieu.service.{ts,spec.ts}   REST API Gateway cho toàn bộ phân hệ
            │   │   ├── giao-dien.service.{ts,spec.ts} Chuyển đổi Sáng/Tối reactive signal
            │   │   └── thong-bao.service.{ts,spec.ts} [BỔ SUNG SPEC] Toast thông báo
            │   └── tien-ich/loi-api.helper.ts
            │
            ├── auth/dang-nhap/                        dang-nhap.component.{ts,html,scss,spec.ts}
            │
            ├── client/                                🛒 CỔNG KHÁCH HÀNG & VÍ KDPAY
            │   ├── layout/                            khung-khach-hang.component.{ts,html,scss,spec.ts}
            │   ├── cua-hang/                          cua-hang.component.{ts,html,scss,spec.ts}
            │   ├── chi-tiet-san-pham/                 chi-tiet-san-pham.component.{ts,html,scss,spec.ts}
            │   ├── chi-tiet-shop/                     chi-tiet-shop.component.{ts,html,scss,spec.ts}
            │   ├── gio-hang/                          gio-hang.component.{ts,html,scss,spec.ts}
            │   ├── thanh-toan/                        thanh-toan.component.{ts,html,scss,spec.ts}
            │   ├── don-hang-cua-toi/                  don-hang-cua-toi.component.{ts,html,scss,spec.ts}
            │   ├── tai-khoan/                         tai-khoan.component.{ts,html,scss,spec.ts}
            │   └── vi-kdpay/                          vi-kdpay.component.{ts,html,scss,spec.ts}
            │
            ├── seller/                                🏪 KÊNH NGƯỜI BÁN (OWNER & SHOPSTAFF)
            │   ├── seller.component.{ts,html,scss,spec.ts}
            │   ├── layout/                            khung-seller.component.{ts,html,scss,spec.ts}
            │   ├── services/
            │   │   ├── seller-state.service.{ts,spec.ts} [BỔ SUNG SPEC] Tách Owner/Staff & reset khi đổi user
            │   │   └── nhat-ky-helper.ts
            │   ├── tong-quan/                         seller-tong-quan.component.{ts,html,scss,spec.ts}
            │   ├── san-pham/                          seller-san-pham.component.{ts,html,scss,spec.ts}
            │   ├── don-hang/                          seller-don-hang.component.{ts,html,scss,spec.ts}
            │   ├── voucher/                           seller-voucher.component.{ts,html,scss,spec.ts}
            │   ├── danh-gia/                          seller-danh-gia.component.{ts,html,scss,spec.ts}
            │   ├── nhan-vien/                         seller-nhan-vien.component.{ts,html,scss,spec.ts}
            │   ├── vi-tien/                           seller-vi-tien.component.{ts,html,scss,spec.ts}
            │   ├── cai-dat/                           seller-cai-dat.component.{ts,html,scss,spec.ts}
            │   └── dang-ky/                           seller-dang-ky.component.{ts,html,scss,spec.ts}
            │
            ├── admin/                                 👑 CỔNG QUẢN TRỊ & GIÁM SÁT SÀN
            │   ├── components/header/                 header.component.{ts,html,scss,spec.ts}
            │   ├── components/sidebar/                sidebar.component.{ts,html,scss,spec.ts}
            │   ├── layout/                            khung-chinh.component.{ts,html,scss,spec.ts}
            │   ├── tong-quan/                         tong-quan.component.{ts,html,scss,spec.ts}
            │   ├── danh-muc/                          danh-muc.component.{ts,html,scss,spec.ts}
            │   ├── gian-hang/                         gian-hang.component.{ts,html,scss,spec.ts}
            │   ├── san-pham/                          san-pham.component.{ts,html,scss,spec.ts}
            │   ├── don-hang/                          don-hang.component.{ts,html,scss,spec.ts}
            │   ├── van-chuyen/                        admin-van-chuyen.component.{ts,html,scss,spec.ts}
            │   ├── voucher/                           admin-voucher.component.{ts,html,scss,spec.ts}
            │   ├── rut-tien/                          rut-tien.component.{ts,html,scss,spec.ts}
            │   └── tai-khoan/                         tai-khoan.component.{ts,html,scss,spec.ts}
            │
            ├── van-chuyen/                            🚚 CỔNG KDEXPRESS (CARRIERLEAD & CARRIERSHIPPER)
            │   ├── van-chuyen-portal.component.{ts,html,scss,spec.ts}
            │   └── shipper-app.component.{ts,html,scss,spec.ts}
            │
            ├── components/chat-bot/                   chat-bot.component.{ts,html,css,spec.ts}
            ├── services/                              gemini.service.{ts,spec.ts} [BỔ SUNG SPEC], mock-products.ts
            ├── shared/                                mo-hinh/du-lieu.model.ts, components/toast-container/*.{ts,html,scss,spec.ts}
            └── home/                                  home.routes.ts, home.component.{ts,html,scss,spec.ts}
```
