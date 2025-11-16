using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Fashion.Models;
using Microsoft.AspNet.Identity;

namespace Fashion.Controllers
{
    public class FashionestsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Fashionests
        public ActionResult Index()
        {
            var db = new ApplicationDbContext();
            var UserID = User.Identity.GetUserId();
            var account = db.Fashionests.Where(a => a.IDFashionest == UserID).SingleOrDefault();
            if (account == null)
            {
                account = new Fashionest();
            }
                return View(account);
        }

        // GET: Fashionests/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Fashionest fashionest = db.Fashionests.Find(id);
            if (fashionest == null)
            {
                return HttpNotFound();
            }
            return View(fashionest);
        }

        // GET: Fashionests/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Fashionests/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "id,WorkLocation,Blog,RegistrationDate,IDUser,firstName,lastName,gender,DOB,address,phoneNumber,NationalId,imagePath")] Fashionest fashionest)
        {
            if (ModelState.IsValid)
            {
                db.Fashionests.Add(fashionest);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(fashionest);
        }

        // GET: Fashionests/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Fashionest fashionest = db.Fashionests.Find(id);
            if (fashionest == null)
            {
                return HttpNotFound();
            }
            return View(fashionest);
        }

        // POST: Fashionests/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Fashionest fashionest, HttpPostedFileBase upload, string rbgender)
        {
            if (ModelState.IsValid)
            {
                fashionest.gender = rbgender;
                db.Entry(fashionest).State = EntityState.Modified;
                if (upload != null)
                {
                    string path = Path.Combine(Server.MapPath("~/Uploads/Accounts"), upload.FileName);
                    upload.SaveAs(path);
                    fashionest.imagePath = upload.FileName;
                }
                db.SaveChanges();
                var UserID = User.Identity.GetUserId();
                var user = db.Users.Where(a => a.Id == UserID).SingleOrDefault();
                user.UserName = fashionest.firstName + " " + fashionest.lastName;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(fashionest);
        }

        // GET: Fashionests/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Fashionest fashionest = db.Fashionests.Find(id);
            if (fashionest == null)
            {
                return HttpNotFound();
            }
            return View(fashionest);
        }

        // POST: Fashionests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Fashionest fashionest = db.Fashionests.Find(id);
            db.Fashionests.Remove(fashionest);
            db.SaveChanges();
            return RedirectToAction("Index");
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
