using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace DH171095
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // Explicit routes for Account screens to avoid any ambiguity
            var accountProfile = routes.MapRoute(
                name: "Account_Profile",
                url: "Account/Profile",
                defaults: new { controller = "Account", action = "Profile" },
                namespaces: new[] { "DH171095.Controllers" }
            );
            accountProfile.DataTokens = accountProfile.DataTokens ?? new RouteValueDictionary();
            accountProfile.DataTokens["UseNamespaceFallback"] = false;

            var accountHistory = routes.MapRoute(
                name: "Account_TransactionHistory",
                url: "Account/TransactionHistory",
                defaults: new { controller = "Account", action = "TransactionHistory" },
                namespaces: new[] { "DH171095.Controllers" }
            );
            accountHistory.DataTokens = accountHistory.DataTokens ?? new RouteValueDictionary();
            accountHistory.DataTokens["UseNamespaceFallback"] = false;

            var accountGeneric = routes.MapRoute(
                name: "Account_Default",
                url: "Account/{action}/{id}",
                defaults: new { controller = "Account", action = "Login", id = UrlParameter.Optional },
                namespaces: new[] { "DH171095.Controllers" }
            );
            accountGeneric.DataTokens = accountGeneric.DataTokens ?? new RouteValueDictionary();
            accountGeneric.DataTokens["UseNamespaceFallback"] = false;

            var defaultRoute = routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                namespaces: new[] { "DH171095.Controllers" }
            );

            // Prevent MVC from falling back to other namespaces when resolving this route
            defaultRoute.DataTokens = defaultRoute.DataTokens ?? new RouteValueDictionary();
            defaultRoute.DataTokens["UseNamespaceFallback"] = false;
        }
    }
}
