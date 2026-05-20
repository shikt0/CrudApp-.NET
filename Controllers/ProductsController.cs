using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using CrudApp.Data;
using CrudApp.Models;

namespace CrudApp.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly AppDbContext _db;

        public ProductsController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Products
        public async Task<IActionResult> Index(string? search, string? category, string? sort, int page = 1)
        {
            int pageSize = 10;
            page = Math.Max(1, page);
            search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
            category = string.IsNullOrWhiteSpace(category) ? null : category.Trim();
            sort = string.IsNullOrWhiteSpace(sort) ? null : sort.Trim();

            var query = _db.Products.Include(p => p.CreatedByUser).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.Name.Contains(search) ||
                    (p.SKU != null && p.SKU.Contains(search)) ||
                    p.Category.Contains(search) ||
                    (p.Description != null && p.Description.Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(p => p.Category == category);

            query = sort switch
            {
                "name_asc"    => query.OrderBy(p => p.Name),
                "name_desc"   => query.OrderByDescending(p => p.Name),
                "price_asc"   => query.OrderBy(p => p.Price),
                "price_desc"  => query.OrderByDescending(p => p.Price),
                "stock_asc"   => query.OrderBy(p => p.Stock),
                "stock_desc"  => query.OrderByDescending(p => p.Stock),
                _             => query.OrderByDescending(p => p.CreatedAt)
            };

            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            if (totalPages > 0 && page > totalPages)
            {
                page = totalPages;
            }

            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var categories = await _db.Products
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.Category = category;
            ViewBag.Sort = sort;
            ViewBag.Categories = categories;
            ViewBag.CategoryOptions = new SelectList(categories, category);
            ViewBag.SortOptions = new SelectList(GetSortOptions(), "Value", "Text", sort ?? string.Empty);
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;

            return View(products);
        }

        // GET: /Products/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await _db.Products
                .Include(p => p.CreatedByUser)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();
            return View(product);
        }

        // GET: /Products/Create
        public IActionResult Create()
        {
            LoadCategories();
            return View(new Product());
        }

        // POST: /Products/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product model)
        {
            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(model);
            }

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            model.CreatedByUserId = userId;
            model.CreatedAt = DateTime.UtcNow;

            _db.Products.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Product '{model.Name}' created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Products/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            LoadCategories();
            return View(product);
        }

        // POST: /Products/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product model)
        {
            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(model);
            }

            var existing = await _db.Products.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Name = model.Name;
            existing.Description = model.Description;
            existing.Category = model.Category;
            existing.Price = model.Price;
            existing.Stock = model.Stock;
            existing.SKU = model.SKU;
            existing.IsActive = model.IsActive;
            existing.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            TempData["Success"] = $"Product '{existing.Name}' updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Products/Delete/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            string name = product.Name;
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Product '{name}' deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Products/ToggleStatus/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return Json(new { success = false });

            product.IsActive = !product.IsActive;
            product.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return Json(new { success = true, isActive = product.IsActive });
        }

        private void LoadCategories()
        {
            var predefined = new[] { "Electronics", "Clothing", "Food & Beverage", "Home & Garden", "Books", "Sports", "Toys", "Beauty", "Automotive", "Other" };
            ViewBag.CategoryList = predefined;
        }

        private static IReadOnlyList<SelectListItem> GetSortOptions()
        {
            return new List<SelectListItem>
            {
                new() { Value = string.Empty, Text = "Newest First" },
                new() { Value = "name_asc", Text = "Name A-Z" },
                new() { Value = "name_desc", Text = "Name Z-A" },
                new() { Value = "price_asc", Text = "Price: Low to High" },
                new() { Value = "price_desc", Text = "Price: High to Low" },
                new() { Value = "stock_asc", Text = "Stock: Low to High" },
                new() { Value = "stock_desc", Text = "Stock: High to Low" }
            };
        }
    }
}
