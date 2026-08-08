using System;

namespace DashboardDesign.Models
{
    public class PaymentTransactionModel
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }  // Cash, Cheque, Online
        public string? BankName { get; set; }
        public string? ChequeNo { get; set; }
        public string? TransactionId { get; set; }
        public string ReceiptNo { get; set; }
        public string Status { get; set; }  // Success, Failed, Pending
        public DateTime CreatedDate { get; set; }
        public string? Month { get; set; }  // "2026-03" for reporting
        public string? Remarks { get; set; }

        // Navigation property
        public virtual AddStudentModel Student { get; set; }
    }
}