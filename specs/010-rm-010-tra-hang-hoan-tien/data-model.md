# Data Model: RM-010 — Yêu Cầu Trả Hàng & Hoàn Tiền

## 1. Entities & Data Contracts
- `DonHang` (`AppDonHangs`): `TrangThai` (`yeu_cau_tra_hang` | `tra_hang` | `tu_choi_tra_hang`), `LyDoTraHang`, `GhiChuTraHang`, `HinhAnhTraHang`, `ThoiGianYeuCauTraHang`, `PhanHoiTraHang`, `ThoiGianXuLyTraHang`, `LastModificationTime`.
- `YeuCauTraHangDto`: `{ lyDoTraHang: string; ghiChuTraHang?: string; hinhAnhTraHang?: string }`.
- `XuLyTraHangDto`: `{ dongY: boolean; phanHoi?: string }`.

## 2. Ràng buộc Thời hạn
- Chỉ cho phép gửi yêu cầu trả hàng khi `TrangThai == dang_giao` hoặc (`TrangThai == hoan_thanh` và `Clock.Now - (LastModificationTime ?? CreationTime) <= 7 ngày`).
