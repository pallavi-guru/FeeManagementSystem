using System.Web.Mvc;
using FeeManagementSystem.Controllers;
using FeeManagementSystem.Models;

public class BaseController : Controller
{
    protected override void OnActionExecuting(ActionExecutingContext filterContext)
    {
        var user = Session["User"];

        if (user != null)
        {
            string controller = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
            string action = filterContext.ActionDescriptor.ActionName;

            string page = controller + "/" + action;
            string details = "User navigated to " + page;
            LogEvents.LogToFile(user.ToString(), "Page Visited", page, details);
        }

        base.OnActionExecuting(filterContext);
    }


}