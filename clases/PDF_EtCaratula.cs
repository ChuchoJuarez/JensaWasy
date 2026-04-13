using System;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Data;
using System.IO;

namespace TrazabilidadJansa.clases
{
    public class PDF_EtCaratula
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
            document.NewPage();

            // Fuentes optimizadas para el espacio
            Font fontHeader = FontFactory.GetFont(FontFactory.COURIER, 6, Font.BOLD);
            Font fontTitle = FontFactory.GetFont(FontFactory.COURIER, 18, Font.BOLD);
            Font fontNormal = FontFactory.GetFont(FontFactory.COURIER, 14, Font.NORMAL);
            Font fontHighlight = FontFactory.GetFont(FontFactory.COURIER, 18, Font.NORMAL);
            Font fontSmall = FontFactory.GetFont(FontFactory.COURIER, 5, Font.BOLD);

            // Obtener información de la bodega
            SQLDBConn.Crearconexion("ConectJensa");
            DataTable Info = SQLDBConn.DevolverTabla("select Nombre as Nombre,direccion as Direccion, coordenadas as Coordenadas" +
                " ,ciudad_estado + ' ' + pais as Cd,'Zip:' + cp as CP" +
                " ,'Ph: ' + telefono as Tel,pagina_web, ImprimeHeaderReportes,  ImprimeLogoReportes," +
                " isnull(Logo,'''') as Logo,ImprimeHeaderEtiqueta,ImprimeLogoEtiqueta" +
                " from Bodegas where id = " + StrBodega);

            bool imprimeheader = Info.Rows.Count > 0 && (bool)Info.Rows[0]["ImprimeHeaderEtiqueta"];
            bool imprimeLogo = Info.Rows.Count > 0 && (bool)Info.Rows[0]["ImprimeLogoEtiqueta"];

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
                    headerPhrase.Add(new Chunk(Info.Rows[0]["Nombre"].ToString() + "\n", fontHeader));
                    headerPhrase.Add(new Chunk(Info.Rows[0]["Direccion"].ToString() + " " +
                        Info.Rows[0]["Cd"].ToString() + " " + Info.Rows[0]["CP"].ToString(), fontSmall));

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
            else
            {
                // Espacio en blanco si no hay encabezado
                mainTable.AddCell(CreateEmptyCell("\n"));
            }

            // Contenido principal
            mainTable.AddCell(CreateEmptyCell(""));
            mainTable.AddCell(CreateCenteredCell(dt.Rows[0]["no_control"].ToString(), fontTitle));
            mainTable.AddCell(CreateEmptyCell(""));
            mainTable.AddCell(CreateCenteredCell("RB REFERENCE "+dt.Rows[0]["referencia_cliente"].ToString(), fontTitle));

            AddLabelValueCell(mainTable, "ARRIVAL:", dt.Rows[0]["fecha_llegada"].ToString(), fontNormal);
            AddLabelValueCell(mainTable, "CUSTOMER:", dt.Rows[0]["Nom"].ToString(), fontNormal);
            AddLabelValueCell(mainTable, "CARRIER:", dt.Rows[0]["Nombre"].ToString(), fontNormal);
            AddLabelValueCell(mainTable, "TRAILER:", dt.Rows[0]["caja"].ToString(), fontNormal);

            mainTable.AddCell(CreateEmptyCell(""));

            // QR Code
            BarcodeQRCode qrCode = new BarcodeQRCode(dt.Rows[0]["no_control"].ToString().ToUpper(), 100, 100, null);
            Image imgQr = qrCode.GetImage();
            imgQr.ScaleAbsolute(105f, 105f);

            PdfPCell qrCell = new PdfPCell(imgQr);
            qrCell.Border = Rectangle.NO_BORDER;
            qrCell.HorizontalAlignment = Element.ALIGN_CENTER;
            mainTable.AddCell(qrCell);

            // Texto final
            mainTable.AddCell(CreateCenteredCell("Received " + TotalBultos + " " + dt.Rows[0]["DESCB"].ToString(), fontHighlight));
            mainTable.AddCell(CreateEmptyCell(""));

            document.Add(mainTable);
            document.Close();
            writer.Close();

            return Convert.ToBase64String(mem.ToArray());
        }

        // Métodos auxiliares
        private static PdfPCell CreateCenteredCell(string text, Font font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.Border = Rectangle.NO_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.PaddingTop = 2;
            cell.PaddingBottom = 2;
            return cell;
        }

        private static PdfPCell CreateEmptyCell(string text)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text));
            cell.Border = Rectangle.NO_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            return cell;
        }

        private static void AddLabelValueCell(PdfPTable table, string label, string value, Font font)
        {
            PdfPCell cell = new PdfPCell();
            cell.Border = Rectangle.NO_BORDER;

            Phrase phrase = new Phrase();
            phrase.Add(new Chunk(label + " ", font));
            phrase.Add(new Chunk(value, font));

            cell.AddElement(phrase);
            table.AddCell(cell);
        }

        private static string AddZero(string Bulto)
        {
            string Rturn = Bulto;
            int bbs = int.Parse(Bulto);
            if (bbs < 10)
            {
                Rturn = "000" + Bulto;
            }
            if (bbs < 100 && bbs >= 10)
            {
                Rturn = "00" + Bulto;
            }
            if (bbs < 1000 && bbs >= 100)
            {
                Rturn = "0" + Bulto;
            }
            return Rturn;
        }
    }
}