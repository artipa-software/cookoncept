using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Nop.Plugin.ImportExport.ISPremier.Premier
{
    public static class Extensions
    {
        public static string ToHtml(this string text)
        {
            return text.Replace("\\n", "<br/>");
        }

        public static ProductInfo GetProductInfo(this Cenik record)
        {
            CultureInfo cz = CultureInfo.GetCultureInfo("CS-cz");

            decimal price = -1m;
            decimal.TryParse(record.cena_bez_dph, NumberStyles.Number, cz, out price);

            decimal oldPrice = -1m;
            decimal.TryParse(record.pc_rabat_5, NumberStyles.Number, cz, out oldPrice);

            decimal wholeSalePrice = -1m;
            decimal.TryParse(record.pc_rabat_4, NumberStyles.Number, cz, out wholeSalePrice);

            //decimal actionPrice = -1m;
            //decimal.TryParse(record.pc_rabat_5, NumberStyles.Number, cz, out actionPrice);

            decimal qtyInUnit = 1m;
            decimal.TryParse(record.mn, NumberStyles.Number, cz, out qtyInUnit);

            int displayOrder = 0;
            int.TryParse(record.razeni, out displayOrder);

            decimal stockQty = 0;
            decimal.TryParse(record.prijem_vydej, NumberStyles.Number, cz, out stockQty);

            ProductInfo pg = new ProductInfo()
            {
                DisplayOrder = displayOrder,
                PartNo = record.cislo_varianty,
                Sku = record.inv_cislo,
                Description = string.Concat(record.popis1, record.popis2, record.popis3, record.popis4),
                DefaultPrice = price,
                OldPrice = oldPrice,
                QtyInUnit = qtyInUnit,
                Unit = record.mj,
                StockQty = stockQty,
                WholeSalePrice = wholeSalePrice,
                Gtin = record.gtin,
                PriceOnRequest = record.typ_provozu.ToLower() == "na dotaz"
            };

            
            pg.Name = record.nazev_box;
            
            //Product pictures
            pg.Pictures = new List<string>();
            pg.Pictures.AddRange(Regex.Split(record.img1, "#"));
            pg.Pictures.AddRange(Regex.Split(record.img2, "#"));
            pg.Pictures = pg.Pictures.Where(img => !string.IsNullOrEmpty(img)).ToList();

            pg.Manufacturers = new List<string>();
            if (!string.IsNullOrEmpty(record.vyrobce) && !pg.Manufacturers.Contains(record.vyrobce)) 
                pg.Manufacturers.Add(record.vyrobce);

            pg.Suppliers = new List<string>();
            if (!string.IsNullOrEmpty(record.dodavatel) && !pg.Suppliers.Contains(record.dodavatel)) 
                pg.Suppliers.Add(record.dodavatel);

            pg.Attributes = new Dictionary<string, string>();
            string[] paramKeys = Regex.Split(record.parametry, @"\|");
            string[] paramValues = Regex.Split(record.parametry_hodnoty, @"\|");

            pg.Attributes.Add("Varianta", record.nazev_varianta);

            if (paramKeys.Length == paramValues.Length)
            {
                for (int i = 0; i < paramKeys.Length; i++)
                {
                    string val = paramValues[i];

                    if(val.Contains("?"))
                        val = paramValues[i].Replace("?", "Ø");
                    
                    pg.Attributes.Add(paramKeys[i], val);
                }
            }
                       
            pg.Attributes.Add("Dodavatelské číslo", pg.PartNo);

            string[] flags = Regex.Split(record.piktogramy, ",");

            pg.Flags = new List<Flag>();
            foreach (string key in flags.Where(f => !string.IsNullOrEmpty(f)))
            {
                if(Flag.All.ContainsKey(key))
                    pg.Flags.Add(new Flag(key, Flag.All[key]));
            }

            /*
            pg.Attributes.Add("MJ", pg.Unit);
            pg.Attributes.Add("Počet KS", pg.QtyInUnit.ToString("n"));
            pg.Attributes.Add("PICTOGRAMS", Newtonsoft.Json.JsonConvert.SerializeObject(pg.Flags));
            */

            pg.Certificates = new List<string>();
            foreach (string cert in Regex.Split(record.certifikaty, ","))
            {
                pg.Certificates.Add(cert.Trim());
            }

            return pg;
        }
    }
}
