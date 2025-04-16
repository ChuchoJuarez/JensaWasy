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
    public class PDF_EtMercancia2
    {
        public static string GenerarReporte(string nomarch, DataTable dt, string Packing, string StrBodega)
        {
            String kuser = System.Configuration.ConfigurationManager.AppSettings["kuser"];
            var pgSize = new Rectangle(216, 288);
            //Document document = new Document(PageSize.A4, 25, 25, 30, 30);
            Document document = new Document(pgSize, 25, 25, 30, 30);
            string valor = "";
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            document.Open();


            List<string> ListaPackins = new List<string>();
            if (Packing == "0")
            {
                ServiceSQL data = new ServiceSQL("Dst_spr_PackinEntrada", true);
                data.SetParameters("@Control", dt.Rows[0]["no_control"].ToString());
                DataTable TblPackings = data.GetDataTable();
                if (TblPackings.Rows.Count > 0)
                {
                    foreach (DataRow Rp in TblPackings.Rows)
                    {
                        ListaPackins.Add(Rp["packlist"].ToString());
                    }
                }
            }
            else
            {
                ListaPackins.Add(Packing);
            }
            int packingNo = 1;
            foreach (string Pr in ListaPackins)
            {
                ServiceSQL data = new ServiceSQL("Dst_spr_etiquetaSerie", true);
                data.SetParameters("@PackList", Pr);
                data.SetParameters("@Control", dt.Rows[0]["no_control"].ToString());
                DataTable TblMercancia = data.GetDataTable();
                if (TblMercancia.Rows.Count > 0)
                {
                    int CantidadMercancia = TblMercancia.Rows.Count;
                    int MercanciaNo = 1;
                    foreach (DataRow Etiq in TblMercancia.Rows)
                    {
                        int cantidad = int.Parse(Etiq["cantidad"].ToString());

                        for (int i = 1; i <= cantidad; i++)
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

                            /*Header_Etiqueta EmpresaData = new Header_Etiqueta();
                            document.Add(EmpresaData.HeaderEmpresa(StrBodega, document));*/

                            SQLDBConn.Crearconexion("ConectJensa");
                            DataTable Info = SQLDBConn.DevolverTabla("select oficina as Nombre,direccion + ' ' + direccion2 as Direccion" +
                                " ,ciudad_estado + ' ' + pais as Cd,'Zip:' + cp as CP" +
                                " ,'Ph: ' + telefono as Tel,pagina_web, ImprimeHeaderReportes,  ImprimeLogoReportes," +
                                " isnull(LogoB64,'''') as Logo,ImprimeHeaderEtiqueta,ImprimeLogoEtiqueta" +
                                " from[dbo].[dst_cat_oficina] where id = " + StrBodega);

                            if (Info.Rows.Count > 0)
                            {

                                if ((bool)Info.Rows[0]["ImprimeHeaderEtiqueta"])
                                {
                                    cell = new PdfPCell();
                                    cell = new PdfPCell(new Paragraph(Info.Rows[0]["Nombre"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 6, Font.BOLD)));
                                    cell.Border = 0;
                                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                                    table.AddCell(cell);
                                    cell = new PdfPCell(new Paragraph(Info.Rows[0]["Direccion"].ToString() + " " + Info.Rows[0]["CP"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 5, Font.BOLD)));
                                    cell.Border = Rectangle.BOTTOM_BORDER;
                                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                                    table.AddCell(cell);
                                }
                                else
                                {
                                    cell = new PdfPCell();
                                    cell = new PdfPCell(new Paragraph("\n ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
                                    cell.Border = 0;
                                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                                    table.AddCell(cell);
                                }
                                if ((bool)Info.Rows[0]["ImprimeLogoEtiqueta"])
                                {
                                    if (Info.Rows[0]["Logo"].ToString().Length > 0)
                                    {
                                        Byte[] imageBytes = Convert.FromBase64String(Info.Rows[0]["Logo"].ToString());
                                        iTextSharp.text.Image FirmaSh = iTextSharp.text.Image.GetInstance(imageBytes);
                                        FirmaSh.ScalePercent(40f);
                                        FirmaSh.SetAbsolutePosition(document.PageSize.Width - 205, document.PageSize.Height - 70);
                                        document.Add(FirmaSh);
                                    }
                                }
                            }

                            cell = new PdfPCell(new Paragraph(Etiq["no_controlE"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.BOLD)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            table.AddCell(cell);

                            cell = new PdfPCell(new Paragraph("" + dt.Rows[0]["REFERENCIA_INTERNA"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            table.AddCell(cell);

                            if (kuser == "NIPPON")
                            {
                                cell = new PdfPCell(new Paragraph("Master Skid Number: " + Etiq["Packlist"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                                cell.Border = Rectangle.NO_BORDER;
                                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                                table.AddCell(cell);
                            }
                            else
                            {
                                cell = new PdfPCell(new Paragraph("Packing: ", FontFactory.GetFont(FontFactory.COURIER, 15, Font.BOLD)));
                                cell.Border = Rectangle.NO_BORDER;
                                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                                table.AddCell(cell);
                                cell = new PdfPCell(new Paragraph(Etiq["Packlist"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 20, Font.BOLD)));
                                cell.Border = Rectangle.NO_BORDER;
                                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                                table.AddCell(cell);
                            }

                            cell = new PdfPCell(new Paragraph("# Part: " + Etiq["no_parte"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            table.AddCell(cell);

                            cell = new PdfPCell(new Paragraph(""));
                            cell.BorderWidth = 1;
                            cell.Border = Rectangle.TOP_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            table.AddCell(cell);


                            BarcodeQRCode qrCode = new BarcodeQRCode(Etiq["no_parte"].ToString().ToUpper() + "/" + Etiq["cantidad"].ToString(), 100, 100, null);
                            Image imgQr = qrCode.GetImage();
                            imgQr.ScaleAbsolute(50f, 50f); // Tamaño ajustado para QR
                            cell = new PdfPCell(imgQr);
                            cell.Border = Rectangle.BOTTOM_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            table.AddCell(cell);


                            cell = new PdfPCell(new Paragraph(""));
                            cell.BorderWidth = 1;
                            cell.Border = Rectangle.BOTTOM_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            table.AddCell(cell);

                            cell = new PdfPCell(new Paragraph(i + " of " + cantidad, FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            table.AddCell(cell);

                            cell = new PdfPCell(new Paragraph("Desc: " + Etiq["descripcion"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            table.AddCell(cell);

                            cell = new PdfPCell(new Paragraph("" + Etiq["Cliente"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.BOLD)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            table.AddCell(cell);

                            cell = new PdfPCell(new Paragraph("Seccion: " + Etiq["Seccion"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            table.AddCell(cell);

                            Paragraph p2 = new Paragraph("");
                            document.Add(p2);
                            document.Add(table);
                            MercanciaNo++;
                        }
                    }
                }
                packingNo++;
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