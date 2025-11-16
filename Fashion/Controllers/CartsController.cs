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

namespace Fashion.Controllers
{
    public class CartsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Carts
        public ActionResult Index(int? flag)
        {
            if (flag == 1)
            {
                ViewBag.message = "Purchase failed, no enough cash in your payment card";
            }

            var UserID = User.Identity.GetUserId();
            var cart = db.Carts.Where(a => a.IDCart == UserID).ToList();
            return View(cart);
        }

        public ActionResult Add_To_Cart(int postid)
        {
            var UserID = User.Identity.GetUserId();
            var post = db.Posts.Where(a => a.id == postid).SingleOrDefault();

            var cart = db.Carts.Where(a => a.IDCart == UserID).SingleOrDefault();
            cart.CartPosts.Add(post);           
            db.SaveChanges();
            return RedirectToAction("AllPosts", "Posts");
        }
        public ActionResult Remove_From_Cart(int postid)
        {
            var UserID = User.Identity.GetUserId();
            var cart = db.Carts.Where(a => a.IDCart == UserID).SingleOrDefault();
            var post = db.Posts.Where(a => a.id == postid).SingleOrDefault();
            cart.CartPosts.Remove(post);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Purchase(string cartid)
        {
            var cart = db.Carts.Where(a => a.IDCart == cartid).SingleOrDefault();
            int totalPrice = 0;
            foreach (var item in cart.CartPosts)
            {
                totalPrice = totalPrice + item.Price;
            }
            var UserID = User.Identity.GetUserId();
            var user = db.Users.Where(a => a.Id == UserID).SingleOrDefault();

            var paymentcard = db.PaymentCards.Where(a => a.IDPaymentCard == UserID).SingleOrDefault();
 
            if (paymentcard.Balance < totalPrice)
            {
                return RedirectToAction("Index", new { flag = 1 });
            }
            else
            {
                paymentcard.Balance = paymentcard.Balance - totalPrice;
                db.SaveChanges();
                
                foreach (var item in cart.CartPosts)
                {
                    MailBox mail = new MailBox();
                    mail.SenderID = UserID;
                    mail.Sender = user.UserName;
                    mail.CarbonCopy = "Admin";
                    mail.DestinationID = item.IDPost;
                    mail.SendTo = item.Owner;
                    mail.Subject = "Pruchase " + item.Title;
                    mail.TimeStamp = DateTime.Now.ToString();
                    mail.Message = "Hello " + item.Owner + ", I would like to buy " + item.Title;
                    db.MailBoxes.Add(mail);
                    db.SaveChanges();
                    item.Label = "Best";
                }
                cart.CartPosts.Clear();
                db.SaveChanges();
                return RedirectToAction("Index", "Home");
            }           
        }
 
        // GET: Carts/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Cart cart = db.Carts.Find(id);
            if (cart == null)
            {
                return HttpNotFound();
            }
            return View(cart);
        }

        // GET: Carts/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Carts/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "id,IDCart")] Cart cart)
        {
            if (ModelState.IsValid)
            {
                db.Carts.Add(cart);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(cart);
        }

        // GET: Carts/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Cart cart = db.Carts.Find(id);
            if (cart == null)
            {
                return HttpNotFound();
            }
            return View(cart);
        }

        // POST: Carts/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "id,IDCart")] Cart cart)
        {
            if (ModelState.IsValid)
            {
                db.Entry(cart).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(cart);
        }

        // GET: Carts/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Cart cart = db.Carts.Find(id);
            if (cart == null)
            {
                return HttpNotFound();
            }
            return View(cart);
        }

        // POST: Carts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Cart cart = db.Carts.Find(id);
            db.Carts.Remove(cart);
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
