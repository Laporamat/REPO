using Microsoft.AspNetCore.Mvc;
using _66063709_poramat.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace _66063709_poramat.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly _66063709_poramat.Data.AppDbContext _db;

        public UserController(_66063709_poramat.Data.AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult AddUser()
        {
            return View(new User());
        }

        [HttpPost]
        public IActionResult AddUser(User user)
        {
            try
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
                _db.Users.Add(user);
                _db.SaveChanges();
                return RedirectToAction("UserList");
            }
            catch (DbUpdateException)
            {
                ViewBag.Error = "ไม่สามารถบันทึกได้ อาจมีอีเมลหรือชื่อผู้ใช้ซ้ำกับในระบบ";
                return View(user);
            }
        }

        public IActionResult UserList()
        {
            var users = _db.Users.ToList();
            return View(users);
        }

        [HttpPost]
        public IActionResult UpdateRole(int id, string role)
        {
            var user = _db.Users.Find(id);
            if (user == null) return Json(new { success = false });

            user.Role = role;
            _db.SaveChanges();
            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult ToggleStatus(int id)
        {
            var user = _db.Users.Find(id);
            if (user == null) return Json(new { success = false });

            user.Status = (user.Status == "Active") ? "Inactive" : "Active";
            _db.SaveChanges();
            return Json(new { success = true, newStatus = user.Status });
        }

        [HttpPost]
        public IActionResult DeleteUser(int id)
        {
            var user = _db.Users.Find(id);
            if (user == null) return Json(new { success = false });

            _db.Users.Remove(user);
            _db.SaveChanges();
            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult Seed()
        {
            if (!_db.Users.Any())
            {
                var seed = new List<User>
                {
                    new User { Email = "admin@example.com", Username = "admin", Password = BCrypt.Net.BCrypt.HashPassword("123"), Role = "Admin", FirstName = "Admin", LastName = "User" },
                    new User { Email = "user@example.com", Username = "user", Password = BCrypt.Net.BCrypt.HashPassword("123"), Role = "User", FirstName = "Normal", LastName = "User" },
                    new User { Email = "shop@example.com", Username = "shop", Password = BCrypt.Net.BCrypt.HashPassword("123"), Role = "Shop", FirstName = "Shop", LastName = "Owner" },
                    new User { Email = "mkt@example.com", Username = "mkt", Password = BCrypt.Net.BCrypt.HashPassword("123"), Role = "Marketing", FirstName = "Market", LastName = "Lead" }
                };
                _db.Users.AddRange(seed);
                _db.SaveChanges();
            }
            return RedirectToAction("UserList");
        }
    }
}
