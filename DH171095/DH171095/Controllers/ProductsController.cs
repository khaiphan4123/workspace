using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DH171095.Models;
using System.Data.Entity;
using PagedList;

namespace DH171095.Controllers
{
    public class ProductsController : BaseController
    {
        public ActionResult ProductsByCategory(int categoryId, int? page, string sortOrder)
        {
            var products = db.Products
                .Include(p => p.Category)
                .Include(p => p.ProDetails)
                .Where(p => p.CategoryID == categoryId && p.ProDetails.Any(pd => pd.RemainQuantity > 0))
                .AsQueryable();

            var category = db.Categories.Find(categoryId);
            ViewBag.CategoryName = category?.CategoryName ?? "Danh mục";
            ViewBag.CategoryId = categoryId;

            // Sorting
            switch (sortOrder)
            {
                case "name_asc":
                    products = products.OrderBy(p => p.ProductName);
                    break;
                case "name_desc":
                    products = products.OrderByDescending(p => p.ProductName);
                    break;
                case "price_asc":
                    products = products.OrderBy(p => p.ProductPrice);
                    break;
                case "price_desc":
                    products = products.OrderByDescending(p => p.ProductPrice);
                    break;
                default:
                    products = products.OrderBy(p => p.ProductName);
                    break;
            }

            int pageNumber = page ?? 1;
            int pageSize = 6;
            var pagedProducts = products.ToPagedList(pageNumber, pageSize);

            ViewBag.SortOrder = sortOrder;
            return View(pagedProducts);
        }

        public ActionResult Details(int id)
        {
            // Redirect to Home/ProductDetails for consistent UI
            return RedirectToAction("ProductDetails", "Home", new { id = id });
        }

        public ActionResult Search(string searchString, int? page)
        {
            var products = db.Products
                .Include(p => p.Category)
                .Include(p => p.ProDetails)
                .Where(p => p.ProDetails.Any(pd => pd.RemainQuantity > 0))
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(p =>
                    p.ProductName.Contains(searchString) ||
                    p.ProductDescription.Contains(searchString) ||
                    p.Category.CategoryName.Contains(searchString)
                );
            }

            // OrderBy is required before ToPagedList in LINQ to Entities
            products = products.OrderBy(p => p.ProductName);

            int pageNumber = page ?? 1;
            int pageSize = 6;
            var pagedProducts = products.ToPagedList(pageNumber, pageSize);

            ViewBag.SearchString = searchString;
            return View("SearchResult", pagedProducts);
        }
    }
}

