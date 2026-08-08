using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    public class NewFeeCollectionModel
    {
        public int StudentId { get; set; }
        public string FeeName { get; set; }
        public string Month { get; set; }  // "January", "February" etc.
        public int Year { get; set; }
        public decimal? Discount { get; set; }
        public decimal? Fine { get; set; }
        public decimal? PaidAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string Remarks { get; set; }
    }
}