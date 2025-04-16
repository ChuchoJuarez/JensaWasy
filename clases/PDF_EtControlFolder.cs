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
    public class PDF_EtControlFolder
    {
        public static string GenerarReporte(string nomarch, DataTable dt, bool Oc=false)
        {
            String Urlz = System.Configuration.ConfigurationManager.AppSettings["UrlCia"];
            var pgSize = new Rectangle(170, 144);
            Document document = new Document(pgSize);
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            document.Open();
            document.NewPage();

            Font _standardFont = new Font(Font.FontFamily.COURIER, 8, Font.NORMAL, BaseColor.BLACK);
            PdfPTable table;
            PdfPCell cell;

            // Agregar espacio inicial
            document.Add(new Paragraph(" "));

            // Tabla principal
            table = new PdfPTable(1);
            table.WidthPercentage = 100;

            // Crear tabla interna para texto + QR
            PdfPTable innerTable = new PdfPTable(2);
            innerTable.SetWidths(new float[] { 3, 1 }); // Proporción 75% texto - 25% QR

            // Texto
            if (Oc)
            {
                PdfPCell textCell = new PdfPCell(new Paragraph(dt.Rows[0]["Folio"].ToString(),
FontFactory.GetFont(FontFactory.COURIER, 10, Font.BOLD)));
                textCell.Border = Rectangle.NO_BORDER;
                textCell.HorizontalAlignment = Element.ALIGN_CENTER;
                innerTable.AddCell(textCell);
            }
            else
            {
                PdfPCell textCell = new PdfPCell(new Paragraph(dt.Rows[0]["no_control"].ToString(),
  FontFactory.GetFont(FontFactory.COURIER, 10, Font.BOLD)));
                textCell.Border = Rectangle.NO_BORDER;
                textCell.HorizontalAlignment = Element.ALIGN_CENTER;
                innerTable.AddCell(textCell);

            }

            // Generar QR
            BarcodeQRCode qrCode = new BarcodeQRCode(
                Urlz + dt.Rows[0]["ID"].ToString(), // Contenido del QR
                100, 100, null
            );
            Image qrImage = qrCode.GetImage();
            qrImage.ScaleAbsolute(20, 20); // Tamaño ajustado para 170x144

            // Celda QR
            PdfPCell qrCell = new PdfPCell(qrImage);
            qrCell.Border = Rectangle.NO_BORDER;
            qrCell.HorizontalAlignment = Element.ALIGN_CENTER;
            innerTable.AddCell(qrCell);

            // Agregar tabla interna a la celda principal
            cell = new PdfPCell(innerTable);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

            document.Add(table);
            document.Close();
            writer.Close();

            var pdf = mem.ToArray();
            return Convert.ToBase64String(pdf);
        }
    }
}