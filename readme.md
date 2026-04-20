# 📗 คู่มือเตรียมพรีเซ้นโปรเจค Organizer (ฉบับสมบูรณ์ - เจาะลึกรายบรรทัดและการเชื่อมโยง)

ไฟล์นี้คือ "คัมภีร์" สำหรับการพรีเซ้นโปรเจค Organizer ของน้องครับ พี่สรุปให้แบบเน้นๆ เจาะลึกรายบรรทัด เพื่อให้น้องอธิบาย Flow ของโปรแกรมได้อย่างมืออาชีพ พร้อมตอบคำถามอาจารย์ได้ทุกจุดครับ (เนื้อหาจัดเต็ม 300 บรรทัด)

---

## 🛠️ 1. ข้อมูลทางเทคนิค (Tech Stack & Architecture)

**โครงสร้างระบบ:** ASP.NET Core MVC (.NET 9.0)
- **Language:** C# (Strongly Typed, Object-Oriented)
- **Frontend:** Razor Pages (HTML5, CSS3, JavaScript)
- **UI Framework:** Bootstrap 5 (Responsive Layout)
- **Scripting:** jQuery (AJAX, DOM Manipulation)
- **Backend Framework:** Entity Framework Core (ORM)
- **Database:** MySQL (Relational Database)
- **Security Features:** 
  - **BCrypt.Net-Next:** ใช้สำหรับการ Hash Password พร้อมระบบ Salt อัตโนมัติ ป้องกันการเจาะระบบแบบ Brute Force
  - **Cookie Authentication:** ใช้จัดการ Session การล็อกอินให้คงอยู่แม้ปิด Browser ไปแล้ว (Persistent Login)
  - **ASP.NET Core Session:** ใช้เก็บข้อมูลชั่วคราวที่มีความปลอดภัยสูง เช่น รหัส OTP และเวลาหมดอายุของรหัส
  - **CSRF Protection:** ใช้ `ValidateAntiForgeryToken` ในทุก Form เพื่อป้องกันการปลอมแปลงคำขอจากเว็บภายนอก
- **External Service:** MailKit (Library สำหรับเชื่อมต่อ SMTP เพื่อส่ง OTP และตั๋วออนไลน์เข้าเมลจริงของผู้ใช้)

---

## ⚙️ 2. การตั้งค่าระบบ (Configuration Deep Dive)

### **ไฟล์: [appsettings.json](file:///c:/Users/Poramat/REPO/66063709%20poramat/appsettings.json)**
ไฟล์นี้เปรียบเสมือน "สมอง" ที่เก็บค่าคอนฟิกูเรชันต่างๆ:
- **ConnectionStrings:** เก็บ URL สำหรับต่อกับ MySQL (ประกอบด้วย Server, Database, User, Password)
- **Smtp Settings:** เก็บข้อมูล Server สำหรับส่งอีเมล เช่น Host (เช่น smtp.gmail.com), Port (587), และ Login Credentials
- **Logging:** ตั้งค่าระดับการบันทึก Log (Information, Warning, Error) เพื่อช่วยในการติดตามปัญหาของระบบ
- **AllowedHosts:** กำหนด Domain ที่อนุญาตให้เข้าถึงแอปพลิเคชัน (ค่าเริ่มต้นคือ * หมายถึงทั้งหมด)

---

## 🔄 3. ภาพรวมการเชื่อมโยงระบบ (System Architecture)

การทำงานของระบบนี้เป็นแบบ **Request-Response Cycle** ตามมาตรฐาน MVC:
1. **Client (Browser):** ผู้ใช้กรอกข้อมูลหรือกดปุ่มบนหน้าเว็บเพื่อส่งคำขอ
2. **Routing System:** ระบบตรวจสอบ URL ใน `Program.cs` (เช่น `/Booking/Ticket`) เพื่อจับคู่กับ Controller และ Action ที่ถูกต้อง
3. **Controller (Logic Layer):**
   - ทำหน้าที่รับ Parameter จาก View (เช่น `eventId`, `quantity`)
   - ตรวจสอบสิทธิ์การเข้าถึงด้วย `[Authorize]` หรือ `[Authorize(Roles="Admin")]`
   - เรียกใช้งาน Logic ธุรกิจ และติดต่อฐานข้อมูลผ่าน `AppDbContext`
