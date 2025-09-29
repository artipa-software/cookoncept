using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Blogs;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Media;
using Nop.Core.Domain.Messages;
using Nop.Core.Domain.Seo;
using Nop.Core.Domain.Tax;
using Nop.Plugin.ImportExport.ISPremier.OldWeb;
using Nop.Services.Blogs;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Messages;
using Nop.Services.Seo;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using NUglify.Helpers;
using underware.MySql;
using old = Nop.Plugin.ImportExport.ISPremier.OldWeb;

namespace Nop.Plugin.ImportExport.ISPremier.Controllers
{
    public class ImportOldDbController : BasePluginController
    {

        private readonly ICustomerService _customerService;
        private readonly IAddressService _addressService;
        private readonly ICustomerRegistrationService _customerRegistrationService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly ICountryService _countryService;
        private readonly IAddressAttributeService _addressAttributeService;
        private readonly ICustomerAttributeService _customerAttributeService;
        private readonly ICustomerAttributeParser _customerAttributeParser;
        private readonly IBlogService _blogService;
        private readonly ILanguageService _languageService;
        private readonly IPictureService _pictureService;
        private readonly IUrlRecordService _urlRecordService;
        private readonly IEmailAccountService _emailAccountService;
        private readonly IQueuedEmailService _queuedEmailService;

        private readonly old.DataService _oldData;

        public ImportOldDbController(ICustomerService customerService,
                                        IAddressService addressService,
                                        ICustomerRegistrationService customerRegistrationService,
                                        IGenericAttributeService genericAttributeService,
                                        ICountryService countryService,
                                        IAddressAttributeService addressAttributeService,
                                        ICustomerAttributeService customerAttributeService,
                                        ICustomerAttributeParser customerAttributeParser,
                                        IBlogService blogService,
                                        ILanguageService languageService,
                                        IPictureService pictureService,
                                        IUrlRecordService urlRecordService,
                                        IEmailAccountService emailAccountService,
                                        IQueuedEmailService queuedEmailService)
        {
            _customerService = customerService;
            _customerRegistrationService = customerRegistrationService;
            _addressService = addressService;
            _genericAttributeService = genericAttributeService;
            _countryService = countryService;
            _addressAttributeService = addressAttributeService;
            _customerAttributeService = customerAttributeService;
            _customerAttributeParser = customerAttributeParser;
            _oldData = new old.DataService();
            _blogService = blogService;
            _languageService = languageService;
            _pictureService = pictureService;
            _urlRecordService = urlRecordService;
            _emailAccountService = emailAccountService;
            _queuedEmailService = queuedEmailService;
        }

        [AuthorizeAdmin]
        [Area(AreaNames.Admin)]
        public IActionResult SendNewWebAnnouncement()
        {
            EmailAccount emailAccount = _emailAccountService.GetAllEmailAccounts().FirstOrDefault();
            var adminRole = _customerService.GetCustomerRoleBySystemName("Administrators").Id;

            var admins = _customerService.GetAllCustomers(customerRoleIds: new int[] { adminRole });

            var allCustomers = _customerService.GetAllCustomers();


            foreach (var customer in allCustomers)
            {
                var email = new QueuedEmail
                {
                    Priority = QueuedEmailPriority.High,
                    From = emailAccount.Email,
                    FromName = emailAccount.DisplayName,
                    //To = customer.Email,
                    To = "jakub.skrobak@artipa.com",
                    //Subject = "Žádost o registraci B2B partnera",
                    //Body = string.Format("Zákazník: {0}<br/>Web:{1}<br/>Popis činnosti:{2}", customer.Email, model.Web, model.Description),
                    CreatedOnUtc = DateTime.UtcNow,
                    EmailAccountId = emailAccount.Id,
                    SentOnUtc = DateTime.UtcNow
                };

                PrepareMail(email);

                _queuedEmailService.InsertQueuedEmail(email);

            }

            return Ok();
        }

