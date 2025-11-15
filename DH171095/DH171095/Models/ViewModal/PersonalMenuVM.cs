    using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DH171095.Models.ViewModal
{
    public class PersonalMenuVM
    {
        public bool IsLoggedIn { get; set; }
        public string Username { get; set; }
        public string CustomerName { get; set; }
        public int CartItemCount { get; set; }
    }
}

