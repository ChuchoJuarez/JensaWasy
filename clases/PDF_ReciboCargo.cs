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
    public class PDF_ReciboCargo
    {
        public static string GenerarReporte(string nomarch, TrazabilidadJansa.clases.Parametros parametros, DataTable dt)
        {
            // Configuración del documento con márgenes más equilibrados
            Document document = new Document(PageSize.LETTER, 40f, 40f, 60f, 40f);
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);

            // Agregar evento de página para encabezado/pie de página
            writer.PageEvent = new ModernPageEventHelper();

            document.Open();

            // Fuentes modernas
            Font titleFont = FontFactory.GetFont("Arial", 14, Font.BOLD, new BaseColor(44, 62, 80));
            Font headerFont = FontFactory.GetFont("Arial", 10, Font.BOLD, new BaseColor(44, 62, 80));
            Font normalFont = FontFactory.GetFont("Arial", 9, Font.NORMAL, BaseColor.BLACK);
            Font boldFont = FontFactory.GetFont("Arial", 9, Font.BOLD, BaseColor.BLACK);
            Font smallFont = FontFactory.GetFont("Arial", 8, Font.NORMAL, new BaseColor(100, 100, 100));

            // Color de acento
            BaseColor accentColor = new BaseColor(52, 152, 219);

            foreach (DataRow dr in dt.Rows)
            {
                // Logo y encabezado
                PdfPTable headerTable = new PdfPTable(1);
                headerTable.WidthPercentage = 100;
                HeaderPDF EmpresaData = new HeaderPDF();
                document.Add(EmpresaData.HeaderEmpresa(parametros.StrBodega, document));

                PdfPCell titleCell = new PdfPCell(new Paragraph("RECEIPT OF CHARGE", titleFont));
                titleCell.Border = Rectangle.NO_BORDER;
                titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
                titleCell.PaddingBottom = 10f;
                headerTable.AddCell(titleCell);

                document.Add(headerTable);

                // Información principal
                PdfPTable infoTable = new PdfPTable(2);
                infoTable.WidthPercentage = 100;
                infoTable.SetWidths(new float[] { 20f, 80f });

                AddInfoRow(infoTable, "TO:", dr["To"].ToString().ToUpper(), headerFont, normalFont);
                AddInfoRow(infoTable, "DATE:", dr["DateF"].ToString().ToUpper(), headerFont, normalFont);
                AddInfoRow(infoTable, "CONTROL #:", dr["Control"].ToString().ToUpper(), headerFont, normalFont);
                AddInfoRow(infoTable, "USER:", dr["UserName"].ToString().ToUpper(), headerFont, normalFont);

                document.Add(infoTable);

                // Responsable del cargo
                PdfPTable respTable = new PdfPTable(3);
                respTable.WidthPercentage = 100;
                respTable.SetWidths(new float[] { 5f, 20f, 75f });

                PdfPCell respHeader = new PdfPCell(new Paragraph("RESPONSIBLE FOR CHARGE",
                    FontFactory.GetFont("Arial", 10, Font.BOLD, accentColor)));
                respHeader.Border = Rectangle.NO_BORDER;
                respHeader.Colspan = 3;
                respHeader.PaddingBottom = 5f;
                respTable.AddCell(respHeader);

                string F = " ", C = " ", S = " ";
                if (dr["Responsible"].ToString() == "Forwarding")
                {
                    F = "✓"; C = " "; S = " ";
                }
                else if (dr["Responsible"].ToString() == "Supplier")
                {
                    F = " "; C = " "; S = "✓";
                }
                else
                {
                    F = " "; C = "✓"; S = " ";
                }

                AddRadioRow(respTable, C, "CUSTOMER", dr["Customer"].ToString().ToUpper(), accentColor);
                AddRadioRow(respTable, S, "SUPPLIER", "", accentColor);
                AddRadioRow(respTable, F, "FORWARDING",
                    System.Configuration.ConfigurationManager.AppSettings["CiaName"].ToUpper(), accentColor);

                document.Add(respTable);

                // Detalles del cargo
                PdfPTable detailsTable = new PdfPTable(5);
                detailsTable.WidthPercentage = 100;
                detailsTable.SetWidths(new float[] { 10f, 40f, 10f, 15f, 25f });

                // Encabezado de la tabla
                AddTableHeaderCell(detailsTable, "CODE", accentColor);
                AddTableHeaderCell(detailsTable, "CHARGE", accentColor);
                AddTableHeaderCell(detailsTable, "QTY", accentColor);
                AddTableHeaderCell(detailsTable, "COST", accentColor);
                AddTableHeaderCell(detailsTable, "TOTAL", accentColor);

                // Contenido de la tabla
                AddTableContentCell(detailsTable, dr["Codigo"].ToString(), Element.ALIGN_CENTER);
                AddTableContentCell(detailsTable, dr["Descrpcion"].ToString(), Element.ALIGN_LEFT);
                AddTableContentCell(detailsTable, dr["Cantidad"].ToString(), Element.ALIGN_CENTER);
                AddTableContentCell(detailsTable, dr["Costo"].ToString(), Element.ALIGN_RIGHT);
                AddTableContentCell(detailsTable, dr["Total"].ToString(), Element.ALIGN_RIGHT);

                document.Add(detailsTable);

                // Total
                PdfPTable totalTable = new PdfPTable(1);
                totalTable.WidthPercentage = 100;

                PdfPCell totalCell = new PdfPCell(new Paragraph("TOTAL: " + dr["Total"].ToString(),
                    FontFactory.GetFont("Arial", 10, Font.BOLD, accentColor)));
                totalCell.Border = Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER;
                totalCell.BorderColor = accentColor;
                totalCell.Padding = 5f;
                totalCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                totalTable.AddCell(totalCell);

                document.Add(totalTable);

                // Firmas
                PdfPTable signatureTable = new PdfPTable(2);
                signatureTable.WidthPercentage = 60;
                signatureTable.HorizontalAlignment = Element.ALIGN_RIGHT;
                signatureTable.SetWidths(new float[] { 50f, 50f });

                AddSignatureField(signatureTable, "AUTHORIZATION");
                AddSignatureField(signatureTable, "SIGNATURE");
                AddSignatureField(signatureTable, "AUTHORIZATION DATE");

                document.Add(signatureTable);

                // Fecha de impresión
                Paragraph printDate = new Paragraph("Printed on: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), smallFont);
                printDate.Alignment = Element.ALIGN_LEFT;
                document.Add(printDate);

                // QR Code con información del recibo
                BarcodeQRCode qrCode = new BarcodeQRCode(
                    $"Recibo: {dr["Control"]}\nFecha: {dr["DateF"]}\nTotal: {dr["Total"]}",
                    100, 100, null);

                Image qrImage = qrCode.GetImage();
                qrImage.ScaleAbsolute(80f, 80f);
                qrImage.Alignment = Image.ALIGN_RIGHT;
                document.Add(qrImage);

                // Salto de página si hay más elementos
                if (dt.Rows.IndexOf(dr) < dt.Rows.Count - 1)
                {
                    document.NewPage();
                }
            }

            document.Close();
            writer.Close();

            return Convert.ToBase64String(mem.ToArray());
        }

        // Métodos auxiliares para mantener el código limpio
        private static void AddInfoRow(PdfPTable table, string label, string value, Font labelFont, Font valueFont)
        {
            PdfPCell labelCell = new PdfPCell(new Paragraph(label, labelFont));
            labelCell.Border = Rectangle.NO_BORDER;
            labelCell.PaddingBottom = 3f;
            table.AddCell(labelCell);

            PdfPCell valueCell = new PdfPCell(new Paragraph(value, valueFont));
            valueCell.Border = Rectangle.BOTTOM_BORDER;
            valueCell.BorderColor = new BaseColor(200, 200, 200);
            valueCell.PaddingBottom = 3f;
            table.AddCell(valueCell);
        }

        private static void AddRadioRow(PdfPTable table, string check, string label, string value, BaseColor accentColor)
        {
            // Celda con el check
            PdfPCell checkCell = new PdfPCell(new Paragraph(check,
                FontFactory.GetFont("Arial", 12, Font.BOLD, accentColor)));
            checkCell.Border = Rectangle.NO_BORDER;
            checkCell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(checkCell);

            // Celda con la etiqueta
            PdfPCell labelCell = new PdfPCell(new Paragraph(label,
                FontFactory.GetFont("Arial", 9, Font.BOLD, BaseColor.BLACK)));
            labelCell.Border = Rectangle.NO_BORDER;
            table.AddCell(labelCell);

            // Celda con el valor
            PdfPCell valueCell = new PdfPCell(new Paragraph(value,
                FontFactory.GetFont("Arial", 9, Font.NORMAL, BaseColor.BLACK)));
            valueCell.Border = Rectangle.BOTTOM_BORDER;
            valueCell.BorderColor = new BaseColor(200, 200, 200);
            table.AddCell(valueCell);
        }

        private static void AddTableHeaderCell(PdfPTable table, string text, BaseColor bgColor)
        {
            PdfPCell cell = new PdfPCell(new Paragraph(text,
                FontFactory.GetFont("Arial", 9, Font.BOLD, BaseColor.WHITE)));
            cell.BackgroundColor = bgColor;
            cell.Padding = 5f;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
        }

        private static void AddTableContentCell(PdfPTable table, string text, int alignment)
        {
            PdfPCell cell = new PdfPCell(new Paragraph(text,
                FontFactory.GetFont("Arial", 9, Font.NORMAL, BaseColor.BLACK)));
            cell.Padding = 5f;
            cell.HorizontalAlignment = alignment;
            cell.Border = Rectangle.BOTTOM_BORDER;
            cell.BorderColor = new BaseColor(230, 230, 230);
            table.AddCell(cell);
        }

        private static void AddSignatureField(PdfPTable table, string label)
        {
            PdfPCell labelCell = new PdfPCell(new Paragraph(label,
                FontFactory.GetFont("Arial", 9, Font.BOLD, BaseColor.BLACK)));
            labelCell.Border = Rectangle.NO_BORDER;
            labelCell.PaddingBottom = 3f;
            table.AddCell(labelCell);

            PdfPCell fieldCell = new PdfPCell(new Paragraph(""));
            fieldCell.Border = Rectangle.BOTTOM_BORDER;
            fieldCell.BorderColor = new BaseColor(200, 200, 200);
            fieldCell.FixedHeight = 30f;
            table.AddCell(fieldCell);
        }
    }

    public class ModernPageEventHelper : PdfPageEventHelper
    {
        private PdfTemplate total;
        private BaseColor footerColor = new BaseColor(100, 100, 100);

        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            total = writer.DirectContent.CreateTemplate(30, 16);
        }

        public override void OnEndPage(PdfWriter writer, Document document)
        {
            base.OnEndPage(writer, document);

            // Pie de página
            PdfPTable footer = new PdfPTable(1);
            footer.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;

            // Número de página
            Font footerFont = FontFactory.GetFont("Arial", 8, Font.NORMAL, footerColor);
            string text = "Page " + writer.PageNumber + " of ";

            PdfPCell pageCell = new PdfPCell(new Phrase(text, footerFont));
            pageCell.Border = Rectangle.NO_BORDER;
            pageCell.HorizontalAlignment = Element.ALIGN_CENTER;
            footer.AddCell(pageCell);

            // Posicionar el pie de página
            footer.WriteSelectedRows(0, -1, document.LeftMargin, document.BottomMargin, writer.DirectContent);

            // Agregar el total de páginas
            /*PdfContentByte cb = writer.DirectContent;
            cb.BeginText();
            cb.SetFontAndSize(footerFont.BaseFont, footerFont.Size);
            cb.SetTextMatrix(document.PageSize.GetRight(40), document.BottomMargin - 15);
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(total, document.PageSize.GetRight(40) + footerFont.BaseFont.GetWidthPoint(text, footerFont.Size), document.BottomMargin - 15);*/
        }

        public override void OnCloseDocument(PdfWriter writer, Document document)
        {/*
            base.OnCloseDocument(writer, document);

            Font footerFont = FontFactory.GetFont("Arial", 8, Font.NORMAL, footerColor);
            total.BeginText();
            total.SetFontAndSize(footerFont.BaseFont, footerFont.Size);
            total.SetTextMatrix(0, 0);
            total.ShowText("" + (writer.PageNumber - 1));
            total.EndText();*/
        }
    }
}