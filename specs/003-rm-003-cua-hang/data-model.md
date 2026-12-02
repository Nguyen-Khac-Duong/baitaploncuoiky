# Data Model: RM-003 — Cửa hàng & Danh mục sản phẩm

## 1. Entities & Data Contracts

### 1.1 Model `SanPham` (Frontend & Backend DTO)
*Backend: `aspnet-core/src/testtttt88.Application.Contracts/SanPhams/SanPhamDto.cs`*  
*Frontend: `angular/src/app/shared/mo-hinh/du-lieu.model.ts`*

```typescript
export interface SanPham {
  id: string;
  ten: string;
  moTa?: string;
  gia: number;
  soLuongTon: number;
  hinhAnh?: string;
  danhMucId: string;
  tenDanhMuc?: string;
  cuaHangId: string;
  tenCuaHang?: string;
  cuaHangSlug?: string;
}
```

### 1.2 Model `CuaHang` & `DanhGiaSanPham`
```typescript
export interface CuaHang {
  id: string;
  ten: string;
  slug: string;
  moTa?: string;
  diaChi?: string;
  soDienThoai?: string;
  logoUrl?: string;
  bannerUrl?: string;
  trangThai: string;
}
```

## 2. Database & API Mapping
- Bảng chính: `AppSanPhams`, `AppDanhMucs`, `AppCuaHangs`, `AppDanhGiaSanPhams`.
- Endpoints:
  - `GET /api/app/san-pham` (lọc theo `danhMucId`, `cuaHangId`, `tuKhoa`)
  - `GET /api/app/cua-hang/by-slug/{slug}`
  - `GET /api/app/danh-gia/theo-san-pham/{sanPhamId}`
