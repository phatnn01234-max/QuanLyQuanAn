using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class ChiTietDonHang 
{
    [Key]
    public int MaChiTiet { get; set; } //  Id -> MaChiTiet

    public int MaDonHang { get; set; } //  MaDon -> MaDonHang
    public int MaMon { get; set; }

    public int SoLuong { get; set; }

   
    public decimal DonGia { get; set; }
    public string TrangThai { get; set; }

    [ForeignKey("MaDonHang")]
    public DonHang DonHang { get; set; }

    [ForeignKey("MaMon")]
    public MonAn MonAn { get; set; }

    public DateTime? ThoiGianDat { get; set; }
}