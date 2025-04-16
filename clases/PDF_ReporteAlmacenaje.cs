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
    public class PDF_ReporteAlmacenaje
    {
        public static string GenerarReporte(string nomarch, TrazabilidadJansa.clases.Parametros parametros, DataTable dt)
        {
            Document document = new Document(PageSize.LETTER_LANDSCAPE.Rotate());
            document.SetPageSize(iTextSharp.text.PageSize.LETTER_LANDSCAPE.Rotate());
            var mem = new MemoryStream();
            string valor = "";
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            iTextSharp.text.Rectangle rec = new iTextSharp.text.Rectangle(612, 792);
            document.Open();
          
            Font _standardFont = new Font(Font.FontFamily.COURIER, 10, Font.BOLD, BaseColor.BLACK);
            Font _standardFontD = new Font(Font.FontFamily.COURIER, 8, Font.NORMAL, BaseColor.BLACK);
            PdfPTable table = new PdfPTable(1);
            table.TotalWidth = 100;
            PdfPCell cell = new PdfPCell();
                
            HeaderPDF EmpresaData = new HeaderPDF();
            document.Add(EmpresaData.HeaderEmpresa(parametros.StrBodega, document));

            cell = new PdfPCell(new Paragraph("STORAGE COST REPORT", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("FROM: "+parametros.StrFechaInicio+" TO: "+parametros.StrFechaFinal, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 3;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            document.Add(table);

            table = new PdfPTable(1);
            table.WidthPercentage = 100;
            valor = dt.Rows[0]["Customer"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["Origen"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["Tel"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph("PH. "+valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["RFC"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph("RFC: "+valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            document.Add(table);

            table = new PdfPTable(14);

            table.TotalWidth = document.PageSize.Width - 50;
            table.LockedWidth = true;
            table.SetWidthPercentage(new float[] { 45f, 45f, 45f, 30f, 25f, 25f, 25f, 25f, 35f, 25f, 25f , 25f, 25f, 25f}, document.PageSize);

            cell = new PdfPCell(new Paragraph("CONTROL #", FontFactory.GetFont(FontFactory.COURIER,8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("PART #", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("DESCRIPTION", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("SERIAL", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("QTY", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("UNIT", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("WEIGHT (LBS)", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("SECTION", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("ARRIVAL", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("DAYS", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("COST", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("FREE", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("COLLECT", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("TOTAL", FontFactory.GetFont(FontFactory.COURIER,8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER; ;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            float TotalGrand = 0;
            foreach (DataRow dr in dt.Rows)
            {
                if(int.Parse(dr["Days to collect"].ToString()) > 0)
                {
                    valor = dr["No Control"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["Part"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["Description"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    table.AddCell(cell);

                    valor = dr["Quantity"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["Serial"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["Unit"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    table.AddCell(cell);

                    valor = dr["Weight"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["Section"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["Arrival Date"].ToString() + " " + dr["Time"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["Days In Warehouse"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                    valor = dr["Cost"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    table.AddCell(cell);

                    valor = dr["Days Free"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                    valor = dr["Days to collect"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                    valor = dr["Total Cost"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Border = Rectangle.RIGHT_BORDER;
                    table.AddCell(cell);
                    TotalGrand += float.Parse(dr["Total Cost"].ToString());
                }
            }
            valor = " ";
            cell = new PdfPCell(new Paragraph(valor, _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.TOP_BORDER;
            cell.Colspan = 14;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(valor, _standardFontD));
            cell.BorderWidth = 0;
            cell.Colspan = 14;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(cell);


            cell = new PdfPCell(new Paragraph(valor, _standardFontD));
            cell.BorderWidth = 0;
            cell.Colspan = 12;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("TOTAL: "+TotalGrand.ToString(), _standardFontD));
            cell.BorderWidth = 1;
            cell.Colspan = 2;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(cell);

            document.Add(table);
            document.Close();
            writer.Close();
            var pdf = mem.ToArray();
            return Convert.ToBase64String(pdf);
            //return document;
        }
    }
}