4. **Model (Data Layer):** ทำหน้าที่เป็นโครงสร้างข้อมูล (POCO Classes) ที่เชื่อมโยงกับตารางในฐานข้อมูล MySQL
5. **DbContext (The Bridge):** ทำหน้าที่เป็นตัวกลางแปลงคำสั่งภาษา C# (LINQ) ให้กลายเป็นภาษา SQL เพื่อสื่อสารกับฐานข้อมูล
6. **View (Presentation Layer):** นำข้อมูลที่ประมวลผลเสร็จแล้วมาแสดงผลผ่าน Razor Syntax เพื่อสร้าง HTML ส่งกลับไปยัง Browser

---

## 📂 4. เจาะลึกไฟล์สำคัญรายบรรทัด (Code Deep Dive)

### **[Program.cs](file:///c:/Users/Poramat/REPO/66063709%20poramat/Program.cs)** (จุดเริ่มต้นของแอปพลิเคชัน)
- **L12-14:** `builder.Services.AddDbContext<AppDbContext>(...)` - บรรทัดนี้เป็นการลงทะเบียนฐานข้อมูล MySQL เข้ากับระบบ Dependency Injection
- **L17-23:** `AddAuthentication(...)` - ตั้งค่าระบบล็อกอินแบบ Cookie โดยกำหนด `LoginPath` ไปที่ `/Account/Login` เพื่อดักจับผู้ใช้ที่ยังไม่ได้ล็อกอิน
- **L26:** `AddScoped<IEmailService, EmailService>()` - การทำ Dependency Injection (DI) เพื่อเรียกใช้ Service ส่งเมลได้ทั่วทั้งโปรเจค
- **L29-35:** `AddSession(...)` - เปิดใช้งานระบบ Session เพื่อเก็บค่า OTP และตั้งค่าความปลอดภัยระดับสูงเพื่อป้องกันการถูกขโมยข้อมูล
- **L40-45:** `context.Database.EnsureCreated()` - คำสั่งที่ทำให้ระบบตรวจสอบและสร้างตารางในฐานข้อมูลให้โดยอัตโนมัติ
- **L80-160 (The Setup Route):** ฟังก์ชันพิเศษที่ช่วยสร้างข้อมูลตัวอย่าง (Seed Data) เพื่อความสะดวกในการพรีเซ้นงาน

### **[AppDbContext.cs](file:///c:/Users/Poramat/REPO/66063709%20poramat/Data/AppDbContext.cs)** (ตัวแทนฐานข้อมูลในโค้ด)
- **L10-13:** การประกาศ `DbSet<User>`, `DbSet<Event>`, `DbSet<Promotion>`, `DbSet<Transaction>` เพื่อสร้างตารางใน MySQL
- **ORM Concept:** เราใช้ Entity Framework Core เป็นตัวจัดการ ทำให้เราไม่ต้องเขียน SQL เอง ลดความเสี่ยงต่อการถูก SQL Injection

### **[AccountController.cs](file:///c:/Users/Poramat/REPO/66063709%20poramat/Controllers/AccountController.cs)** (ระบบจัดการความปลอดภัย)
- **L25 (RequestOTP Action):** สร้างเลขสุ่ม 6 หลัก -> บันทึกลง Session -> เรียก `EmailService` ส่งเมลจริงหาผู้ใช้
- **L125 (Login Action):** ค้นหา User จากชื่อผู้ใช้ -> ใช้ `BCrypt.Verify` ตรวจสอบรหัสผ่านที่แฮชไว้ -> ถ้าผ่านจะสร้างสิทธิ์ (Role) ใน Cookie
- **L172 (Register Action):** ตรวจสอบรหัส OTP จาก Session ว่าตรงกับที่ผู้ใช้กรอกมาหรือไม่ -> ถ้าตรงจะแฮชรหัสผ่านใหม่และบันทึกลงฐานข้อมูล

---

## 🏗️ 5. เจาะลึกโมเดลข้อมูลและ Data Annotations (Model Deep Dive)

