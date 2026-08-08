using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    public class FeeReceiptModel
    {

        public int PaymentID { get; set; }

        public string ReceiptNo { get; set; }

        public DateTime PaymentDate { get; set; }


        // Student Info

        public int StudentID { get; set; }

        public string StudentName { get; set; }

        public string RegistrationNumber { get; set; }

        public string ClassName { get; set; }



        // Fee Info

        public int Month { get; set; }

        public int Year { get; set; }


        public decimal TotalAmount { get; set; }


        public decimal DiscountAmount { get; set; }


        public decimal FineAmount { get; set; }


        public decimal NetAmount { get; set; }


        public decimal PaidAmount { get; set; }


        public decimal RemainingAmount { get; set; }



        public string PaymentMethod { get; set; }

        public string Remarks { get; set; }


    }
}