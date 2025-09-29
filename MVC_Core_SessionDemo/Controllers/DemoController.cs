using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Eventing.Reader;


namespace MVC_Core_SessionDemo.Controllers
{
    public class DemoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult SetSession()
        {
            HttpContext.Session.SetString("UserName", "Prakash");
            HttpContext.Session.SetInt32("UserId", 101);
            return Content("Session values set!");
        }

        public IActionResult GetSession()
        {
            var userName = HttpContext.Session.GetString("UserName");
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userName != null && userId != 0)
            {
                return Content($"User: {userName}, ID: {userId}");
            }
            else
                return Content("Session values are not available..!!!");
        }

        public IActionResult ClearSession()
        {
            HttpContext.Session.Clear();
            return Content("Session cleared!");
        }
    }
}
