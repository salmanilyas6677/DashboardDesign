using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    [Table("tblAttendance")]
    public class AttendanceModel
    {
        [Key]
        public int AttendanceID { get; set; }


        // Student / Teacher
        [Required]
        public string AttendanceType { get; set; }


        // StudentID ya TeacherID
        [Required]
        public int PersonID { get; set; }


        [Required]
        public DateTime AttendanceDate { get; set; }


        // Student ke liye required
        // Teacher ke liye null ho sakta hai
        public int? ClassID { get; set; }


        // Student ke liye required
        // Teacher ke liye null ho sakta hai
        public int? SectionID { get; set; }


        // Present / Absent / Leave / Late
        [Required]
        public string Status { get; set; }


        public string? Remarks { get; set; }


        public DateTime CreatedDate { get; set; }
    }
}