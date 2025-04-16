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
    public class PDF_RptDistribucion
    {
        public static string 
            Reporte(string nomarch, TrazabilidadJansa.clases.Parametros parametros, DataTable dt)
        {

            String kuser = System.Configuration.ConfigurationManager.AppSettings["kuser"];

            Document document = new Document(PageSize.LETTER.Rotate());
            document.SetPageSize(iTextSharp.text.PageSize.LETTER.Rotate());
            var mem = new MemoryStream();
            string valor = "";
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            iTextSharp.text.Rectangle rec = new iTextSharp.text.Rectangle(612, 792);

            /*PageEventHelper pageEventHelper = new PageEventHelper();*/
           /* writer.PageEvent = pageEventHelper;*/

            document.Open();

            Font _standardFont = new Font(Font.FontFamily.COURIER, 7, Font.BOLD, BaseColor.WHITE);
            Font _standardFontD = new Font(Font.FontFamily.COURIER, 7, Font.NORMAL, BaseColor.BLACK);
            PdfPTable table = new PdfPTable(1);
            table.TotalWidth = 100;
            PdfPCell cell = new PdfPCell();

            HeaderPDF EmpresaData = new HeaderPDF();
            document.Add(EmpresaData.HeaderEmpresa(parametros.StrBodega, document));

            cell = new PdfPCell(new Paragraph("DISTRIBUTION REPORT", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("FROM: " + parametros.StrFechaInicio + " TO: " + parametros.StrFechaFinal, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 3;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            document.Add(table);

            table = new PdfPTable(1);

            cell = new PdfPCell(new Paragraph(parametros.StrReferencia.ToString().ToUpper(), FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 3;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 3;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            document.Add(table);




            PdfPTable tableEntry;
            PdfPTable tableShipping;

            int totalEntries = 0;
            int totalProducts = 0; 
            String totalUniqueProducts = "0";
            int totalCartones = 0;
            int totalBundles = 0; 



            foreach (DataRow dr in dt.Rows)
            {


                

                if(kuser == "LAREDO")
                {
                    tableEntry = new PdfPTable(7);
                    tableEntry.TotalWidth = document.PageSize.Width - 50;
                    tableEntry.LockedWidth = true;
                    tableEntry.SetWidthPercentage(new float[] { 50f, 40f, 50f, 45f, 45f, 40f, 45f }, document.PageSize);

                    tableShipping = new PdfPTable(10);
                    tableShipping.TotalWidth = document.PageSize.Width - 50;
                    tableShipping.LockedWidth = true;            //10        20   20   10   10   10             
                    tableShipping.SetWidthPercentage(new float[] { 40f, 40f, 30f, 35f, 35f, 30f, 35f, 30f, 30f, 20f }, document.PageSize);


                }
                else
                {
                    tableEntry = new PdfPTable(7);
                    tableEntry.TotalWidth = document.PageSize.Width - 50;
                    tableEntry.LockedWidth = true;
                    tableEntry.SetWidthPercentage(new float[] { 50f, 40f, 50f, 45f, 45f, 40f, 45f }, document.PageSize);

                    tableShipping = new PdfPTable(7);
                    tableShipping.TotalWidth = document.PageSize.Width - 50;
                    tableShipping.LockedWidth = true;
                    tableShipping.SetWidthPercentage(new float[] { 50f, 40f, 50f, 45f, 45f, 40f, 45f }, document.PageSize);

                }


                cell = new PdfPCell(new Paragraph("In Control #", _standardFont));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(130, 130, 130);
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                tableEntry.AddCell(cell);

                cell = new PdfPCell(new Paragraph("In Trailer", _standardFont));
                cell.Border = Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(130, 130, 130);
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                tableEntry.AddCell(cell);

                cell = new PdfPCell(new Paragraph("In User", _standardFont));
                cell.Border = Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(130, 130, 130);
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                tableEntry.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Arrival Date", _standardFont));
                cell.Border = Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(130, 130, 130);
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                tableEntry.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Entry", _standardFont));
                cell.Border = Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(130, 130, 130);
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                tableEntry.AddCell(cell);

                cell = new PdfPCell(new Paragraph("In Quantity", _standardFont));
                cell.Border = Rectangle.TOP_BORDER;
                cell.BackgroundColor = new BaseColor(130, 130, 130);
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                tableEntry.AddCell(cell);

                cell = new PdfPCell(new Paragraph("Quantity Available", _standardFont));
                cell.Border = Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER;
                cell.BackgroundColor = new BaseColor(130, 130, 130);
                cell.BorderColorLeft = new BaseColor(130, 130, 130);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                tableEntry.AddCell(cell);


                valor = dr["ReceivingControl"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                tableEntry.AddCell(cell);

                valor = dr["ReceivingTrailer"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                tableEntry.AddCell(cell);

                valor = dr["ReceivingUser"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                tableEntry.AddCell(cell);

                valor = dr["ArrivalDate"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                tableEntry.AddCell(cell);

                valor = dr["Entry"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                tableEntry.AddCell(cell);

                valor = dr["ReceivingQuantity"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                tableEntry.AddCell(cell);

                valor = dr["QuantityAvailable"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER;
                cell.BorderColorLeft = new BaseColor(243, 82, 9);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                tableEntry.AddCell(cell);


                
                totalEntries++;

                if(dr["receivingBundles"] != null)
                    totalBundles += (int) dr["receivingBundles"];

                totalProducts += (int)dr["totalProducts"];

                if(dr["QuantityAvailable"] != null)
                    totalCartones += (int)dr["QuantityAvailable"];
                
                


                /////////////////////////////////////////////////////////////////////////////////////
                int i = 0;

                ServiceSQL data = new ServiceSQL("Dst_spS_ReporteBitacoraNested", true);
                data.SetParameters("@control", dr["ReceivingControl"].ToString());
                DataTable ds = data.GetDataTable();
                foreach (DataRow dm in ds.Rows)
                {

                    if (dm["ShippingControl"].ToString() != null && i == 0)
                    {
                        i++;
                        cell = new PdfPCell(new Paragraph("Shipping Control #", _standardFont));
                        cell.Border = Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(80, 80, 80);
                        cell.BorderColorTop = new BaseColor(80, 80, 80);
                        cell.BorderColorLeft = new BaseColor(80, 80, 80);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        tableShipping.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Shipping Quantity", _standardFont));
                        cell.Border = Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(80, 80, 80);
                        cell.BorderColorTop = new BaseColor(80, 80, 80);
                        cell.BorderColorLeft = new BaseColor(80, 80, 80);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        tableShipping.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Departure Date", _standardFont));
                        cell.Border = Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(80, 80, 80);
                        cell.BorderColorTop = new BaseColor(80, 80, 80);
                        cell.BorderColorLeft = new BaseColor(80, 80, 80);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        tableShipping.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Shipping Trailer", _standardFont));
                        cell.Border = Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(80, 80, 80);
                        cell.BorderColorTop = new BaseColor(80, 80, 80);
                        cell.BorderColorLeft = new BaseColor(80, 80, 80);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        tableShipping.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Shipping User", _standardFont));
                        cell.Border = Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(80, 80, 80);
                        cell.BorderColorTop = new BaseColor(80, 80, 80);
                        cell.BorderColorLeft = new BaseColor(80, 80, 80);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        tableShipping.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("Shipping Carrier", _standardFont));
                        cell.Border = Rectangle.TOP_BORDER;
                        cell.BackgroundColor = new BaseColor(80, 80, 80);
                        cell.BorderColorTop = new BaseColor(80, 80, 80);
                        cell.BorderColorLeft = new BaseColor(80, 80, 80);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        tableShipping.AddCell(cell);


                        if(kuser == "LAREDO")
                        {
                            cell = new PdfPCell(new Paragraph("Shipping Consignee", _standardFont));
                            cell.Border = Rectangle.TOP_BORDER;
                            cell.BackgroundColor = new BaseColor(80, 80, 80);
                            cell.BorderColorTop = new BaseColor(80, 80, 80);
                            cell.BorderColorLeft = new BaseColor(80, 80, 80);
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            tableShipping.AddCell(cell);

                            cell = new PdfPCell(new Paragraph("Pallet Lot", _standardFont));
                            cell.Border = Rectangle.TOP_BORDER;
                            cell.BackgroundColor = new BaseColor(80, 80, 80);
                            cell.BorderColorTop = new BaseColor(80, 80, 80);
                            cell.BorderColorLeft = new BaseColor(80, 80, 80);
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            tableShipping.AddCell(cell);

                            cell = new PdfPCell(new Paragraph("Customer Lot", _standardFont));
                            cell.Border = Rectangle.TOP_BORDER;
                            cell.BackgroundColor = new BaseColor(80, 80, 80);
                            cell.BorderColorTop = new BaseColor(80, 80, 80);
                            cell.BorderColorLeft = new BaseColor(80, 80, 80);
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            tableShipping.AddCell(cell);

                            cell = new PdfPCell(new Paragraph("Lot", _standardFont));
                            cell.Border = Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                            cell.BackgroundColor = new BaseColor(80, 80, 80);
                            cell.BorderColorTop = new BaseColor(80, 80, 80);
                            cell.BorderColorLeft = new BaseColor(80, 80, 80);
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            tableShipping.AddCell(cell);

                        }
                        else
                        {

                            cell = new PdfPCell(new Paragraph("Shipping Consignee", _standardFont));
                            cell.Border = Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                            cell.BackgroundColor = new BaseColor(80, 80, 80);
                            cell.BorderColorTop = new BaseColor(80, 80, 80);
                            cell.BorderColorLeft = new BaseColor(80, 80, 80);
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            tableShipping.AddCell(cell);

                        }

                    }
                    valor = dm["ShippingControl"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    tableShipping.AddCell(cell);

                    valor = dm["ShippingQuantity"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    tableShipping.AddCell(cell);

                    valor = dm["DepartureDate"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    tableShipping.AddCell(cell);

                    valor = dm["ShippingTrailer"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    tableShipping.AddCell(cell);

                    valor = dm["ShippingUser"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.RIGHT_BORDER | Rectangle.LEFT_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    tableShipping.AddCell(cell);

                    valor = dm["Carrier"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.LEFT_BORDER;
                    cell.BorderColorLeft = new BaseColor(243, 82, 9);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    tableShipping.AddCell(cell);

                    

                    if(kuser == "LAREDO")
                    {
                        valor = dm["Consignee"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        tableShipping.AddCell(cell);


                        //pallet lot
                        valor = dm["loteTarima"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        tableShipping.AddCell(cell);

                        //customer lot
                        valor = dm["loteCliente"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.LEFT_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        tableShipping.AddCell(cell);

                        //lot
                        valor = dm["lote"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.RIGHT_BORDER | Rectangle.LEFT_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        tableShipping.AddCell(cell);


                    }
                    else
                    {

                        valor = dm["Consignee"].ToString();
                        cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                        cell.Border = Rectangle.RIGHT_BORDER | Rectangle.LEFT_BORDER;
                        cell.BorderColorLeft = new BaseColor(243, 82, 9);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        tableShipping.AddCell(cell);



                    }
                }

                cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
                cell.Border = Rectangle.TOP_BORDER;

                if(kuser == "LAREDO")
                {
                    cell.Colspan = 10;
                }
                else
                {
                    cell.Colspan = 7;

                }

                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                tableShipping.AddCell(cell);


                document.Add(tableEntry);
                document.Add(tableShipping);

            }//end of loop



            
            DataTable tablaSql = SQLDBConn.DevolverTabla(
                "SELECT count(Distinct DSTI.no_parte) as totalPartes " +
                "FROM dst_entrada LEFT JOIN dst_inventario DSTI ON  DSTI.no_controlE = dst_entrada.no_control " +
                "LEFT JOIN clientes C on C.cliente_id = dst_entrada.cliente " +
                "WHERE dst_entrada.fecha_llegada BETWEEN('" + parametros.StrFechaInicio + "') and ('" + parametros.StrFechaFinal + "') " +
                "AND dst_entrada.CLIENTE=CASE WHEN '" + parametros.ClienteID + "' <>'-1' THEN 8 ELSE dst_entrada.cliente END " +
                "AND dst_entrada.BODEGA= '"+ parametros.StrBodega + "'" 



                );

    
            
            
            if (tablaSql.Rows.Count > 0 ) {
                totalUniqueProducts = tablaSql.Rows[0]["totalPartes"].ToString();
            }
            

            


            

            table = new PdfPTable(7);

            table.TotalWidth = document.PageSize.Width - 50;
            table.LockedWidth = true;
            table.SetWidthPercentage(new float[] { 50f, 40f, 50f, 45f, 45f, 40f, 45f }, document.PageSize);

            // la barra de abajo del reporte 
            valor = " ";
            cell = new PdfPCell(new Paragraph(valor, _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.TOP_BORDER;
            cell.Colspan = 14;
            table.AddCell(cell);

            
            

            cell = new PdfPCell(new Paragraph("Total Entries: ", _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(totalEntries.ToString(), _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            cell.Colspan = 2;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Total Cartones: ", _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(totalCartones.ToString(), _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            cell.Colspan = 10;
            table.AddCell(cell);



            cell = new PdfPCell(new Paragraph("Total Products: ", _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(totalProducts.ToString(), _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            cell.Colspan = 2;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Total Distinct Products: ", _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);



            cell = new PdfPCell(new Paragraph(totalUniqueProducts, _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            cell.Colspan = 10;
            table.AddCell(cell);




            cell = new PdfPCell(new Paragraph("Total Bundles: ", _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(totalBundles.ToString(), _standardFontD));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            cell.Colspan = 13;
            table.AddCell(cell);

            

            document.Add(table);
            document.Close();
            writer.Close();
            var pdf = mem.ToArray();
            return Convert.ToBase64String(pdf);
        }
    }
}