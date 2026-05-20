using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using CrudApp.Data;

namespace CrudApp.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalProducts = await _db.Products.CountAsync();
            ViewBag.ActiveProducts = await _db.Products.CountAsync(p => p.IsActive);
            ViewBag.TotalUsers = await _db.Users.CountAsync();
            ViewBag.TotalValue = await _db.Products
                .Where(p => p.IsActive)
                .SumAsync(p => (decimal?)p.Price * p.Stock) ?? 0;

            ViewBag.RecentProducts = await _db.Products
                .OrderByDescending(p => p.CreatedAt)
                .Take(5)
                .ToListAsync();

            ViewBag.LowStockProducts = await _db.Products
                .Where(p => p.Stock < 10 && p.IsActive)
                .OrderBy(p => p.Stock)
                .Take(5)
                .ToListAsync();

            return View();
        }
    }
}
