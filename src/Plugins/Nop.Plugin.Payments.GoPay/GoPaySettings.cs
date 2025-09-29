using Nop.Core.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nop.Plugin.Payments.GoPay
{
    public class GoPaySettings: ISettings
    {
        public string APIUrl { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public long GoId { get; set; }
        public string ReturnUrl { get; set; }
        public string NotificationUrl { get; set; }
    }
}
