using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace FeeManagementSystem.Models
{
    public class LogEvents
    {
        public static void LogToFile(string userId, string action, string page, string details = "")
        {
            try
            {
                string path = HttpContext.Current.Server.MapPath("~/App_Data/logs.txt");

                string ip = HttpContext.Current?.Request?.UserHostAddress;
                string browser = HttpContext.Current?.Request?.Browser?.Browser;
                string device = HttpContext.Current?.Request?.UserAgent;

                using (FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                using (StreamWriter swlog = new StreamWriter(fs))
                {
                    swlog.WriteLine(DateTime.Now.ToString());
                    swlog.WriteLine("UserId   : " + userId);
                    swlog.WriteLine("Action   : " + action);
                    swlog.WriteLine("Page     : " + page);
                    swlog.WriteLine("Details  : " + details);
                    swlog.WriteLine("IP       : " + ip);
                    swlog.WriteLine("Browser  : " + browser);
                    swlog.WriteLine("Device   : " + device);
                    swlog.WriteLine("--------------------------------------------------");
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(@"C:\Logs\ErrorLog.txt", ex.Message);
            }
        }

    }
}