using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DH171095.Models;
using DH171095.Models.ViewModal;
using System.Data.Entity;

namespace DH171095.Controllers
{
    public class CartController : BaseController
    {
        // GET: Cart
        private CartService GetCartService()
        {
            return new CartService(Session);
        }
        public ActionResult Index(/*int ?page*/)
        {
            var cart = GetCartService().GetCart();
            return View(cart);
        }
        public ActionResult AddToCart(int id, int quantity = 1)
        {
            var product = db.Products
                .Include(p => p.Category)
                .Include(p => p.ProDetails)
                .FirstOrDefault(p => p.ProductID == id);
            
            if(product != null)
            {
                // Check available stock
                var availableStock = product.ProDetails != null 
                    ? product.ProDetails.Sum(pd => pd.RemainQuantity) 
                    : 0;
                
                if (availableStock <= 0)
                {
                    TempData["ErrorMessage"] = "Sản phẩm này đã hết hàng.";
                    return RedirectToAction("Index", "Home");
                }
                
                if (quantity > availableStock)
                {
                    quantity = availableStock;
                    TempData["WarningMessage"] = $"Số lượng tồn chỉ còn {availableStock}. Đã thêm {quantity} sản phẩm vào giỏ hàng.";
                }
                
                var cartService = GetCartService();
                var cart = cartService.GetCart();
                var existingItem = cart.Items.FirstOrDefault(i => i.ProductID == id);
                
                if (existingItem != null)
                {
                    var newQuantity = existingItem.Quantity + quantity;
                    if (newQuantity > availableStock)
                    {
                        newQuantity = availableStock;
                    }
                    cart.UpdateQuantity(id, newQuantity);
                }
                else
                {
                    cart.AddItem(product.ProductID, product.ProductImage, 
                        product.ProductName, product.ProductPrice, quantity, product.Category.CategoryName);
                }
            }
            
            // Redirect to cart or product category based on source
            if (Request.UrlReferrer != null && Request.UrlReferrer.AbsolutePath.Contains("ProductDetails"))
            {
                return RedirectToAction("Index", "Cart");
            }
            return RedirectToAction("Index", "Cart");
        }
        public ActionResult RemoveFromCart(int id)
        {
            var cartService = GetCartService();
            cartService.GetCart().RemoveItem(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult ClearCart()
        {
            GetCartService().CleanCart();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult UpdateQuantity(int id, int quantity)
        {
            var cartService = GetCartService();
            var cart = cartService.GetCart();
            var item = cart.Items.FirstOrDefault(i => i.ProductID == id);
            
            if (item != null)
            {
                // Check available stock
                var product = db.Products
                    .Include(p => p.ProDetails)
                    .FirstOrDefault(p => p.ProductID == id);
                
                if (product != null)
                {
                    var availableStock = product.ProDetails != null 
                        ? product.ProDetails.Sum(pd => pd.RemainQuantity) 
                        : 0;
                    
                    if (quantity < 0)
                    {
                        quantity = 0;
                    }
                    else if (quantity > availableStock)
                    {
                        quantity = availableStock;
                    }
                }
                
                cart.UpdateQuantity(id, quantity);
            }
            
            return RedirectToAction("Index");
        }

        [ChildActionOnly]
        public ActionResult CartPartial()
        {
            var cart = GetCartService().GetCart();
            var cartItemCount = cart != null && cart.Items != null ? cart.Items.Sum(i => i.Quantity) : 0;
            ViewBag.CartItemCount = cartItemCount;
            return PartialView("_CartPartial", cart);
        }
    }
}

