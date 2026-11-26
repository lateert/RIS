using System.Web.Mvc;

namespace AttendanceMvc.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Lab 9: ASP.NET MVC and Entity Framework Code First.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Student attendance accounting.";
            return View();
        }
    }
}
