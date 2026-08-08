using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    [Table("tblSection")]
    public class AddSectionModel
    {
        [Key]
        public int s_Id { get; set; }
        public string s_Name { get; set; }
    }
}