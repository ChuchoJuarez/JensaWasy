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
    public class PDF_PickList
    {
        public static string GenerarReporte(string nomarch, TrazabilidadJansa.clases.EntradaBodega parametros, DataTable dt)
        {
            Document document = new Document(PageSize.LETTER_LANDSCAPE.Rotate());
            string valor = "";
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);

            /*PageEventHelper pageEventHelper = new PageEventHelper();*/
           /* writer.PageEvent = pageEventHelper;*/

            document.Open();

            Font _standardFont = new Font(Font.FontFamily.COURIER, 8, Font.NORMAL, BaseColor.BLACK);
            Font _standardFont2 = new Font(Font.FontFamily.COURIER, 8, Font.BOLD, BaseColor.BLACK);
            PdfPTable table = new PdfPTable(1);
            PdfPCell cell = new PdfPCell();         

            HeaderPDF EmpresaData = new HeaderPDF();
            document.Add(EmpresaData.HeaderEmpresa(parametros.bodegaId.ToString(), document));

            cell = new PdfPCell(new Paragraph("PICK LIST", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            cell.Colspan = 3;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);


            document.Add(table);
            
            table = new PdfPTable(11);
            table.TotalWidth = document.PageSize.Width - 50;
            table.LockedWidth = true;
            table.SetWidthPercentage(new float[] { 20f, 18f, 3f, 10f, 15f, 15f, 11f, 20f, 3f, 8f, 18f }, document.PageSize);

           

            cell = new PdfPCell(new Paragraph("NO CONTROL:", _standardFont2));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[0].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("DATE:", _standardFont2));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[1].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("HOUR:", _standardFont2));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[2].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            cell.Colspan = 3;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("CUSTOMER:", _standardFont2));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[3].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            cell.Colspan = 4;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border =0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[4].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            cell.Colspan = 4;
            table.AddCell(cell);
            // REFERENCE
            cell = new PdfPCell(new Paragraph("REFERENCE:", _standardFont2));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[26].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 9, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 10;
            table.AddCell(cell);            

           
            //
            cell = new PdfPCell(new Paragraph("TRAILER:", _standardFont2));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[7].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border =0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("SEALS:", _standardFont2));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[8].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border =0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[5].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[6].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("SHIP TO:", _standardFont2));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[19].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, _standardFont));
            cell.Border = 0;
            cell.Colspan = 10;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("SPECIAL INSTRUCTIONS:", _standardFont2));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[20].ToString();
            cell = new PdfPCell(new Paragraph(valor, _standardFont));
            cell.Border = 0;
            cell.Colspan = 10;
            table.AddCell(cell);



            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 12, Font.NORMAL)));
            cell.Border = 0;
            cell.Colspan = 22;
            table.AddCell(cell);

            document.Add(table);


            table = new PdfPTable(11);

            table.TotalWidth = document.PageSize.Width - 50;
            table.LockedWidth = true;

            table.SetWidthPercentage(new float[] { 2f, 80f, 18f, 30f, 40f, 20f, 20f, 15f, 15f, 15f, 2f }, document.PageSize);


            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.BorderWidthLeft = 0.75f;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            /*   cell = new PdfPCell(new Paragraph("ORDER NUMBER", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
               cell.BorderWidth = 0;
               cell.BorderWidthTop = 0.75f;
               cell.BackgroundColor = new BaseColor(192, 192, 192);
               cell.HorizontalAlignment = Element.ALIGN_CENTER;
               table.AddCell(cell);*/

            cell = new PdfPCell(new Paragraph("# Part", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.BLACK)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Qty", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.BLACK)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Serial", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.BLACK)));

            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("Description", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.BLACK)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Unit", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.BLACK)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Weight (Lbs)", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.BLACK)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Unit Bundle", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.BLACK)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Qty Bundle", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.BLACK)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Section", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.BLACK)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            


            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.BLACK)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderWidthRight = 0.75f;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            //llenar tabla
            foreach (DataRow dr in dt.Rows)
            {
                cell = new PdfPCell(new Paragraph("", _standardFont));
                cell.Border = 0;

                cell.Colspan = 11;
                cell.BorderWidthLeft = 0.75f;
                cell.BorderWidthRight = 0.75f;
                table.AddCell(cell);

                /* cell = new PdfPCell(new Paragraph("", _standardFont));
                 cell.BorderWidth = 0;
                 cell.BorderWidthLeft = 0.75f;
                 cell.HorizontalAlignment = Element.ALIGN_CENTER;
                 table.AddCell(cell);*/

                //TRACKING
                // valor = dr.ItemArray[12].ToString();
                valor = "";
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.Border = 0;
                cell.BorderWidthLeft = 0.75f;
                //cell.BorderWidthLeft = 0.75f;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                //PART NUM


                BarcodeQRCode qrCode = new BarcodeQRCode(dr.ItemArray[10].ToString().ToUpper().ToUpper(), 100, 100, null);
                Image imgQr = qrCode.GetImage();
                imgQr.ScaleAbsolute(35f, 35f); // Tamaño ajustado para QR
                cell = new PdfPCell(imgQr);
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);


                //QUANTITY
                valor = dr.ItemArray[13].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                //SERIAL
                valor = dr.ItemArray[9].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                //DESCRIPTION
                valor = dr.ItemArray[11].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                //UNIT
                valor = dr.ItemArray[14].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                //WEIGHT
                valor = dr.ItemArray[15].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                //UNIT BUNDLE
                valor = dr.ItemArray[16].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                //QTY BUNDLE
                valor = dr.ItemArray[17].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                //SECTION
                valor = dr.ItemArray[18].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                //
                cell = new PdfPCell(new Paragraph("", _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.BorderWidthRight = 0.75f;
                table.AddCell(cell);


                cell = new PdfPCell(new Paragraph("", _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.BorderWidthBottom = 0.75f;
                cell.BorderWidthRight = 0.75f;
                cell.BorderWidthLeft = 0.75f;
                cell.Colspan = 11;


                table.AddCell(cell);
                


            }//end of loop



            int indexTotal = 23;

            
            

            cell = new PdfPCell(new Paragraph("TOTAL : " + dt.Rows[0].ItemArray[indexTotal].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.BLACK)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderWidthBottom = 0.75f;
            cell.BorderWidthLeft = 0.75f;
            cell.BorderWidthRight = 0.75f;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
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