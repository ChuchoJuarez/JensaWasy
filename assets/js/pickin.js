var Seleccionados = [];
var directOC = false;
$(document).ready(function () {
    $('#pagename').html('Pick list/load plan Generator');
    ComboSelectAvanceV4("ddlclientes", "Select a customer", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cliente', 'Id', 'nom', 'Activo', '1', '');
    ComboSelectAvanceV4("txtCarrier", "Select a carrier", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Transfer', 'traclave', 'tranombre', '', '', '');
    ComboSelectAvanceV4("txtConsigna", "Select a conssinge", '-1',
        '../services/Jensa.asmx/CargarCatalogo', 'ConsignatariosBodega',
        'Id', 'Nombre', '', '', '');
    IniciaFechas();
    CargarListado();

});
function IniciaFechas() {
    $("#btnBuscar").click(function () {
        let cliente = $("#ddlclientes").val() == null ? '' : $("#ddlclientes").val();
        if (cliente == '') {
            MensajeToast("Atention", "Please select a customer", "error");
        } else {
            CargarListado();
            Seleccionados = [];
        }

    });
    $("#btnGenpcik").click(function () {
        if (datatableVariable == undefined) {
            MensajeToast("Atention", "Please load a inventory", "error");
            return;
        }
        if (Seleccionados.length == 0) {
            MensajeToast("Atention", "Please select at least one row", "error");
            return;
        }
        LimpiarModal();
        for (var i = 0; i < Seleccionados.length; i++) {
            $("#tbodymercancia").append(
                "<tr>" +
                "<td>" + Seleccionados[i].Id_inv + "</td>" +
                "<td>" + Seleccionados[i].Entry + "</td>" +
                "<td>" + Seleccionados[i]['Packlist'] + "</td>" +
                "<td>" + Seleccionados[i]['Part no'] + "</td>" +
                "<td>" + Seleccionados[i]['Description'] + "</td>" +
                "<td>" + Seleccionados[i]['Serial'] + "</td>" +
                "<td><input type='number' data-inicial='" + Seleccionados[i]['Quantity Available'] + "' class='form-control text-primary font-weight-bolder' value='" + Seleccionados[i]['Quantity Available'] + "'/></td>" +
                "<td>" + Seleccionados[i]['Unit'] + "</td>" +
                "</tr>"
            );
        }
        $("#ModalCierrePick").modal('show');
        directOC = false;
    });
    $("#btnGenpcik2").click(function () {
        if (datatableVariable == undefined) {
            MensajeToast("Atention", "Please load a inventory", "error");
            return;
        }
        if (Seleccionados.length == 0) {
            MensajeToast("Atention", "Please select at least one row", "error");
            return;
        }
        LimpiarModal();
        for (var i = 0; i < Seleccionados.length; i++) {
            for (var j = 1; j <= parseInt(Seleccionados[i]['Quantity Available']); j++) {
                $("#tbodymercancia").append(
                    "<tr>" +
                    "<td>" + Seleccionados[i].Id_inv + "</td>" +
                    "<td>" + Seleccionados[i].Entry + "</td>" +
                    "<td>" + Seleccionados[i]['Packlist'] + "</td>" +
                    "<td>" + Seleccionados[i]['Part no'] + "</td>" +
                    "<td>" + Seleccionados[i]['Description'] + "</td>" +
                    "<td>" + Seleccionados[i]['Serial'] + "</td>" +
                    "<td>" + j + "/" + Seleccionados[i]['Quantity Available'] + "</td>" +
                    "<td>" + Seleccionados[i]['Unit'] + "</td>" +
                    "</tr>"
                );
            }
        }
        $("#ModalCierrePick").modal('show');
        directOC = true;
    });

}
function LimpiarModal() {
    $("#tbodymercancia").html("");
    $("#txtConsigna").val(-1).trigger('change');
    $("#txtCarrier").val(-1).trigger('change');
    $("#txtReferenciaS").val('');
    $("#txtPO").val('');
    $("#txtOrderNumber").val('');
    $("#txtTrailer").val('');
    $("#txtPlates").val('');
    $("#txtDriver").val('');
    $("#txtSeals").val('');
    $("#selecttype").val(1).trigger('change');
    $("#txtSpecialInstructions").val('');
    $('#chkNoti').prop('checked', false);
    $('#chkDirect').prop('checked', false);

}
function GenerarPick() {
    let consigna = $("#txtConsigna").val() == null ? "-1" : $("#txtConsigna").val();
    let carrier = $("#txtCarrier").val() == null ? "-1" : $("#txtCarrier").val();
    if (consigna == '-1') {
        MensajeToast("Atention", "Please select a consignee", "error");
        return;
    }
    if (carrier == '-1') {
        MensajeToast("Atention", "Please select a carrier", "error");
        return;
    }

    let Salida = {
        ID: 0,
        no_control: '',
        bodega: 1,
        cliente: $("#ddlclientes").val() == null ? '' : $("#ddlclientes").val(),
        linea: carrier,
        caja: $("#txtTrailer").val(),
        placas: $("#txtPlates").val(),
        sellos: $("#txtSeals").val(),
        USER_ADD: datosSesion.ID,
        trackingBOL: '',
        gps: '',
        especial_instructions: $("#txtSpecialInstructions").val(),
        shipto: $("#txtConsigna option:selected").text(),
        packing: '',
        Consignatario: consigna,
        TipoF: $("#selecttype").val(),
        Directo: 0,
        Cantidad_Salida_Tarimas: 0,
        Notificado: $("#chkNoti").is(':checked'),
        PO: $("#txtPO").val(),
        ORDERNUMBER: $("#txtOrderNumber").val(),
        DRIVER: $("#txtDriver").val(),
        CAPTURA_FINALIZADA: 0,
        REFERENCIAS: $("#txtReferenciaS").val(),
        Detalle: GetDataMercancia(),
        Directa: $("#chkDirect").is(':checked')
    };

     console.log(Salida);
    /*var data = { datos: JSON.stringify(Salida) };

    consumirAjax("POST", "../services/Jensa.asmx/SaveSalida", JSON.stringify(data), (result) => {
        var respuesta = JSON.parse(result);
        if (respuesta.length > 0) {
            if (respuesta[0].Exito == "1") {
                CargarListado();
                Seleccionados = [];
                $("#ModalCierrePick").modal('hide');
                directOC = false;
                MensajeToast("Success", respuesta[0].Descripcion, 'success');
            } else {
                MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
            }

        }
    });*/
}
function GetDataMercancia() {
    var ArrayMercancia = [];
    var table = $('#tblMerchandise').DataTable();
    var error = false;

    table.rows().every(function (rowIdx) {

        var data = this.data();
        var rowNode = this.node();

        // Obtener valores
        var cantidadSalida =1;
        var maxDisponible = 1; // Valor inicial
        if (!directOC) {
            var input = $(rowNode).find('td:eq(6) input'); // Input de cantidad
             cantidadSalida = parseFloat(input.val()) || 0;
             maxDisponible = parseFloat(input.attr('data-inicial')) || 0; // Valor inicial
        }

        // Validación
        if (cantidadSalida > maxDisponible && directOC) {
            MensajeToast("ERROR", `The output quantity cannot exceed ${maxDisponible} the available quantity.`, 'error');
            input.focus().css('border', '2px solid red');
            error = true;
            return false; // Detiene la ejecución
        }

        ArrayMercancia.push({
            ID: 0,
            ID_INV: data[0],
            UserAdd: datosSesion.ID,
            Bodega: 1,
            no_controle: data[0],
            Packlist: data[1],
            no_parte: data[2],
            descripcion: data[3],
            Serie: data[4],
            Cantidad_Salida: cantidadSalida,
            unidad: 0,
            Peso: 0,
            Seccion: 1,
            numero_referencia: "",
            cantidad_bulto: 0,
            unidad_bulto: 0,
            LOTE_TARIMA: 0,
            LOTE_CLIENTE: 0,
            LOTE: 0,
            TARIMA: 0,
            PACKLIST: "",
            DirectaOC: directOC,
            ConsecutivoOC: (rowIdx+1)
        });
    });

    if (error) {
        ArrayMercancia = []; // Limpia el array si hay error
        return false;
    }

    return ArrayMercancia;
}

function cargardatoscliente() {
    /* ComboSelectAvanceV4("txtConsigna", "Select a conssinge", '-1',
         '../services/Jensa.asmx/CargarCatalogo', 'ConsignatariosBodega',
         'Id', 'Nombre', 'cliente_id', $("#ddlclientes").val(), '');
         */
}
function CargarListado() {
    ConfigTblColumns = [
        {
            orderable: false,
            className: 'select-checkbox',
            targets: 0
        },
        {
            "targets": [17],
            "visible": false,
        },

        {
            "targets": [14],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (data) {
                    return "<span class='fas fa-biohazard text-warning'></span>";

                } else {
                    return '';
                }
            }
        },
        {
            "targets": [13],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (data) {
                    return "<span class='fas fa-exclamation-triangle text-danger'></span>";

                } else {
                    return '';
                }
            }
        },
        {
            "targets": [3, 2, 12, 13],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                return "<span class='font-weight-bolder'>" + data + "</span>";
            }
        },
        {
            "targets": [10],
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
        Type: 1
    };
    CargarTablaGenericaV4Fx(JSON.stringify(data), 'tblmonen',
        '../services/Jensa.asmx/InventarioPickin', ConfigTblColumns, true, true, false, 'encabezadomonen', 'multi');


}
function SetData(Row) {
    Seleccionados.push(Row);
}
function DelData(Row) {
    const findIndex = Seleccionados.findIndex(a =>
        a.Entry === Row.Entry &&
        a['Part no'] === Row['Part no'] &&
        a['Quantity Available'] === Row['Quantity Available']
    )
    findIndex !== -1 && Seleccionados.splice(findIndex, 1)
}