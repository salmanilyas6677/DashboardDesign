using System;
using System.Collections.Generic;

namespace DashboardDesign.Models
{
    public class AttendanceSaveModel
    {

        public string AttendanceType { get; set; } = string.Empty;


        public DateTime AttendanceDate { get; set; }
        public int? ClassID { get; set; }
        public int? SectionID { get; set; }
        public List<AttendanceDetailModel> AttendanceData { get; set; }
            = new List<AttendanceDetailModel>();
    }



    public class AttendanceDetailModel
    {

        public int PersonID { get; set; }


        public string Status { get; set; } = "P";


        public string? Remarks { get; set; }

    }

}