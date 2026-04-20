using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using _66063709_poramat.Data;
using _66063709_poramat.Models;
using System.Security.Claims;

namespace _66063709_poramat.Controllers
{
    public class PromotionController : Controller
    {
        private readonly AppDbContext _db;

        public PromotionController(AppDbContext db)
        {
            _db = db;
        }

        // --- Admin Actions ---
        
        [Authorize(Roles = "Admin")]
        public IActionResult Manage()
        {
            var promotions = _db.Promotions.OrderByDescending(p => p.CreatedAt).ToList();
            return View(promotions);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Promotion());
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Promotion promotion)
        {
            if (ModelState.IsValid)
            {
                promotion.CreatedBy = User.Identity?.Name ?? "Admin";
                promotion.CreatedAt = DateTime.Now;
                _db.Promotions.Add(promotion);
                _db.SaveChanges();
                TempData["Success"] = "สร้างโปรโมชั่นสำเร็จ!";
                return RedirectToAction("Manage");
            }
            return View(promotion);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var promotion = _db.Promotions.Find(id);
            if (promotion == null) return NotFound();
            return View(promotion);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Promotion promotion)
        {
            if (ModelState.IsValid)
            {
                var existing = _db.Promotions.Find(promotion.Id);
                if (existing == null) return NotFound();

                existing.Title = promotion.Title;
                existing.Description = promotion.Description;
                existing.PromotionType = promotion.PromotionType;
                existing.DiscountValue = promotion.DiscountValue;
                existing.DiscountCode = promotion.DiscountCode;
                existing.StartDate = promotion.StartDate;
                existing.EndDate = promotion.EndDate;
                existing.Status = promotion.Status;

                _db.SaveChanges();
                TempData["Success"] = "อัปเดตโปรโมชั่นสำเร็จ!";
                return RedirectToAction("Manage");
            }
            return View(promotion);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var promotion = _db.Promotions.Find(id);
            if (promotion != null)
            {
                _db.Promotions.Remove(promotion);
                _db.SaveChanges();
                TempData["Success"] = "ลบโปรโมชั่นเรียบร้อยแล้ว";
            }
            return RedirectToAction("Manage");
        }

        // --- Shop/Booth Actions ---

        [Authorize(Roles = "Shop")]
        public IActionResult Index()
        {
            // บูธดูโปรโมชั่นที่ Admin สร้างมาให้
            var activePromotions = _db.Promotions
                .Where(p => p.Status == "Active" && p.EndDate >= DateTime.Now)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();
            return View(activePromotions);
        }
    }
}
