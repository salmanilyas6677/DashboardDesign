using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    [Table("tblFeeInvoice")]
    public class FeeInvoiceModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int InvoiceID { get; set; }

        [Required]
        public int StudentID { get; set; }
        public decimal RemainingAmount { get; set; } = 0; // ✅ NON-NULLABLE

        [Required]
        public int Month { get; set; }

        [Required]
        public int Year { get; set; }

        [MaxLength(100)]
        public string FeeName { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal FineAmount { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal NetAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]

        [MaxLength(20)]
        public string Status { get; set; }

        public DateTime? DueDate { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        // ❌ Navigation properties REMOVE karein - isi wajah se error aa raha hai
        // [ForeignKey("StudentID")]
        // public virtual AddStudentModel Student { get; set; }
        // public virtual ICollection<FeePaymentModel> Payments { get; set; }
    }
}