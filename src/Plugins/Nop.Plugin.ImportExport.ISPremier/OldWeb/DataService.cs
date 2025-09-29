using System;
using System.Collections.Generic;
using System.Text;
using underware.MySql;
using old = Nop.Plugin.ImportExport.ISPremier.OldWeb;

namespace Nop.Plugin.ImportExport.ISPremier.OldWeb
{
    public class DataService
    {
        private readonly MySqlDatabase _myDb;

        public DataService()
        {
            _myDb = new MySqlDatabase("User Id=318_cookoncept;Password=cook47561;Host=mysql.andweb.cz;database=318_cookoncept;Character Set=utf8");
        }

        public List<old.BlogItem> GetAllBlogItems()
        {
            List<old.BlogItem> list = new List<BlogItem>();

            string sql = @"SELECT b.id, b.header, b.perex, b.content, b.autor, b.datum, b.yt, b.image, i.ext 
                            FROM coo_blog b
                            LEFT OUTER JOIN web_images i ON b.image = i.id;";

            using (DbCommandWrapper cmd = _myDb.GetSqlStringCommandWrapper(sql))
            {
                using (DataReaderWrapper dr = _myDb.ExecuteReader(cmd))
                {
                    while (dr.Read())
                    {
                        BlogItem blog = GetBlogItem(dr);
                        list.Add(blog);
                    };
                }
            }

            return list;
        }

        private BlogItem GetBlogItem(DataReaderWrapper dr)
        {
            BlogItem item = new BlogItem()
            {
                Author = dr.GetString("autor"),
                Content = dr.GetString("content"),
                Header = dr.GetString("header"),
                Perex = dr.GetString("perex"),
                Youtube = dr.GetString("yt"),
                Date = dr.GetDateTime("datum"),
                Id = dr.GetInt32("id"),
                ImageId = dr.GetInt32("image", 0),
                ImageExt = dr.GetString("ext")
            };

            return item;
        }

        public List<old.User> GetAllUsers()
        {
            List<old.User> list = new List<User>();

            string sql = @"SELECT u.Id as userId, u.firstname as userfirstname, u.lastname as userlastname, u.email as useremail, u.login, u.pwd FROM web_users2 u;";

            using (DbCommandWrapper cmd = _myDb.GetSqlStringCommandWrapper(sql))
            {
                using (DataReaderWrapper dr = _myDb.ExecuteReader(cmd))
                {
                    while (dr.Read())
                    {
                        User u = GetUser(dr);
                        list.Add(u);
                    };
                }
            }

            foreach (User u in list)
                LoadAdresses(u);

            return list;
        }

        private void LoadAdresses(User user)
        {
            string sql = string.Format("SELECT a.Id as addressId, a.name, a.firstname, a.lastname, a.street, a.city, a.postal_code, a.ic, a.dic, a.tel, a.email FROM eshop_addresses a WHERE a.id_user = {0};", user.Id);


            using (DbCommandWrapper cmd = _myDb.GetSqlStringCommandWrapper(sql))
            {
                using (DataReaderWrapper dr = _myDb.ExecuteReader(cmd))
                {
                    while (dr.Read())
                    {
                        user.Addresses.Add(GetAddress(dr));
                    };
                }
            }
        }

        private old.User GetUser(DataReaderWrapper dr)
        {
            old.User u = new old.User()
            {
                Id = dr.GetInt32("userId"),
                Username = dr.GetString("login"),
                Email = dr.GetString("useremail"),
                FirstName = dr.GetString("userfirstname"),
                LastName = dr.GetString("userlastname"),
                PasswordHash = dr.GetString("pwd")
            };

            return u;
        }

        private old.Address GetAddress(DataReaderWrapper dr)
        {
            Address a = new Address()
            {
                Id = dr.GetInt32("addressId"),
                Name = dr.GetString("name"),
                FirstName = dr.GetString("firstname"),
                LastName = dr.GetString("lastname"),
                Street = dr.GetString("street"),
                City = dr.GetString("city"),
                ZIP = dr.GetString("postal_code"),
                IC = dr.GetString("ic"),
                DIC = dr.GetString("dic"),
                Phone = dr.GetString("tel"),
                Email = dr.GetString("email")
            };

            return a;
        }
    }
}
