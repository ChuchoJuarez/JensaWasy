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
using System.Xml.Linq;

namespace TrazabilidadJansa.clases
{
    public class HeaderPDF
    {
        public PdfPTable HeaderEmpresa(Document Doc)
        {
            PdfPTable Header = new PdfPTable(2);
            PdfPCell cell = new PdfPCell();
            cell = new PdfPCell(new Paragraph("Reciclados K", FontFactory.GetFont(FontFactory.HELVETICA, 16, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            Header.AddCell(cell);

            PdfPTable TblDataC = new PdfPTable(1);

            cell = new PdfPCell(new Paragraph("Reciclados K", FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            TblDataC.AddCell(cell);
            cell = new PdfPCell(new Paragraph("619 E SAUNDERS ST" , FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            TblDataC.AddCell(cell);
            cell = new PdfPCell(new Paragraph("LAREDO, TEXAS 78041".ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            TblDataC.AddCell(cell);
            cell = new PdfPCell(new Paragraph("7133202395 | RC# 2780412".ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            TblDataC.AddCell(cell);
            cell = new PdfPCell(TblDataC);
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            Header.AddCell(cell);
            cell = new PdfPCell(new Paragraph("\n", FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLD)));
            cell.Border = Rectangle.BOTTOM_BORDER;
            cell.Colspan = 2;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            Header.AddCell(cell);
            Header.TotalWidth = Doc.PageSize.Width - 50;
            Header.LockedWidth = true;


            return Header;
        }
    }
}