using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.qrcode;
using Newtonsoft.Json;
using TrazabilidadJansa.clases;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace TrazabilidadJansa.clases
{
    public class PDF_EtMercanciaSerie
    {
        public static string GenerarReporte(string nomarch, DataTable dt, string Packing, string StrBodega,string StrClienteID)
        {
            String kuser = System.Configuration.ConfigurationManager.AppSettings["kuser"];
            var pgSize = new Rectangle(216, 288);            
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

            System.Diagnostics.Debug.WriteLine("NIPPON IN HERE");

            int packingNo = 1;
            foreach (string Pr in ListaPackins)
            {
                document.NewPage();

                System.Diagnostics.Debug.WriteLine("NIPPON count: " + packingNo);

                ServiceSQL data = new ServiceSQL("Dst_spr_etiquetaMasterSerie", true);
                data.SetParameters("@MasterSkidNumber", Pr);
                data.SetParameters("@Control", dt.Rows[0]["no_control"].ToString());               
                DataTable TblMercancia = data.GetDataTable();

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

                DataTable Info = SQLDBConn.DevolverTabla("select oficina as Nombre,direccion + ' ' + direccion2 as Direccion" +
                " ,ciudad_estado + ' ' + pais as Cd,'Zip:' + cp as CP" +
                " ,'Ph: ' + telefono as Tel,pagina_web, ImprimeHeaderReportes,  ImprimeLogoReportes," +
                " isnull(LogoB64,'''') as Logo,ImprimeHeaderEtiqueta,ImprimeLogoEtiqueta" +
                " from[dbo].[dst_cat_oficina] where id = " + StrBodega);

                if (Info.Rows.Count > 0)
                {
                    if (Info.Rows[0]["Logo"].ToString().Length > 0)
                    {
                        Byte[] imageBytes = Convert.FromBase64String(Info.Rows[0]["Logo"].ToString());
                        iTextSharp.text.Image FirmaSh = iTextSharp.text.Image.GetInstance(imageBytes);
                        FirmaSh.ScalePercent(40f);
                        FirmaSh.SetAbsolutePosition(document.PageSize.Width - 60f, document.PageSize.Height-70);
                        document.Add(FirmaSh);
                    }
                }                

                cell = new PdfPCell(new Paragraph(""));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);                             

                cell = new PdfPCell(new Paragraph("PALLET ID #" + TblMercancia.Rows[0]["PALLETID"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                

                BarcodeQRCode qrcode = new BarcodeQRCode(Pr + ","+TblMercancia.Rows[0]["CANTIDAD"].ToString()+","+ TblMercancia.Rows[0]["NO_PARTE"].ToString().ToUpper()+","+ TblMercancia.Rows[0]["PALLETID"].ToString()+","+ TblMercancia.Rows[0]["CAJA"].ToString(), 1,1,null);
                var image = qrcode.GetImage();
                var mask = qrcode.GetImage();
                mask.MakeMask();
                image.ImageMask = mask;
                image.ScaleAbsolute(110f, 110f);
                cell = new PdfPCell(image);
                cell.BorderWidth = 0;
                cell.Border = Rectangle.NO_BORDER;
                
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);                

                cell = new PdfPCell(new Paragraph("OSM PART No: " + TblMercancia.Rows[0]["NO_PARTE"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                if (TblMercancia.Rows[0]["CLIENTE"].ToString() == "2")
                {
                    cell = new PdfPCell(new Paragraph("QUANTITY: " + TblMercancia.Rows[0]["CANTIDAD"].ToString() + " METERS", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                }
                else
                {
                    cell = new PdfPCell(new Paragraph("QUANTITY: " + TblMercancia.Rows[0]["CANTIDAD"].ToString() + " PALLET", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }
                
                cell = new PdfPCell(new Paragraph(Pr, FontFactory.GetFont(FontFactory.COURIER, 16, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                if(TblMercancia.Rows[0]["CLIENTE"].ToString()=="2")
                {
                    cell = new PdfPCell(new Paragraph("FTZ # " + TblMercancia.Rows[0]["FTZ_NIPPON"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 16, Font.BOLD)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                }
                else
                {
                    cell = new PdfPCell(new Paragraph("BATCH # " + TblMercancia.Rows[0]["SERIE"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 16, Font.BOLD)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    double pesokg = Math.Round(float.Parse(TblMercancia.Rows[0]["PESO"].ToString()) / 2.205,2);

                    cell = new PdfPCell(new Paragraph("WEIGHT " + TblMercancia.Rows[0]["PESO"].ToString() +" LBS || "+ pesokg.ToString() + " KGS", FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }

                cell = new PdfPCell(new Paragraph("TRAILER # " + TblMercancia.Rows[0]["CAJA"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                Paragraph p2 = new Paragraph("");
                document.Add(p2);
                document.Add(table);                                      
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