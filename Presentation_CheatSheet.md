# 📗 คู่มือเตรียมพรีเซ้นโปรเจค Organizer (ฉบับสมบูรณ์ - เจาะลึกรายบรรทัดและการเชื่อมโยง)

ไฟล์นี้สรุปการทำงานของระบบแบบละเอียด พร้อมระบุ Path และ **"การเชื่อมโยงข้อมูล"** ระหว่างไฟล์ เพื่อให้น้องอธิบาย Flow ของโปรแกรมได้อย่างชัดเจนครับ

---

## 🔄 0. ภาพรวมการเชื่อมโยงระบบ (System Architecture)

ก่อนดูโค้ดรายบรรทัด ต้องเข้าใจก่อนว่าแต่ละส่วน "คุยกัน" ยังไง:
1.  **View (หน้าเว็บ):** ส่งคำขอ (Request) ผ่าน Form หรือ AJAX ไปยัง **Controller**
2.  **Controller (สมอง):** รับคำขอมาประมวลผล โดยเรียกใช้ **Service** (เช่น ส่งเมล) และติดต่อกับ **Database** ผ่าน **DbContext**
3.  **Model (โครงสร้างข้อมูล):** เป็นตัวกลางที่ใช้รับ-ส่งข้อมูลระหว่าง Controller และ Database
4.  **Database (MySQL):** เก็บข้อมูลจริงตามโครงสร้างที่ Model กำหนดไว้

---

## 📂 1. การตั้งค่าและจุดเริ่มต้น (Startup Flow)

