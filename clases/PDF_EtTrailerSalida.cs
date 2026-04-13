using System;
using System.Data;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace TrazabilidadJansa.clases
{
    public class PDF_EtTrailerSalida
    {
        public static string GenerarReporte(string nomarch, DataTable dt)
        {
            // Configurar tamaño de página CARTA (8.5 x 11 pulgadas)
            var pgSize = PageSize.LETTER;
            Document document = new Document(pgSize, 40f, 40f, 60f, 40f); // Márgenes ajustados
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            document.Open();

            // Fuentes personalizadas
            Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 24, Font.BOLD);
            Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, Font.BOLD);
            Font infoFont = FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.NORMAL);
            Font smallFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);

            foreach (DataRow dr in dt.Rows)
            {
                // 1. Encabezado de la empresa
                Header_Etiqueta empresaData = new Header_Etiqueta();
                document.Add(empresaData.HeaderEmpresa(dr["Bodega"].ToString(), document));

                // 2. Espacio antes del contenido principal
                document.Add(new Paragraph(" "));

                // 3. Crear tabla principal para organizar el contenido
                PdfPTable mainTable = new PdfPTable(1);
                mainTable.WidthPercentage = 80; // 80% del ancho de página
                mainTable.HorizontalAlignment = Element.ALIGN_CENTER;
                mainTable.DefaultCell.Border = Rectangle.NO_BORDER;

                // 4. Folio (centrado y grande)
                PdfPCell cell = new PdfPCell(new Paragraph(dr["Folio"].ToString(), titleFont));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.PaddingBottom = 20f;
                mainTable.AddCell(cell);

                // 5. Información del carrier y trailer
                cell = new PdfPCell(new Paragraph("CARRIER: " + dr["Carrier"].ToString().ToUpper(), headerFont));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                cell.PaddingBottom = 10f;
                mainTable.AddCell(cell);

                cell = new PdfPCell(new Paragraph("TRAILER: " + dr["Caja"].ToString().ToUpper(), headerFont));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                cell.PaddingBottom = 30f;
                mainTable.AddCell(cell);

                // 6. Generar código QR grande (300x300 puntos)
                string qrContent = $"{dr["Folio"].ToString()}\n" +
                                   $"CARRIER: {dr["Carrier"].ToString().ToUpper()}\n" +
                                   $"TRAILER: {dr["Caja"].ToString().ToUpper()}";

                BarcodeQRCode qrCode = new BarcodeQRCode(qrContent, 300, 300, null);
                Image imgQr = qrCode.GetImage();
                imgQr.ScaleAbsolute(300f, 300f); // QR grande (300x300 puntos)

                // Centrar el QR en la página
                PdfPTable qrTable = new PdfPTable(1);
                qrTable.WidthPercentage = 100;
                qrTable.DefaultCell.Border = Rectangle.NO_BORDER;
                qrTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;

                cell = new PdfPCell(imgQr);
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                qrTable.AddCell(cell);

                mainTable.AddCell(qrTable);

                // 7. Agregar tabla principal al documento
                document.Add(mainTable);

                // 8. Espacio al final y posible pie de página
                document.Add(new Paragraph(" "));
            }

            document.Close();
            writer.Close();

            return Convert.ToBase64String(mem.ToArray());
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