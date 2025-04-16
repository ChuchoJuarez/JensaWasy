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
        "targets": [7, 8, 9, 13, 14, 17],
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
    $("#panelmodal").load('Cargos.html');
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
                htmlr += '<table id = "tblinfo' + data.ID + '"class="table cell-border  table-condensed  table-striped table-bordered fs-6 w-100" >' +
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
                    console.log(htmlr);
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
                htmlr += '<table id = "tblPart' + data[1].replace('/', '') + '"class="table cell-border table-reflow table-condensed w-100" >' +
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
    htmlr += '<table class="table cell-border table-reflow table-condensed w-100" >' +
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
    htmlr += '<table class="table cell-border table-reflow table-condensed w-100" >' +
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
    htmlr += '<table class="table cell-border   table-reflow table-condensed w-100" >' +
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
    htmlr += '<table class="table cell-border table-reflow table-condensed w-100" >' +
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
            }
        }
        else {
            MensajeToast("Atention", DataResultsship[0].Descripcion, 'error');
        }
    }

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
            title: 'Are you sure to cancel the load order consecutive ' + OCID +'?',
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