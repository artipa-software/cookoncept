using System;
using System.Collections.Generic;
using System.Text;

namespace Nop.Plugin.ImportExport.ISPremier.OldWeb
{
    public class Address
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Name { get; set; }

        public string Phone { get; set; }
        public string IC { get; set; }
        public string DIC { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string ZIP { get; set; }
    }
}
