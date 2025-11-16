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
    public class TailorsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Tailors
        public ActionResult Index()
        {
            var db = new ApplicationDbContext();
            var UserID = User.Identity.GetUserId();
            var account = db.Tailors.Where(a => a.IDTailor == UserID).SingleOrDefault();
            if (account == null) { account = new Tailor(); }
            return View(account);
        }

        // GET: Tailors/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Tailor tailor = db.Tailors.Find(id);
            if (tailor == null)
            {
                return HttpNotFound();
            }
            return View(tailor);
        }

        // GET: Tailors/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Tailors/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "id,WorkLocation,Blog,firstName,lastName,gender,DOB,address,phoneNumber,NationalId,imagePath")] Tailor tailor)
        {
            if (ModelState.IsValid)
            {
                db.Tailors.Add(tailor);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(tailor);
        }

        // GET: Tailors/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Tailor tailor = db.Tailors.Find(id);
            if (tailor == null)
            {
                return HttpNotFound();
            }
            return View(tailor);
        }

        // POST: Tailors/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Tailor tailor, HttpPostedFileBase upload, string rbgender)
        {
            if (ModelState.IsValid)
            {
                tailor.gender = rbgender;
                db.Entry(tailor).State = EntityState.Modified;
                if (upload != null)
                {
                    string path = Path.Combine(Server.MapPath("~/Uploads/Accounts"), upload.FileName);
                    upload.SaveAs(path);
                    tailor.imagePath = upload.FileName;
                }
                db.SaveChanges();
                var UserID = User.Identity.GetUserId();
                var user = db.Users.Where(a => a.Id == UserID).SingleOrDefault();
                user.UserName = tailor.firstName + " " + tailor.lastName;
                db.SaveChanges();
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(tailor);
        }

        // GET: Tailors/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Tailor tailor = db.Tailors.Find(id);
            if (tailor == null)
            {
                return HttpNotFound();
            }
            return View(tailor);
        }

        // POST: Tailors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Tailor tailor = db.Tailors.Find(id);
            db.Tailors.Remove(tailor);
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