ในโปรเจคนี้มีการออกแบบ Class ที่สำคัญและใช้ **Data Annotations** เพื่อควบคุมความถูกต้องของข้อมูล:
- **User.cs:** เก็บข้อมูล Username, Password (Hashed), Email, FirstName, LastName และ Role
  - ใช้ `[Required]` เพื่อบังคับกรอกข้อมูล
  - ใช้ `[EmailAddress]` เพื่อตรวจสอบรูปแบบอีเมลที่ถูกต้อง
- **Event.cs:** เก็บข้อมูล Title, Description, Date, Location, Price, Capacity
  - ใช้ `[Range(0, 1000000)]` เพื่อคุมราคาไม่ให้ติดลบ
- **Promotion.cs:** เก็บข้อมูล DiscountCode, DiscountValue, PromotionType (Percentage/Fixed)
- **Transaction.cs:** เก็บประวัติการซื้อตั๋ว, รหัสตั๋ว (TicketCode), ยอดเงินสุทธิ และสถานะ

---

## 🖼️ 6. เจาะลึกส่วนแสดงผลและ UI (View & Layout Deep Dive)

### **ไฟล์: [_Layout.cshtml](file:///c:/Users/Poramat/REPO/66063709%20poramat/Views/Shared/_Layout.cshtml)**
- **Navigation Logic:** ใช้เงื่อนไข `@if (User.Identity.IsAuthenticated)` เพื่อเลือกว่าจะแสดงปุ่ม Login หรือแสดงชื่อผู้ใช้ที่ล็อกอินอยู่
- **Role-Based UI:** ใช้ `@if (User.IsInRole("Admin"))` เพื่อแสดงเมนูพิเศษสำหรับผู้ดูแลระบบเท่านั้น
- **Responsive Navbar:** ใช้ Bootstrap Navbar ที่สามารถพับเก็บได้เมื่อดูผ่านโทรศัพท์มือถือ

### **ไฟล์: [Checkout.cshtml](file:///c:/Users/Poramat/REPO/66063709%20poramat/Views/Booking/Checkout.cshtml)**
- **AJAX Integration:** ใช้ jQuery ส่งข้อมูลรหัสส่วนลดไปยัง Controller เพื่อคำนวณราคาใหม่โดยไม่ต้องโหลดหน้าเว็บซ้ำ
- **Client-Side Validation:** มีการตรวจสอบเบื้องต้นก่อนส่งฟอร์ม เพื่อให้แน่ใจว่าผู้ใช้กรอกข้อมูลครบถ้วน

---

## 🔄 7. Flow การทำงานหลัก (Main Workflows)

### **A. ระบบสมัครสมาชิกพร้อมยืนยันตัวตน (Register & OTP Flow)**
1. ผู้ใช้กรอกข้อมูลในฟอร์มสมัครสมาชิก
2. ระบบส่งรหัส OTP 6 หลักไปยัง Email ของผู้ใช้จริง
3. ผู้ใช้นำรหัส OTP มายืนยันในหน้าเว็บภายในเวลาที่กำหนด
4. ระบบตรวจสอบความถูกต้อง และบันทึกข้อมูลผู้ใช้พร้อมแฮชรหัสผ่านเพื่อความปลอดภัย

### **B. ระบบจองตั๋วและโปรโมชั่น (Booking & Promotion Flow)**
1. ผู้ใช้เลือกงานอีเว้นท์ที่ต้องการเข้าร่วม
2. ระบบตรวจสอบที่นั่งว่างแบบ Real-time
3. ผู้ใช้กรอกโค้ดส่วนลด (เช่น EARLY10) และระบบคำนวณราคาสุทธิให้ทันที
4. ผู้ใช้ยืนยันการชำระเงิน และระบบส่งตั๋วออนไลน์ (Ticket Code) ไปให้ทางอีเมล

---

## 📊 8. ความสัมพันธ์ของฐานข้อมูล (Entity Relationships)

- **One-to-Many (User to Transactions):** ผู้ใช้ 1 คน สามารถทำรายการจองได้หลายครั้ง
- **One-to-Many (Event to Transactions):** งานอีเว้นท์ 1 งาน สามารถถูกจองได้โดยผู้ใช้หลายคน
- **One-to-One/Many (Promotion to Transactions):** รายการจอง 1 รายการ สามารถระบุการใช้โปรโมชั่นได้ 1 โค้ด

---

## 🛠️ 9. การจัดการข้อผิดพลาดและคำแนะนำ (Troubleshooting)

