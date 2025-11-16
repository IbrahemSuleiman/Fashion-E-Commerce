using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Fashion.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
        
        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contacts()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult FemaleShop()
        {            
            return View();
        }
        public ActionResult MaleShop()
        {
            return View();
        }
        public ActionResult KidsShop()
        {
            return View();
        }
        public ActionResult BabiesShop()
        {
            return View();
        }
    }
}