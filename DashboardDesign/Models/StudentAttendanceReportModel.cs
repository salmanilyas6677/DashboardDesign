using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
// StudentAttendanceReportModel.cs
namespace DashboardDesign.Models
{
    public class StudentAttendanceReportModel
    {
        // Student Info
        public string RollNumber { get; set; }
        public string Name { get; set; }
        public string ClassName { get; set; }
        public string SectionName { get; set; }

        // Daily Records
        public DateTime? AttendanceDate { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
        public string DayName { get; set; }

        // Summary
        public int TotalDays { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public int LateDays { get; set; }
        public int HolidayDays { get; set; }
        public double AttendancePercentage { get; set; }
    }
}