var varControl = getParameter('control');
var varBodega = getParameter('bodega');
var varOpcion = getParameter('op');
var varPagina = getParameter('p');
var orderpl = JSON.parse(localStorage.getItem('orderpl'));
var detalle = [];
var lstData = [];
var PalletsOC = []
var configuracionTablaMercancia = [{
    "targets": [12, 13, 14, 15, 16, 18, 19, 20, 21,],
    "visible": false,
    'className': 'notexport',
},

];
var CajaGlobal = '';
var ClienteGlobal = '';
var LineaGlobal = '';
$(document).ready(() => {
    $("#panelReporteador").load('Visor2.html');
    BuscarPalletAbierto();
    $('#dvNuevo').hide();
    $('#collapseDivFormulario').hide();
    $('#btnOcultaFormulario').hide();

    if (varOpcion == "D") {
        $('#dvtxtparte').hide();
    }
    else {
        $('#dvtxtentrada').hide();
    }

    $('#txtNoControl').val(varControl);
    $('#pagename').html("<b/>Scans No. Control:  " + $('#txtNoControl').val() + " <b>");

    if (varOpcion == "I") {
        $('#dvpallet').show();
        configuracionTablaMercancia = [{
            "targets": [12, 13, 14, 15, 16, 17, 19, 20, 21],
            "visible": false,
            'className': 'notexport',
        },
        {
            "targets": [18],
            'className': 'text-center font-weight-bold',
            render: function (data, type, row, meta) {
                if (data) {
                    return "<label class='text-success font-weight-bold'>" + data + "</label>";
                } else {
                    return "";
                }
            }
        },
        ];
    }
    GenerarTablaMercanciaEntrada(varControl, varBodega, configuracionTablaMercancia);
    if (varOpcion == "I" || varOpcion == "D") {
        // console.log('Validar Si ya esta escaneda', lstData.filter(item => item.Scanned === '').length);
        if (varOpcion == "D") {
            CajaGlobal = lstData[0]['Trailer'];
            ClienteGlobal = lstData[0]['cliente'];
            LineaGlobal = lstData[0]['Linea'];
        }


        if (lstData.filter(item => item.Pallet === '').length <= 0) {

            CajaGlobal = lstData[0]['Trailer'];
            ClienteGlobal = lstData[0]['cliente'];
            LineaGlobal = lstData[0]['Linea'];
            for (var i = 0; i < lstData.length; i++) {
                PalletsOC.push(lstData[i]['Pallet']);
            }
            $('#dvFinish').show();
        }
    }
});

