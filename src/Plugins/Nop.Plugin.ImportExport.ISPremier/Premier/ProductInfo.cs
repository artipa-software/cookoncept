using System;
using System.Collections.Generic;
using System.Text;
using Nop.Core.Domain.Catalog;

namespace Nop.Plugin.ImportExport.ISPremier.Premier
{
    public class ProductInfo
    {
        public string Sku { get; set; }
        public int DisplayOrder { get; set; }
        public string Name { get; set; }
        public string PartNo { get; set; }
        public string Description { get; set; }
        public decimal DefaultPrice { get; set; }
        public decimal WholeSalePrice { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal OldPrice { get; set; }
        public List<string> Pictures { get; set; }
        public List<string> Manufacturers { get; set; }
        public List<string> Suppliers { get; set; }
        public Dictionary<string, string> Attributes { get; set; }
        public List<Flag> Flags { get; set; }
        public decimal QtyInUnit { get; set; }
        public string Unit { get; set; }
        public decimal StockQty { get; set; }
        //public decimal ActionPrice { get; set; }
        public string Gtin { get; set; }
        public bool PriceOnRequest { get; set; }
        public List<string> Certificates { get; set; }

        public string ShortDescription
        {
            get 
            {
                int maxLen = 200;

                if (Description.Length <= maxLen)
                    return Description;
                else
                    return $"{Description.Substring(0, maxLen)}...";
            }
        }

        public bool Equals(Product p)
        {
            if (Sku != p.Sku)
                return false;

            if (DisplayOrder != p.DisplayOrder)
                return false;

            if (Name != p.Name)
                return false;

            if (PartNo != p.ManufacturerPartNumber)
                return false;

            if (Description != p.FullDescription)
                return false;

            if (DefaultPrice != p.Price)
                return false;

            //string.Concat(Attributes.Keys) != p.speci

            return true;
        }
    }
}
