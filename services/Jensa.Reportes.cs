using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web.Services;
using TrazabilidadJansa.app;
using TrazabilidadJansa.clases;

namespace TrazabilidadJansa.services
{
    public partial class Jensa
    {
        [WebMethod]
        public string DetailReport(int ReporteID)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                SQLDBConn.Crearconexion("ConectJensa");
                Resp = SQLDBConn.DevolverTabla("Select  Parametros from cto_reportes where id =  " + ReporteID.ToString());
            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string GenReport(FiltrosReporte DataReport)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                SQLDBConn.Crearconexion("ConectJensa");
                DataTable DataReporte = SQLDBConn.DevolverTabla("SELECT Nombre,Descripcion, ParamSQL, Query FROM cto_reportes WHERE id = " + DataReport.ReporteID.ToString());

                if (DataReporte.Rows.Count > 0)
                {
                    string storedProc = DataReporte.Rows[0]["Query"].ToString();
                    string parametrosSQL = DataReporte.Rows[0]["ParamSQL"].ToString();
                    string reporteNombre = DataReporte.Rows[0]["Nombre"].ToString();
                    string reporteDescripcion = DataReporte.Rows[0]["Descripcion"].ToString();

                    ServiceSQL data = new ServiceSQL(storedProc, true);

                    if (parametrosSQL.Contains("@FechaInicio") && !string.IsNullOrEmpty(DataReport.FechaInicio))
                        data.SetParameters("@FechaInicio", DataReport.FechaInicio + " 00:00:00");

                    if (parametrosSQL.Contains("@FechaFin") && !string.IsNullOrEmpty(DataReport.FechaFin))
                        data.SetParameters("@FechaFin", DataReport.FechaFin + " 23:59:59");

                    if (parametrosSQL.Contains("@BodegaId") && DataReport.BodegaId > 0)
                        data.SetParameters("@BodegaId", DataReport.BodegaId);

                    if (parametrosSQL.Contains("@ClienteId") && DataReport.ClienteId > 0)
                        data.SetParameters("@ClienteId", DataReport.ClienteId);

                    if (parametrosSQL.Contains("@PatioId") && DataReport.PatioId > 0)
                        data.SetParameters("@PatioId", DataReport.PatioId);

                    if (parametrosSQL.Contains("@RackId") && DataReport.RackId > 0)
                        data.SetParameters("@RackId", DataReport.RackId);

                    if (parametrosSQL.Contains("@Pagada") && DataReport.Pagada >= 0)
                        data.SetParameters("@Pagada", DataReport.Pagada);

                    if (parametrosSQL.Contains("@Top") && DataReport.Top > 0)
                        data.SetParameters("@Top", DataReport.Top);

                    if (parametrosSQL.Contains("@SeccionId") && DataReport.SeccionId > 0)
                        data.SetParameters("@SeccionId", DataReport.SeccionId);

                    DataTable resultado = data.GetDataTable();

                    // Si se solicita Excel, devolver el Base64
                    if (DataReport.GenerarExcel)
                    {
                        string excelBase64 = GenerarExcelEnBase64(resultado, reporteNombre, reporteDescripcion, DataReport);
                        return excelBase64;
                    }
                    else
                    {
                        // Comportamiento normal: devolver datos serializados
                        return UtileriasJJ.tablaserializada(resultado);
                    }
                }
                else
                {
                    Resp.Rows.Add("0", "No se encontró el reporte solicitado");
                }
            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        private string GenerarExcelEnBase64(DataTable data, string titulo, string subtitulo, FiltrosReporte filtros)
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Reporte");

                // Configurar estilo profesional
                worksheet.TabColor = System.Drawing.Color.FromArgb(0, 51, 102);
                worksheet.View.ShowGridLines = false; // Ocultar líneas de cuadrícula para un look más limpio

                int filaActual = 1;

                // 1. Logo - Versión mejorada
                AgregarLogoMejorado(worksheet, package);

                // 2. Título con formato
                worksheet.Cells["B2"].Value = titulo.ToUpper();
                worksheet.Cells["B2"].Style.Font.Size = 18;
                worksheet.Cells["B2"].Style.Font.Bold = true;
                worksheet.Cells["B2"].Style.Font.Name = "Calibri";
                worksheet.Cells["B2"].Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(0, 51, 102));

                // 3. Subtítulo
                worksheet.Cells["B3"].Value = subtitulo;
                worksheet.Cells["B3"].Style.Font.Size = 11;
                worksheet.Cells["B3"].Style.Font.Italic = true;
                worksheet.Cells["B3"].Style.Font.Name = "Calibri";
                worksheet.Cells["B3"].Style.Font.Color.SetColor(System.Drawing.Color.Gray);

