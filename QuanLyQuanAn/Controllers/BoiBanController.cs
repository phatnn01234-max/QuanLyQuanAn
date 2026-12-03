using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

public class BoiBanController : Controller
{
    private readonly AppDbContext _context;

    public BoiBanController(AppDbContext context)
    {
        _context = context;
    }

    // 1. Load danh sách và chi tiết đơn hàng ban đầu
    public IActionResult Index(int? banId)
    {
        var bans = _context.Bans.ToList();
        DonHang don = null;

        if (banId.HasValue)
        {
            var ban = bans.FirstOrDefault(b => b.MaBan == banId);
            string searchStatus = (ban?.TrangThai == "Cho") ? "DaThanhToan" : "DangPhucVu";

            don = _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .ThenInclude(ct => ct.MonAn)
                .OrderByDescending(d => d.NgayGioDatHang)
                .FirstOrDefault(d => d.MaBan == banId && d.TrangThai == searchStatus);

            ViewBag.TrangThaiBan = ban?.TrangThai;
        }

        ViewBag.Don = don;
        ViewBag.SelectedBan = banId;
        return View(bans);
    }

    // 2. Hàm Giải phóng bàn (Dọn bàn xong)
    [HttpPost]
    public IActionResult XacNhanDon(int banId)
    {
        var ban = _context.Bans.FirstOrDefault(b => b.MaBan == banId);
        if (ban == null) return Json(new { success = false });

        if (ban.TrangThai == "Cho")
        {
            ban.TrangThai = "Trong";
            _context.SaveChanges();
            return Json(new { success = true, message = "Bàn đã dọn xong và sẵn sàng!" });
        }
        return Json(new { success = false, message = "Bàn không ở trạng thái chờ dọn." });
    }

    // 3. Load chi tiết đơn hàng qua AJAX
    public IActionResult GetOrderPartial(int banId)
    {
        var ban = _context.Bans.FirstOrDefault(b => b.MaBan == banId);
        string searchStatus = (ban?.TrangThai == "Cho") ? "DaThanhToan" : "DangPhucVu";

        var don = _context.DonHangs
            .Include(d => d.ChiTietDonHangs)
            .ThenInclude(ct => ct.MonAn)
            .OrderByDescending(d => d.NgayGioDatHang)
            .FirstOrDefault(d => d.MaBan == banId && d.TrangThai == searchStatus);

        ViewBag.SelectedBan = banId;
        ViewBag.TrangThaiBan = ban?.TrangThai;

        return PartialView("_OrderPartial", don);
    }

    // 4. Mở trang chọn món
    public IActionResult DatMon(int banId)
    {
        var monAn = _context.MonAns.ToList();
        ViewBag.BanId = banId;
        return View(monAn);
    }

    [HttpPost]
    public IActionResult DatMon(int banId, int maMon)
    {
        var ban = _context.Bans.FirstOrDefault(b => b.MaBan == banId);
        if (ban == null) return Json(new { success = false });

        var don = _context.DonHangs.FirstOrDefault(d => d.MaBan == banId && d.TrangThai == "DangPhucVu");

        // Điền đầy đủ thông tin Khách hàng và Nhân viên
        if (don == null)
        {
            don = new DonHang
            {
                MaBan = banId,
                NgayGioDatHang = DateTime.Now,
                TrangThai = "DangPhucVu",
                TongTien = 0,
                TenKhachHang = "Khách lẻ", // Bắt buộc phải có
                MaNhanVien = 1             // Bắt buộc phải có
            };
            _context.DonHangs.Add(don);
            if (ban.TrangThai == "Trong") ban.TrangThai = "DangPhucVu";
            _context.SaveChanges();
        }

        var mon = _context.MonAns.FirstOrDefault(m => m.MaMon == maMon);

        var ct = _context.ChiTietDonHangs
            .FirstOrDefault(x => x.MaDonHang == don.MaDonHang && x.MaMon == maMon && (x.TrangThai == "Moi" || string.IsNullOrEmpty(x.TrangThai)));

        if (ct != null)
        {
            ct.SoLuong++;
            // CẬP NHẬT LẠI GIỜ NẾU KHÁCH GỌI THÊM MÓN NÀY ĐỂ BẾP BIẾT LÀ MỚI GỌI LẠI
            ct.ThoiGianDat = DateTime.Now;
        }
        else
        {
            ct = new ChiTietDonHang
            {
                MaDonHang = don.MaDonHang,
                MaMon = maMon,
                SoLuong = 1,
                DonGia = mon.Gia,
                TrangThai = "Moi",
                // LƯU GIỜ CỦA MÓN MỚI
                ThoiGianDat = DateTime.Now
            };
            _context.ChiTietDonHangs.Add(ct);
        }

        don.TongTien += mon.Gia;
        _context.SaveChanges();

        return Json(new { success = true });
    }

