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
            // Medidas en puntos (1 punto = 1/72 pulgada)
            float anchoEtiqueta = 4.5f * 72; // 3 pulgadas de ancho
            float altoEtiqueta =5.5f * 72;  // 2 pulgadas de alto (ajusta según tu etiqueta)

            var pgSize = new Rectangle(anchoEtiqueta, altoEtiqueta);
            Document document = new Document(pgSize, 2, 2, 6, 2);
            var mem = new MemoryStream();
            string valor = "";
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            document.Open();

            bool imprimeheader = false;
            SQLDBConn.Crearconexion("ConectJensa");
            DataTable Info = SQLDBConn.DevolverTabla("select Nombre as Nombre,direccion as Direccion, coordenadas as Coordenadas" +
                " ,ciudad_estado + ' ' + pais as Cd,'Zip:' + cp as CP" +
                " ,'Ph: ' + telefono as Tel,pagina_web, ImprimeHeaderReportes,  ImprimeLogoReportes," +
                " isnull(Logo,'''') as Logo,ImprimeHeaderEtiqueta,ImprimeLogoEtiqueta" +
                " from Bodegas where id = " + StrBodega);

            if (Info.Rows.Count > 0)
            {

                if ((bool)Info.Rows[0]["ImprimeHeaderEtiqueta"])
                {
                    imprimeheader = true;
                }
            }

            for (int i = int.Parse(Desde); i <= int.Parse(Hasta); i++)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    document.NewPage();
                    Font _standardFont = new Font(Font.FontFamily.COURIER, 8, Font.NORMAL, BaseColor.BLACK);
                    PdfPTable table;
                    PdfPCell cell;
                    Paragraph p = new Paragraph("");
                    document.Add(p);
                    table = new PdfPTable(1);
                    table.TotalWidth = document.PageSize.Width - 25;
                    table.LockedWidth = true;
                    float[] widthIs = { 50f };
                    table.SetWidthPercentage(widthIs, document.PageSize);
                    table.DefaultCell.Border = Rectangle.RECTANGLE;

                    if (imprimeheader)
                    {
                        cell = new PdfPCell();
                        cell = new PdfPCell(new Paragraph(Info.Rows[0]["Nombre"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD)));
                        cell.Border = 0;
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        table.AddCell(cell);
                        cell = new PdfPCell(new Paragraph(Info.Rows[0]["Direccion"].ToString() + " " + Info.Rows[0]["Cd"].ToString() + " " + Info.Rows[0]["CP"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        table.AddCell(cell);
                    }
                    else
                    {
                        cell = new PdfPCell();
                        cell = new PdfPCell(new Paragraph("\n ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
                        cell.Border = 0;
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        table.AddCell(cell);
                    }
                    if ((bool)Info.Rows[0]["ImprimeLogoEtiqueta"])
                    {
                        if (Info.Rows[0]["Logo"].ToString().Length > 0)
                        {
                            Byte[] imageBytes = Convert.FromBase64String(Info.Rows[0]["Logo"].ToString());
                            iTextSharp.text.Image FirmaSh = iTextSharp.text.Image.GetInstance(imageBytes);
                            FirmaSh.ScalePercent(10f);
                            FirmaSh.SetAbsolutePosition(document.PageSize.Width - 30f, document.PageSize.Height - 25f);
                            document.Add(FirmaSh);
                        }
                    }


                    Header_Etiqueta EmpresaData = new Header_Etiqueta();
                    document.Add(EmpresaData.HeaderEmpresa(StrBodega, document));
                    cell = new PdfPCell();

                    cell = new PdfPCell(new Paragraph("Entry: " + dr["no_control"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 14, Font.BOLD)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("Invoice: " + dr["factura"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 14, Font.NORMAL)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("No Order: " + dr["numero_orden"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 14, Font.NORMAL)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    table.AddCell(cell);


                    cell = new PdfPCell(new Paragraph("Arrival: " + dr["fecha_llegada"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 14, Font.NORMAL)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    table.AddCell(cell);
                    cell = new PdfPCell(new Paragraph("Customer: " + dr["Nom"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 14, Font.NORMAL)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    table.AddCell(cell);
                    cell = new PdfPCell(new Paragraph("Carrier: " + dr["Nombre"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 14, Font.NORMAL)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    table.AddCell(cell);
                    cell = new PdfPCell(new Paragraph("Trailer: " + dr["caja"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 14, Font.NORMAL)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 14, Font.NORMAL)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph(""));
                    cell.BorderWidth = 1;
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph(""));
                    cell.BorderWidth = 0;
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                    cell = new PdfPCell(new Paragraph(""));
                    cell.BorderWidth = 0;
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    BarcodeQRCode qrCode = new BarcodeQRCode(dr["no_control"].ToString() + AddZero(i.ToString()) + AddZero(Hasta), 100, 100, null);
                    Image imgQr = qrCode.GetImage();
                    imgQr.ScaleAbsolute(95f, 95f); // Tamaño ajustado para QR
                    cell = new PdfPCell(imgQr);
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph(""));
                    cell.BorderWidth = 1;
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);


                    cell = new PdfPCell(new Paragraph(i.ToString() + "/" + TotalBultos, FontFactory.GetFont(FontFactory.COURIER, 18, Font.NORMAL)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    table.AddCell(cell);
                    
                    Paragraph p2 = new Paragraph("");
                    document.Add(p2);
                    document.Add(table);
                }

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
            if (bbs < 100 && bbs >= 10)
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