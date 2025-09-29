// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Pdf.PdfExtensions
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

#nullable disable
namespace ZAccount.Nop.Common.Pdf
{
  public static class PdfExtensions
  {
    public static void MergePdfFiles(this Stream stream, IEnumerable<byte[]> pdfBytes)
    {
      if (pdfBytes == null || !pdfBytes.Any<byte[]>((Func<byte[], bool>) (x => x.Length != 0)))
        return;
      Document document = new Document();
      PdfCopy pdfCopy = new PdfCopy(document, stream);
      document.Open();
      foreach (byte[] pdfByte in pdfBytes)
      {
        if (pdfByte != null && pdfByte.Length != 0)
        {
          PdfReader reader = new PdfReader(pdfByte);
          for (int pageNumber = 1; pageNumber <= reader.NumberOfPages; ++pageNumber)
          {
            PdfImportedPage importedPage = pdfCopy.GetImportedPage(reader, pageNumber);
            pdfCopy.AddPage(importedPage);
          }
          reader.Close();
        }
      }
      pdfCopy.Close();
      document.Close();
    }

    public static byte[] Rotate(this byte[] pdfBytes, int degrees)
    {
      PdfReader reader = new PdfReader(pdfBytes);
      int numberOfPages = reader.NumberOfPages;
      for (int pageNum = 1; pageNum <= numberOfPages; ++pageNum)
      {
        PdfDictionary pageN = reader.GetPageN(pageNum);
        PdfNumber asNumber = pageN.GetAsNumber(PdfName.Rotate);
        int num = asNumber == null ? degrees : (asNumber.IntValue + degrees) % 360;
        pageN.Put(PdfName.Rotate, (PdfObject) new PdfNumber(num));
      }
      using (MemoryStream os = new MemoryStream())
      {
        new PdfStamper(reader, (Stream) os).Close();
        reader.Close();
        return os.ToArray();
      }
    }

    public static byte[] Crop(this byte[] pdfBytes, int newWidth)
    {
      PdfReader reader = new PdfReader(pdfBytes);
      int numberOfPages = reader.NumberOfPages;
      for (int index = 1; index <= numberOfPages; ++index)
      {
        PdfDictionary pageN = reader.GetPageN(index);
        Rectangle cropBox = reader.GetCropBox(index);
        float millimeters = Utilities.PointsToMillimeters(cropBox.Width);
        if ((double) millimeters > (double) newWidth)
        {
          float points = Utilities.MillimetersToPoints((float) (((double) millimeters - (double) newWidth) / 2.0));
          cropBox.Left += points;
          cropBox.Right -= points;
          pageN.Put(PdfName.Cropbox, (PdfObject) new PdfRectangle(cropBox));
        }
      }
      using (MemoryStream os = new MemoryStream())
      {
        new PdfStamper(reader, (Stream) os).Close();
        reader.Close();
        return os.ToArray();
      }
    }
  }
}
