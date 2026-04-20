using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using _66063709_poramat.Models;
using _66063709_poramat.Data;

namespace _66063709_poramat.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index(string search, string category)
        {
            // ลบอีเว้นท์ที่หมดอายุโดยอัตโนมัติ
            var pastEvents = _db.Events.Where(e => e.EndDate.HasValue && e.EndDate < DateTime.Today).ToList();
            if (pastEvents.Any())
            {
                _db.Events.RemoveRange(pastEvents);
                _db.SaveChanges();
            }

            var query = _db.Events.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(e => e.Title.Contains(search) || e.Description.Contains(search));
            }

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(e => e.Category == category);
            }

            var events = query.ToList();
            
            // ถ้ายังไม่มีข้อมูลใน DB ให้ใช้ข้อมูลจำลองชั่วคราวเพื่อให้หน้าเว็บไม่ว่าง
            if (!events.Any() && string.IsNullOrEmpty(search) && string.IsNullOrEmpty(category))
            {
                events = new List<Event>
                {
                    new Event { 
                        Id = 1, 
                        Title = "Bangkok Motor Show 2026", 
                        ImageUrl = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?auto=format&fit=crop&w=800&q=80",
                        Date = "25 มี.ค. - 5 เม.ย. 2026",
                        Location = "IMPACT Challenger",
                        Category = "Exhibition",
                        Status = "Upcoming",
                        FloorPlanImageUrl = "https://images.unsplash.com/photo-1511795409834-ef04bbd61622?auto=format&fit=crop&w=1469&q=80"
                    },
                    new Event { 
                        Id = 2, 
                        Title = "Summer Music Festival 2026", 
                        ImageUrl = "https://images.unsplash.com/photo-1459749411177-042180ce673c?auto=format&fit=crop&w=800&q=80",
                        Date = "10 - 12 เม.ย. 2026",
                        Location = "Pattaya Beach",
                        Category = "Concert",
                        Status = "Active",
                        FloorPlanImageUrl = "https://images.unsplash.com/photo-1492684223066-81342ee5ff30?auto=format&fit=crop&w=1470&q=80"
                    }
                };
            }

            // Fetch a promotion for the popup if needed
            if (TempData.ContainsKey("ShowPromotion"))
            {
                var randomPromo = _db.Promotions.Where(p => p.Status == "Active" && p.EndDate >= DateTime.Now).OrderBy(r => Guid.NewGuid()).FirstOrDefault();
                ViewBag.FeaturedPromotion = randomPromo;
            }

            return View(events);
        }

        public IActionResult EventDetail(int id)
        {
            var eventItem = _db.Events.Find(id);
            
            // กรณีไม่มีใน DB (อาจจะใช้ข้อมูลจำลองจาก Index)
            if (eventItem == null)
            {
                var fallbackEvents = new List<Event>
                {
                    new Event { 
                        Id = 1, 
                        Title = "Bangkok Motor Show 2026", 
                        Description = "งานแสดงรถยนต์ที่ยิ่งใหญ่ที่สุดในอาเซียน รวบรวมนวัตกรรมยานยนต์จากทุกมุมโลก พร้อมโปรโมชั่นสุดพิเศษที่คุณไม่ควรพลาด",
                        ImageUrl = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?auto=format&fit=crop&w=1470&q=80",
                        Date = "25 มี.ค. - 5 เม.ย. 2026",
                        Location = "IMPACT Challenger, Muang Thong Thani",
                        Category = "Exhibition",
                        Status = "Upcoming",
                        FloorPlanImageUrl = "https://images.unsplash.com/photo-1511795409834-ef04bbd61622?auto=format&fit=crop&w=1469&q=80"
                    }
                };
                eventItem = fallbackEvents.FirstOrDefault(e => e.Id == id) ?? fallbackEvents[0];
            }
            
            return View(eventItem);
        }

        public IActionResult Services()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Pricing()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Promotions()
        {
            var activePromotions = _db.Promotions
                .Where(p => p.Status == "Active" && p.EndDate >= DateTime.Now)
                .OrderByDescending(p => p.CreatedAt)
                .Take(6) // แสดงแค่ 6 รายการล่าสุดพอ ไม่ให้เยอะเกินไป
                .ToList();
            return View(activePromotions);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