var datosSesion = JSON.parse(localStorage.session);
$('#spanUsuario').text(datosSesion.Nombre);
function GenerarTablaMercanciaEntrada(control, bodega, StrConfiguracion) {
    var params = {};
    params.no_controls = control;
    params.Bodega = bodega;

    var data = { datos: JSON.stringify(params) };

    lstData = AjaxCallSinMSJ('POST', '../services/Jensa.asmx/ObtieneDatosMercanciaSalida', JSON.stringify(data), false, false);
    CargarTabla(lstData, 'tblMerchandise',
        StrConfiguracion,
        false, '');
}
function regresar() {
    if (varPagina === "SNM")
        window.location.replace("ShippingNoticeMonitor.aspx");
    else
        window.location.replace("Packings.aspx");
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
    FinalizarValidacionSeries();

});
function openDialog() {
    var HtmlBody = "";
    try {
        var ResultBodega = AjaxCallSinMSJ('POST', '../modules/ServiceCatalogosSlam.asmx/ObtieneDatosCatalogos', JSON.stringify({ strTipoCatalogo: "W", strValor: '', strCli: 0 }), false, true);
        if (ResultBodega) {
            if (ResultBodega.length > 0) {
                Swal.fire({
                    title: 'Save',
                    html: HtmlBody,
                    width: 700,
                    allowOutsideClick: false,
                    showCloseButton: true,
                    showCancelButton: true,
                    confirmButtonText: 'Save',
                    focusConfirm: false,
                    preConfirm: () => {

                        var valCarrier = $('#ddlCarrier option:selected').val()
                        const valTrailer = Swal.getPopup().querySelector('#txtTrailer').value
                        const valTrackingBOL = Swal.getPopup().querySelector('#txtTrackingBOL').value
                        const valGPS = Swal.getPopup().querySelector('#txtGPS').value
                        const valPacking = Swal.getPopup().querySelector('#txtPacking').value

                        var msj = "CAPTURE:";

                        if (!valCarrier) {
                            msj += " Carrier "
                        };

                        if (!valGPS) {
                            msj += " GPS "
                        };
                        if (!valTrackingBOL) {
                            msj += " Tracking BOL "
                        };

                        if (msj != "CAPTURE:") {
                            Swal.showValidationMessage(msj)
                        }

                        return { carrier: valCarrier, trailer: valTrailer, trackingBOL: valTrackingBOL, gps: valGPS, packing: valPacking }
                    }

                }).then((result) => {
                    var params = {};
                    params.StrOpcion = varOpcion;
                    params.StrNoControl = varControl;
                    params.StrBodega = varBodega;
                    params.StrLinea = result.value.carrier;
                    params.StrCaja = result.value.trailer;
                    params.EscanearSerie = result.value.trackingBOL;
                    params.StrGPS = result.value.gps;
                    params.StrPackingList = result.value.packing;
                    params.StrUsuario = datosSesion.ID;
                })
            }
        }
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
};
function AsignaPallet(Obj) {

    try {

        var data = { datos: JSON.stringify(Obj) };
        consumirAjax("POST", "../services/Jensa.asmx/AsingaPallet", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            var icon = "error";
            if (respuesta.Success) {
                icon = 'success';
                GenerarTablaMercanciaEntrada(varControl, varBodega, configuracionTablaMercancia);
            }
            MensajeToast('Atention', respuesta.ErrorMessage, icon);
        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
}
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
                dom: 'BRfrtlip',
                pageLength: 100,
                ordering: true,
                autoWidth: false,
                cache: false,
                searching: true,
                fixedHeader: true,
                scrollX: true,
                colReorder: true,
                lengthMenu: [[10, 25, 50, -1], [10, 25, 50, 'All']],
                buttons: [
                    {
                        extend: 'collection',
                        text: '<span class="fas fa-download"></span> Export',
                        className: "cust",
                        buttons: [
                            {
                                extend: 'excelHtml5',
                                text: '<span class="fa fa-file-excel"></span> Export to Excel',
                                title: "",
                                filename: NombreArchivo,
                                className: "excel",
                                exportOptions: {
                                    columns: ':not(.notexport)'
                                }
                            },
                        ],
                    }],
                oLanguage: {
                    sSearch: "Quick Search:"
                },
                columnDefs: Configuracion,
                columns: col,
                data: DataResults,
                createdRow: function (row, data, dataIndex) {
                    if (data.Scanned !== '') {
                        $('td:eq(12)', row).css('background-color', '#33ffa8');
                        $('td:eq(12)', row).html('<span class="text-dark"><i class="fas fa-check" style="font-size:18px;"></i></span>');
                        //$(row).addClass('cell-red');
                    }
                },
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
            }
        }
    }
}
function FinalizarValidacionSeries() {
    var params = {};
    params.sellos = varOpcion;
    params.control = varControl;
    params.bodegaId = varBodega;
    params.USER = datosSesion.ID;
    params.caja = CajaGlobal;
    params.linea = LineaGlobal;
    params.PckList = PalletsOC;
    params.cliente = ClienteGlobal;


    if (varOpcion === "P") {
        //  console.log('Registro!');
        params.linea = 0;
        params.cliente = 0;
        RegistraValidacionSeries(params);
    }
    else if (varOpcion == "I") {
        //openDialog();        
        var DataFOC = {};
        DataFOC.cliente = ClienteGlobal;
        DataFOC.caja = CajaGlobal;
        DataFOC.linea = LineaGlobal;
        DataFOC.Select = 0;
        DataFOC.CAPTURAFINALIZADA = 0;
        DataFOC.PckList = PalletsOC;
        DataFOC.control = varControl;
        DataFOC.bodegaId = varBodega;
        DataFOC.USER = datosSesion.ID;
        ConfirmarIniciarOC(DataFOC);
    }
    else {
        var DataFOC = {};
        DataFOC.StrCliente = ClienteGlobal;
        DataFOC.StrCaja = CajaGlobal;
        DataFOC.StrLinea = LineaGlobal;
        DataFOC.StrID = 0;
        DataFOC.StrTipo = 0;
        DataFOC.PckList = PalletsOC;
        DataFOC.StrNoControl = varControl;
        DataFOC.StrBodega = varBodega;
        DataFOC.StrUsuario = datosSesion.ID;
        RegistraValidacionEntradaDirecta(DataFOC);

    }

};
function ConfirmarIniciarOC(DataFOC) {
    Swal.fire({
        title: 'Atention',
        text: "Are you sure to complete build bundles/pallets from control: " + varControl,
        icon: 'question',
        showDenyButton: false,
        showCancelButton: true,
        confirmButtonText: 'Ok',
        allowOutsideClick: false,
        denyButtonText: 'No',
    }).then((result) => {
        if (result.isConfirmed) {
           // console.log('A Actualizar OC');
            var data = { datos: JSON.stringify(DataFOC) };
            ActualizarOC(data);
        }
    })
}
function ActualizarOC(data) {
    DataResultsship = AjaxCallSinMSJ('POST', '../services/Jensa.asmx/AsingaOC',
        JSON.stringify(data), false);
    if (DataResultsship) {
        if (DataResultsship[0].Exito == "1") {
           //MensajeToast("Atention", DataResultsship[0].Descripcion, 'success');
            window.location.replace("Packings.aspx");
              
        }
        else {
            MensajeToast("Atention", DataResultsship[0].Descripcion, 'error');
        }
    }
}
function EscanearEntrada() {


    var isItem = false;
    var scanned = false;
    var HayError = false;


    var DescError = "Invalid part number.";



    console.log(lstData);
    for (var i = 0; i < lstData.length; i++) {
        console.log(lstData[i]);
        if (lstData[i]['Control'] == $('#txtEntryN').val() && lstData[i].Scanned == "") {
            DescError = "Already has assigned pallet";
            if (lstData[i].Scanned !== '') {
                scanned = true;
            }
            else {
                lstData[i].Scanned = '1';
            }
            isItem = true;
            CargarTabla(lstData, 'tblMerchandise', configuracionTablaMercancia, false, '');
            break;
        }

    }


    $('#txtSerialN').val('');


    if (scanned) {
        HayError = true;
    }
    if (!isItem) {
        HayError = true;
    }
    if (HayError) {

        swal.fire({
            title: "Error",
            text: DescError,
            icon: "error",
            showConfirmButton: false,
            timer: 2500,
        });
    }
    if (varOpcion === "D") {
        if (lstData.filter(item => item.Scanned === '').length <= 0) {
            $('#dvFinish').show();
        }
    }


}

