using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using _66063709_poramat.Data;
using _66063709_poramat.Models;
using Microsoft.EntityFrameworkCore;

namespace _66063709_poramat.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EventController : Controller
    {
        private readonly AppDbContext _db;

        public EventController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult SalesReport()
        {
            var sales = _db.Transactions
                .Include(t => t.Event)
                .Include(t => t.Promotion)
                .OrderByDescending(t => t.TransactionDate)
                .ToList();
            
            ViewBag.TotalSales = sales.Sum(s => s.FinalAmount);
            ViewBag.TotalTransactions = sales.Count;
            ViewBag.TicketSales = sales.Where(s => s.TransactionType == "Ticket").Sum(s => s.FinalAmount);
            ViewBag.BoothSales = sales.Where(s => s.TransactionType == "BoothRental").Sum(s => s.FinalAmount);

            return View(sales);
        }

        public IActionResult Index()
        {
            var events = _db.Events.ToList();
            return View(events);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Event());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Event model)
        {
            if (ModelState.IsValid)
            {
                _db.Events.Add(model);
                _db.SaveChanges();
                TempData["Success"] = "สร้างอีเว้นท์ใหม่สำเร็จ!";
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var ev = _db.Events.Find(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Event model)
        {
            if (ModelState.IsValid)
            {
                var existing = _db.Events.Find(model.Id);
                if (existing == null) return NotFound();

                existing.Title = model.Title;
                existing.Description = model.Description;
                existing.ImageUrl = model.ImageUrl;
                existing.Date = model.Date;
                existing.Location = model.Location;
                existing.Category = model.Category;
                existing.Status = model.Status;
                existing.FloorPlanImageUrl = model.FloorPlanImageUrl;
                existing.EndDate = model.EndDate;
                existing.Organizer = model.Organizer;
                existing.Schedule = model.Schedule;
                existing.Price = model.Price;
                existing.Capacity = model.Capacity;

                _db.SaveChanges();
                TempData["Success"] = "แก้ไขอีเว้นท์เรียบร้อย!";
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ev = _db.Events.Find(id);
            if (ev != null)
            {
                _db.Events.Remove(ev);
                _db.SaveChanges();
                TempData["Success"] = "ลบอีเว้นท์เรียบร้อยแล้ว";
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Seed()
        {
            if (!_db.Events.Any())
            {
                var events = new List<Event>
                {
                    new Event { 
                        Title = "Bangkok Motor Show 2026", 
                        Description = "งานแสดงรถยนต์ที่ยิ่งใหญ่ที่สุดในอาเซียน รวบรวมนวัตกรรมยานยนต์จากทุกมุมโลก พร้อมโปรโมชั่นสุดพิเศษที่คุณไม่ควรพลาด",
                        ImageUrl = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?auto=format&fit=crop&w=1470&q=80",
                        Date = "25 มี.ค. - 5 เม.ย. 2026",
                        Location = "IMPACT Challenger, Muang Thong Thani",
                        Category = "Exhibition",
                        Status = "Upcoming",
                        FloorPlanImageUrl = "https://images.unsplash.com/photo-1511795409834-ef04bbd61622?auto=format&fit=crop&w=1469&q=80"
                    },
                    new Event { 
                        Title = "Summer Music Festival 2026", 
                        Description = "เทศกาลดนตรีริมชายหาดที่ร้อนแรงที่สุดในพัทยา พบกับศิลปินระดับแนวหน้าและดีเจชื่อดังที่จะมาสร้างความสนุกตลอด 3 วัน 3 คืน",
                        ImageUrl = "https://images.unsplash.com/photo-1459749411177-042180ce673c?auto=format&fit=crop&w=1470&q=80",
                        Date = "10 - 12 เม.ย. 2026",
                        Location = "Pattaya Beach",
                        Category = "Concert",
                        Status = "Active",
                        FloorPlanImageUrl = "https://images.unsplash.com/photo-1492684223066-81342ee5ff30?auto=format&fit=crop&w=1470&q=80"
                    },
                    new Event { 
                        Title = "Tech Conference Thailand", 
                        Description = "งานประชุมสัมมนาด้านเทคโนโลยีที่รวมเหล่านักพัฒนาและผู้นำด้านนวัตกรรมมาแบ่งปันความรู้และประสบการณ์ในโลกดิจิทัล",
                        ImageUrl = "https://images.unsplash.com/photo-1540575861501-7ad060e29ad3?auto=format&fit=crop&w=1470&q=80",
                        Date = "15 พ.ค. 2026",
                        Location = "BITEC Bangna",
                        Category = "Tech",
                        Status = "Upcoming",
                        FloorPlanImageUrl = "https://images.unsplash.com/photo-1505373877841-8d25f7d46678?auto=format&fit=crop&w=1470&q=80"
                    },
                    new Event { 
                        Title = "Book Expo Thailand 2026", 
                        Description = "มหกรรมหนังสือระดับชาติ รวบรวมหนังสือจากสำนักพิมพ์ชั้นนำทั่วประเทศ พร้อมกิจกรรมเสวนาจากนักเขียนชื่อดัง",
                        ImageUrl = "https://images.unsplash.com/photo-1524995997946-a1c2e315a42f?auto=format&fit=crop&w=1470&q=80",
                        Date = "20 - 30 พ.ค. 2026",
                        Location = "QSNCC",
                        Category = "Exhibition",
                        Status = "Coming Soon",
                        FloorPlanImageUrl = "https://images.unsplash.com/photo-1481627834876-b7833e8f5570?auto=format&fit=crop&w=1470&q=80"
                    },
                    new Event { 
                        Title = "Thailand Coffee Fest 2026", 
                        Description = "งานเทศกาลสำหรับคนรักกาแฟที่ใหญ่ที่สุด พบกับเมล็ดกาแฟสายพันธุ์ดีและบาริสต้าฝีมือเยี่ยมจากทั่วโลก",
                        ImageUrl = "https://images.unsplash.com/photo-1495474472287-4d71bcdd2085?auto=format&fit=crop&w=1470&q=80",
                        Date = "1 - 4 ก.ค. 2026",
                        Location = "IMPACT Exhibition Center",
                        Category = "Exhibition",
                        Status = "Upcoming",
                        FloorPlanImageUrl = "https://images.unsplash.com/photo-1442512595331-e89e73853f31?auto=format&fit=crop&w=1470&q=80"
                    },
                    new Event { 
                        Title = "Rock on the Beach", 
                        Description = "คอนเสิร์ตร็อกริมทะเลหัวหิน ปลดปล่อยความมันส์ไปกับวงร็อกแถวหน้าของเมืองไทยภายใต้แสงจันทร์",
                        ImageUrl = "https://images.unsplash.com/photo-1470225620780-dba8ba36b745?auto=format&fit=crop&w=1470&q=80",
                        Date = "15 ส.ค. 2026",
                        Location = "Hua Hin Beach",
                        Category = "Concert",
                        Status = "Upcoming",
                        FloorPlanImageUrl = "https://images.unsplash.com/photo-1501386761578-eac5c94b800a?auto=format&fit=crop&w=1470&q=80"
                    },
                    new Event { 
                        Title = "Startup World Cup Thailand", 
                        Description = "การแข่งขันพิชชิ่งไอเดียธุรกิจสตาร์ทอัพระดับโลก เพื่อเฟ้นหาตัวแทนประเทศไทยไปแข่งรอบชิงชนะเลิศที่ซิลิคอนวัลเลย์",
                        ImageUrl = "https://images.unsplash.com/photo-1559136555-9303baea8ebd?auto=format&fit=crop&w=1470&q=80",
                        Date = "10 ก.ย. 2026",
                        Location = "True Digital Park",
                        Category = "Tech",
                        Status = "Upcoming",
                        FloorPlanImageUrl = "https://images.unsplash.com/photo-1515187029135-18ee286d815b?auto=format&fit=crop&w=1470&q=80"
                    },
                    new Event { 
                        Title = "Thailand International Food Expo", 
                        Description = "มหกรรมอาหารนานาชาติ รวบรวมเมนูเด็ดจากเชฟมิชลินและวัตถุดิบพรีเมียมจากทั่วทุกมุมโลก",
                        ImageUrl = "https://images.unsplash.com/photo-1555939594-58d7cb561ad1?auto=format&fit=crop&w=1470&q=80",
                        Date = "1 - 5 ต.ค. 2026",
                        Location = "BITEC Bangna",
                        Category = "Exhibition",
                        Status = "Upcoming",
                        FloorPlanImageUrl = "https://images.unsplash.com/photo-1504674900247-0877df9cc836?auto=format&fit=crop&w=1470&q=80"
                    },
                    new Event { 
                        Title = "E-Sports Thailand Championship", 
                        Description = "การแข่งขันเกมออนไลน์สุดยิ่งใหญ่ ชิงเงินรางวัลรวมกว่า 1 ล้านบาท พร้อมกิจกรรมจากค่ายเกมชั้นนำ",
                        ImageUrl = "https://images.unsplash.com/photo-1542751371-adc38448a05e?auto=format&fit=crop&w=1470&q=80",
                        Date = "20 - 22 พ.ย. 2026",
                        Location = "CentralWorld Live",
                        Category = "Tech",
                        Status = "Upcoming",
                        FloorPlanImageUrl = "https://images.unsplash.com/photo-1511512578047-dfb367046420?auto=format&fit=crop&w=1470&q=80"
                    },
                    new Event { 
                        Title = "Bangkok Countdown 2027", 
                        Description = "ร่วมเฉลิมฉลองค่ำคืนส่งท้ายปีเก่าต้อนรับปีใหม่กับการแสดงพลุสุดตระการตาและคอนเสิร์ตจากศิลปินดัง",
                        ImageUrl = "https://images.unsplash.com/photo-1467810563316-b5476525c0f9?auto=format&fit=crop&w=1470&q=80",
                        Date = "31 ธ.ค. 2026",
                        Location = "ICONSIAM Riverside",
                        Category = "Concert",
                        Status = "Upcoming",
                        FloorPlanImageUrl = "https://images.unsplash.com/photo-1533174072545-7a4b6ad7a6c3?auto=format&fit=crop&w=1470&q=80"
                    }
                };
                _db.Events.AddRange(events);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
