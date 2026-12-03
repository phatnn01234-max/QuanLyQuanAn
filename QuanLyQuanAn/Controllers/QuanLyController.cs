using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

public class QuanLyController : Controller
{
    private readonly AppDbContext _context;

    public QuanLyController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        // 1. Lấy tất cả đơn hàng ĐÃ THANH TOÁN
        var donHangs = _context.DonHangs
            .Include(d => d.ChiTietDonHangs)
            .ThenInclude(ct => ct.MonAn)
            .Where(d => d.TrangThai == "DaThanhToan")
            .ToList();

        // 2. Tính toán 3 thẻ thống kê (Card)
        decimal tongDoanhThu = donHangs.Sum(d => d.TongTien);
        int tongDonHang = donHangs.Count;

        // Giá trị trung bình trên mỗi đơn
        decimal giaTriTrungBinh = tongDonHang > 0 ? tongDoanhThu / tongDonHang : 0;

        // Định dạng tiền tệ kiểu rút gọn
        ViewBag.TongDoanhThuStr = tongDoanhThu > 1000000
            ? (tongDoanhThu / 1000000).ToString("0.0") + "M"
            : (tongDoanhThu / 1000).ToString("0") + "K";

        ViewBag.GiaTriTBStr = (giaTriTrungBinh / 1000).ToString("0") + "K";
        ViewBag.DonHang = tongDonHang.ToString("N0");

        // 3. DỮ LIỆU BIỂU ĐỒ CỘT (DOANH THU 7 NGÀY)
        var labelsNgay = new string[7];
        var dataDoanhThu = new decimal[7];

        for (int i = 6; i >= 0; i--)
        {
            var date = DateTime.Today.AddDays(-i);
            string thu = date.DayOfWeek == DayOfWeek.Sunday ? "CN" : "T" + ((int)date.DayOfWeek + 1);
            labelsNgay[6 - i] = thu;

            dataDoanhThu[6 - i] = donHangs
                .Where(d => d.NgayGioDatHang.Date == date)
                .Sum(d => d.TongTien);
        }

        ViewBag.LabelsNgay = string.Join(",", labelsNgay.Select(x => $"'{x}'"));
        ViewBag.DataDoanhThu = string.Join(",", dataDoanhThu);

        // 4. DỮ LIỆU BIỂU ĐỒ TRÒN (MÓN BÁN CHẠY)
        var monBanChay = donHangs
            .SelectMany(d => d.ChiTietDonHangs)
            .GroupBy(ct => new { ct.MaMon, ct.MonAn.TenMon })
            .Select(g => new {
                TenMon = g.Key.TenMon,
                SoLuong = g.Sum(ct => ct.SoLuong)
            })
            .OrderByDescending(x => x.SoLuong)
            .Take(5)
            .ToList();

        ViewBag.LabelsMon = string.Join(",", monBanChay.Select(x => $"'{x.TenMon}'"));
        ViewBag.DataMon = string.Join(",", monBanChay.Select(x => x.SoLuong));

