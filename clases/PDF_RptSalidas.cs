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
    public class PDF_RptSalidas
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

            cell = new PdfPCell(new Paragraph("SHIPPING INVENTORY", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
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

            table = new PdfPTable(7);

            table.TotalWidth = document.PageSize.Width - 50;
            table.LockedWidth = true;
            table.SetWidthPercentage(new float[] { 12.5f, 12.5f, 12.5f, 12.5f, 12.5f, 12.5f, 12.5f }, document.PageSize);

            int colorencabezado = 240;

            int totalProducts = 0;
            int totalCartones = 0;
            int totalBundles = 0;
            HashSet<string> totalDispatches = new HashSet<string>();
            HashSet<string> totalUniqueProducts = new HashSet<string>();

            foreach (DataRow dr in dt.Rows)
            {
                /*   PARTE 1    */
                cell = new PdfPCell(new Paragraph("No Control", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                if (kuser == "NIPPON")
                {
                    cell = new PdfPCell(new Paragraph("FTZ", _standardFont));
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
                    table.AddCell(cell);
                }

                cell = new PdfPCell(new Paragraph("Status", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Date", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Load Order", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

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

                valor = dr["No Control"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                if (kuser == "NIPPON")
                {

                    valor = dr["FTZ"].ToString();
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
                    table.AddCell(cell);
                }

                valor = dr["Status"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);


                valor = dr["Date"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                valor = dr["Load Order"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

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
                /*   PARTE 2    */
                cell = new PdfPCell(new Paragraph("Part", _standardFont));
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

                cell = new PdfPCell(new Paragraph("Section", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                cell.BorderColorLeft = new BaseColor(150, 150, 150);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                valor = dr["Part"].ToString();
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


                valor = dr["Section"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Colspan = 3;
                table.AddCell(cell);
                /*   PARTE 3    */


                string serie = "Serial";
                if(kuser == "HESSEN")
                {
                    serie = "PO";
                }


                cell = new PdfPCell(new Paragraph(serie, _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                cell.BorderColorLeft = new BaseColor(180, 180, 180);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                

                if(kuser == "HESSEN")
                {
                    cell.Colspan = 1;

                }
                else
                {
                    cell.Colspan = 2;
                }

                table.AddCell(cell);


                if(kuser == "HESSEN")
                {

                    cell = new PdfPCell(new Paragraph("OF", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(130, 130, 130);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }

                cell = new PdfPCell(new Paragraph("#Pallet", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                cell.BorderColorLeft = new BaseColor(180, 180, 180);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;

                if (kuser == "HESSEN")
                {
                    cell.Colspan = 1;

                }
                else
                {
                    cell.Colspan = 2;
                }


                table.AddCell(cell);

                if (kuser == "HESSEN")
                {

                    cell = new PdfPCell(new Paragraph("T-", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(130, 130, 130);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }

                if (kuser == "HESSEN")
                {

                    cell = new PdfPCell(new Paragraph("Total Etiquetas", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(130, 130, 130);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }

                cell = new PdfPCell(new Paragraph("Description", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                cell.BorderColorLeft = new BaseColor(180, 180, 180);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;

                if (kuser == "HESSEN")
                {
                    cell.Colspan = 2;

                }
                else if (kuser == "NIPPON")
                {
                    cell.Colspan = 2;
                }
                else
                {
                    cell.Colspan = 3;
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

                valor = dr[serie].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;

                if (kuser == "HESSEN")
                {
                    cell.Colspan = 1;

                }
                else
                {
                    cell.Colspan = 2;
                }

                table.AddCell(cell);

                if (kuser == "HESSEN")
                {

                    

                    valor = dr["OF"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));

                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(130, 130, 130);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }

                valor = dr["#Pallet"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;

                if (kuser == "HESSEN")
                {
                    cell.Colspan = 1;

                }
                else
                {
                    cell.Colspan = 2;
                }

                table.AddCell(cell);

                if (kuser == "HESSEN")
                {

                    

                    valor = dr["Pallet"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));

                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(130, 130, 130);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }

                if (kuser == "HESSEN")
                {


                    valor = dr["Total Etiquetas"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));

                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(130, 130, 130);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }

                valor = dr["Description"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;

                if (kuser == "HESSEN")
                {
                    cell.Colspan = 2;

                }
                else if(kuser == "NIPPON")
                {
                    cell.Colspan = 2;
                }
                else
                {
                    cell.Colspan = 3;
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
                    cell = new PdfPCell(new Paragraph("Lot", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(180, 180, 180);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 2;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("Customer Lot", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(180, 180, 180);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 2;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("Pallet Lot", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(colorencabezado, colorencabezado, colorencabezado);
                    cell.BorderColorLeft = new BaseColor(180, 180, 180);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 3;
                    table.AddCell(cell);

                    valor = dr["Lot"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 2;
                    table.AddCell(cell);

                    valor = dr["Customer Lot"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 2;
                    table.AddCell(cell);

                    valor = dr["Pallet Lot"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 3;
                    table.AddCell(cell);


                }



                valor = "";
                cell = new PdfPCell(new Paragraph(valor));
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Border = Rectangle.NO_BORDER;
                cell.Colspan = 7;
                table.AddCell(cell);

                valor = "";
                cell = new PdfPCell(new Paragraph(valor));
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Border = Rectangle.NO_BORDER;
                cell.Colspan = 7;
                table.AddCell(cell);


                totalProducts++;
                totalBundles += (int)dr["Qty"];
                totalCartones += (int)dr["Quantity"];
                totalDispatches.Add(dr["No Control"].ToString());
                totalUniqueProducts.Add(dr["Part"].ToString());




            }//end of loop

            valor = " ";
            cell = new PdfPCell(new Paragraph(valor, _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.TOP_BORDER;
            cell.Colspan = 14;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Total Dispatches: ", _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(totalDispatches.Count.ToString(), _standardFontD));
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