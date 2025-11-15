using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DH171095.Models;
using DH171095.Models.ViewModal;
using PagedList;

namespace DH171095.Areas.Admin.Controllers
{
    public class HomeController : AdminBaseController
    {
        public ActionResult Index()
        {
            // Dashboard statistics
            ViewBag.TotalProducts = db.Products.Count();
            ViewBag.TotalCategories = db.Categories.Count();
            ViewBag.TotalCustomers = db.Customers.Count();
            ViewBag.TotalOrders = db.Orders.Count();
            ViewBag.PendingOrders = db.Orders.Count(o => o.PaymentStatus == "Chờ xử lý" || o.PaymentStatus == "Pending");
            ViewBag.TotalRevenue = db.Orders.Where(o => o.PaymentStatus == "Hoàn thành" || o.PaymentStatus == "Đã thanh toán" || o.PaymentStatus == "Completed" || o.PaymentStatus == "Paid").Sum(o => (decimal?)o.TotalAmount) ?? 0;
            
            // Chart data - Revenue by month (last 6 months)
            // Generate labels for last 6 months
            var revenueLabels = new List<string>();
            var revenueData = new List<double>();
            var currentDate = DateTime.Now;
            
            for (int i = 5; i >= 0; i--)
            {
                var monthDate = currentDate.AddMonths(-i);
                var monthLabel = monthDate.Month.ToString("00") + "/" + monthDate.Year;
                revenueLabels.Add(monthLabel);
                
                // Get revenue for this month (all orders, not just Completed/Paid)
                var monthRevenue = db.Orders
                    .Where(o => o.OrderDate.Year == monthDate.Year && 
                               o.OrderDate.Month == monthDate.Month)
                    .Sum(o => (decimal?)o.TotalAmount) ?? 0;
                
                revenueData.Add((double)monthRevenue);
            }
            
            ViewBag.RevenueLabels = revenueLabels;
            ViewBag.RevenueData = revenueData;
            
            // Chart data - Orders by status
            var ordersByStatus = db.Orders
                .GroupBy(o => o.PaymentStatus)
                .Select(g => new { Status = g.Key ?? "Unknown", Count = g.Count() })
                .ToList();
            
            ViewBag.OrderStatusLabels = ordersByStatus.Select(x => x.Status).ToList();
            ViewBag.OrderStatusData = ordersByStatus.Select(x => x.Count).ToList();
            
            // Chart data - Top selling products (last 30 days)
            var thirtyDaysAgo = DateTime.Now.AddDays(-30);
            var topProducts = db.OrderDetails
                .Where(od => od.Order.OrderDate >= thirtyDaysAgo)
                .GroupBy(od => od.ProDetail.Product.ProductName)
                .Select(g => new { 
                    ProductName = g.Key, 
                    Quantity = g.Sum(od => od.Quantity) 
                })
                .OrderByDescending(x => x.Quantity)
                .Take(5)
                .ToList();
            
            ViewBag.TopProductLabels = topProducts.Select(x => x.ProductName).ToList();
            ViewBag.TopProductData = topProducts.Select(x => x.Quantity).ToList();
            
            return View();
        }
    }
}
