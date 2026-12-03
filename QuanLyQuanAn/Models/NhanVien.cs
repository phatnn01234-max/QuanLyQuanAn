using System.ComponentModel.DataAnnotations;

public class NhanVien
{
    [Key]
    public int MaNV { get; set; }

    public string TenNV { get; set; }

    public string Username { get; set; }

    public string Password { get; set; }

    public string Role { get; set; } // QuanLy, BoiBan, Bep
}