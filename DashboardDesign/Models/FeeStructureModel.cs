using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    [Table("tblFeeStructure")]
    public class FeeStructureModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]  // ← YEH LAGAO
        public int FeeStructureID { get; set; }
        public int ClassID { get; set; }
        public string FeeName { get; set; }
        public decimal Amount { get; set; }
        public string FeeType { get; set; }
        public string SessionYear { get; set; }
        public int? DueDay { get; set; }
        public bool Status { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;  // ← Default value

        [NotMapped]  // ← Database mein column nahi banega
        public string ClassName { get; set; }
    }
}