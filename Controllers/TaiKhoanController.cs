using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using quanlisanpham.Filters;
using quanlisanpham.Models;

namespace quanlisanpham.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly QuanLyThietBiContext _context;

        public TaiKhoanController(QuanLyThietBiContext context)
        {
            _context = context;
        }

        [AuthFilter("Admin")]
        public async Task<IActionResult> Index()
        {
            return View(await _context.TaiKhoans.ToListAsync());
        }

        [AuthFilter("Admin")]
        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();

            var taiKhoan = await _context.TaiKhoans
                .FirstOrDefaultAsync(m => m.TenDangNhap == id);

            if (taiKhoan == null) return NotFound();

            return View(taiKhoan);
        }

        // ✅ Bỏ AuthFilter để ai cũng có thể truy cập trang đăng ký
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("TenDangNhap,MatKhau,HoTen,Email,SoDienThoai,VaiTro,TrangThai")] TaiKhoan taiKhoan)
        {
            if (ModelState.IsValid)
            {
                // ✅ Mặc định vai trò KhachHang và kích hoạt tài khoản khi tự đăng ký
                taiKhoan.VaiTro = "KhachHang";
                taiKhoan.TrangThai = true;

                _context.Add(taiKhoan);
                await _context.SaveChangesAsync();

                // ✅ Sau khi đăng ký thành công, chuyển về trang đăng nhập
                return RedirectToAction("Login", "Account");
            }
            return View(taiKhoan);
        }

        [AuthFilter("Admin")]
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();

            var taiKhoan = await _context.TaiKhoans.FindAsync(id);
            if (taiKhoan == null) return NotFound();

            return View(taiKhoan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthFilter("Admin")]
        public async Task<IActionResult> Edit(string id,
            [Bind("TenDangNhap,MatKhau,HoTen,Email,SoDienThoai,VaiTro,TrangThai")] TaiKhoan taiKhoan)
        {
            if (id != taiKhoan.TenDangNhap) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(taiKhoan);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TaiKhoanExists(taiKhoan.TenDangNhap)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(taiKhoan);
        }

        [AuthFilter("Admin")]
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();

            var taiKhoan = await _context.TaiKhoans
                .FirstOrDefaultAsync(m => m.TenDangNhap == id);

            if (taiKhoan == null) return NotFound();

            return View(taiKhoan);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AuthFilter("Admin")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var taiKhoan = await _context.TaiKhoans.FindAsync(id);
            if (taiKhoan != null)
            {
                _context.TaiKhoans.Remove(taiKhoan);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TaiKhoanExists(string id)
        {
            return _context.TaiKhoans.Any(e => e.TenDangNhap == id);
        }
    }
}