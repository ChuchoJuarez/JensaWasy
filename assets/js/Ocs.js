var detalle = [];
var fileName = 'Departures';
var varBodega;
var varClienteID;

var configuracion = [
    {
        "targets": [9, 10, 11, 12, 14, 15, 16],
        "visible": false,
        //'className': 'notexport',
    },
    {
        "targets": [5],
        "visible": true,
        'className': 'text-center notexport',
        render: function (data, type, row, meta) {

            return "<button type='button' class='btn btn-outline-secondary' onclick='trailerlabel(" + JSON.stringify(row) + ");'><span class='text-secondary' ><i class='fas fa-tag' style='font-size: 18px'></i></span></button>";
        }
    },
    {
        "targets": [7, 8, 9, 13, 14, 17,18],
        'className': 'text-center',
        "orderable": false,
    },
    {
        "targets": [0],
        'className': 'details-control text-center',
        'orderable': false,
        'data': null,
    },
    {
        "targets": [14],
        "visible": true,
        'className': 'text-center notexport',
        render: function (data, type, row, meta) {
            if (row.Activa == 0) {
                return " <button type='button' class='btn btn-outline-danger' onclick='FechaReal(" + JSON.stringify(row) + ");'> <span class='text-dark' ><i class='	fas fa-calendar-check text-warning' style='font-size: 18px'></i></span></button>";
            } else {
                return "";
            }
        }
    },
];
$(document).ready(() => {

    $('#pagename').html("<b/>Load Order Monitor<b>");
    $("#divTools").css('display', 'none');
    ComboSelectAvanceV4("txtcliente", "Select a customer", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cliente', 'Id', 'nom', 'Activo', '1', '');
    //$('#DepartureUploadDocumentmodal').load('DepartureUploadDocuments.html');
    $('#dvNuevo').hide();
    CrearTabla($('#txtFechaInicial').val(), $('#txtFechaFinal').val(), fileName, configuracion);
    //$("#panelmodal").load('Cargos.html');
    $("#panelReporteador").load('Visor2.html');


    $('#btnFechasalidam').on('apply.daterangepicker', function (ev, picker) {
        $('#txtFechaSalidam').val(picker.startDate.format('YYYY-MM-DD'));
    });
    $('#btnFechasalidam').daterangepicker({
        singleDatePicker: true,
        startDate: new Date(),
        showDropdowns: true,
        minYear: 2010
    }
    );
    $('#btnHoraSalida').on('apply.daterangepicker', function (ev, picker) {
        $('#txtHoraSalida').val(picker.startDate.format('HH:mm'));
    });
    $('#btnHoraSalida').daterangepicker({
        timePicker: true,
        singleDatePicker: true,
        startDate: new Date(),
        locale: {
            format: 'HH:mm'
        }
    }, function (start, end, label) { //callback
        start_time = start.format('HH:mm');
        end_time = end.format('HH:mm');
        //console.log(start_time, end_time);
    }).on('show.daterangepicker', function (ev, picker) {
        picker.container.find(".calendar-table").hide(); //Hide calendar
    });



});


var dashboard;

var datosSesion = JSON.parse(localStorage.session);

var d = new Date();

$('#txtFechaInicial').val(d.getFullYear() + '-' + (d.getMonth() + 1) + '-' + d.getDate());
$('#txtFechaFinal').val(d.getFullYear() + '-' + (d.getMonth() + 1) + '-' + d.getDate());


$('#spanUsuario').text(datosSesion.Nombre);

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

$('#btnBuscar').on('click', function () {
    var dteFechaInicial = new Date($('#txtFechaInicial').val());
    var dteFechaFinal = new Date($('#txtFechaFinal').val());

    if (dteFechaInicial > dteFechaFinal) {
        swal.fire({
            title: $('#mainPage').prop('lang') === "en" ? "Warning" : 'Alerta',
            text: $('#mainPage').prop('lang') === "en" ? "Final Date must be greater than Start Date" : "La Fecha Inicial no puede ser mayor que la Fecha Final",
            icon: "warning",
            showConfirmButton: false,
            timer: 1000,
        });
        return;
    }

    CrearTabla($('#txtFechaInicial').val(), $('#txtFechaFinal').val(), fileName, configuracion);
});

function getHorasMinutos() {
    var d = new Date();
    var h = addZero(d.getHours());
    var m = addZero(d.getMinutes());
    var s = addZero(d.getSeconds());
    return h + ":" + m + ":" + s;
}
function imprimeBL(Control, BodegaID) {
    var params = {};
    params.control = Control;
    params.bodegaId = BodegaID;

    try {
        var data = { datos: JSON.stringify(params) };

        consumirAjax("POST", "../services/Jensa.asmx/GenerarReporteBL", JSON.stringify(data), (result) => {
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
};

function imprimePackList(registro) {
    var params = {};
    params.control = registro['No Control'];
    params.BodegaID = registro.BodegaID;

    try {
        var data = { datos: JSON.stringify(params) };

        consumirAjax("POST", "../services/Jensa.asmx/GenerarReportePACKING", JSON.stringify(data), (result) => {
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
};
function imprimeRelSalida(registro) {
    var params = {};
    params.control = registro['No Control'];
    params.bodegaId = registro.BodegaID;

    try {
        var data = { datos: JSON.stringify(params) };

        consumirAjax("POST", "../services/Jensa.asmx/GenerarReporteRELSALIDA", JSON.stringify(data), (result) => {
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
};
function addZero(i) {
    if (i < 10) {
        i = "0" + i;
    }
    return i;
}
function CrearTabla(StrFechaInicio, StrFechaFinal, StrFileName, StrConfiguracion) {
    let cliente = $("#txtcliente").val() == null ? '-1' : $("#txtcliente").val();
    var params = [];
    params.push({
        StrFechaInicio: StrFechaInicio,
        StrFechaFinal: StrFechaFinal,
        ClienteID: cliente,
        StrBodega: 1
    });

    var data = { datos: JSON.stringify(params) };
    let NombreArchivo = StrFileName;

    let buttons = [
        {
            extend: 'excelHtml5',
            text: '<span class="fa fa-file-excel"></span> Export to Excel',
            title: "",
            filename: NombreArchivo,
            className: "excel",
            exportOptions: {
                columns: ':not(.notexport)'
            }
        }];


    CargarTablaGenericaV4FxOC(JSON.stringify(data), 'tblDeparturesMonitor',
        '../modules/../services/Jensa.asmx/ObtieneDatosDepartureMonitor',
        StrConfiguracion, false, buttons, true)

}

function openDepartureDocumentModal(OrdenDeCargaId) {


    DataOC = AjaxCallSinMSJ('POST', '../modules/../services/Jensa.asmx/ObtieneFolioOC',
        "{'OcId':'" + OrdenDeCargaId + "'}", false);


    $('#txtNumeroDeOrden').val(DataOC[0]["Folio"]);


    getDatosDocumento();
    $('#depatureUploadDocumentsModal').modal('show');

}

function getDatosDocumento() {
    try {
        var results = [];
        results.push({ StrID: 1, StrDescripcion: 'Damages' }, { StrID: 2, StrDescripcion: 'Packing List' }, { StrID: 3, StrDescripcion: 'Load Photos' });

        if (results) {
            if (results.length > 0) {
                $('#ddlDocumento').children().remove();
                $('#ddlDocumento').append('<option value="">-- Select --</option>');

                $.map(results, (item, key) => {
                    $('#ddlDocumento').append($('<option>').val(item.StrID).text(item.StrDescripcion));
                    $('#ddlDocumento').select2();
                });
            }
        }
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
};

function FechaReal(registro) {
    $("#ttoc").html(registro["Folio"]);
    $("#txtocidm").val(registro["ID"]);
    $("#txtbodegaim").val(registro["BodegaID"]);
    $("#modalsetrealtime").modal('show');
}
function SetRealTime() {
    var dataSoc = {
        OCID: $("#txtocidm").val(),
        BodegaID: $("#txtbodegaim").val(),
        FechaSalida: $("#txtFechaSalidam").val(),
        HoraSalida: $("#txtHoraSalida").val()
    };
    DataResultsshipSetoc = AjaxCallSinMSJ('POST', '../modules/../services/Jensa.asmx/ActualizaRealtimeOC',
        JSON.stringify(dataSoc), false);
    if (DataResultsshipSetoc) {
        if (DataResultsshipSetoc[0].Exito == "1") {
            $("#modalsetrealtime").modal('hide');
            MensajeToast("Atention", DataResultsshipSetoc[0].Descripcion, 'success');
        }
        else {
            MensajeToast("Atention", DataResultsshipSetoc[0].Descripcion, 'error');
        }
    }
}
function formathtml(data) {

    if (data !== undefined) {

        var htmlr = '<div class="table-responsive">';
        DataIncs = AjaxCallSinMSJ('POST', '../modules/../services/Jensa.asmx/ObtieneDatosDepartureMonitorNested',
            "{'OCID':'" + data.ID + "'}", false);
        if (DataIncs) {
            if (DataIncs.length > 0) {
                htmlr += '<table id = "tblinfo' + data.ID + '"class="table  modern-table cell-border  table-condensed  table-striped table-bordered fs-6 w-100" >' +
                    '<thead id="encabezadoreporte' + data.ID + '">' +
                    '<tr>' +
                    '<th><span class="fas fa-eye"><span></th>' +
                    '<th>Control</th>' +
                    '<th>Date</th>' +
                    '<th>Consignee</th>' +
                    '<th>Destination</th>';

                htmlr +=
                    '<th>Print Packing List</th>';


                htmlr +=
                    '<th>Print BL</th>' +
                    '<th></th>' +
                    '<th>Charges</th>' +
                    '<th>All Labels</th>' +
                    '<th>PO</th>' +
                    '</tr>' +
                    '</thead>' +
                    '<tbody id="bodyinfo' + data.ID + '">';
                $.each(DataIncs, function (i, item) {
                    htmlr += "<tr>" +
                        '<td></td>' +
                        '<td>' + item.Control + '</td>' +
                        '<td>' + item.Date + '</td>' +
                        '<td>' + item.Consignee + '</td>' +
                        '<td>' + item.Destination + '</td>' +
                        '<td> <span class="text-dark" onclick="ImprimirReportePcList(\'' + item.Control + '\',' + data.BodegaID + ');"><i class="fas fa-clipboard-list text-warning" style="font-size: 18px"></i></span></td>';
                    htmlr += '<td> <span class="text-dark" onclick="imprimeBL(\'' + item.Control + '\',' + data.BodegaID + ');"><i class="fas fa-print text-secondary" style="font-size: 18px"></i></span></td>';

                    htmlr += '<td>' + item.IDS + '</td>' +
                        '<td> <span class="text-dark" onclick="CargarModalCargos(\'' + item.Control + '\',' + data.BodegaID + '\,`' + item.ReferenciaS + '`\,' + item.Cliente + ');"><i class="fas fa-donate text-success" style="font-size: 18px"></i></span></td>' +
                        '<td> <span class="text-danger" onclick="ImprimeEtiquetas(' + null + ',\'' + item.Control + '\',' + data.BodegaID + ');"><i class="fas fa-print" style="font-size: 18px"></i></span></td>' +
                        '<td>' + item.PO + '</td>' +
                        "</tr>";
                    //console.log(htmlr);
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

function DataMercancia(data) {
    //console.log(data);
    if (data !== undefined) {
        var htmlr = '<div class="table-responsive">';
        dataRc = AjaxCallSinMSJ('POST', '../modules/../services/Jensa.asmx/ObtieneDatosDepartureMonitorNestedPallet',
            "{'OC':'" + data[1] + "'}", false);

        if (dataRc) {
            if (dataRc.length > 0) {
                htmlr += '<table id = "tblPart' + data[1].replace('/', '') + '"class="table  modern-table cell-border table-reflow table-condensed w-100" >' +
                    '<thead id="encabezadoreporte' + data[1].replace('/', '') + '">' +
                    '<tr>' +
                    '<th style="width:0.1%"></th>' +
                    '<th>Pallet</th>' +
                    '<th>Date</th>' +
                    '<th>Detail</th>' +
                    '<th>Print label</th>' +
                    '</tr>' +
                    '</thead>' +
                    '<tbody id="bodypart' + data[1].replace('/', '') + '">';
                $.each(dataRc, function (i, item) {
                    htmlr += "<tr>" +
                        '<td style="width:0.1%"></td>' +
                        '<td><b>' + item.no_pallet + '</b></td>' +
                        '<td>' + item.Pallet_Date + '</td>' +
                        '<td><span class="text-dark" onclick="InfoPallet(\'' + item.no_pallet + '\',\'' + data[1] + '\' );"><i class="far fa-list-alt text-success" style="font-size: 18px"></i></span></td>' +
                        '<td><span class="text-dark" onclick="ImprimeEtiquetas(\'' + item.no_pallet + '\',\'' + data[1] + '\',' + item.bodega + ');"><i class="fas fa-file text-secondary" style="font-size: 18px"></i></span></td>' +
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

function PrintControlLabel(OC_ID) {
    try {
        var data = { OC_ID: OC_ID };

        consumirAjax("POST", "../services/Jensa.asmx/GenerarEtiquetaControl", JSON.stringify(data), (result) => {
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

function InfoDetalleEntradaHelperFunction() {

    let htmlr;

    htmlr = '<div class="table-responsive">';
    htmlr += '<table class="table  modern-table cell-border table-reflow table-condensed w-100" >' +
        '<thead>' +
        '<tr>' +
        '<th>Part #</th>' +
        '<th>Descrption</th>' +
        '<th>Weigth</th>' +
        '<th>Unit</th>' +
        '<th>Qty</th>' +
        '</tr>' +
        '</thead>' +
        '<tbody>';

    return htmlr;

}

function InfoDetalleEntradaHelperFunctionLoop(dataPart) {

    let htmlr

    $.each(dataPart, function (i, item) {
        htmlr += "<tr>" +
            '<td><b>' + item.Part + '</b></td>' +
            '<td>' + item.referencia + '</td>' +
            '<td>' + item.Weigth + '</td>' +
            '<td>' + item.Unit + '</td>' +
            '<td><b>' + item.Qty + '</b></td>' +
            "</tr>";
    });

    return htmlr;
}



function InfoDetalleEntrada(entrada) {
    $("#tbldetail").html('');
    $("#ttpallet").html('');
    dataPart = AjaxCallSinMSJ('POST', '../modules/../services/Jensa.asmx/ObtieneDatosDepartureMonitorNestedMercancia',
        "{'no_control':'" + entrada + "'}", false);
    if (dataPart) {
        if (dataPart.length > 0) {
            var htmlr = InfoDetalleEntradaHelperFunction();

            htmlr += InfoDetalleEntradaHelperFunctionLoop(dataPart);


            htmlr += '</tbody></table>';
            htmlr += ' </div>';
            $("#ttpallet").html(entrada);
            $("#tbldetail").html(htmlr);
            $('#modalinfopallet').modal('show');
        }
    }

}


function infoPalletDisplayHtmlGeneral(dataPart) {

    console.log("info pallet general");

    var htmlr = '<div class="table-responsive">';
    htmlr += '<table class="table  modern-table cell-border table-reflow table-condensed w-100" >' +
        '<thead>' +
        '<tr>' +
        '<th>Part #</th>' +
        '<th>Descrption</th>' +
        '<th>Weigth</th>' +
        '<th>Unit</th>' +
        '<th>Qty</th>' +
        '</tr>' +
        '</thead>' +
        '<tbody>';
    $.each(dataPart, function (i, item) {
        htmlr += "<tr>" +
            '<td><b>' + item.Part + '</b></td>' +
            '<td>' + item.Descrption + '</td>' +
            '<td>' + item.Weigth + '</td>' +
            '<td>' + item.Unit + '</td>' +
            '<td><b>' + item.Qty + '</b></td>' +
            "</tr>";
    });

    return htmlr;
}

function infoPalletDisplayHtmlLaredoCold() {

    var htmlr = '<div class="table-responsive">';
    htmlr += '<table class="table  modern-table cell-border   table-reflow table-condensed w-100" >' +
        '<thead>' +
        '<tr>' +
        '<th>Part #</th>' +
        '<th>Descrption</th>' +
        '<th>Weigth</th>' +
        '<th>Unit</th>' +
        '<th>Qty</th>' +
        '<th>Pallet Lot</th>' +
        '<th>Customer Lot</th>' +
        '<th>Lot</th>' +
        '</tr>' +
        '</thead>' +
        '<tbody>';
    $.each(dataPart, function (i, item) {
        htmlr += "<tr>" +
            '<td><b>' + item.Part + '</b></td>' +
            '<td>' + item.Descrption + '</td>' +
            '<td>' + item.Weigth + '</td>' +
            '<td>' + item.Unit + '</td>' +
            '<td><b>' + item.Qty + '</b></td>' +
            '<td>' + item['Lote Tarima'] + '</td>' +
            '<td>' + item['Lote Cliente'] + '</td>' +
            '<td>' + item['Lote'] + '</td>' +
            "</tr>";
    });

    return htmlr;

}

function infoPalletDisplayHtmlMexus(dataPart) {

    htmlr = '<div class="table-responsive">';
    htmlr += '<table class="table  modern-table cell-border table-reflow table-condensed w-100" >' +
        '<thead>' +
        '<tr>' +
        '<th>Part #</th>' +
        '<th>Descrption</th>' +
        '<th>Weigth</th>' +
        '<th>Unit</th>' +
        '<th>Qty</th>' +
        '<th>Unit Bundle</th>' +
        '<th>Qty Bundle</th>' +
        '</tr>' +
        '</thead>' +
        '<tbody>';

    $.each(dataPart, function (i, item) {
        htmlr += "<tr>" +
            '<td><b>' + item.Part + '</b></td>' +
            '<td>' + item.referencia + '</td>' +
            '<td>' + item.Weigth + '</td>' +
            '<td>' + item.Unit + '</td>' +
            '<td><b>' + item.Qty + '</b></td>' +
            '<td>' + item['Unidad Bulto'] + '</td>' +
            '<td><b>' + item['Cantidad Bulto'] + '</b></td>' +
            "</tr>";
    });

    return htmlr;
}



function InfoPallet(pallet, numeroControlSalida) {
    $("#tbldetail").html('');
    $("#ttpallet").html('');

    var data = { datos: JSON.stringify({ no_control: pallet, packing: numeroControlSalida }) };

    dataPart = AjaxCallSinMSJ('POST', '../modules/../services/Jensa.asmx/ObtieneDatosDepartureMonitorNestedMercancia',
        JSON.stringify(data), false);

    console.log('infoPallet clear');
    if (dataPart) {
        if (dataPart.length > 0) {

            var htmlr;

            htmlr = infoPalletDisplayHtmlGeneral(dataPart);
            htmlr += '</tbody></table>';
            htmlr += ' </div>';
            $("#ttpallet").html(pallet);
            $("#tbldetail").html(htmlr);
            $('#modalinfopallet').modal('show');
        }
    }

}
function editar(registro) {
    localStorage.removeItem('orderpl');
    var objOrder = {
        control: registro['No Control'],
        bodega: registro.BodegaID,
        carrier: registro.Carrier,
        trailer: registro.Trailer,
        cliente: registro.Customer
    };
    localStorage.setItem('orderpl', JSON.stringify(objOrder));
    window.location.replace("PickListDet.aspx?control=" + registro['No Control'] + "&bodega=" + registro.BodegaID + "&p=DM");
}

function departure(registro) {
    localStorage.removeItem('orderpl');
    var objOrder = {
        control: registro['No Control'],
        bodega: registro.BodegaID
    };
    localStorage.setItem('orderpl', JSON.stringify(objOrder));
    window.location.replace("Departure.aspx?control=" + registro['No Control'] + "&bodega=" + registro.BodegaID + "&p=D");
}

function OPJas(OCID, Bodega, OP) {

    var data = { OCID: OCID };
    DataResultsship = AjaxCallSinMSJ('POST', '../modules/../services/Jensa.asmx/DatosOC',
        JSON.stringify(data), false);
    if (DataResultsship) {
        if (DataResultsship[0].Exito == "1") {
            switch (OP) {
                case 1:
                    //No se usara por que es por detalle como el bl
                    //ImprimirReportePcList(DataResultsship[0].Descripcion, Bodega, OCID);
                    break;
                case 2:
                    ImprimirReporteRL(DataResultsship[0].Descripcion, Bodega, OCID);
                    break;
                case 3:
                    GenSalida(DataResultsship[0].Descripcion, Bodega, OCID);
                    break;
                case 4:
                    FotosDeOC(DataResultsship[0].Descripcion, Bodega, OCID);
                    break;
            }
        }
        else {
            MensajeToast("Atention", DataResultsship[0].Descripcion, 'error');
        }
    }

}
function FotosDeOC(OC,Bodega, OCID) {
    // Crear modal para mostrar fotos
    var modalHtml = `
    <div class="modal fade" id="modalFotosOC" tabindex="-1" aria-labelledby="modalFotosOCLabel" aria-hidden="true">
        <div class="modal-dialog modal-xl">
            <div class="modal-content">
                <div class="modal-header bg-primary text-white">
                    <h5 class="modal-title" id="modalFotosOCLabel">Photos for Load Order: ${OC}</h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="row mb-3">
                        <div class="col-12 text-end">
                            <button class="btn btn-success" onclick="AbrirFotos(${OCID}, '${OC}')">
                                <i class="fas fa-camera me-2"></i>Take New Photo
                            </button>
                        </div>
                    </div>
                    <div class="row" id="galeriaFotos">
                        <div class="col-12 text-center">
                            <div class="spinner-border text-primary" role="status">
                                <span class="visually-hidden">Loading...</span>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
    
    <!-- Modal para vista ampliada -->
    <div class="modal fade" id="modalFotoAmpliada" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-fullscreen">
            <div class="modal-content bg-dark">
                <div class="modal-header border-0">
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body d-flex align-items-center justify-content-center">
                    <img id="imgAmpliada" src="" class="img-fluid" style="max-height: 90vh;">
                </div>
                <div class="modal-footer border-0 justify-content-center">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>`;

    // Agregar el modal al DOM
    $('body').append(modalHtml);

    // Mostrar el modal
    var modal = new bootstrap.Modal(document.getElementById('modalFotosOC'));
    modal.show();

    // Cargar las fotos existentes
    cargarFotosOC(OCID);

    // Evento para cuando se cierre el modal
    $('#modalFotosOC').on('hidden.bs.modal', function () {
        $(this).remove();
        $('#modalFotoAmpliada').remove();
    });
}
function AbrirFotos(OCID, OC) {
    $('#modalFotosOC').modal('hide');
    iniciarVideo(OCID, OC, 'OC');
}
function cargarFotosOC(OCID) {
    var params = { OcId: OCID };

    consumirAjax("POST", "../services/Jensa.asmx/FotosOC", JSON.stringify(params), (result) => {
        try {
            // Parsear la respuesta
            var respuesta = JSON.parse(result);

            // Verificar si es un array de objetos
            if (Array.isArray(respuesta)) {
                if (respuesta.length > 0) {
                    mostrarGaleriaFotos(respuesta);
                } else {
                    mostrarSinFotos();
                }
            }
            // Si es un objeto con propiedad d (common en ASP.NET)
            else if (respuesta.d && Array.isArray(respuesta.d)) {
                if (respuesta.d.length > 0) {
                    mostrarGaleriaFotos(respuesta.d);
                } else {
                    mostrarSinFotos();
                }
            }
            // Si es un objeto con propiedad rows (DataTable serializado)
            else if (respuesta.rows) {
                if (respuesta.rows.length > 0) {
                    // Convertir el formato DataTable a array de objetos
                    var fotos = respuesta.rows.map(function (row) {
                        return {
                            Id: row.c[0],
                            Foto: row.c[1],
                            Comentario: row.c[2],
                            Nombre: row.c[3],
                            Fecha: row.c[4]
                        };
                    });
                    mostrarGaleriaFotos(fotos);
                } else {
                    mostrarSinFotos();
                }
            }
            // Si es un objeto de error
            else if (respuesta.Success === false || (respuesta.rows && respuesta.rows[0] && respuesta.rows[0].c[0] === "0")) {
                mostrarError(respuesta.ErrorMessage || respuesta.rows[0].c[1]);
            }
            // Si no reconocemos el formato
            else {
                console.error("Formato de respuesta no reconocido:", respuesta);
                mostrarError("Formato de respuesta no reconocido");
            }
        } catch (e) {
            console.error("Error al procesar fotos:", e);
            mostrarError("Error al procesar la respuesta");
        }
    });
}

function mostrarGaleriaFotos(fotos) {
    var galeriaHtml = '';

    fotos.forEach(function (foto) {
        // Asegurarnos que los campos existen
        var comentario = foto.Comentario || '';
        var usuario = foto.Nombre || foto.Usuario || 'Anónimo';
        var fecha = foto.Fecha || '';
        var fotoId = foto.Id || '';

        galeriaHtml += `
        <div class="col-6 col-md-4 col-lg-3 mb-4" id="foto-container-${fotoId}">
            <div class="card h-100 shadow-sm">
                <div class="card-img-top position-relative" style="height: 180px; overflow: hidden;">
                    <img src="${foto.Foto}" 
                         class="img-thumbnail cursor-pointer w-100 h-100" 
                         style="object-fit: cover;"
                         onclick="mostrarFotoAmpliada('${foto.Foto}', '${comentario.replace(/'/g, "\\'")}', '${usuario.replace(/'/g, "\\'")}', '${fecha.replace(/'/g, "\\'")}')"
                         data-bs-toggle="tooltip" 
                         data-bs-placement="top" 
                         title="Click para ampliar">
                    
                    <!-- Botón de eliminar con efecto hover -->
                    <button class="btn btn-danger btn-sm position-absolute top-0 end-0 m-2 shadow-sm foto-delete-btn" 
                            onclick="confirmarEliminarFoto(${fotoId}, '${foto.Foto}')"
                            data-bs-toggle="tooltip"
                            data-bs-placement="top"
                            title="Eliminar foto">
                        <i class="fas fa-trash-alt"></i>
                    </button>
                </div>
                <div class="card-body p-2">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <small class="text-muted d-block">${formatearFecha(fecha)}</small>
                            <small class="text-muted">${usuario}</small>
                        </div>
                    </div>
                    ${comentario ? `<p class="small text-truncate mb-0" title="${comentario}" data-bs-toggle="tooltip">${comentario}</p>` : ''}
                </div>
            </div>
        </div>`;
    });

    $('#galeriaFotos').html(galeriaHtml);

    // Inicializar tooltips de Bootstrap
    $('[data-bs-toggle="tooltip"]').tooltip();
}

function confirmarEliminarFoto(fotoId, fotoPreview) {
    $('#modalFotosOC').modal('hide');
    Swal.fire({
        title: 'Delete this photo ?',
        html: `<div class="my-3">
                  <img src="${fotoPreview.includes('base64') ? fotoPreview : 'data:image/jpeg;base64,' + fotoPreview}" 
                       class="img-thumbnail mx-auto d-block" 
                       style="max-height: 150px;">
               </div>
               <p class="mt-2">Are you sure you want to permanently delete this photo?</p>`,
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#d33',
        cancelButtonColor: '#3085d6',
        confirmButtonText: 'Yes, delete',
        cancelButtonText: 'Cancel',
        customClass: {
            popup: 'animated zoomIn'
        }
    }).then((result) => {
        if (result.isConfirmed) {
         
            EliminarFoto(fotoId);
        }
    });
}

function EliminarFoto(Id) {
    var params = ObjectFotoOC(1, 0, Id, 0, '', '');
    var data = { datos: JSON.stringify(params) };

    consumirAjax("POST", "../services/Jensa.asmx/ABMFotoOC", JSON.stringify(data), (result) => {
        if (result.status == 500) {
            MensajeToast("ERROR", result.responseJSON.Message, 'error');
            return;
        }
        var respuesta = JSON.parse(result);
        if (respuesta.length > 0) {
            if (respuesta[0].Exito == 1) {
               
                FotosDeOC($("#txtReferenciaid").val(), 1, $("#txtcontrolid").val());
            }
            else {
                MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
            }
        }
    });
}

function mostrarSinFotos() {
    $('#galeriaFotos').html(`
        <div class="col-12 text-center py-5">
            <i class="fas fa-images fa-3x text-muted mb-3"></i>
            <p class="text-muted">No photos found for this load order</p>
        </div>
    `);
}

function mostrarError(mensaje) {
    $('#galeriaFotos').html(`
        <div class="col-12 text-center py-5">
            <i class="fas fa-exclamation-triangle fa-3x text-danger mb-3"></i>
            <p class="text-danger">${mensaje || 'Error loading photos'}</p>
        </div>
    `);
}

function mostrarFotoAmpliada(src, comentario, usuario, fecha) {
    $('#imgAmpliada').attr('src', src);

    var infoHtml = '';
    if (usuario || fecha) {
        infoHtml += `<small class="d-block">`;
        if (usuario) infoHtml += `<strong>${usuario}</strong>`;
        if (fecha) infoHtml += ` - ${formatearFecha(fecha)}`;
        infoHtml += `</small>`;
    }
    if (comentario) {
        infoHtml += `<p class="mb-0">${comentario}</p>`;
    }

    $('#fotoInfo').html(infoHtml || 'No additional information');

    var modal = new bootstrap.Modal(document.getElementById('modalFotoAmpliada'));
    modal.show();
}

function formatearFecha(fechaStr) {
    if (!fechaStr) return '';
    try {
        // Asumiendo que la fecha viene en formato "yyyy-MM-dd HH:mm:ss" o similar
        const fecha = new Date(fechaStr);
        return fecha.toLocaleDateString() + ' ' + fecha.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
    } catch {
        return fechaStr; // Si falla el parseo, devolver el string original
    }
}

function GetFile(BArchivo, Tipo) {
    try {

        Swal.fire({
            title: 'Comment for load order photo: ' + $("#txtReferenciaid").val() + '?',
            width: 700,
            input: "textarea",
            inputLabel: "Comments",
            inputPlaceholder: "Type your comments here...",
            inputAttributes: {
                "aria-label": "Type your comments here"
            },
            showCancelButton: true


        }).then((result) => {

            var params = ObjectFotoOC(0, 0, 0, $("#txtcontrolid").val(), BArchivo, result.value);
            var data = { datos: JSON.stringify(params) };

            consumirAjax("POST", "../services/Jensa.asmx/ABMFotoOC", JSON.stringify(data), (result) => {
                if (result.status == 500) {
                    MensajeToast("ERROR", result.responseJSON.Message, 'error');
                    return;
                }
                var respuesta = JSON.parse(result);
                if (respuesta.length > 0) {
                    if (respuesta[0].Exito == 1) {
                        $('#modaltomarfotos').modal('hide');
                        FotosDeOC($("#txtReferenciaid").val(), 1, $("#txtcontrolid").val());
                    }
                    else {
                        MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
                    }
                }
            });
        });
  
       
        
        

    } catch (e) {
        console.error("Error en GetFile:", e);
        MensajeToast("Error", "Could not save photo", "error");
        $('#modaltomarfotos').modal('hide');
    }
}
function ObjectFotoOC(Del, Sel, ID, OCID, Foto, Comentario) {
    FotoOC = {
        Del: Del,
        Select: Sel,
        Id: ID,
        OcId: OCID,
        Foto: Foto,
        Comentario: Comentario,
        User_ADD: datosSesion.ID
    }
    return FotoOC;
}

function ImprimirReporteRL(OC, BodegaID, OCID) {

    var params = {};
    params.control = OC;
    params.bodegaId = BodegaID;

    try {
        var data = { datos: JSON.stringify(params) };

        consumirAjax("POST", "../services/Jensa.asmx/GenerarReporteRELSALIDA", JSON.stringify(data), (result) => {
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
function ImprimirReportePcList(OC, BodegaID) {
    var params = {};
    params.control = OC;
    params.BodegaID = BodegaID;

    try {
        var data = { datos: JSON.stringify(params) };

        consumirAjax("POST", "../services/Jensa.asmx/GenerarReportePACKING", JSON.stringify(data), (result) => {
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
function GenSalida(OC, BodegaID, OCID) {
    localStorage.removeItem('orderpl');
    var objOrder = {
        control: OC,
        bodega: BodegaID
    };
    localStorage.setItem('orderpl', JSON.stringify(objOrder));
    window.location.replace("ScanOc.aspx?control=" + OC + "&bodega=" + BodegaID + "&p=D&ocid=" + OCID);
}

function consumirAjax(type, url, datos, callback) {
    try {
        $.ajax({
            type: type,
            contentType: "application/json",
            url: url,
            data: datos,
            crossDomain: true,
            xhrFields: {
                withCredentials: true
            }
        }).done((data) => {
            callback(data.d);
        }).fail((err) => {
            callback(err);
        }).always(function () {

        });
    } catch (err) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }

};

function ImprimeEtiquetas(Pallet, Control, Bodega) {
    try {

        var data = {
            StrNoControl: Control,
            StrPallet: Pallet,
            Bodega: 0
        };

        consumirAjax("POST", "../services/Jensa.asmx/GenerarEtiquetaPalletSalida", JSON.stringify(data), (result) => {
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
function CancelOC(OCID) {
    var HtmlBody = "";
    try {
        Swal.fire({
            title: 'Are you sure to cancel the load order consecutive ' + OCID + '?',
            html: HtmlBody,
            width: 700,
            allowOutsideClick: false,
            showCloseButton: true,
            showCancelButton: true,
            confirmButtonText: 'Acept',
            focusConfirm: false,


        }).then((result) => {
            if (result.isConfirmed) {
                AceptaCancelarOC(OCID, 1);
            }
        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
}

function AceptaCancelarOC(OCID, Opcion) {
    try {
        var Dts = { Id: OCID, Select: Opcion, UserAdd: datosSesion.Id };
        var data = { datos: JSON.stringify(Dts) };

        consumirAjax("POST", "../services/Jensa.asmx/CancelarOC", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            console.log(respuesta);
            if (respuesta.Success === true) {
                swal.fire({
                    title: "success",
                    text: "Load Order was canceled.",
                    icon: "success",
                    showCancelButton: false,
                    showDenyButton: false,
                });
            } else {
                swal.fire({
                    title: "Atention",
                    text: respuesta.ErrorMessage,
                    icon: "error",
                    showCancelButton: false,
                    showDenyButton: false,
                });
            }
            CrearTabla($('#txtFechaInicial').val(), $('#txtFechaFinal').val(), fileName, configuracion);

        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
}
function CargarModalCargos(Control, Bodega, ReferenciaS, ClienteID) {
    varBodega = Bodega;
    AbriCargos(Control, 1, Bodega, ReferenciaS, ClienteID);
}
function trailerlabel(registro) {
    try {
        var params = {};
        params.no_control = registro["Trailer"];
        params.OC = registro["Load Order"];
        params.caja = 0;

        var data = { datos: JSON.stringify(params) };
        consumirAjax("POST", "../services/Jensa.asmx/GenerarEtiquetaTrailerSalida", JSON.stringify(data), (result) => {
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