### **ไฟล์: [Program.cs](file:///c:/Organizer/66063709%20poramat/Program.cs)**
**การเชื่อมโยง:** เป็นจุดรวมพลที่บอกว่าใครต้องทำงานกับใคร
- **เชื่อม DB:** บรรทัด **L12-14** บอกให้ระบบรู้จัก [AppDbContext.cs](file:///c:/Organizer/66063709%20poramat/Data/AppDbContext.cs) เพื่อใช้ติดต่อ MySQL
- **เชื่อม Service:** บรรทัด **L26** ลงทะเบียน [EmailService.cs](file:///c:/Organizer/66063709%20poramat/Services/EmailService.cs) เพื่อให้ Controller อื่นๆ เรียกใช้งานได้ผ่านระบบ **Dependency Injection**
- **เตรียมข้อมูล:** บรรทัด **L43-55** เป็น Logic ที่รันตอนเปิดเครื่อง เพื่อเช็คความพร้อมของตารางใน DB

---

## 🔐 2. Flow การยืนยันตัวตน (Authentication Flow)

### **การลงทะเบียน (Registration)**
1.  **View:** `Register.cshtml` ส่งอีเมลไปที่ **L25** ของ [AccountController.cs](file:///c:/Organizer/66063709%20poramat/Controllers/AccountController.cs)
2.  **Controller:** สุ่ม OTP เก็บลง **Session** และเรียก [EmailService.cs](file:///c:/Organizer/66063709%20poramat/Services/EmailService.cs) ให้ส่งเมล
3.  **View:** User กรอก OTP กลับมาที่ **L172** ของ Controller
4.  **Controller:** เช็ค OTP กับ Session -> ถ้าผ่านจะเรียก [User.cs](file:///c:/Organizer/66063709%20poramat/Models/User.cs) มาเก็บข้อมูล -> สั่ง **DbContext** บันทึกลง MySQL

### **การเข้าสู่ระบบ (Login)**
1.  **View:** Form Login ส่งข้อมูลมาที่ **L125** ของ [AccountController.cs](file:///c:/Organizer/66063709%20poramat/Controllers/AccountController.cs)
2.  **Controller:** เรียก **DbContext** ไปค้นหา User ในตาราง `users`
3.  **Logic:** ใช้ `BCrypt.Verify` เทียบรหัส -> ถ้าผ่านจะสร้าง **Cookie** เก็บไว้ที่ Browser เพื่อให้ User ไม่ต้อง Login ซ้ำ

---

## 🎟️ 3. Flow การจองตั๋ว (Booking Logic Flow)

นี่คือส่วนที่ซับซ้อนที่สุดและอาจารย์ชอบถามที่สุด:
1.  **Home View:** [Index.cshtml](file:///c:/Organizer/66063709%20poramat/Views/Home/Index.cshtml) แสดงรายการอีเวนต์จากตาราง `events`
2.  **User Action:** กดจองตั๋ว -> ส่ง `eventId` ไปที่ [BookingController.cs](file:///c:/Organizer/66063709%20poramat/Controllers/BookingController.cs)
3.  **Validation (L28):** Controller เรียกข้อมูลจากตาราง `transactions` มา Sum จำนวนที่จองไปแล้ว เพื่อเช็คว่าตั๋วเต็มหรือยัง
4.  **Checkout View:** [Checkout.cshtml](file:///c:/Organizer/66063709%20poramat/Views/Booking/Checkout.cshtml) แสดงสรุปราคา
    - **AJAX Connection:** เมื่อใส่โค้ดส่วนลด จะวิ่งไปที่ **L48** ของ Controller เพื่อเช็คตาราง `promotions` แล้วส่งผลลัพธ์กลับมาอัปเดตหน้าจอทันที
5.  **Confirmation (L80):** เมื่อกดจ่ายเงิน Controller จะสร้างข้อมูลลงตาราง `transactions` (เชื่อมกับ `User` และ `Event`) แล้วเรียก [EmailService.cs](file:///c:/Organizer/66063709%20poramat/Services/EmailService.cs) เพื่อส่งตั๋วให้ User

---

## 📊 4. การจัดการข้อมูลและรายงาน (Admin Flow)

### **รายงานยอดขาย (Sales Report)**
- **ไฟล์:** [EventController.cs](file:///c:/Organizer/66063709%20poramat/Controllers/EventController.cs) บรรทัด **L21**
- **การเชื่อมโยง:** ใช้คำสั่ง `.Include(t => t.Event).Include(t => t.Promotion)` เพื่อสั่งให้ Entity Framework ไปดึงข้อมูลจาก 3 ตารางมา Join กันในคำสั่งเดียว เพื่อนำมาแสดงผลในหน้าสรุปยอดขาย

---

## ❓ 5. คำถามเจาะลึก "มันเชื่อมกันยังไง?"

1. **"Controller รู้ได้ยังไงว่าต้องใช้ DbContext ตัวไหน?"**
   - *คำตอบ:* เพราะเราลงทะเบียนไว้ใน [Program.cs](file:///c:/Organizer/66063709%20poramat/Program.cs) และส่งผ่าน **Constructor** ของ Controller ครับ (เรียกว่า Dependency Injection)

2. **"ถ้าเปลี่ยนโครงสร้าง Model ใน C# ฐานข้อมูลจะเปลี่ยนตามไหม?"**
   - *คำตอบ:* เปลี่ยนครับ ถ้าเราใช้คำสั่ง **Migration** ระบบจะอ่านโครงสร้างจาก [Models](file:///c:/Organizer/66063709%20poramat/Models/) แล้วไปอัปเดตตารางใน MySQL ให้ตรงกัน

3. **"Session กับ Cookie ต่างกันยังไงในโปรเจคนี้?"**
   - *คำตอบ:* **Cookie** ใช้เก็บข้อมูลยืนยันตัวตน (Role, Username) ไว้ที่ Browser ตลอดเวลาที่ยังไม่ Logout ส่วน **Session** ใช้เก็บข้อมูลชั่วคราวที่มีความลับสูง เช่น OTP ซึ่งจะหายไปเมื่อปิด Browser หรือหมดเวลา

4. **"ทำไมต้องมี `AppDbContext.cs`?"**
   - *คำตอบ:* เป็นเหมือน "สะพาน" ครับ/ค่ะ ถ้าไม่มีตัวนี้ Controller จะคุยกับ MySQL ไม่รู้เรื่อง ตัวนี้ทำหน้าที่แปลงคำสั่ง C# (LINQ) ให้เป็นภาษา SQL

---

## 💡 สรุป Path สำคัญที่ต้องจำ
- **จุดรวม Config:** [Program.cs](file:///c:/Organizer/66063709%20poramat/Program.cs)
- **ตัวจัดการฐานข้อมูล:** [AppDbContext.cs](file:///c:/Organizer/66063709%20poramat/Data/AppDbContext.cs)
- **โมเดลข้อมูลหลัก:** [User.cs](file:///c:/Organizer/66063709%20poramat/Models/User.cs), [Event.cs](file:///c:/Organizer/66063709%20poramat/Models/Event.cs), [Transaction.cs](file:///c:/Organizer/66063709%20poramat/Models/Transaction.cs)
- **ตรรกะธุรกิจหลัก:** [BookingController.cs](file:///c:/Organizer/66063709%20poramat/Controllers/BookingController.cs), [AccountController.cs](file:///c:/Organizer/66063709%20poramat/Controllers/AccountController.cs)

**คู่มือนี้เพิ่มส่วนการเชื่อมโยงเข้าไปให้แล้ว ตอนพรีเซ้นให้น้องลองอธิบายแบบไล่ลำดับ 1-2-3-4 จะทำให้อาารย์เห็นว่าน้องเข้าใจระบบอย่างแท้จริงครับ! สู้ๆ ครับ!**
