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
using ZXing;

namespace TrazabilidadJansa.clases
{
    public class PDF_BL
    {
        public static string GenerarReporte(string nomarch, TrazabilidadJansa.clases.EntradaBodega parametros, DataTable dt)
        {
            Document document = new Document(PageSize.LETTER);


            document.SetMargins(0f, 0f, 15f, 0f);

            string valor = "";
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);

            document.Open();

            Font _standardFont = new Font(Font.FontFamily.COURIER, 7, Font.NORMAL, BaseColor.BLACK);
            PdfPTable table = new PdfPTable(1);
            PdfPCell cell = new PdfPCell();

            HeaderPDF EmpresaData = new HeaderPDF();
            document.Add(EmpresaData.HeaderEmpresa(parametros.bodegaId.ToString(), document));

            cell = new PdfPCell(new Paragraph("BILL OF LADING", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;            
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 12, Font.BOLD)));
            cell.Border = 0;
            cell.Colspan = 3;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            document.Add(table);
            table = new PdfPTable(3);
            table.SetWidths(new float[] { 60f, 20f, 20f });

            cell = new PdfPCell(new Paragraph(dt.Rows[0]["Linea"].ToString(), _standardFont));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("BL Number:", FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph(dt.Rows[0]["no_control"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);


            cell = new PdfPCell(new Paragraph("Carrier", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            //cell = new PdfPCell(new Paragraph("Shipper's No.:"+"\n"+"Entry Number: ", FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));

            cell.Border = 0;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("\n \n", FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);
            document.Add(table);


            table = new PdfPTable(3);
            table.SetWidths(new float[] { 60f, 20f, 20f });
            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            cell.Border = 0;
            cell.Colspan = 1;
            table.AddCell(cell);            
            cell = new PdfPCell(new Paragraph("PO: " + dt.Rows[0]["PO"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = 0;
            cell.Colspan = 1;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            cell.Border = 0;
            cell.Colspan = 1;
            table.AddCell(cell);
            // REFERENCE
            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            cell.Border = 0;
            cell.Colspan = 1;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("REFERENCE: " + dt.Rows[0]["ReferenciaS"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD)));
            //cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD)));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = 0;
            cell.Colspan = 1;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
            cell.Border = 0;
            cell.Colspan = 1;
            table.AddCell(cell);
            document.Add(table);

            table = new PdfPTable(3);
            table.SetWidths(new float[] { 33f, 33f, 34f });


            cell = new PdfPCell(new Paragraph("LAREDO,TX "+DateTime.Today.ToShortDateString(), _standardFont));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("From: " + dt.Rows[0]["Cliente"].ToString() + "\n" + dt.Rows[0]["Origen"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);


            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD)));
            cell.Border = 0;
            table.AddCell(cell);
            document.Add(table);
            table = new PdfPTable(2);
            table.SetWidths(new float[] { 20f, 80f });
            cell = new PdfPCell(new Paragraph("Consigned to: " , _standardFont));
            cell.Border = 0;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph(dt.Rows[0]["Consig"].ToString() , FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
            cell.Border = 0;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("Destination: " , _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph(dt.Rows[0]["Destino"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("City/State/Zip", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph(dt.Rows[0]["DestinoCD"].ToString(), FontFactory.GetFont(FontFactory.COURIER,7 , Font.NORMAL)));
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("Delivery Carrier:", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);

            PdfPTable tableAc1 = new PdfPTable(3);
            cell = new PdfPCell(new Paragraph(dt.Rows[0]["Linea"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.TOP_BORDER;
            tableAc1.AddCell(cell);
            cell = new PdfPCell(new Paragraph("Car or Vehicle #:", FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
            cell.HorizontalAlignment = Element.ALIGN_RIGHT ;
            cell.Border = Rectangle.TOP_BORDER;
            tableAc1.AddCell(cell);
            cell = new PdfPCell(new Paragraph(dt.Rows[0]["placas"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.TOP_BORDER;
            tableAc1.AddCell(cell);

            cell = new PdfPCell(tableAc1);
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("", _standardFont));
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL)));
            cell.Border = Rectangle.TOP_BORDER;
            table.AddCell(cell);
            document.Add(table);

            table = new PdfPTable(3);
            table.SetWidths(new float[] { 20f, 15f, 65f });

            cell = new PdfPCell(new Paragraph("# of "+ dt.Rows[0]["Unidad"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("HM", FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("Prod. Code, Kind of Package, Description Of Articles Special Marks and Exceptions", FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER;
            table.AddCell(cell);

            //llenar tabla
            foreach (DataRow dr in dt.Rows)
            {
                cell = new PdfPCell(new Paragraph(dr["cantidad_salida"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Border =  Rectangle.RIGHT_BORDER | Rectangle.LEFT_BORDER;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph(dr["no_parte"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Border =  Rectangle.RIGHT_BORDER;
                table.AddCell(cell);
                cell = new PdfPCell(new Paragraph(dr["descripcion"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Border = Rectangle.RIGHT_BORDER;
                table.AddCell(cell);

            }
            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = Rectangle.BOTTOM_BORDER  | Rectangle.RIGHT_BORDER | Rectangle.LEFT_BORDER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = Rectangle.BOTTOM_BORDER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("TOTAL "+ dt.Rows[0]["Unidad"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = 0;
            table.AddCell(cell);


            cell = new PdfPCell(new Paragraph("PALLETS/BUNDLES", FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("#################", FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border =0;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph(dt.Rows[0]["TotalC"].ToString().ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(dt.Rows[0]["TotalP"].ToString().ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = 0;
            table.AddCell(cell);


            cell = new PdfPCell(new Paragraph(" ", FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border =  0;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("DRIVER BY SIGNING THIS YOU WILL BE CONFIRMING BOX COUNT AT TIME OF PICKUP" +
" WHEN DELIVERING SHIPMENT, RECEIVER MUST SIGN FOR BOXES NOT FOR PALLETS." +
" OPCBS INC DEMO, IS ONLY THE U.S.CUSTOM BROKER AND WILL NOT BE" +
" RESPONSIBLE FOR ANY FREIGHT CHARGES OR ANY DELAYS ON DELIVERY", FontFactory.GetFont(FontFactory.COURIER, 5, Font.BOLD, BaseColor.BLACK)));             
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Border = 0;
            table.AddCell(cell);
            document.Add(table);
            table = new PdfPTable(1);

            cell = new PdfPCell(new Paragraph("\n", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.BLACK)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("TOTAL WEIGHT: " + dt.Rows[0]["TOTALPESO"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = 0;
            table.AddCell(cell);           

            cell = new PdfPCell(new Paragraph("\n \n", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.BLACK)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Special instructions: " + dt.Rows[0]["especial_instructions"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.NORMAL, BaseColor.BLACK)));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("\n \n", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.BLACK)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("If the shipment moves between two ports by a carrier by water, the law requires that the packing list state whether it is carrier's or shipper's weight. NOTE - Where the rate is dependent on value, shippers are required to state"+
" especially in writing the agreed or declared value of the property."+
" The agreed or declared value of the property is hereby specially ", FontFactory.GetFont(FontFactory.COURIER, 5, Font.NORMAL, BaseColor.BLACK)));
            cell.Border = 0;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("The agreed or declared value of the property is hereby specially started by the shipper to be not excedding.", FontFactory.GetFont(FontFactory.COURIER, 5, Font.BOLD, BaseColor.BLACK)));
            cell.Border = 0;
            table.AddCell(cell);
            document.Add(table);
            table = new PdfPTable(4);
            cell = new PdfPCell(new Paragraph("Driver Name: " + dt.Rows[0]["Driver"].ToString(),  FontFactory.GetFont(FontFactory.COURIER, 6, Font.BOLD, BaseColor.BLACK)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);   
            cell = new PdfPCell(new Paragraph("Trailer #: " + dt.Rows[0]["caja"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 6, Font.BOLD, BaseColor.BLACK)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("Seal(s):" + dt.Rows[0]["sellos"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 6, Font.BOLD, BaseColor.BLACK)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("Shipping date:" + dt.Rows[0]["Fecha"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 6, Font.BOLD, BaseColor.BLACK)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph(dt.Rows[0]["Driver"].ToString(), FontFactory.GetFont(FontFactory.COURIER, 7, Font.BOLD, BaseColor.BLACK)));
            cell.Border = Rectangle.BOTTOM_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);


            // Reemplazo del código de barras por código QR
            BarcodeQRCode qrCode = new BarcodeQRCode(dt.Rows[0]["caja"].ToString().ToUpper(), 100, 100, null);
            Image imgQr = qrCode.GetImage();
            imgQr.ScaleAbsolute(50f, 50f); // Tamaño ajustado para QR
            cell = new PdfPCell(imgQr);
            cell.Border =  Rectangle.BOTTOM_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 6, Font.BOLD, BaseColor.BLACK)));
            cell.Border =Rectangle.BOTTOM_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontFactory.COURIER, 6, Font.BOLD, BaseColor.BLACK)));
            cell.Border =  Rectangle.BOTTOM_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);



            document.Add(table);
            table = new PdfPTable(1);
            cell = new PdfPCell(new Paragraph("The property described below, in apparent good order, except as noted (contents and condition of contents of packages unknown), marked and described as indicating " +
"below, witch said carrier(The words carrier being understood through this contract as meaning any person or corporation in possession of the property under the contract)" +
" agrees to carry to its usual place of delivery at said destination, if on its own route, otherwise to deliver to another carrier on the route of said destination. It is mutually" +
" agreed, as to each carrier of all or any of said property over all or any portion of said route to destination, and as to each party at any time interested in all or any said pro," +
" that every service to be performed hereunder shall be subject to all the terms and conditions of the Uniform Domestic Straight Bill of Lading set forth(1) in Official" +
" Southern, Western and illinois Freight Classification in effect on the date thereof, if this is a rail - water shipment, or(2) in the applicable motor carrier classification or" +
" tariff if this is a motor carrier shipment. \n", FontFactory.GetFont(FontFactory.COURIER, 6, Font.NORMAL)));
            cell.Border = Rectangle.NO_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_JUSTIFIED_ALL;
            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("Shipper hereby certifies that he is familiar with all the terms and conditions of the said Bill of Lading, including those on the back thereof, set forth in the" +
" classification of tariff which governs the transportation of this shipment, and the said terms and conditions are hereby agreed to by the shipper and accepted for" +
" himself and his assigns. \n", FontFactory.GetFont(FontFactory.COURIER, 6, Font.BOLD)));
            cell.Border = Rectangle.NO_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_JUSTIFIED_ALL;
            table.AddCell(cell);
            document.Add(table);
            table = new PdfPTable(3);
            table.SetWidths(new float[] { 30f, 40f, 30f});
            cell = new PdfPCell(new Paragraph("Term of Delivery" , FontFactory.GetFont(FontFactory.COURIER, 6, Font.BOLD, BaseColor.BLACK)));
            cell.Border = 0;
            cell.Colspan = 3;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("\n ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.BLACK)));
            cell.Border = 0;
            cell.Colspan = 3;
            table.AddCell(cell);
            cell = new PdfPCell(new Paragraph("Type Freight ", FontFactory.GetFont(FontFactory.COURIER, 6, Font.BOLD, BaseColor.BLACK)));
            cell.Border = 0;
            cell.Colspan = 3;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(cell);
            string TipoF = "";
            switch (dt.Rows[0]["TipoF"].ToString())
            {
                case "1":
                    TipoF = "Prepaid";
                    break;
                case "2":
                    TipoF = "Collect";
                    break;
                case "3":
                    TipoF = "Third Party";
                    break;
                default:
                    TipoF = "No Declared";
                    break;
            }
            cell = new PdfPCell(new Paragraph(TipoF, FontFactory.GetFont(FontFactory.COURIER, 6, Font.NORMAL, BaseColor.BLACK)));
            cell.Border = 0;
            cell.Colspan = 3;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(cell);
            PdfPTable  tablet = new PdfPTable(1);
            cell = new PdfPCell(new Paragraph("Driver signature:" , FontFactory.GetFont(FontFactory.COURIER, 6, Font.BOLD, BaseColor.BLACK)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            tablet.AddCell(cell);
            cell = new PdfPCell(new Paragraph("                                                                            ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.BLACK)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            tablet.AddCell(cell);
            cell = new PdfPCell(new Paragraph("Shipper Signature:", FontFactory.GetFont(FontFactory.COURIER, 6, Font.BOLD, BaseColor.BLACK)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            tablet.AddCell(cell);
            cell = new PdfPCell(new Paragraph("                                                                            ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.BLACK)));
            cell.Border = Rectangle.TOP_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            tablet.AddCell(cell);

            cell = new PdfPCell(tablet);
            cell.Border = Rectangle.TOP_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;

            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("\n \n \n \n", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.BLACK)));
            cell.Border = 0;
            table.AddCell(cell);

            PdfPTable tablet2 = new PdfPTable(1);
            cell = new PdfPCell(new Paragraph("Subject to Section 7 of conditions of applicable bill of"+
" lading, if this shipment to be delivered to the"+
" consignator, the consignator shall sign the following"+
" statement:"+
" The carrier shall not make delivery of this shipment"+
" without payment of the freight and all other lawful"+
" charges.", FontFactory.GetFont(FontFactory.COURIER, 6, Font.BOLD, BaseColor.BLACK)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            tablet2.AddCell(cell);
            cell = new PdfPCell(new Paragraph(" \n \n", FontFactory.GetFont(FontFactory.COURIER, 6, Font.BOLD, BaseColor.BLACK)));
            cell.Border = Rectangle.BOTTOM_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            tablet2.AddCell(cell);
            cell = new PdfPCell(new Paragraph("(Signature of consignor)", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.BLACK)));
            cell.Border = 0;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            tablet2.AddCell(cell);
            cell = new PdfPCell(tablet2);
            cell.Border = Rectangle.TOP_BORDER;
            cell.HorizontalAlignment = Element.ALIGN_LEFT;

            table.AddCell(cell);

            cell = new PdfPCell(new Paragraph("\n \n ", FontFactory.GetFont(FontFactory.COURIER, 8, Font.BOLD, BaseColor.BLACK)));
            cell.Border = 0;
            cell.Colspan = 3;
            table.AddCell(cell);

            document.Add(table);

            document.Close();
            writer.Close();

            var pdf = mem.ToArray();
            return Convert.ToBase64String(pdf);
        }
    }
}