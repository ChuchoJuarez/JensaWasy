$(document).ready(function () {
    $('#pagename').html('Inventory');
    ComboSelectAvanceV4("ddlclientes", "Select a customer", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cliente', 'Id', 'nom', 'Activo', '1', '');
    IniciaFechas();
    CargarListado();

});
function IniciaFechas() {
    $("#btnBuscar").click(function () {
        CargarListado();
    });
}
function CargarListado() {
    ConfigTblColumns = [
        {
            "targets": [15],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (data == 'Si') {
                    return "<span class='fas fa-biohazard text-warning'></span>";

                } else {
                    return '';
                }
            }
        },
       {
            "targets": [18, 19, 20, 21, 22, 23],
            "visible": false,
        },
        {
            "targets": [14],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (data =='Si') {
                    return "<span class='fas fa-exclamation-triangle text-danger'></span>";

                } else {
                    return '';
                }
            }
        },
        {
            "targets": [2,3,14,15],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                return "<span class='font-weight-bolder'>"+data+"</span>";
            }
        },
        {
            "targets": [12],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                return "<span class='font-weight-bolder text-success'>" + data + "</span>";
            }
        },
    ];


    var data = {
        Cliente: $("#ddlclientes").val() == null ? '' : $("#ddlclientes").val(),
        Bodega: 1,
        Type:0
    };
    CargarTablaGenericaV4Fx(JSON.stringify(data), 'tblmonen',
        '../services/Jensa.asmx/InventarioPickin', ConfigTblColumns, false, true, false, 'encabezadomonen');


}