        return View();
    }

    public IActionResult QuanLyDonHang()
    {
        return View();
    }

    // --- CÁC API CŨ CHO TRANG QUẢN LÝ ĐƠN HÀNG ---
    [HttpGet]
    public IActionResult GetDanhSachDon(string date, string status)
    {
        var query = _context.DonHangs.Include(d => d.Ban).AsQueryable();

        if (!string.IsNullOrEmpty(date))
        {
            DateTime filterDate = DateTime.Parse(date);
            query = query.Where(d => d.NgayGioDatHang.Date == filterDate.Date);
        }

        if (!string.IsNullOrEmpty(status) && status != "TatCa")
        {
            query = query.Where(d => d.TrangThai == status);
        }

        var result = query.OrderByDescending(d => d.NgayGioDatHang).Select(d => new {
            maDonHang = d.MaDonHang,
            ngayGio = d.NgayGioDatHang.ToString("dd/MM/yyyy HH:mm"),
            tenBan = d.Ban != null ? d.Ban.TenBan : "Khách lẻ",
            tongTien = d.TongTien,
            trangThai = d.TrangThai
        }).ToList();

        return Json(result);
    }

    [HttpGet]
    public IActionResult GetChiTietDon(int id)
    {
        var don = _context.DonHangs
            .Include(d => d.Ban)
            .Include(d => d.ChiTietDonHangs).ThenInclude(ct => ct.MonAn)
            .FirstOrDefault(d => d.MaDonHang == id);

        if (don == null) return NotFound();

        var result = new
        {
            maDonHang = don.MaDonHang,
            tenBan = don.Ban != null ? don.Ban.TenBan : "Khách lẻ",
            ngayGio = don.NgayGioDatHang.ToString("dd/MM/yyyy HH:mm"),
            tongTien = don.TongTien,
            trangThai = don.TrangThai,
            chiTiet = don.ChiTietDonHangs.Select(ct => new {
                tenMon = ct.MonAn != null ? ct.MonAn.TenMon : "Món ?",
                soLuong = ct.SoLuong,
                donGia = ct.DonGia,
                thanhTien = ct.SoLuong * ct.DonGia
            }).ToList()
        };

        return Json(result);
    }

    [HttpPost]
    public IActionResult CapNhatTrangThai(int id, string trangThai)
    {
        var don = _context.DonHangs.Find(id);
        if (don != null)
        {
            don.TrangThai = trangThai;
            _context.SaveChanges();
            return Json(new { success = true, message = "Cập nhật thành công!" });
        }
        return Json(new { success = false, message = "Không tìm thấy đơn hàng!" });
    }

    // API LẤY DỮ LIỆU BIỂU ĐỒ & ĐỒNG BỘ 3 THẺ THỐNG KÊ (CỘT ĐƯỢC CHỌN NẰM CHÍNH GIỮA)

    public async Task<IActionResult> GetDoanhThuTheoThoiGian(string loaiThongKe, DateTime? ngay)
    {
        try
        {
            DateTime targetDate = ngay ?? DateTime.Now;

            var labels = new List<string>();
            var data = new List<decimal>();

            // Biến dùng để tính toán cho 3 thẻ thống kê trên cùng
            decimal tongDoanhThu = 0;
            int tongDonHang = 0;

            var query = _context.DonHangs.Where(d => d.TrangThai == "DaThanhToan").AsQueryable();

            if (loaiThongKe == "ngay")
            {
                DateTime startDate = targetDate.Date.AddDays(-3);
                DateTime endDate = targetDate.Date.AddDays(3).AddTicks(-1).AddDays(1);

                var orders = await query.Where(d => d.NgayGioDatHang >= startDate && d.NgayGioDatHang <= endDate).ToListAsync();

                for (int i = 0; i <= 6; i++)
                {
                    DateTime d = startDate.AddDays(i);
                    labels.Add(d.ToString("dd/MM"));

                    var dailyOrders = orders.Where(x => x.NgayGioDatHang.Date == d.Date).ToList();
                    decimal dailyTotal = dailyOrders.Sum(x => x.TongTien);

                    data.Add(dailyTotal);
                    tongDoanhThu += dailyTotal;
                    tongDonHang += dailyOrders.Count;
                }
            }
            else if (loaiThongKe == "thang")
            {
                DateTime startDate = targetDate.AddMonths(-3);
                startDate = new DateTime(startDate.Year, startDate.Month, 1);

                DateTime endDate = targetDate.AddMonths(3);
                endDate = new DateTime(endDate.Year, endDate.Month, DateTime.DaysInMonth(endDate.Year, endDate.Month), 23, 59, 59);

                var orders = await query.Where(d => d.NgayGioDatHang >= startDate && d.NgayGioDatHang <= endDate).ToListAsync();

                for (int i = -3; i <= 3; i++)
                {
                    DateTime d = targetDate.AddMonths(i);
                    labels.Add(d.ToString("MM/yyyy"));

                    var monthlyOrders = orders.Where(x => x.NgayGioDatHang.Month == d.Month && x.NgayGioDatHang.Year == d.Year).ToList();
                    decimal monthlyTotal = monthlyOrders.Sum(x => x.TongTien);

                    data.Add(monthlyTotal);
                    tongDoanhThu += monthlyTotal;
                    tongDonHang += monthlyOrders.Count;
                }
            }
            else if (loaiThongKe == "nam")
            {
                int startYear = targetDate.Year - 3;
                int endYear = targetDate.Year + 3;

                DateTime startDate = new DateTime(startYear, 1, 1);
                DateTime endDate = new DateTime(endYear, 12, 31, 23, 59, 59);

                var orders = await query.Where(d => d.NgayGioDatHang >= startDate && d.NgayGioDatHang <= endDate).ToListAsync();

                for (int i = startYear; i <= endYear; i++)
                {
                    labels.Add($"Năm {i}");
                    var yearlyOrders = orders.Where(x => x.NgayGioDatHang.Year == i).ToList();
                    decimal yearlyTotal = yearlyOrders.Sum(x => x.TongTien);

                    data.Add(yearlyTotal);
                    tongDoanhThu += yearlyTotal;
                    tongDonHang += yearlyOrders.Count;
                }
            }

            // --- ĐỊNH DẠNG SỐ LIỆU CHO 3 THẺ THỐNG KÊ ---

            // 1. Tổng doanh thu
            string tongDoanhThuStr = tongDoanhThu.ToString("N0");
            if (tongDoanhThu >= 1000000) tongDoanhThuStr = (tongDoanhThu / 1000000m).ToString("0.##") + "M";
            else if (tongDoanhThu >= 1000) tongDoanhThuStr = (tongDoanhThu / 1000m).ToString("0.##") + "K";

            // 2. Tổng đơn hàng
            string tongDonHangStr = tongDonHang.ToString("N0");

            // 3. Giá trị TB / Đơn
            decimal giaTriTB = tongDonHang > 0 ? tongDoanhThu / tongDonHang : 0;
            string giaTriTBStr = "0K";
            if (giaTriTB >= 1000000) giaTriTBStr = (giaTriTB / 1000000m).ToString("0.##") + "M";
            else if (giaTriTB > 0) giaTriTBStr = (giaTriTB / 1000m).ToString("0.##") + "K";

            return Json(new
            {
                success = true,
                labels = labels,
                data = data,
                tongDoanhThuStr = tongDoanhThuStr,
                tongDonHangStr = tongDonHangStr,
                giaTriTBStr = giaTriTBStr
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
  
    // API LẤY DỮ LIỆU BIỂU ĐỒ TRÒN MÓN BÁN CHẠY THEO THỜI GIAN

    [HttpGet]
    public async Task<IActionResult> GetMonBanChayTheoThoiGian(string period = "7day")
    {
        try
        {
            DateTime startDate = DateTime.Today; // Tính từ 00:00:00 ngày hôm nay

            switch (period)
            {
                case "7day":
                    startDate = startDate.AddDays(-7);
                    break;
                case "1month":
                    startDate = startDate.AddMonths(-1);
                    break;
                case "1year":
                    startDate = startDate.AddYears(-1);
                    break;
                default:
                    startDate = startDate.AddDays(-7);
                    break;
            }

            // Truy vấn lấy dữ liệu chi tiết của các đơn đã thanh toán từ ngày startDate đến nay
            var monBanChayQuery = await _context.ChiTietDonHangs
                .Include(ct => ct.DonHang)
                .Include(ct => ct.MonAn)
                .Where(ct => ct.DonHang.TrangThai == "DaThanhToan" && ct.DonHang.NgayGioDatHang >= startDate)
                .GroupBy(ct => ct.MonAn.TenMon)
                .Select(g => new
                {
                    TenMon = g.Key,
                    SoLuong = g.Sum(ct => ct.SoLuong)
                })
                .OrderByDescending(x => x.SoLuong) // Sắp xếp bán chạy nhất lên đầu
                .Take(5) // FIX Ở ĐÂY: Chỉ lấy đúng 5 món cao nhất
                .ToListAsync();

            // Tách thành 2 mảng để vẽ Chart.js
            var labels = monBanChayQuery.Select(x => x.TenMon).ToArray();
            var data = monBanChayQuery.Select(x => x.SoLuong).ToArray();

            return Json(new
            {
                success = true,
                labels = labels,
                data = data
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
}

