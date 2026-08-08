using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    [Table("tblRoomNo")]
    public class AddRoomModel
    {
        [Key]
        public int r_ID { get; set; }
        public string r_Name { get; set; }
    }
}