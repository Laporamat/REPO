using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using _66063709_poramat.Data;
using _66063709_poramat.Models;

using _66063709_poramat.Services;

namespace _66063709_poramat.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IEmailService _emailService;

        public AccountController(AppDbContext db, IEmailService emailService)
        {
            _db = db;
            _emailService = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> RequestOTP(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return Json(new { success = false, message = "กรุณากรอกอีเมล" });
            }

            try
            {
                // Generate 6 digit OTP
                var otp = new Random().Next(100000, 999999).ToString();
                
                // Store OTP in session
                HttpContext.Session.SetString("OTP_" + email, otp);
                HttpContext.Session.SetString("OTP_Expiry_" + email, DateTime.Now.AddMinutes(5).ToString());

                // Send Email
                string subject = "รหัสยืนยัน (OTP) สำหรับการสมัครสมาชิก";
                string body = $@"
                    <div style='font-family: sans-serif; padding: 20px; border: 1px solid #eee; border-radius: 10px; max-width: 500px; margin: 0 auto;'>
                        <h2 style='color: #0d6efd; text-align: center;'>ยืนยันตัวตนของคุณ</h2>
                        <p style='text-align: center;'>รหัส OTP สำหรับสมัครสมาชิกของคุณคือ:</p>
                        <div style='font-size: 32px; font-weight: bold; color: #1a1a1a; letter-spacing: 5px; padding: 20px; background: #f8f9fa; text-align: center; border-radius: 10px; margin: 20px 0;'>
                            {otp}
                        </div>
                        <p style='color: #666; text-align: center; font-size: 14px;'>รหัสนี้จะหมดอายุภายใน 5 นาที หากคุณไม่ได้ขอรหัสนี้ โปรดเพิกเฉยต่ออีเมลฉบับนี้</p>
                    </div>";

                await _emailService.SendEmailAsync(email, subject, body);

                return Json(new { success = true, message = "ส่งรหัส OTP เรียบร้อยแล้ว โปรดตรวจสอบกล่องข้อความหรือเมลขยะ (Junk/Spam)" });
            }
            catch (Exception ex)
            {
                // Detailed error for debugging
                var errorMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return Json(new { success = false, message = $"เกิดข้อผิดพลาดในการส่งอีเมล: {errorMsg}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> RequestResetOTP(string email)
        {
            if (string.IsNullOrEmpty(email)) return Json(new { success = false, message = "กรุณากรอกอีเมล" });

            var user = _db.Users.FirstOrDefault(u => u.Email == email);
            if (user == null) return Json(new { success = false, message = "ไม่พบผู้ใช้งานที่ใช้อีเมลนี้" });

            try
            {
                var otp = new Random().Next(100000, 999999).ToString();
                HttpContext.Session.SetString("ResetOTP_" + email, otp);
                HttpContext.Session.SetString("ResetOTP_Expiry_" + email, DateTime.Now.AddMinutes(10).ToString());

                string subject = "รหัสยืนยันการเปลี่ยนรหัสผ่าน";
                string body = $@"<div style='font-family:sans-serif;padding:20px;border:1px solid #eee;border-radius:10px;max-width:500px;'>
                                    <h2 style='color:#dc3545;'>เปลี่ยนรหัสผ่านของคุณ</h2>
                                    <p>รหัส OTP สำหรับยืนยันการเปลี่ยนรหัสผ่านคือ:</p>
                                    <div style='font-size:32px;font-weight:bold;letter-spacing:5px;padding:15px;background:#f8f9fa;text-align:center;'>{otp}</div>
                                    <p style='color:#666;margin-top:20px;'>รหัสจะหมดอายุใน 10 นาที</p>
                                 </div>";

                await _emailService.SendEmailAsync(email, subject, body);
                return Json(new { success = true, message = "ส่งรหัส OTP สำหรับรีเซ็ตรหัสผ่านแล้ว" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpPost]
        public IActionResult VerifyResetOTP(string email, string otp)
        {
            var storedOtp = HttpContext.Session.GetString("ResetOTP_" + email);
            if (storedOtp == otp) return Json(new { success = true });
            return Json(new { success = false, message = "รหัส OTP ไม่ถูกต้อง" });
        }

        [HttpPost]
        public IActionResult ResetPassword(string email, string newPassword)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == email);
            if (user == null) return Json(new { success = false, message = "ไม่พบผู้ใช้" });

            user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
            _db.SaveChanges();
            
            // Clear session
            HttpContext.Session.Remove("ResetOTP_" + email);
            
            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult Login()
        {
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            try
            {
                var user = _db.Users.FirstOrDefault(u => u.Username == username);

                if (user != null && BCrypt.Net.BCrypt.Verify(password, user.Password))
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.Username),
                        new Claim(ClaimTypes.Role, user.Role),
                        new Claim("FullName", user.FirstName + " " + user.LastName)
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                    // Set flag to show promotion popup after login for customers
                    if (user.Role == "User")
                    {
                        TempData["ShowPromotion"] = true;
                    }

                    return RedirectToAction("Index", "Home");
                }

                TempData["LoginError"] = "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง";
            }
            catch (Exception ex)
            {
                var errorMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                TempData["LoginError"] = $"เกิดข้อผิดพลาดในการเชื่อมต่อฐานข้อมูล: {errorMsg}";
            }

            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
            {
                return Redirect(referer);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult Register(User user, string confirmPassword, string otp)
        {
            var referer = Request.Headers["Referer"].ToString();

            // Check OTP
            var storedOtp = HttpContext.Session.GetString("OTP_" + user.Email);
            var expiryStr = HttpContext.Session.GetString("OTP_Expiry_" + user.Email);
            
            if (string.IsNullOrEmpty(storedOtp) || string.IsNullOrEmpty(otp) || storedOtp != otp)
            {
                TempData["RegisterError"] = "รหัส OTP ไม่ถูกต้อง";
                return string.IsNullOrEmpty(referer) ? RedirectToAction("Index", "Home") : Redirect(referer);
            }

            if (DateTime.TryParse(expiryStr, out DateTime expiry) && DateTime.Now > expiry)
            {
                TempData["RegisterError"] = "รหัส OTP หมดอายุแล้ว";
                return string.IsNullOrEmpty(referer) ? RedirectToAction("Index", "Home") : Redirect(referer);
            }

            if (user.Password != confirmPassword)
            {
                TempData["RegisterError"] = "รหัสผ่านไม่ตรงกัน กรุณาลองอีกครั้ง";
                return string.IsNullOrEmpty(referer) ? RedirectToAction("Index", "Home") : Redirect(referer);
            }

            // Check if username already exists
            if (_db.Users.Any(u => u.Username == user.Username))
            {
                TempData["RegisterError"] = "ชื่อผู้ใช้มีอยู่แล้ว กรุณาเลือกชื่ออื่น";
                return string.IsNullOrEmpty(referer) ? RedirectToAction("Index", "Home") : Redirect(referer);
            }

            // Check if email already exists
            if (_db.Users.Any(u => u.Email == user.Email))
            {
                TempData["RegisterError"] = "อีเมลนี้มีผู้ใช้แล้ว";
                return string.IsNullOrEmpty(referer) ? RedirectToAction("Index", "Home") : Redirect(referer);
            }

            if (ModelState.IsValid)
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
                user.Role = "User"; // Default Role for registration
                user.Status = "Active";
                _db.Users.Add(user);
                _db.SaveChanges();
                TempData["RegisterSuccess"] = "สมัครสมาชิกสำเร็จ! กรุณาเข้าสู่ระบบ";
                return string.IsNullOrEmpty(referer) ? RedirectToAction("Index", "Home") : Redirect(referer);
            }
            TempData["RegisterError"] = "ข้อมูลไม่ถูกต้อง กรุณาลองอีกครั้ง";
            return string.IsNullOrEmpty(referer) ? RedirectToAction("Index", "Home") : Redirect(referer);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        [Authorize]
        [HttpGet]
        public IActionResult Profile()
        {
            var username = User.Identity?.Name;
            var user = _db.Users.FirstOrDefault(u => u.Username == username);
            if (user == null) return NotFound();
            return View(user);
        }

        [Authorize]
        [HttpPost]
        public IActionResult Profile(User user, string? newPassword)
        {
            var dbUser = _db.Users.Find(user.Id);
            if (dbUser == null) return NotFound();

            dbUser.FirstName = user.FirstName;
            dbUser.LastName = user.LastName;
            dbUser.Email = user.Email;

            if (!string.IsNullOrEmpty(newPassword))
            {
                dbUser.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
            }

            _db.SaveChanges();
            TempData["ProfileSuccess"] = "อัปเดตข้อมูลโปรไฟล์เรียบร้อยแล้ว";
            return View(dbUser);
        }
    }
}