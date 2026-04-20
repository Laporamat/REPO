using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using _66063709_poramat.Data;
using _66063709_poramat.Models;
using Microsoft.EntityFrameworkCore;

namespace _66063709_poramat.Controllers
{
    [Authorize] // ต้องล็อกอินก่อนจอง
    public class BookingController : Controller
    {
        private readonly AppDbContext _db;
        private readonly _66063709_poramat.Services.IEmailService _emailService;

        public BookingController(AppDbContext db, _66063709_poramat.Services.IEmailService emailService)
        {
            _db = db;
            _emailService = emailService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ticket(int eventId, int quantity)
        {
            var ev = _db.Events.Find(eventId);
            if (ev == null) return NotFound();

            // ตรวจสอบจำนวนที่นั่งว่าง
            var bookedQuantity = _db.Transactions
                .Where(t => t.EventId == eventId && t.Status != "Cancelled")
                .Sum(t => (int?)t.Quantity) ?? 0;
            
            if (ev.Capacity > 0 && bookedQuantity + quantity > ev.Capacity)
            {
                TempData["Error"] = "ขออภัย จำนวนที่นั่งไม่เพียงพอ";
                return RedirectToAction("EventDetail", "Home", new { id = eventId });
            }

            decimal ticketPrice = ev.Price > 0 ? ev.Price : 500; // ใช้ราคาจาก DB ถ้าไม่มีให้ใช้ 500
            decimal totalAmount = ticketPrice * quantity;

            ViewBag.Event = ev;
            ViewBag.Quantity = quantity;
            ViewBag.TotalAmount = totalAmount;

            return View("~/Views/Booking/Checkout.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApplyPromotion(string code, decimal currentAmount)
        {
            var promo = _db.Promotions.FirstOrDefault(p => p.DiscountCode == code && p.Status == "Active" && p.EndDate >= DateTime.Now);
            if (promo == null)
            {
                return Json(new { success = false, message = "รหัสโปรโมชั่นไม่ถูกต้องหรือหมดอายุ" });
            }

            decimal discount = 0;
            if (promo.PromotionType == "Percentage")
            {
                discount = currentAmount * (promo.DiscountValue / 100);
            }
            else if (promo.PromotionType == "Fixed")
            {
                discount = promo.DiscountValue;
            }

            return Json(new { 
                success = true, 
                discount = discount, 
                finalAmount = currentAmount - discount,
                promoId = promo.Id,
                message = $"ใช้โปรโมชั่น '{promo.Title}' สำเร็จ!"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmPayment(int eventId, int quantity, decimal amount, decimal discount, int? promotionId, string paymentMethod, string details)
        {
            var ev = _db.Events.Find(eventId);
            if (ev == null) return NotFound();

            var username = User.Identity?.Name;
            var user = _db.Users.FirstOrDefault(u => u.Username == username);

            var transaction = new Transaction
            {
                Username = username ?? "Guest",
                TransactionType = "Ticket",
                EventId = eventId,
                Quantity = quantity,
                PromotionId = promotionId,
                Amount = amount,
                Discount = discount,
                FinalAmount = amount - discount,
                PaymentMethod = paymentMethod,
                Installments = 1,
                TransactionDate = DateTime.Now,
                Status = "Completed",
                TicketCode = "TKT-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                Details = details ?? $"จองตั๋วเข้างาน {ev.Title} จำนวน {quantity} ใบ"
            };

            _db.Transactions.Add(transaction);
            _db.SaveChanges();

            // ส่งอีเมลยืนยัน
            if (user != null && !string.IsNullOrEmpty(user.Email))
            {
                try
                {
                    string subject = $"ยืนยันการจองตั๋ว: {ev.Title}";
                    string body = $@"
                        <div style='font-family: sans-serif; padding: 20px; border: 1px solid #eee; border-radius: 10px; max-width: 600px; margin: 0 auto;'>
                            <h2 style='color: #0d6efd;'>ขอบคุณสำหรับการสั่งซื้อ!</h2>
                            <p>การจองตั๋วสำหรับงาน <strong>{ev.Title}</strong> ของคุณเสร็จสมบูรณ์แล้ว</p>
                            <div style='background: #f8f9fa; padding: 15px; border-radius: 8px; margin: 20px 0;'>
                                <p style='margin: 5px 0;'><strong>รหัสตั๋ว:</strong> {transaction.TicketCode}</p>
                                <p style='margin: 5px 0;'><strong>จำนวน:</strong> {quantity} ใบ</p>
                                <p style='margin: 5px 0;'><strong>ยอดชำระสุทธิ:</strong> ฿{(amount - discount).ToString("N2")}</p>
                            </div>
                            <p>คุณสามารถดูรายละเอียดตั๋วและดาวน์โหลดได้ที่หน้าประวัติการจองในเว็บไซต์ของเรา</p>
                            <hr style='border: 0; border-top: 1px solid #eee; margin: 20px 0;'>
                            <p style='font-size: 12px; color: #666; text-align: center;'>นี่เป็นอีเมลอัตโนมัติ กรุณาอย่าตอบกลับ</p>
                        </div>";

                    await _emailService.SendEmailAsync(user.Email, subject, body);
                }
                catch { /* Ignore email errors for now */ }
            }

            TempData["Success"] = $"ชำระเงินค่าตั๋ว {ev.Title} สำเร็จ!";
            return RedirectToAction("History");
        }

        [HttpPost]
        [Authorize]
        public IActionResult CancelBooking(int id)
        {
            var username = User.Identity?.Name;
            var transaction = _db.Transactions.FirstOrDefault(t => t.Id == id && t.Username == username);
            if (transaction == null) return Json(new { success = false, message = "ไม่พบรายการที่ต้องการยกเลิก" });

            if (transaction.Status == "Cancelled") return Json(new { success = false, message = "รายการนี้ถูกยกเลิกไปแล้ว" });

            transaction.Status = "Cancelled";
            _db.SaveChanges();

            return Json(new { success = true, message = "ยกเลิกรายการจองเรียบร้อยแล้ว" });
        }

        [Authorize]
        public IActionResult TicketDetail(int id)
        {
            var username = User.Identity?.Name;
            var transaction = _db.Transactions.FirstOrDefault(t => t.Id == id && t.Username == username);
            if (transaction == null) return NotFound();

            return View(transaction);
        }

        public IActionResult History()
        {
            var username = User.Identity?.Name;
            var history = _db.Transactions
                .Include(t => t.Event)
                .Where(t => t.Username == username)
                .OrderByDescending(t => t.TransactionDate)
                .ToList();
            
            return View(history);
        }
    }
}
