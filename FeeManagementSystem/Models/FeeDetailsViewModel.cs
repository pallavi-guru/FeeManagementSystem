using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FeeManagementSystem.Models
{
    public class FeeDetailsViewModel
    {
        public string Name { get; set; }
        public string EnrollmentNo { get; set; }

        public decimal HostelFee { get; set; }
        public decimal MessFee { get; set; }
        public decimal AdmissionFee { get; set; }
        public decimal SecurityDeposit { get; set; }
        public decimal CautionDeposit { get; set; }
        public decimal HostelDue { get; set; }
        public decimal Extra { get; set; }
        public decimal Semester { get; set; }
        public decimal SemesterBridge { get; set; }
        public decimal TransportFee { get; set; }
        public decimal Partial { get; set; }

        public decimal DueAmount { get; set; }

        public decimal TotalPaid { get; set; }
    }

}