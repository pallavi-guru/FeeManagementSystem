using FeeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FeeManagementSystem.Controllers
{
    public class FeeMgtDashboardController : BaseController
    {
        private FeeManagementEntities1 db = new FeeManagementEntities1();
        public ActionResult MainDashboard()
        {
            if (Session["User"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        public ActionResult StudentInfo(string University, string programName, string Semester, string Batch)
        {
            string sessionUniversity = Session["University"]?.ToString();
            string role = Session["Role"]?.ToString();

            if (!string.IsNullOrEmpty(sessionUniversity) && role != "SuperAdmin")
            {
                University = sessionUniversity;
            }

            var universities = db.StudentTbls
                .Select(x => x.University)
                .Distinct()
                .ToList();

            ViewBag.University = new SelectList(universities, University);

            var programs = db.StudentTbls
                .Where(x => string.IsNullOrEmpty(University) || x.University == University)
                .Select(x => x.ProgramName)
                .Distinct()
                .ToList();

            ViewBag.ProgramName = new SelectList(programs, programName);

            var semesters = db.StudentTbls
                .Where(x =>
                    (string.IsNullOrEmpty(University) || x.University == University) &&
                    (string.IsNullOrEmpty(programName) || x.ProgramName == programName))
                .Select(x => x.Semester)
                .Distinct()
                .ToList();

            ViewBag.Semester = new SelectList(semesters, Semester);

            var batches = db.StudentTbls
                .Where(x =>
                    (string.IsNullOrEmpty(University) || x.University == University) &&
                    (string.IsNullOrEmpty(programName) || x.ProgramName == programName) &&
                    (string.IsNullOrEmpty(Semester) || x.Semester == Semester))
                .Select(x => x.Batch)
                .Distinct()
                .ToList();

            ViewBag.Batch = new SelectList(batches, Batch);

            var students = db.StudentTbls
                .Where(x =>
                    (string.IsNullOrEmpty(University) || x.University == University) &&
                    (string.IsNullOrEmpty(programName) || x.ProgramName == programName) &&
                    (string.IsNullOrEmpty(Semester) || x.Semester == Semester) &&
                    (string.IsNullOrEmpty(Batch) || x.Batch == Batch))
                .ToList();

            ViewBag.TotalStudents = students.Select(x => x.EnrollmentNo).Distinct().Count();
            ViewBag.MaleCount = students.Count(x => x.Gender.ToUpper() == "MALE");
            ViewBag.FemaleCount = students.Count(x => x.Gender.ToUpper() == "FEMALE");

            ViewBag.SelectedUniversity = University;

            return View(students);
        }
        public ActionResult FeeDetailsReport(DateTime? fromDate, DateTime? toDate, string programName, string semester, string status, string paidStatus, string university, string FeeDetails, string Enrolno)
        {
            string sessionUniversity = Session["University"]?.ToString();
            string role = Session["Role"]?.ToString();

            if (!string.IsNullOrEmpty(sessionUniversity) && role != "SuperAdmin")
            {
                university = sessionUniversity;
            }

            var query = db.TblFeeDetails.AsQueryable();

            if (fromDate.HasValue)
                query = query.Where(x => x.TransactionDate >= fromDate);

            if (toDate.HasValue)
                query = query.Where(x => x.TransactionDate <= toDate);

            query = query.Where(x =>
                (string.IsNullOrEmpty(university) || x.University == university) &&
                (string.IsNullOrEmpty(programName) || x.ProgramName == programName) &&
                (string.IsNullOrEmpty(semester) || x.Semester == semester)
            );

            if (!string.IsNullOrEmpty(status))
                query = query.Where(x => x.TransactionStatus == status);
            else
                query = query.Where(x => x.TransactionStatus == "Success");

            if (!string.IsNullOrEmpty(paidStatus))
            {
                if (paidStatus == "FullyPaid")
                    query = query.Where(x => x.DueAmount == 0);
                else if (paidStatus == "Due")
                    query = query.Where(x => x.DueAmount > 0);
            }

            if (!string.IsNullOrEmpty(FeeDetails))
                query = query.Where(x => x.FeeParticular == FeeDetails);

            if (!string.IsNullOrEmpty(Enrolno))
                query = query.Where(x => x.EnrollmentNo.Contains(Enrolno));

    

            var data = query
                .GroupBy(x => new { x.EnrollmentNo, x.Name })
                .Select(g => new FeeDetailsViewModel
                {
                    Name = g.Key.Name,
                    EnrollmentNo = g.Key.EnrollmentNo,

                    HostelFee = g.Where(x => x.FeeParticular == "Hostel Fee").Sum(x => (decimal?)x.Amount) ?? 0,
                    MessFee = g.Where(x => x.FeeParticular == "Mess Fee").Sum(x => (decimal?)x.Amount) ?? 0,
                    AdmissionFee = g.Where(x => x.FeeParticular == "Admission Fee").Sum(x => (decimal?)x.Amount) ?? 0,
                    SecurityDeposit = g.Where(x => x.FeeParticular == "Security Deposit").Sum(x => (decimal?)x.Amount) ?? 0,
                    CautionDeposit = g.Where(x => x.FeeParticular == "Caution Deposit").Sum(x => (decimal?)x.Amount) ?? 0,
                    HostelDue = g.Where(x => x.FeeParticular == "Hostel Due").Sum(x => (decimal?)x.Amount) ?? 0,
                    Extra = g.Where(x => x.FeeParticular == "Extra").Sum(x => (decimal?)x.Amount) ?? 0,
                    Semester = g.Where(x => x.FeeParticular == "Semester").Sum(x => (decimal?)x.Amount) ?? 0,
                    SemesterBridge = g.Where(x => x.FeeParticular == "Semester(Bridge)").Sum(x => (decimal?)x.Amount) ?? 0,
                    TransportFee = g.Where(x => x.FeeParticular == "Transport Fee").Sum(x => (decimal?)x.Amount) ?? 0,
                    Partial = g.Where(x => x.FeeParticular == "Partial").Sum(x => (decimal?)x.Amount) ?? 0,

                    DueAmount = g.Sum(x => (decimal?)x.DueAmount) ?? 0,
                    TotalPaid = g.Sum(x => (decimal?)x.Amount) ?? 0
                })
                .ToList();

            ViewBag.TotalCollection = data.Sum(x => (decimal?)x.TotalPaid) ?? 0;

            ViewBag.UniversityList = db.TblFeeDetails
                .Where(x => x.TransactionStatus == "Success" && x.University != null)
                .Select(x => x.University)
                .Distinct()
                .ToList();

            ViewBag.ProgramList = db.TblFeeDetails
                .Where(x => x.TransactionStatus == "Success" &&
                       (string.IsNullOrEmpty(university) || x.University == university))
                .Select(x => x.ProgramName)
                .Distinct()
                .ToList();

            ViewBag.SemesterList = db.TblFeeDetails
                .Where(x => x.TransactionStatus == "Success" &&
                       (x.University == university) ||
                       (string.IsNullOrEmpty(programName) || x.ProgramName == programName))
                .Select(x => x.Semester)
                .Distinct()
                .ToList();

            ViewBag.FeeParticularList = db.TblFeeDetails
                .Where(x => x.TransactionStatus == "Success")
                .Select(x => x.FeeParticular)
                .Distinct()
                .ToList();

            ViewBag.SelectedUniversity = university;
            ViewBag.SelectedProgram = programName;
            ViewBag.SelectedSemester = semester;
            ViewBag.SelectedFeeDetails = FeeDetails;
            ViewBag.SelectedFromDate = fromDate;
            ViewBag.SelectedToDate = toDate;

            ViewBag.FilterMessage = $"Fee details report of {(university ?? "All")} {programName ?? "All Programs"} {semester ?? "All Semesters"}";

            return View(data);
        }

        public ActionResult TransportFee(string search, string RouteName, string University, string BoardingPoint, string Period)
        {
            string sessionUniversity = Session["University"]?.ToString();
            string role = Session["Role"]?.ToString();

            if (!string.IsNullOrEmpty(sessionUniversity) && role != "SuperAdmin")
            {
                University = sessionUniversity;
            }
            ViewBag.TotalStudents = db.tblCBPTransportFeeCollections
                .Select(x => x.Enrolno).Distinct().Count();

            ViewBag.TotalUniversities = db.tblCBPTransportFeeCollections
                .Select(x => x.University).Distinct().Count();

            ViewBag.TotalRoutes = db.tblCBPTransportFeeCollections
                .Select(x => x.RouteName).Distinct().Count();

            ViewBag.TotalBoardingPoints = db.tblCBPTransportFeeCollections
                .Select(x => x.BoardingPoint).Distinct().Count();

            ViewBag.TotalSucessfulpayments = db.tblCBPTransportFeeCollections
                .Where(x => x.TrStatus == "Success")
                .Count();

            ViewBag.PaidStudents = db.tblCBPTransportFeeCollections
                .Where(x => x.TrStatus == "Success")
                .Select(x => x.Enrolno).Distinct().Count();

            ViewBag.Unpaidstudents = ViewBag.TotalStudents - ViewBag.PaidStudents;
            var universities = db.tblCBPTransportFeeCollections
                .Select(x => x.University).Distinct().ToList();
            ViewBag.SelectedUniversity = University;
            ViewBag.Universities = universities;

            if (!string.IsNullOrEmpty(University))
            {
                var routes = db.tblCBPTransportFeeCollections
                    .Where(x => x.University == University)
                    .Join(
                        db.tblCBPTrasnportRouteMasters,
                        fee => fee.RouteName,
                        bp => bp.RouteNo,
                        (fee, bp) => new
                        {
                            fee.RouteName,
                            bp.routeorder
                        }
                    )
                    .OrderBy(x => x.routeorder)
                    .Select(x => x.RouteName).ToList()
                    .Distinct()
                    .ToList();

                ViewBag.SelectedRoute = RouteName;
                ViewBag.routes = routes;
            }
            else
            {
                var routes = (from t in db.tblCBPTransportFeeCollections
                              join r in db.tblCBPTrasnportRouteMasters
                                  on t.RouteName equals r.RouteNo
                              orderby r.routeorder
                              select t.RouteName).ToList()
                  .Distinct()
                  .ToList();

                ViewBag.SelectedRoute = RouteName;
                ViewBag.routes = routes;
            }


            {
                if (!string.IsNullOrEmpty(University))
                {
                    var bordingpoint = db.tblCBPTrasnportBoardingPoints
                        .Where(x => x.University == University)
                        .OrderBy(x => x.RouteOrder)
                        .Select(x => x.BoardPoint).ToList().Distinct().ToList();
                    ViewBag.SelectedBoarding = BoardingPoint;
                    ViewBag.boarding = bordingpoint;
                }
                if (!string.IsNullOrEmpty(RouteName))
                {
                    var bordingpoint = db.tblCBPTrasnportBoardingPoints
                        .Where(x => x.RouteNo == RouteName)
                        .OrderBy(x => x.RouteOrder)

                        .Select(x => x.BoardPoint)
                        .ToList().Distinct().ToList();

                    ViewBag.SelectedBoarding = BoardingPoint;
                    ViewBag.boarding = bordingpoint;
                }
                else
                {
                    var bordingpoint = db.tblCBPTransportFeeCollections
                        .Select(x => x.BoardingPoint).Distinct().ToList();
                    ViewBag.SelectedBoarding = BoardingPoint;
                    ViewBag.boarding = bordingpoint;
                }
            }
            var periodList = System.Web.HttpRuntime.Cache["PeriodList"] as List<string>;
            if (periodList == null)
            {
                periodList = db.tblCBPTransportFeeCollections
                    .Select(x => x.Period).Distinct().OrderBy(x => x).ToList();
                System.Web.HttpRuntime.Cache["PeriodList"] = periodList;
            }
            ViewBag.Period = periodList;
            ViewBag.SelectedPeriod = Period;
            if (!string.IsNullOrEmpty(University) && !string.IsNullOrEmpty(Period) && string.IsNullOrEmpty(RouteName) && string.IsNullOrEmpty(BoardingPoint))
            {
                ViewBag.Routenames = (from rm in db.tblCBPTrasnportRouteMasters
                                      where db.tblCBPTransportFeeCollections.Any(f => f.University == University && f.RouteName == rm.RouteNo)
                                      join bp in db.tblCBPTrasnportBoardingPoints
                                      on rm.RouteNo equals bp.RouteNo
                                      join fee in db.tblCBPTransportFeeCollections
                                          .Where(f => f.University == University)
                                      on new { Route = rm.RouteNo, BP = bp.BoardPoint }
                                      equals new { Route = fee.RouteName, BP = fee.BoardingPoint }
                                      into feeGroup
                                      from fee in feeGroup.DefaultIfEmpty()

                                      group new { fee, rm, bp } by new
                                      {
                                          rm.RouteNo,
                                          bp.BoardPoint,
                                          rm.routeorder,
                                          bp.RouteOrder
                                      }
                    into g
                                      select new RouteBoardingVM
                                      {
                                          RouteName = g.Key.RouteNo,
                                          BoardingPoint = g.Key.BoardPoint,


                                          StudentCount = g.Where(x => x.fee != null)
                                                          .Select(x => x.fee.Enrolno)
                                                          .Distinct()
                                                          .Count(),

                                          routeorder = g.Key.routeorder,
                                          RouteOrder = g.Key.RouteOrder
                                      }
                )
                .OrderBy(x => x.routeorder)
                .ThenBy(x => x.RouteOrder)
                .ToList();
            }
            else if (!string.IsNullOrEmpty(University) && !string.IsNullOrEmpty(RouteName) && !string.IsNullOrEmpty(Period) && string.IsNullOrEmpty(BoardingPoint))
            {

                ViewBag.BoardingSummary = (
            from bp in db.tblCBPTrasnportBoardingPoints

            where bp.RouteNo == RouteName

            join fee in db.tblCBPTransportFeeCollections
                .Where(x => x.University == University && x.RouteName == RouteName && x.Period == Period)
            on bp.BoardPoint equals fee.BoardingPoint into feeGroup

            select new BoardingSummaryVM
            {
                BoardingPoint = bp.BoardPoint,


                StudentCount = feeGroup
                                .Select(x => x.Enrolno)
                                .Distinct()
                                .Count(),

                RouteOrder = bp.RouteOrder

            }).OrderBy(x => x.RouteOrder).ToList();
            }
            var query = db.tblCBPTransportFeeCollections
            .Where(x => x.TrStatus == "Success")
            .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                if (!string.IsNullOrEmpty(University))
                    query = query.Where(x => x.University == University);

                if (!string.IsNullOrEmpty(RouteName))
                    query = query.Where(x => x.RouteName == RouteName);

                if (!string.IsNullOrEmpty(BoardingPoint))
                    query = query.Where(x => x.BoardingPoint == BoardingPoint);

                if (!string.IsNullOrEmpty(Period))
                    query = query.Where(x => x.Period == Period);
            }

            var result = query.Select(x => new transportVM
            {
                Enrolno = x.Enrolno,
                BoardingPoint = x.BoardingPoint,
                Period = x.Period,
                Semester = x.Semester,
                TrAmount = x.TrAmount,
                TrStatus = x.TrStatus,
                Mode = x.Mode,

            }).ToList();

            return View(result);

        }

        public ActionResult TransportView(string university, string routeName, string boardingPoint, string period)
        {
            var students = db.tblCBPTransportFeeCollections
                             .Where(x =>
                                 x.University == university &&
                                 x.RouteName == routeName &&
                                 x.BoardingPoint == boardingPoint &&
                                 x.Period == period)
                             .GroupBy(x => x.Enrolno)
                             .Select(g => g.FirstOrDefault())
                             .ToList();


            ViewBag.SelectedUniversity = university;
            ViewBag.SelectedRoute = routeName;
            ViewBag.SelectedBoarding = boardingPoint;
            ViewBag.SelectedPeriod = period;

            return View(students);
        }
        public ActionResult Transportfeedetails(string enrolNo, string university, string routeName, string boardingPoint, string period, string Enrolno)
        {
            var student = db.StudentTbls.FirstOrDefault(x => x.EnrollmentNo == enrolNo);
            ViewBag.Students = student;
            ViewBag.SelectedUniversity = university;
            ViewBag.SelectedRoute = routeName;
            ViewBag.SelectedBoarding = boardingPoint;
            ViewBag.SelectedPeriod = period;
            var transportList = db.tblCBPTransportFeeCollections
      .Where(x => x.Enrolno == enrolNo)
      .ToList();

            ViewBag.TransportList = transportList;
            return View(student);
        }

        public ActionResult StdDetail(string enrolNo, string university, string routeName, string boardingPoint, string period)
        {
            var student = db.StudentTbls.FirstOrDefault(x => x.EnrollmentNo == enrolNo);
            ViewBag.Students = student;
            ViewBag.SelectedUniversity = university;
            ViewBag.SelectedRoute = routeName;
            ViewBag.SelectedBoarding = boardingPoint;
            ViewBag.SelectedPeriod = period;
            var transportList = db.tblCBPTransportFeeCollections
      .Where(x => x.Enrolno == enrolNo)
      .ToList();

            ViewBag.TransportList = transportList;


            return View(student);
        }
        public ActionResult MessFee(string enrolno, string University, string programName, string Semester, string period, string fee, string Batch)
        {
            string sessionUniversity = Session["University"]?.ToString();
            string role = Session["Role"]?.ToString();

            if (!string.IsNullOrEmpty(sessionUniversity) && role != "SuperAdmin")
            {
                University = sessionUniversity;
            }
            ViewBag.SelectedUniversity = University;

            var universities = db.StudentTbls
              .Select(x => x.University)
              .Distinct()
              .ToList();

            ViewBag.University = new SelectList(universities, University);
            var programs = db.StudentTbls
                .Where(x => string.IsNullOrEmpty(University) || x.University == University)
                .Select(x => x.ProgramName)
                .Distinct()
                .ToList();

            ViewBag.ProgramName = new SelectList(programs, programName);
            var semesters = db.StudentTbls
                .Where(x =>
                    (string.IsNullOrEmpty(University) || x.University == University) &&
                    (string.IsNullOrEmpty(programName) || x.ProgramName == programName))
                .Select(x => x.Semester)
                .Distinct()
                .ToList();

            ViewBag.Semester = new SelectList(semesters, Semester);
            var batches = db.StudentTbls
                .Where(x =>
                    (string.IsNullOrEmpty(University) || x.University == University) &&
                    (string.IsNullOrEmpty(programName) || x.ProgramName == programName) &&
                    (string.IsNullOrEmpty(Semester) || x.Semester == Semester))
                .Select(x => x.Batch)
                .Distinct()
                .ToList();

            ViewBag.Batch = new SelectList(batches, Batch);

            var data = from m in db.tblCBPMessFeeCollections
                       join s in db.StudentTbls
                       on m.Enrolno equals s.EnrollmentNo into studentGroup
                       from s in studentGroup.DefaultIfEmpty()
                       join f in db.TblFeeDetails on m.Enrolno equals f.EnrollmentNo into feeDetailsGroup
                       from f in feeDetailsGroup.DefaultIfEmpty()
                       select new MessViewModel
                       {
                           TrID = m.TrID,
                           Enrolno = m.Enrolno,
                           AppNo = s.AppNo,
                           StudentName = s != null ? s.Name : "Not Found",
                           Gender = s.Gender,
                           University = m.University,
                           Semester = m.Semester,
                           Amount = f.Amount,
                           Period = m.Period,
                           Program = s.ProgramName,
                           Batch = s.Batch,
                           AllocationDate = m.AllocationDate,
                           FeeDetails = f.FeeParticular
                       };

            if (!string.IsNullOrEmpty(enrolno))
            {
                data = data.Where(x => x.Enrolno.Contains(enrolno));
            }

            if (!string.IsNullOrEmpty(University))
            {
                data = data.Where(x => x.University == University);
            }

            if (!string.IsNullOrEmpty(period))
            {
                data = data.Where(x => x.Period == period);
            }

            if (!string.IsNullOrEmpty(Semester))
            {
                data = data.Where(x => x.Semester == Semester);
            }

            if (!string.IsNullOrEmpty(fee))
            {
                data = data.Where(x => x.FeeDetails == fee);
            }
            else
            {
                data = data.Where(x => x.FeeDetails == "Mess Fee");
            }

            data = data.Where(x => x.StudentName != "Not Found");

            var result = data
                        .GroupBy(x => x.Enrolno)
                        .Select(g => g.FirstOrDefault())
                        .ToList();

            ViewBag.TotalAmount = result.Sum(x => x.Amount) ?? 0;
            ViewBag.TotalStudents = result.Select(x => x.Enrolno).Distinct().Count();
            ViewBag.TotalUniversities = result.Select(x => x.University).Distinct().Count();

            string universityText = string.IsNullOrEmpty(University) ? "All Universities" : University;

            ViewBag.FilterMessage = $" Description : This is Mess Fee details of  {universityText} University .";



            return View(result);
        }
        public ActionResult messfeedetails(string enrolNo, string university, string Program, string Semester, string batch)
        {
            var student = db.StudentTbls.FirstOrDefault(x => x.EnrollmentNo == enrolNo);
            ViewBag.Students = student;
            ViewBag.SelectedUniversity = university;
            ViewBag.Selectedprogram = Program;
            ViewBag.Selectedsemester = Semester;
            ViewBag.Selectedbatch = batch;
            var Messlist = db.tblCBPMessFeeCollections
      .Where(x => x.Enrolno == enrolNo)
      .ToList();

            ViewBag.messlist = Messlist;


            return View(student);
        }

        public ActionResult HostelFee(string university, string hostel, string search, int page = 1)
        {
            List<HostelViewModel> data = new List<HostelViewModel>();
            string sessionUniversity = Session["University"]?.ToString();
            string role = Session["Role"]?.ToString();

            if (!string.IsNullOrEmpty(sessionUniversity) && role != "SuperAdmin")
            {
                university = sessionUniversity;
            }
            ViewBag.SelectedUniversity = university;
            if (!string.IsNullOrEmpty(university) || !string.IsNullOrEmpty(hostel) || !string.IsNullOrEmpty(search))
            {
                data = GetData(university, hostel, search);
            }

            ViewBag.TotalRecords = data.Count();
            ViewBag.TotalAmount = data.Sum(x => x.Amount ?? 0);
            ViewBag.TotalStudents = data.Select(x => x.EnrollmentNo).Distinct().Count();

            int pageSize = 10;
            int totalRecords = data.Count();

            var pagedData = data
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.CurrentPage = page;

            ViewBag.UniversityList = db.tblCBPHostelFeeCollections
                .Select(x => x.University)
                .Distinct()
                .ToList();

            ViewBag.HostelList = db.TblHostelHistories
                .Select(x => x.HostelName)
                .Distinct()
                .ToList();

            return View(pagedData);
        }

        private List<HostelViewModel> GetData(string university, string hostel, string search)
        {
            var data = (from h in db.TblHostelHistories

                        join f in db.TblFeeDetails
                        on h.EnrollmentNo equals f.EnrollmentNo into hf

                        join c in db.tblCBPHostelFeeCollections
                        on h.EnrollmentNo equals c.Enrolno into hc

                        select new
                        {
                            h,
                            Fees = hf,
                            Collections = hc
                        })
                        .AsEnumerable()
                        .GroupBy(x => x.h.EnrollmentNo)
                        .Select(g =>
                        {
                            var h = g.First().h;

                            var f = g.SelectMany(x => x.Fees)
                                     .OrderByDescending(x => x.TransactionDate)
                                     .FirstOrDefault();

                            var c = g.SelectMany(x => x.Collections)
                                     .OrderByDescending(x => x.PaymentDate)
                                     .FirstOrDefault();

                            return new HostelViewModel
                            {
                                EnrollmentNo = h.EnrollmentNo,
                                Name = f?.Name,

                                HostelName = h.HostelName,
                                RoomNo = h.RoomNo,

                                AllocationDate = h.AllocationDate,
                                VacatedDate = h.VacatedDate,

                                RoomType = f?.RoomType,
                                Amount = f?.Amount,
                                TransactionAmount = f?.TransactionAmount,
                                TransactionDate = f?.TransactionDate,

                                ProgramName = f?.ProgramName,
                                TransactionStatus = f?.TransactionStatus,
                                TotalAmount = f?.TotalAmount,

                                University = c?.University,
                                PaymentDate = c?.PaymentDate,
                                AppNo = c?.AppNo
                            };
                        });

            if (!string.IsNullOrEmpty(university))
                data = data.Where(x => (x.University ?? "") == university);

            if (!string.IsNullOrEmpty(hostel))
                data = data.Where(x => (x.HostelName ?? "") == hostel);

            if (!string.IsNullOrEmpty(search))
            {
                data = data.Where(x =>
                    (x.EnrollmentNo ?? "").Contains(search) ||
                    (x.RoomNo ?? "").Contains(search) ||
                    (x.HostelName ?? "").Contains(search) ||
                    (x.University ?? "").Contains(search) ||
                    (x.Name ?? "").Contains(search)
                );
            }
            return data.ToList();
        }
        public ActionResult HostelHistory(string id)
        {

            var student = (from h in db.TblHostelHistories

                           join f in db.TblFeeDetails
                           on h.EnrollmentNo equals f.EnrollmentNo into hf

                           join c in db.tblCBPHostelFeeCollections
                           on h.EnrollmentNo equals c.Enrolno into hc

                           where h.EnrollmentNo == id

                           select new
                           {
                               h,
                               Fees = hf,
                               Collections = hc
                           })
                           .AsEnumerable()
                           .GroupBy(x => x.h.EnrollmentNo)
                           .Select(g =>
                           {
                               var h = g.First().h;

                               var f = g.SelectMany(x => x.Fees)
                                        .OrderByDescending(x => x.TransactionDate)
                                        .FirstOrDefault();

                               var c = g.SelectMany(x => x.Collections)
                                        .OrderByDescending(x => x.PaymentDate)
                                        .FirstOrDefault();

                               return new HostelViewModel
                               {
                                   EnrollmentNo = h.EnrollmentNo,
                                   Name = f?.Name,
                                   HostelName = h.HostelName,
                                   RoomNo = h.RoomNo,
                                   RoomType = f?.RoomType,
                                   ProgramName = f?.ProgramName,
                                   TransactionStatus = f?.TransactionStatus,
                                   TotalAmount = f?.TotalAmount,
                                   University = c?.University,
                                   Amount = f?.Amount,
                                   AllocationDate = h.AllocationDate,
                                   VacatedDate = h.VacatedDate
                               };
                           }).FirstOrDefault();


            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            var history = db.TblHostelHistories
                .Where(x => x.EnrollmentNo == id)
                .OrderByDescending(x => x.AllocationDate)
                .ToList();

            var hostelHistory = history.Select((x, index) => new HostelViewModel
            {
                EnrollmentNo = x.EnrollmentNo,

                StudentName = student?.Name,

                OldHostel = index < history.Count - 1
                            ? history[index + 1].HostelName
                            : "-",

                NewHostel = x.HostelName,

                RoomNo = x.RoomNo,

                RoomType = student?.RoomType,

                ChangeDate = x.AllocationDate,

                Reason = x.Reason ?? "Hostel Changed",

                TotalChangesThisMonth = history.Count(h =>
                    h.AllocationDate.HasValue &&
                    h.AllocationDate.Value.Month == currentMonth &&
                    h.AllocationDate.Value.Year == currentYear)

            }).ToList();

            ViewBag.Student = student;

            return View(hostelHistory);
        }
        public ActionResult HostelDetails(string id)
        {
            var h = db.TblHostelHistories
                      .FirstOrDefault(x => x.EnrollmentNo == id);

            var f = db.TblFeeDetails
                      .OrderByDescending(x => x.TransactionDate)
                      .FirstOrDefault(x => x.EnrollmentNo == id);

            var c = db.tblCBPHostelFeeCollections
                      .OrderByDescending(x => x.PaymentDate)
                      .FirstOrDefault(x => x.Enrolno == id);

            HostelViewModel model = new HostelViewModel();

            if (h != null)
            {
                model.EnrollmentNo = h.EnrollmentNo;
                model.HostelName = h.HostelName;
                model.RoomNo = h.RoomNo;
                model.AllocationDate = h.AllocationDate;
                model.VacatedDate = h.VacatedDate;
                model.Reason = h.Reason;
            }

            if (f != null)
            {
                model.Name = f.Name;
                model.ProgramName = f.ProgramName;
                model.RoomType = f.RoomType;
                model.Amount = f.Amount;
                model.TotalAmount = f.TotalAmount;
                model.TransactionStatus = f.TransactionStatus;
            }

            if (c != null)
            {
                model.University = c.University;
                model.PaymentDate = c.PaymentDate;
                model.AppNo = c.AppNo;
            }

            return View(model);
        }



        collegeEntities db1 = new collegeEntities();
        public ActionResult MessReport(DateTime? fromDate, DateTime? toDate, DateTime? date, int? messType)
        {
            bool isSearched =
                fromDate != null || toDate != null;

            ViewBag.MessType = messType;
            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;

            if (!isSearched)
            {
                return View(new List<MessSummaryVM>());
            }

            var data = db1.messreports.AsQueryable();

            if (fromDate != null)
            {
                data = data.Where(x =>
                    x.MealDate >= fromDate.Value);
            }

            if (toDate != null)
            {
                data = data.Where(x =>
                    x.MealDate <= toDate.Value);
            }

            if (messType != null)
            {
                data = data.Where(x =>
                    x.MessType == messType);
            }

            var filteredData = data.ToList();

            var summary = filteredData
                .GroupBy(x => x.MealDate.Date)
                .Select(g => new MessSummaryVM
                {
                    MealDate = g.Key,

                    BreakfastCount =
                        g.Count(x => x.Breakfast == true),

                    LunchCount =
                        g.Count(x => x.Lunch == true),

                    SnacksCount =
                        g.Count(x => x.Snacks == true),

                    DinnerCount =
                        g.Count(x => x.Dinner == true)
                })
                .ToList();

            ViewBag.TotalBreakfast =
                filteredData.Count(x => x.Breakfast == true);

            ViewBag.TotalLunch =
                filteredData.Count(x => x.Lunch == true);

            ViewBag.TotalSnacks =
                filteredData.Count(x => x.Snacks == true);

            ViewBag.TotalDinner =
                filteredData.Count(x => x.Dinner == true);

            ViewBag.TotalStudents = filteredData
                .Select(x => x.EnrollmentNo)
                .Distinct()
                .Count();

            if (date != null)
            {
                ViewBag.DetailData = filteredData
                    .Where(x =>
                        x.MealDate.Date ==
                        date.Value.Date)
                    .ToList();

                ViewBag.SelectedDate = date;
            }

            return View(summary);
        }

        public ActionResult ChangeMess()
        {

            return View();
        }

        public JsonResult GetStudentMess(string enrollmentNo)
        {
            var student = db1.messreports
                .Where(x =>
                    x.EnrollmentNo == enrollmentNo)
                .Select(x => new
                {
                    x.Name,
                    x.MessType
                })
                .FirstOrDefault();

            return Json(
                student,
                JsonRequestBehavior.AllowGet
            );
        }

        public ActionResult ChangeMessRequest()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ChangeMessRequest(string EnrollmentNo, string Name, int MessType, string Reason)
        {
            if (string.IsNullOrWhiteSpace(
                EnrollmentNo))
            {
                TempData["Success"] =
                    "Enter Enrollment Number!";

                return RedirectToAction(
                    "ChangeMess");
            }

            var exists = db1.messreports.Any(x =>
                x.EnrollmentNo.Trim().ToLower()
                ==
                EnrollmentNo.Trim().ToLower());

            if (!exists)
            {
                TempData["Success"] =
                    "Invalid Enrollment Number!";

                return RedirectToAction(
                    "ChangeMess");
            }

            db1.Database.ExecuteSqlCommand(
                @"INSERT INTO MessChangeRequest(
                    EnrollmentNo,
                    Name,
                    NewMess,
                    Reason,
                    Status,
                    RequestDate
                )
                VALUES
                (
                    @p0,
                    @p1,
                    @p2,
                    @p3,
                    @p4,
                    GETDATE()
                )",

                EnrollmentNo,
                Name,
                MessType,
                Reason,
                "Pending"
            );


            TempData["Success"] =
                "Request Submitted Successfully!";

            return RedirectToAction(
                "ChangeMess");
        }
        public ActionResult Requests(string search)
        {
            ViewBag.Search = search;

            string query =
                @"SELECT *
                  FROM MessChangeRequest";

            if (!string.IsNullOrWhiteSpace(
                search))
            {
                query +=
                @" WHERE EnrollmentNo
                        LIKE '%' + @p0 + '%'
                    OR Name
                        LIKE '%' + @p0 + '%'";
            }

            query += " ORDER BY Id DESC";

            List<MessChangeRequestVM> data;

            if (!string.IsNullOrWhiteSpace(
                search))
            {
                data = db1.Database
                    .SqlQuery<MessChangeRequestVM>(
                        query,
                        search)
                    .ToList();
            }
            else
            {
                data = db1.Database
                    .SqlQuery<MessChangeRequestVM>(
                        query)
                    .ToList();
            }

            return View(data);
        }

        public ActionResult ApproveRequest(int id)
        {
            string approvedBy = "Admin";

            var req = db1.Database
                .SqlQuery<MessChangeRequestVM>(
                    @"SELECT *
                      FROM MessChangeRequest
                      WHERE Id = @p0",
                    id)
                .FirstOrDefault();

            if (req != null)
            {
                db1.Database.ExecuteSqlCommand(
                    @"
                    UPDATE messreport
                    SET MessType = @p0
                    WHERE LTRIM(RTRIM(
                        EnrollmentNo))
                    =
                    LTRIM(RTRIM(@p1))",

                    req.NewMess,
                    req.EnrollmentNo
                );

                db1.Database.ExecuteSqlCommand(
                    @"
                    UPDATE MessChangeRequest
                    SET Status = 'Approved',
                        ApprovedBy = @p1,
                        ApprovedDate = GETDATE()
                    WHERE Id = @p0",

                    id,
                    approvedBy
                );

                TempData["Success"] =
                    "Request Approved Successfully!";
            }

            return RedirectToAction(
                "Requests");
        }

        public ActionResult RejectRequest(int id)
        {
            db1.Database.ExecuteSqlCommand(
                @"
                UPDATE MessChangeRequest
                SET Status = 'Rejected'
                WHERE Id = @p0",

                id
            );

            TempData["Success"] =
                "Request Rejected Successfully!";

            return RedirectToAction(
                "Requests");
        }

        public ActionResult StudentHistory(string search, string type = "current")
        {
            ViewBag.Search = search;
            ViewBag.Type = type;

            if (string.IsNullOrWhiteSpace(search))
            {
                return View(new List<StudentHistoryVM>());
            }

            var allData = db1.messreports
                .Where(x =>
                    x.EnrollmentNo.Contains(search)
                    ||
                    x.Name.Contains(search))
                .OrderByDescending(x => x.MealDate)
                .ToList();

            if (!allData.Any())
            {
                ViewBag.Invalid =
                    "Invalid Enrollment Number or Student Name";

                return View(new List<StudentHistoryVM>());
            }

            var basicStudent = allData.First();


            bool isCurrentEvenSemester =
                DateTime.Now.Month <= 6;

            List<messreport> semData;

            if (type == "current")
            {
                semData = allData
                    .Where(x =>
                        isCurrentEvenSemester
                        ? x.MealDate.Month <= 6
                        : x.MealDate.Month >= 7)
                    .ToList();

                ViewBag.SemesterTitle =
                    "Current Semester";
            }
            else
            {
                semData = allData
                    .Where(x =>
                        isCurrentEvenSemester
                        ? x.MealDate.Month >= 7
                        : x.MealDate.Month <= 6)
                    .ToList();

                ViewBag.SemesterTitle =
                    "Previous Semester";
            }

            var requestData = db1.Database
                .SqlQuery<StudentHistoryVM>(
                    @"
                    SELECT TOP 1
                        EnrollmentNo,
                        Name,
                        NewMess,
                        Status,
                        ApprovedBy,
                        RequestDate,
                        ApprovedDate
                    FROM MessChangeRequest
                    WHERE EnrollmentNo
                            LIKE '%' + @p0 + '%'
                       OR Name
                            LIKE '%' + @p0 + '%'
                    ORDER BY Id DESC",
                    search)
                .FirstOrDefault();

            var result =
                new List<StudentHistoryVM>();

            if (!semData.Any())
            {
                result.Add(new StudentHistoryVM
                {
                    SemesterType =
                        ViewBag.SemesterTitle,

                    EnrollmentNo =
                        basicStudent.EnrollmentNo,

                    Name =
                        basicStudent.Name,

                    TotalDays = 0,
                    BreakfastCount = 0,
                    LunchCount = 0,
                    SnacksCount = 0,
                    DinnerCount = 0,

                    CurrentMess = null,

                    FromDate = null,
                    ToDate = null,

                    NewMess =
                        requestData?.NewMess,

                    ApprovedBy =
                        requestData?.ApprovedBy,

                    Status =
                        requestData?.Status,

                    RequestDate =
                        requestData?.RequestDate,

                    ApprovedDate =
                        requestData?.ApprovedDate
                });

                return View(result);
            }

            var student = semData.First();

            result.Add(new StudentHistoryVM
            {
                SemesterType =
                    ViewBag.SemesterTitle,

                EnrollmentNo =
                    student.EnrollmentNo,

                Name =
                    student.Name,

                TotalDays = semData
                    .Select(x => x.MealDate.Date)
                    .Distinct()
                    .Count(),

                BreakfastCount = semData
                    .Count(x => x.Breakfast == true),

                LunchCount = semData
                    .Count(x => x.Lunch == true),

                SnacksCount = semData
                    .Count(x => x.Snacks == true),

                DinnerCount = semData
                    .Count(x => x.Dinner == true),

                CurrentMess =
                    student.MessType,

                FromDate = semData
                    .Min(x => x.MealDate),

                ToDate = semData
                    .Max(x => x.MealDate),

                NewMess =
                    requestData?.NewMess,

                ApprovedBy =
                    requestData?.ApprovedBy,

                Status =
                    requestData?.Status,

                RequestDate =
                    requestData?.RequestDate,

                ApprovedDate =
                    requestData?.ApprovedDate
            });

            return View(result);
        }
        public ActionResult WardenDashboard()
        {
            string role = Session["Role"]?.ToString();

            if (role != "Female-Warden" && role != "Male-Warden")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
        public ActionResult HostelAdminDashboard()
        {
            return View();
        }

        public ActionResult Search(string university, string program, string branch, string semester)
        {
            string user = Session["User"]?.ToString();

            string details = $"University: {university}, Program: {program}, Branch: {branch}, Semester: {semester}";

            LogEvents.LogToFile(user, "Search Clicked", "FeeMgtDashboard/Search", details);
            return View();
        }

        public ActionResult PowerBIReport()
        {
            return View();
        }


    }
}