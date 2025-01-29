$(document).ready(function () {
    $('#pagename').html('Reportes');
    IniciaFechas();
    ComboSelectAvanceV4('txtreporte', "Select", '-1', '../services/WsDelMar.asmx/CargarCatalogo', 'Treporte', 'Id', 'Nombre', '', '', '','Grupo');
});
function IniciaFechas() {
    var FD = new Date();
    var FechaActual = FD.getFullYear() + '-' + addzerohormin((FD.getMonth() + 1)) + '-' + addzerohormin(FD.getDate());
    $('#txtFechaInicial').val(FechaActual);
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
    $('#txtFechaFinal').val(FechaActual);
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
        CargarReporte();
    });
}
function CargarReporte() {
    var Treporte = $("#txtreporte").val();
    var ConfiReporte = []
    var Params = "";
    console.log(Treporte);
    switch (parseInt(Treporte)) {
        case 1:
            Params = "'" + $('#txtFechaInicial').val() + " 00:00:00' " + "," + "'" + $('#txtFechaFinal').val() + " 23:59:59' ";
            ConfiReporte = [
                {
                    "targets": [8],
                    'className': 'text-center',
                    render: function (data, type, row, meta) {
                        if (data) {
                            return "<label class='text-success'><span class='fas fa-check-circle'></span></label>";
                        } else {
                            return "<label class='text-danger'><span class='fas fa-ban'></span></label>";
                        }
                    }
                },
                {
                    "targets": [11],
                    'className': 'text-center',
                    render: function (data, type, row, meta) {
                        if (data) {
                            return "<label class='text-warning'><span class='fas fa-radiation'></span></label>";
                        } else {
                            return "<label class='text-primary'><span class='far fa-thumbs-up'></span></label>";
                        }
                    }
                }
            ]
            break;
        default:
    }
    var data = { Tipo: Treporte, Params: Params };
    CargarTablaGenericaV4(JSON.stringify(data), 'tblinfo',
        '../services/WsDelMar.asmx/Reportes',
        ConfiReporte,
        true,
        true);
}