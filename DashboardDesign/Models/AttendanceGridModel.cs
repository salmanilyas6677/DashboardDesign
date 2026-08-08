using System;

namespace DashboardDesign.Models
{
    public class AttendanceGridModel
    {
        public int PersonID { get; set; }

        public string? RollNumber { get; set; }

        public string Name { get; set; } = string.Empty;

        public int? ClassID { get; set; }

        public string Status { get; set; } = "P";

        public string? Remarks { get; set; }
    }
}