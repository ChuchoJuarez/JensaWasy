using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Newtonsoft.Json;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace TrazabilidadJansa.clases
{
    public class PDF_Caratula
    {
        public static string GenerarReporte(string nomarch, DataTable dt)
        {
            Document document = new Document(PageSize.LETTER.Rotate());
            string valor = "";
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            iTextSharp.text.Rectangle rec = new iTextSharp.text.Rectangle(612, 792);
            document.Open();

            Font _standardFont = new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD, BaseColor.BLACK);
            Font _standardFontD = new Font(Font.FontFamily.HELVETICA, 8, Font.NORMAL, BaseColor.BLACK);
            PdfPTable table = new PdfPTable(1);
            table.TotalWidth = 100;
            PdfPCell cell = new PdfPCell();
            cell = new PdfPCell(new Paragraph("GATE PASS", FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            Barcode39 cbRef = new Barcode39();
            cbRef.Code = dt.Rows[0]["NumOperacion"].ToString();
            //cbRef.Font = null;
            Image imgcRef = cbRef.CreateImageWithBarcode(writer.DirectContent, null, null);
            //imgcRef.ScaleAbsolute(100f,50f);
            imgcRef.ScaleAbsolute(470f, 270f);
            // imgcRef.SetAbsolutePosition(document.PageSize.Width - 50f - 72f, document.PageSize.Height - 70f);
            imgcRef.SetAbsolutePosition((document.PageSize.Width - imgcRef.ScaledWidth) / 2, (document.PageSize.Height - imgcRef.ScaledHeight) / 2);
            document.Add(imgcRef);

            document.Add(table);

            table = new PdfPTable(2);

            table.WidthPercentage = 100;


            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            valor = "Pass Number: " + dt.Rows[0]["NumOperacion"].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 2;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(cell);


            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            valor = "Date: " + dt.Rows[0]["Fecha"].ToString()+" "+ dt.Rows[0]["Hora"].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 2;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(cell);

            valor = "Carrier: " + dt.Rows[0]["tranombre"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 2;
            table.AddCell(cell);

            valor = "Driver: " + dt.Rows[0]["Nombre_Chofer"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 2;
            table.AddCell(cell);

            valor = "Yard: " + dt.Rows[0]["nombre"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 2;
            table.AddCell(cell);


            valor = "Dock: " + dt.Rows[0]["Anden"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 2;
            table.AddCell(cell);

           
            valor = "Trackings Register: " + dt.Rows[0]["Guias"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 2;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.NORMAL)));
            cell.Border = 0;
            cell.Colspan = 2;
            table.AddCell(cell);

            document.Add(table);


            document.Close();
            writer.Close();

            var pdf = mem.ToArray();
            return Convert.ToBase64String(pdf);
        }



    }
}