let laredoSection = '';
let laredoLoteTarima = '';


//loteTarimaList


let loteTarimaArray = [];
function EscanearSerie(event) {



    var isItem = false;
    var scanned = false;
    var HayError = false;
    var DescError = "Invalid part number.";


    for (var i = 0; i < lstData.length; i++) {

        //Serial Number
        //paso 1


        console.log(lstData[i]);

        console.log("else")

        console.log("lista data[1][par numner]: " + lstData[i]['Part  Number'] + ", txtSerial: " + $('#txtSerialN').val().split('/', 1) + ", scannned: " + lstData[i].Scanned);
        if (lstData[i]['Part  Number'] == $('#txtSerialN').val().split('/', 1) && lstData[i].Scanned == "") {


            console.log('varOpcion: ' + varOpcion);
            if (varOpcion == "I") {

                console.log("lstData[i] checking length: " + lstData[i]['Pallet'].trim())
                if (lstData[i]['Pallet'].trim().length == 0) {

                    console.log("value txtpallet checking length: " + $('#txtpallet').val());
                    if ($('#txtpallet').val().length > 0) {


                        console.log('lstData[i].Scanned: ' + lstData[i].Scanned);
                        if (lstData[i].Scanned != "1") {

                            if (lstData[i].Scanned !== '') {
                                scanned = true;
                            }
                            else {
                                lstData[i].Scanned = '1';
                            }
                            isItem = true;
                            var params = {};
                            params.no_controls = varControl;
                            params.Seccion = lstData[i]['S_ID'];
                            params.Cantidad_Salida = lstData[i]['Quantity'];
                            params.no_pallet = $('#txtpallet').val();
                            params.no_parte = lstData[i]['Part  Number'];
                            params.StrUsuario = datosSesion.ID;
                            params.Bodega = varBodega;
                            params.no_controle = lstData[i]['Control'];
                            CajaGlobal = lstData[i]['Trailer'];
                            ClienteGlobal = lstData[i]['cliente'];
                            LineaGlobal = lstData[i]['Linea'];
                            AsignaPallet(params);
                            break;
                        }
                    }
                    console.log("Correcto", lstData[i]['Quantity'], lstData[i]['Part  Number'], lstData[i].Scanned);
                } else {
                    console.log("DETALLE", lstData[i]['Quantity'], lstData[i]['Part  Number'], lstData[i].Scanned);
                    //HayError = true;
                    DescError = "Already has assigned pallet";
                }
            } else {
                if (lstData[i].Scanned !== '') {
                    scanned = true;
                }
                else {
                    lstData[i].Scanned = '1';
                }
                isItem = true;
                CargarTabla(lstData, 'tblMerchandise', configuracionTablaMercancia, false, '');
                break;
            }
        } else {
            console.log('scanned')
        }

    }
    $('#txtSerialN').val('');
    if (scanned) {
        HayError = true;
    }
    if (!isItem) {
        HayError = true;
        if ($('#txtpallet').val().length == 0) {
            DescError = "Please first open a pallet/bundle.";
        }
    }
    if (HayError) {
        swal.fire({
            title: "Error",
            text: DescError,
            icon: "error",
            showConfirmButton: false,
            timer: 2500,
        });
    }
    if (varOpcion === "P") {
        if (lstData.filter(item => item.Scanned === '').length <= 0) {
            $('#dvFinish').show();
        }
    }
};
function BuscarPalletAbierto() {

    var datapa = { Salida: varControl };
    consumirAjax("POST", "../services/Jensa.asmx/LastBundleS", JSON.stringify(datapa), (result) => {
        var respuesta = JSON.parse(result);
        //console.log(respuesta);
        if (respuesta[0].Exito == "1") {
            $('#txtpallet').val(respuesta[0].Descripcion);
        }
    });
}
function OpenClosePallet(op) {
    var ops = 'N';
    if (op == 0) {
        ops = 'C';
    }

    var params = {};
    params.D3 = ops;
    params.no_pallet = $('#txtpallet').val();
    params.USER_ADD = datosSesion.ID;
    params.Secuencia = varBodega;



    if (op == 1) {
        var data = { datos: JSON.stringify(params) };
        if ($('#txtpallet').val().length == 0) {
            consumirAjax("POST", "../services/Jensa.asmx/ObtienePallet", JSON.stringify(data), (result) => {
                var respuesta = JSON.parse(result);
                if (respuesta.Success) {
                    $('#txtpallet').val(respuesta.Response[0].NOPALLET);
                } else {
                    MensajeToast('Atention', respuesta.ErrorMessage, 'error');

                }

            });
        }
    } else {
        if ($('#txtpallet').val().length > 0) {
            if (lstData.filter(item => item.Pallet === $('#txtpallet').val()).length > 0) {
                var HtmlBodyD = "";
                var ResultTBulto = AjaxCallSinMSJ('POST', '../services/Jensa.asmx/ObtieneDatosCatalogos', JSON.stringify({ strTipoCatalogo: "D", strValor: '', ParamExtra: 0 }), false, true);
                if (ResultTBulto) {
                    if (ResultTBulto.length > 0) {
                        HtmlBodyD += "<div class='row' style='text-align:center'>" +
                            "<div class='col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12'><b>Select Type Bundle/Pallet:</b >" +
                            "<div class='input-group'><select id='ddlTbulto' style='width: 100%' class='form-control limpiaDdl' name='ddlTbulto'><option value='' selected>--Select--</option>";
                        $.map(ResultTBulto, (item, key) => {
                            HtmlBodyD += "<option value='" + item.id + "'>" + item.descripcion + "</option>"
                        });
                        HtmlBodyD += "</select></div></div>";
                    }
                }


                Swal.fire({
                    //title: 'Atention',
                    title: "Are you sure close pallet " + $('#txtpallet').val(),
                    icon: 'question',
                    showDenyButton: false,
                    showCancelButton: true,
                    confirmButtonText: 'Ok',
                    allowOutsideClick: false,
                    denyButtonText: 'No',
                    html: HtmlBodyD,
                    width: 700,
                    allowOutsideClick: false,
                    showCloseButton: true,
                    confirmButtonText: 'Close Pallet/Bundle',
                    focusConfirm: false,
                    preConfirm: () => {

                        var valbultoT = $('#ddlTbulto option:selected').val()


                        var msj = "CAPTURE:";

                        if (!valbultoT) {
                            msj += " Type "
                        };
                        if (msj != "CAPTURE:") {
                            Swal.showValidationMessage(msj)
                        }
                        return { Tbulto: valbultoT }
                    }
                }).then((result) => {

                    if (result.isConfirmed) {
                        params.TipoBulto = result.value.Tbulto;
                        //console.log(result.value.Tbulto);
                        var data = { datos: JSON.stringify(params) };
                        consumirAjax("POST", "../services/Jensa.asmx/ObtienePallet", JSON.stringify(data), (result) => {
                            var respuesta = JSON.parse(result);
                            if (lstData.filter(item => item.Pallet === '').length <= 0) {
                                $('#dvFinish').show();
                            }
                            PalletsOC.push($('#txtpallet').val());
                            ImprimeEtiquetas($('#txtpallet').val(), varControl, varBodega);
                            $('#txtpallet').val("");

                        });
                    }
                })
            } else {
                swal.fire({
                    title: "Error",
                    text: "the pallet cannot be empty",
                    icon: "error",
                    showConfirmButton: false,
                    timer: 2500,
                });
            }
        }
    }

}
function RegistraValidacionSeries(registro, items) {
    try {

        var data = { datos: JSON.stringify(registro) };

        consumirAjax("POST", "../services/Jensa.asmx/RegistraValidacionSeries", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.Success) {
                swal.fire({
                    title: "success",
                    text: "Part Number validation completed successfully..",
                    icon: "success",
                    buttons: true,
                });
                if (registro.sellos === "P") {
                    EnviaNotificacion(registro);
                }
            } else {
                MensajeToast('Atention', respuesta.ErrorMessage, 'error');
            }                       
            lstData = [];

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
        console.log('Notificara!');
        var data = { datos: JSON.stringify(registro) };
        consumirAjax("POST", "../services/Jensa.asmx/EnviaNotificacionSeries", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            console.log(respuesta);
            if (respuesta.Success) {
                window.location.replace("Packings.aspx");
            }
        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
};
function RegistraCarrier(registro) {
    try {
        var data = { datos: JSON.stringify(registro) };
        consumirAjax("POST", "../services/Jensa.asmx/RegistrarCarrier", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.Success === true) {
                swal.fire({
                    title: "success",
                    text: "Record was added.",
                    icon: "success",
                    buttons: false,
                    timer: 500,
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
function AgregarCarrier() {
    var HtmlBody = "";
    HtmlBody = "<div class='row' style='text-align:left'>" +
        "<div class='col-10 col-sm-10 col-md-4 col-lg-4 col-xl-12'>" +
        "<input id='txtCarrier' class='form-control form-control-sm limpia campoNoEditable' placeholder='Carrier' name='txtCarrier' />" +
        "</div></div>";

    swal.fire({
        title: "New Carrier",
        html: HtmlBody,
        width: 400,
        allowOutsideClick: false,
        showCancelButton: true,
        showCloseButton: true,
        confirmButtonText: 'Save',
        preConfirm: () => {
            const valCarrier = Swal.getPopup().querySelector('#txtCarrier').value
            var msj = "CAPTURE:";

            if (!valCarrier) {
                msj += " Carrier "
            };

            if (msj != "CAPTURE:") {
                Swal.showValidationMessage("Please enter Carrier.");
            }

            return { carrier: valCarrier }
        }
    }).then((result) => {
        var params = {};
        params.StrLinea = result.value.carrier;
        params.StrTipo = 'C';
        RegistraCarrier(params);
    })
};
function ImprimeEtiquetas(Pallet, Control, bodega) {

    try {

        var data = {
            StrNoControl: Control,
            StrPallet: Pallet,
            Bodega: bodega
        };

        consumirAjax("POST", "../services/Jensa.asmx/GenerarEtiquetaPalletSalida", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.Success == false) {
            } else {
                // window.open("../modules/visor_rep.aspx?url=" + respuesta.Response, '_newtab');
                // window.open("data:application/pdf;base64," + encodeURI(respuesta.Response), '_newtab');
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
