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
    public class PDF_EtMercancia

    {    
        public static string GenerarReporte(string nomarch, DataTable dt, string Packing, string StrBodega, bool PalletIdFlag = false)
        {
            String kuser = System.Configuration.ConfigurationManager.AppSettings["kuser"];
            String ConnectionSlamnet = System.Configuration.ConfigurationManager.AppSettings["ConnectionSlamnet"];
            var pgSize = new Rectangle(216, 288);
            //Document document = new Document(PageSize.A4, 25, 25, 30, 30);
            Document document = new Document(pgSize, 25, 25, 30,30);
            string valor = "";
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            document.Open();
            

            List<string> ListaPackins = new List<string>();
            if (Packing == "0")
            {
                ServiceSQL data = new ServiceSQL("SPS_Packings_Entrada", true);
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
           foreach(string Pr in ListaPackins)
            {
                ServiceSQL data = new ServiceSQL("PDF_ImpresionesNumPartes", true);
                data.SetParameters("@PackList", Pr);
                data.SetParameters("@Control", dt.Rows[0]["no_control"].ToString());
                DataTable TblMercancia = data.GetDataTable();
                if (TblMercancia.Rows.Count > 0)
                {
                    int CantidadMercancia = TblMercancia.Rows.Count;
                    int MercanciaNo = 1;
                    foreach (DataRow Etiq in TblMercancia.Rows)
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
                                cell = new PdfPCell();
                                cell = new PdfPCell(new Paragraph(Info.Rows[0]["Nombre"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 6, Font.BOLD)));
                                cell.Border = 0;
                                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                                table.AddCell(cell);
                                cell = new PdfPCell(new Paragraph(Info.Rows[0]["Direccion"].ToString() + " " + Info.Rows[0]["Cd"].ToString() + " " + Info.Rows[0]["CP"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 5, Font.BOLD)));
                                cell.Border = Rectangle.NO_BORDER;
                                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                                table.AddCell(cell);
                            }
                            else
                            {
                                cell = new PdfPCell();
                                cell = new PdfPCell(new Paragraph("\n \n", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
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
                                    FirmaSh.ScalePercent(13f);
                                    FirmaSh.SetAbsolutePosition(document.PageSize.Width - 30f, document.PageSize.Height - 45f);
                                    document.Add(FirmaSh);
                                }
                            }
                        }

                        cell = new PdfPCell(new Paragraph("Entry: "+Etiq["no_controlE"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                        cell.Border = Rectangle.TOP_BORDER;
                        cell.BorderWidth = 2;
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        table.AddCell(cell);
                        
                        cell = new PdfPCell(new Paragraph("Reference: " + dt.Rows[0]["REFERENCIA"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Packing: " + Etiq["Packlist"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Part Num: " + Etiq["no_parte"].ToString() +"  Quantity: "+ Etiq["cantidad"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        table.AddCell(cell);
                        cell = new PdfPCell(new Paragraph("Customer: " + Etiq["Cliente"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Section: " + Etiq["Seccion"].ToString() + " " + " Rack: " + Etiq["Rack"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Serie: " + Etiq["serie"].ToString() , FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Description: " + Etiq["descripcion"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph(""));
                        cell.BorderWidth = 1;
                        cell.Border = Rectangle.NO_BORDER; 
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);
                     

                        BarcodeQRCode qrCode = new BarcodeQRCode(Etiq["no_parte"].ToString().ToUpper() + "/" + Etiq["cantidad"].ToString().ToString().ToUpper(), 100, 100, null);
                        Image imgQr = qrCode.GetImage();
                        imgQr.ScaleAbsolute(55f, 55f); // Tamaño ajustado para QR
                        cell = new PdfPCell(imgQr);
                        cell.BorderWidth = 0;
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph(""));
                        cell.BorderWidth = 1;
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        table.AddCell(cell);


                       

                        Paragraph p2 = new Paragraph("");
                        document.Add(p2);
                        document.Add(table);
                        MercanciaNo++;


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