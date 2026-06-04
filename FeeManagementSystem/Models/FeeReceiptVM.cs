using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FeeManagementSystem.Models
{
    public class FeeReceiptVM
    {
        public int Id { get; set; }
        public string TransactionOrder { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string Name { get; set; }
        public string EnrollmentNo { get; set; }
        public string ProgramName { get; set; }
        public string Semester { get; set; }
        public string University { get; set; }
        public string FeeParticular { get; set; }
        public decimal Amount { get; set; }

        public string Batch { get; set; }
    }
}