using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DH171095.Models;
using DH171095.Models.ViewModal;
using PagedList;

namespace DH171095.Areas.Admin.Controllers
{
    public class ProductsController : AdminBaseController
    {

        public ActionResult Index(string searchTerm, decimal? minPrice, decimal? maxPrice, string sortOrder, int? page)
        {
            var model = new ProductSearchVM();
            var products = db.Products
                .Include(p => p.Category)
                .Include(p => p.ProDetails)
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
            if (minPrice.HasValue)
            {
                model.MinPrice = minPrice.Value;
                products = products.Where(product => product.ProductPrice >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                model.MaxPrice = maxPrice.Value;
                products = products.Where(product => product.ProductPrice >= maxPrice.Value);
            }

            switch (sortOrder)
            {
                case "name_asc":
                    products = products.OrderBy(product => product.ProductName);
                    break;
                case "name_desc":
                    products = products.OrderByDescending(product => product.ProductName);
                    break;
                case "price_asc":
                    products = products.OrderBy(product => product.ProductPrice);
                    break;
                case "price_desc":
                    products = products.OrderByDescending(product => product.ProductPrice);
                    break;
                default:
                    products = products.OrderBy(product => product.ProductName);
                    break;
            }
            int pageNumber = page ?? 1;
            int pageSize = 6;
            model.Products = products.ToPagedList(pageNumber, pageSize);
            return View(model);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products
                .Include(p => p.Category)
                .Include(p => p.ProDetails)
                .FirstOrDefault(p => p.ProductID == id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        public ActionResult Create()
        {
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ProductID,CategoryID,ProductName,ProductDescription,ProductImage")] Product product, HttpPostedFileBase imageFile, string ProductPrice)
        {
            // Parse ProductPrice from string (handle Vietnamese format)
            if (!string.IsNullOrEmpty(ProductPrice))
            {
                // Remove dots and commas, then parse
                string cleanPrice = ProductPrice.Replace(".", "").Replace(",", "").Trim();
                if (decimal.TryParse(cleanPrice, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal price))
                {
                    if (price > 0)
                    {
                        product.ProductPrice = price;
                    }
                    else
                    {
                        ModelState.AddModelError("ProductPrice", "Giá sản phẩm phải lớn hơn 0");
                    }
                }
                else
                {
                    ModelState.AddModelError("ProductPrice", "Giá sản phẩm phải là số hợp lệ");
                }
            }
            else
            {
                ModelState.AddModelError("ProductPrice", "Vui lòng nhập giá sản phẩm");
            }
            
            if (ModelState.IsValid)
            {
                // Handle image upload
                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    // Validate file type
                    var allowedExtensions = new[] { ".webp", ".jpg", ".jpeg", ".png", ".gif" };
                    var fileExtension = System.IO.Path.GetExtension(imageFile.FileName).ToLower();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        ModelState.AddModelError("imageFile", "Chỉ chấp nhận file ảnh (.webp, .jpg, .jpeg, .png, .gif)");
                        ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
                        return View(product);
                    }

                    // Generate unique filename to avoid conflicts
                    string fileName = Guid.NewGuid().ToString() + fileExtension;
                    string path = System.IO.Path.Combine(Server.MapPath("~/Content/Images/"), fileName);
                    
                    // Ensure directory exists
                    if (!System.IO.Directory.Exists(Server.MapPath("~/Content/Images/")))
                    {
                        System.IO.Directory.CreateDirectory(Server.MapPath("~/Content/Images/"));
                    }
                    
                    imageFile.SaveAs(path);
                    product.ProductImage = "~/Content/Images/" + fileName;
                }
                
                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ProductID,CategoryID,ProductName,ProductDescription,ProductImage")] Product product, HttpPostedFileBase imageFile, string ProductPrice)
        {
            // Parse ProductPrice from string (handle Vietnamese format)
            decimal? parsedPrice = null;
            if (!string.IsNullOrEmpty(ProductPrice))
            {
                // Remove dots and commas, then parse
                string cleanPrice = ProductPrice.Replace(".", "").Replace(",", "").Trim();
                if (decimal.TryParse(cleanPrice, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal price))
                {
                    if (price > 0)
                    {
                        parsedPrice = price;
                    }
                    else
                    {
                        ModelState.AddModelError("ProductPrice", "Giá sản phẩm phải lớn hơn 0");
                    }
                }
                else
                {
                    ModelState.AddModelError("ProductPrice", "Giá sản phẩm phải là số hợp lệ");
                }
            }
            // If ProductPrice is empty, keep existing price (don't validate)
            
            if (ModelState.IsValid)
            {
                // Load existing product from database
                var existingProduct = db.Products.Find(product.ProductID);
                if (existingProduct == null)
                {
                    return HttpNotFound();
                }

                // Update properties
                existingProduct.CategoryID = product.CategoryID;
                existingProduct.ProductName = product.ProductName;
                existingProduct.ProductDescription = product.ProductDescription;
                // Only update price if a new value was provided
                if (parsedPrice.HasValue)
                {
                    existingProduct.ProductPrice = parsedPrice.Value;
                }

                // Handle image upload - only update if new file is uploaded
                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    // Validate file type
                    var allowedExtensions = new[] { ".webp", ".jpg", ".jpeg", ".png", ".gif" };
                    var fileExtension = System.IO.Path.GetExtension(imageFile.FileName).ToLower();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        ModelState.AddModelError("imageFile", "Chỉ chấp nhận file ảnh (.webp, .jpg, .jpeg, .png, .gif)");
                        ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
                        return View(product);
                    }

                    // Generate unique filename to avoid conflicts
                    string fileName = Guid.NewGuid().ToString() + fileExtension;
                    string path = System.IO.Path.Combine(Server.MapPath("~/Content/Images/"), fileName);
                    
                    // Ensure directory exists
                    if (!System.IO.Directory.Exists(Server.MapPath("~/Content/Images/")))
                    {
                        System.IO.Directory.CreateDirectory(Server.MapPath("~/Content/Images/"));
                    }
                    
                    imageFile.SaveAs(path);
                    existingProduct.ProductImage = "~/Content/Images/" + fileName;
                }
                // If no new image uploaded, keep the existing ProductImage (don't change it)
                
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Product product = db.Products
                .Include(p => p.ProDetails)
                .Include(p => p.ProDetails.Select(pd => pd.OrderDetails))
                .FirstOrDefault(p => p.ProductID == id);
            
            if (product == null)
            {
                return HttpNotFound();
            }
            
            // Check if product has related order details
            bool hasOrderDetails = product.ProDetails != null && 
                product.ProDetails.Any(pd => pd.OrderDetails != null && pd.OrderDetails.Any());
            
            if (hasOrderDetails)
            {
                return Content("Không thể xóa sản phẩm này vì đã có đơn hàng liên quan. Vui lòng kiểm tra lại.");
            }
            
            db.Products.Remove(product);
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

