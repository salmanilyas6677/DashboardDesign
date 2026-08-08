using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDesign.Models
{
    public class PaymentResultModel
    {

        public int PaymentID { get; set; }

        public string Message { get; set; }

    }
}