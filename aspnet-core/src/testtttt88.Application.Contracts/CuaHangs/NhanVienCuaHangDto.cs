using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace testtttt88.CuaHangs;

public class NhanVienCuaHangDto : FullAuditedEntityDto<Guid>
{
    public Guid CuaHangId { get; set; }
    public Guid NguoiDungId { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string VaiTro { get; set; } = "Staff";
    public bool DangHoatDong { get; set; }
    public string? MatKhau { get; set; }
}

public class TaoNhanVienCuaHangDto
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên nhân viên.")]
    [MaxLength(128)]
    public string HoTen { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tài khoản đăng nhập của nhân viên.")]
    [RegularExpression(@"^[a-zA-Z0-9._@-]{3,128}$", ErrorMessage = "Tài khoản từ 3 ký tự, viết liền không dấu (chữ, số, ., _, -, @).")]
    [MaxLength(128)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu khởi tạo (tối thiểu 6 ký tự).")]
    [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự.")]
    public string MatKhau { get; set; } = string.Empty;
}

public class ResetMatKhauNhanVienDto
{
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới (tối thiểu 6 ký tự).")]
    [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự.")]
    public string MatKhauMoi { get; set; } = string.Empty;
}

public class TuDoiMatKhauDto
{
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại.")]
    public string MatKhauCu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới (tối thiểu 6 ký tự).")]
    [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự.")]
    public string MatKhauMoi { get; set; } = string.Empty;
}
