$(document).ready(function () {
    $('#pagename').html('Downloads Monitor');
    IniciaFechas();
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
    ConfigTblColumns = [
        {
            "targets": [0],
            "visible": false,
        },
        {
            "targets": [15,17],
            'className': 'text-center notexport',
        },


    ];

    var params = [];
    params.push({
        StrFechaInicio: $('#txtFechaInicial').val(),
        StrFechaFinal: $('#txtFechaFinal').val(),
        TipoOpcion: 1,
        StrTipo: 0
    });

    var data = { datos: JSON.stringify(params) };
    CargarTablaGenericaV4FxDescargos(JSON.stringify(data), 'tblmonen',
        '../services/Jensa.asmx/MonitorDescargos', ConfigTblColumns, false, true, false, 'encabezadomonen');

}

function Descargos(GatePass_id, Bodega_id, Opcion, GatePass) {

    var Accion = 'Start';
    if (Opcion == 1){
        Accion = 'Complete';
    }
    try {
        Swal.fire({
            title: Accion + 'Download',
            icon: 'question',
            html: '<b>'+datosSesion.Nombre + '</b> are you sure ' + Accion + ' download for the gatepass: ' + GatePass + '?',
            allowOutsideClick: false,
            showCancelButton: true,
            confirmButtonText: `Yes, i sure`,
            showCloseButton: true
        }).then((result) => {

            if (result.isConfirmed) {
                var data = {
                    GatePass_id: GatePass_id,
                    UserId: datosSesion.ID,
                    Tipo: Opcion

                };
                consumirAjax("POST", "../services/Jensa.asmx/Descargos", JSON.stringify(data), (result) => {
                    if (result.status == 500) {
                        MensajeToast("ERROR", result.responseJSON.Message, 'error');
                        return;
                    }
                    var respuesta = JSON.parse(result);
                    if (respuesta.length > 0) {
                        if (respuesta[0].Exito == 1) {
                            MensajeToast("SUCCESS", respuesta[0].Descripcion, 'success');
                            CargarListado();
                        }
                        else {
                            MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
                        }
                    }
                });
            }

        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }


}