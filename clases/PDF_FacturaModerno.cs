using System;
using System.Data;
using System.IO;
using System.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace TrazabilidadJansa.clases
{
    public class PDF_FacturaModerno
    {
        public static string GenerarFactura(string nombreArchivo,
            string bodega, DataTable dtFactura, string TipoUser)
        {
            // Configuración del documento
            Document document = new Document(PageSize.LETTER, 40f, 40f, 80f, 40f);
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            writer.PageEvent = new InvoicePageEventHelper();
            document.Open();

            // Fuentes y colores
            Font titleFont = FontFactory.GetFont("Arial", 18, Font.BOLD, new BaseColor(44, 62, 80));
            Font headerFont = FontFactory.GetFont("Arial", 10, Font.BOLD, new BaseColor(44, 62, 80));
            Font normalFont = FontFactory.GetFont("Arial", 9, Font.NORMAL, BaseColor.BLACK);
            Font accentFont = FontFactory.GetFont("Arial", 9, Font.BOLD, new BaseColor(52, 152, 219));
            Font totalFont = FontFactory.GetFont("Arial", 11, Font.BOLD, new BaseColor(231, 76, 60));
            Font groupFont = FontFactory.GetFont("Arial", 10, Font.BOLD, BaseColor.WHITE);

            BaseColor primaryColor = new BaseColor(44, 62, 80);
            BaseColor accentColor = new BaseColor(52, 152, 219);
            BaseColor groupColor = new BaseColor(70, 130, 180);



            PdfPTable headerTable = new PdfPTable(1);
            headerTable.WidthPercentage = 100;
            PdfPCell titleCell = new PdfPCell(new Paragraph("PRE-INVOICE", titleFont));
            titleCell.Border = Rectangle.NO_BORDER;
            titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
            titleCell.PaddingBottom = 15f;
            headerTable.AddCell(titleCell);
            document.Add(headerTable);

            // Encabezado
            HeaderPDF empresaData = new HeaderPDF();
            document.Add(empresaData.HeaderEmpresa(bodega, document));

            // Información de factura y cliente
            PdfPTable infoTable = new PdfPTable(new float[] { 50f, 50f });
            infoTable.WidthPercentage = 100;
            infoTable.SpacingAfter = 15f;

            // Columna izquierda - Información de factura
            PdfPCell invoiceInfoCell = new PdfPCell();
            invoiceInfoCell.Border = Rectangle.NO_BORDER;
            PdfPTable invoiceInfo = new PdfPTable(2);
            invoiceInfo.WidthPercentage = 100;
            invoiceInfo.SetWidths(new float[] { 30f, 70f });

            AddInfoRow(invoiceInfo, "NO:", dtFactura.Rows[0]["Folio"].ToString(), headerFont, normalFont);
            AddInfoRow(invoiceInfo, "DATE:", dtFactura.Rows[0]["FechaFactura"].ToString(), headerFont, normalFont);
            AddInfoRow(invoiceInfo, "REF:", dtFactura.Rows[0]["Referencia"].ToString(), headerFont, normalFont);
            invoiceInfoCell.AddElement(invoiceInfo);
            infoTable.AddCell(invoiceInfoCell);

            // Columna derecha - Información del cliente
            PdfPCell clientInfoCell = new PdfPCell();
            clientInfoCell.Border = Rectangle.NO_BORDER;
            PdfPTable clientInfo = new PdfPTable(1);
            clientInfo.WidthPercentage = 100;

            PdfPCell billToCell = new PdfPCell(new Paragraph("BILL TO:", headerFont));
            billToCell.Border = Rectangle.NO_BORDER;
            billToCell.PaddingBottom = 5f;
            clientInfo.AddCell(billToCell);

            PdfPCell clientDataCell = new PdfPCell(new Paragraph(
                dtFactura.Rows[0]["Nom"].ToString().ToUpper() + "\n" +
                dtFactura.Rows[0]["ClientAddress"].ToString().ToUpper() + "\n" +
                "RFC/TAXID: " + dtFactura.Rows[0]["RFC"].ToString().ToUpper(), normalFont));
            clientDataCell.Border = Rectangle.NO_BORDER;
            clientInfo.AddCell(clientDataCell);

            clientInfoCell.AddElement(clientInfo);
            infoTable.AddCell(clientInfoCell);
            document.Add(infoTable);

            // Agrupar datos por Control
            var groupedData = dtFactura.AsEnumerable()
                .GroupBy(r => r["Control"].ToString())
                .OrderBy(g => g.Key);

            // Tabla de detalles agrupados
            PdfPTable detailsTable;

            if (TipoUser != "1")
            {
                detailsTable = new PdfPTable(4);
                detailsTable.SetWidths(new float[] { 50f, 15f, 15f, 20f });
            }
            else
            {
                detailsTable = new PdfPTable(2);
                detailsTable.SetWidths(new float[] { 85f, 15f }); // Ajusta estos valores según necesites
            }
            detailsTable.WidthPercentage = 100;


            decimal totalFactura = 0;
            int Movimientos = 0;
            foreach (var group in groupedData)
            {
                // Agregar fila de grupo (Control)
                bool isFirstInGroup = true;
                PdfPCell groupCell = new PdfPCell(new Paragraph("CONTROL: " + group.Key, groupFont));
                groupCell.BackgroundColor = groupColor;
                if (TipoUser != "1")
                {
                    groupCell.Colspan = 4;
                }
                else
                {
                    groupCell.Colspan = 2;
                }

                    groupCell.Padding = 5f;
                detailsTable.AddCell(groupCell);
                BaseColor bgColorh = (detailsTable.Rows.Count % 2 == 0) ?
                     new BaseColor(248, 248, 248) : BaseColor.WHITE;
                AddTableHeaderCell(detailsTable, "DESCRIPTION OF CHARGES",
                        groupColor);

                AddTableHeaderCell(detailsTable, "QTY",
                    groupColor);
                if (TipoUser != "1")
                {
                    AddTableHeaderCell(detailsTable, "RATE",
                   groupColor);

                    AddTableHeaderCell(detailsTable, "AMOUNT",
                         groupColor);
                }



                int itemCount = group.Count();
                int currentItem = 0;
                // Agregar items del grupo
                foreach (DataRow row in group)
                {
                    currentItem++;
                    bool isLastInGroup = currentItem == itemCount;

                    // Determinar color de fondo alterno
                    BaseColor bgColor = (detailsTable.Rows.Count % 2 == 0) ?
                        new BaseColor(248, 248, 248) : BaseColor.WHITE;

                    AddTableContentCell(detailsTable, row["Cargo"].ToString(),
                        Element.ALIGN_LEFT, bgColor, isLastInGroup);

                    AddTableContentCell(detailsTable, row["Cantidad"].ToString(),
                        Element.ALIGN_CENTER, bgColor, isLastInGroup);
                    if (TipoUser != "1")
                    {
                        AddTableContentCell(detailsTable, "$" + decimal.Parse(row["PrecioU"].ToString()).ToString("N2"),
                        Element.ALIGN_RIGHT, bgColor, isLastInGroup);

                        AddTableContentCell(detailsTable, "$" + decimal.Parse(row["Total"].ToString()).ToString("N2"),
                            Element.ALIGN_RIGHT, bgColor, isLastInGroup);
                    }
                    totalFactura += decimal.Parse(row["Total"].ToString());
                    Movimientos++;
                }
            }

            document.Add(detailsTable);

            // Total
            PdfPTable totalTable = new PdfPTable(2);
            totalTable.WidthPercentage = 40;
            totalTable.HorizontalAlignment = Element.ALIGN_RIGHT;
            totalTable.SetWidths(new float[] { 70f, 30f });

            if (TipoUser != "1")
            {
                PdfPCell totalLabelCell = new PdfPCell(new Paragraph("Total Billing", accentFont));
                totalLabelCell.Border = Rectangle.NO_BORDER;
                totalLabelCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                totalLabelCell.Padding = 5f;
                totalTable.AddCell(totalLabelCell);
            }
;

            PdfPCell totalValueCell = new PdfPCell(new Paragraph("$" + totalFactura.ToString("N2") + " USD", totalFont));
            totalValueCell.Border = Rectangle.NO_BORDER;
            totalValueCell.HorizontalAlignment = Element.ALIGN_RIGHT;
            totalValueCell.Padding = 5f;
            totalTable.AddCell(totalValueCell);

            PdfPCell totalMLabelCell = new PdfPCell(new Paragraph("Total Movements", accentFont));
            totalMLabelCell.Border = Rectangle.NO_BORDER;
            totalMLabelCell.HorizontalAlignment = Element.ALIGN_RIGHT;
            totalMLabelCell.Padding = 5f;
            totalTable.AddCell(totalMLabelCell);

            PdfPCell totalMValueCell = new PdfPCell(new Paragraph(Movimientos.ToString(), totalFont));
            totalMValueCell.Border = Rectangle.NO_BORDER;
            totalMValueCell.HorizontalAlignment = Element.ALIGN_RIGHT;
            totalMValueCell.Padding = 5f;
            totalTable.AddCell(totalMValueCell);

            document.Add(totalTable);

            /*  // Términos y condiciones
              Paragraph termsTitle = new Paragraph("TERMS AND CONDITIONS", headerFont);
              termsTitle.SpacingBefore = 15f;
              document.Add(termsTitle);

              Paragraph termsContent = new Paragraph(
                  "If you are the importer of record, payment to the broker will not relieve your of liability for " +
                  "customs charges (duties, taxes, or other debts) in the event the charges are not paid by the broker. " +
                  "Therefore, if you pay by check, customs charges may be paid with a separate check payable to the " +
                  "U.S. Customs and Border Protection which will be delivered to CBP by the broker.\n\n" +
                  "IMPORTER MUST FURNISH MISSING DOCUMENTS WITHIN THE PERIOD OF TIME AS REQUIRED BY CUSTOMS " +
                  "REGULATION TO AVOID CUSTOMS PENALTIES.\n\n" +
                  "The conditions require payment within 5 days. Late payments are subject to 1.5% per month interest " +
                  "plus collection costs and attorneys fees. Payment of this invoice represents cash outlay, duty paid upon receipt.",
                  FontFactory.GetFont("Arial", 8, Font.NORMAL, new BaseColor(100, 100, 100)));
              termsContent.SpacingAfter = 15f;
              document.Add(termsContent);

              // Firmas
              PdfPTable signatureTable = new PdfPTable(2);
              signatureTable.WidthPercentage = 60;
              signatureTable.HorizontalAlignment = Element.ALIGN_CENTER;
              signatureTable.SetWidths(new float[] { 50f, 50f });

              AddSignatureField(signatureTable, "AUTHORIZED SIGNATURE", accentColor);
              AddSignatureField(signatureTable, "DATE", accentColor);

              document.Add(signatureTable);*/

            // Código QR
            BarcodeQRCode qrCode = new BarcodeQRCode(
                $"INVOICE: {dtFactura.Rows[0]["Folio"]}\nDATE: {dtFactura.Rows[0]["FechaFactura"]}\n" +
                $"AMOUNT: ${totalFactura.ToString("N2")}\nCLIENT: {dtFactura.Rows[0]["Nom"]}",
                150, 150, null);

            Image qrImage = qrCode.GetImage();
            qrImage.ScaleAbsolute(80f, 80f);
            qrImage.Alignment = Image.ALIGN_RIGHT;
            document.Add(qrImage);

            document.Close();
            writer.Close();

            return Convert.ToBase64String(mem.ToArray());
        }

        // Métodos auxiliares (se mantienen igual que en tu código original)
        private static void AddInfoRow(PdfPTable table, string label, string value, Font labelFont, Font valueFont,
     bool hasBottomBorder = true, float paddingLeft = 0f, float paddingRight = 5f)
        {
            // Celda de etiqueta
            PdfPCell labelCell = new PdfPCell(new Phrase(label, labelFont));
            labelCell.Border = Rectangle.NO_BORDER;
            labelCell.PaddingTop = 5f;
            labelCell.PaddingBottom = 5f;
            labelCell.PaddingLeft = paddingLeft;
            labelCell.PaddingRight = paddingRight;
            labelCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(labelCell);

            // Celda de valor
            PdfPCell valueCell = new PdfPCell(new Phrase(value, valueFont));
            valueCell.Border = hasBottomBorder ? Rectangle.BOTTOM_BORDER : Rectangle.NO_BORDER;
            valueCell.BorderColor = new BaseColor(220, 220, 220);
            valueCell.PaddingTop = 5f;
            valueCell.PaddingBottom = 5f;
            valueCell.PaddingLeft = 5f;
            valueCell.PaddingRight = paddingRight;
            valueCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(valueCell);
        }
        private static void AddTableHeaderCell(PdfPTable table, string text, BaseColor bgColor,
            int horizontalAlignment = Element.ALIGN_CENTER, int colspan = 1)
        {
            Font headerFont = FontFactory.GetFont("Arial", 9, Font.BOLD, BaseColor.WHITE);

            PdfPCell headerCell = new PdfPCell(new Phrase(text, headerFont));
            headerCell.BackgroundColor = bgColor;
            headerCell.Padding = 8f;
            headerCell.HorizontalAlignment = horizontalAlignment;
            headerCell.VerticalAlignment = Element.ALIGN_MIDDLE;
            headerCell.Border = Rectangle.BOTTOM_BORDER | Rectangle.TOP_BORDER | Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER;
            headerCell.BorderColor = new BaseColor(bgColor.R, bgColor.G, bgColor.B); // Mismo color pero opaco
            headerCell.Colspan = colspan;

            table.AddCell(headerCell);
        }
        private static void AddTableContentCell(PdfPTable table, string text, int alignment,
            BaseColor backgroundColor = null, bool isLastInGroup = false)
        {
            // Configuración de fuente
            Font font = FontFactory.GetFont("Arial", 9, Font.NORMAL, BaseColor.BLACK);

            // Crear celda
            PdfPCell cell = new PdfPCell(new Phrase(text, font));

            // Configuración básica
            cell.Padding = 5f;
            cell.PaddingTop = 7f;
            cell.HorizontalAlignment = alignment;

            // Configuración de bordes
            if (isLastInGroup)
            {
                cell.Border = Rectangle.BOTTOM_BORDER | Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER;
                cell.BorderWidthBottom = 1.5f; // Borde más grueso al final del grupo
            }
            else
            {
                cell.Border = Rectangle.BOTTOM_BORDER | Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER;
            }

            cell.BorderColor = new BaseColor(200, 200, 200);

            // Color de fondo
            if (backgroundColor != null)
            {
                cell.BackgroundColor = backgroundColor;
            }

            // Agregar a la tabla
            table.AddCell(cell);
        }
        private static void AddSignatureField(PdfPTable table, string label, BaseColor color) { /* ... */ }
    }

    public class InvoicePageEventHelper : PdfPageEventHelper
    {
        public override void OnEndPage(PdfWriter writer, Document document)
        {
            base.OnEndPage(writer, document);

            PdfPTable footer = new PdfPTable(1);
            footer.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;

            PdfPCell lineCell = new PdfPCell();
            lineCell.Border = Rectangle.TOP_BORDER;
            lineCell.BorderColor = new BaseColor(52, 152, 219);
            lineCell.BorderWidth = 1f;
            lineCell.FixedHeight = 1f;
            lineCell.PaddingTop = 5f;
            footer.AddCell(lineCell);

            PdfPCell pageCell = new PdfPCell(new Phrase("Page " + writer.PageNumber,
                FontFactory.GetFont("Arial", 8, Font.NORMAL, new BaseColor(100, 100, 100))));
            pageCell.Border = Rectangle.NO_BORDER;
            pageCell.HorizontalAlignment = Element.ALIGN_CENTER;
            pageCell.PaddingTop = 5f;
            footer.AddCell(pageCell);

            footer.WriteSelectedRows(0, -1, document.LeftMargin, document.BottomMargin, writer.DirectContent);
        }
    }
}