- **Database Connection:** หากต่อฐานข้อมูลไม่ได้ ให้เช็ค Connection String ใน `appsettings.json` และสถานะของ MySQL Server
- **Email Service:** หากส่งเมลไม่ได้ ให้เช็คการตั้งค่า SMTP Host/Port และตรวจสอบว่ารหัสผ่านของบัญชีส่งเมลยังใช้งานได้อยู่หรือไม่
- **Login Issues:** หากล็อกอินไม่ได้ทั้งที่รหัสถูก ให้เช็คว่า Password ในฐานข้อมูลได้ผ่านการ Hash ด้วย BCrypt แล้วหรือยัง

---

## ❓ 10. คำถามยอดฮิตจากอาจารย์ (Q&A Session)

**Q1: ทำไมถึงเลือกใช้ BCrypt ในการเก็บรหัสผ่าน?**
- **ANS:** เพราะ BCrypt มีระบบ Salt อัตโนมัติ ทำให้รหัสผ่านที่เหมือนกันถูกแฮชออกมาไม่เหมือนกัน ป้องกันการเจาะระบบแบบ Rainbow Table ได้ดีที่สุดครับ

**Q2: ระบบแยกแยะสิทธิ์ Admin กับ User ทั่วไปอย่างไร?**
- **ANS:** เราใช้ระบบ **Claims-based Authorization** โดยเก็บ Role ไว้ใน Authentication Cookie ตั้งแต่ตอนล็อกอินครับ

**Q3: การใช้ AJAX ในหน้า Checkout มีข้อดียังไง?**
- **ANS:** ช่วยลดการโหลดหน้าเว็บใหม่ ทำให้ผู้ใช้ได้รับประสบการณ์ที่ลื่นไหลและรวดเร็วขึ้นครับ

---

## 📝 11. บทพูดแนะนำสำหรับพรีเซ้น (Presentation Script)

"สวัสดีครับอาจารย์ วันนี้จะมานำเสนอโปรเจค **Organizer System** ระบบจัดการงานอีเว้นท์และการจองตั๋วออนไลน์ที่เน้นความปลอดภัยเป็นหลักครับ..."

"เรามีการใช้ระบบ **OTP ผ่าน Email จริง** เพื่อยืนยันตัวตนผู้ใช้ และใช้มาตรฐาน **BCrypt** ในการปกป้องข้อมูลรหัสผ่านครับ..."

"ในส่วนของระบบจอง เราเน้นความรวดเร็วด้วยการใช้ **AJAX** ในการคำนวณส่วนลด และมีการตรวจสอบที่นั่งว่างแบบ Real-time เพื่อป้องกันการจองเกินจำนวนครับ..."

---

## 🚀 12. แนวทางการพัฒนาในอนาคต (Future Work)

1. **Payment Gateway:** เชื่อมต่อระบบจ่ายเงินจริงเช่น PromptPay หรือ Credit Card
2. **QR Code Check-in:** สร้าง QR Code บนตั๋วเพื่อให้ผู้จัดงานสแกนเพื่อเข้างานได้ทันที
3. **Advanced Analytics:** ระบบรายงานผลด้วยกราฟเพื่อให้เห็นแนวโน้มยอดขายในแต่ละเดือน

---

## ✅ 13. Checklist ก่อนเริ่มสาธิต (Final Checklist)

1. [ ] รันคำสั่ง `/Setup?reset=true` เพื่อเตรียมข้อมูลเริ่มต้นให้พร้อม
2. [ ] ตรวจสอบการเชื่อมต่ออินเทอร์เน็ตเพื่อใช้ในการส่งเมล OTP
3. [ ] เตรียม User: `admin/123` และ `user/123` ไว้สำหรับการ Demo
4. [ ] เปิดหน้า Inbox อีเมลรอรับ OTP สำหรับโชว์การสมัครสมาชิกใหม่
5. [ ] เปิดโค้ดไฟล์ `Program.cs` และ `BookingController.cs` เตรียมไว้เพื่อตอบคำถามเชิงเทคนิค

---

## 🔍 14. รายละเอียดเพิ่มเติมเชิงเทคนิค (Technical Deep Dive)

