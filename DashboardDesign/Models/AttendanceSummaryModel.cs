using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    public class AttendanceSummaryModel
    {
        public int PersonID { get; set; }

        public string Name { get; set; }

        public string RollNumber { get; set; }

        public int TotalDays { get; set; }

        public int PresentDays { get; set; }

        public int AbsentDays { get; set; }

        public int LateDays { get; set; }

        public decimal AttendancePercentage { get; set; }

    }
}