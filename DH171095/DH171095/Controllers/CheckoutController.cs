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
    public class CheckoutController : BaseController
    {
        private CartService GetCartService()
        {
            return new CartService(Session);
        }

        [HttpGet]
        public ActionResult Index()
        {
            var cart = GetCartService().GetCart();
            if (cart == null || !cart.Items.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            var model = new CheckoutVM();
            var username = Session["Username"] as string;
            if (!string.IsNullOrEmpty(username))
            {
                var customer = db.Customers.FirstOrDefault(c => c.Username == username);
                if (customer != null)
                {
                    // Pre-fill customer information
                    ViewBag.CustomerName = customer.CustomerName;
                    ViewBag.CustomerEmail = customer.CustomerEmail;
                    ViewBag.CustomerPhone = customer.CustomerPhone;
                    ViewBag.CustomerAddress = customer.CustomerAddress;
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ProcessCheckout(CheckoutVM model)
        {
            var cart = GetCartService().GetCart();
            if (cart == null || !cart.Items.Any())
            {
                ModelState.AddModelError("", "Giỏ hàng trống.");
                return View("Index", model);
            }

            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var customer = db.Customers.FirstOrDefault(c => c.Username == username);
            if (customer == null)
            {
                ModelState.AddModelError("", "Không tìm thấy thông tin khách hàng.");
                return View("Index", model);
            }

            // Create Order
            var order = new Order
            {
                CustomerID = customer.CustomerID,
                OrderDate = DateTime.Now,
                TotalAmount = cart.TotalValue(),
                PaymentStatus = "Chờ xử lý",
                AddressDelivery = model.AddressDelivery
            };
            db.Orders.Add(order);
            db.SaveChanges();

            // Create OrderDetails and update Product quantities
            foreach (var item in cart.Items)
            {
                var proDetail = db.ProDetails.FirstOrDefault(pd => pd.ProductProductID == item.ProductID);
                if (proDetail == null)
                {
                    ModelState.AddModelError("", "Thiếu thông tin chi tiết sản phẩm cho đơn hàng.");
                    return View("Index", model);
                }

                // Check and update stock
                if (proDetail.RemainQuantity < item.Quantity)
                {
                    ModelState.AddModelError("", $"Sản phẩm {item.ProductName} không đủ số lượng tồn.");
                    return View("Index", model);
                }

                // Update stock quantities
                proDetail.RemainQuantity -= item.Quantity;
                proDetail.SoldQuantity += item.Quantity;

                var od = new OrderDetail
                {
                    OrderID = order.OrderID,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    ProDetailProDetID = proDetail.ProDetID
                };
                db.OrderDetails.Add(od);
            }
            db.SaveChanges();

            // Clear cart
            GetCartService().CleanCart();

            return RedirectToAction("OrderConfirmation", new { orderId = order.OrderID });
        }

        public ActionResult OrderConfirmation(int orderId)
        {
            var order = db.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.OrderID == orderId);

            if (order == null)
            {
                return HttpNotFound();
            }

            return View(order);
        }
    }
}

