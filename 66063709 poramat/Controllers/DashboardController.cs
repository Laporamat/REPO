using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using _66063709_poramat.Data;
using Microsoft.EntityFrameworkCore;

namespace _66063709_poramat.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _db;

        public DashboardController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var totalSales = _db.Transactions.Where(t => t.Status != "Cancelled").Sum(t => t.FinalAmount);
            var totalUsers = _db.Users.Count();
            var totalEvents = _db.Events.Count();
            var recentTransactions = _db.Transactions
                .Include(t => t.Event)
                .OrderByDescending(t => t.TransactionDate)
                .Take(5)
                .ToList();

            ViewBag.TotalSales = totalSales;
            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalEvents = totalEvents;
            ViewBag.RecentTransactions = recentTransactions;

            return View();
        }
    }
}