        private void PrepareMail(QueuedEmail msg)
        {
            msg.Subject = "";
            string text = @"<p>Vážení zákazníci, obchodní partneři,</p>
                        <p>rádi bychom Vám představili náš nový E-SHOP <a href=""http://www.cookoncept.cz"">www.cookoncept.cz</a>, na kterém jsme intenzivně pracovali, aby pro Vás byl co nejpřehlednější, práce s ním co nejjednodušší a zároveň použitelný nejen pro PC, ale nově také  pro chytré telefony.</p>
                        <p> </p>
                        <p>Pro úspěšné přihlášení je nutná změna původního hesla, kterou provedete zde:</p>
                        <p> </p>
                        <p>Věříme, že pro Vás bude nový a modernější E-SHOP přínosem a snadno najdete to, co právě hledáte…</p>
                        <p>Těšíme se na další spolupráci.</p>
                        <p>Tým ProHotel s.r.o.</p>
                        <p> </p>";
        }


        [AuthorizeAdmin]
        [Area(AreaNames.Admin)]
        public IActionResult ImportBlog()
        {
            //https://localhost:44349/Admin/ImportOldDb/ImportBlog
            string imgDir = @"c:\Data\Projects\Artipa\cookoncept\Resources\oldsite\storage\images\174x";
            var allPictures = _pictureService.GetPictures().Where(p => !string.IsNullOrEmpty(p.AltAttribute)).ToDictionary(p => p.AltAttribute, p => p);

            var czech = _languageService.GetAllLanguages().Where(l => l.LanguageCulture == "cs-CZ").FirstOrDefault();

            var allItems = _oldData.GetAllBlogItems();

            foreach (BlogItem oldItem in allItems)
            {
                BlogPost post = new BlogPost()
                {
                    AllowComments = false,
                    CreatedOnUtc = oldItem.Date,
                    IncludeInSitemap = false,
                    LanguageId = czech.Id,
                    StartDateUtc = oldItem.Date,
                    Title = oldItem.Header,
                    BodyOverview = oldItem.Perex,
                    Body = oldItem.Content
                };

                if (oldItem.Content.Length == 0 && oldItem.Perex.Length > 0)
                {
                    post.BodyOverview = oldItem.Perex.Truncate(250);
                    post.Body = oldItem.Perex;
                }

                if (oldItem.ImageId > 0)
                {
                    string picKey = string.Format("blog-{0}", oldItem.ImageId);

                    if (!allPictures.ContainsKey(picKey))
                    {
                        string fileName = string.Format("{0}.{1}", oldItem.ImageId, oldItem.ImageExt);
                        string filePath = Path.Join(imgDir, fileName);

                        if (System.IO.File.Exists(filePath))
                        {
                            string mimeType = Helper.GetMimeTypeFromFilePath(filePath);
                            string seoName = Helper.CreateSEOName(picKey);

                            try
                            {
                                Picture picture = _pictureService.InsertPicture(System.IO.File.ReadAllBytes(filePath), mimeType, seoName, picKey);
                                allPictures.Add(picKey, picture);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(string.Format("Error while import picture file={0}. Exception: {1}", filePath, ex.Message), ex);
                            }
                        }

                    }

                    if (allPictures.ContainsKey(picKey))
                        post.PictureId = allPictures[picKey].Id;
                }


                if (!string.IsNullOrEmpty(oldItem.Youtube))
                {
                    post.YoutubeId = ExtractVideoIdFromUri(new Uri(oldItem.Youtube));
                }
                    //post.YoutubeId = Regex.Match(oldItem.Youtube, @"(?:youtube\.com\/(?:[^\/]+\/.+\/|(?:v|e(?:mbed)?)\/|.*[?&amp;]v=)|youtu\.be\/)([^""&amp;?\/ ]{11})").Groups[1].Value;

                _blogService.InsertBlogPost(post);

                string slug = Helper.CreateSEOName(post.Title);
                AddOrUpdateUrl(slug, post.Id, "BlogPost");
            }

            return Ok();
        }



