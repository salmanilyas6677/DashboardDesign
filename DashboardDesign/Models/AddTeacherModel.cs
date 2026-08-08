using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    public class AddTeacherModel
    {
        [Key]
        public int TeacherId { get; set; }
        public string? FullName { get; set; }
        public string? FatherName { get; set; }
        public string? CNIC { get; set; }
        public string? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? MobileNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public DateTime? JoiningDate { get; set; }
        public decimal? Salary { get; set; }
        public string? Status { get; set; }
    }
    public class TeacherDetailModel
    {
        [Key]
        public int DetailId { get; set; }
        public int TeacherId { get; set; }
        public int? SubjectID { get; set; }
        public string? Day { get; set; }
        public int? ClassID { get; set; }
        public int? RoomID { get; set; }
        public int? SectionID { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public string? Remarks { get; set; }

    }
}
