using System;
using System.Data;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace TrazabilidadJansa.clases
{
    public class PDF_Pase
    {
        public static string GenerarReporte(string nomarch, DataTable dt, int tipo)
        {
            // Configuración del documento
            Document document = new Document(PageSize.LETTER);
            var mem = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, mem);

            document.Open();

            // Agregar encabezado de empresa
            HeaderPDF EmpresaData = new HeaderPDF();
            document.Add(EmpresaData.HeaderEmpresa("1", document));

            // Fuentes
            Font fontTitulo = new Font(Font.FontFamily.HELVETICA, 14, Font.BOLD, BaseColor.BLACK);
            Font fontNormal = new Font(Font.FontFamily.HELVETICA, 10, Font.NORMAL, BaseColor.BLACK);
            Font fontNegrita = new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD, BaseColor.BLACK);

            // Título según tipo (ENTRADA o SALIDA)
            Paragraph titulo = new Paragraph(tipo == 1 ? "GATE PASS IN" : "GATE PASS OUT", fontTitulo);
            titulo.Alignment = Element.ALIGN_CENTER;
            titulo.SpacingAfter = 15f;
            document.Add(titulo);

            string Folio = tipo == 1 ? dt.Rows[0]["NumOperacion"].ToString(): dt.Rows[0]["NoSalida"].ToString();

            // Agregar número de documento
            if (tipo == 1)
            {
                Paragraph numDocumento = new Paragraph($"PASS IN: {Folio}", fontNormal);
                numDocumento.Alignment = Element.ALIGN_RIGHT;
                document.Add(numDocumento);
            }
            else
            {
                Paragraph numDocumento = new Paragraph($"PASS OUT: {Folio}", fontNormal);
                numDocumento.Alignment = Element.ALIGN_RIGHT;
                document.Add(numDocumento);
            }


            // Agregar QR en esquina superior derecha
            BarcodeQRCode qrCode = new BarcodeQRCode(Folio, 100, 100, null);
            Image qrImage = qrCode.GetImage();
            qrImage.ScaleAbsolute(80f, 80f);
            qrImage.SetAbsolutePosition(document.PageSize.Width - 100f, document.PageSize.Height - 100f);
            document.Add(qrImage);

            // Tabla principal según tipo
            if (tipo == 1) // ENTRADA
            {
                CrearTablaEntrada(document, dt, fontNormal, fontNegrita);
            }
            else // SALIDA
            {
                CrearTablaSalida(document, dt, fontNormal, fontNegrita);
            }

            document.Close();
            writer.Close();

            return Convert.ToBase64String(mem.ToArray());
        }

        private static void CrearTablaEntrada(Document document, DataTable dt, Font fontNormal, Font fontNegrita)
        {
            // Tabla de entrada
            PdfPTable tablaEntrada = new PdfPTable(2);
            tablaEntrada.WidthPercentage = 100;
            tablaEntrada.SpacingBefore = 20f;

            // Encabezado
            PdfPCell celdaEncabezado = new PdfPCell(new Phrase("ARRIVAL", fontNegrita));
            celdaEncabezado.Colspan = 2;
            celdaEncabezado.HorizontalAlignment = Element.ALIGN_CENTER;
            celdaEncabezado.BackgroundColor = new BaseColor(220, 220, 220);
            tablaEntrada.AddCell(celdaEncabezado);

            // Fila 1 - Fecha y hora
            tablaEntrada.AddCell(CrearCelda("Date:", fontNegrita));
            tablaEntrada.AddCell(CrearCelda(dt.Rows[0]["Fecha"].ToString(), fontNormal));
            tablaEntrada.AddCell(CrearCelda("Hour:", fontNegrita));
            tablaEntrada.AddCell(CrearCelda(dt.Rows[0]["Hora"].ToString(), fontNormal));
            //tablaEntrada.AddCell(CrearCelda("Hora de salida:", fontNegrita));
            //tablaEntrada.AddCell(CrearCelda("", fontNormal)); // Campo vacío para llenar
            //tablaEntrada.AddCell(CrearCelda("Puerta:", fontNegrita));
            //tablaEntrada.AddCell(CrearCelda(dt.Rows[0]["Anden"].ToString(), fontNormal));

            // Fila 2 - Tractor
            tablaEntrada.AddCell(CrearCelda("Carrier:", fontNegrita));
            tablaEntrada.AddCell(CrearCelda(dt.Rows[0]["tranombre"].ToString(), fontNormal)); // Campo vacío

            tablaEntrada.AddCell(CrearCelda("Truck no.:", fontNegrita));
            tablaEntrada.AddCell(CrearCelda(dt.Rows[0]["numtruck"].ToString(), fontNormal));
            tablaEntrada.AddCell(CrearCelda("Truck plates.:", fontNegrita));
            tablaEntrada.AddCell(CrearCelda(dt.Rows[0]["PlacasTrck"].ToString(), fontNormal));

            // Fila 3 - Caja
            tablaEntrada.AddCell(CrearCelda("Trailer no.:", fontNegrita));
            tablaEntrada.AddCell(CrearCelda(dt.Rows[0]["NumVehiculo"].ToString(), fontNormal));
            tablaEntrada.AddCell(CrearCelda("Trailer plates.:", fontNegrita));
            tablaEntrada.AddCell(CrearCelda(dt.Rows[0]["PlacasCaja"].ToString(), fontNormal));
            tablaEntrada.AddCell(CrearCelda("Type.:", fontNegrita));
            tablaEntrada.AddCell(CrearCelda(dt.Rows[0]["desc_cont"].ToString(), fontNormal));
            // Campo vacío

            // Fila 4 - Chofer
            tablaEntrada.AddCell(CrearCelda("Driver:", fontNegrita));
            tablaEntrada.AddCell(CrearCelda(dt.Rows[0]["Nombre_Chofer"].ToString(), fontNormal));
            tablaEntrada.AddCell(CrearCelda("Phone:", fontNegrita));
            tablaEntrada.AddCell(CrearCelda(dt.Rows[0]["Telefono_Chofer"].ToString(), fontNormal)); // Campo vacío

            // Sección adicional
            tablaEntrada.AddCell(CrearCelda("License:", fontNegrita));
            tablaEntrada.AddCell(CrearCelda(dt.Rows[0]["Licencia_chofer"].ToString(), fontNormal)); // Campo vacío

            // Estado de la caja
            if ((bool)dt.Rows[0]["Vacia"])
            {
                PdfPCell celdaCaja = new PdfPCell(new Phrase("STATUS --EMPTY--", fontNegrita));
                celdaCaja.Colspan = 2;
                celdaCaja.HorizontalAlignment = Element.ALIGN_CENTER;
                tablaEntrada.AddCell(celdaCaja);
            }
            else
            {
                PdfPCell celdaCaja = new PdfPCell(new Phrase("STATUS LOADED \n\n"
                    + dt.Rows[0]["Pallets"].ToString() + " " +
                    dt.Rows[0]["descripcion"].ToString() + "\n\nSeals\n\n" +
                    dt.Rows[0]["sello"].ToString(), fontNegrita));
                celdaCaja.Colspan = 2;
                celdaCaja.HorizontalAlignment = Element.ALIGN_CENTER;
                tablaEntrada.AddCell(celdaCaja);
            }
            
            // Opciones
            PdfPCell celdaOpciones = new PdfPCell(new Phrase("Reason "+ dt.Rows[0]["Motivo"].ToString(), fontNormal));
            celdaOpciones.Colspan = 2;
            celdaOpciones.HorizontalAlignment = Element.ALIGN_CENTER;
            tablaEntrada.AddCell(celdaOpciones);

            document.Add(tablaEntrada);
        }

        private static void CrearTablaSalida(Document document, DataTable dt, Font fontNormal, Font fontNegrita)
        {
            // Tabla de salida
            PdfPTable tablaSalida = new PdfPTable(3);
            tablaSalida.WidthPercentage = 100;
            tablaSalida.SpacingBefore = 20f;

            // Encabezado
            PdfPCell celdaEncabezado = new PdfPCell(new Phrase("OUT AUTHORIZATION", fontNegrita));
            celdaEncabezado.Colspan = 3;
            celdaEncabezado.HorizontalAlignment = Element.ALIGN_CENTER;
            celdaEncabezado.BackgroundColor = new BaseColor(220, 220, 220);
            tablaSalida.AddCell(celdaEncabezado);

            tablaSalida.AddCell(CrearCelda("Reason:", fontNegrita, true));
            tablaSalida.AddCell(CrearCelda("Date Out:", fontNegrita, true));
            tablaSalida.AddCell(CrearCelda("Hour Out:", fontNegrita, true));

            tablaSalida.AddCell(CrearCelda(dt.Rows[0]["Motivo_Salida"].ToString(), fontNormal));
            tablaSalida.AddCell(CrearCelda(dt.Rows[0]["Fecha_Salida"].ToString(), fontNormal));
            tablaSalida.AddCell(CrearCelda(dt.Rows[0]["Hora_Salida"].ToString(), fontNormal));

            // Opciones de salida
            tablaSalida.AddCell(CrearCelda("Truck:", fontNegrita, true));
            tablaSalida.AddCell(CrearCelda("Plates:", fontNegrita, true));
            tablaSalida.AddCell(CrearCelda("Carrier:", fontNegrita, true));


            tablaSalida.AddCell(CrearCelda(dt.Rows[0]["truckSalida"].ToString(), fontNormal));
            tablaSalida.AddCell(CrearCelda(dt.Rows[0]["PlacaTruckSalida"].ToString(), fontNormal));
            tablaSalida.AddCell(CrearCelda(dt.Rows[0]["LineaSalida"].ToString(), fontNormal));

            // Información de caja
            tablaSalida.AddCell(CrearCelda("Trailer.:", fontNegrita, true));
            tablaSalida.AddCell(CrearCelda("Plates", fontNegrita, true));
            tablaSalida.AddCell(CrearCelda("Type:", fontNegrita, true));

            tablaSalida.AddCell(CrearCelda(dt.Rows[0]["caja_Salida"].ToString(), fontNormal));
            tablaSalida.AddCell(CrearCelda(dt.Rows[0]["Placa_cajaSalida"].ToString(), fontNormal));
            tablaSalida.AddCell(CrearCelda(dt.Rows[0]["TipoCajaSalida"].ToString(), fontNormal));

            tablaSalida.AddCell(CrearCelda("Status.:", fontNegrita, true));
            tablaSalida.AddCell(CrearCelda("Load Order", fontNegrita, true));
            tablaSalida.AddCell(CrearCelda("Seals:", fontNegrita, true));

            if ((bool)dt.Rows[0]["VaciaSalida"])
            {
                tablaSalida.AddCell(CrearCelda("EMPTY", fontNormal));
            }
            else
            {
                tablaSalida.AddCell(CrearCelda("LOADED", fontNormal));
            }
                
            tablaSalida.AddCell(CrearCelda(dt.Rows[0]["OcSalida"].ToString(), fontNormal));
            tablaSalida.AddCell(CrearCelda(dt.Rows[0]["SelloSalida"].ToString(), fontNormal));
           
            tablaSalida.AddCell(CrearCelda("", fontNormal));
            tablaSalida.AddCell(CrearCelda("", fontNormal));
            tablaSalida.AddCell(CrearCelda(dt.Rows[0]["sello"].ToString(), fontNormal));

            // Firmas
            PdfPTable tablaFirmas = new PdfPTable(2);
            tablaFirmas.WidthPercentage = 100;

            tablaFirmas.AddCell(CrearCelda("Out authorization signature:", fontNegrita, true));
            tablaFirmas.AddCell(CrearCelda("Guard:", fontNegrita, true));

            tablaFirmas.AddCell(CrearCelda("\n\n", fontNormal));
            tablaFirmas.AddCell(CrearCelda("\n\n", fontNormal));

            PdfPCell celdaFirmas = new PdfPCell(tablaFirmas);
            celdaFirmas.Colspan = 3;
            tablaSalida.AddCell(celdaFirmas);

            // Sello ILS
            PdfPCell celdaSelloILS = new PdfPCell(new Phrase("Out Authorization Stamp", fontNegrita));
            celdaSelloILS.Colspan = 3;
            celdaSelloILS.HorizontalAlignment = Element.ALIGN_CENTER;
            celdaSelloILS.BackgroundColor = new BaseColor(220, 220, 220);
            tablaSalida.AddCell(celdaSelloILS);

            document.Add(tablaSalida);
        }

        private static PdfPCell CrearCelda(string texto, Font font, bool Pintada = false)
        {
            PdfPCell celda = new PdfPCell(new Phrase(texto, font));
            celda.BorderWidth = 0.5f;
            celda.Padding = 5f;
            if (Pintada)
            {
                celda.BackgroundColor = new BaseColor(220, 220, 220);
            }
            else
            {
                celda.BackgroundColor = BaseColor.WHITE;
            }
            return celda;
        }
    }
}