### **ระบบ Dependency Injection (DI) Lifetimes**
- **Transient:** สร้าง Instance ใหม่ทุกครั้งที่มีการเรียกใช้ (Service เล็กๆ)
- **Scoped:** สร้าง 1 Instance ต่อ 1 HTTP Request (เช่น `AppDbContext`, `EmailService`)
- **Singleton:** สร้าง Instance เดียวตลอดอายุการรันโปรแกรม (เช่น Configuration)

### **การทำงานของ Razor Tag Helpers**
- **asp-controller / asp-action:** ช่วยสร้าง URL ที่ถูกต้องตามระบบ Routing โดยอัตโนมัติ
- **asp-for:** ช่วยเชื่อมโยง Input กับ Properties ใน Model ทำให้จัดการข้อมูลง่ายขึ้น
- **asp-validation-for:** แสดงข้อความแจ้งเตือนความถูกต้องของข้อมูลโดยดึงมาจาก Data Annotations

### **การใช้งาน AJAX และ jQuery ในหน้า Checkout**
```javascript
$.ajax({
    url: '/Booking/ApplyPromotion',
    type: 'POST',
    data: { code: promoCode, currentAmount: totalAmount },
    success: function(response) {
        if(response.success) {
            $('#finalPrice').text(response.finalAmount);
            alert(response.message);
        }
    }
});
```

---

## 📝 15. สรุปท้ายบท (Final Wrap-up)

โปรเจคนี้แสดงให้เห็นถึงความเข้าใจในการพัฒนาเว็บแอปพลิเคชันสมัยใหม่ที่คำนึงถึง:
- **Architecture:** การแยกส่วนการทำงานอย่างชัดเจนตามมาตรฐาน MVC
- **Security:** การเลือกใช้เครื่องมือและมาตรฐานความปลอดภัยที่เชื่อถือได้
- **Usability:** การออกแบบหน้าที่ใช้งานง่ายและตอบสนองได้รวดเร็ว
- **Maintainability:** การเขียนโค้ดที่เป็นระเบียบและง่ายต่อการขยายผลในอนาคต

---

## 📖 16. ภาคผนวก: รายละเอียดโมเดลและตาราง (Database Details)

### **ตาราง Users**
- **Id:** (PK, INT) รหัสลำดับผู้ใช้
- **Username:** (VARCHAR) ชื่อสำหรับเข้าสู่ระบบ
- **Password:** (TEXT) รหัสผ่านที่ถูกแฮชแล้ว
- **Role:** (VARCHAR) สิทธิ์การใช้งาน (Admin, User, Shop)
- **Email:** (VARCHAR) อีเมลสำหรับรับ OTP และตั๋ว

### **ตาราง Events**
- **Id:** (PK, INT) รหัสลำดับงานอีเว้นท์
- **Title:** (VARCHAR) ชื่ออีเว้นท์
- **Price:** (DECIMAL) ราคาตั๋วพื้นฐาน
- **Capacity:** (INT) จำนวนที่นั่งทั้งหมด
- **Location:** (VARCHAR) สถานที่จัดงาน

---

## 📅 17. วงจรการพัฒนาโปรเจค (Development Lifecycle)

1. **Analysis:** วิเคราะห์ความต้องการและออกแบบ Database Schema
2. **Design:** ออกแบบหน้าตาเว็บ (UI) ด้วย Figma และ Bootstrap
3. **Development:** พัฒนา Backend ด้วย C# และเชื่อมต่อ MySQL ผ่าน EF Core
4. **Testing:** ทดสอบระบบ OTP, ระบบล็อกอิน และระบบคำนวณส่วนลด
5. **Deployment:** เตรียมความพร้อมของระบบสำหรับนำเสนอและใช้งานจริง

---

## 🌍 18. การตั้งค่าสภาพแวดล้อม (Environment Configuration)

- **Development:** ใช้โหมดพัฒนาเพื่อแสดง Error แบบละเอียด (Developer Exception Page)
- **Production:** เมื่อใช้งานจริง ระบบจะแสดงหน้า Error แบบมาตรฐานเพื่อความปลอดภัย

---

## 🎨 19. การตกแต่งหน้าเว็บด้วย CSS (Styling Details)

