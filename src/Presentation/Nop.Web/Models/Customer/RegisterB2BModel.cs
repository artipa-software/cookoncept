using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Web.Models.Customer
{
    public class RegisterB2BModel : BaseNopModel
    {
        public RegisterB2BModel() 
        {
            IsLoggedIn = false;
        }

        public bool IsLoggedIn { get; set; }

        [NopResourceDisplayName("Account.Fields.Web")]
        public string Web { get; set; }

        [NopResourceDisplayName("Account.Fields.ActivityDescription")]
        public string Description { get; set; }
    }
}
