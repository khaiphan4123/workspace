using System.Web.Mvc;

namespace DH171095.Areas.Admin
{
    public class AdminAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Admin";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            var adminRoute = context.MapRoute(
                "Admin_default",
                "Admin/{controller}/{action}/{id}",
                new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                namespaces: new[] { "DH171095.Areas.Admin.Controllers" }
            );
            // Prevent namespace fallback within Admin area
            adminRoute.DataTokens = adminRoute.DataTokens ?? new System.Web.Routing.RouteValueDictionary();
            adminRoute.DataTokens["UseNamespaceFallback"] = false;
        }
    }
}