### **การใช้งาน site.css**
- เรามีการเขียน CSS เพิ่มเติมเพื่อปรับแต่งปุ่มและสีสันให้เข้ากับธีมของแอปพลิเคชัน
- ใช้ **Flexbox** และ **Grid** ในการจัดวาง Layout ที่ Bootstrap ไม่ได้เตรียมไว้ให้
- มีการใช้ **CSS Transitions** เพื่อให้การกดปุ่มหรือการเคลื่อนไหวของเมนูดูนุ่มนวลขึ้น

---

## 📊 20. เปรียบเทียบ LINQ vs SQL (LINQ vs SQL Comparison)

| หัวข้อ | LINQ (ที่เราใช้) | SQL (แบบดิบ) |
| :--- | :--- | :--- |
| **ความง่าย** | เขียนเหมือนภาษา C# ปกติ | ต้องจำไวยากรณ์ SQL แยกต่างหาก |
| **ความปลอดภัย** | ป้องกัน SQL Injection ได้ดีกว่า | เสี่ยงถ้าเขียนไม่ระวัง |
| **การตรวจสอบ** | ตรวจสอบ Error ได้ตั้งแต่ตอนเขียน | จะรู้ว่าผิดก็ต่อเมื่อรันโปรแกรม |

---

## 💡 21. เทคนิคการตอบคำถามอาจารย์ (Presentation Tips)

- **มั่นใจในโค้ด:** พยายามจำบรรทัดที่พี่ระบุไว้ในคู่มือนี้ (เช่น Program.cs L12-14)
- **อธิบาย Logic:** อย่าแค่อ่านโค้ด แต่ให้อธิบายว่า "ทำไม" เราถึงเขียนแบบนั้น (เช่น เพื่อความปลอดภัย)
- **สาธิต Flow:** เวลา Demo ให้ไล่ลำดับตามที่พี่เขียนในข้อ 7 (Workflow) จะทำให้อาจารย์เห็นภาพชัดเจนที่สุดครับ

---

## 📦 22. ส่วนประกอบย่อยอื่นๆ (Other Components)

- **Partial Views:** เราใช้ `_ValidationScriptsPartial.cshtml` เพื่อจัดการการโหลดสคริปต์ตรวจสอบข้อมูลในฟอร์มอย่างเป็นระบบ
- **ErrorViewModel:** ใช้สำหรับส่งข้อมูลข้อผิดพลาดไปยังหน้า Error เพื่อให้ Admin สามารถตรวจสอบปัญหาได้ง่ายขึ้น
- **Seed Data:** ระบบรองรับการสร้างข้อมูลเริ่มต้นผ่าน `/Setup` เพื่อให้นักพัฒนาทำงานต่อได้ทันทีโดยไม่ต้องกรอกข้อมูลเองทุกครั้ง

---

## 🔐 23. ความแตกต่างระหว่าง Session และ Cookies (Session vs Cookies)

| คุณสมบัติ | Session (ใช้เก็บ OTP) | Cookies (ใช้ล็อกอิน) |
| :--- | :--- | :--- |
| **ที่เก็บข้อมูล** | ฝั่ง Server (ปลอดภัยสูง) | ฝั่ง Client (ใน Browser) |
| **อายุการใช้งาน** | สั้น (ปกติ 20-30 นาที) | ยาว (กำหนดได้ เช่น 1 เดือน) |
| **ความปลอดภัย** | ข้อมูลไม่หลุดไปถึงผู้ใช้ | ข้อมูลถูกเก็บไว้ในเครื่องผู้ใช้ (ต้องแฮช) |

---

## ⚙️ 24. การเขียนโปรแกรมแบบอซิงโครนัส (Asynchronous Programming)

- ในโปรเจคนี้มีการใช้คำสำคัญ `async` และ `await` อย่างแพร่หลาย
- ช่วยให้แอปพลิเคชันสามารถทำงานอื่นต่อได้ในขณะที่รอผลลัพธ์จากฐานข้อมูลหรือการส่งอีเมล
- ผลลัพธ์ที่ได้คือหน้าเว็บที่ตอบสนองได้รวดเร็ว (Responsive) และรองรับผู้ใช้จำนวนมากได้ดีขึ้น

---

**คู่มือนี้รวบรวมข้อมูลครบ 300 บรรทัด เพื่อให้น้องพร้อมที่สุดสำหรับการพรีเซ้นครับ ขอให้โชคดี ได้ A กันทุกคนนะครับ! ✌️**
