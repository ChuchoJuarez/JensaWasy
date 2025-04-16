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
    public class PDF_RptSimplified
    {
        public static string GenerarReporte(string nomarch, TrazabilidadJansa.clases.Parametros parametros, DataTable dt)
        {

            Document document = new Document(PageSize.LETTER);
            document.SetPageSize(iTextSharp.text.PageSize.LETTER);
            var mem = new MemoryStream();
            string valor = "";
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            iTextSharp.text.Rectangle rec = new iTextSharp.text.Rectangle(612, 792);
            document.Open();

            Font _standardFont = new Font(Font.FontFamily.COURIER, 7, Font.BOLD, BaseColor.WHITE);
            Font _standardFontD = new Font(Font.FontFamily.COURIER, 7, Font.NORMAL, BaseColor.BLACK);
            PdfPTable table = new PdfPTable(1);
            table.TotalWidth = 100;
            PdfPCell cell = new PdfPCell();

            HeaderPDF EmpresaData = new HeaderPDF();
            document.Add(EmpresaData.HeaderEmpresa(parametros.StrBodega, document));

            cell = new PdfPCell(new Paragraph("CURRENT INVENTORY", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("FROM: " + parametros.StrFechaInicio + " TO: " + parametros.StrFechaFinal, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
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

            cell = new PdfPCell(new Paragraph(parametros.StrReferencia.ToString().ToUpper(), FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 3;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 3;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            document.Add(table);

            table = new PdfPTable(6);

            table.TotalWidth = document.PageSize.Width - 50;
            table.LockedWidth = true;
            table.SetWidthPercentage(new float[] { 60f, 80f, 55f, 25f, 55f, 25f }, document.PageSize);

            cell = new PdfPCell(new Paragraph("Part", _standardFont));
            cell.Border = Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Description", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Quantity", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Unit", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Qty", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Unit2", _standardFont));
            cell.Border = Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            int total1 = 0;
            int total2 = 0;

            foreach (DataRow dr in dt.Rows)
            {
                valor = dr["Part"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                valor = dr["Description"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                valor = dr["Quantity"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                total1 = total1 + int.Parse(dr["Quantity"].ToString());

                valor = dr["Unit"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                valor = dr["Qty"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                total2 = total2 + int.Parse(dr["Qty"].ToString());

                valor = dr["Unit2"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
            }

            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Total", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Total", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(total1.ToString(), _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(total2.ToString(), _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER;
            cell.BackgroundColor = new BaseColor(130, 130, 130);
            cell.BorderColorLeft = new BaseColor(130, 130, 130);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            valor = " ";
            cell = new PdfPCell(new Paragraph(valor, _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.TOP_BORDER;
            cell.Colspan = 14;
            table.AddCell(cell);

            document.Add(table);
            document.Close();
            writer.Close();
            var pdf = mem.ToArray();
            return Convert.ToBase64String(pdf);

        }
    }
}