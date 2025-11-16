using Fashion.Models;
using Microsoft.AspNet.Identity;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Fashion.Controllers
{
    public class SearchsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        // GET: Searchs
        public ActionResult index(string id, int? Page_No)
        {
            var posts = db.Posts.Where(a => a.Category.Contains(id) || a.Notes.Contains(id) || a.Title.Contains(id)).ToList();
            posts = posts.OrderByDescending(stu => stu.date).ToList();
            int Size_Of_Page = 8;
            int No_Of_Page = (Page_No ?? 1);
            return View(posts.ToPagedList(No_Of_Page, Size_Of_Page));
        }
     }
}
