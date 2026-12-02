# Data Model: RM-012 — Hệ Thống Thông Báo Đa Kênh Buyer & Seller

## 1. Entities & Data Contracts
- `ThongBao` (`AppThongBaos`): `Id`, `DoiTuong` (`buyer` | `seller`), `NguoiDungId`, `CuaHangId`, `TieuDe`, `NoiDung`, `LoaiThongBao`, `DaDoc`, `DuongDan`.

## 2. API Endpoints (`IThongBaoAppService`)
- `GET /api/app/thong-bao/my-notifications?doiTuong=buyer|seller`
- `POST /api/app/thong-bao/{id}/danh-dau-da-doc`
- `POST /api/app/thong-bao/danh-dau-tat-ca-da-doc?doiTuong=buyer|seller`
- `DELETE /api/app/thong-bao/{id}`
