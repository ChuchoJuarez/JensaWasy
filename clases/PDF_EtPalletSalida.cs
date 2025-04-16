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
    public class PDF_EtPalletSalida
    {

        public static string GenerarReporteMexus(string nomarch, DataTable dt, string Pallet, string StrBodega, string StrNoControl = "")
        {
            string kuser = System.Configuration.ConfigurationManager.AppSettings["kuser"];


            var pgSize = new Rectangle(216, 288);
            Document document = new Document(pgSize, 2, 2, 6, 2);
            var mem = new MemoryStream();
            string valor = "";
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            document.Open();
            document.NewPage();
            Font _standardFont = new Font(Font.FontFamily.COURIER, 8, Font.NORMAL, BaseColor.BLACK);
            PdfPTable table;
            PdfPCell cell;

            foreach (DataRow dr in dt.Rows)
            {
                for (int i = 0; i < Int32.Parse(dr["quantityBundle"].ToString()); i++)
                {



                    document.NewPage();
                    Paragraph p = new Paragraph("");
                    document.Add(p);
                    table = new PdfPTable(1);
                    table.TotalWidth = document.PageSize.Width - 25;
                    table.LockedWidth = true;
                    float[] widthIs = { 50f };
                    table.SetWidthPercentage(widthIs, document.PageSize);
                    table.DefaultCell.Border = Rectangle.RECTANGLE;
                    Header_Etiqueta EmpresaData = new Header_Etiqueta();
                    document.Add(EmpresaData.HeaderEmpresa(StrBodega, document));
                    cell = new PdfPCell();

                    if (dr["directo"].ToString() == "1")
                    {
                        cell = new PdfPCell(new Paragraph(dr["DescB"].ToString().Trim() + "", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);
                    }
                    else
                    {
                        cell = new PdfPCell(new Paragraph(dr["DescB"].ToString().Trim() + ":", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);
                    }

                    if (kuser == "MEXUS")
                    {
                        //numero_control_orden
                        cell = new PdfPCell(new Paragraph(dr["numero_control_orden"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 20, Font.BOLD)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                    }
                    else if (kuser == "LAREDO")
                    {

                        cell = new PdfPCell(new Paragraph(StrNoControl, FontFactory.GetFont(FontFactory.COURIER, 20, Font.BOLD)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);
                    }
                    else
                    {
                        cell = new PdfPCell(new Paragraph(dr["no_pallet"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 20, Font.BOLD)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                    }



                    cell = new PdfPCell(new Paragraph("Date: " + dr["fecha_gen"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    table.AddCell(cell);

                    if (dr["directo"].ToString() == "1")
                    {


                        if (kuser == "MEXUS")
                        {
                            cell = new PdfPCell(new Paragraph("Part: " + dr["no_parte"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            table.AddCell(cell);


                            cell = new PdfPCell(new Paragraph("Description: " + dr["descripcion"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            table.AddCell(cell);

                            cell = new PdfPCell(new Paragraph("Bundle #: " + (i + 1) + "/" + dr["quantityBundle"].ToString() + "    Unit: " + dr["DescB"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            table.AddCell(cell);

                            cell = new PdfPCell(new Paragraph("Quantity: " + (Int32.Parse(dr["cantidad_salida"].ToString()) / Int32.Parse(dr["quantityBundle"].ToString())) + "   Unit: " + dr["unitDescription"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            table.AddCell(cell);



                        }
                        else
                        {
                            cell = new PdfPCell(new Paragraph("Hour: " + dr["hora_gen"].ToString() + "   Bundle: " + dr["Qty2"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            table.AddCell(cell);
                        }




                    }
                    else
                    {
                        cell = new PdfPCell(new Paragraph("Hour: " + dr["hora_gen"].ToString() + "   Qty: " + dr["Qty"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        table.AddCell(cell);
                    }
                    cell = new PdfPCell(new Paragraph(""));
                    cell.BorderWidth = 1;
                    cell.Border = Rectangle.TOP_BORDER;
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

                    if (dr["directo"].ToString() == "1")
                    {

                        BarcodeQRCode qrCode = new BarcodeQRCode(dr["no_pallet"].ToString(), 100, 100, null);
                        Image imgQr = qrCode.GetImage();
                        imgQr.ScaleAbsolute(70f, 70f); // Tamaño ajustado para QR
                        cell = new PdfPCell(imgQr);
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);
                    }
                    else
                    {


                        BarcodeQRCode qrCode = new BarcodeQRCode(dr["no_pallet"].ToString() + "/" + dr["Qty"].ToString(), 100, 100, null);
                        Image imgQr = qrCode.GetImage();
                        imgQr.ScaleAbsolute(70f, 70f); // Tamaño ajustado para QR
                        cell = new PdfPCell(imgQr);
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);
                    }

                    cell = new PdfPCell(new Paragraph(""));
                    cell.BorderWidth = 1;
                    cell.Border = Rectangle.BOTTOM_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("Customer: " + dr["Nom"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    table.AddCell(cell);
                    cell = new PdfPCell(new Paragraph("Carrier: " + dr["Nombre"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    table.AddCell(cell);
                    cell = new PdfPCell(new Paragraph("Trailer: " + dr["caja"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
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
        public static string GenerarReporte(string nomarch, DataTable dt, string Pallet, string StrBodega, string StrNoControl = "")
        {
            //String kuser = System.Configuration.ConfigurationManager.AppSettings["kuser"];
            string kuser = System.Configuration.ConfigurationManager.AppSettings["kuser"];


            var pgSize = new Rectangle(216, 288);
            Document document = new Document(pgSize, 2, 2, 6, 2);
            var mem = new MemoryStream();
            string valor = "";
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            document.Open();
            document.NewPage();
            Font _standardFont = new Font(Font.FontFamily.COURIER, 8, Font.NORMAL, BaseColor.BLACK);
            PdfPTable table;
            PdfPCell cell;

            foreach (DataRow dr in dt.Rows)
            {
                document.NewPage();
                Paragraph p = new Paragraph("");
                document.Add(p);
                table = new PdfPTable(1);
                table.TotalWidth = document.PageSize.Width - 25;
                table.LockedWidth = true;
                float[] widthIs = { 50f };
                table.SetWidthPercentage(widthIs, document.PageSize);
                table.DefaultCell.Border = Rectangle.RECTANGLE;
                Header_Etiqueta EmpresaData = new Header_Etiqueta();
                document.Add(EmpresaData.HeaderEmpresa(StrBodega, document));
                cell = new PdfPCell();

                if (dr["directo"].ToString() == "1")
                {
                    cell = new PdfPCell(new Paragraph(dr["DescB"].ToString().Trim() + "", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }
                else
                {
                    cell = new PdfPCell(new Paragraph(dr["DescB"].ToString().Trim() + ":", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }

                if (kuser == "MEXUS" || kuser == "LAREDO")
                {
                    cell = new PdfPCell(new Paragraph(StrNoControl, FontFactory.GetFont(FontFactory.COURIER, 20, Font.BOLD)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                }
                else
                {
                    cell = new PdfPCell(new Paragraph(dr["no_pallet"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 20, Font.BOLD)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                }



                cell = new PdfPCell(new Paragraph("Date: " + dr["fecha_gen"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                if (dr["directo"].ToString() == "1")
                {


                    if (kuser == "MEXUS")
                    {
                        cell = new PdfPCell(new Paragraph("Hour: " + dr["hora_gen"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Bundle: " + dr["quantityBundle"].ToString() + "    Unit: " + dr["DescB"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        table.AddCell(cell);

                    }
                    else
                    {
                        cell = new PdfPCell(new Paragraph("Hour: " + dr["hora_gen"].ToString() + "   Bundle: " + dr["Qty2"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        table.AddCell(cell);
                    }




                }
                else
                {
                    cell = new PdfPCell(new Paragraph("Hour: " + dr["hora_gen"].ToString() + "   Qty: " + dr["Qty"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    table.AddCell(cell);
                }
                cell = new PdfPCell(new Paragraph(""));
                cell.BorderWidth = 1;
                cell.Border = Rectangle.TOP_BORDER;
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

                if (dr["directo"].ToString() == "1")
                {
                    BarcodeQRCode qrCode = new BarcodeQRCode(dr["no_pallet"].ToString(), 100, 100, null);
                    Image imgQr = qrCode.GetImage();
                    imgQr.ScaleAbsolute(70f, 70f); // Tamaño ajustado para QR
                    cell = new PdfPCell(imgQr);
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }
                else
                {
                    BarcodeQRCode qrCode = new BarcodeQRCode(dr["no_pallet"].ToString() + "/" + dr["Qty"].ToString(), 100, 100, null);
                    Image imgQr = qrCode.GetImage();
                    imgQr.ScaleAbsolute(70f, 70f); // Tamaño ajustado para QR
                    cell = new PdfPCell(imgQr);
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }

                cell = new PdfPCell(new Paragraph(""));
                cell.BorderWidth = 1;
                cell.Border = Rectangle.BOTTOM_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Customer: " + dr["Nom"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph("Carrier: " + dr["Nombre"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph("Trailer: " + dr["caja"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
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