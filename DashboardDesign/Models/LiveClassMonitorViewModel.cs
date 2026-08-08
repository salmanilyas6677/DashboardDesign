using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
  public class LiveClassMonitorViewModel
{
        public int TeacherID { get; set; }

        public string TeacherName { get; set; } = "";
    public string SubjectName { get; set; } = "";
        public string ClassName { get; set; } = "";
        public string SectionName { get; set; } = "";
        public string RoomName { get; set; } = "";
        public string StartTime { get; set; } = "";
        public string EndTime { get; set; } = "";
        public string Status { get; set; } = "";
        public string RemainingTime { get; set; } = "";
        public string Day { get; set; }


    }
}