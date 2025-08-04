using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Web.Mvc;
using Calendaroute_Net.Models;


namespace Calendaroute_Net.Controllers
{

    public class UserController : Controller
    {
        private readonly AppDbContext _context = new AppDbContext();

        [HttpGet]
        public ActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Signup(User user)
        {
            if (ModelState.IsValid)
            {
                var existingUser = _context.Users.FirstOrDefault(u => u.Email == user.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("", "Bu e-posta zaten kayıtlı.");
                    return View(user);
                }

                _context.Users.Add(user);
                _context.SaveChanges();

                return RedirectToAction("Login");
            }


            return View(user);
        }

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(User user)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.Email == user.Email && u.Password == user.Password);

            if (existingUser != null)
            {
                // Giriş başarılı
                Session["UserId"] = existingUser.Id;
                Session["Username"] = existingUser.Username;
                return RedirectToAction("Index", "Main"); // Ana sayfaya yönlendir
            }
            else
            {
                ViewBag.Error = "Geçersiz e-posta veya şifre.";
                return View(user);
            }
        }

        public ActionResult Logout()
        {
            Session.Clear(); // tüm session verilerini siler
            return RedirectToAction("Login", "User");
        }

        public ActionResult Account()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "User");
            }

            int userId = (int)Session["UserId"];
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);

            return View(user);

        }


    }

}