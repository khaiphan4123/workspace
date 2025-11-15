using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DH171095.Models;
using DH171095.Models.ViewModal;
using System.Web.Security;
using System.Data.Entity;

namespace DH171095.Controllers
{
    public class AccountController : BaseController
    {
        // GET: Account
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterVM model)
        {
            if (ModelState.IsValid)
            {
                var existingUser = db.Users.SingleOrDefault(u => u.Username == model.UserName);
                if(existingUser != null)
                {
                    ModelState.AddModelError("UserName", "Tên đăng nhập này đã tồn tại!");
                    return View(model);
                }
                var user = new User
                {
                    Username = model.UserName,
                    Password = model.Password,
                    UserRole = "C"
                };
                db.Users.Add(user);
                var customer = new Customer
                {
                    CustomerName = model.CustomerName,
                    CustomerEmail = model.CustomerEmail,
                    CustomerPhone = model.CustomerPhone,
                    CustomerAddress = model.CustomerAddress,
                    Username = model.UserName
                };
                db.Customers.Add(customer);
                db.SaveChanges();
                return RedirectToAction("Login", "Account");
            }
            return View(model);
        }
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginVM model)
        {
            if (ModelState.IsValid)
            {
                var user = db.Users.SingleOrDefault(
                    u => u.Username == model.UserName
                    && u.Password == model.Password);
                if(user != null)
                {
                    // Check if user is admin - block admin from customer login
                    var userRole = user.UserRole?.Trim() ?? "";
                    if (userRole == "A" || userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        ModelState.AddModelError("", "Tài khoản quản trị không thể đăng nhập tại đây. Vui lòng sử dụng trang đăng nhập quản trị.");
                        return View(model);
                    }
                    
                    // Only allow customer role to login
                    if (userRole != "C" && !userRole.Equals("Customer", StringComparison.OrdinalIgnoreCase))
                    {
                        ModelState.AddModelError("", "Tài khoản này không có quyền truy cập.");
                        return View(model);
                    }
                    
                    Session["Username"] = user.Username;
                    FormsAuthentication.SetAuthCookie(user.Username, false);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                }
            }
            return View(model);
        }

        public ActionResult Logout()
        {
            Session["Username"] = null;
            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Home");
        }

        public new ActionResult Profile()
        {
            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login");
            }
            
            var customer = db.Customers.FirstOrDefault(c => c.Username == username);
            if (customer == null)
            {
                return HttpNotFound();
            }
            
            return View(customer);
        }

        public ActionResult OrderHistory()
        {
            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login");
            }
            
            var customer = db.Customers.FirstOrDefault(c => c.Username == username);
            if (customer == null)
            {
                return HttpNotFound();
            }
            
            var orders = db.Orders
                .Include(o => o.OrderDetails)
                .Where(o => o.CustomerID == customer.CustomerID)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
            
            return View(orders);
        }

        public ActionResult TransactionHistory()
        {
            // Alias for OrderHistory
            return OrderHistory();
        }

        public ActionResult OrderDetails(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }
            
            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login");
            }
            
            var customer = db.Customers.FirstOrDefault(c => c.Username == username);
            if (customer == null)
            {
                return HttpNotFound();
            }
            
            var order = db.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                .Include(o => o.OrderDetails.Select(od => od.ProDetail))
                .Include(o => o.OrderDetails.Select(od => od.ProDetail.Product))
                .FirstOrDefault(o => o.OrderID == id && o.CustomerID == customer.CustomerID);
            
            if (order == null)
            {
                return HttpNotFound();
            }
            
            return View(order);
        }
    }
}

