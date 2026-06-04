using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FeeManagementSystem.Models
{
    public class HostelViewModel
    {
        public string EnrollmentNo { get; set; }
        public string Name { get; set; }
        public string ProgramName { get; set; }
        public string HostelName { get; set; }
        public string RoomNo { get; set; }
        public string Semester { get; set; }

        public DateTime? AllocationDate { get; set; }
        public DateTime? VacatedDate { get; set; }
        public string VacatedBy { get; set; }
        public string Reason { get; set; }
        public decimal? TotalAmount { get; set; }
        public string RoomType { get; set; }
        public decimal? Amount { get; set; }
        public decimal? TransactionAmount { get; set; }
        public string TransactionStatus { get; set; }
        public DateTime? TransactionDate { get; set; }

        public string StudentName { get; set; }

        public string OldHostel { get; set; }
        public DateTime? ChangeDate { get; set; }
        public int TotalChangesThisMonth { get; set; }
        public string NewHostel { get; set; }
        public string University { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string AppNo { get; set; }
    
    }
}