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
    public class PDF_CostoXControl
    {
        static float TotalMax = 0;
        public static string GenerarReporte(string nomarch, TrazabilidadJansa.clases.Parametros parametros,
            DataTable dtEntrada, DataTable dtSalida, DataTable Cliente, string Entrada, string Salida)
        {
            TotalMax = 0;
            Document document = new Document(PageSize.LETTER);
            string valor = "";
            var mem = new MemoryStream();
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

            cell = new PdfPCell(new Paragraph("COST CONTROL REPORT", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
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
            valor = Cliente.Rows[0]["nom"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            valor = Cliente.Rows[0]["Dir"].ToString().ToUpper() + " " + Cliente.Rows[0]["Dir2"].ToString().ToUpper() + " " + Cliente.Rows[0]["Cd"].ToString().ToUpper() +
               " " + Cliente.Rows[0]["Edo"].ToString().ToUpper() + " " + Cliente.Rows[0]["Pais"].ToString().ToUpper()
               + " ZIP: " + Cliente.Rows[0]["CP"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = Cliente.Rows[0]["Tel"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph("PH. " + valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = Cliente.Rows[0]["RFC"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph("RFC: " + valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("\n", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            //document.Add(table);

            if (dtEntrada.Rows.Count > 0)
            {
                cell = new PdfPCell(new Paragraph("ARRIVAL CHARGES", FontFactory.GetFont(FontFactory.COURIER, 12, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph(Entrada, FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
                cell.BorderWidth = 1;
                cell.BackgroundColor = new BaseColor(192, 192, 192);
                cell.BorderColorLeft = new BaseColor(192, 192, 192);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph("\n", _standardFont));
                cell.Border = 0;
                table.AddCell(cell);

                cell = new PdfPCell(GenTablaCargos(dtEntrada, document));
                cell.Border = 0;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph("\n", _standardFont));
                cell.Border = 0;
                table.AddCell(cell);
                //document.Add(table);

            }
            if (dtSalida.Rows.Count > 0)
            {
                cell = new PdfPCell(new Paragraph("DISPATCH CHARGES", FontFactory.GetFont(FontFactory.COURIER, 12, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph(Salida, FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
                cell.BorderWidth = 1;
                cell.BackgroundColor = new BaseColor(192, 192, 192);
                cell.BorderColorLeft = new BaseColor(192, 192, 192);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph("\n", _standardFont));
                cell.Border = 0;
                table.AddCell(cell);

                cell = new PdfPCell(GenTablaCargos(dtSalida, document));
                cell.Border = 0;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph("\n", _standardFont));
                cell.Border = 0;
                table.AddCell(cell);
               
            }
            cell = new PdfPCell(new Paragraph("\n Total Charges "+TotalMax.ToString(), _standardFont));
            cell.Border = Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;

            table.AddCell(cell);
            document.Add(table);
            document.Close();
            writer.Close();

            var pdf = mem.ToArray();
            return Convert.ToBase64String(pdf);
        }
        public static PdfPTable GenTablaCargos(DataTable Dt, Document d)
        {
            Font _standardFontD = new Font(Font.FontFamily.COURIER, 8, Font.NORMAL, BaseColor.BLACK);
            PdfPTable table = new PdfPTable(7);
            table.TotalWidth = d.PageSize.Width - 100;
            table.LockedWidth = true;
            table.SetWidthPercentage(new float[] { 25f, 55f, 35f, 35f, 45f, 45f, 35f }, d.PageSize);
            PdfPCell cell;
            cell = new PdfPCell(new Paragraph("CODE", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER | Rectangle.LEFT_BORDER ;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("CHARGE", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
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

            cell = new PdfPCell(new Paragraph("QTY", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("RESPONSIBLE", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.Colspan = 2;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
          
            cell = new PdfPCell(new Paragraph("TOTAL", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER; 
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            float TotalGrand = 0;
            string valor = "";
            foreach (DataRow dr in Dt.Rows)
            {
            
                valor = dr["Codigo"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                valor = dr["Concepto"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                valor = dr["Costo"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                valor = dr["Cantidad"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                valor = dr["Responsable"].ToString();
                string Rs = "";
                switch (valor)
                {
                    case "1":
                        Rs = "Customer";
                        break;
                    case "2":
                        Rs = "Supplier";
                        break;
                    case "3":
                        Rs = "Forwarding";
                        break;
                    default:
                        break;
                }
                cell = new PdfPCell(new Paragraph(Rs, _standardFontD));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                valor = dr["Para"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                valor = dr["Total"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Border = Rectangle.RIGHT_BORDER;
                table.AddCell(cell);
                TotalGrand += float.Parse(dr["Total"].ToString());
            }
            cell = new PdfPCell(new Paragraph("TOTAL: " + TotalGrand.ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.BLACK)));
            cell.BorderWidth = 1;
            cell.Colspan = 7;
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            table.AddCell(cell);
            TotalMax += TotalGrand;
            return table;
        }
    }
}