using Fashion.Models;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Fashion.Controllers
{
    public class ShopController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        // GET: Shop
        public ActionResult Index(int? Page_No)
        {
            var posts = db.Posts.ToList();
            posts = posts.OrderByDescending(stu => stu.date).ToList();
            int Size_Of_Page = 8;
            int No_Of_Page = (Page_No ?? 1);
            return View(posts.ToPagedList(No_Of_Page, Size_Of_Page));
        }

        public ActionResult FemaleShop(int? Page_No)
        {
            var posts = db.Posts.Where(a => a.Category == "Female").ToList();
            posts = posts.OrderByDescending(stu => stu.date).ToList();
            int Size_Of_Page = 8;
            int No_Of_Page = (Page_No ?? 1);
            return View(posts.ToPagedList(No_Of_Page, Size_Of_Page));
        }

        public ActionResult MaleShop(int? Page_No)
        {
            var posts = db.Posts.Where(a => a.Category == "Male").ToList();
            posts = posts.OrderByDescending(stu => stu.date).ToList();
            int Size_Of_Page = 8;
            int No_Of_Page = (Page_No ?? 1);
            return View(posts.ToPagedList(No_Of_Page, Size_Of_Page));
        }

        public ActionResult KidsShop(int? Page_No)
        {
            var posts = db.Posts.Where(a => a.Category == "Kids").ToList();
            posts = posts.OrderByDescending(stu => stu.date).ToList();
            int Size_Of_Page = 8;
            int No_Of_Page = (Page_No ?? 1);
            return View(posts.ToPagedList(No_Of_Page, Size_Of_Page));
        }

        public ActionResult BabiesShop(int? Page_No)
        {
            var posts = db.Posts.Where(a => a.Category == "Babies").ToList();
            posts = posts.OrderByDescending(stu => stu.date).ToList();
            int Size_Of_Page = 8;
            int No_Of_Page = (Page_No ?? 1);
            return View(posts.ToPagedList(No_Of_Page, Size_Of_Page));
        }
    }
}
