using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PhuongLinh.Buoi7.Data;
using PhuongLinh.Buoi7.Models;

namespace PhuongLinh.Buoi7.Controllers
{
    public class CategoryController : Controller
    {
        private readonly PhuongLinhBuoi7Context _context;

        public CategoryController(PhuongLinhBuoi7Context context)
        {
            _context = context;
        }

        // GET: Category
        //public async Task<IActionResult> Index()
        //{
        //    return View(await _context.Category.ToListAsync());
        //}
        // GET: Category
        //public async Task<IActionResult> Index(string searchString)
        //{
        //    // Lấy toàn bộ danh sách Category
        //    var categories = from c in _context.Category
        //                     select c;

        //    // Kiểm tra xem người dùng có nhập từ khóa tìm kiếm không
        //    if (!String.IsNullOrEmpty(searchString))
        //    {
        //        // Lọc các danh mục có tên chứa từ khóa tìm kiếm
        //        categories = categories.Where(s => s.Name.Contains(searchString));
        //    }

        //    // Trả về View cùng với danh sách đã được lọc (hoặc toàn bộ nếu không tìm kiếm)
        //    return View(await categories.ToListAsync());
        //}
        // GET: Category
        public async Task<IActionResult> Index(string searchString, int? pageNumber)
        {
            // Lưu lại từ khóa tìm kiếm để truyền vào các link phân trang
            ViewData["CurrentFilter"] = searchString;

            var categories = from c in _context.Category
                             select c;

            // Lọc theo từ khóa (nếu có)
            if (!String.IsNullOrEmpty(searchString))
            {
                categories = categories.Where(s => s.Name.Contains(searchString));
            }

            // --- LOGIC PHÂN TRANG ---
            int pageSize = 3; // Số lượng category  
            int pageIndex = pageNumber ?? 1;  

            // Đếm tổng số lượng bản ghi sau khi lọc
            int totalItems = await categories.CountAsync();

            // Tính tổng số trang  
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Nếu không có dữ liệu, gán tổng số trang = 1 để tránh lỗi hiển thị
            if (totalPages == 0) totalPages = 1;

            // Truyền thông tin ra View
            ViewBag.CurrentPage = pageIndex;
            ViewBag.TotalPages = totalPages;

            // Lấy dữ liệu của trang hiện tại bằng Skip và Take
            var items = await categories.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();

            return View(items);
        }
        // GET: Category/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Category
                .FirstOrDefaultAsync(m => m.CategoryId == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // GET: Category/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Category/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoryId,Name")] Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Add(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: Category/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Category.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // POST: Category/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CategoryId,Name")] Category category)
        {
            if (id != category.CategoryId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(category);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryExists(category.CategoryId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: Category/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Category
                .FirstOrDefaultAsync(m => m.CategoryId == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // POST: Category/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Category.FindAsync(id);
            if (category != null)
            {
                _context.Category.Remove(category);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CategoryExists(int id)
        {
            return _context.Category.Any(e => e.CategoryId == id);
        }
    }
}
