using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

public class BepController : Controller
{
    private readonly AppDbContext _context;

    public BepController(AppDbContext context)
    {
        _context = context;
    }

    // 1. Hiển thị giao diện Bếp (Không cần truyền Model, AJAX sẽ tự lo)
    public IActionResult Index()
    {
        return View();
    }

    // 2. API: Cập nhật trạng thái cho TỪNG MÓN (Moi -> DangLam -> Xong)
    [HttpPost]
    public async Task<IActionResult> CapNhatTrangThaiMon(int maDonHang, int maMon, string trangThai)
    {
        string trangThaiCu = trangThai == "DangLam" ? "Moi" : "DangLam";

        var chiTiet = await _context.ChiTietDonHangs
            .FirstOrDefaultAsync(ct => ct.MaDonHang == maDonHang && ct.MaMon == maMon && (ct.TrangThai == trangThaiCu || string.IsNullOrEmpty(ct.TrangThai)));

        if (chiTiet != null)
        {
            chiTiet.TrangThai = trangThai;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        return Json(new { success = false, message = "Không tìm thấy món ăn phù hợp!" });
    }

    [HttpGet]
    public async Task<IActionResult> GetData()
    {
        DateTime today = DateTime.Today;

        var donHangs = await _context.DonHangs
            .Include(d => d.Ban)
            .Include(d => d.ChiTietDonHangs).ThenInclude(ct => ct.MonAn)
            .Where(d => d.ChiTietDonHangs.Any() && (d.TrangThai == "DangPhucVu" || d.NgayGioDatHang.Date == today))
            .ToListAsync();

        var dsMon = donHangs.SelectMany(d => d.ChiTietDonHangs.Select(ct => {

            DateTime thoiGianThucTe = ct.ThoiGianDat ?? d.NgayGioDatHang;
            string trangThaiHienTai = string.IsNullOrEmpty(ct.TrangThai) ? "Moi" : ct.TrangThai;

            // ==========================================
            // FIX LỖI Ở ĐÂY: TỰ ĐỘNG DỌN RÁC
            // Nếu đơn hàng đã đóng (VD: DaThanhToan) thì ép mọi món thành Đã Bưng
            // ==========================================
            if (d.TrangThai != "DangPhucVu")
            {
                trangThaiHienTai = "DaPhucVu";
            }

            return new
            {
                maDonHang = d.MaDonHang,
                tenBan = d.Ban != null ? d.Ban.TenBan : "Bàn ?",
                phutCho = (int)(DateTime.Now - thoiGianThucTe).TotalMinutes,
                thoiGianDat = thoiGianThucTe,
                maMon = ct.MaMon,
                tenMon = ct.MonAn != null ? ct.MonAn.TenMon : "Món ?",
                soLuong = ct.SoLuong,

                // Sử dụng trạng thái đã được ép kiểu ở trên
                trangThaiMon = trangThaiHienTai,

                uuTien = (trangThaiHienTai == "DangLam") ? 1 :
                         (trangThaiHienTai == "Moi") ? 2 :
                         (trangThaiHienTai == "Xong") ? 3 : 4
            };
        }))
        .Where(m => m.trangThaiMon != "DaPhucVu" || (m.trangThaiMon == "DaPhucVu" && m.thoiGianDat.Date == today))
        .OrderBy(m => m.uuTien)
        .ThenBy(m => m.thoiGianDat)
        .ToList();

        // BƯỚC 3: ĐẾM SỐ LƯỢNG CHO CÁC THẺ (CARDS) TRÊN CÙNG
        int moi = dsMon.Count(x => x.trangThaiMon == "Moi");
        int dangLam = dsMon.Count(x => x.trangThaiMon == "DangLam");
        int xong = dsMon.Count(x => x.trangThaiMon == "Xong");
        int tongMonChoXuLy = moi + dangLam + xong;

        return Json(new
        {
            soMonMoi = moi,
            soMonDangLam = dangLam,
            soMonHoanThanh = xong,
            tongMon = tongMonChoXuLy,
            dsMon = dsMon
        });
    }
}