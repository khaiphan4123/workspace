using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using DH171095.Models;

namespace DH171095.Areas.Admin.Controllers
{
    public class InventoryController : AdminBaseController
    {

        public ActionResult Index()
        {
            // Products with stock > 0
            var productsInStock = db.Products
                .Include(p => p.Category)
                .Include(p => p.ProDetails)
                .Where(p => p.ProDetails.Any(pd => pd.RemainQuantity > 0))
                .ToList();

            // Products with stock = 0
            var productsOutOfStock = db.Products
                .Include(p => p.Category)
                .Include(p => p.ProDetails)
                .Where(p => p.ProDetails.All(pd => pd.RemainQuantity == 0) || !p.ProDetails.Any())
                .ToList();

            ViewBag.ProductsInStock = productsInStock;
            ViewBag.ProductsOutOfStock = productsOutOfStock;

            return View();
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

