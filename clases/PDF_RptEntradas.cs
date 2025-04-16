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
    public class PDF_RptEntradas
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

            cell = new PdfPCell(new Paragraph("RECEIVING INVENTORY", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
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


            //int colorencabezado = 130;
            

            BaseColor colorNumeroControl = new BaseColor(255, 173, 47);
            BaseColor colorEncabezado = new BaseColor(173, 216, 230);

            colorNumeroControl = new BaseColor(240, 240, 240);
            colorEncabezado = new BaseColor(240, 240, 240);


            int totalProducts = 0;
            int totalQuantityRecieved = 0;
            int totalBundles = 0;
            HashSet<string> totalEntries = new HashSet<string>();
            HashSet<string> totalUniqueProducts = new HashSet<string>();


            foreach (DataRow dr in dt.Rows)
            {
                /*   PARTE 1    */

                if (kuser == "NIPPON")
                {
                    cell = new PdfPCell(new Paragraph("No Control", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = colorNumeroControl;
                    cell.BorderColorLeft = new BaseColor(130, 130, 130);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("FTZ", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = colorEncabezado;
                    cell.BorderColorLeft = new BaseColor(130, 130, 130);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }
                else
                {
                    cell = new PdfPCell(new Paragraph("No Control", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = colorNumeroControl;
                    
                    cell.BorderColorLeft = new BaseColor(130, 130, 130);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 2;
                    table.AddCell(cell);                    
                }

                

                cell = new PdfPCell(new Paragraph("Customer", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = colorEncabezado;
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Arrival Date", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = colorEncabezado;
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                if (kuser == "HESSEN")
                {
                    cell.Colspan = 2;
                }
                table.AddCell(cell);

                if(kuser != "HESSEN")
                {

                    cell = new PdfPCell(new Paragraph("Time", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = colorEncabezado;
                    cell.BorderColorLeft = new BaseColor(130, 130, 130);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                }
                


                cell = new PdfPCell(new Paragraph("Carrier", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = colorEncabezado;
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Trailer", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = colorEncabezado;
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                if (kuser == "NIPPON")
                {

                    valor = dr["No Control"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["FTZ"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }
                else
                {
                    valor = dr["No Control"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 2;
                    table.AddCell(cell);
                    
                }

                valor = dr["Customer"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                

                valor = dr["Arrival Date"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;

                if(kuser == "HESSEN")
                {
                    cell.Colspan = 2;
                }

                table.AddCell(cell);

                if(kuser != "HESSEN")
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
               /*   PARTE 2    */
                cell = new PdfPCell(new Paragraph("Part", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = colorEncabezado;
                cell.BorderColorLeft = new BaseColor(150, 150, 150);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                
                cell = new PdfPCell(new Paragraph("Quantity", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = colorEncabezado;
                cell.BorderColorLeft = new BaseColor(150, 150, 150);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Unit", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = colorEncabezado;
                cell.BorderColorLeft = new BaseColor(150, 150, 150);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Qty", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = colorEncabezado;
                cell.BorderColorLeft = new BaseColor(150, 150, 150);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Unit2", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = colorEncabezado;
                cell.BorderColorLeft = new BaseColor(150, 150, 150);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Weight", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = colorEncabezado;
                cell.BorderColorLeft = new BaseColor(150, 150, 150);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Section", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = colorEncabezado;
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
                    serie = "Invoice";
                }

                cell = new PdfPCell(new Paragraph(serie, _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = colorEncabezado;
                cell.BorderColorLeft = new BaseColor(180, 180, 180);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                if(kuser != "HESSEN")
                {
                    cell.Colspan = 2;


                }
                else
                {
                    cell.Colspan = 1;
                }

                table.AddCell(cell);


                if(kuser == "HESSEN")
                {
                    cell = new PdfPCell(new Paragraph("T-", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = colorEncabezado;
                    cell.BorderColorLeft = new BaseColor(180, 180, 180);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 1;
                    table.AddCell(cell);

                }
                




                


                

                cell = new PdfPCell(new Paragraph("BL", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = colorEncabezado;
                cell.BorderColorLeft = new BaseColor(180, 180, 180);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Colspan = 1;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("PO", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = colorEncabezado;
                cell.BorderColorLeft = new BaseColor(180, 180, 180);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Colspan = 1;
                table.AddCell(cell);

                if(kuser == "HESSEN")
                {
                    cell = new PdfPCell(new Paragraph("Total Etiquetas", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = colorEncabezado;
                    cell.BorderColorLeft = new BaseColor(180, 180, 180);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 1;
                    table.AddCell(cell);

                }

                cell = new PdfPCell(new Paragraph("Description", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = colorEncabezado;
                cell.BorderColorLeft = new BaseColor(180, 180, 180);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;

                if(kuser == "HESSEN")
                {
                    cell.Colspan = 2;

                }else if(kuser == "NIPPON")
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

                    valor = "Hazmat Code";
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 1;
                    table.AddCell(cell);

                }

                valor = dr[serie].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;

                if(kuser != "HESSEN")
                {

                    cell.Colspan = 2;

                }
                else
                {
                    cell.Colspan = 1;

                }


                table.AddCell(cell);

                if(kuser == "HESSEN")
                {
                    valor = dr["Pallet"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 1;
                    table.AddCell(cell);


                }

                valor = dr["BL"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Colspan = 1;
                table.AddCell(cell);

                valor = dr["PO"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Colspan = 1;
                table.AddCell(cell);

                if(kuser == "HESSEN")
                {
                    valor = dr["Total Etiquetas"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.Colspan = 1;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }

                valor = dr["Description"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;

                if(kuser == "HESSEN")
                {
                    cell.Colspan = 2;
                }else if(kuser == "NIPPON")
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

                    valor = dr["Hazmat Code"].ToString(); ;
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
                    cell.BackgroundColor = colorEncabezado;
                    cell.BorderColorLeft = new BaseColor(180, 180, 180);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 3;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("Customer Lot", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = colorEncabezado;
                    cell.BorderColorLeft = new BaseColor(180, 180, 180);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 4;
                    table.AddCell(cell);

                    valor = dr["Pallet Lot"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 3;
                    table.AddCell(cell);

                    valor = dr["Customer Lot"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 4;
                    table.AddCell(cell);



                    cell = new PdfPCell(new Paragraph("Lot", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = colorEncabezado;
                    cell.BorderColorLeft = new BaseColor(180, 180, 180);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    ///
                    cell = new PdfPCell(new Paragraph("Expiration Date", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = colorEncabezado;
                    cell.BorderColorLeft = new BaseColor(180, 180, 180);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("Slaughter Date", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = colorEncabezado;
                    cell.BorderColorLeft = new BaseColor(180, 180, 180);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("Quantity Withheld", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = colorEncabezado;
                    cell.BorderColorLeft = new BaseColor(180, 180, 180);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);


                    cell = new PdfPCell(new Paragraph("Withholding Code", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = colorEncabezado;
                    cell.BorderColorLeft = new BaseColor(180, 180, 180);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("Pack Date", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = colorEncabezado;
                    cell.BorderColorLeft = new BaseColor(180, 180, 180);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("Temperature", _standardFont));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = colorEncabezado;
                    cell.BorderColorLeft = new BaseColor(180, 180, 180);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                    ///


                    

                    valor = dr["Lot"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    
                    table.AddCell(cell);

                    valor = dr["Expiration Date"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    
                    table.AddCell(cell);

                    valor = dr["Slaughter Date"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    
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
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Colspan = 7;
                table.AddCell(cell);

                valor = "";
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Colspan = 7;
                table.AddCell(cell);

                totalProducts++;
                totalBundles += (int)dr["Qty"];
                totalQuantityRecieved += (int)dr["Quantity"];
                totalEntries.Add(dr["No Control"].ToString());
                totalUniqueProducts.Add(dr["Part"].ToString());



            }//end of loop
            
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

            cell = new PdfPCell(new Paragraph("Total Quantity recieved: ", _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(totalQuantityRecieved.ToString(), _standardFontD));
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