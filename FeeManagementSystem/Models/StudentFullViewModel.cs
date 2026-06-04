using FeeManagementSystem.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FeeManagementSystem.Models
{
    public class StudentFullViewModel
    {
        public StudentTbl Student { get; set; }
        public TblHostelHistory CurrentHostel { get; set; }
        public List<HostelViewModel> HostelHistory { get; set; }
    }
}