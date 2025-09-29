using System;
using System.Collections.Generic;
using System.Text;

namespace Nop.Plugin.ImportExport.ISPremier.OldWeb
{
    public class User
    {
        public User()
        {
            Addresses = new List<Address>();
        }

        public int Id { get; set; }

        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public List<Address> Addresses { get; set; }
    }
}
