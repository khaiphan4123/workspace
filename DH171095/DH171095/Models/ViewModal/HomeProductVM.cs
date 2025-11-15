using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PagedList;

namespace DH171095.Models.ViewModal
{
    public class HomeProductVM
    {
        public string SearchTerm { get; set; }
        public int PageNumber {  get; set; }
        public int PageSize { get; set; } = 10;

        public List<Product> FeaturedProducts {  get; set; }
        public List<Product> NewProducts { get; set; }

        public Dictionary<int, int> ProductSalesCount { get; set; }

    }
}


