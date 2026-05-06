using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using quanlisanpham.Models;

namespace quanlisanpham.Controllers
{
    public class AccountController : Controller
    {
        private readonly QuanLyThietBiContext _context;

        public AccountController(QuanLyThietBiContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [HttpPost]
public async Task<IActionResult> Login(string tenDangNhap, string matKhau)
{
    var tk = await _context.TaiKhoans
        .FirstOrDefaultAsync(x => x.TenDangNhap == tenDangNhap
                               && x.MatKhau == matKhau
                               && x.TrangThai == true);

    if (tk == null)
    {
        ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu";
        return View();
    }

    HttpContext.Session.SetString("TenDangNhap", tk.TenDangNhap);
    HttpContext.Session.SetString("HoTen", tk.HoTen ?? "");
    HttpContext.Session.SetString("VaiTro", tk.VaiTro ?? "");

    // ✅ Redirect theo vai trò
    if (tk.VaiTro == "Admin")
        return RedirectToAction("Index", "TaiKhoan");
    
    return RedirectToAction("Index", "Home"); // KhachHang về trang chủ
}

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}