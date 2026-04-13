
$(document).ready(function () {
    $('#pagename').html('Direct Entry Monitor');
    ComboSelectAvanceV4("txtCarrier", "Select a carrier", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Transfer', 'traclave', 'tranombre', '', '', '');
    ComboSelectAvanceV4("txtConsigna", "Select a conssinge", '-1',
        '../services/Jensa.asmx/CargarCatalogo', 'ConsignatariosBodega',
        'Id', 'Nombre', '', '', '');
    ComboSelectAvanceV4("ddlclientes", "Select a customer", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cliente', 'Id', 'nom', 'Activo', '1', '');
    IniciaFechas();
    //CargarListado();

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
            'className': 'details-control text-center',
            'orderable': false,
            'data': null,
        },
        {
            "targets": [1, 2,18],
            "visible": false,
        },
        {
            "targets": [16],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (row.InventarioS == 0 && !row.Closed) {
                    return "<button type='button' class='btn btn-outline-warning' onclick='AbrirInfoSalida(" + JSON.stringify(row) + ");'><span class='text-warning' ><i class='fas fa-clipboard-list' style='font-size: 18px'></i></span></button>";
                } else {
                    return '';
                }
            }
        },
        {
            "targets": [17],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (data) {
                    return "<span class='fas fa-check text-success'></span>";

                } else {
                    return "<span class='fas fa-ban text-danger'></span>";
                }
            }
        },
    ];

    var params = [];
    params.push({
        StrFechaInicio: $('#txtFechaInicial').val(),
        StrFechaFinal: $('#txtFechaFinal').val(),
        ClienteID: $("#ddlclientes").val() == null ? '-1' : $("#ddlclientes").val(),
        TipoOpcion: 1,
        StrReferencia: ""
    });

    var data = { datos: JSON.stringify(params) };
    CargarTablaGenericaV4Fx(JSON.stringify(data), 'tblmonen',
        '../services/Jensa.asmx/MonitorEntrysDirects', ConfigTblColumns, false, true, false, 'encabezadomonen');


}
function AbrirInfoSalida(row) {


    Swal.fire({
        title: "Confirm generate direct load" ,
        text: 'Are you sure?',
        icon: 'question',
        showDenyButton: false,
        confirmButtonText: 'Yes sure',
        denyButtonText: 'No, Cancel',
        input: "password",
        inputLabel: "Please enter a autorization password",
        showCancelButton: true,
        inputValidator: (value) => {
            if (!value) {
                return "You need to write something!";
            }
        }
    }).then((result) => {
        console.log(result)
        if (result.isConfirmed) {
            var data = { ClaveValida: result.value };

            consumirAjax("POST", "../services/Jensa.asmx/ValidarUserDirect", JSON.stringify(data), (result) => {
                var respuesta = JSON.parse(result);
                if (respuesta.length > 0) {
                    if (respuesta[0].Exito == "1") {
                        $("#txtentry").val(row.Entry);
                        $("#ModalCierrePick").modal('show');
                    } else {
                        MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
                    }

                }
            });
        }
    })
}

function GenerarPick() {
    $("#btncierra1").prop("disabled", true);
    $("#btnGuardar").prop("disabled", true);
    $("#btncierra2").prop("disabled", true);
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
        Detalle: GetDataDetalle(),
        Directa: true,
        Edirecta:true
    };

    if (Salida.Detalle.length == 0) {
        MensajeToast("ERROR", 'Pickin/OC can not be empty, please add a bundle', 'error');
        return;
    }
    var data = { datos: JSON.stringify(Salida) };

    consumirAjax("POST", "../services/Jensa.asmx/SaveSalida", JSON.stringify(data), (result) => {
        var respuesta = JSON.parse(result);
        if (respuesta.length > 0) {
            if (respuesta[0].Exito == "1") {
                CargarListado();
                Seleccionados = [];
                $("#ModalCierrePick").modal('hide');
                $("#btncierra1").prop("disabled", false);
                $("#btnGuardar").prop("disabled", false);
                $("#btncierra2").prop("disabled", false);
                directOC = false;

                MensajeToast("Success", respuesta[0].Descripcion, 'success');
            } else {
                MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
            }

        }
    });
}

