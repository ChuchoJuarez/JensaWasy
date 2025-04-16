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
    public class PDF_RptInventario
    {
        public static string GenerarReporte(string nomarch, TrazabilidadJansa.clases.Parametros parametros, DataTable dt)
        {

            Document document = new Document(PageSize.LETTER);
            document.SetPageSize(iTextSharp.text.PageSize.LETTER);
            var mem = new MemoryStream();
            string valor = "";
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            iTextSharp.text.Rectangle rec = new iTextSharp.text.Rectangle(612, 792);

            /*PageEventHelper pageEventHelper = new PageEventHelper();*/
           /* writer.PageEvent = pageEventHelper;*/

            document.Open();

            String kuser = System.Configuration.ConfigurationManager.AppSettings["kuser"];

            Font _standardFont = new Font(Font.FontFamily.COURIER, 7, Font.BOLD, BaseColor.BLACK);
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

            table = new PdfPTable(8);

            table.TotalWidth = document.PageSize.Width - 50;
            table.LockedWidth = true;
            table.SetWidthPercentage(new float[] { 12.5f, 12.5f, 12.5f, 12.5f, 12.5f, 12.5f, 12.5f,12.5f }, document.PageSize);

            int colorencabezado = 240;

            
            int totalProducts = 0;
            int totalCartones = 0;
            int totalBundles = 0;
            HashSet<string> totalEntries = new HashSet<string>();
            HashSet<string> totalUniqueProducts = new HashSet<string>();
            String spParteAlias = "Part";
            String spFecha_llegadaAlias = "Arrival Date";

            if (kuser == "NIPPON") {
                spParteAlias = "Customer Part";
            } else if(kuser == "MEXUS"){
                spFecha_llegadaAlias = "Received Day";

            }





            foreach (DataRow dr in dt.Rows)
            {
                /*   PARTE 1    */
                cell = new PdfPCell(new Paragraph("No Control", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph(spFecha_llegadaAlias, _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                if(kuser == "MEXUS" || kuser == "HESSEN")   
                    cell.Colspan = 2;

                table.AddCell(cell);

                if (kuser == "NIPPON")
                {
                    cell = new PdfPCell(new Paragraph("FTZ", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(130, 130, 130);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("Customer", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(130, 130, 130);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }
                else
                {
                    cell = new PdfPCell(new Paragraph("Customer", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(130, 130, 130);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 2;
                    table.AddCell(cell);
                }


                if (kuser != "MEXUS" && kuser != "HESSEN")
                {
                    cell = new PdfPCell(new Paragraph("Time", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(130, 130, 130);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }

                cell = new PdfPCell(new Paragraph("Carrier", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Trailer", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                if (kuser == "NIPPON")
                {

                    cell = new PdfPCell(new Paragraph(spParteAlias, _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(130, 130, 130);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }
                else
                {
                    cell = new PdfPCell(new Paragraph(spParteAlias, _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(130, 130, 130);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }

                valor = dr["No Control"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                valor = dr[spFecha_llegadaAlias].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;

                if (kuser == "MEXUS" || kuser == "HESSEN")
                    cell.Colspan = 2;

                table.AddCell(cell);

                if (kuser == "NIPPON")
                {
                    valor = dr["FTZ"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);


                    valor = dr["Customer"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                }
                else
                {

                    valor = dr["Customer"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 2;
                    table.AddCell(cell);

                }


                if (kuser != "MEXUS" && kuser != "HESSEN" )
                {
                    valor = dr["Time"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }
           

                    valor = dr["Carrier"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["Trailer"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);



                    if (kuser == "NIPPON")
                    {
                        valor = dr["Customer Part"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);
                    }
                    else
                    {

                        valor = dr["Part"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);


                    }


                    /*   PARTE 2    */

                    if (kuser == "NIPPON")
                    {
                        cell = new PdfPCell(new Paragraph("Supplier Part", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(150, 150, 150);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Quantity", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(150, 150, 150);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);
                    }
                    else
                    {
                        cell = new PdfPCell(new Paragraph("Quantity", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(150, 150, 150);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);
                    }



                    cell = new PdfPCell(new Paragraph("Unit", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(150, 150, 150);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("Qty", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(150, 150, 150);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("Unit2", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(150, 150, 150);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("Weight", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(150, 150, 150);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                    if (kuser == "NIPPON")
                    {
                        cell = new PdfPCell(new Paragraph("Section", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(150, 150, 150);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Status", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(150, 150, 150);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);


                        valor = dr["Supplier Part"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                        valor = dr["Quantity"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);
                    }
                    else if(kuser == "HESSEN")
                    {
                        cell = new PdfPCell(new Paragraph("Section", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(150, 150, 150);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 1;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Invoice", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(150, 150, 150);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 1;
                        table.AddCell(cell);

                        valor = dr["Quantity"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);

                    }
                    else
                    {
                        cell = new PdfPCell(new Paragraph("Section", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(150, 150, 150);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);

                        valor = dr["Quantity"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);
                    }
                    valor = dr["Unit"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["Qty"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["Unit2"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["Weight"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);




                    /*   PARTE 3    */

                    if (kuser == "NIPPON")
                    {

                        valor = dr["Section"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                        valor = dr["Status"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Serial", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Master Skid Number", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);
                    }
                    else if(kuser == "HESSEN")
                    {
                        valor = dr["Section"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 1;
                        table.AddCell(cell);

                       

                        valor = dr["Invoice"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 1;
                        table.AddCell(cell);

                        



                        cell = new PdfPCell(new Paragraph("OF", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 1;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("PO", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 1;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("T-", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 1;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Total Etiquetas", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 1;
                        table.AddCell(cell);
                }
                    else
                    {
                        valor = dr["Section"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Serial", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 4;
                        table.AddCell(cell);
                    }

                    cell = new PdfPCell(new Paragraph("Description", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(180, 180, 180);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 2;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("Days in Warehouse", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(180, 180, 180);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;


                    

                    if(kuser == "NIPPON")
                    {
                        cell.Colspan = 1;
                    }
                    else
                    {
                        cell.Colspan = 2;
                    }

                    table.AddCell(cell);


                    if(kuser == "NIPPON")
                    {

                        cell = new PdfPCell(new Paragraph("Hazmat Code", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 1;
                        table.AddCell(cell);


                    }


                    if (kuser == "NIPPON")
                    {
                        valor = dr["Serial"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);

                        valor = dr["Master Skid Number"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);
                    }
                    else if(kuser == "HESSEN")
                    {
                       // cell = new PdfPCell(new Paragraph("NEW VALUE", _standardFont));

                        valor = dr["OF"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));

                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 1;
                        table.AddCell(cell);

                      

                        valor = dr["PO"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));

                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 1;
                        table.AddCell(cell);

                        

                        valor = dr["Pallet"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));

                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 1;
                        table.AddCell(cell);

                       


                        valor = dr["Total Etiquetas"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));

                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 1;
                        table.AddCell(cell);
                    }
                    else
                    {


                        valor = dr["Serial"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 4;
                        table.AddCell(cell);
                    }


                    valor = dr["Description"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 2;
                    table.AddCell(cell);

                    valor = dr["Days In Warehouse"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;

                if(kuser == "NIPPON")
                {
                    cell.Colspan = 1;

                }
                else
                {

                    cell.Colspan = 2;

                }
                    table.AddCell(cell);


                


                    if (kuser == "NIPPON")
                    {

                        valor = dr["Hazmat Code"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 1;
                        table.AddCell(cell);


                    }


                


                    if (kuser == "LAREDO")
                    {


                        cell = new PdfPCell(new Paragraph("Pallet Lot", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 4;
                        table.AddCell(cell);


                        cell = new PdfPCell(new Paragraph("Customer Lot", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Lot", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);

                        valor = dr["Pallet Lot"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 4;
                        table.AddCell(cell);

                        valor = dr["Customer Lot"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);

                        valor = dr["Lot"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Expiration Date", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        // cell.BackgroundColor = colorEncabezado;
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Slaughter Date", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        //cell.BackgroundColor = colorEncabezado;
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Quantity Withheld", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        // cell.BackgroundColor = colorEncabezado;
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);


                        cell = new PdfPCell(new Paragraph("Withholding Code", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        // cell.BackgroundColor = colorEncabezado;
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;

                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Pack Date", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        //cell.BackgroundColor = colorEncabezado;
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;

                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Temperature", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        // cell.BackgroundColor = colorEncabezado;
                        cell.BorderColorLeft = new BaseColor(180, 180, 180);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);


                        valor = dr["Expiration Date"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);

                        valor = dr["Slaughter Date"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        table.AddCell(cell);

                        valor = dr["Quantity Withheld"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);


                        valor = dr["Withholding Code"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                        valor = dr["Lot"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                        valor = dr["Temperature"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);





                    }





                    valor = "";
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Border = Rectangle.NO_BORDER;
                    cell.Colspan = 8;
                    table.AddCell(cell);



                    valor = "";
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Border = Rectangle.NO_BORDER;
                    cell.Colspan = 8;
                    table.AddCell(cell);

                    totalProducts++;
                   // totalBundles += (int)dr["Qty"];
                   // totalCartones += (int)dr["Quantity"];
                    totalEntries.Add(dr["No Control"].ToString());



                    totalUniqueProducts.Add(dr[spParteAlias].ToString());

                }// end of loop

            valor = " ";
            cell = new PdfPCell(new Paragraph(valor, _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.TOP_BORDER;
            cell.Colspan = 14;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Total Entries: ", _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(totalEntries.Count.ToString(), _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            cell.Colspan = 2;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Total Cartones: ", _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(totalCartones.ToString(), _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            cell.Colspan = 10;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Total Products: ", _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(totalProducts.ToString(), _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            cell.Colspan = 2;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Total Distinct Products: ", _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(totalUniqueProducts.Count.ToString(), _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            cell.Colspan = 10;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Total Bundles: ", _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(totalBundles.ToString(), _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            cell.Colspan = 13;
            table.AddCell(cell);


            document.Add(table);
            document.Close();
            writer.Close();
            var pdf = mem.ToArray();
            return Convert.ToBase64String(pdf);

        }
    }
}