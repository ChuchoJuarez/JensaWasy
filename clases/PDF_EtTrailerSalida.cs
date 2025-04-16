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
    public class PDF_EtTrailerSalida
    {
        public static string GenerarReporte(string nomarch, DataTable dt)
        {
            var pgSize = new Rectangle(216, 288);
            Document document = new Document(pgSize, 2, 2, 6, 2);
            var mem = new MemoryStream();            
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
                table = new PdfPTable(1);
                table.TotalWidth = document.PageSize.Width - 25;
                table.LockedWidth = true;
                float[] widthIs = { 50f };
                table.SetWidthPercentage(widthIs, document.PageSize);
                table.DefaultCell.Border = Rectangle.RECTANGLE;
                Header_Etiqueta EmpresaData = new Header_Etiqueta();
                document.Add(EmpresaData.HeaderEmpresa(dr["Bodega"].ToString(), document));
                cell = new PdfPCell();

                cell = new PdfPCell(new Paragraph(dr["Folio"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 20, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Carrier: " + dr["Carrier"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Trailer: " + dr["Caja"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);


                BarcodeQRCode qrCode = new BarcodeQRCode(dt.Rows[0]["caja"].ToString().ToUpper(), 100, 100, null);
                Image imgQr = qrCode.GetImage();
                imgQr.ScaleAbsolute(80f, 80f); // Tamaño ajustado para QR
                cell = new PdfPCell(imgQr);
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