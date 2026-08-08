using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    [Table("tblAddSubject")]
    public class AddSubjectModel
    {
        [Key]
        public int as_ID { get; set; }
        public string as_SubjectName { get; set; }
    }
}