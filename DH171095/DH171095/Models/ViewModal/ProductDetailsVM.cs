using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PagedList;

namespace DH171095.Models.ViewModal
{
    public class ProductDetailsVM
    {
        public Product product { get; set; }
        public int quantity { get; set; } = 1;

        public decimal estimatedValue { get; set; }
        public int salesCount { get; set; }

        public int PageNumber {  get; set; }
        public int PageSize { get; set; } = 3;
        public IPagedList<Product> RelatedProducts {  get; set; }
        public IPagedList<Product> TopProducts { get; set; }
    }
}


