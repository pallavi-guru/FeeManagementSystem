using FeeManagementSystem.Controllers;
using FeeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Security.AccessControl;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace FeeManagementSystem.Controllers
{
    public class AccountController : BaseController
    {
        FeeManagementEntities1 db = new FeeManagementEntities1();
        private FeeManagementEntities1 _context = new FeeManagementEntities1();

        //AuditLogs audit = new AuditLogs();


        [HttpGet]

        public async Task<ActionResult> Login()
        {
            LogEvents.LogToFile("System", "Login Page Opened", "Account/Login", "User opened login page");
            return View();
        }

        [HttpPost]
        public ActionResult Login(string Username, string Password)
        {

            var user = db.TblLogins.FirstOrDefault(x =>
             (x.EmployeeId == Username || x.Email == Username || x.Role == Username)
             && x.Password == Password);

            if (user != null)
            {
                Session["University"] = user.University;
                Session["User"] = user.EmployeeId;
                Session["Role"] = user.Role;

                LogEvents.LogToFile(user.EmployeeId.ToString(), "User Logged In", "Account/Login", "User opened login page");

                return RedirectToAction("DashboardRedirect");
            }
            else
            {
                LogEvents.LogToFile(
                    "UnknownUser",
                    "Login Failed",
                    "Account/Login",
                    $"Attempted Username={Username}"
                );
            }

            ViewBag.Error = "Incorrect Username or Password";
            return View();
        }

        public ActionResult DashboardRedirect()
        {
            string role = Session["Role"]?.ToString();

            switch (role)
            {
                case "Admin":
                    return RedirectToAction("MainDashboard", "FeeMgtDashboard");

                case "Admin-Fee":
                    return RedirectToAction("FeeDetailsReport", "FeeMgtDashboard");

                case "Counsellor":
                    return RedirectToAction("StudentInfo", "FeeMgtDashboard");

                case "Female-Warden":
                case "Male-Warden":
                    return RedirectToAction("HostelFee", "FeeMgtDashboard");

                case "Hostel-Admin":
                    return RedirectToAction("HostelAdminDashboard", "FeeMgtDashboard");

                case "Mess-Incharge":
                    return RedirectToAction("MessFee", "FeeMgtDashboard");

                case "Transport-Fee":
                    return RedirectToAction("TransportFee", "FeeMgtDashboard");

                default:
                    return RedirectToAction("Login");
            }
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ForgotPassword(string email)
        {
            var user = db.TblLogins.FirstOrDefault(x => x.Email == email);

            if (user == null)
            {
                ViewBag.Error = "Email not found";
                return View();
            }


            Random rnd = new Random();
            int otp = rnd.Next(100000, 999999);

            Session["OTP"] = otp;
            Session["ResetEmail"] = email;


            SendOtpEmail(email, otp);

            return RedirectToAction("VerifyOtp");
        }

        public void SendOtpEmail(string toEmail, int otp)
        {
            var fromEmail = "yyguru.15@gmail.com";
            var password = "pwam tqgm aamt salq";

            var message = new System.Net.Mail.MailMessage();
            message.To.Add(toEmail);
            message.Subject = "Password Reset OTP";
            message.Body = "Your OTP is: " + otp;
            message.From = new System.Net.Mail.MailAddress(fromEmail);

            var smtp = new System.Net.Mail.SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new System.Net.NetworkCredential(fromEmail, password);
            smtp.EnableSsl = true;

            smtp.Send(message);
        }

        [HttpGet]
        public ActionResult VerifyOtp()
        {
            return View();
        }

        [HttpPost]
        public ActionResult VerifyOtp(int otp)
        {
            if (Session["OTP"] != null && (int)Session["OTP"] == otp)
            {
                return RedirectToAction("ResetPassword");
            }

            ViewBag.Error = "Invalid OTP";
            return View();
        }

        [HttpGet]
        public ActionResult ResetPassword()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ResetPassword(string newPassword)
        {
            if (Session["ResetEmail"] == null)
            {
                return RedirectToAction("Login");
            }

            string email = Session["ResetEmail"].ToString();

            var user = db.TblLogins.FirstOrDefault(x => x.Email == email);

            user.Password = newPassword;
            db.SaveChanges();

            return RedirectToAction("Login");
        }

        public ActionResult StudentDetail(string searchValue)
        {
            if (Session["University"] == null)
                return RedirectToAction("Login");

            if (string.IsNullOrEmpty(searchValue))
                return RedirectToAction("GetDetails");

            string adminUniversity = Session["University"].ToString();

            var student = db.StudentTbls
                .FirstOrDefault(x => x.EnrollmentNo == searchValue || x.AppNo == searchValue);

            if (student == null)
            {
                ViewBag.Error = "Student not found";
                return View();
            }

            if (student.University != adminUniversity)
            {
                ViewBag.Error = "Access denied";
                return View("GetDetails");
            }

            ViewBag.Studentdetails = student;

            string enrollmentNo = student.EnrollmentNo;
            string appno = student.AppNo;
            var fees = db.TblFeeDetails
                .Where(x => x.EnrollmentNo == enrollmentNo && x.TransactionStatus == "Success")
                .OrderBy(x => x.TransactionDate)
                .ToList();

            ViewBag.Semester1 = fees.Where(x => x.Semester == "Semester-I").ToList();
            ViewBag.Semester2 = fees.Where(x => x.Semester == "Semester-II").ToList();
            ViewBag.Semester3 = fees.Where(x => x.Semester == "Semester-III").ToList();
            ViewBag.sem1scholarship = db.tblStudentSemesterFeeMasters.Where(x => x.Enroll == enrollmentNo || x.AppNo == appno && x.Semester == "Semester-I").Select(x => x.ScholarshipAmount).FirstOrDefault();
            ViewBag.Scholership1reason = db.tblStudentSemesterFeeMasters.Where(x => x.Enroll == enrollmentNo || x.AppNo == appno && x.Semester == "Semester-I").Select(x => x.ScholarshipReason).FirstOrDefault();

            ViewBag.sem2scholarship = db.tblStudentSemesterFeeMasters.Where(x => x.Enroll == enrollmentNo || x.AppNo == appno && x.Semester == "Semester-II").Select(x => x.ScholarshipAmount).FirstOrDefault();
            ViewBag.Scholership2reason = db.tblStudentSemesterFeeMasters.Where(x => x.Enroll == enrollmentNo || x.AppNo == appno && x.Semester == "Semester-II").Select(x => x.ScholarshipReason).FirstOrDefault();

            ViewBag.sem3scholarship = db.tblStudentSemesterFeeMasters.Where(x => x.Enroll == enrollmentNo || x.AppNo == appno && x.Semester == "Semester-III").Select(x => x.ScholarshipAmount).FirstOrDefault();
            ViewBag.Scholership3reason = db.tblStudentSemesterFeeMasters.Where(x => x.Enroll == enrollmentNo || x.AppNo == appno && x.Semester == "Semester-III").Select(x => x.ScholarshipReason).FirstOrDefault();

            ViewBag.Semester1Total = ((List<TblFeeDetail>)ViewBag.Semester1).Sum(x => (decimal?)x.Amount) ?? 0;
            ViewBag.Semester2Total = ((List<TblFeeDetail>)ViewBag.Semester2).Sum(x => (decimal?)x.Amount) ?? 0;
            ViewBag.Semester3Total = ((List<TblFeeDetail>)ViewBag.Semester3).Sum(x => (decimal?)x.Amount) ?? 0;

            return View();
        }

        public ActionResult SI(string searchValue)
        {
            if (Session["University"] == null)
                return RedirectToAction("Login");

            if (string.IsNullOrEmpty(searchValue))
                return RedirectToAction("GetDetails");

            string adminUniversity = Session["University"].ToString();

            var student = db.StudentTbls
                .FirstOrDefault(x => x.EnrollmentNo == searchValue || x.AppNo == searchValue);

            if (student == null)
            {
                ViewBag.Error = "Student not found";
                return View();
            }

            if (student.University != adminUniversity)
            {
                ViewBag.Error = "Access denied";
                return View("GetDetails");
            }

            ViewBag.Studentdetails = student;

            string enrollmentNo = student.EnrollmentNo;
            string appno = student.AppNo;
            var fees = db.TblFeeDetails
                .Where(x => x.EnrollmentNo == enrollmentNo && x.TransactionStatus == "Success")
                .OrderBy(x => x.TransactionDate)
                .ToList();
            return View();
        }

        public ActionResult FeeReceipt(string enrolNo, DateTime? transactionDate)
        {
            var data = db.TblFeeDetails
                .Where(x => x.EnrollmentNo == enrolNo);


            if (transactionDate.HasValue)
            {
                DateTime dt = transactionDate.Value.Date;

                data = data.Where(x =>
                    x.TransactionDate.HasValue &&
                    x.TransactionDate.Value.Year == dt.Year &&
                    x.TransactionDate.Value.Month == dt.Month &&
                    x.TransactionDate.Value.Day == dt.Day);
            }

            var student = data
                .OrderBy(x => x.TransactionDate)
                .ToList();

            if (student == null || !student.Any())
            {
                return HttpNotFound();
            }

            decimal total = student.Sum(x => x.Amount);

            long totalAmount = (long)Math.Round(total);

            ViewBag.AmountInWords = NumberToWords(totalAmount);


            return View(student);
        }

        public static string NumberToWords(long number)
        {

            if (number == 0)
                return "Zero";

            string[] unitsMap =
            { "Zero","One","Two","Three","Four","Five","Six","Seven","Eight","Nine","Ten",
              "Eleven","Twelve","Thirteen","Fourteen","Fifteen","Sixteen","Seventeen",
              "Eighteen","Nineteen" };

            string[] tensMap =
            { "Zero","Ten","Twenty","Thirty","Forty","Fifty","Sixty","Seventy","Eighty","Ninety" };

            if (number < 20)
                return unitsMap[number];

            if (number < 100)
                return tensMap[number / 10] + (number % 10 > 0 ? " " + unitsMap[number % 10] : "");

            if (number < 1000)
                return unitsMap[number / 100] + " Hundred" + (number % 100 > 0 ? " " + NumberToWords(number % 100) : "");

            if (number < 100000)
                return NumberToWords(number / 1000) + " Thousand" + (number % 1000 > 0 ? " " + NumberToWords(number % 1000) : "");

            if (number < 10000000)
                return NumberToWords(number / 100000) + " Lakh" + (number % 100000 > 0 ? " " + NumberToWords(number % 100000) : "");

            return NumberToWords(number / 10000000) + " Crore" + (number % 10000000 > 0 ? " " + NumberToWords(number % 10000000) : "");
        }


    }
}