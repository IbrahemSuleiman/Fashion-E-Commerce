using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Fashion.Models;
using Microsoft.AspNet.Identity;
using System.IO;
using PagedList;

namespace Fashion.Controllers
{
    public class PostsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Posts
        public ActionResult MyPosts(int? Page_No)
        {
            var UserID = User.Identity.GetUserId();
            var myposts = db.Posts.Where(a => a.IDPost == UserID).ToList();
            myposts = myposts.OrderByDescending(stu => stu.date).ToList();
            int Size_Of_Page = 8;
            int No_Of_Page = (Page_No ?? 1);
            return View(myposts.ToPagedList(No_Of_Page, Size_Of_Page));
        }
        public ActionResult AllPosts(int? Page_No)
        {
            var posts = db.Posts.ToList();
            posts = posts.OrderByDescending(stu => stu.date).ToList();

            int Size_Of_Page = 8;
            int No_Of_Page = (Page_No ?? 1);
            return View(posts.ToPagedList(No_Of_Page, Size_Of_Page));
        }


        public ActionResult Index()
        {
            var UserID = User.Identity.GetUserId();
            var myposts = db.Posts.Where(a => a.IDPost == UserID).ToList();
            myposts = myposts.OrderByDescending(stu => stu.date).ToList();
            return View(myposts);
        }

        // GET: Posts/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Post post = db.Posts.Find(id);
            if (post == null)
            {
                return HttpNotFound();
            }
            return View(post);
        }

        // GET: Posts/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Posts/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Post post, HttpPostedFileBase upload, string rbgender)
        {
            if (ModelState.IsValid)
            {
                post.Category = rbgender;
                post.date = DateTime.Now;

                var UserID = User.Identity.GetUserId();
                var user = db.Users.Where(a => a.Id == UserID).SingleOrDefault();
                string role = user.UserRole;
                if (role == "Clothes company")
                {
                    var company = db.Companies.Where(a => a.CompanyID == UserID).SingleOrDefault();
                    post.Company = company;
                }
                if (role == "Fashion designer")
                {
                    var fasion = db.Fashionests.Where(a => a.IDFashionest == UserID).SingleOrDefault();
                    post.Fashionest = fasion;
                }
                if (role == "Tailor")
                {
                    var tailor = db.Tailors.Where(a => a.IDTailor == UserID).SingleOrDefault();
                    post.Tailor = tailor;
                }
                if (role == "Sales representative")
                {
                    var Salesman = db.Salesmen.Where(a => a.IDSalesman == UserID).SingleOrDefault();
                    post.Salesman = Salesman;
                }
                if (upload != null)
                {
                    string path = Path.Combine(Server.MapPath("~/Uploads/Posts"), upload.FileName);
                    upload.SaveAs(path);
                    post.imagePath = upload.FileName;
                }
                post.IDPost = UserID;
                post.Owner = User.Identity.GetUserName();
                post.Label = "New";

                db.Posts.Add(post);
                db.SaveChanges();
                return RedirectToAction("MyPosts");
            }

            return View(post);
        }

        // GET: Posts/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Post post = db.Posts.Find(id);
            if (post == null)
            {
                return HttpNotFound();
            }
            return View(post);
        }

        // POST: Posts/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Post post)
        {
            if (ModelState.IsValid)
            {
                db.Entry(post).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("MyPosts");
            }
            return View(post);
        }

        // GET: Posts/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Post post = db.Posts.Find(id);
            if (post == null)
            {
                return HttpNotFound();
            }
            return View(post);
        }

        // POST: Posts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Post post = db.Posts.Find(id);
            db.Posts.Remove(post);
            db.SaveChanges();
            return RedirectToAction("MyPosts");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
