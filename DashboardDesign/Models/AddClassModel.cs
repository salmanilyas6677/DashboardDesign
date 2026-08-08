using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    [Table("tblAddClass")]
    public class AddClassModel
    {
        [Key]

        public int AcID { get; set; }

        public string AcName { get; set; }
    }
}