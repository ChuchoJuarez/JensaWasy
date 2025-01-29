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
    public class Header_Etiqueta
    {
        public PdfPTable HeaderEmpresa(string BodegaID, Document Doc)
        {
            SQLDBConn.Crearconexion("AduanaConnection");
            DataTable Info = SQLDBConn.DevolverTabla("select oficina as Nombre,direccion + ' ' + direccion2 as Direccion" +
                " ,ciudad_estado + ' ' + pais as Cd,'Zip:' + cp as CP" +
                " ,'Ph: ' + telefono as Tel,pagina_web, ImprimeHeaderReportes,  ImprimeLogoReportes," +
                " isnull(LogoB64,'''') as Logo,ImprimeHeaderEtiqueta,ImprimeLogoEtiqueta" +
                " from[dbo].[dst_cat_oficina] where id = " + BodegaID);



            PdfPTable Header = new PdfPTable(1);
            if (Info.Rows.Count > 0)
            {

                if ((bool)Info.Rows[0]["ImprimeHeaderEtiqueta"])
                {
                    PdfPCell cell = new PdfPCell();
                    cell = new PdfPCell(new Paragraph(Info.Rows[0]["Nombre"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 6, Font.BOLD)));
                    cell.Border = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    Header.AddCell(cell);
                    cell = new PdfPCell(new Paragraph(Info.Rows[0]["Direccion"].ToString()+" "+ Info.Rows[0]["CP"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 5, Font.BOLD)));
                    cell.Border = Rectangle.BOTTOM_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    Header.AddCell(cell);                  
                }
                else
                {
                    PdfPCell cell = new PdfPCell();
                    cell = new PdfPCell(new Paragraph("\n ", FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLD)));
                    cell.Border = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    Header.AddCell(cell);
                }
                if ((bool)Info.Rows[0]["ImprimeLogoEtiqueta"])
                {
                    if (Info.Rows[0]["Logo"].ToString().Length > 0)
                    {
                        Byte[] imageBytes = Convert.FromBase64String(Info.Rows[0]["Logo"].ToString());
                        iTextSharp.text.Image FirmaSh = iTextSharp.text.Image.GetInstance(imageBytes);
                        FirmaSh.ScaleAbsolute(65f, 65f);
                        FirmaSh.SetAbsolutePosition(10f, 225f);
                        Doc.Add(FirmaSh);
                    }

                }
            }
            return Header;
        }
    }
}