using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class DonHang
{
    [Key]
    public int MaDonHang { get; set; } // MaDon -> MaDonHang cho chuẩn thiết kế

    public int MaBan { get; set; }

    public int? MaNhanVien { get; set; }

    public DateTime NgayGioDatHang { get; set; } // ThoiGian -> NgayGioDatHang

    public string TenKhachHang { get; set; }
    public decimal TongTien { get; set; }

    public string TrangThai { get; set; }

    [ForeignKey("MaBan")]
    public Ban Ban { get; set; }

  
    [ForeignKey("MaNhanVien")]
    public virtual NhanVien NhanVien { get; set; }

    public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
}