using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.StaticFiles;
using Nop.Core;

namespace Nop.Plugin.ImportExport.ISPremier
{
    public class Helper
    {
        public static string GetMimeTypeFromFilePath(string filePath)
        {
            new FileExtensionContentTypeProvider().TryGetContentType(filePath, out var mimeType);

            //set to jpeg in case mime type cannot be found
            return mimeType ?? MimeTypes.ImageJpeg;
        }
        public static string CreateSEOName(string s)
        {
            string sOut = RemoveDiacritism(s).ToLower();

            string[] toReplace = new string[] { " ", ".", "/", @"\", ",", "--", "---" };
            foreach (string repl in toReplace)
                sOut = sOut.Replace(repl, "-");

            return sOut.TrimEnd('-');
        }

        public static string RemoveDiacritism(string Text)
        {
            string stringFormD = Text.Normalize(System.Text.NormalizationForm.FormD);
            System.Text.StringBuilder retVal = new System.Text.StringBuilder();
            for (int index = 0; index < stringFormD.Length; index++)
            {
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(stringFormD[index]) != System.Globalization.UnicodeCategory.NonSpacingMark)
                    retVal.Append(stringFormD[index]);
            }
            return retVal.ToString().Normalize(System.Text.NormalizationForm.FormC);
        }

    }
}
