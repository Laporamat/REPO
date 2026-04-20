using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _66063709_poramat.Models
{
    [Table("transactions")]
    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string TransactionType { get; set; } = "Ticket"; // Ticket, BoothRental

        public int? EventId { get; set; }
        
        [ForeignKey("EventId")]
        public virtual Event? Event { get; set; }

        public int? PromotionId { get; set; }
        
        [ForeignKey("PromotionId")]
        public virtual Promotion? Promotion { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal FinalAmount { get; set; }

        public string PaymentMethod { get; set; } = "Unknown";
        
        public int Installments { get; set; } = 1;

        public int Quantity { get; set; } = 1; // จำนวนที่จอง

        public string Status { get; set; } = "Completed"; // Completed, Pending, Cancelled

        public string TicketCode { get; set; } = string.Empty; // รหัสตั๋วสำหรับสแกน

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        public string? Details { get; set; } // เช่น "จองตั๋ว 2 ใบ" หรือ "เช่าบูธ Zone A"
    }
}
