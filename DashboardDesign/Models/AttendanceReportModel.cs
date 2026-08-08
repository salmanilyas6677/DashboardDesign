using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    public class AttendanceReportModel
    {

        public int AttendanceID { get; set; }


        public string AttendanceType { get; set; } = "";


        public int PersonID { get; set; }


        public string? RollNumber { get; set; }


        public string Name { get; set; } = "";


        public DateTime AttendanceDate { get; set; }


        public string Status { get; set; } = "";


        public string? Remarks { get; set; }


        public int? ClassID { get; set; }


        public int? SectionID { get; set; }


    }
}