        public string ExtractVideoIdFromUri(Uri uri)
        {
            string youtubeLinkRegex = "(?:.+?)?(?:\\/v\\/|watch\\/|\\?v=|\\&v=|youtu\\.be\\/|\\/v=|^youtu\\.be\\/)([a-zA-Z0-9_-]{11})+";
            Regex regexExtractId = new Regex(youtubeLinkRegex, RegexOptions.Compiled);
            string[] validAuthorities = { "youtube.com", "www.youtube.com", "youtu.be", "www.youtu.be" };

            try
            {
                string authority = new UriBuilder(uri).Uri.Authority.ToLower();

                //check if the url is a youtube url
                if (validAuthorities.Contains(authority))
                {
                    //and extract the id
                    var regRes = regexExtractId.Match(uri.ToString());
                    if (regRes.Success)
                    {
                        return regRes.Groups[1].Value;
                    }
                }
            }
            catch { }


            return null;
        }

        private void AddOrUpdateUrl(string slug, int entityId, string entityName)
        {
            UrlRecord rec = _urlRecordService.GetBySlug(slug);
            if (rec == null)
            {
                rec = new UrlRecord()
                {
                    EntityId = entityId,
                    EntityName = entityName,
                    LanguageId = 0,
                    Slug = slug,
                    IsActive = true,
                };

                _urlRecordService.InsertUrlRecord(rec);
            }
            else
            {
                rec.EntityId = entityId;
                rec.EntityName = entityName;
                rec.LanguageId = 0;
                rec.Slug = slug;
                rec.IsActive = true;

                _urlRecordService.UpdateUrlRecord(rec);
            }
        }

        [AuthorizeAdmin]
        [Area(AreaNames.Admin)]
        public IActionResult ImportCustomers()
        {


            var czech = _countryService.GetCountryByTwoLetterIsoCode("CZ");

            var roleRegistered = _customerService.GetCustomerRoleBySystemName("Registered");

            foreach (var oldUser in _oldData.GetAllUsers())
            {
                if (oldUser.Addresses.Count > 0)
                {
                    Customer customer = new Customer()
                    {
                        Username = oldUser.Username,
                        Email = oldUser.Email,
                        EmailToRevalidate = oldUser.Email,
                        Active = true
                    };

                    _customerService.InsertCustomer(customer);
                    _customerService.AddCustomerRoleMapping(new CustomerCustomerRoleMapping() { CustomerId = customer.Id, CustomerRoleId = roleRegistered.Id });

                    /*
                    GenericAttribute att = new GenericAttribute()
                    {
                        Key = NopCustomerDefaults.VatNumberAttribute,
                        Value = oldUser.Address.DIC,
                        KeyGroup = "Customer",
                        EntityId = customer.Id
                    };
                    */

                    _genericAttributeService.SaveAttribute<string>(customer, NopCustomerDefaults.VatNumberAttribute, oldUser.Addresses[0].DIC);
                    _genericAttributeService.SaveAttribute<string>(customer, NopCustomerDefaults.CompanyAttribute, oldUser.Addresses[0].Name);
                    _genericAttributeService.SaveAttribute<string>(customer, NopCustomerDefaults.FirstNameAttribute, oldUser.FirstName);
                    _genericAttributeService.SaveAttribute<string>(customer, NopCustomerDefaults.LastNameAttribute, oldUser.LastName);

                    foreach (var oldAddress in oldUser.Addresses)
                    {
                        Nop.Core.Domain.Common.Address add = new Nop.Core.Domain.Common.Address()
                        {
                            Address1 = oldAddress.Street,
                            City = oldAddress.City,
                            CountryId = czech.Id,
                            Email = oldAddress.Email,
                            FirstName = oldAddress.FirstName,
                            LastName = oldAddress.LastName,
                            PhoneNumber = oldAddress.Phone,
                            ZipPostalCode = oldAddress.ZIP
                        };

                        _addressService.InsertAddress(add);

                        var ic = _customerAttributeService.GetCustomerAttributeById(1);
                        var attributesXml = _customerAttributeParser.AddCustomerAttribute("", ic, oldAddress.IC);

                        _genericAttributeService.SaveAttribute(customer, NopCustomerDefaults.CustomCustomerAttributes, attributesXml);

                        _customerService.InsertCustomerAddress(customer, add);


                    }



                }
            }



            return Ok();
        }




    }
}
