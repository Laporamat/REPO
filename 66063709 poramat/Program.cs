using _66063709_poramat.Data;
using Microsoft.EntityFrameworkCore;
using _66063709_poramat.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 1. เพิ่ม DbContext
var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 2. เพิ่ม Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

// 3. เพิ่ม Email Service
builder.Services.AddScoped<IEmailService, EmailService>();

// 4. เพิ่ม Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// ตรวจสอบและเตรียมฐานข้อมูลเบื้องต้น (ไม่ลบข้อมูลเก่า)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        context.Database.EnsureCreated();

        // ตรวจสอบและ Hash Password สำหรับ User เก่าที่ยังเป็น Plain Text
        var usersToFix = context.Users.ToList();
        bool changed = false;
        foreach (var u in usersToFix)
        {
            if (!string.IsNullOrEmpty(u.Password) && !u.Password.StartsWith("$2a$") && !u.Password.StartsWith("$2b$") && !u.Password.StartsWith("$2y$"))
            {
                u.Password = BCrypt.Net.BCrypt.HashPassword(u.Password);
                changed = true;
            }
        }
        if (changed) context.SaveChanges();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "เกิดข้อผิดพลาดในการเตรียมฐานข้อมูล");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Route สำหรับเตรียมระบบ (Seed Data)
app.MapGet("/Setup", async (AppDbContext db, bool? reset) => {
    string message = "";
    
    if (reset == true) {
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();
        message = "รีเซ็ตระบบและล้างข้อมูลทั้งหมดเรียบร้อยแล้ว! ";
    } else {
        await db.Database.EnsureCreatedAsync();
        message = "ตรวจสอบโครงสร้างฐานข้อมูลเรียบร้อย (ไม่ได้ล้างข้อมูลเก่า) ";
    }
    
    // Seed Users - ตรวจสอบทีละรายการตาม Username
    var defaultUsers = new[] {
        new { U = "admin", P = "123", R = "Admin", F = "System", L = "Admin", E = "admin@example.com" },
        new { U = "shop", P = "123", R = "Shop", F = "Booth", L = "Owner", E = "shop@example.com" },
        new { U = "mkt", P = "123", R = "Marketing", F = "Marketing", L = "Manager", E = "mkt@example.com" },
        new { U = "user", P = "123", R = "User", F = "Normal", L = "Customer", E = "user@example.com" }
    };

    foreach (var u in defaultUsers) {
        if (!db.Users.Any(user => user.Username == u.U)) {
            db.Users.Add(new _66063709_poramat.Models.User {
                Username = u.U, Password = BCrypt.Net.BCrypt.HashPassword(u.P),
                Role = u.R, FirstName = u.F, LastName = u.L, Email = u.E, Status = "Active"
            });
            message += $"เพิ่มผู้ใช้ {u.U} แล้ว ";
        }
    }

    // Seed Events - ตรวจสอบทีละรายการตาม Title
    var defaultEvents = new[] {
        new _66063709_poramat.Models.Event { Title = "Bangkok Motor Show 2026", Description = "งานแสดงรถยนต์ที่ยิ่งใหญ่ที่สุดในอาเซียน รวบรวมนวัตกรรมยานยนต์จากทุกมุมโลก พร้อมโปรโมชั่นสุดพิเศษ", ImageUrl = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?auto=format&fit=crop&w=1470&q=80", Date = "25 มี.ค. - 5 เม.ย. 2026", Location = "IMPACT Challenger", Category = "Exhibition", Status = "Upcoming", Price = 100, Capacity = 5000, EndDate = DateTime.Now.AddDays(30), Organizer = "Grand Prix" },
        new _66063709_poramat.Models.Event { Title = "Summer Music Festival 2026", Description = "เทศกาลดนตรีริมหาดพัทยา พบกับศิลปินระดับโลกและดีเจชั้นนำที่จะทำให้ฤดูร้อนนี้ร้อนแรงกว่าที่เคย", ImageUrl = "https://images.unsplash.com/photo-1459749411177-042180ce673c?auto=format&fit=crop&w=800&q=80", Date = "10 - 12 เม.ย. 2026", Location = "Pattaya Beach", Category = "Concert", Status = "Active", Price = 1500, Capacity = 2000, EndDate = DateTime.Now.AddDays(15), Organizer = "GMM Show" },
        new _66063709_poramat.Models.Event { Title = "Thailand Coffee Fest 2026", Description = "เทศกาลกาแฟที่ยิ่งใหญ่ที่สุดในเอเชียตะวันออกเฉียงใต้ พบกับเมล็ดกาแฟพันธุ์ดีและบาริสต้าชั้นนำ", ImageUrl = "https://images.unsplash.com/photo-1495474472287-4d71bcdd2085?auto=format&fit=crop&w=800&q=80", Date = "1 - 4 ก.ค. 2026", Location = "IMPACT Exhibition", Category = "Exhibition", Status = "Upcoming", Price = 0, Capacity = 10000, EndDate = DateTime.Now.AddDays(90), Organizer = "SCATH" },
        new _66063709_poramat.Models.Event { Title = "Tech Startup Expo 2026", Description = "รวมตัวเหล่า Startup และนักลงทุนทั่วโลกเพื่อสร้างโอกาสทางธุรกิจและนวัตกรรมใหม่ๆ", ImageUrl = "https://images.unsplash.com/photo-1559136555-9303baea8ebd?auto=format&fit=crop&w=800&q=80", Date = "15 - 17 พ.ค. 2026", Location = "True Digital Park", Category = "Tech", Status = "Upcoming", Price = 300, Capacity = 3000, EndDate = DateTime.Now.AddDays(45), Organizer = "NIA Thailand" },
        new _66063709_poramat.Models.Event { Title = "Wonderfruit Festival 2026", Description = "เทศกาลศิลปะ ดนตรี และไลฟ์สไตล์ที่ยั่งยืน ผสานวัฒนธรรมไทยสู่ระดับสากล", ImageUrl = "https://images.unsplash.com/photo-1492684223066-81342ee5ff30?auto=format&fit=crop&w=800&q=80", Date = "12 - 16 ธ.ค. 2026", Location = "Siam Country Club", Category = "Concert", Status = "Upcoming", Price = 4500, Capacity = 8000, EndDate = DateTime.Now.AddDays(240), Organizer = "Scratch First" },
        new _66063709_poramat.Models.Event { Title = "Bangkok International Book Fair", Description = "งานสัปดาห์หนังสือระดับนานาชาติ พบกับหนังสือใหม่ล่าสุดและนักเขียนชื่อดัง", ImageUrl = "https://images.unsplash.com/photo-1524995997946-a1c2e315a42f?auto=format&fit=crop&w=800&q=80", Date = "28 มี.ค. - 8 เม.ย. 2026", Location = "QSNCC ศูนย์การประชุมแห่งชาติสิริกิติ์", Category = "Exhibition", Status = "Upcoming", Price = 0, Capacity = 20000, EndDate = DateTime.Now.AddDays(20), Organizer = "PUBAT" },
        new _66063709_poramat.Models.Event { Title = "Marathon Bangkok 2026", Description = "วิ่งมาราธอนผ่านจุดแลนด์มาร์คสำคัญรอบกรุงเทพฯ สัมผัสบรรยากาศยามเช้าที่สวยงาม", ImageUrl = "https://images.unsplash.com/photo-1452626038306-9aae5e071dd3?auto=format&fit=crop&w=800&q=80", Date = "15 พ.ย. 2026", Location = "Sanam Luang สนามหลวง", Category = "Sport", Status = "Upcoming", Price = 800, Capacity = 15000, EndDate = DateTime.Now.AddDays(200), Organizer = "BMA" },
        new _66063709_poramat.Models.Event { Title = "Art & Design Showcase", Description = "นิทรรศการแสดงผลงานศิลปะและการออกแบบจากศิลปินรุ่นใหม่ไฟแรง", ImageUrl = "https://images.unsplash.com/photo-1531058020387-3be344556be6?auto=format&fit=crop&w=800&q=80", Date = "5 - 20 มิ.ย. 2026", Location = "BACC หอศิลปวัฒนธรรมแห่งกรุงเทพมหานคร", Category = "Art", Status = "Upcoming", Price = 0, Capacity = 1000, EndDate = DateTime.Now.AddDays(60), Organizer = "BACC" },
        new _66063709_poramat.Models.Event { Title = "Gaming Championship 2026", Description = "การแข่งขัน E-Sports ระดับประเทศ ชิงเงินรางวัลรวมกว่า 1 ล้านบาท", ImageUrl = "https://images.unsplash.com/photo-1542751371-adc38448a05e?auto=format&fit=crop&w=800&q=80", Date = "10 - 12 ก.ค. 2026", Location = "Siam Paragon Hall", Category = "Tech", Status = "Upcoming", Price = 200, Capacity = 5000, EndDate = DateTime.Now.AddDays(100), Organizer = "Garena Thailand" },
        new _66063709_poramat.Models.Event { Title = "Jazz Night by the River", Description = "ดื่มด่ำไปกับเสียงเพลงแจ๊สริมแม่น้ำเจ้าพระยา พร้อมบรรยากาศสุดโรแมนติก", ImageUrl = "https://images.unsplash.com/photo-1514525253361-bee8718a300a?auto=format&fit=crop&w=800&q=80", Date = "20 พ.ย. 2026", Location = "ASIATIQUE The Riverfront", Category = "Concert", Status = "Upcoming", Price = 1200, Capacity = 500, EndDate = DateTime.Now.AddDays(210), Organizer = "Jazz Club TH" }
    };

    foreach (var ev in defaultEvents) {
        if (!db.Events.Any(e => e.Title == ev.Title)) {
            db.Events.Add(ev);
            message += $"เพิ่มอีเว้นท์ {ev.Title} แล้ว ";
        }
    }

    // Seed Promotions - ตรวจสอบทีละรายการตาม DiscountCode
    var defaultPromos = new[] {
        new _66063709_poramat.Models.Promotion { Title = "Early Bird 10%", Description = "ส่วนลด 10% สำหรับผู้จองตั๋วล่วงหน้า (Stock: General)", PromotionType = "Percentage", DiscountValue = 10, DiscountCode = "EARLY10", Status = "Active", EndDate = DateTime.Now.AddYears(99) },
        new _66063709_poramat.Models.Promotion { Title = "Flash Sale 50%", Description = "ลดกระหน่ำ 50% เฉพาะช่วงเวลาจำกัด! (Stock: Hot)", PromotionType = "Percentage", DiscountValue = 50, DiscountCode = "FLASH50", Status = "Active", EndDate = DateTime.Now.AddYears(99) },
        new _66063709_poramat.Models.Promotion { Title = "Welcome Newbie", Description = "ส่วนลด 100 บาท สำหรับสมาชิกใหม่ (Stock: General)", PromotionType = "Fixed", DiscountValue = 100, DiscountCode = "WELCOME100", Status = "Active", EndDate = DateTime.Now.AddYears(99) },
        new _66063709_poramat.Models.Promotion { Title = "Booth Grand Opening", Description = "ส่วนลด 20% สำหรับ้านค้าเปิดตัวใหม่ (Stock: Booth)", PromotionType = "Percentage", DiscountValue = 20, DiscountCode = "BOOTH20", Status = "Active", EndDate = DateTime.Now.AddYears(99) },
        new _66063709_poramat.Models.Promotion { Title = "SME Support", Description = "ส่วนลด 500 บาท ช่วยเหลือผู้ประกอบการรายย่อย (Stock: Booth)", PromotionType = "Fixed", DiscountValue = 500, DiscountCode = "SME500", Status = "Active", EndDate = DateTime.Now.AddYears(99) },
        new _66063709_poramat.Models.Promotion { Title = "Premium Booth Discount", Description = "ส่วนลด 1,000 บาท สำหรับบูธขนาดใหญ่ (Stock: Booth)", PromotionType = "Fixed", DiscountValue = 1000, DiscountCode = "PREMIUM1K", Status = "Active", EndDate = DateTime.Now.AddYears(99) },
        new _66063709_poramat.Models.Promotion { Title = "Summer Splash", Description = "ส่วนลด 15% ต้อนรับซัมเมอร์ (Stock: Festival)", PromotionType = "Percentage", DiscountValue = 15, DiscountCode = "SUMMER15", Status = "Active", EndDate = DateTime.Now.AddYears(99) },
        new _66063709_poramat.Models.Promotion { Title = "Music Lover", Description = "ลด 300 บาท สำหรับงานคอนเสิร์ต (Stock: Music)", PromotionType = "Fixed", DiscountValue = 300, DiscountCode = "MUSIC300", Status = "Active", EndDate = DateTime.Now.AddYears(99) },
        new _66063709_poramat.Models.Promotion { Title = "Tech Expo Special", Description = "ลด 5% สำหรับงานแสดงนวัตกรรม (Stock: Tech)", PromotionType = "Percentage", DiscountValue = 5, DiscountCode = "TECH05", Status = "Active", EndDate = DateTime.Now.AddYears(99) },
        new _66063709_poramat.Models.Promotion { Title = "Student ID Discount", Description = "ส่วนลด 25% สำหรับนักเรียน/นักศึกษา (Stock: Privilege)", PromotionType = "Percentage", DiscountValue = 25, DiscountCode = "STUDENT25", Status = "Active", EndDate = DateTime.Now.AddYears(99) },
        new _66063709_poramat.Models.Promotion { Title = "Loyalty Gold", Description = "ส่วนลด 15% สำหรับสมาชิกระดับ Gold (Stock: Privilege)", PromotionType = "Percentage", DiscountValue = 15, DiscountCode = "GOLD15", Status = "Active", EndDate = DateTime.Now.AddYears(99) },
        new _66063709_poramat.Models.Promotion { Title = "Partner Privilege", Description = "ลด 200 บาท สำหรับลูกค้าพาร์ทเนอร์ (Stock: Privilege)", PromotionType = "Fixed", DiscountValue = 200, DiscountCode = "PARTNER200", Status = "Active", EndDate = DateTime.Now.AddYears(99) },
        new _66063709_poramat.Models.Promotion { Title = "Midnight Sale", Description = "ลด 40% เมื่อจองช่วงเที่ยงคืน (Stock: Special)", PromotionType = "Percentage", DiscountValue = 40, DiscountCode = "MIDNIGHT40", Status = "Active", EndDate = DateTime.Now.AddYears(99) },
        new _66063709_poramat.Models.Promotion { Title = "Weekend Deal", Description = "ลด 150 บาท สำหรับการจองวันเสาร์-อาทิตย์ (Stock: Special)", PromotionType = "Fixed", DiscountValue = 150, DiscountCode = "WEEKEND150", Status = "Active", EndDate = DateTime.Now.AddYears(99) },
        new _66063709_poramat.Models.Promotion { Title = "Double 12", Description = "ส่วนลด 12% ต้อนรับวันที่ 12/12 (Stock: Seasonal)", PromotionType = "Percentage", DiscountValue = 12, DiscountCode = "DOUBLE12", Status = "Active", EndDate = DateTime.Now.AddYears(99) }
    };

    foreach (var p in defaultPromos) {
        if (!db.Promotions.Any(promo => promo.DiscountCode == p.DiscountCode)) {
            db.Promotions.Add(p);
            message += $"เพิ่มโปรโมชั่น {p.DiscountCode} แล้ว ";
        }
    }

    await db.SaveChangesAsync();
    return Results.Ok(new { Status = "Success", Message = message, Usage = "เข้า /Setup ปกติเพื่อ Seed ข้อมูล หรือ /Setup?reset=true เพื่อล้างระบบใหม่" });
});

app.MapStaticAssets();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();

app.Run();
