using System;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Data;
using System.IO;

namespace TrazabilidadJansa.clases
{
    public class PDF_EtPallets
    {
        public static string GenerarReporte(string nomarch, DataTable dt, string Desde, string Hasta, string TotalBultos, string StrBodega)
        {
            // Tamaño ajustado a 4x5 pulgadas (288x360 puntos)
            float anchoEtiqueta = 4f * 72;
            float altoEtiqueta = 5f * 72;
            var pgSize = new Rectangle(anchoEtiqueta, altoEtiqueta);

            // Márgenes más ajustados
            Document document = new Document(pgSize, 10, 10, 10, 10);
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            document.Open();

            // Fuentes optimizadas para el espacio
            Font fontHeader = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14, BaseColor.DARK_GRAY);
            Font fontTitle = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLUE);
            Font fontNormal = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);
            Font fontHighlight = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.RED);
            Font fontSmall = FontFactory.GetFont(FontFactory.HELVETICA, 9, BaseColor.BLACK);
            Font fontTiny = FontFactory.GetFont(FontFactory.HELVETICA, 8, BaseColor.BLACK);

            // Obtener información de la bodega
            SQLDBConn.Crearconexion("ConectJensa");
            DataTable Info = SQLDBConn.DevolverTabla("select Nombre as Nombre,direccion as Direccion, coordenadas as Coordenadas" +
                " ,ciudad_estado + ' ' + pais as Cd,'Zip:' + cp as CP" +
                " ,'Ph: ' + telefono as Tel,pagina_web, ImprimeHeaderReportes,  ImprimeLogoReportes," +
                " isnull(Logo,'''') as Logo,ImprimeHeaderEtiqueta,ImprimeLogoEtiqueta" +
                " from Bodegas where id = " + StrBodega);

            bool imprimeheader = Info.Rows.Count > 0 && (bool)Info.Rows[0]["ImprimeHeaderEtiqueta"];
            bool imprimeLogo = Info.Rows.Count > 0 && (bool)Info.Rows[0]["ImprimeLogoEtiqueta"];

            int i = 1;
            foreach (DataRow dr in dt.Rows)
            {
                document.NewPage();

                // Tabla principal sin bordes para ahorrar espacio
                PdfPTable mainTable = new PdfPTable(1);
                mainTable.WidthPercentage = 100;
                mainTable.DefaultCell.Border = Rectangle.NO_BORDER;
                mainTable.DefaultCell.Padding = 2;

                // Encabezado compacto
                if (imprimeheader || imprimeLogo)
                {
                    PdfPCell headerCell = new PdfPCell();
                    headerCell.Border = Rectangle.NO_BORDER;
                    headerCell.PaddingBottom = 4;

                    PdfPTable headerTable = new PdfPTable(imprimeLogo ? 2 : 1);
                    headerTable.WidthPercentage = 100;

                    if (imprimeheader)
                    {
                        Phrase headerPhrase = new Phrase();
                        headerPhrase.Add(new Chunk(Info.Rows[0]["Nombre"].ToString() + "\n", fontSmall));
                        headerPhrase.Add(new Chunk(Info.Rows[0]["Direccion"].ToString() + "\n", fontTiny));
                        headerPhrase.Add(new Chunk(Info.Rows[0]["Cd"].ToString() + " " + Info.Rows[0]["CP"].ToString(), fontTiny));

                        PdfPCell infoCell = new PdfPCell(headerPhrase);
                        infoCell.Border = Rectangle.NO_BORDER;
                        infoCell.HorizontalAlignment = Element.ALIGN_LEFT;
                        headerTable.AddCell(infoCell);
                    }

                    if (imprimeLogo && Info.Rows[0]["Logo"].ToString().Length > 0)
                    {
                        Byte[] imageBytes = Convert.FromBase64String(Info.Rows[0]["Logo"].ToString());
                        Image logo = Image.GetInstance(imageBytes);
                        logo.ScaleToFit(40, 40); // Logo más pequeño

                        PdfPCell logoCell = new PdfPCell(logo);
                        logoCell.Border = Rectangle.NO_BORDER;
                        logoCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                        headerTable.AddCell(logoCell);
                    }

                    headerCell.AddElement(headerTable);
                    mainTable.AddCell(headerCell);
                }

                // Información principal compacta
                AddCompactFormattedCell(mainTable, "ENTRY", dr["no_control"].ToString(), fontTitle, fontTitle);
                AddCompactFormattedCell(mainTable, "RB REFERENCE", dr["referencia_cliente"].ToString(), fontHighlight, fontTitle);
                AddCompactFormattedCell(mainTable, "ORDER", dr["numero_orden"].ToString(), fontNormal, fontNormal);
                AddCompactFormattedCell(mainTable, "ARRIVAL", FormatDate(dr["fecha_llegada"].ToString()), fontNormal, fontNormal);
                AddCompactFormattedCell(mainTable, "CUSTOMER", ShortenText(dr["Nom"].ToString(), 20), fontNormal, fontNormal);
                AddCompactFormattedCell(mainTable, "CARRIER", ShortenText(dr["Nombre"].ToString(), 20), fontNormal, fontNormal);
                AddCompactFormattedCell(mainTable, "TRAILER", dr["caja"].ToString(), fontNormal, fontNormal);

                // QR más pequeño
                string Subdivision = dr["Subdivision"].ToString() =="0" ? "": "-"+dr["Subdivision"].ToString();

                string PalletNo = dr["no_control"].ToString() +
                    AddZero(dr["ConsecutivoEntrada"].ToString()) +
                    AddZero(dt.Rows.Count.ToString())+ Subdivision;
                BarcodeQRCode qrCode = new BarcodeQRCode(PalletNo,
                    100, 100, null);
                Image imgQr = qrCode.GetImage();
                imgQr.ScaleAbsolute(100, 100); // QR más pequeño

                PdfPCell qrCell = new PdfPCell(imgQr);
                qrCell.Border = Rectangle.NO_BORDER;
                qrCell.HorizontalAlignment = Element.ALIGN_CENTER;
                qrCell.PaddingTop = 1;
                qrCell.PaddingBottom = 1;
                mainTable.AddCell(qrCell);

                // Información del producto compacta
                AddCompactCenteredCell(mainTable, 
                    ShortenText(PalletNo, 30), 
                    fontNormal);

                AddCompactCenteredCell(mainTable, ShortenText(dr["Mercancia"].ToString(), 30), fontHighlight);
                AddCompactCenteredCell(mainTable, $"{dr["cantidad_bulto"]} {ShortenText(dr["unidad2"].ToString(), 10)}", fontNormal);
                AddCompactCenteredCell(mainTable, $"({dr["unidad1"].ToString()})", fontTiny);

                // Número de registro más pequeño
                PdfPCell regCell = new PdfPCell(new Phrase(dr["Regs"].ToString(), fontHighlight));
                regCell.Border = Rectangle.NO_BORDER;
                regCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                regCell.PaddingTop = 2;
                mainTable.AddCell(regCell);

                document.Add(mainTable);
                i++;
            }

            document.Close();
            writer.Close();

            return Convert.ToBase64String(mem.ToArray());
        }

        // Métodos auxiliares optimizados
        private static void AddCompactFormattedCell(PdfPTable table, string label, string value, Font labelFont, Font valueFont)
        {
            PdfPCell cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;
            cell.Padding = 1;

            Phrase phrase = new Phrase();
            phrase.Add(new Chunk(label + ": ", labelFont));
            phrase.Add(new Chunk(value, valueFont));

            cell.AddElement(phrase);
            table.AddCell(cell);
        }

        private static void AddCompactCenteredCell(PdfPTable table, string text, Font font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.Border = Rectangle.NO_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.PaddingTop = 1;
            cell.PaddingBottom = 1;
            table.AddCell(cell);
        }

        private static string ShortenText(string text, int maxLength)
        {
            return text.Length <= maxLength ? text : text.Substring(0, maxLength - 3) + "...";
        }

        private static string FormatDate(string dateStr)
        {
            if (DateTime.TryParse(dateStr, out DateTime date))
            {
                return date.ToString("MM/dd/yy");
            }
            return dateStr;
        }

        public static string AddZero(string Bulto)
        {
            string Rturn = Bulto;
            int bbs = int.Parse(Bulto);
            if (bbs < 10)
            {
                Rturn = "00" + Bulto;
            }
            if (bbs < 100 && bbs >= 10)
            {
                Rturn = "0" + Bulto;
            }
            return Rturn;
        }
    }
}