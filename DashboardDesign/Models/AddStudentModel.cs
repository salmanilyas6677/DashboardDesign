using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    public class AddStudentModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public int ClassID { get; set; }
        public int SectionID { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; }
        public string FatherName { get; set; }
        public string FatherPhone { get; set; }
        public string RollNumber { get; set; }
        public string RegistrationNumber { get; set; }
        public string FamilyCode { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? StudentPic { get; set; }
        public string? Barcode { get; set; }
        public DateTime? LastPaidDate { get; set; }

        // ======== 🆕 YE SAB DATABASE COLUMNS NAHI HAIN - NotMapped lagana zaroori hai ========

        [NotMapped]
        public string? ClassName { get; set; }

        [NotMapped]
        public string? SectionName { get; set; }

        [NotMapped]
        public decimal MonthlyFee { get; set; }

        [NotMapped]
        public decimal TotalPending { get; set; }

        [NotMapped]
        public int PendingMonths { get; set; }

        [NotMapped]
        public string LastPaidMonthDisplay
        {
            get
            {
                return LastPaidDate.HasValue ? LastPaidDate.Value.ToString("MMMM yyyy") : "Never Paid";
            }
        }
        // ============================================================
    }
}