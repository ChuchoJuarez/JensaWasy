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
    public class PDF_PackinSlip
    {
        public static string GenerarReporte(string nomarch, TrazabilidadJansa.clases.EntradaBodega parametros, DataTable dt)
        {

            Document document = new Document(PageSize.LETTER.Rotate());
            string valor = "";
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            iTextSharp.text.Rectangle rec = new iTextSharp.text.Rectangle(612, 792);

            /*PageEventHelper pageEventHelper = new PageEventHelper();*/
           /* writer.PageEvent = pageEventHelper;*/

            document.Open();

            Font _standardFont = new Font(Font.FontFamily.COURIER, 8, Font.NORMAL, BaseColor.BLACK);
            PdfPCell cell = new PdfPCell();
            Font _standardFontD = new Font(Font.FontFamily.COURIER, 8, Font.NORMAL, BaseColor.BLACK);
            PdfPTable table = new PdfPTable(1);
            table.TotalWidth = 100;

          

            HeaderPDF EmpresaData = new HeaderPDF();
            document.Add(EmpresaData.HeaderEmpresa(parametros.bodegaId.ToString(), document));

            cell = new PdfPCell(new Paragraph("Report Date: " + dt.Rows[0].ItemArray[0].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            table.AddCell(cell); ;

            cell = new PdfPCell(new Paragraph("Packing Slip", FontFactory.GetFont(FontFactory.COURIER, 10, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(dt.Rows[0].ItemArray[1].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);


            BarcodeQRCode qrCode = new BarcodeQRCode(dt.Rows[0].ItemArray[23].ToString().ToUpper(), 100, 100, null);
            Image imgQr = qrCode.GetImage();
            imgQr.ScaleAbsolute(50f, 50f); // Tamaño ajustado para QR
            cell = new PdfPCell(imgQr);
            cell.Border = Rectangle.NO_BORDER;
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
            table.SetWidthPercentage(new float[] { 40f, 30f, 10f, 30f, 60f, 10f, 20f, 80f }, document.PageSize);

            cell = new PdfPCell(new Paragraph("SHIP TO:", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[2].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("BILL TO:", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[3].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("SHIP FROM:", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[4].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 7;
            table.AddCell(cell);

            valor = dt.Rows[0].ItemArray[5].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("SHIP DATE:", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[6].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("FOB:", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[7].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 3;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("SHIP METHOD:", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[8].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("FREIGHT TERMS:", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[9].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 3;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("TRACKING NUMBER:", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[10].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("TAX NUMBER:", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0].ItemArray[11].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 11;
            table.AddCell(cell);

            valor = dt.Rows[0].ItemArray[12].ToString();
            cell = new PdfPCell(new Paragraph(valor, _standardFont));
            cell.Border = 0;
            cell.Colspan = 8;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 16;
            table.AddCell(cell);

            document.Add(table);

            table = new PdfPTable(12);

            table.TotalWidth = document.PageSize.Width - 50;
            table.LockedWidth = true;
            table.SetWidthPercentage(new float[] { 2f, 10f, 10f, 40f, 40f, 60f, 30f, 20f, 15f, 20F, 15F, 2f }, document.PageSize);

            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BackgroundColor = new BaseColor(36, 113, 163);
            cell.BorderWidthLeft = 0.75f;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("QTY", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BackgroundColor = new BaseColor(36, 113, 163);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("UOM", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BackgroundColor = new BaseColor(36, 113, 163);
            cell.BorderColorLeft = new BaseColor(36, 113, 163);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("ITEM NUMBER", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BackgroundColor = new BaseColor(36, 113, 163);
            cell.BorderColorLeft = new BaseColor(36, 113, 163);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("CUSTOMER ITEM NUMBER", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(36, 113, 163);
            cell.BackgroundColor = new BaseColor(36, 113, 163);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("ITEM DESCRIPTION", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(36, 113, 163);
            cell.BackgroundColor = new BaseColor(36, 113, 163);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("SERIAL NUMBER", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(36, 113, 163);
            cell.BackgroundColor = new BaseColor(36, 113, 163);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("PO NUMBER", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(36, 113, 163);
            cell.BackgroundColor = new BaseColor(36, 113, 163);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("PO LINE", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(36, 113, 163);
            cell.BackgroundColor = new BaseColor(36, 113, 163);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("SO NUMBER", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(36, 113, 163);
            cell.BackgroundColor = new BaseColor(36, 113, 163);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("SO LINE", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(36, 113, 163);
            cell.BackgroundColor = new BaseColor(36, 113, 163);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(36, 113, 163);
            cell.BackgroundColor = new BaseColor(36, 113, 163);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            //llenar tabla
            foreach (DataRow dr in dt.Rows)
            {
                cell = new PdfPCell(new Paragraph("", _standardFont));
                cell.Border = 0;
                cell.Colspan = 12;
                cell.BorderWidthLeft = 0.75f;
                cell.BorderWidthRight = 0.75f;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("", _standardFont));
                cell.BorderWidth = 0;
                cell.BorderWidthLeft = 0.75f;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                //QUANTITY
                valor = dr.ItemArray[13].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                //cell.BorderWidthLeft = 0.75f;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                //UOM
                valor = dr.ItemArray[14].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                //ITEM NUMBER
                valor = dr.ItemArray[15].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                //CUSTOMER ITEM NUMBER
                valor = dr.ItemArray[16].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                //ITEM DESCRIPTION
                valor = dr.ItemArray[17].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                //SERIAL
                valor = dr.ItemArray[18].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                //PO NUMBER
                valor = dr.ItemArray[19].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                //PO LINE
                valor = dr.ItemArray[20].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                //SO NUMBER
                valor = dr.ItemArray[21].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                //SO LINE
                valor = dr.ItemArray[22].ToString();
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

                //BARCODE

                cell = new PdfPCell(new Paragraph("", _standardFont));
                cell.BorderWidth = 0;
                cell.BorderWidthLeft = 0.75f;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Colspan = 6;
                table.AddCell(cell);

                BarcodeQRCode qrCodes = new BarcodeQRCode(dr.ItemArray[18].ToString().ToUpper(), 100, 100, null);
                Image imgQrs = qrCodes.GetImage();
                imgQr.ScaleAbsolute(15f, 15f); // Tamaño ajustado para QR              
                cell = new PdfPCell(imgQr);
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph(" ", _standardFont));
                cell.Border = 0;
                cell.BorderWidthRight = 0.75f;
                cell.Colspan = 5;
                table.AddCell(cell);

            }

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthBottom = 0.75f;
            cell.BorderWidthLeft = 0.75f;
            cell.BorderWidthRight = 0.75f;
            cell.Colspan = 12;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.Colspan = 12;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.Colspan = 9;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("TOTAL:", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.BLACK)));
            cell.BorderWidth = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(dt.Rows[0].ItemArray[24].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.BLACK)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderWidthBottom = 0.75f;
            cell.BorderWidthLeft = 0.75f;
            cell.BorderWidthRight = 0.75f;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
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