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
    public class HeaderPDF
    {
        public PdfPTable HeaderEmpresa(string BodegaID, Document Doc)
        {
            DataTable Info = SQLDBConn.DevolverTabla("select Nombre as Nombre,direccion as Direccion, coordenadas as Coordenadas" +
     " ,ciudad_estado + ' ' + pais as Cd,'Zip:' + cp as CP" +
     " ,'Ph: ' + telefono as Tel,pagina_web, ImprimeHeaderReportes,  ImprimeLogoReportes," +
     " isnull(Logo,'''') as Logo,ImprimeHeaderEtiqueta,ImprimeLogoEtiqueta" +
     " from Bodegas where id = " + BodegaID);



            PdfPTable Header = new PdfPTable(1);
            if (Info.Rows.Count > 0)
            {

                if ((bool)Info.Rows[0]["ImprimeHeaderReportes"])
                {
                    PdfPCell cell = new PdfPCell();
                    cell = new PdfPCell(new Paragraph(Info.Rows[0]["Nombre"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
                    cell.Border = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    Header.AddCell(cell);
                    cell = new PdfPCell(new Paragraph(Info.Rows[0]["Direccion"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
                    cell.Border = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    Header.AddCell(cell);
                    cell = new PdfPCell(new Paragraph(Info.Rows[0]["CP"].ToString() + " " + Info.Rows[0]["Tel"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
                    cell.Border = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    Header.AddCell(cell);
                    cell = new PdfPCell(new Paragraph(Info.Rows[0]["pagina_web"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
                    cell.Border = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    Header.AddCell(cell);
                    cell = new PdfPCell(new Paragraph("\n \n", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
                    cell.Border = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    Header.AddCell(cell);
                }
                else
                {
                    PdfPCell cell = new PdfPCell();
                    cell = new PdfPCell(new Paragraph("\n ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
                    cell.Border = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    Header.AddCell(cell);
                }
                if ((bool)Info.Rows[0]["ImprimeLogoReportes"])
                {
                    if (Info.Rows[0]["Logo"].ToString().Length > 0)
                    {
                        Byte[] imageBytes = Convert.FromBase64String(Info.Rows[0]["Logo"].ToString());
                        iTextSharp.text.Image FirmaSh = iTextSharp.text.Image.GetInstance(imageBytes);
                        FirmaSh.ScalePercent(50f);
                        FirmaSh.SetAbsolutePosition(Doc.PageSize.Width - 565f, Doc.PageSize.Height - 100f);
                        Doc.Add(FirmaSh);
                    }

                }
            }
            return Header;
        }
    }
}