using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _66063709_poramat.Models
{
    [Table("events")]
    public class Event
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string FloorPlanImageUrl { get; set; } = string.Empty; // สำหรับแสดงผังงาน
        public DateTime? EndDate { get; set; } // วันที่สิ้นสุดงานสำหรับลบอัตโนมัติ
        public string Organizer { get; set; } = string.Empty; // ผู้จัดงาน
        public string Schedule { get; set; } = string.Empty; // กำหนดการ (JSON หรือ Text)
        public decimal Price { get; set; } = 0; // ราคาตั๋วพื้นฐาน
        public int Capacity { get; set; } = 0; // จำนวนตั๋วทั้งหมด
    }
}