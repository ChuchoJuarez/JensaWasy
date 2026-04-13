$(document).ready(function () {
    $('#pagename').html('Reports');
    IniciaFechas();
    ComboSelectAvanceV4('txtreporte', "Select  Report", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Cto_Reportes', 'Id', "Nombre+ ' (' +Descripcion+')' ", '', '', '', '');
    ComboSelectAvanceV4("txtPatioId", "Select a Yard", '-1', '../services/Jensa.asmx/CargarCatalogo', 'PATIO', 'Id', 'Nombre', '', '', '');
    ComboSelectAvanceV4("txtClienteId", "Select a Customer", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cliente', 'Id', 'nom', 'Activo', '1', '');
    ComboSelectAvanceV4("txtBodegaId", "Select a Warehouse", '-1', '../services/Jensa.asmx/CargarCatalogo', 'BODEGAS', 'Id', 'Nombre', '', '', '');
    $("#txtBodegaId").val(1).trigger('change');
    solonumeros("txtTop");
});
function IniciaFechas() {
    var FD = new Date();
    var FechaActual = FD.getFullYear() + '-' + addzerohormin((FD.getMonth() + 1)) + '-' + addzerohormin(FD.getDate());
    $('#txtFechaInicio').val(FechaActual);
    $('#btnFechaInicio').on('apply.daterangepicker', function (ev, picker) {
        $('#txtFechaInicio').val(picker.startDate.format('YYYY-MM-DD'));
    });
    $('#btnFechaInicio').daterangepicker({
        singleDatePicker: true,
        startDate: new Date(),
        showDropdowns: true,
        minYear: 2010
    }
    );

    $('#txtFechaFin').val(FechaActual);
    $('#btnFechaFin').on('apply.daterangepicker', function (ev, picker) {
        $('#txtFechaFin').val(picker.startDate.format('YYYY-MM-DD'));
    });
    $('#btnFechaFin').daterangepicker({
        singleDatePicker: true,
        startDate: new Date(),
        showDropdowns: true,
        minYear: 2010
    }
    );

    $("#btnBuscar").click(function () {
        CargarReporte();
    });
    $("#btnexcel").click(function () {
        CargarReporte(true);
    });
}

function CargarRacks() {
    if ($("#txtSeccionId").val() != null) {
        ComboSelectAvanceV4("txtRackId", "Select a rack", '-1', '../services/Jensa.asmx/CargarCatalogo',
            'Racks', 'Id', 'descripcion', 'SeccionID', $("#txtSeccionId").val(), '', '', '');
        $("#txtSeccionCombo").val($("#txtSeccionId").val()).trigger('change');
    }
}
function CargarSecciones() {
    if ($("#txtBodegaId").val() != null) {
        ComboSelectAvanceV4("txtSeccionId", "Select a section", '-1', '../services/Jensa.asmx/CargarCatalogo',
            'SeccionesBodega', 'Id', 'descripcion', 'BodegaId', $("#txtBodegaId").val(), '', '', '');
    }
}
function cargardatareport() {
    if ($("#txtreporte").val() != null) {
        try {
            OcultarFiltros();
            var data = { ReporteID: $("#txtreporte").val() };

            consumirAjax("POST", "../services/Jensa.asmx/DetailReport", JSON.stringify(data), (result) => {
                if (result.status == 500) {
                    MensajeToast("ERROR", result.responseJSON.Message, 'error');
                    return;
                }
                var respuesta = JSON.parse(result);
                if (respuesta[0].Parametros) {
                    var arrayparams = respuesta[0].Parametros.trim().split(',');
                    for (var i = 0; i < arrayparams.length; i++) {
                        $("#div" + arrayparams[i]).css('display', '');
                        //if (arrayparams[i] == 'RackId') {
                        //    $("#divSeccion").css('display', '');
                        //}
                       // $("#txt" + arrayparams[i]).attr('required', 'true');
                    }
                }

            });
        } catch (error) {
            console.log({
                MensajeError: error.message,
                Stack: error.stack
            });
        }
    }
}

function OcultarFiltros() {
    $("#divFechaInicio").css('display', 'none');
    $("#divFechaFin").css('display', 'none');
    $("#divClienteId").css('display', 'none');
    $("#divBodegaId").css('display', 'none');
    $("#divSeccion").css('display', 'none');
    $("#divRackId").css('display', 'none');
    $("#divPatioId").css('display', 'none');
    $("#divTop").css('display', 'none');
    $("#divPagada").css('display', 'none');

}

function GenerarObjtReporte(GenEXcel=false) {
    var ObjReport = {}
    ObjReport.ReporteID = $("#txtreporte").val();
    ObjReport.FechaInicio = $("#txtFechaInicio").val();
    ObjReport.FechaFin = $("#txtFechaFin").val();
    ObjReport.BodegaId = $("#txtBodegaId").val();
    ObjReport.ClienteId = $("#txtClienteId").val();
    ObjReport.PatioId = $("#txtPatioId").val();
    ObjReport.RackId = $("#txtRackId").val();
    ObjReport.Pagada = $("#txtPagada").is(':checked') ? 1 : 0;
    ObjReport.Top = $("#txtTop").val();
    ObjReport.GenerarExcel = GenEXcel;
    return ObjReport;
}

function CargarReporte(excel = false) {

    if ($("#txtreporte").val() == null) {
        MensajeToast("Atention", "Please select a report", "error");
        return;
    }
    //if (!Validacion("divfiltros")) {
    //    return;
    //}


    if (!excel) {
        var ConfiReporte = []

        var data = {
            DataReport: GenerarObjtReporte()
        }

        CargarTablaGenericaV4Fx(JSON.stringify(data), 'tblinfo',
            '../services/Jensa.asmx/GenReport', ConfiReporte, false, true, false, 'encabezadoinfo')
    }
    else {
        var data = {
            DataReport: GenerarObjtReporte(excel)
        }

        consumirAjax("POST", "../services/Jensa.asmx/GenReport", JSON.stringify(data), (result) => {
            if (result.status == 500) {
                MensajeToast("ERROR", result.responseJSON.Message, 'error');
                return;
            }
            var base64String = result;

            // Crear y descargar el archivo
            try {
                // Decodificar el Base64 a bytes
                var binaryString = atob(base64String);
                var bytes = new Uint8Array(binaryString.length);
                for (var i = 0; i < binaryString.length; i++) {
                    bytes[i] = binaryString.charCodeAt(i);
                }

                // Crear blob
                var blob = new Blob([bytes], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });

                // Crear link de descarga
                var link = document.createElement('a');
                var url = URL.createObjectURL(blob);
                link.href = url;

                // Generar nombre del archivo con fecha
                var fecha = new Date();
                var nombreArchivo = 'Reporte_' + fecha.getFullYear() +
                    '-' + (fecha.getMonth() + 1) +
                    '-' + fecha.getDate() +
                    '_' + fecha.getHours() +
                    '-' + fecha.getMinutes() +
                    '.xlsx';
                link.download = nombreArchivo;

                // Simular click y limpiar
                document.body.appendChild(link);
                link.click();
                document.body.removeChild(link);
                URL.revokeObjectURL(url);

                MensajeToast("ÉXITO", "Reporte generado y descargado correctamente", 'success');
            } catch (error) {
                console.error("Error al descargar Excel:", error);
                MensajeToast("ERROR", "Error al generar el archivo Excel", 'error');
            }

        });
    }
}

