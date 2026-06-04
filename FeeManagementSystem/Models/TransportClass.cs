using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FeeManagementSystem.Models
{
    public class RouteBoardingVM
    {
        public string RouteName { get; set; }
        public string BoardingPoint { get; set; }
        public int StudentCount { get; set; }
        public short? routeorder { get; set; }
        public int? RouteOrder { get; set; }

    }
    public class BoardingSummaryVM
    {
        public string BoardingPoint { get; set; }
        public int StudentCount { get; set; }
        public int? RouteOrder { get; set; }
        public int? Enrolno { get; set; }
    }
    public class transportVM
    {
        public string Enrolno { get; set; }

        public string BoardingPoint { get; set; }
        public string Period { get; set; }
        public string Semester { get; set; }
        public decimal? TrAmount { get; set; }
        public string TrStatus { get; set; }
        public string Mode { get; set; }

    }
}