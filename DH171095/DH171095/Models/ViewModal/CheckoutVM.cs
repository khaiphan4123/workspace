using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DH171095.Models.ViewModal
{
    public class CheckoutVM
    {
        [Required]
        [Display(Name = "Địa chỉ giao hàng")]
        public string AddressDelivery { get; set; }

        [Display(Name = "Ghi chú")]
        public string Note { get; set; }
    }
}


