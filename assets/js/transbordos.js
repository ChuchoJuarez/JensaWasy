
$(document).ready(function () {
    $('#pagename').html('Transboards Monitor');
    ComboSelectAvanceV4("txtCarrier", "Select a carrier", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Transfer', 'traclave', 'tranombre', '', '', '');
    ComboSelectAvanceV4("txtTrailer", "Select a trailer", '-1', '../services/Jensa.asmx/CargarCajasVacias', '', '', '', '', '', '');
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
            "targets": [1, 2, , 12, 18, 30, 31, 32, 33],
            "visible": false,
        },
        {
            "targets": [16],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (data) {
                    return "<span class='fas fas fa-check-circle text-success'></span>";

                } else {
                    return "<span class='fas fa-ban text-danger'></span>";
                }
            }
        },
        {
            "targets": [17],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (row.Closed && (row.Status == 3 || row.Status == null)) {
                    return "<button type='button' class='btn btn-primary' onclick='AccionTransload(" + JSON.stringify(row) + ",1);'><span><i class='fas fa-play' style='font-size: 12px'></i></span></button>";

                } else {
                    return '';
                }
            }
        },
        {
            "targets": [24],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (row.Status == 1) {
                    return "<button type='button' class='btn btn-success' onclick='AccionTransload(" + JSON.stringify(row) + ",2);'><span><i class='fas fa-check-double' style='font-size: 12px'></i></span></button>";
                } else {
                    return '';
                }
            }
        },
        {
            "targets": [27],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (row.Status == 1) {
                    return "<button type='button' class='btn btn-danger' onclick='AccionTransload(" + JSON.stringify(row) + ",3);'><span><i class='fas fa-times' style='font-size: 12px'></i></span></button>";
                } else {
                    return '';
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
    CargarTablaGenericaV4FxTl(JSON.stringify(data), 'tblmonen',
        '../services/Jensa.asmx/MonitorEntrysTransbordo', ConfigTblColumns, false, true, false, 'encabezadomonen');
}


function AccionTransload(data, accion) {

    var accionlyf = "";
    var Del = 0;
    var Fin = 0;
    var Cancel = 0;
    switch (accion) {
        case 1:
            accionlyf = "Start";
            break;
        case 2:
            accionlyf = "Finish";
            Fin = 1
            break;
        case 3:
            accionlyf = "Cancel";
            Cancel = 1
            break;
    }

    Swal.fire({
        title: "Confirm action",
        html: 'Are you sure to  <b>' + accionlyf + '</b>  the transload?',
        icon: 'question',
        showDenyButton: false,
        confirmButtonText: 'Yes sure',
        denyButtonText: 'No, Cancel',
        showCancelButton: true
    }).then((result) => {
        if (result.isConfirmed) {
            if (accion == 1) {
                $("#EntradaID").val(data.Id);
                $("#TransID").val(data.TransbordoID);
                $("#modalInciarTransbordo").modal('show');
            }
            else {

                Swal.fire({
                    title: "Comments",
                    text: 'Please type a comment ',
                    icon: 'info',
                    showDenyButton: false,
                    confirmButtonText: 'Yes sure',
                    denyButtonText: 'No, Cancel',
                    input: "textarea",
                    inputLabel: "Please type a comment",
                    showCancelButton: true,
                    inputValidator: (value) => {
                        if (!value && accion==3) {
                            return "You need to write something about cancel action!";
                        }
                    }
                }).then((result) => {
                    if (result.isConfirmed) {
                        SaveAccionTransbordo(accion, Del, Fin, Cancel, data.TransbordoID, result.value, data.Id)
                    }
                })
            }

        }
    })

}
function BuscarDataCaja() {
    if ($("#txtTrailer").val() != null) {
        var data = { CajaID: $("#txtTrailer").val() };
        consumirAjax("POST", "../services/Jensa.asmx/CajasVacias", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.length > 0) {
                $("#txtCarrier").val(respuesta[0].Linea).trigger('change');
                $("#txtPlates").val(respuesta[0].PlacasCaja);
                $("#txtDriver").val(respuesta[0].Nombre_Chofer);
            }
        });
    }
}
function SaveAccionTransbordo(accion = 1, Del = 0, Fin = 0, Cancel = 0, IDTrans = 0, Comentarios = "", EntradaID = 0) {
    var ObjtSend = {
        ID: IDTrans,
        EntradaID: EntradaID,
        Caja: "",
        Sellos: "",
        Linea : 0,
        Comentarios: Comentarios,
        Placas: "",
        Especial_instrucciones: "",
        UserID: datosSesion.ID,
        Delete: Del,
        EndTransbordo: Fin,
        CancelTransbordo: Cancel,
    }
    if (accion == 1) {
        var selectElement = $('#txtTrailer');
        ObjtSend.EntradaID = $("#EntradaID").val();
        ObjtSend.Caja = selectElement.select2('data')[0].text;
        ObjtSend.Sellos = $("#txtSeals").val();
        ObjtSend.Linea = $("#txtCarrier").val();
        ObjtSend.Placas = $("#txtPlates").val();
        ObjtSend.Especial_instrucciones = $("#txtSpecialInstructions").val();
    }
    //para la edicion    ID:  $("#TransID").val(),
    var data = { datos: JSON.stringify(ObjtSend) };

    consumirAjax("POST", "../services/Jensa.asmx/Transload", JSON.stringify(data), (result) => {
        var respuesta = JSON.parse(result);
        if (respuesta.length > 0) {
            if (respuesta[0].Exito == "1") {
                CargarListado();
                $("#modalInciarTransbordo").modal('hide');
                MensajeToast("Success", respuesta[0].Descripcion, 'success');
            } else {
                MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
            }

        }
    });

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
        var htmlr = '<div class="table-responsive w-100">';
        htmlr += ' <div class="alert alert-warning w-100 text-start" role="alert">';
        htmlr += '  <h4 class="alert-heading">Especial Instruccions</h4> <hr>';
        htmlr += '  <p class="mb-0">' + data["Special Instructions"]+'</p>';
        htmlr += ' </div>';
        htmlr += ' <div class="alert alert-primary w-100 text-start" role="alert">';
        htmlr += '  <h4 class="alert-heading">Comments</h4> <hr>';
        htmlr += '  <p class="mb-0">' + data["Comments Transload"]+'</p>';
        htmlr += '  </div>';
        htmlr += '  </div>';
        return htmlr;
    }
    else {
        return "";
    }
}