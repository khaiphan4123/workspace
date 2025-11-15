using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DH171095.Models;

namespace DH171095.Areas.Admin.Controllers
{
    public class AccountController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Vui lòng nhập đầy đủ thông tin.");
                return View();
            }

            var user = db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user == null)
            {
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                return View();
            }

            // Check if user is admin
            if (user.UserRole != "A" && user.UserRole != "Admin")
            {
                ModelState.AddModelError("", "Bạn không có quyền truy cập trang quản trị.");
                return View();
            }

            // Set admin session
            Session["AdminUsername"] = user.Username;
            Session["AdminFullName"] = user.Username; // You can add FullName field to User model if needed

            return RedirectToAction("Index", "Home", new { area = "Admin" });
        }

        [HttpGet]
        public ActionResult Logout()
        {
            Session["AdminUsername"] = null;
            Session["AdminFullName"] = null;
            Session.Abandon();
            return RedirectToAction("Login");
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