                // 4. Línea separadora
                worksheet.Cells[$"B4:D4"].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Medium;
                worksheet.Cells[$"B4:D4"].Style.Border.Top.Color.SetColor(System.Drawing.Color.FromArgb(0, 51, 102));

                // 5. Filtros aplicados
                filaActual = 6;
                int columnaInicio = 1;

                // Título de filtros
                worksheet.Cells[filaActual, columnaInicio].Value = "Filtros aplicados:";
                worksheet.Cells[filaActual, columnaInicio].Style.Font.Bold = true;
                worksheet.Cells[filaActual, columnaInicio].Style.Font.Size = 11;
                worksheet.Cells[filaActual, columnaInicio].Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(0, 51, 102));
                filaActual++;

                // Lista de filtros
                var filtrosAplicados = new List<string>();

                if (!string.IsNullOrEmpty(filtros.FechaInicio) && !string.IsNullOrEmpty(filtros.FechaFin))
                {
                    DateTime fechaIni = DateTime.Parse(filtros.FechaInicio);
                    DateTime fechaFin = DateTime.Parse(filtros.FechaFin);
                    filtrosAplicados.Add($"Período: {FormatearFecha(fechaIni)} al {FormatearFecha(fechaFin)}");
                }
                else if (!string.IsNullOrEmpty(filtros.FechaInicio))
                {
                    DateTime fechaIni = DateTime.Parse(filtros.FechaInicio);
                    filtrosAplicados.Add($"Desde: {FormatearFecha(fechaIni)}");
                }
                else if (!string.IsNullOrEmpty(filtros.FechaFin))
                {
                    DateTime fechaFin = DateTime.Parse(filtros.FechaFin);
                    filtrosAplicados.Add($"Hasta: {FormatearFecha(fechaFin)}");
                }

                //if (filtros.BodegaId > 0) filtrosAplicados.Add($"Bodega ID: {filtros.BodegaId}");
                //if (filtros.ClienteId > 0) filtrosAplicados.Add($"Cliente ID: {filtros.ClienteId}");
                //if (filtros.PatioId > 0) filtrosAplicados.Add($"Patio ID: {filtros.PatioId}");
                //if (filtros.RackId > 0) filtrosAplicados.Add($"Rack ID: {filtros.RackId}");
                //if (filtros.SeccionId > 0) filtrosAplicados.Add($"Sección ID: {filtros.SeccionId}");

                foreach (var filtro in filtrosAplicados)
                {
                    worksheet.Cells[filaActual, columnaInicio].Value = $"• {filtro}";
                    worksheet.Cells[filaActual, columnaInicio].Style.Font.Size = 10;
                    worksheet.Cells[filaActual, columnaInicio].Style.Font.Name = "Calibri";
                    filaActual++;
                }

                filaActual++; // Espacio antes de la tabla

                // 6. Encabezados de columna con estilo moderno
                for (int i = 0; i < data.Columns.Count; i++)
                {
                    var cell = worksheet.Cells[filaActual, columnaInicio + i];
                    cell.Value = data.Columns[i].ColumnName;
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.Size = 11;
                    cell.Style.Font.Color.SetColor(System.Drawing.Color.White);
                    cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 51, 102)); // Azul oscuro
                    cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    cell.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                    cell.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                    // Padding
                    cell.Style.Font.Name = "Calibri";
                }

                // 7. Datos con formato y procesamiento de iconos HTML
                int filaData = filaActual + 1;
                for (int i = 0; i < data.Rows.Count; i++)
                {
                    for (int j = 0; j < data.Columns.Count; j++)
                    {
                        var cell = worksheet.Cells[filaData + i, columnaInicio + j];
                        var valorOriginal = data.Rows[i][j];
                        string valorStr = valorOriginal?.ToString() ?? "";

                        // Procesar iconos HTML
                        var resultadoProcesado = ProcesarIconosHTML(valorStr);

                        cell.Value = resultadoProcesado.Texto;
                        cell.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                        cell.Style.Font.Size = 10;
                        cell.Style.Font.Name = "Calibri";

                        // Aplicar colores según el tipo de icono
                        if (resultadoProcesado.TieneIcono)
                        {
                            cell.Style.Font.Bold = true;

                            switch (resultadoProcesado.TipoIcono)
                            {
                                case "danger":
                                    cell.Style.Font.Color.SetColor(System.Drawing.Color.Red);
                                    break;
                                case "success":
                                    cell.Style.Font.Color.SetColor(System.Drawing.Color.Green);
                                    break;
                                case "warning":
                                    cell.Style.Font.Color.SetColor(System.Drawing.Color.Orange);
                                    break;
                                case "info":
                                    cell.Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                                    break;
                            }
                        }

                        // Formato especial para números
                        if (EsNumero(valorOriginal))
                        {
                            cell.Style.Numberformat.Format = "#,##0.00";
                            cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                        }
                        // Formato para fechas
                        else if (valorOriginal is DateTime fecha)
                        {
                            cell.Value = fecha;
                            cell.Style.Numberformat.Format = "dd/MM/yyyy HH:mm:ss";
                            cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        }

                        // Alternar colores de filas (zebra striping)
                        if (i % 2 == 1)
                        {
                            cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(240, 248, 255)); // Azul muy claro
                        }
                    }
                }

                // 8. Autoajuste y formato de columnas
                for (int i = 0; i < data.Columns.Count; i++)
                {
                    worksheet.Column(i + 1).AutoFit();
                    // Establecer anchos mínimos y máximos
                    if (worksheet.Column(i + 1).Width < 12)
                        worksheet.Column(i + 1).Width = 12;
                    if (worksheet.Column(i + 1).Width > 50)
                        worksheet.Column(i + 1).Width = 50;
                }

                // 9. Congelar paneles
                worksheet.View.FreezePanes(filaActual + 1, columnaInicio);

                // 10. Pie de página con estadísticas
                int ultimaFila = filaData + data.Rows.Count;
                worksheet.Cells[$"A{ultimaFila + 2}"].Value = $"Total de registros: {data.Rows.Count:N0}";
                worksheet.Cells[$"A{ultimaFila + 2}"].Style.Font.Size = 9;
                worksheet.Cells[$"A{ultimaFila + 2}"].Style.Font.Italic = true;

                worksheet.Cells[$"C{ultimaFila + 2}"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                worksheet.Cells[$"C{ultimaFila + 2}"].Style.Font.Size = 9;
                worksheet.Cells[$"C{ultimaFila + 2}"].Style.Font.Italic = true;
                worksheet.Cells[$"C{ultimaFila + 2}"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;

                // 11. Aplicar bordes a toda la tabla
                var tablaRango = worksheet.Cells[filaActual, columnaInicio, ultimaFila, data.Columns.Count];
                tablaRango.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                tablaRango.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                tablaRango.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                tablaRango.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                byte[] excelBytes = package.GetAsByteArray();
                return Convert.ToBase64String(excelBytes);
            }
        }
        private void AgregarLogoMejorado(ExcelWorksheet worksheet, ExcelPackage package)
        {
            try
            {
                // Buscar el logo en diferentes rutas posibles
                string[] posiblesRutas = {
            System.Web.Hosting.HostingEnvironment.MapPath("~/assets/img/Logo.png"),
            System.Web.Hosting.HostingEnvironment.MapPath("~/assets/img/logo.png"),
            System.Web.Hosting.HostingEnvironment.MapPath("~/Content/assets/img/Logo.png"),
            System.Web.Hosting.HostingEnvironment.MapPath("~/Images/logo.png"),
            System.Web.Hosting.HostingEnvironment.MapPath("~/img/logo.png")
        };

                string logoPath = null;
                foreach (var ruta in posiblesRutas)
                {
                    if (System.IO.File.Exists(ruta))
                    {
                        logoPath = ruta;
                        break;
                    }
                }

                if (logoPath != null && System.IO.File.Exists(logoPath))
                {
                    var logoFile = new FileInfo(logoPath);
                    var picture = worksheet.Drawings.AddPicture("Logo", logoFile);
                    picture.SetPosition(0, 0, 0, 0); // Fila 0, Columna 0
                    picture.SetSize(100, 100); // Tamaño ajustable

                    // Hacer que el logo sea más profesional
                    picture.Border.Width = 0;
                }
                else
                {
                    // Texto alternativo con estilo
                    var cell = worksheet.Cells["A1"];
                    cell.Value = "🏢 MI EMPRESA";
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.Size = 16;
                    cell.Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(0, 51, 102));
                    cell.Style.Font.Name = "Calibri";
                }
            }
            catch (Exception ex)
            {
                // Log del error si es necesario
                System.Diagnostics.Debug.WriteLine($"Error al cargar logo: {ex.Message}");

                // Texto alternativo
                var cell = worksheet.Cells["A1"];
                cell.Value = "📊 REPORTE EMPRESARIAL";
                cell.Style.Font.Bold = true;
                cell.Style.Font.Size = 12;
                cell.Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(0, 51, 102));
            }
        }
        private string FormatearFecha(DateTime fecha)
        {
            string[] meses = { "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
                       "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" };

            return $"{fecha.Day} de {meses[fecha.Month - 1]} de {fecha.Year}";
        }
        private ResultadoProcesadoHTML ProcesarIconosHTML(string texto)
        {
            var resultado = new ResultadoProcesadoHTML
            {
                Texto = texto,
                TieneIcono = false,
                TipoIcono = ""
            };

            if (string.IsNullOrEmpty(texto))
                return resultado;

            // Decodificar HTML entities
            string textoDecodificado = System.Web.HttpUtility.HtmlDecode(texto);

            // Limpiar comillas dobles escapadas
            textoDecodificado = textoDecodificado.Replace("\"\"", "\"");

            // Diccionario de iconos y sus representaciones
            var iconosMap = new Dictionary<string, (string simbolo, string tipo, string color)>
    {
        { "fa-ban", ("🚫", "danger", "Rojo") },
        { "fa-check", ("✅", "success", "Verde") },
        { "fa-check-circle", ("✓", "success", "Verde") },
        { "fa-exclamation", ("⚠️", "warning", "Naranja") },
        { "fa-exclamation-triangle", ("⚠️", "warning", "Naranja") },
        { "fa-biohazard", ("☣️", "danger", "Rojo") },
        { "fa-warning", ("⚠️", "warning", "Naranja") },
        { "fa-times", ("❌", "danger", "Rojo") },
        { "fa-close", ("❌", "danger", "Rojo") }
    };

            string textoProcesado = textoDecodificado;
            bool encontroIcono = false;
            string tipoEncontrado = "";

            // Buscar patrones de iconos
            foreach (var icono in iconosMap)
            {
                // Patrón para encontrar el icono en el HTML
                string patron = $@"<i[^>]*class=""[^""]*{icono.Key}[^""]*""[^>]*>\s*</i>";

                if (System.Text.RegularExpressions.Regex.IsMatch(textoProcesado, patron, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                {
                    textoProcesado = System.Text.RegularExpressions.Regex.Replace(
                        textoProcesado,
                        patron,
                        icono.Value.simbolo,
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase
                    );
                    encontroIcono = true;
                    tipoEncontrado = icono.Value.tipo;
                }

                // También buscar en spans
                string patronSpan = $@"<span[^>]*class=""[^""]*{icono.Key}[^""]*""[^>]*>\s*</span>";
                if (System.Text.RegularExpressions.Regex.IsMatch(textoProcesado, patronSpan, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                {
                    textoProcesado = System.Text.RegularExpressions.Regex.Replace(
                        textoProcesado,
                        patronSpan,
                        icono.Value.simbolo,
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase
                    );
                    encontroIcono = true;
                    tipoEncontrado = icono.Value.tipo;
                }
            }

            // Si hay texto como "text-danger" sin icono específico
            if (!encontroIcono && textoProcesado.Contains("text-danger"))
            {
                textoProcesado = textoProcesado.Replace("text-danger", "🔴");
                encontroIcono = true;
                tipoEncontrado = "danger";
            }
            else if (!encontroIcono && textoProcesado.Contains("text-success"))
            {
                textoProcesado = textoProcesado.Replace("text-success", "✅");
                encontroIcono = true;
                tipoEncontrado = "success";
            }
            else if (!encontroIcono && textoProcesado.Contains("text-warning"))
            {
                textoProcesado = textoProcesado.Replace("text-warning", "⚠️");
                encontroIcono = true;
                tipoEncontrado = "warning";
            }

            // Limpiar cualquier HTML residual
            textoProcesado = System.Text.RegularExpressions.Regex.Replace(textoProcesado, @"<[^>]*>", "");
            textoProcesado = System.Text.RegularExpressions.Regex.Replace(textoProcesado, @"\s+", " ").Trim();

            // Si después de limpiar está vacío pero tenía icono, poner el símbolo
            if (string.IsNullOrWhiteSpace(textoProcesado) && encontroIcono)
            {
                foreach (var icono in iconosMap)
                {
                    if (icono.Value.tipo == tipoEncontrado)
                    {
                        textoProcesado = icono.Value.simbolo;
                        break;
                    }
                }
            }

            resultado.Texto = string.IsNullOrWhiteSpace(textoProcesado) ? "" : textoProcesado;
            resultado.TieneIcono = encontroIcono;
            resultado.TipoIcono = tipoEncontrado;

            return resultado;
        }

        private bool EsNumero(object valor)
        {
            if (valor == null || valor == DBNull.Value)
                return false;

            return valor is int || valor is long || valor is decimal ||
                   valor is double || valor is float || valor is short;
        }
    }
}