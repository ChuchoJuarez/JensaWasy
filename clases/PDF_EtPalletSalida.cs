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
        public static string GenerarReporte(string nomarch, DataTable dt, string Pallet)
        {
            var pgSize = new Rectangle(216, 288);
            Document document = new Document(pgSize, 2, 2, 6, 2);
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
                table.TotalWidth = document.PageSize.Width - 25;
                table.LockedWidth = true;
                float[] widthIs = { 50f };
                table.SetWidthPercentage(widthIs, document.PageSize);
                table.DefaultCell.Border = Rectangle.RECTANGLE;
                /*   Header_Etiqueta EmpresaData = new Header_Etiqueta();
                   document.Add(EmpresaData.HeaderEmpresa(StrBodega, document));*/
                cell = new PdfPCell();
                //DescB
                //cell = new PdfPCell(new Paragraph("Pallet/bundle:", FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD)));
                string Prioridad = "En Tiempo ☺";
                if ((bool)dr["Urgente"])
                {
                    Prioridad = "¡Urgente!";
                }

                cell = new PdfPCell(new Paragraph(Prioridad, FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
                cell.BorderWidth = 0;
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                /*  cell = new PdfPCell(new Paragraph("PO: " + dr["LCN_PO_NO"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
                  cell.BorderWidth = 0;
                  cell.Border = 0;
                  cell.HorizontalAlignment = Element.ALIGN_CENTER;
                  table.AddCell(cell);

                  cell = new PdfPCell(new Paragraph("Fecha KMX: " + dr["FechaCompromiso"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD)));
                  cell.BorderWidth = 0;
                  cell.Border = 0;
                  cell.HorizontalAlignment = Element.ALIGN_CENTER;
                  table.AddCell(cell);*/


                cell = new PdfPCell(new Paragraph("Pallet:", FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD)));
                cell.Border = Rectangle.TOP_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph(Pallet, FontFactory.GetFont(FontFactory.HELVETICA, 20, Font.BOLD)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Fecha: " + dr["fecha_gen"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Hora: " + dr["hora_gen"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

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

                Barcode39 cbRef = new Barcode39();
                cbRef.Code = Pallet + "*" + dr["Qty"].ToString();
                if (nl > 1)
                {
                    cbRef.Code = Pallet + "*" + dr["Qty"].ToString() + "-" + nl.ToString();
                }
               // cbRef.Code = Pallet + "*" + dr["Qty"].ToString();
                cbRef.StartStopText = true;
                //cbRef.Font = null;
                Image imgcRef = cbRef.CreateImageWithBarcode(writer.DirectContent, null, null);
                imgcRef.ScaleAbsolute(185f, 55f);

                cell = new PdfPCell(imgcRef);
                cell.BorderWidth = 0;
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph(""));
                cell.BorderWidth = 1;
                cell.Border = Rectangle.BOTTOM_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Proveedor: " + dr["Proveedor"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph("Linea: " + dr["linea"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph("Trailer: " + dr["caja"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph("Long Box en pallet " + dr["Qty"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 9, Font.NORMAL)));
                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                table.AddCell(cell);
                Paragraph p2 = new Paragraph("");
                document.Add(p2);
                document.Add(table);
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