using System;
using System.Collections.Generic;
using System.Text;

namespace Nop.Plugin.ImportExport.ISPremier.OldWeb
{
    public class BlogItem
    {
        public int Id { get; set; }
        public string Header { get; set; }
        public string Perex { get; set; }
        public string Content { get; set; }
        public string Author { get; set; }
        public DateTime Date { get; set; }
        public string Youtube { get; set; }
        public int ImageId { get; set; }
        public string ImageExt { get; set; }
    }
}
