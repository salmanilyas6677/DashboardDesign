using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    [Table("tblFeePayment")]
    public class FeePaymentModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PaymentID { get; set; }

        [Required]
        public int InvoiceID { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountPaid { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; }

        [MaxLength(50)]
        public string PaymentMethod { get; set; }

        [MaxLength(50)]
        public string ReceiptNo { get; set; }

        public int? ReceivedBy { get; set; }

        [MaxLength(250)]
        public string Remarks { get; set; }

        // ❌ Navigation property REMOVE karein
        // [ForeignKey("InvoiceID")]
        // public virtual FeeInvoiceModel Invoice { get; set; }
    }
}