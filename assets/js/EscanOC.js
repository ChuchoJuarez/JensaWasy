var varControl = getParameter('control');
var varBodega = getParameter('bodega');
var varOpcion = getParameter('op');
var varPagina = getParameter('p');
var varOCID = getParameter('ocid');
var orderpl = JSON.parse(localStorage.getItem('orderpl'));
var detalle = [];
var lstData = [];
var itemsList = "";
var palletScan = "";
var configuracionTablaMercancia = [{
    /*  "targets": [1],
      "visible": false,
      'className': 'notexport',*/
},
];
$(document).ready(() => {
    $('#dvNuevo').hide();
    $('#collapseDivFormulario').hide();
    $('#btnOcultaFormulario').hide();

    $('#txtNoControl').val(varControl);
    $('#pagename').html("<b/>Load Order:  " + varControl + " <b>");
    DataOC(varOCID);
    GenerarTablaMercanciaEntrada(varControl, varBodega, configuracionTablaMercancia);
    $("#divTools").css('display', 'none');
    $('#txtSerialN').on('change keypress', function (e) {
        if (e.type === 'keypress' && e.which !== 13) return;
        EscanearSerie();
    });
});

var datosSesion = JSON.parse(localStorage.session);

$('#spanUsuario').text(datosSesion.Nombre);

function DataOC(varOCID) {
    $("#lblcliente").html('');
    $("#lbllinea").html('');
    $("#lblcaja").html('');
    DataOC = AjaxCallSinMSJ('POST', '../services/Jensa.asmx/ObtieneDatosOC',
        "{'OcId':'" + varOCID + "'}", false);
    if (DataOC) {
        if (DataOC.length > 0) {
            $("#lblcliente").html(DataOC[0]["Cliente"]);
            $("#lbllinea").html(DataOC[0]["Linea"]);
            $("#lblcaja").html(DataOC[0]["Caja"]);
        }
    }
}
function GenerarTablaMercanciaEntrada(control, bodega, StrConfiguracion) {

  var data = { OCid: varOCID, consecutivePalletFlag:false };

    lstData = AjaxCallSinMSJ('POST',
        '../services/Jensa.asmx/ObtieneDatosMercanciaSalidaScan', JSON.stringify(data), false, false);
    console.log(lstData);
    CargarTabla(lstData, 'tblMerchandise',
        StrConfiguracion,
        false, '');
}

