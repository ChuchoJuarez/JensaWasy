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
    public class PDF_RelSalida
    {
        public static string GenerarReporte(string nomarch, DataTable dt)
        {
            Document document = new Document(PageSize.LETTER);
            string valor = "";
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            iTextSharp.text.Rectangle rec = new iTextSharp.text.Rectangle(612, 792);
            document.Open();

            Font _standardFont = new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD, BaseColor.BLACK);
            Font _standardFontD = new Font(Font.FontFamily.HELVETICA, 8, Font.NORMAL, BaseColor.BLACK);
            PdfPTable table = new PdfPTable(1);
            table.TotalWidth = document.PageSize.Width - 50;
            table.LockedWidth = true;

            PdfPCell cell = new PdfPCell();

            /* Image ImgLogo = Image.GetInstance(imgPath + @"/LogoFedex.jpg");
             ImgLogo.Alignment = Element.ALIGN_RIGHT;
             ImgLogo.ScalePercent(10f);

             ImgLogo.SetAbsolutePosition(document.PageSize.Width - 585f, document.PageSize.Height - 60f);
             document.Add(ImgLogo);*/
            Barcode39 cbRef = new Barcode39();
            cbRef.Code = dt.Rows[0]["folio"].ToString();
            //cbRef.Font = null;
            Image imgcRef = cbRef.CreateImageWithBarcode(writer.DirectContent, null, null);
            imgcRef.ScaleAbsolute(75f,30f);
            imgcRef.SetAbsolutePosition(document.PageSize.Width - 450f , document.PageSize.Height - 155f);
            document.Add(imgcRef);
            /*BarcodeQRCode qr = new BarcodeQRCode(dt.Rows[0].ItemArray[0].ToString(), 100, 100, null);
            Image img = qr.GetImage();
            img.SetAbsolutePosition(document.PageSize.Width - 36f - 72f, document.PageSize.Height - 36f - 85f);
            document.Add(img);
            */
            HeaderPDF EmpresaData = new HeaderPDF();
            document.Add(EmpresaData.HeaderEmpresa(document));

            cell = new PdfPCell(new Paragraph("TICKET RECEIPT DETAILS", FontFactory.GetFont(FontFactory.HELVETICA, 16, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("START DATE 11/17/2023 01:17:00 PM", FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("END DATE 11/17/2023 01:17:00 PM", FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("\n", FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLD)));
            cell.Border = Rectangle.BOTTOM_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;

            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("MATERIALS", FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
            cell.Border = Rectangle.BOTTOM_BORDER | Rectangle.TOP_BORDER | Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(cell);

            document.Add(table);
            PdfPTable tablen = new PdfPTable(4);
            int restantes = dt.Rows.Count % 4;
            tablen.TotalWidth = document.PageSize.Width - 50;
            tablen.LockedWidth = true;
            foreach (DataRow dr in dt.Rows)
            {

                if (dr["evidencia1"].ToString().Trim().Length>0)
                {
                    string Auxs = dt.Rows[0]["evidencia1"].ToString();
                    if (dt.Rows[0]["evidencia1"].ToString().Trim().Contains(','))
                    {
                        Auxs = dt.Rows[0]["evidencia1"].ToString().Split(',')[1];
                    }
                    Byte[] imageBytes = Convert.FromBase64String(Auxs);
                    iTextSharp.text.Image FirmaSh = iTextSharp.text.Image.GetInstance(imageBytes);
                    FirmaSh.ScaleAbsolute(75f, 54f);
                    cell = new PdfPCell();
                    cell.AddElement(new Paragraph(dr["folio1"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 7, Font.NORMAL)));
                    cell.AddElement(FirmaSh);
                    cell.AddElement(new Paragraph(dr["cantidad"].ToString() + " EACH x " + dr["precio"].ToString() +
                    "=" + (float.Parse(dr["cantidad"].ToString()) * float.Parse(dr["precio"].ToString())).ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 7, Font.NORMAL)));
                  
                    cell.Border = 0;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    tablen.AddCell(cell);
                }
                else
                {
                    string str = System.Web.HttpContext.Current.Request.MapPath("~/assets/img/noimg.jpg");
                    iTextSharp.text.Image FirmaSh = iTextSharp.text.Image.GetInstance(str);
                    FirmaSh.ScaleAbsolute(75f, 54f);
                    cell = new PdfPCell();
                    cell.AddElement(new Paragraph(dr["folio1"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 7, Font.NORMAL)));
                    cell.AddElement(FirmaSh);
                    cell.AddElement(new Paragraph(dr["cantidad"].ToString() + " EACH x " + dr["precio"].ToString() +
                    "=" + (float.Parse(dr["cantidad"].ToString()) * float.Parse(dr["precio"].ToString())).ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 7, Font.NORMAL)));
                    cell.Border = 0;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    tablen.AddCell(cell);
                }
            }
            if (restantes > 0)
            {
                for (int i = 0; i < restantes; i++)
                {
                    cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
                    cell.Border = 0;
                    cell.HorizontalAlignment = Element.ALIGN_LEFT;
                    tablen.AddCell(cell);
                }
            }

            document.Add(tablen);
            PdfPTable tablenleya = new PdfPTable(1);
            tablenleya.TotalWidth = document.PageSize.Width - 50;
            tablenleya.LockedWidth = true;
            /*   cell = new PdfPCell(tablen);
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);*/
            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
              cell.Border = Rectangle.BOTTOM_BORDER;
              cell.HorizontalAlignment = Element.ALIGN_LEFT;
            tablenleya.AddCell(cell);
            document.Add(tablenleya);

            PdfPTable tablen2 = new PdfPTable(2);

            tablen2.TotalWidth = document.PageSize.Width - 50;
            tablen2.LockedWidth = true;

            PdfPTable tablen2c = new PdfPTable(1);
            tablen2c.WidthPercentage = 100;
            cell = new PdfPCell(new Paragraph("Customer Details:", FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            tablen2c.AddCell(cell);

            cell = new PdfPCell(new Paragraph(dt.Rows[0]["PrimerNombre"].ToString()+" "+ dt.Rows[0]["SegundoNombre"].ToString()+" "+ dt.Rows[0]["Apellidos"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
            cell.Border =0;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            tablen2c.AddCell(cell);
            cell = new PdfPCell(new Paragraph(dt.Rows[0]["Direccion"].ToString() + " " + dt.Rows[0]["Nombre1"].ToString() + " ," + dt.Rows[0]["abreviatura1"].ToString()+" ," + dt.Rows[0]["CP"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            tablen2c.AddCell(cell);
            cell = new PdfPCell(new Paragraph("License # "+dt.Rows[0]["IdendId"].ToString()+ "Plate # " + dt.Rows[0]["Placas"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            tablen2c.AddCell(cell);

            cell = new PdfPCell(tablen2c);
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            tablen2.AddCell(cell);

            PdfPTable tablen2ce = new PdfPTable(1);
            tablen2ce.WidthPercentage = 100;
            cell = new PdfPCell(new Paragraph("Ticket Total: $" + dt.Rows[0]["total"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            tablen2ce.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Total WT Received: " + dt.Rows.Count.ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            tablen2ce.AddCell(cell);
            cell = new PdfPCell(new Paragraph("Total Paid: $" + dt.Rows[0]["total"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
            cell.Border =0;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            tablen2ce.AddCell(cell);
            cell = new PdfPCell(new Paragraph("Pay by Cash:  $" + dt.Rows[0]["total"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            tablen2ce.AddCell(cell);

            cell = new PdfPCell(tablen2ce);
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            tablen2.AddCell(cell);

            document.Add(tablen2);
            /*cell = new PdfPCell(tablen2);
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            table.AddCell(cell);*/
            PdfPTable tablenley = new PdfPTable(1);
            tablenley.TotalWidth = document.PageSize.Width - 50;
            tablenley.LockedWidth = true;
            cell = new PdfPCell(new Paragraph("\n \n \n \nI hereby state that I am the lawful owner of the material described hereon, "+
                "that i have a right t sell it, and that for payment received in full, hereby acknowledged, I grant ownership to Reciclados K ®.\n\n", FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            tablenley.AddCell(cell);
            document.Add(tablenley);
            PdfPTable tablen4 = new PdfPTable(4);
            tablen4.TotalWidth = document.PageSize.Width - 50;
            tablen4.LockedWidth = true;
            if (dt.Rows[0]["foto_cara"].ToString().Trim().Length > 0)
            {
                PdfPTable tablen4a = new PdfPTable(1);
                string Auxs = dt.Rows[0]["foto_cara"].ToString();
                if (dt.Rows[0]["foto_cara"].ToString().Trim().Contains(','))
                {
                    Auxs = dt.Rows[0]["foto_cara"].ToString().Split(',')[1];
                }
                Byte[] imageBytes = Convert.FromBase64String(Auxs);
                iTextSharp.text.Image FirmaSh = iTextSharp.text.Image.GetInstance(imageBytes);
                FirmaSh.ScaleAbsolute(75f, 54f);
                cell = new PdfPCell(FirmaSh);
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen4a.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Customer Photo"
                  , FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen4a.AddCell(cell);
                cell = new PdfPCell(tablen4a);
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen4.AddCell(cell);
            }
            else
            {
                cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen4.AddCell(cell);
            }
            if (dt.Rows[0]["identificacion"].ToString().Trim().Length > 0)
            {
                PdfPTable tablen4a = new PdfPTable(1);
                string Auxs = dt.Rows[0]["identificacion"].ToString();
                if (dt.Rows[0]["identificacion"].ToString().Trim().Contains(','))
                {
                    Auxs = dt.Rows[0]["identificacion"].ToString().Split(',')[1];
                }
                Byte[] imageBytes = Convert.FromBase64String(Auxs);
                iTextSharp.text.Image FirmaSh = iTextSharp.text.Image.GetInstance(imageBytes);
                FirmaSh.ScaleAbsolute(75f, 54f);
                cell = new PdfPCell(FirmaSh);
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen4a.AddCell(cell);
                cell = new PdfPCell(new Paragraph("Driver License"
                , FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen4a.AddCell(cell);

                cell = new PdfPCell(tablen4a);
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen4.AddCell(cell);
            }
            else
            {
                cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen4.AddCell(cell);
            }
            if (dt.Rows[0]["firma"].ToString().Trim().Length > 0)
            {
                PdfPTable tablen4a = new PdfPTable(1);
                string Auxs = dt.Rows[0]["firma"].ToString();
                if (dt.Rows[0]["firma"].ToString().Trim().Contains(','))
                {
                    Auxs = dt.Rows[0]["firma"].ToString().Split(',')[1];
                }
                Byte[] imageBytes = Convert.FromBase64String(Auxs);
                iTextSharp.text.Image FirmaSh = iTextSharp.text.Image.GetInstance(imageBytes);
                FirmaSh.ScaleAbsolute(75f, 54f);
                cell = new PdfPCell(FirmaSh);
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen4a.AddCell(cell);
                cell = new PdfPCell(new Paragraph("Signature"
                , FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen4a.AddCell(cell);

                cell = new PdfPCell(tablen4a);
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen4.AddCell(cell);
            }
            else
            {
                cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen4.AddCell(cell);
            }
            if (dt.Rows[0]["huella"].ToString().Trim().Length > 0)
            {
                PdfPTable tablen4a = new PdfPTable(1);
                string Auxs = dt.Rows[0]["huella"].ToString();
                if (dt.Rows[0]["huella"].ToString().Trim().Contains(','))
                {
                    Auxs = dt.Rows[0]["huella"].ToString().Split(',')[1];
                }
                Byte[] imageBytes = Convert.FromBase64String(Auxs);
                iTextSharp.text.Image FirmaSh = iTextSharp.text.Image.GetInstance(imageBytes);
                FirmaSh.ScaleAbsolute(75f, 54f);
                cell = new PdfPCell(FirmaSh);
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen4a.AddCell(cell);
                cell = new PdfPCell(new Paragraph("ThumbPrint"
                , FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen4a.AddCell(cell);

                cell = new PdfPCell(tablen4a);
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen4.AddCell(cell);
            }
            else
            {
                cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                tablen4.AddCell(cell);
            }

            /* cell = new PdfPCell(tablen4);
             cell.Border = 0;
             cell.HorizontalAlignment = Element.ALIGN_LEFT;
             table.AddCell(cell);*/
            document.Add(tablen4);
            document.Close();
            writer.Close();

            var pdf = mem.ToArray();
            return Convert.ToBase64String(pdf);
        }
    }
}