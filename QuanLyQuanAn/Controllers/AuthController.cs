using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; // Thêm thư viện này để dùng Session
using System.Linq;

public class AuthController : Controller
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    // GET: Login
    public IActionResult Login()
    {
        return View();
    }

    // POST: Login
    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        var user = _context.NhanViens
            .FirstOrDefault(x => x.Username == username && x.Password == password);

        if (user == null)
        {
            ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
            return View();
        }

        // LƯU TRẠNG THÁI ĐĂNG NHẬP VÀO SESSION
        HttpContext.Session.SetString("Username", user.Username);
        HttpContext.Session.SetString("Role", user.Role);

        // ĐIỀU HƯỚNG VỀ ĐÚNG CONTROLLER CỦA TỪNG ROLE
        if (user.Role == "QuanLy")
            return RedirectToAction("Index", "QuanLy"); // Chuyển sang QuanLyController

        if (user.Role == "BoiBan")
            return RedirectToAction("Index", "BoiBan"); // Chuyển sang BoiBanController

        if (user.Role == "Bep")
            return RedirectToAction("Index", "Bep");    // Chuyển sang BepController

        return View();
    }

    // HÀM ĐĂNG XUẤT
    public IActionResult Logout()
    {
        // Xóa sạch mọi thông tin đăng nhập trong phiên làm việc
        HttpContext.Session.Clear();

        // Đẩy người dùng về lại trang Đăng nhập
        return RedirectToAction("Login", "Auth");
    }
}