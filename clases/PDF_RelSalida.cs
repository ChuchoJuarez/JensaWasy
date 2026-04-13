using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Newtonsoft.Json;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Diagnostics.Eventing.Reader;
using TrazabilidadJansa.clases;

namespace TrazabilidadJansa.clases
{
    public class PDF_RelSalida
    {
        public static string GenerarReporte(string nomarch, clases.EntradaBodega parametros, DataTable dt)
        {
            String kuser = System.Configuration.ConfigurationManager.AppSettings["kuser"];

            Document document = new Document(PageSize.LETTER);
            string valor = "";
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);
            iTextSharp.text.Rectangle rec = new iTextSharp.text.Rectangle(612, 792);

            /*PageEventHelper pageEventHelper = new PageEventHelper();*/
           /* writer.PageEvent = pageEventHelper;*/

            document.Open();

            Font _standardFont = new Font(Font.FontFamily.COURIER, 10, Font.BOLD, BaseColor.BLACK);
            Font _standardFontD = new Font(Font.FontFamily.COURIER, 8, Font.NORMAL, BaseColor.BLACK);
            PdfPTable table = new PdfPTable(1);
            table.TotalWidth = 100;
            PdfPCell cell = new PdfPCell();


            BarcodeQRCode qrCode = new BarcodeQRCode(dt.Rows[0]["caja"].ToString().ToUpper(), 100, 100, null);
            Image imgQr = qrCode.GetImage();
            imgQr.ScaleAbsolute(75f, 75f); // Tamaño ajustado para QR
            imgQr.SetAbsolutePosition(document.PageSize.Width - 70f - 70f, document.PageSize.Height - 110f);
            document.Add(imgQr);



            HeaderPDF EmpresaData = new HeaderPDF();
            document.Add(EmpresaData.HeaderEmpresa(parametros.bodegaId.ToString(), document));

