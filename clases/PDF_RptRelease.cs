using System;

using System.Threading;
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
    public class PDF_RptRelease
    {
        public static string GenerarReporte(string nomarch, TrazabilidadJansa.clases.EntradaBodega parametros, DataTable dr)
        {
            String kUser = System.Configuration.ConfigurationManager.AppSettings["kuser"];
            Document document = new Document(PageSize.LETTER);
            string valor = "";
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);

            document.Open();

            Font _standardFont = new Font(Font.FontFamily.COURIER, 8, Font.NORMAL, BaseColor.BLACK);
            Font _standardFont2 = new Font(Font.FontFamily.COURIER, 8, Font.BOLD, BaseColor.BLACK);
            PdfPTable table = new PdfPTable(1);
            PdfPCell cell = new PdfPCell();

            SQLDBConn.Crearconexion("ConectJensa");
            DataTable Info = SQLDBConn.DevolverTabla("select oficina as Nombre,direccion + ' ' + direccion2 as Direccion" +
                " ,ciudad_estado + ' ' + pais as Cd,'Zip:' + cp as CP" +
                " ,'Ph: ' + telefono as Tel,pagina_web, ImprimeHeaderReportes,  ImprimeLogoReportes," +
                " /*isnull(LogoB64,'''')*/ LogoB64 as Logo,ImprimeHeaderEtiqueta,ImprimeLogoEtiqueta" +
                " from[dbo].[dst_cat_oficina] where id = " + parametros.bodegaId.ToString());

            Byte[] imageBytes = null;
            //iTextSharp.text.Image FirmaSh;

            if ((bool)Info.Rows[0]["ImprimeLogoReportes"])
            {
                if (Info.Rows[0]["Logo"].ToString().Length > 0)
                {
                    imageBytes = Convert.FromBase64String(Info.Rows[0]["Logo"].ToString());
                   
                    //document.Add(FirmaSh);
                }


            }

            foreach (DataRow dt in dr.Rows)
            {
                System.Diagnostics.Debug.WriteLine($"Data from data base: {dt.ItemArray[9].ToString()}");

                if(imageBytes != null)
                {
                    iTextSharp.text.Image FirmaSh = iTextSharp.text.Image.GetInstance(imageBytes);
                    FirmaSh.ScalePercent(70f);
                    FirmaSh.SetAbsolutePosition(document.PageSize.Width - 550f, document.PageSize.Height - 120f);
                    document.Add(FirmaSh);


                }
                

                        
                    

                    
                

                cell = new PdfPCell(new Paragraph("Date: " + dt.ItemArray[0].ToString(), FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("\n \n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("\n \n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("To: " + dt.ItemArray[1].ToString() + "\n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("From: " + dt.ItemArray[2].ToString() + " \n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("MESSAGE: " + dt.ItemArray[3].ToString() + " \n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("RELEASE ORDER NO. " + dt.ItemArray[4].ToString() + " \n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Please be advised that above-mentioned order(S) was (were) \nreceived from our cliente: " + dt.ItemArray[5].ToString(), FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("with the following information. \n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);
                document.Add(table);
                table = new PdfPTable(2);

                /*
                 * 
                cell = new PdfPCell(new Paragraph("Quantity: ", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                System.Diagnostics.Debug.WriteLine($"Value Print release: {dt.Rows[0].ItemArray[6].ToString()}");

                cell = new PdfPCell(new Paragraph(dt.Rows[0].ItemArray[6].ToString() + "\n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                */

                cell = new PdfPCell(new Paragraph("Consignee: ", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph(dt.ItemArray[7].ToString() + "\n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("From Entry ", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph(dt.ItemArray[8].ToString() + "\n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("FTZ #: ", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph(dt.ItemArray[9].ToString() + "\n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("PICK UP DATE: ", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph(dt.ItemArray[10].ToString() + "\n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("REQUESTED ", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph(dt.ItemArray[11].ToString() + "\n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("DELIVERY DATE ", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph(dt.ItemArray[12].ToString() + "\n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Current Balance ", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph(dt.ItemArray[13].ToString() + "\n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Withdrawal ", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph(dt.ItemArray[14].ToString() + "\n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Ending Balance ", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph(dt.ItemArray[15].ToString() + "\n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);
                document.Add(table);
                table = new PdfPTable(1);

                cell = new PdfPCell(new Paragraph("If you have any question, or need additional information. \n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Please contact me tel 956-717-9289 \n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Sincerely \n\n", FontFactory.GetFont(FontFactory.COURIER, 11, Font.NORMAL)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_LEFT;
                table.AddCell(cell);

                cell = new PdfPCell();
                cell = new PdfPCell(new Paragraph(Info.Rows[0]["Nombre"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph(Info.Rows[0]["Direccion"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph(Info.Rows[0]["CP"].ToString() + " " + Info.Rows[0]["Tel"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph(Info.Rows[0]["pagina_web"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);


                cell = new PdfPCell(new Paragraph("\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
                cell.Border = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);


                

            }

            document.Add(table);
            document.Close();
            writer.Close();

            var pdf = mem.ToArray();
            return Convert.ToBase64String(pdf);
        }
    }
}