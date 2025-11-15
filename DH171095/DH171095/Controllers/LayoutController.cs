using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DH171095.Models;
using DH171095.Models.ViewModal;

namespace DH171095.Controllers
{
    public class LayoutController : BaseController
    {
        [ChildActionOnly]
        public ActionResult CategoryMenu()
        {
            try
            {
                var categories = db.Categories.ToList();
                return PartialView("_CategoryMenuPV", categories);
            }
            catch
            {
                return PartialView("_CategoryMenuPV", new List<Category>());
            }
        }

        [ChildActionOnly]
        public ActionResult PersonalMenu()
        {
            var model = new PersonalMenuVM();
            
            var username = Session["Username"] as string;
            model.IsLoggedIn = !string.IsNullOrEmpty(username);
            
            if (model.IsLoggedIn)
            {
                model.Username = username;
                try
                {
                    var customer = db.Customers.FirstOrDefault(c => c.Username == username);
                    if (customer != null)
                    {
                        model.CustomerName = customer.CustomerName;
                    }
                    else
                    {
                        model.CustomerName = username;
                    }
                }
                catch
                {
                    model.CustomerName = username;
                }
            }

            // Get cart item count
            try
            {
                var cartService = new CartService(Session);
                var cart = cartService.GetCart();
                model.CartItemCount = cart != null && cart.Items != null 
                    ? cart.Items.Sum(i => i.Quantity) 
                    : 0;
            }
            catch
            {
                model.CartItemCount = 0;
            }

            return PartialView("_PersonalMenuPV", model);
        }
    }
}

