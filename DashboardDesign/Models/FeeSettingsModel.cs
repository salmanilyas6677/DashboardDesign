using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DashboardDesign.Models;  // ✅ YEH ADD KARO - Agar Class is namespace mein hai

namespace DashboardDesign.Models
{
    public class FeeSettingsModel
    {
        public int Id { get; set; }
        public int ClassID { get; set; }
        public decimal MonthlyFee { get; set; }
        public decimal? AnnualFee { get; set; }
        public decimal? BusFee { get; set; }
        public decimal LateFeePerDay { get; set; } = 50;
        public decimal MaxLateFee { get; set; } = 1000;
        public int DueDay { get; set; } = 10;  // 10th of every month
        public int GracePeriodDays { get; set; } = 0;
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

        // Navigation property
        public virtual DashboardDesign.Models.AddClassModel Class { get; set; }
    }
}