using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Newtonsoft.Json;
using TrazabilidadJansa.clases;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace TrazabilidadJansa.clases
{
    public class PDF_EtCaratulaExpediente
    {
        public static string GenerarReporte(string nomarch, DataTable dt, string Desde, string Hasta, string TotalBultos, string StrBodega)
        {
            var pgSize = new Rectangle(216, 288);
            Document document = new Document(pgSize, 2, 2, 6, 2);
            var mem = new MemoryStream();
            string valor = "";
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            document.Open();
            document.NewPage();
            Font _standardFont = new Font(Font.FontFamily.COURIER, 8, Font.NORMAL, BaseColor.BLACK);
            PdfPTable table;
            PdfPCell cell;

            foreach (DataRow dr in dt.Rows)
            {
                Paragraph p = new Paragraph("");
                document.Add(p);
                table = new PdfPTable(2);
                table.TotalWidth = document.PageSize.Width - 25;
                table.LockedWidth = true;
                float[] widthIs = { 50f, 50f };
                table.SetWidthPercentage(widthIs, document.PageSize);
                table.DefaultCell.Border = Rectangle.RECTANGLE;
                Header_Etiqueta EmpresaData = new Header_Etiqueta();
                document.Add(EmpresaData.HeaderEmpresa(StrBodega, document));
                cell = new PdfPCell();
                cell = new PdfPCell(new Paragraph("Control No. ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                cell.BorderWidth = 0;
                cell.Colspan = 2;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph(dr["no_control"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.Colspan = 2;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph(""));
                cell.BorderWidth = 0;
                cell.Colspan = 2;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);


                PdfPTable tabled = new PdfPTable(1);
                cell = new PdfPCell(new Paragraph("BL # ", FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
                cell.BorderWidth = 0;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tabled.AddCell(cell);
                cell = new PdfPCell(new Paragraph(dr["BL"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tabled.AddCell(cell);
                cell = new PdfPCell(new Paragraph("Pedimento # ", FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
                cell.BorderWidth = 0;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tabled.AddCell(cell);
                cell = new PdfPCell(new Paragraph(dr["referencia_cliente"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tabled.AddCell(cell);
                cell = new PdfPCell(new Paragraph("Entry # ", FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
                cell.BorderWidth = 0;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tabled.AddCell(cell);
                cell = new PdfPCell(new Paragraph(dr["entrada"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tabled.AddCell(cell);
                cell = new PdfPCell(new Paragraph("Date/Time ", FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
                cell.BorderWidth = 0;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tabled.AddCell(cell);
                cell = new PdfPCell(new Paragraph(dr["Fecha_Llegada"].ToString()+" ", FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tabled.AddCell(cell);


                cell = new PdfPCell(tabled);
                cell.BorderWidth = 0;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                PdfPTable tablei = new PdfPTable(1);
                cell = new PdfPCell(new Paragraph("Bundles ", FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
                cell.BorderWidth = 0;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablei.AddCell(cell);
                cell = new PdfPCell(new Paragraph(TotalBultos, FontFactory.GetFont(FontFactory.COURIER, 10, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                tablei.AddCell(cell);
                cell = new PdfPCell(new Paragraph("Section ", FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
                cell.BorderWidth = 0;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablei.AddCell(cell);
                cell = new PdfPCell(new Paragraph(dr["Seccion"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablei.AddCell(cell);

                cell = new PdfPCell(tablei);
                cell.BorderWidth = 0;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);


                cell = new PdfPCell(new Paragraph("\n\n"));
                cell.BorderWidth = 0;
                cell.Colspan = 2;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph("Customer ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                cell.BorderWidth = 0;
                cell.Colspan = 2;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph(dr["Nom"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 9, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.Colspan = 2;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph("Carrier ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                cell.BorderWidth = 0;
                cell.Colspan = 2;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph(dr["Nombre"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 9, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.Colspan = 2;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph("Trailer", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                cell.BorderWidth = 0;
                cell.Colspan = 2;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph(dr["caja"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 9, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.Colspan = 2;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph("Wiight Lbs", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                cell.BorderWidth = 0;
                cell.Colspan = 2;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph(dr["PESO"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 9, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.Colspan = 2;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);




                cell = new PdfPCell(new Paragraph(""));
                cell.BorderWidth = 1;
                cell.Colspan = 2;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                Paragraph p2 = new Paragraph("");
                document.Add(p2);
                document.Add(table);
            }

            document.Close();
            writer.Close();

            var pdf = mem.ToArray();
            return Convert.ToBase64String(pdf);
        }
        private static string AddZero(string Bulto)
        {
            string Rturn = Bulto;
            int bbs = int.Parse(Bulto);
            if (bbs < 10)
            {
                Rturn = "000" + Bulto;
            }
            if (bbs < 100 && bbs > 10)
            {
                Rturn = "00" + Bulto;
            }
            if (bbs < 1000 && bbs > 100)
            {
                Rturn = "0" + Bulto;
            }
            return Rturn;
        }
    }
}