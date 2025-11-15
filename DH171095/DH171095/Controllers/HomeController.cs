using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DH171095.Models;
using DH171095.Models.ViewModal;
using System.Net;
using System.Data.Entity;
using PagedList;

namespace DH171095.Controllers
{
    public class HomeController : BaseController
    {

        public ActionResult Index(string searchTerm, int? page)
        {
            var model = new HomeProductVM();
            // Only show products with available stock (RemainQuantity > 0)
            var products = db.Products
                .Where(p => p.ProDetails.Any(pd => pd.RemainQuantity > 0))
                .AsQueryable();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                model.SearchTerm = searchTerm;
                products = products.Where(product =>
                                   product.ProductName.Contains(searchTerm) ||
                                   product.ProductDescription.Contains(searchTerm) ||
                                   product.Category.CategoryName.Contains(searchTerm)
                );
            }

            model.FeaturedProducts = products
                .Include(p => p.Category)
                .Include(p => p.ProDetails)
                .OrderByDescending(p => p.ProDetails.Select(pd => pd.OrderDetails.Count).DefaultIfEmpty(0).Sum())
                .Take(10)
                .ToList();
            
            // New products - only show 6 products (1 row)
            model.NewProducts = products
                .Include(p => p.Category)
                .Include(p => p.ProDetails)
                .OrderByDescending(p => p.ProductID) // Order by newest first
                .Take(6)
                .ToList();
            return View(model);
        }

        public ActionResult ProductDetails(int ?id, int? quantity, int? page)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product pro = db.Products
                .Include(p => p.Category)
                .Include(p => p.ProDetails)
                .FirstOrDefault(p => p.ProductID == id);
            if (pro == null)
            {
                return HttpNotFound();
            }
            var products = db.Products
                .Include(p => p.Category)
                .Include(p => p.ProDetails)
                .Where(p => p.CategoryID == pro.CategoryID && p.ProductID != pro.ProductID && p.ProDetails.Any(pd => pd.RemainQuantity > 0))
                .AsQueryable();

            ProductDetailsVM model = new ProductDetailsVM();

            int pageNumber = page ?? 1;
            int pageSize = model.PageSize;

            model.product = pro;
            model.RelatedProducts = products.OrderBy(p => p.ProductID).Take(8).ToPagedList(pageNumber, pageSize);
            model.TopProducts = products
                .OrderByDescending(p => p.ProDetails.Select(pd => pd.OrderDetails.Count).DefaultIfEmpty(0).Sum())
                .Take(8)
                .ToPagedList(pageNumber, pageSize);

            if (quantity.HasValue)
            {
                model.quantity = quantity.Value;
            }
            else
            {
                model.quantity = 1;
            }
            
            // Calculate estimated value
            model.estimatedValue = pro.ProductPrice * model.quantity;
            
            return View(model);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        [Obsolete("Use ProductsController.ProductsByCategory instead")]
        public ActionResult ProductCategory(int? categoryId, string searchTerm, decimal? minPrice, decimal? maxPrice, string sortOrder, int? page)
        {
            var products = db.Products
                .Include(p => p.Category)
                .Include(p => p.ProDetails)
                .Where(p => p.ProDetails.Any(pd => pd.RemainQuantity > 0))
                .AsQueryable();

            if (categoryId.HasValue)
            {
                return RedirectToAction("ProductsByCategory", "Products", new { categoryId = categoryId.Value, sortOrder = sortOrder, page = page });
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                products = products.Where(p =>
                    p.ProductName.Contains(searchTerm) ||
                    p.ProductDescription.Contains(searchTerm) ||
                    p.Category.CategoryName.Contains(searchTerm)
                );
            }

            if (minPrice.HasValue)
            {
                products = products.Where(p => p.ProductPrice >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                products = products.Where(p => p.ProductPrice <= maxPrice.Value);
            }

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

            ViewBag.CategoryId = categoryId;
            ViewBag.SearchTerm = searchTerm;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.SortOrder = sortOrder;

            return View(pagedProducts);
        }
    }
}