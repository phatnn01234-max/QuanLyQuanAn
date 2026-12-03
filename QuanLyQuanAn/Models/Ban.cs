using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Ban
{
    [Key] 
    public int MaBan { get; set; }

    public string TenBan { get; set; }
    public string TrangThai { get; set; }

    public ICollection<DonHang> DonHangs { get; set; }
}