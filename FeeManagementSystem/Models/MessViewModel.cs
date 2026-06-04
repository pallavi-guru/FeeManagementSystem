using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FeeManagementSystem.Models
{
    public class MessViewModel
    {
        public string TrID { get; set; }
        public string Enrolno { get; set; }
        public string AppNo { get; set; }
        public string StudentName { get; set; }
        public string Gender { get; set; }
        public string University { get; set; }
        public string Semester { get; set; }
        public decimal? Amount { get; set; }
        public string Period { get; set; }
        public string Batch { get; set; }
        public string Program { get; set; }
        public DateTime? AllocationDate { get; set; }
        public string FeeDetails { get; set; }

    }
}