function regresar() {
    window.location.replace("Ocs.aspx");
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

function getParameter(name) {
    if (name = (new RegExp('[?&]' + encodeURIComponent(name) + '=([^&]*)')).exec(location.search))
        return decodeURIComponent(name[1]);
    else
        return "";
}

$('#btnFinish').on('click', function (e) {
    var params = {};
    params.control = varControl;
    params.Status = varOCID;
    params.bodegaId = varBodega;
    params.USER = datosSesion.Id;
    RegistraDeparture(params);
});

function CargarTabla(dataR, Tabla, Configuracion, Seleccion, NombreArchivo) {

    $('#' + Tabla + ' thead').empty();
    $('#' + Tabla + ' tbody').empty();
    $('#' + Tabla + ' tbody').attr("onclick", "").unbind("click");
    var dataselection = [];
    if (Seleccion) {
        dataselection = [{
            style: 'os',
            selector: 'td:first-child'
        }]
    }
    DataResults = dataR;
    if (DataResults) {
        if (DataResults.length > 0) {
            var col = [];
            var keys = Object.keys(data);
            encabezado = "<tr>";
            for (var i = 0; i < keys.length; i++) {
                var key = keys[i];
                if (i == 0) {
                    var keys2 = Object.keys(data[key]);
                    for (var j = 0; j < keys2.length; j++) {
                        var key2 = keys2[j];
                        var colname = { 'data': key2 };
                        encabezado += "<th> <small>" + key2 + "</small></th>"
                        col.push(colname)
                    }
                }
            }
            encabezado += "</tr>";

            $('#encabezadoreporte').html(encabezado);
            var datatableVariable = $('#' + Tabla).DataTable({
                //responsive: true,
                destroy: true,
                dom: 'Bftlip',
                pageLength: 100,
                ordering: true,
                autoWidth: false,
                cache: false,
                searching: true,
                fixedHeader: true,
                scrollX: true,
                colReorder: true,
                select: dataselection,
                scrollCollapse: true,
                scrollX: true,
                scrollY: true,
                fixedHeader: true,
                lengthMenu: [[10, 25, 50, -1], [10, 25, 50, 'All']],
                buttons: [
                    {
                        extend: 'copyHtml5',
                        text: '<span class="fa fa-clone"></span>',
                        titleAttr: 'Copy',
                        className: "Copy",
                    },
                    {
                        extend: 'excelHtml5',
                        text: '<span class="fas fa-file-excel"></span>',
                        titleAttr: "Export to Excel",
                        message: "Export to Excel",
                        title: "JensaReport",
                        className: "btn-success",
                    },
                    {
                        extend: 'pdfHtml5',
                        text: '<span class="fas fa-file-pdf"></span>',
                        titleAttr: "Export to PDF",
                        message: "Export to PDF",
                        title: "JensaReport",
                        className: "btn-danger",
                        orientation: 'landscape',
                        pageSize: 'A10'
                    },
                ],
                oLanguage: {
                    sSearch: "Quick Search:"
                },
                columnDefs: Configuracion,
                columns: col,
                data: DataResults,
                createdRow: function (row, data, dataIndex) {
                    if (data.Scanned !== 0) {
                        $('td:eq(2)', row).css('background-color', '#33ffa8');
                        $('td:eq(2)', row).html('<span class="text-dark"><i class="fas fa-check" style="font-size:18px;"></i></span>');
                        //$(row).addClass('cell-red');
                    } else {
                        $('td:eq(2)', row).css('background-color', '#f7cfc8');
                        $('td:eq(2)', row).html('<span class="text-dark"><i class="fas fa-times" style="font-size:18px;"></i></span>');
                    }
                },
                "order": [[1, 'asc']],
                /* "drawCallback": function (settings) {
                     var api = this.api();
                     var rows = api.rows({ page: 'current' }).nodes();
                     var last = null;
 
                     api.column(1, { page: 'current' }).data().each(function (group, i) {
                         if (last !== group) {
                             $(rows).eq(i).before(
                                 '<tr class="group"><td colspan="20">' + group + '</td></tr>'
                             );
 
                             last = group;
                         }
                     });
                 },*/
                select: dataselection,
                initComplete: function (settings, json) {
                    $("#" + Tabla + "_filter").find('input').addClass("form-control form-control-sm");
                    $("#" + Tabla + "_length").find('select').addClass("form-control form-control-sm");
                    $("#" + Tabla + "_paginate").find('button').addClass('form-control form-control-sm');
                    $(".dataTables_length").addClass('collapse');
                }
            });
            datatableVariable.columns.adjust().draw();


            if (Seleccion) {
                $('#' + Tabla + ' tbody').on('click', 'tr', function () {
                    datas = [];
                    if ($(this).hasClass('selected')) {
                        $(this).removeClass('selected');
                    }
                    else {
                        datas.push(datatableVariable.row($(this)).data());
                        datatableVariable.$('tr.selected').removeClass('selected');
                        $(this).addClass('selected');
                        //console.log(datas);
                        //SetData(datatableVariable.row(this).data());
                    }
                });
                /*  $('#' + Tabla + ' tbody').on('click', 'tr.group', function () {
                      var currentOrder = datatableVariable.order()[0];
                      if (currentOrder[0] === groupColumn && currentOrder[1] === 'asc') {
                          datatableVariable.order([groupColumn, 'desc']).draw();
                      }
                      else {
                          datatableVariable.order([groupColumn, 'asc']).draw();
                      }
                  });*/
            }
        }
    }
}


function EscanearSerie() {
    var isItem = false;
    var scanned = false;
    var TrialerScan = false;
    // console.log(lstData);
    for (var i = 0; i < lstData.length; i++) {
        //console.log("Fuente: "+ lstData[i]['Pallet'], "Busqueda: "+$('#txtSerialN').val())
        if (lstData[i]['Pallet'] == $('#txtSerialN').val()) {

            if (($('#txtcaja').val() == $('#lblcaja').html()) || ($('#txtcaja').val().length > 0)) {
                if (lstData[i].Scanned !== 0) {
                    scanned = true;
                }
                else {
                    lstData[i].Scanned = 1;
                }

                isItem = true;
                TrialerScan = true;
            } else {
                swal.fire({
                    title: "Atention!",
                    text: "Scanned trailer does not correspond to that of the loading order",
                    icon: "warning",
                    showConfirmButton: true,
                    // timer: 500,
                }).then((result) => {
                    if (result.isConfirmed) {
                        $('#txtcaja').val("");
                        $('#txtcaja').focus();
                        $("#spanvalidade").removeClass("fa fa-circle text-success");
                        $("#spanvalidade").addClass("fa fa-circle text-warning");
                    }
                });
            }

        }
    }

    CargarTabla(lstData, 'tblMerchandise', configuracionTablaMercancia, false, '');

    $('#txtSerialN').val('');
    $('#txtcaja').val("");
    $('#txtcaja').focus();
    $("#spanvalidade").removeClass("fa fa-circle text-success");
    $("#spanvalidade").addClass("fa fa-circle text-warning");
    if (scanned) {

        swal.fire({
            title: "Error",
            text: "Scanned Pallet.",
            icon: "error",
            showConfirmButton: true,
            //timer: 2500,
        }).then((result) => {
            if (result.isConfirmed) {
                $('#txtcaja').val("");
                $('#txtcaja').focus();
                $("#spanvalidade").removeClass("fa fa-circle text-success");
                $("#spanvalidade").addClass("fa fa-circle text-warning");
            }
        });

     

    }

    if (!isItem) {
        if (!TrialerScan) {
            swal.fire({
                title: "Atention!",
                text: "Scanned trailer does not correspond to that of the loading order",
                icon: "warning",
                showConfirmButton: true,
                // timer: 500,
            }).then((result) => {
                if (result.isConfirmed) {
                    $("#spanvalidade").removeClass("fa fa-circle text-success");
                    $("#spanvalidade").addClass("fa fa-circle text-warning");
                    $('#txtcaja').val("");
                    $('#txtcaja').focus();
                }
            });
            
        } else {
            swal.fire({
                title: "Error",
                text: "Invalid Pallet.",
                icon: "error",
                showConfirmButton: true,
                //timer: 2500,
            }).then((result) => {
                if (result.isConfirmed) {
                    $("#spanvalidade").removeClass("fa fa-circle text-success");
                    $("#spanvalidade").addClass("fa fa-circle text-warning");
                    $('#txtcaja').val("");
                    $('#txtcaja').focus();
                }
            });
        }
       
      
    } else {
        $('#txtcaja').val("");
        $('#txtcaja').focus();
    }
    const unscannedItems = lstData.filter(item => !item.Scanned || item.Scanned === '');
  //  console.log('Unscanned items count:', unscannedItems.length);

    if (unscannedItems.length === 0) {
            $('#dvFinish').show();
    }
};

function EscanearCaja() {
    if ($('#txtcaja').val() == $('#lblcaja').html()) {
        //$('#txtcaja').prop("disabled", true);
        $("#spanvalidade").removeClass("fa fa-circle text-warning");
        $("#spanvalidade").addClass("fa fa-circle text-success");
        /* if (lstData.filter(item => item.Scanned === '').length <= 0) {
             $('#dvFinish').show();
         }*/
        $('#txtSerialN').focus();
    } else {
        swal.fire({
            title: "Atention!",
            text: "Scanned trailer does not correspond to that of the loading order",
            icon: "warning",
            showConfirmButton: true,
            // timer: 500,
        });
        $('#txtcaja').val("");
        $('#txtcaja').focus();
    }
}

function RegistraDeparture(registro, items) {
    try {

        var data = { datos: JSON.stringify(registro) };

        consumirAjax("POST", "../services/Jensa.asmx/CerrarOc", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            console.log(respuesta.Success);
            if (respuesta.Success) {
                swal.fire({
                    title: "Load Order completed successfully..",
                    text: respuesta.ErrorMessage,
                    icon: "success",
                    showConfirmButton: true,
                    // timer: 500,
                }).then((result) => {
                    if (result.isConfirmed) {
                        window.location.replace("Ocs.aspx");
                        EnviaNotificacion(registro);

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
};

function ObtienePallet(opcion, noPallet) {
    try {
        var params = {};
        params.dispatched_date = opcion;
        params.no_pallet = noPallet;
        params.USER_ADD = datosSesion.Id;

        var data = { datos: JSON.stringify(params) };
        consumirAjax("POST", "../services/Jensa.asmx/ObtienePallet", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            console.log(respuesta);
            if (opcion == 'N') {
                $('#txtNoPallet').val(respuesta.Response[0].NOPALLET);
                palletScan += respuesta.Response[0].NOPALLET + ",";
            }

            if (opcion == 'O')
                $('#txtNoPallet').val(noPallet);

            $('#txtSerialN').focus();

        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
};


$('#btnClosePallet').on('click', function () {
    ObtienePallet('C', $('#txtNoPallet').val());
    Swal.fire({
        title: "Success",
        text: "Pallet is closed.",
        icon: "success",
        showDenyButton: false,
        confirmButtonText: `Print Pallet Label`,
        denyButtonText: `Print BOL`,
        showCloseButton: true
    }).then((result) => {
        if (result.isConfirmed) {
            var params = {};
            params.StrNoControl = varControl;
            params.StrBodega = varBodega;
            params.StrPallet = $('#txtNoPallet').val();
            params.StrItems = itemsList;
            imprimeReporte(params);

            swal.keepOpened = true;
        } else if (result.isDenied) {
            var registro = [];
            registro.push({
                StrWorkOrder: '',
                StrNoPallet: $('#txtNoPallet').val(),
                StrOpcion: ''
            });
            imprimeBOL(registro);
        }
    });
});

function imprimeReporte(registro) {
    try {
        var data = { datos: JSON.stringify(registro) };

        consumirAjax("POST", "../services/Jensa.asmx/GenerarEtiquetaPallet", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.Success == false) {
            } else {
                window.open("data:application/pdf;base64," + encodeURI(respuesta.Response), '_newtab');
                itemsList = "";
                $('#txtNoPallet').val('');
            }
        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
};

function EnviaNotificacion(registro) {
    try {

        var data = { datos: JSON.stringify(registro) };

        consumirAjax("POST", "../services/Jensa.asmx/EnviaNotificacionSalidaEmbarque", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            console.log(respuesta);

            swal.fire({
                title: "success",
                text: "Departure completed successfully..",
                icon: "success",
                showConfirmButton: true,
                // timer: 500,
            });

            window.location.replace("Ocs.aspx");
        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
};
