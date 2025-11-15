using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DH171095.Models;
using System.Data.Entity;

namespace DH171095.Areas.Admin.Controllers
{
    public class CustomersController : AdminBaseController
    {

        // GET: Admin/Customers - Read only list
        public ActionResult Index()
        {
            var customers = db.Customers.Include(c => c.User).ToList();
            return View(customers);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers
                .Include(c => c.Orders)
                .Include(c => c.Orders.Select(o => o.OrderDetails))
                .FirstOrDefault(c => c.CustomerID == id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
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

