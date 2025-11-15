using System;
using System.Web;
using System.Web.Mvc;
using DH171095.Models;

namespace DH171095.Areas.Admin.Controllers
{
    public class AdminBaseController : Controller
    {
        protected MyStoreEntities db = new MyStoreEntities();

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Check if admin is logged in
            var adminUsername = Session["AdminUsername"] as string;
            if (string.IsNullOrEmpty(adminUsername))
            {
                // Allow access to Login and Logout actions
                string actionName = filterContext.ActionDescriptor.ActionName;
                string controllerName = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
                
                if (!(controllerName == "Account" && (actionName == "Login" || actionName == "Logout")))
                {
                    filterContext.Result = RedirectToAction("Login", "Account", new { area = "Admin" });
                    return;
                }
            }
            
            base.OnActionExecuting(filterContext);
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
