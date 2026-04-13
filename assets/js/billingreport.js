$(document).ready(function () {
    $('#pagename').html('Billing Report');
    IniciaFechas();
    ComboSelectAvanceV4("ddlcliente", "Select a customer", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cliente', 'Id', 'nom', 'Activo', '1', '');
    $("#ddlcliente").append(
        "<option value='-1'>All Custumers</option>"
    );
    $("#ddlcliente").val('-1').trigger('change');
    CargarListado();

});
function IniciaFechas() {
    var d = new Date();

    $('#txtFechaInicial').val(d.getFullYear() + '-' + (d.getMonth() + 1) + '-' + d.getDate());
    $('#txtFechaFinal').val(d.getFullYear() + '-' + (d.getMonth() + 1) + '-' + d.getDate());

    $('#btnFechaInicial').on('apply.daterangepicker', function (ev, picker) {
        $('#txtFechaInicial').val(picker.startDate.format('YYYY-MM-DD'));
    });
    $('#btnFechaInicial').daterangepicker({
        singleDatePicker: true,
        startDate: new Date(),
        showDropdowns: true,
        minYear: 2010
    }
    );
    $('#btnFechaFinal').on('apply.daterangepicker', function (ev, picker) {
        $('#txtFechaFinal').val(picker.startDate.format('YYYY-MM-DD'));
    });
    $('#btnFechaFinal').daterangepicker({
        singleDatePicker: true,
        startDate: new Date(),
        showDropdowns: true,
        minYear: 2010
    }
    );
    $("#btnBuscar").click(function () {
        CargarListado();
    });
}

function CargarListado() {
    var ConfigTblColumns = [
        {
            "targets": [0],
            "visible": false,
        },
        {
            "targets": [1],
            "title": 'PRE-INVOICE',
        },
    ];
    var params = {
        StrFechaInicio: $('#txtFechaInicial').val(),
        StrFechaFinal: $('#txtFechaFinal').val(),
        ClienteID: $('#ddlcliente').val(), 
    };

    var data = { datos: JSON.stringify(params) };
    CargarTablaGenericaV4Fx(JSON.stringify(data), 'tblpo',
        '../services/Jensa.asmx/MonitorFacturacion', ConfigTblColumns, false, true, false, 'encabezadopo');
}
function ActionBilling(FacturaID, TypoI, Folio) {
    if (TypoI == 0) {
        try {
            var data = {
                FacturaID: FacturaID,
                TipoUser: datosSesion.Tipo
            };

            consumirAjax("POST", "../services/Jensa.asmx/ImprimeFactura", JSON.stringify(data), (result) => {
                var respuesta = JSON.parse(result);
                if (respuesta.Success == false) {
                } else {
                    $("#framereporte").attr('src', 'data:application/pdf;base64,' + respuesta.Response);
                    $("#ModalReporteador").modal('show');
                }
            });
        } catch (error) {
            console.log({
                MensajeError: error.message,
                Stack: error.stack
            });
        }
    }
    else {
        var TITULOHTML  = "Pay Invoice";
        var TEXTHTML  = "Do you want to mark the invoice " + Folio +" as paid ?";
        if (TypoI == 2) {
             TITULOHTML = "Cancel Invoice";
             TEXTHTML = "Do you want to mark the invoice " + Folio + " as Canceled ?";
        }
        Swal.fire({
            title: TITULOHTML,
            html: TEXTHTML,
            width: 700,
            allowOutsideClick: false,
            showCloseButton: true,
            showCancelButton: true,
            confirmButtonText: 'Acept',
            focusConfirm: false,
        }).then((result) => {
            if (result.isConfirmed) {
                var Factura = {};
                Factura.ID = FacturaID;
                Factura.Folio = "";
                Factura.Total = 0;
                Factura.Fecha_Pago = "";
                Factura.Pagada = TypoI == 1 ? 1 : 0;
                Factura.Cancelada = TypoI == 2 ? 1: 0;
                Factura.Fecha_Cancela = 0;
                Factura.MotivoCancelada = 0;
                Factura.User_add = datosSesion.ID;
                Factura.Del = 0;
                Factura.Cliente = 0;
                Factura.Select = 0;
                Factura.Detalle = [];
                var data = { datos: JSON.stringify(Factura) };
                consumirAjax("POST", "../services/Jensa.asmx/ModsFactura", JSON.stringify(data), (result) => {
                    if (result.status == 500) {
                        MensajeToast("ERROR", result.responseJSON.Message, 'error');
                        return;
                    }
                    var respuesta = JSON.parse(result);
                    if (respuesta.Success == false) {
                    } else {
                        CargarListado();
                    }

                });
            }
        });
    }
}


