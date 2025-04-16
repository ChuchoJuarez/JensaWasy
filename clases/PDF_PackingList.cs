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
    public class PDF_PackingList
    {
        public static string GenerarReporte(string nomarch, TrazabilidadJansa.clases.EntradaBodega parametros, DataTable dt)
        {
            String kuser = System.Configuration.ConfigurationManager.AppSettings["kuser"];

            Document document = new Document(PageSize.LETTER);
            string valor = "";
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            iTextSharp.text.Rectangle rec = new iTextSharp.text.Rectangle(612, 792);

            /*PageEventHelper pageEventHelper = new PageEventHelper();*/
           /* writer.PageEvent = pageEventHelper;*/

            document.Open();

            Font _standardFont = new Font(Font.FontFamily.COURIER, 10, Font.BOLD, BaseColor.BLACK);
            Font _standardFontD = new Font(Font.FontFamily.COURIER, 8, Font.NORMAL, BaseColor.BLACK);
            PdfPTable table = new PdfPTable(1);
            table.TotalWidth = 100;
            PdfPCell cell = new PdfPCell();

            HeaderPDF EmpresaData = new HeaderPDF();
            document.Add(EmpresaData.HeaderEmpresa(parametros.bodegaId.ToString(), document));

            if (kuser == "NIPPON")
            {
                cell = new PdfPCell(new Paragraph("MASTER SKID NUMBER", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
            }
            else
            {
                cell = new PdfPCell(new Paragraph("PACKING LIST", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
            }
            

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 3;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            document.Add(table);

            table = new PdfPTable(4);
            //table.TotalWidth = document.PageSize.Width;
            table.WidthPercentage = 100;
            // table.LockedWidth = true;
            // table.SetWidthPercentage(new float[] { 20f, 18f, 3f, 10f, 20f, 3f, 15f, 20f, 3f, 10f, 20f }, document.PageSize);

            cell = new PdfPCell(new Paragraph("NO CONTROL:", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["no_control"].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("DATE:", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["FechaS"].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("REFERENCE:", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["ReferenciaS"].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            valor = "";
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);


            document.Add(table);
            table = new PdfPTable(1);
            table.WidthPercentage = 100;
            
            cell = new PdfPCell(new Paragraph("ORIGIN:", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["Cliente"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["Origen"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("SHIP TO:", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);
            valor = dt.Rows[0]["Consig"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["Destino"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            valor = dt.Rows[0]["DestinoCD"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);


            cell = new PdfPCell(new Paragraph("CARRIER:", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);
            valor = dt.Rows[0]["Linea"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            document.Add(table);
            table = new PdfPTable(6);
            table.WidthPercentage = 100;
            cell = new PdfPCell(new Paragraph("TRAILER:", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["caja"].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);


            cell = new PdfPCell(new Paragraph("SEALS:", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["sellos"].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("VEHICLE #:", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["placas"].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            document.Add(table);
            table = new PdfPTable(1);
            table.WidthPercentage = 100;
            cell = new PdfPCell(new Paragraph("SPECIAL INSTRUCTIONS:", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);
            valor = dt.Rows[0]["especial_instructions"].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            cell.Colspan = 10;
            table.AddCell(cell);


            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);


            document.Add(table);


            if(kuser == "LAREDO")
                table = new PdfPTable(9);
            else
                table = new PdfPTable(6);
           

            table.TotalWidth = document.PageSize.Width - 50;
            table.LockedWidth = true;

            if(kuser == "LAREDO")                       //10 + 5 + 15 + 5 + 5 = 40
                table.SetWidthPercentage(new float[] { 20f, 20f, 40f, 20f, 20f, 20f, 20f, 10f, 15f }, document.PageSize);
            else
                table.SetWidthPercentage(new float[] { 30f, 20f, 60f, 30f, 25f, 25f }, document.PageSize);

        



            cell = new PdfPCell(new Paragraph("PART NUM", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border =Rectangle.LEFT_BORDER |  Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(192,192,192);
            cell.BorderColorLeft = new BaseColor(192,192,192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("QUANTITY", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BackgroundColor = new BaseColor(192,192,192);
            cell.BorderColorLeft = new BaseColor(192,192,192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);           
            cell = new PdfPCell(new Paragraph("DESCRIPTION", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BorderColorLeft = new BaseColor(192,192,192);
            cell.BackgroundColor = new BaseColor(192,192,192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("UNIT", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BorderColorLeft = new BaseColor(192,192,192);
            cell.BackgroundColor = new BaseColor(192,192,192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("WEIGHT (LBS)", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.BorderColorLeft = new BaseColor(192,192,192);
            cell.BackgroundColor = new BaseColor(192,192,192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            if (kuser == "LAREDO")
            {

                cell = new PdfPCell(new Paragraph("PALLET LOT", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                cell.Border = Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(192, 192, 192);
                cell.BackgroundColor = new BaseColor(192, 192, 192);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("CUSTOMER LOT", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                cell.Border = Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(192, 192, 192);
                cell.BackgroundColor = new BaseColor(192, 192, 192);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("LOT", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                cell.Border = Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(192, 192, 192);
                cell.BackgroundColor = new BaseColor(192, 192, 192);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);


            }
            
            if(kuser == "MEXUS")
            {

                cell = new PdfPCell(new Paragraph("Quantity Bundle", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                cell.Border = Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(192, 192, 192);
                cell.BackgroundColor = new BaseColor(192, 192, 192);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
            }
            else
            {
                cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                cell.Border = Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(192, 192, 192);
                cell.BackgroundColor = new BaseColor(192, 192, 192);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
            }

            

            //llenar tabla
            string PalletActual = "";
            foreach (DataRow dr in dt.Rows)
            {
                if (PalletActual != dr["no_pallet"].ToString())
                {
                    /*   Barcode39 cbRef = new Barcode39();
                       cbRef.Code = dr["no_pallet"].ToString();
                       cbRef.Font = null;
                       Image imgcRef = cbRef.CreateImageWithBarcode(writer.DirectContent, null, null);
                       imgcRef.ScaleAbsolute(60f, 15f);
                        cell = new PdfPCell(imgcRef);
                    cell.Border = Rectangle.RIGHT_BORDER| Rectangle.LEFT_BORDER;
                    cell.Colspan = 6;
                    cell.BackgroundColor = new iTextSharp.text.BaseColor(208, 214, 218);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);  
                     
                     */
                    cell = new PdfPCell(new Paragraph(dr["TBulto"].ToString().Trim()+": " +dr["no_pallet"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                    cell.Border = Rectangle.RIGHT_BORDER | Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER;

                    if(kuser == "LAREDO")
                        cell.Colspan = 9;
                    else
                        cell.Colspan = 6;

                   // cell.BorderColorLeft = new BaseColor(192, 192, 192);
                    cell.BackgroundColor = new BaseColor(192, 192, 192);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    PalletActual = dr["no_pallet"].ToString();

                }
             

                valor = dr["no_parte"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                valor = dr["cantidad_Salida"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                valor = dr["descripcion"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);            

                valor = dr["DESCB"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                valor = dr["peso"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);



                if(kuser == "LAREDO")
                {
                    valor = dr["lote_tarima"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["lote_cliente"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["lote"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }

                if(kuser == "MEXUS")
                {
                    valor = dr["cantidad_bulto"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.RIGHT_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }
                else
                {

                    cell = new PdfPCell(new Paragraph("", _standardFontD));
                    cell.Border = Rectangle.RIGHT_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);               

                }
           
            }

            cell = new PdfPCell(new Paragraph("TOTAL: "+ dt.Rows[0]["TotalC"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.LEFT_BORDER;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;

            if (kuser == "LAREDO")
                cell.Colspan = 9;
            else
                cell.Colspan = 7;



            table.AddCell(cell);
            document.Add(table);

            document.Close();
            writer.Close();

            var pdf = mem.ToArray();
            return Convert.ToBase64String(pdf);
        }
    }
}