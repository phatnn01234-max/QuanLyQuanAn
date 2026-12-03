using System.ComponentModel.DataAnnotations;

public class MonAn
{
    [Key]
    public int MaMon { get; set; }

    public string TenMon { get; set; }

    public decimal Gia { get; set; }

    public string Loai { get; set; }
}