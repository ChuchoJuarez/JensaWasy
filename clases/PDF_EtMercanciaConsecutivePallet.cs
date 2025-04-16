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
    public class PDF_EtMercanciaConsecutivePallet
    {        
        public static string GenerarReporte(string nomarch, DataTable dt, string Packing, string StrBodega)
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
            System.Diagnostics.Debug.WriteLine("Start pdf");
           foreach(string Pr in ListaPackins)
            {
                ServiceSQL data = new ServiceSQL("Dst_spr_etiquetaSerieConsecutivePallet", true);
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

                        PdfPTable table2;
                        table2 = new PdfPTable(2);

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
                                    FirmaSh.ScalePercent(13f);
                                    FirmaSh.SetAbsolutePosition(document.PageSize.Width - 200f, document.PageSize.Height - 35f);
                                    document.Add(FirmaSh);
                                }
                            }
                        }

                        cell = new PdfPCell(new Paragraph(Etiq["no_controlE"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
                        cell.Border = Rectangle.NO_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);
                        
                        cell = new PdfPCell(new Paragraph("" + dt.Rows[0]["REFERENCIA"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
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
                        else if (kuser == "HESSEN")
                        {
                            cell = new PdfPCell(new Paragraph("PO: " + Etiq["Packlist"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.BOLD)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            table.AddCell(cell);
                        }
                        else
                        {
                            cell = new PdfPCell(new Paragraph("Packing: " + Etiq["Packlist"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.BOLD)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            table.AddCell(cell);
                        }
                        

                        if(kuser == "HESSEN")
                        {
                            cell = new PdfPCell(new Paragraph("OF: " + Etiq["OF"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            table.AddCell(cell);

                            cell = new PdfPCell(new Paragraph($"{MercanciaNo}/{TblMercancia.Rows.Count}", FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                            table.AddCell(cell);

                            cell = new PdfPCell(new Paragraph("Date: " + dt.Rows[0]["Fecha_Llegada"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            table.AddCell(cell);

                            System.Diagnostics.Debug.WriteLine("Total: " + TblMercancia.Rows.Count);
                            System.Diagnostics.Debug.WriteLine("Count " + MercanciaNo);


                        }
                        else
                        {

                            cell = new PdfPCell(new Paragraph("# Part: " + Etiq["no_parte"].ToString() +"  Quantity: "+ Etiq["cantidad"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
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

                        /*
                         * Este if statement es por si se llega a cambiar por un codigo de QR
                         * 
                         */
                        if (true == true)
                        {

                            BarcodeQRCode qrCode = new BarcodeQRCode(Etiq["id"].ToString(), 100, 100, null);
                            Image imgQr = qrCode.GetImage();
                            imgQr.ScaleAbsolute(50f, 50f); // Tamaño ajustado para QR
                            cell = new PdfPCell(imgQr);
                            cell.Border = Rectangle.BOTTOM_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            table.AddCell(cell);

                        }
                        

                        


                        cell = new PdfPCell(new Paragraph(""));
                        cell.BorderWidth = 1;
                        cell.Border = Rectangle.BOTTOM_BORDER;
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);
                        
                        if (kuser == "MEXUS")
                        {
                            cell = new PdfPCell(new Paragraph("ExpirationDate: " + Etiq["expirationdate"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            table.AddCell(cell);

                            cell = new PdfPCell(new Paragraph("# Pallet: " + Etiq["id"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.BOLD)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            table.AddCell(cell);

                        }
                        else
                        {
                            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            table.AddCell(cell);
                        }

                        if(kuser == "HESSEN")
                        {

                           

                            cell = new PdfPCell(new Paragraph(Etiq["Cliente"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            table.AddCell(cell);




                            /////

                            //table.TotalWidth = document.PageSize.Width - 50;
                            //table.LockedWidth = true;

                            //System.Diagnostics.Debug.WriteLine("Total page width: " + table.TotalWidth);

                            //table.SetWidthPercentage(new float[] { 12.5f, 12.5f, 12.5f, 12.5f, 12.5f, 12.5f, 12.5f }, document.PageSize);




                            table2.TotalWidth = document.PageSize.Width - 25;
                            table2.LockedWidth = true;
                            float[] width2 = { 25f, 25f };
                            table2.SetWidthPercentage(width2, document.PageSize);
                            table2.DefaultCell.Border = Rectangle.RECTANGLE;

                            
                            
                            cell = new PdfPCell(new Paragraph("Cantidad: " + Etiq["cantidad"].ToString() + "        Unidad: " + Etiq["unidad"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL) ));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            cell.Colspan = 2;
                            table2.AddCell(cell);

                            cell = new PdfPCell(new Paragraph("Cantidad: " + Etiq["cantidadBulto"].ToString() + "        Unidad: " + Etiq["unidadBulto"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            cell.Colspan = 2;
                            table2.AddCell(cell);
                            
                            cell = new PdfPCell(new Paragraph("Total "+ Etiq["unidadBulto"].ToString().Trim() + ": " + Etiq["Total Etiquetas"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            cell.Colspan = 1;
                            table2.AddCell(cell);

                            cell = new PdfPCell(new Paragraph("T-" + Etiq["tarima"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            cell.Colspan = 1;
                            table2.AddCell(cell);
                            

                        }
                        else
                        {

                            cell = new PdfPCell(new Paragraph("Customer: T-" + Etiq["Cliente"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            table.AddCell(cell);
                        
                            cell = new PdfPCell(new Paragraph("Seccion: " + Etiq["Seccion"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            table.AddCell(cell);                      
                        
                            cell = new PdfPCell(new Paragraph("Desc: " + Etiq["descripcion"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                            cell.Border = Rectangle.NO_BORDER;
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            table.AddCell(cell);                        

                        }


                        Paragraph p2 = new Paragraph("");
                        document.Add(p2);
                        document.Add(table);

                        if(kuser == "HESSEN")
                            document.Add(table2);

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