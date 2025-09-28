using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsletterApp.Data;
using System.Text;

namespace NewsletterApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly NewsletterContext _db;

        public AdminController(NewsletterContext db)
        {
            _db = db;
        }

        // GET: /admin
        [HttpGet("/admin")]
        public async Task<IActionResult> Index(string? search)
        {
            // Start with all subscribers
            var query = _db.Subscribers.AsQueryable();

            // If a search term is provided, filter by email
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(s => s.Email.Contains(search));
            }

            var subscribers = await query
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            ViewBag.Search = search; // to keep the search term in the view

            return View(subscribers);
        }

        // GET: /admin/export
        [HttpGet("/admin/export")]
        public async Task<IActionResult> Export()
        {
            var subscribers = await _db.Subscribers
                .OrderBy(s => s.CreatedAt)
                .ToListAsync();

            var csv = new StringBuilder();
            csv.AppendLine("Id,Email,CreatedAt");

            foreach (var sub in subscribers)
            {
                csv.AppendLine($"{sub.Id},{sub.Email},{sub.CreatedAt:yyyy-MM-dd HH:mm:ss}");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", "subscribers.csv");
        }
    }
}
