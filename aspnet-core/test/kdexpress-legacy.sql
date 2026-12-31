-- Read-only. Missing receipt evidence is not proof of a cash shortfall.
SELECT d.MaDon, d.TrangThai, d.TongTien, d.MaVanDon, d.ThoiGianNopCod,
       COUNT(b.Id) AS SoButToan,
       SUM(CASE WHEN b.Loai = 'RECEIVE' THEN b.QuyCod ELSE 0 END) AS DaNhanTheoSo
FROM AppDonHangs d
JOIN AppDonHangTongs t ON t.Id = d.DonHangTongId
LEFT JOIN AppButToanVanChuyen b ON b.DonHangId = d.Id AND b.IsDeleted = 0
WHERE t.PhuongThucThanhToan = 'COD' AND d.IsDeleted = 0
  AND d.DaQuyetToan = 1 AND d.DaNopCod = 0 AND d.TongTien > 0
GROUP BY d.Id, d.MaDon, d.TrangThai, d.TongTien, d.MaVanDon, d.ThoiGianNopCod
ORDER BY d.TrangThai, d.MaDon;
