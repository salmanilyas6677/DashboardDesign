using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    public class StudentListViewModel
    {
        // ===== EXISTING PROPERTIES (Database se aayenge) =====
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? RollNumber { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? Status { get; set; }
        public string? StudentPic { get; set; }
        public DateTime? LastPaidDate { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public int ClassID { get; set; }
        public int SectionID { get; set; }

        // ===== 🆕 YE SAB COMPUTED / JOIN SE AANE WALI HAIN - DATABASE COLUMN NAHI =====

        [NotMapped]
        public string? ClassName { get; set; }

        [NotMapped]
        public string? SectionName { get; set; }

        [NotMapped]
        public decimal MonthlyFee { get; set; }

        [NotMapped]
        public int PendingMonths { get; set; }

        [NotMapped]
        public decimal TotalPending { get; set; }

        [NotMapped]
        public bool IsOverdue { get; set; }

        [NotMapped]
        public string LastPaidMonthDisplay { get; set; } = "Never Paid";

        // ===== BADGE PROPERTIES (Get-only, calculation based) =====

        [NotMapped]
        public string FeeStatusBadge
        {
            get
            {
                if (IsOverdue) return "danger";
                if (PendingMonths > 0) return "warning";
                return "success";
            }
        }

        [NotMapped]
        public string FeeStatusText
        {
            get
            {
                if (IsOverdue) return "Overdue";
                if (PendingMonths > 0) return "Pending";
                return "Paid";
            }
        }

        [NotMapped]
        public string StatusBadge
        {
            get
            {
                return Status?.ToLower() == "active" ? "success" : "secondary";
            }
        }
    }
}