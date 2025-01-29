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
    public class PDF_ImpID
    {
        public static string GenerarReporte(string nomarch, DataTable dt, string Pallet)
        {
            var pgSize = new Rectangle(216, 288);
            // Document document = new Document(pgSize, 2, 2, 6, 2);
            Document document = new Document(new Rectangle(200f, 315f).Rotate(), 35f, 35f, 0f, 0f);

            var mem = new MemoryStream();
            string valor = "";
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            document.Open();
            int nl = 1;
            foreach (DataRow dr in dt.Rows)
            {
                document.NewPage();
                Font _standardFont = new Font(Font.FontFamily.HELVETICA, 8, Font.NORMAL, BaseColor.BLACK);
                PdfPTable table;
                PdfPCell cell;

                Paragraph p = new Paragraph("");
                document.Add(p);
                table = new PdfPTable(1);
                table.TotalWidth = document.PageSize.Width;
                table.LockedWidth = true;
                float[] widthIs = { 100f };
                table.SetWidthPercentage(widthIs, document.PageSize);
                table.DefaultCell.Border = Rectangle.RECTANGLE;
                /*   Header_Etiqueta EmpresaData = new Header_Etiqueta();
                   document.Add(EmpresaData.HeaderEmpresa(StrBodega, document));*/
                cell = new PdfPCell();
                //DescB
                //cell = new PdfPCell(new Paragraph("Pallet/bundle:", FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD)));

                cell = new PdfPCell(new Paragraph("RECICLADOS K", FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
                cell.BorderWidth = 0;
                cell.BorderColor = new iTextSharp.text.BaseColor(207, 145, 144);
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                cell.BackgroundColor = new iTextSharp.text.BaseColor(207, 145, 144);
                table.AddCell(cell);


                cell = new PdfPCell(new Paragraph("TEXAS CASH CARD", FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);


                cell = new PdfPCell(new Paragraph("619 E Saunders St, Laredo TX 78041", FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.ITALIC, BaseColor.GRAY)));
                cell.BorderWidth = 0;
                cell.Border = Rectangle.TOP_BORDER;
                cell.BorderColorTop = BaseColor.GRAY;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Reg #2780417", FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.ITALIC, BaseColor.GRAY)));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                PdfPTable tablen = new PdfPTable(3);
                tablen.TotalWidth = document.PageSize.Width;
                tablen.LockedWidth = true;
                tablen.SetWidthPercentage(new float[] { 55f, 105f, 35f }, document.PageSize);
                string Auxs = dt.Rows[0]["img_foto"].ToString();
                if (dt.Rows[0]["img_foto"].ToString().Trim().Contains(','))
                {
                    Auxs = dt.Rows[0]["img_foto"].ToString().Split(',')[1];
                }
                Byte[] imageBytes = Convert.FromBase64String(Auxs);
                if (imageBytes.Length > 0)
                {
                    cell = new PdfPCell();
                    iTextSharp.text.Image FirmaSh = iTextSharp.text.Image.GetInstance(imageBytes);
                    FirmaSh.ScaleAbsolute(105f, 145f);
                    cell.AddElement(FirmaSh);
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    tablen.AddCell(cell);
                }
                else
                {
                    cell = new PdfPCell();
                    string str = System.Web.HttpContext.Current.Request.MapPath("~/assets/img/noimg.jpg");
                    iTextSharp.text.Image FirmaSh = iTextSharp.text.Image.GetInstance(str);
                    FirmaSh.ScaleAbsolute(70f, 100f);
                    cell.AddElement(FirmaSh);
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    tablen.AddCell(cell);
                }

                PdfPTable tinterna = new PdfPTable(1);
                tinterna.TotalWidth = document.PageSize.Width - 195;
                tinterna.LockedWidth = true;
                table.SetWidthPercentage(widthIs, document.PageSize);
                cell = new PdfPCell(new Paragraph(dr["PrimerNombre"].ToString() + " " +
                    dr["SegundoNombre"].ToString() + " " +
                    dr["Apellidos"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tinterna.AddCell(cell);

                cell = new PdfPCell(new Paragraph("ID # " + dr["ID"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tinterna.AddCell(cell);

                cell = new PdfPCell(new Paragraph("EXPIRES " + dr["Fex"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD, BaseColor.RED)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tinterna.AddCell(cell);

                cell = new PdfPCell(new Paragraph(dr["Direccion"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tinterna.AddCell(cell);

                cell = new PdfPCell(new Paragraph(dr["CdContat"].ToString() + " " + dr["CP"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tinterna.AddCell(cell);

                cell = new PdfPCell(tinterna);
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen.AddCell(cell);

                string Auxs2 = dt.Rows[0]["img_huella"].ToString();
                if (dt.Rows[0]["img_huella"].ToString().Trim().Contains(','))
                {
                    Auxs2 = dt.Rows[0]["img_huella"].ToString().Split(',')[1];
                }
                Byte[] imageBytes2 = Convert.FromBase64String(Auxs2);
                if (imageBytes2.Length > 0)
                {
                    cell = new PdfPCell();
                    iTextSharp.text.Image FirmaSh2 = iTextSharp.text.Image.GetInstance(imageBytes2);
                    FirmaSh2.ScaleAbsolute(50f, 50f);
                    cell.AddElement(FirmaSh2);
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    tablen.AddCell(cell);
                }
                else
                {
                    cell = new PdfPCell();
                    string str = System.Web.HttpContext.Current.Request.MapPath("~/assets/img/fingerprint-scan256.png");
                    iTextSharp.text.Image FirmaSh2 = iTextSharp.text.Image.GetInstance(str);
                    FirmaSh2.ScaleAbsolute(50f, 50f);
                    cell.AddElement(FirmaSh2);
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    tablen.AddCell(cell);
                }

                cell = new PdfPCell(tablen);
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                string Auxs23 = dt.Rows[0]["img_firma"].ToString();
                if (dt.Rows[0]["img_firma"].ToString().Trim().Contains(','))
                {
                    Auxs23 = dt.Rows[0]["img_firma"].ToString().Split(',')[1];
                }
                Byte[] imageBytes23 = Convert.FromBase64String(Auxs23);
                if (imageBytes23.Length > 0)
                {
                    cell = new PdfPCell();
                    iTextSharp.text.Image FirmaSh23 = iTextSharp.text.Image.GetInstance(imageBytes23);
                    FirmaSh23.ScaleAbsolute(85f, 175f);
                    cell.AddElement(FirmaSh23);
                    cell.Border = Rectangle.NO_BORDER;

                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    table.AddCell(cell);
                }
                else
                {
                    cell = new PdfPCell();
                    string str = System.Web.HttpContext.Current.Request.MapPath("~/assets/img/noimg.jpg");
                    iTextSharp.text.Image FirmaSh23 = iTextSharp.text.Image.GetInstance(str);
                    FirmaSh23.ScaleAbsolute(65f, 175f);
                    cell.AddElement(FirmaSh23);
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    // table.AddCell(cell);
                }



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
                document.Add(table);

                string stra = System.Web.HttpContext.Current.Request.MapPath("~/assets/img/recycle256.png");
                iTextSharp.text.Image pic = iTextSharp.text.Image.GetInstance(stra);
                pic.ScaleAbsolute(55f, 15f);
                pic.SetAbsolutePosition(
          document.PageSize.Width - 60f, document.PageSize.Height - 185f
      );
          /*      PdfPTable tablex = new PdfPTable(1);
                tablex.TotalWidth = document.PageSize.Width;
                tablex.LockedWidth = true;
                float[] widthIsx = { 100f };
                tablex.SetWidthPercentage(widthIsx, document.PageSize);
                cell = new PdfPCell(new Paragraph(""));
                cell.BorderWidth = 1;
                cell.Border = Rectangle.TOP_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.BorderColor = new iTextSharp.text.BaseColor(207, 145, 144);
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                cell.BackgroundColor = new iTextSharp.text.BaseColor(207, 145, 144);
                tablex.AddCell(cell);
                
                document.Add(tablex);*/

                document.Add(pic);
                nl++;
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