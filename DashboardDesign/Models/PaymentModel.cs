using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    public class PaymentModel
    {
        public int InvoiceId { get; set; }
        public decimal Amount { get; set; }
        public string ReceiptNo { get; set; }
        public string PaymentMethod { get; set; }
        public string Remarks { get; set; }
    }
}