    // 6. TÍNH TIỀN
    [HttpPost]
    public IActionResult ThanhToan(int banId)
    {
        var don = _context.DonHangs.FirstOrDefault(d => d.MaBan == banId && d.TrangThai == "DangPhucVu");
        var ban = _context.Bans.FirstOrDefault(b => b.MaBan == banId);

        if (don == null || ban == null)
            return Json(new { success = false, message = "Không có đơn hàng để thanh toán" });

        don.TrangThai = "DaThanhToan";
        ban.TrangThai = "Cho";

        _context.SaveChanges();

        return Json(new { success = true, message = "Thanh toán thành công!" });
    }



    // 7. API DÀNH CHO BỒI BÀN: XÁC NHẬN BƯNG MÓN RA BÀN (CÓ LOGIC GỘP MÓN)
  
    [HttpPost]
    public IActionResult BungMonRaBan(int maDonHang, int maMon)
    {
        // 1. Tìm cái dòng món ăn đang ở trạng thái "Xong" (Màu đen) mà bồi bàn vừa bấm
        var chiTietVuaXong = _context.ChiTietDonHangs
            .FirstOrDefault(ct => ct.MaDonHang == maDonHang && ct.MaMon == maMon && ct.TrangThai == "Xong");

        if (chiTietVuaXong != null)
        {
            // 2. Tìm xem trong bàn này ĐÃ CÓ dòng nào của món này được bưng ra trước đó chưa (Màu xanh lá)
            var chiTietDaPhucVuTruocDo = _context.ChiTietDonHangs
                .FirstOrDefault(ct => ct.MaDonHang == maDonHang && ct.MaMon == maMon && ct.TrangThai == "DaPhucVu");

            if (chiTietDaPhucVuTruocDo != null)
            {
                // NẾU ĐÃ CÓ: Gộp số lượng của món vừa bưng vào món đã bưng trước đó
                chiTietDaPhucVuTruocDo.SoLuong += chiTietVuaXong.SoLuong;

                // Sau khi gộp số lượng xong, xóa bỏ dòng "Xong" bị dư thừa để Bill được gọn gàng
                _context.ChiTietDonHangs.Remove(chiTietVuaXong);
            }
            else
            {
                // NẾU CHƯA CÓ: Đây là lần đầu bưng món này ra, chỉ cần đổi trạng thái thành Xanh lá
                chiTietVuaXong.TrangThai = "DaPhucVu";
            }

            // Lưu thay đổi vào Database
            _context.SaveChanges();

            return Json(new { success = true });
        }

        return Json(new { success = false });
    }

    // 8. API RADAR: QUÉT TẤT CẢ CÁC BÀN CÓ MÓN ĐÃ XONG

    [HttpGet]
    public IActionResult GetDanhSachBanCoMonXong()
    {
        // Tìm tất cả các đơn đang phục vụ mà bên trong có ít nhất 1 món trạng thái "Xong"
        var dsBanId = _context.DonHangs
            .Where(d => d.TrangThai == "DangPhucVu" && d.ChiTietDonHangs.Any(ct => ct.TrangThai == "Xong"))
            .Select(d => d.MaBan)
            .ToList();

        return Json(dsBanId);
    }


    // QUẢN LÝ BÀN (THÊM, SỬA, XÓA)
    

    [HttpPost]
    public IActionResult ThemBan(string tenBan)
    {
        if (string.IsNullOrWhiteSpace(tenBan))
            return Json(new { success = false, message = "Tên bàn không được để trống!" });

        var banMoi = new Ban { TenBan = tenBan, TrangThai = "Trong" }; // Mặc định bàn mới là Trống
        _context.Bans.Add(banMoi);
        _context.SaveChanges();

        return Json(new { success = true, message = "Đã thêm bàn thành công!" });
    }

    [HttpPost]
    public IActionResult SuaBan(int maBan, string tenBanMoi)
    {
        var ban = _context.Bans.Find(maBan);
        if (ban == null)
            return Json(new { success = false, message = "Không tìm thấy bàn này!" });

        ban.TenBan = tenBanMoi;
        _context.SaveChanges();

        return Json(new { success = true, message = "Đã cập nhật tên bàn!" });
    }

    [HttpPost]
    public IActionResult XoaBan(int maBan)
    {
        var ban = _context.Bans.Find(maBan);
        if (ban == null)
            return Json(new { success = false, message = "Không tìm thấy bàn!" });

        // Kiểm tra xem bàn có đang có khách ngồi không (đang có đơn hàng chưa thanh toán)
        bool dangCoKhach = _context.DonHangs.Any(d => d.MaBan == maBan && d.TrangThai != "DaThanhToan");
        if (dangCoKhach)
        {
            return Json(new { success = false, message = "Bàn đang có khách, không thể xóa lúc này!" });
        }

        _context.Bans.Remove(ban);
        _context.SaveChanges();

        return Json(new { success = true, message = "Đã xóa bàn thành công!" });
    }
}