            cell = new PdfPCell(new Paragraph("LOAD ORDER", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 3;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            document.Add(table);

            table = new PdfPTable(4);

            table.WidthPercentage = 100;

            cell = new PdfPCell(new Paragraph("ORDER:", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            valor = dt.Rows[0]["folio"].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("DATE:", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            valor = dt.Rows[0]["FechaOC"].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 10, Font.NORMAL)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(cell);
            document.Add(table);
            table = new PdfPTable(2);
            table.WidthPercentage = 100;

            if (kuser == "NIPPON")
            {
                cell = new PdfPCell(new Paragraph("FTZ:", _standardFont));
                cell.Border = 0;
                table.AddCell(cell);
                valor = dt.Rows[0]["FTZ_NIPPON"].ToString().ToUpper();
                cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));

            }
            else if (kuser == "EMIRELES")
            {
                cell = new PdfPCell(new Paragraph("", _standardFont));
                cell.Border = 0;
                table.AddCell(cell);
                valor = "";
                cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            }
            else
            {
                cell = new PdfPCell(new Paragraph("REFERENCIA/PEDIMENTO:", _standardFont));
                cell.Border = 0;
                table.AddCell(cell);
                valor = dt.Rows[0]["referencia_cliente"].ToString().ToUpper();
                cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            }


            cell.Border = 0;
            table.AddCell(cell);
            document.Add(table);
            table = new PdfPTable(1);
            table.WidthPercentage = 100;
            cell = new PdfPCell(new Paragraph("ORIGIN:", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["Cliente"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            valor = dt.Rows[0]["Origen"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("CARRIER:", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);
            valor = dt.Rows[0]["Linea"].ToString().ToUpper();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);

            document.Add(table);
            table = new PdfPTable(6);
            table.WidthPercentage = 100;
            cell = new PdfPCell(new Paragraph("TRAILER:", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);
            valor = dt.Rows[0]["caja"].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(cell);


            cell = new PdfPCell(new Paragraph("SEALS:", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);
            valor = dt.Rows[0]["sellos"].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("VEHICLE #:", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);
            valor = dt.Rows[0]["placas"].ToString();
            cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(cell);
            document.Add(table);



            string PalletActual = "";
            string SalidaActual = "";
            int totalpallets = 0;
            int mexusQuantityBundle = 0;
            foreach (DataRow dr in dt.Rows)
            {

                if (kuser == "LAREDO")
                {
                    table = new PdfPTable(8);
                    table.TotalWidth = document.PageSize.Width - 50;
                    table.LockedWidth = true;
                    table.SetWidthPercentage(new float[] { 20f, 15f, 40f, 30f, 20f, 20f, 20f, 15f }, document.PageSize);
                }
                else if (kuser == "ABD")
                {
                    table = new PdfPTable(6);
                    table.TotalWidth = document.PageSize.Width - 50;
                    table.LockedWidth = true;

                    table.SetWidthPercentage(new float[] { 30f, 20f, 60f, 30f, 25f, 25f }, document.PageSize);
                }
                else if (kuser == "MEXUS")
                {
                    table = new PdfPTable(6);
                    table.TotalWidth = document.PageSize.Width - 50;
                    table.LockedWidth = true;

                    table.SetWidthPercentage(new float[] { 30f, 20f, 60f, 30f, 25f, 25f }, document.PageSize);
                }
                else
                {
                    table = new PdfPTable(5);
                    table.TotalWidth = document.PageSize.Width - 50;
                    table.LockedWidth = true;
                    table.SetWidthPercentage(new float[] { 30f, 20f, 60f, 30f, 30f }, document.PageSize);
                }


                if (SalidaActual != dr["no_control"].ToString())
                {

                    //tabla para 6 campos General 
                    PdfPTable table1 = new PdfPTable(6);
                    table1.TotalWidth = document.PageSize.Width - 50;
                    table1.LockedWidth = true;
                    table1.SetWidthPercentage(new float[] { 30f, 20f, 60f, 30f, 25f, 25f }, document.PageSize);

                    cell = new PdfPCell(new Paragraph("CONTROL:  " + dr["no_control"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                    cell.Colspan = 6;
                    cell.Border = Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new iTextSharp.text.BaseColor(192, 192, 192);
                    table1.AddCell(cell);
                    cell = new PdfPCell(new Paragraph("REFERENCE:", _standardFont));
                    cell.Border = Rectangle.TOP_BORDER;
                    table1.AddCell(cell);

                    valor = dt.Rows[0]["ReferenciaS"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                    cell.Border = Rectangle.TOP_BORDER;
                    cell.Colspan = 6;
                    table1.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("SHIP TO:", _standardFont));
                    cell.Colspan = 6;
                    cell.Border = Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new iTextSharp.text.BaseColor(255, 255, 255);
                    table1.AddCell(cell);
                    valor = dr["Consig"].ToString().ToUpper();
                    cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                    cell.Border = 0;
                    cell.Colspan = 6;
                    table1.AddCell(cell);
                    valor = dr["Destino"].ToString().ToUpper();
                    cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                    cell.Border = 0;
                    cell.Colspan = 6;
                    table1.AddCell(cell);

                    valor = dr["DestinoCD"].ToString().ToUpper();
                    cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                    cell.Border = 0;
                    cell.Colspan = 6;
                    table1.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("PO:", _standardFont));
                    cell.Border = Rectangle.TOP_BORDER;
                    table1.AddCell(cell);

                    valor = dt.Rows[0]["PO"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                    cell.Border = Rectangle.TOP_BORDER;
                    cell.Colspan = 6;
                    table1.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("SPECIAL INSTRUCTIONS:", _standardFont));
                    cell.Border = Rectangle.TOP_BORDER;
                    table1.AddCell(cell);

                    valor = dt.Rows[0]["especial_instructions"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                    cell.Border = Rectangle.TOP_BORDER;
                    cell.Colspan = 6;
                    table1.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 8, Font.NORMAL)));
                    cell.Border = Rectangle.TOP_BORDER;
                    cell.Colspan = 6;
                    table1.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("TOTAL: " + dr["TotalC"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.BLACK)));
                    cell.Border = Rectangle.NO_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cell.Colspan = 6;
                    table1.AddCell(cell);

                    SalidaActual = dr["no_control"].ToString();
                    document.Add(table1);

                }




                if (PalletActual != dr["no_pallet"].ToString())
                {
                    cell = new PdfPCell(new Paragraph("PART NUM", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                    cell.Border = Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(192, 192, 192);
                    cell.BorderColorLeft = new BaseColor(192, 192, 192);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("QUANTITY", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                    cell.Border = Rectangle.TOP_BORDER;
                    cell.BackgroundColor = new BaseColor(192, 192, 192);
                    cell.BorderColorLeft = new BaseColor(192, 192, 192);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("DESCRIPTION", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                    cell.Border = Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(192, 192, 192);
                    cell.BackgroundColor = new BaseColor(192, 192, 192);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Paragraph("UNIT", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                    cell.Border = Rectangle.TOP_BORDER;
                    cell.BorderColorLeft = new BaseColor(192, 192, 192);
                    cell.BackgroundColor = new BaseColor(192, 192, 192);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);



                    if (kuser == "ABD")
                    {
                        cell = new PdfPCell(new Paragraph("WEIGHT (LBS)", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                        cell.Border = Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(192, 192, 192);
                        cell.BackgroundColor = new BaseColor(192, 192, 192);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("PACKLIST", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                        cell.Border = Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(192, 192, 192);
                        cell.BackgroundColor = new BaseColor(192, 192, 192);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);
                    }
                    else if (kuser == "LAREDO")
                    {

                        cell = new PdfPCell(new Paragraph("WEIGHT (LBS)", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                        cell.Border = Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(192, 192, 192);
                        cell.BackgroundColor = new BaseColor(192, 192, 192);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);


                        cell = new PdfPCell(new Paragraph("PALLET LOT", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                        cell.Border = Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(192, 192, 192);
                        cell.BackgroundColor = new BaseColor(192, 192, 192);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("CUSTOMER LOT", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                        cell.Border = Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(192, 192, 192);
                        cell.BackgroundColor = new BaseColor(192, 192, 192);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("LOT", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                        cell.Border = Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(192, 192, 192);
                        cell.BackgroundColor = new BaseColor(192, 192, 192);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                    }
                    if (kuser == "MEXUS")
                    {
                        cell = new PdfPCell(new Paragraph("WEIGHT (LBS)", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                        cell.Border = Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(192, 192, 192);
                        cell.BackgroundColor = new BaseColor(192, 192, 192);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                        cell = new PdfPCell(new Paragraph("QUANTITY BUNDLE", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                        cell.Border = Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(192, 192, 192);
                        cell.BackgroundColor = new BaseColor(192, 192, 192);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);

                    }
                    else
                    {

                        cell = new PdfPCell(new Paragraph("WEIGHT (LBS)", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                        cell.Border = Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER;
                        cell.BorderColorLeft = new BaseColor(192, 192, 192);
                        cell.BackgroundColor = new BaseColor(192, 192, 192);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);


                    }

                    ///////////////////////////////////////////////

                    cell = new PdfPCell(new Paragraph(dr["Tpallet"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
                    cell.Border = Rectangle.RIGHT_BORDER | Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER;

                    if (kuser == "ABD")
                        cell.Colspan = 6;
                    else if (kuser == "LAREDO")
                        cell.Colspan = 8;
                    else if (kuser == "MEXUS")
                        cell.Colspan = 6;
                    else
                        cell.Colspan = 5;

                    cell.BackgroundColor = new BaseColor(192, 192, 192);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    /*
                                        BarcodeQRCode qrCodes = new BarcodeQRCode(dr["no_pallet"].ToString().ToUpper().ToUpper(), 100, 100, null);
                                        Image imgQrs = qrCodes.GetImage();
                                        imgQrs.ScaleAbsolute(50f, 50f); // Tamaño ajustado para QR

                                        cell = new PdfPCell(imgQrs);
                                        cell.Border = Rectangle.RIGHT_BORDER | Rectangle.LEFT_BORDER;
                    */

                    // Fix for CS1503: Argumento 1: no se puede convertir de 'string' a 'iTextSharp.text.Phrase'
                    // The issue is that PdfPCell expects a Phrase object, not a string. 
                    // We need to wrap the string in a Phrase or Paragraph object.

                    cell = new PdfPCell(new Phrase(dr["no_pallet"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.BLACK)));
                    cell = new PdfPCell(new Paragraph(dr["no_pallet"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.BLACK)));
                    if (kuser == "ABD")
                        cell.Colspan = 6;
                    else if (kuser == "LAREDO")
                        cell.Colspan = 8;
                    else if (kuser == "MEXUS")
                        cell.Colspan = 6;
                    else
                        cell.Colspan = 5;

                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    PalletActual = dr["no_pallet"].ToString();
                    totalpallets++;

                    ////////////////////////////////////////////////
                }

                if (dr["directo"].ToString() == "True")
                {
                    totalpallets = int.Parse(dr["cantidad_salida_tarimas"].ToString());

                }

                valor = dr["no_parte"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.Border = Rectangle.LEFT_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                valor = dr["cantidad_Salida"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                valor = dr["descripcion"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);

                valor = dr["DESCB"].ToString();
                cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                cell.BorderWidth = 0;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);



                if (kuser == "ABD")
                {
                    valor = dr["peso"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["packing_list"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.RIGHT_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }
                else if (kuser == "LAREDO")
                {

                    valor = dr["peso"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);


                    valor = dr["lote_tarima"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["lote_cliente"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["lote"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.RIGHT_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                }
                else if (kuser == "MEXUS")
                {
                    valor = dr["peso"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.BorderWidth = 0;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    valor = dr["cantidad_bulto"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.RIGHT_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    mexusQuantityBundle += Int32.Parse(dr["cantidad_bulto"].ToString());


                }
                else
                {

                    valor = dr["peso"].ToString();
                    cell = new PdfPCell(new Paragraph(valor, _standardFontD));
                    cell.Border = Rectangle.RIGHT_BORDER;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);


                }

                document.Add(table);


            }//for each end

            if (kuser == "LAREDO")
            {
                table = new PdfPTable(8);
                table.TotalWidth = document.PageSize.Width - 50;
                table.LockedWidth = true;
                table.SetWidthPercentage(new float[] { 20f, 15f, 40f, 30f, 20f, 20f, 20f, 15f }, document.PageSize);
            }
            else if (kuser == "ABD")
            {
                table = new PdfPTable(6);
                table.TotalWidth = document.PageSize.Width - 50;
                table.LockedWidth = true;

                table.SetWidthPercentage(new float[] { 30f, 20f, 60f, 30f, 25f, 25f }, document.PageSize);
            }
            else if (kuser == "MEXUS")
            {
                table = new PdfPTable(6);
                table.TotalWidth = document.PageSize.Width - 50;
                table.LockedWidth = true;

                table.SetWidthPercentage(new float[] { 30f, 20f, 60f, 30f, 25f, 25f }, document.PageSize);
            }
            else
            {
                table = new PdfPTable(5);
                table.TotalWidth = document.PageSize.Width - 50;
                table.LockedWidth = true;
                table.SetWidthPercentage(new float[] { 30f, 20f, 60f, 30f, 30f }, document.PageSize);
            }


            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));
            cell.Border = Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER;

            cell.HorizontalAlignment = Element.ALIGN_RIGHT;


            if (kuser == "ABD")
                cell.Colspan = 6;
            else if (kuser == "LAREDO")
                cell.Colspan = 8;
            else if (kuser == "MEXUS")
            {
                cell.Colspan = 6;
                totalpallets = mexusQuantityBundle;
            }
            else
                cell.Colspan = 5;

            table.AddCell(cell);



            cell = new PdfPCell(new Paragraph("TOTAL BUNDLES  LOAD ORDER: " + totalpallets.ToString(), FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.WHITE)));

            cell.Border = Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER;
            cell.BorderColorLeft = new BaseColor(192, 192, 192);
            cell.BackgroundColor = new BaseColor(192, 192, 192);
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;

            if (kuser == "ABD")
                cell.Colspan = 6;
            else if (kuser == "LAREDO")
                cell.Colspan = 8;
            else if (kuser == "MEXUS")
                cell.Colspan = 6;
            else
                cell.Colspan = 5;

            table.AddCell(cell);



            document.Add(table);

            document.Close();
            writer.Close();

            var pdf = mem.ToArray();
            return Convert.ToBase64String(pdf);
        }
    }
}