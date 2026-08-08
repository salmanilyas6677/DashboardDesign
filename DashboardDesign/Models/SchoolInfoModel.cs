using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    [Table("tblSchoolInfo")]
    public class SchoolInfoModel
    {

        [Key]
        public int SchoolId { get; set; }


        [Required]
        public string SchoolName { get; set; }


        public string? SchoolShortName { get; set; }


        public string? LogoPath { get; set; }


        public string? Address { get; set; }


        public string? Phone { get; set; }


        public string? Mobile { get; set; }


        public string? Email { get; set; }


        public string? Website { get; set; }


        public string? PrincipalName { get; set; }


        public string? RegistrationNo { get; set; }


        public string? AffiliationNo { get; set; }


        public int? EstablishedYear { get; set; }


        public string? SchoolType { get; set; }


        public string? City { get; set; }


        public string? Country { get; set; }


        public string? HeaderText { get; set; }


        public string? FooterText { get; set; }


        public DateTime CreatedDate { get; set; }


        public string? Status { get; set; }

    }
}