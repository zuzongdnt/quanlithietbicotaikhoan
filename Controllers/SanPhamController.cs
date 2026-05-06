using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using quanlisanpham.Filters;  // ← THÊM DÒNG NÀY
using quanlisanpham.Models;

namespace quanlisanpham.Controllers
{
    public class SanPhamController : Controller
    {
        private readonly QuanLyThietBiContext _context;

        public SanPhamController(QuanLyThietBiContext context)
        {
            _context = context;
        }

        // ✅ Ai cũng xem được (không cần đăng nhập)
        public async Task<IActionResult> Index(string maLoai)
        {
            var query = _context.SanPhams.Include(s => s.MaLoaiNavigation).AsQueryable();

            if (!string.IsNullOrEmpty(maLoai))
                query = query.Where(s => s.MaLoai == maLoai);

            return View(await query.ToListAsync());
        }

        // ✅ Ai cũng xem chi tiết
        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams
                .Include(s => s.MaLoaiNavigation)
                .FirstOrDefaultAsync(m => m.MaSp == id);

            if (sanPham == null) return NotFound();

            return View(sanPham);
        }

        // 🔒 Chỉ Admin
        [AuthFilter("Admin")]
        public IActionResult Create()
        {
            ViewData["MaLoai"] = new SelectList(_context.LoaiLaptops, "MaLoai", "MaLoai");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthFilter("Admin")]
        public async Task<IActionResult> Create(
            [Bind("MaSp,MaLoai,TenSp,GiaBan,SoLuongTon,Cpu,Ram,OCung,Vga,ManHinh,HeDieuHanh,Pin,TrongLuong,ChatLieu,NamRaMat,HinhAnh,TrangThai")]
            SanPham sanPham)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sanPham);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaLoai"] = new SelectList(_context.LoaiLaptops, "MaLoai", "MaLoai", sanPham.MaLoai);
            return View(sanPham);
        }

        // 🔒 Chỉ Admin
        [AuthFilter("Admin")]
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null) return NotFound();

            ViewData["MaLoai"] = new SelectList(_context.LoaiLaptops, "MaLoai", "MaLoai", sanPham.MaLoai);
            return View(sanPham);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthFilter("Admin")]
        public async Task<IActionResult> Edit(string id,
            [Bind("MaSp,MaLoai,TenSp,GiaBan,SoLuongTon,Cpu,Ram,OCung,Vga,ManHinh,HeDieuHanh,Pin,TrongLuong,ChatLieu,NamRaMat,HinhAnh,TrangThai")]
            SanPham sanPham)
        {
            if (id != sanPham.MaSp) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sanPham);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SanPhamExists(sanPham.MaSp)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaLoai"] = new SelectList(_context.LoaiLaptops, "MaLoai", "MaLoai", sanPham.MaLoai);
            return View(sanPham);
        }

        // 🔒 Chỉ Admin
        [AuthFilter("Admin")]
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams
                .Include(s => s.MaLoaiNavigation)
                .FirstOrDefaultAsync(m => m.MaSp == id);

            if (sanPham == null) return NotFound();

            return View(sanPham);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AuthFilter("Admin")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham != null)
            {
                _context.SanPhams.Remove(sanPham);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ✅ Khách hàng thêm giỏ hàng (cần đăng nhập)
        [AuthFilter]
        public IActionResult ThemVaoGio(string id)
        {
            // TODO: Logic thêm vào giỏ hàng
            TempData["Message"] = $"Đã thêm sản phẩm {id} vào giỏ hàng!";
            return RedirectToAction(nameof(Index));
        }

        private bool SanPhamExists(string id)
        {
            return _context.SanPhams.Any(e => e.MaSp == id);
        }
    }
}