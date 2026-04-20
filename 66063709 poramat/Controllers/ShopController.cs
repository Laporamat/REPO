using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using _66063709_poramat.Data;
using _66063709_poramat.Models;

namespace _66063709_poramat.Controllers
{
    [Authorize(Roles = "Shop")]
    public class ShopController : Controller
    {
        private readonly AppDbContext _db;

        public ShopController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Payment()
        {
            // ดึงโปรโมชั่นที่ใช้งานได้ไปให้เลือกในหน้าชำระเงิน
            var promos = _db.Promotions
                .Where(p => p.Status == "Active" && p.EndDate >= DateTime.Now)
                .ToList();
            ViewBag.Promotions = promos;
            return View();
        }

        [HttpPost]
        public IActionResult ProcessPayment(decimal amount, string method, int installments, int? promotionId)
        {
            decimal discount = 0;
            decimal finalAmount = amount;
            string message = "";
            string promoInfo = "";

            if (promotionId.HasValue)
            {
                var promo = _db.Promotions.Find(promotionId.Value);
                if (promo != null)
                {
                    if (promo.PromotionType == "Percentage")
                    {
                        discount = amount * (promo.DiscountValue / 100);
                        promoInfo = $"ส่วนลด {promo.DiscountValue}% ({promo.Title})";
                    }
                    else if (promo.PromotionType == "Fixed")
                    {
                        discount = promo.DiscountValue;
                        promoInfo = $"ส่วนลด {promo.DiscountValue} บาท ({promo.Title})";
                    }
                    else if (promo.PromotionType == "FullPayment" && installments == 1)
                    {
                        discount = amount * (promo.DiscountValue / 100);
                        promoInfo = $"ส่วนลดจ่ายเต็มจำนวน {promo.DiscountValue}% ({promo.Title})";
                    }
                }
            }

            finalAmount = amount - discount;

            // บันทึกธุรกรรมลงฐานข้อมูล
            var transaction = new Transaction
            {
                Username = User.Identity?.Name ?? "Guest",
                TransactionType = "BoothRental",
                PromotionId = promotionId,
                Amount = amount,
                Discount = discount,
                FinalAmount = finalAmount,
                PaymentMethod = method,
                Installments = installments,
                TransactionDate = DateTime.Now,
                Status = "Completed",
                Details = "เช่าพื้นที่บูธสำหรับงานอีเว้นท์"
            };

            _db.Transactions.Add(transaction);
            _db.SaveChanges();

            if (installments == 1)
            {
                message = $"ชำระเต็มจำนวน {promoInfo} ยอดสุทธิ: {finalAmount:N2} บาท";
            }
            else
            {
                decimal monthly = finalAmount / installments;
                message = $"ชำระแบบผ่อน {installments} งวด {promoInfo} งวดละ {monthly:N2} บาท (ยอดรวมสุทธิ {finalAmount:N2} บาท)";
            }

            ViewBag.Message = message;
            ViewBag.FinalAmount = finalAmount;
            return View("PaymentResult");
        }
    }
}