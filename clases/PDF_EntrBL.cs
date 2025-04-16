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
    public class PDF_EntrBL
    {
        public static string GenerarReporte(string nomarch, TrazabilidadJansa.clases.EntradaBodega parametros, DataTable dt)
        {
            String kuser = "";

            Document document = new Document(PageSize.LETTER);
            string valor = "";
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);

            /*PageEventHelper pageEventHelper = new PageEventHelper();*/
           /* writer.PageEvent = pageEventHelper;*/

            document.Open();

            HeaderPDF EmpresaData = new HeaderPDF();
            document.Add(EmpresaData.HeaderEmpresa(parametros.bodegaId.ToString(), document));

            Font _standardFont = new Font(Font.FontFamily.COURIER, 8, Font.BOLD, BaseColor.BLACK);
            Font _standardFont2 = new Font(Font.FontFamily.COURIER, 8, Font.NORMAL, BaseColor.BLACK);
            PdfPTable table = new PdfPTable(1);
            PdfPCell cell = new PdfPCell();

            
    
            cell = new PdfPCell(new Paragraph("ARRIVAL DETAIL", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 12, Font.NORMAL)));
            cell.Border = 0;
            cell.Colspan = 3;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            document.Add(table);

            table = new PdfPTable(4);
            table.TotalWidth = document.PageSize.Width - 50;
            table.WidthPercentage = 100;
            /* table.LockedWidth = true;
             table.SetWidthPercentage(new float[] { 20f, 18f, 3f, 10f, 20f, 3f, 15f, 20f, 3f, 10f, 20f }, document.PageSize);*/

            cell = new PdfPCell(new Paragraph("NO CONTROL:", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["no_control"].ToString();

            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);

            if (kuser == "NIPPON")
            {
                cell = new PdfPCell(new Paragraph("FTZ:", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                cell.Border = 0;
                table.AddCell(cell);
                valor = dt.Rows[0]["REFERENCIA_INTERNA"].ToString();

                cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
                cell.Border = 0;
                table.AddCell(cell);
            }
            

            

            cell = new PdfPCell(new Paragraph("REFERENCIA/PEDIMENTO:", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["referencia_cliente"].ToString();

            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);
            

            cell = new PdfPCell(new Paragraph("DATE:", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["fecha_llegada"].ToString();

            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);


            cell = new PdfPCell(new Paragraph("HOUR:", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["hora_llegada"].ToString();

            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            document.Add(table);

            table = new PdfPTable(1);
            table.TotalWidth = document.PageSize.Width - 50;
            table.WidthPercentage = 100;
            valor = dt.Rows[0]["Nom"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph("CUSTOMER: " +valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            document.Add(table);

            table = new PdfPTable(4);
            table.TotalWidth = document.PageSize.Width - 50;
            table.WidthPercentage = 100;
            valor = dt.Rows[0]["bl"].ToString();
            cell = new PdfPCell(new Paragraph("BL: "+ valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            valor = dt.Rows[0]["referencia_cliente"].ToString();
            cell = new PdfPCell(new Paragraph("ENTRY: "+ valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            valor = dt.Rows[0]["caja"].ToString();
            cell = new PdfPCell(new Paragraph("TRAILER: "+ valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            valor = dt.Rows[0]["sellos"].ToString();
            cell = new PdfPCell(new Paragraph("SEALS: "+ valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
           
            document.Add(table);

            table = new PdfPTable(11);

            table.TotalWidth = document.PageSize.Width - 50;
            table.LockedWidth = true;

            float column7 = 20f;
            float section = 15f;
            float column10 = 10f;
            float column9 = 20f;
            float column6 = 20f;
            float column4 = 25f;
            float column8 = 15f;

            if(kuser == "LAREDO")
            {

                column7 = 15f;
                section = 15f;
                column10 = 30f;
                column8 = 17.5f;
                column9 = 17.5f;
                column6 = 10f;
                column4 = 20f;

            }

            table.SetWidthPercentage(new float[] { 23f, 20f, 40f, column4, 10f, column6, column7, column8, column9, column10, section }, document.PageSize);


            if (kuser == "HESSEN")
            {
                cell = new PdfPCell(new Paragraph("INVOICE", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
                cell.BorderWidth = 0;
                cell.BorderWidthTop = 0.75f;
                cell.BackgroundColor = new BaseColor(192, 192, 192);
                cell.BorderWidthLeft = 0.75f;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
            }
            else if (kuser == "LAREDO")
            {
                cell = new PdfPCell(new Paragraph("Lote", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
                cell.BorderWidth = 0;
                cell.BorderWidthTop = 0.75f;
                cell.BackgroundColor = new BaseColor(192, 192, 192);
                cell.BorderWidthLeft = 0.75f;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
            }
            else
            {
                cell = new PdfPCell(new Paragraph("SERIE", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
                cell.BorderWidth = 0;
                cell.BorderWidthTop = 0.75f;
                cell.BackgroundColor = new BaseColor(192, 192, 192);
                cell.BorderWidthLeft = 0.75f;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
            }

            
            cell = new PdfPCell(new Paragraph("PART NUM", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BackgroundColor =new BaseColor(192, 192, 192);
            cell.BorderColorLeft =new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("DESCRIPTION", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BackgroundColor =new BaseColor(192, 192, 192);
            cell.BorderColorLeft =new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);


            if (kuser == "HESSEN")
            {
                cell = new PdfPCell(new Paragraph("OF", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
                cell.BorderWidth = 0;
                cell.BorderWidthTop = 0.75f;
                cell.BorderColorLeft = new BaseColor(192, 192, 192);
                cell.BackgroundColor = new BaseColor(192, 192, 192);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

            }
            else
            {
                cell = new PdfPCell(new Paragraph("REFERENCE NUMBER", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
                cell.BorderWidth = 0;
                cell.BorderWidthTop = 0.75f;
                cell.BorderColorLeft = new BaseColor(192, 192, 192);
                cell.BackgroundColor = new BaseColor(192, 192, 192);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
            }
            
            cell = new PdfPCell(new Paragraph("QTY", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft =new BaseColor(192, 192, 192);
            cell.BackgroundColor =new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("UNIT", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft =new BaseColor(192, 192, 192);
            cell.BackgroundColor =new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("WEIGHT (LBS)", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft =new BaseColor(192, 192, 192);
            cell.BackgroundColor =new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            string columnDescription8 = "UNIT BUNDLE";
            string columnDescription9 = "QTY BUNDLE";
            if(kuser == "LAREDO")
            {
                columnDescription9 = "DATE EXP";
                columnDescription8 =  "DATE PACK";
            }

            cell = new PdfPCell(new Paragraph(columnDescription8, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(columnDescription9, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);


            if(kuser == "LAREDO")
            {

                //paso 2

                cell = new PdfPCell(new Paragraph("Lote Cliente", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
                cell.BorderWidth = 0;
                cell.BorderWidthTop = 0.75f;
                cell.BorderColorLeft = new BaseColor(192, 192, 192);
                cell.BackgroundColor = new BaseColor(192, 192, 192);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                cell = new PdfPCell(new Paragraph("SECTION", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
                cell.BorderWidth = 0;
                cell.BorderWidthTop = 0.75f;
                cell.BorderWidthRight = 0.75f;
                cell.BorderColorLeft =new BaseColor(192, 192, 192);
                cell.BackgroundColor =new BaseColor(192, 192, 192);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                


            }
            else
            {

                cell = new PdfPCell(new Paragraph("SECTION", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
                cell.BorderWidth = 0;
                cell.BorderWidthTop = 0.75f;
                cell.BorderWidthRight = 0.75f;
                cell.BorderColorLeft = new BaseColor(192, 192, 192);
                cell.BackgroundColor = new BaseColor(192, 192, 192);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Colspan = 2;
                table.AddCell(cell);


            }



            //llenar tabla
            string PaackinActual = "";

            
            foreach (DataRow dr in dt.Rows)
            {
                if (PaackinActual != dr["Packlist"].ToString())
                {
                    if (kuser == "NIPPON") {
                        cell = new PdfPCell(new Paragraph("MASTER SKID NUMBER: " + dr["Packlist"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                    }
                    else if (kuser == "HESSEN")
                    {
                        cell = new PdfPCell(new Paragraph("PO Number: " + dr["Packlist"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                    }
                    else
                    {
                        cell = new PdfPCell(new Paragraph("PACKING: " + dr["Packlist"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                        
                    }
                    
                    cell.Border = Rectangle.RIGHT_BORDER | Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER;
                    cell.Colspan = 11;
                    cell.BackgroundColor = new BaseColor(192, 192, 192);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    PaackinActual = dr["Packlist"].ToString();

                }
                //SERIAL
                string column1 = "serie";

                if(kuser == "LAREDO")
                {
                    column1 = "Lote"; 
                }

                valor = dr[column1].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont2));
                cell.BorderWidth = 0;
                cell.BorderWidthLeft = 0.75f;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                //PART NUM
                valor = dr["no_parte"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont2));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
                //DESCRIPTION
                valor = dr["descripcion"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont2));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                //TRACKING
                valor = dr["numero_referencia"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont2));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                //QUANTITY
                valor = dr["cantidad"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont2));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                //UNIT
                valor = dr["unit"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont2));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                //WEIGHT
                valor = dr["peso"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont2));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                string rowColumn8 = "unit_bundle";
                string rowColumn9 = "cantidad_bulto";
                if(kuser == "LAREDO")
                {
                    rowColumn8 = "fecha_pack";
                    rowColumn9 = "ExpirationDate";
                }

                //UNIT
                valor = dr[rowColumn8].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont2));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                //UNIT BUNDLE
                valor = dr[rowColumn9].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFont2));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);


                if (kuser == "LAREDO")
                {

                    //lote_cliente
                    valor = dr["LOTE_TARIMA"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFont2));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    //SECTION
                    valor = dr["seccion"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFont2));
                    cell.BorderWidth = 0;
                    cell.BorderWidthRight = 0.75f;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                }
                else
                {


                    //SECTION
                    valor = dr["seccion"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFont2));
                    cell.BorderWidth = 0;
                    cell.BorderWidthRight = 0.75f;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Colspan = 2;
                    table.AddCell(cell);

                }


                


            }

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.BorderWidthBottom = 0.75f;
            cell.BorderWidthLeft = 0.75f;
            cell.BorderWidthRight = 0.75f;
            cell.Colspan = 11;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.Colspan =10;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.Colspan = 10;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("TOTAL:", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.BLACK)));
            cell.BorderWidth = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(dt.Rows[0]["sum"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.BLACK)));
            cell.BorderWidth = 0;
            cell.BorderWidthTop = 0.75f;
            cell.BorderWidthBottom = 0.75f;
            cell.BorderWidthLeft = 0.75f;
            cell.BorderWidthRight = 0.75f;
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL, BaseColor.WHITE)));
            cell.BorderWidth = 0;
            cell.Colspan = 10;
            table.AddCell(cell);

            document.Add(table);

            document.Close();
            writer.Close();

            var pdf = mem.ToArray();
            return Convert.ToBase64String(pdf);
        }
    }
}