function GetDataDetalle() {
    var ArrayMercancia = [];
    var params = [];
    params.push({
        StrFechaInicio: '',
        StrFechaFinal: '',
        ClienteID: '-1',
        TipoOpcion: 2,
        StrReferencia: $("#txtentry").val()
    });

    var dataj = { datos: JSON.stringify(params) };
    var htmlr = '<div class="table-responsive w-100">';
    DataIncs = AjaxCallSinMSJ('POST', '../services/Jensa.asmx/MonitorEntrys',
        JSON.stringify(dataj), false);
    if (DataIncs) {
        if (DataIncs.length > 0) {
          
            $.each(DataIncs, function (i, item) {
                ArrayMercancia.push({
                    ID: 0,
                    ID_INV: item.id || '',
                    UserAdd: datosSesion.ID,
                    Bodega: 1,
                    no_controle: item.no_controlE || '',
                    Packlist: item.Packlist || '',
                    no_parte: item.no_parte || '',
                    descripcion: item.descripcion || '',
                    Serie: item.Serial || '',
                    Cantidad_Salida: 1,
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
                    DirectaOC: 1,
                    ConsecutivoOC:  0
                });
            });

            htmlr += '</tbody></table>';
        }
    }
    return ArrayMercancia;
}
function LimpiarModal() {
   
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


function formathtml(data) {
    if (data !== undefined) {
        var params = [];
        params.push({
            StrFechaInicio: '',
            StrFechaFinal: '',
            ClienteID: '-1',
            TipoOpcion: 2,
            StrReferencia: data.Entry
        });

        var dataj = { datos: JSON.stringify(params) };
        var htmlr = '<div class="table-responsive w-100">';
        DataIncs = AjaxCallSinMSJ('POST', '../services/Jensa.asmx/MonitorEntrys',
            JSON.stringify(dataj), false);
        if (DataIncs) {
            if (DataIncs.length > 0) {
                htmlr += '<table id = "tblinfo' + data.Id + '"class="table w-100 cell-border  table-reflow table-condensed" >' +
                    '<thead id="encabezadoreporte' + data.Id + '">' +
                    '<tr>' +
                    '<th>Packlist</th>' +
                    '<th>Part No</th>' +
                    '<th>Serie</th>' +
                    '<th>Qty</th>' +
                    '<th>Unit</th>' +
                    '<th>Qty x Bundle</th>' +
                    '<th>Unit x Bundle</th>' +
                    '<th>Weight</th>' +
                    '<th>Description</th>' +
                    '<th>Section</th>' +
                    '<th>Rack</th>' +
                    '</tr>' +
                    '</thead>' +
                    '<tbody id="bodyinfo' + data.ID + '">';
                $.each(DataIncs, function (i, item) {
                    htmlr += "<tr>" +
                        '<td>' + item.Packlist + '</td>' +
                        '<td>' + item.no_parte + '</td>' +
                        '<td>' + item.Serial + '</td>' +
                        '<td>' + item.cantidad + '</td>' +
                        '<td>' + item.u1 + '</td>' +
                        '<td>' + item.cantidad_bulto + '</td>' +
                        '<td>' + item.u2 + '</td>' +
                        '<td>' + item.peso + '</td>' +
                        '<td>' + item.descripcion + '</td>' +
                        '<td>' + item.Seccion + '</td>' +
                        '<td>' + item.Rack + '</td>' +
                        "</tr>";
                });

                htmlr += '</tbody></table>';
            }
        }
        htmlr += ' </div>';
        return htmlr;
    }
    else {
        return "";
    }
}