using FeeManagementSystem.Controllers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace FeeManagementSystem.Models
{
    public class MessSummaryVM
    {
        public DbSet<messreport> messreports { get; set; }
        public DateTime MealDate { get; set; }
        public int Id { get; set; }
        public int BreakfastCount { get; set; }
        public int LunchCount { get; set; }
        public int SnacksCount { get; set; }
        public int DinnerCount { get; set; }
    }

    public class MessChangeRequestVM
    {
        public int Id { get; set; }

        public string EnrollmentNo { get; set; }

        public string Name { get; set; }

        public int? NewMess { get; set; }

        public string Reason { get; set; }

        public string Status { get; set; }

        public string ApprovedBy { get; set; }
    }
    public class StudentHistoryVM
    {
        public string SemesterType { get; set; }
        public string EnrollmentNo { get; set; }

        public string Name { get; set; }

        public int TotalDays { get; set; }

        public int BreakfastCount { get; set; }

        public int LunchCount { get; set; }

        public int SnacksCount { get; set; }

        public int DinnerCount { get; set; }

        public int? CurrentMess { get; set; }

        public DateTime? ChangedDate { get; set; }

        public string ApprovedBy { get; set; }

        public string Status { get; set; }

        public int? NewMess { get; set; }
        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }
        public DateTime? RequestDate { get; set; }

        public DateTime? ApprovedDate { get; set; }
    }
}