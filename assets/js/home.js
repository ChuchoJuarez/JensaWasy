var myChart;
var myChartPie;
var vPrefile = 0;
var vInbond = 0;
var vShipper = 0;
var vISF = 0;
var vInbonde = 0;
var vCros = 0;
var vInvoice = 0;
$(document).ready(function () {

    $('#pagename').html('RB Entry Report');
    var TimeSet = setInterval(QueHoraEs, 1000);
    IniciaFechas();
    CargarListado(1);
    ComboSelectAvanceV4('ddlcliente', "Filter Customer", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Clientes', '[Key]', 'Name', '', '', '');
    $("#ddlcliente").append(
        "<option value=''>All Custumers</option>"
    );
    $("#ddlcliente").val('').trigger('change');
    $("#docsfiles").on('change', function (e) {
        var files = $('#docsfiles')[0].files;
        $("#idfilename").html(files[0].name);
    });

    // Cambiar radios por botones toggle
    $('#porentry').on('click', function () {
        $(this).addClass('active');
        $('#portrafico').removeClass('active');
    });

    $('#portrafico').on('click', function () {
        $(this).addClass('active');
        $('#porentry').removeClass('active');
    });
});
function QueHoraEs() {
    const options = {
        weekday: "long",
        year: "numeric",
        month: "long",
        day: "numeric",
    };
    var d = new Date();
    var t = d.toLocaleTimeString();
    /*var f = d.toLocaleDateString("en-US", options);
    document.getElementById("monfecha").innerHTML = f + " ";*/
    document.getElementById("monhora").innerHTML = t + " ";
}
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
        CargarListado(1);
    });
}
function CargarListado(Tipo, TipoR = 1) {
    ConfigTblColumns = [
        {
            "targets": [0],
            'className': 'details-control text-center',
            'orderable': false,
            'data': null,
        },
        {
            "targets": [1],
            "visible": false,
        },
        {
            "targets": [6, 11, 13, 14, 15, 16, 19, 44, 47],
            "className": 'text-center',
        },

    ];
    nodofx = {}
    var tabla = "";
    var encabezado = "";
    switch (TipoR) {
        case 1:
            tabla = "tblpo";
            encabezado = "encabezadopo";
            nodofx = {
                start: 1,
                end: 16
            }
            break;
        case 2:
            tabla = "tblinbod";
            encabezado = "encabezadoInbond";
            nodofx = {
                start: 1,
                end: 15
            }
            break;
        case 3:
            tabla = "tblotros";
            encabezado = "encabezadootros";
            break;
        default:
            break;
    }

    var Objte = {
        StrTipo: "Emb",
        TipoOpcion: Tipo,
        StrFechaInicio: $('#txtFechaInicial').val(),
        StrFechaFinal: $('#txtFechaFinal').val(),
        StrReferencia: '',
        StrTipoArribo: '',
        StrReporte: $('#txtsinfacturar').prop('checked') ? 1 : 0,
        PedEmb: $('#txtsinstatemant').prop('checked') ? 1 : 0,
        ClienteID: $('#ddlcliente').val() == null ? '' : $('#ddlcliente').val(),
    };
    if (Tipo == 2) {
        var dataBuscada = "";
        if ($('#porentry').prop('checked')) {
            dataBuscada = "Entry";
        }
        else if ($('#portrafico').prop('checked')) {
            dataBuscada = "Traffic"
        }
        if ($("#txtsearchdata").val().trim().length == 0) {
            MensajeToast("Atention", "Please enter data search for " + dataBuscada, 'warning');
            $("#txtsearchdata").focus();
            return;
        }
        if (dataBuscada == 'Entry') {
            if ($("#txtsearchdata").val().trim().includes('-')) {
                var arr = $("#txtsearchdata").val().trim().split('-');
                if (arr.length == 3) {
                    Objte.StrReferencia = arr[1].trim();
                } else {
                    MensajeToast("Atention", "Please enter a entry no valid", 'warning');
                    $("#txtsearchdata").focus();
                }
            } else {
                Objte.StrReferencia = $("#txtsearchdata").val().trim();
            }

        } else {
            Objte.StrTipoArribo = $("#txtsearchdata").val().trim();
        }
    }
    var dat = JSON.stringify(Objte);
    var data = { datos: dat };
    CargarTablaGenericaV4FxMonitorv2(JSON.stringify(data), tabla,
        '../services/Jensa.asmx/ReporteInicialDs', ConfigTblColumns,
        false, true, false, encabezado, 1, nodofx);

    const rows = document.querySelectorAll('td');
    rows.forEach((row) => {
        if (row.innerHTML.toUpperCase().includes('ACCEPTED')) {
            row.style.backgroundColor = '#9FF781';
        }
    });

}
function CargarGraficaEspacio(DataSearch) {

    if (myChartPie != undefined) {
        myChartPie.destroy();
    }
    var myContextPie = document.getElementById(
        "RadialChartID").getContext('2d');

    myChartPie = new Chart(myContextPie, {
        type: 'pie',
        data: {
            labels: [
                'UnAvalible',
                'Avalible',
            ],
            datasets: [{
                label: 'Warehouse',
                data: [30, 70],
                backgroundColor: [
                    'rgb(255, 99, 132)',
                    'rgb(54, 162, 235)',
                ],
                hoverOffset: 4
            }]
        },
        options: {
            responsive: true,
        }
    });
}
function CargarGrafica(DataSearch) {
    if (myChart != undefined) {
        myChart.destroy();
    }
    var labelsa = [];
    var PrefArr = [];
    var InbondArr = [];
    var ShipperArray = [];
    var ISFArray = [];
    if (DataSearch.length > 0) {
        var datu = JSON.stringify({
            TipoOpcion: 6,
            StrFechaInicio: $('#txtFechaInicial').val(),
            StrFechaFinal: $('#txtFechaFinal').val(),
            PedEmb: 0,
            StrReferencia: '',

        });
        var data = { datos: datu };
        var dataGa = AjaxCallSinMSJ("POST",
            "../services/Jensa.asmx/ReporteInicialDs",
            JSON.stringify(data), false);
        if (dataGa != undefined) {
            if (Object.keys(dataGa).length) {
                $.each(dataGa, function (i, item) {
                    labelsa.push(item.Usern);
                    PrefArr.push(item.PreFiles);
                    InbondArr.push(item.Inbond);
                    ShipperArray.push(item.Shipper);
                    ISFArray.push(item.ISF);
                });
            }
        }

    }
    var myContext = document.getElementById(
        "stackedChartID").getContext('2d');

    myChart = new Chart(myContext, {
        type: 'bar',
        data: {
            labels: labelsa,
            datasets: [{
                label: 'PreFile',
                backgroundColor: "#17a2b8 ",
                data: PrefArr,
                barThickness: 2,
                barPercentage: 0.5,
                padding: 5
            }, {
                label: 'Inbond',
                backgroundColor: "#dc3545",
                data: InbondArr,
                barThickness: 2,
                barPercentage: 0.5
            }, {
                label: 'Shipper',
                backgroundColor: "#ffc107",
                data: ShipperArray,
                barThickness: 2,
                barPercentage: 0.5

            },
            {
                label: 'ISF',
                backgroundColor: "#00275F",
                data: ISFArray,
                barThickness: 2,
                barPercentage: 0.5
            }
            ],
        },
        options: {
            indexAxis: 'y',
            scales: {
                x: {
                    stacked: true,
                },
                y: {
                    stacked: true
                }
            },
            responsive: true,
            padding: 5
        }
    });

}

function CargarCards(DataSearch) {
    //console.log(DataSearch);
    vPrefile = 0;
    vInbond = 0;
    vShipper = 0;
    vISF = 0;
    vInbonde = 0;
    vCros = 0;
    vInvoice = 0;
    if (DataSearch.length > 0) {
        $.each(DataSearch, function (i, item) {
            switch (item["Name Document"]) {
                case 'Pre-File':
                    vPrefile++
                    break;
                case 'Inbond':
                    vInbond++
                    break;
                case 'Shipper':
                    vShipper++
                    break;
                case 'ISF':
                    vISF++
                case 'ISF':
                    vInbonde++
                case 'ISF':
                    vCros++
                    break;
            }
            if (item["Invoice Number"].trim().length > 0) {
                vInvoice++;
            }
        });
    }
    $("#countisf").html(vISF);
    $("#countship").html(vShipper);
    $("#countinb").html(vInbond);
    $("#countpre").html(vPrefile);
    $("#countcd").html(vCros);
    $("#countinbe").html(vInbonde);
    $("#countinv").html(vInvoice);
}
function formathtml(data) {

    var htmstr = '<div class="callout callout-warning">' +
        ' <h5 class="text-warning fw-bold"><i class="icon fas fa-exclamation-triangle"></i> Atention!</h5>' +
        '   No Data available' +
        '   </div> ';
    try {

        var dat = JSON.stringify({
            TipoOpcion: 3,
            StrFechaInicio: $('#txtFechaInicial').val(),
            StrFechaFinal: $('#txtFechaFinal').val(),
            PedEmb: data.EmbarqueID,
            StrReferencia: '',

        });
        var data = { datos: dat };
        var dataAli = AjaxCallSinMSJ("POST",
            "../services/Jensa.asmx/ReporteInicialDs",
            JSON.stringify(data), false);
        if (dataAli != undefined) {
            if (Object.keys(dataAli).length) {
                if (dataAli[0].Exito == "0") {
                    htmstr = '<div class="callout callout-danger">' +
                        ' <h5 class="text-danger fw-bold"><i class="icon fas fa-ban"></i> Error!</h5>' +
                        dataAli[0].Descripcion +
                        '   </div> '
                } else {
                    htmstr = "<div class='table-responsive w-100' style='overflow-x: auto; overflow-y: auto; max-height: 130px; white-space: nowrap'>"
                    htmstr += "<table class='table w-100 cell-border  table-condensed  table-striped table-bordered'>"
                    htmstr += "<thead>"
                    htmstr += "<tr>"
                    htmstr += "<th>Export CO</th>"
                    htmstr += "<th>Origin CO</th>"
                    htmstr += "<th>HTS</th>"
                    htmstr += "<th>FTA</th>"
                    htmstr += "<th>MID</th>"
                    htmstr += "<th>Description</th>"
                    htmstr += "<th>Qty 1</th>"
                    htmstr += "<th>Value ($)</th>"
                    htmstr += "</tr></thead><tbody>"
                    $.each(dataAli, function (i, item) {
                        htmstr += "<tr>"
                        htmstr += "<td>" + item["Expor CO"] + "</td>"
                        htmstr += "<td>" + item["Origin CO"] + "</td>"
                        htmstr += "<td>" + item["HTS"] + "</td>"
                        htmstr += "<td>" + item["FTA"] + "</td>"
                        htmstr += "<td>" + item["MID"] + "</td>"
                        htmstr += "<td>" + item["Description"] + "</td>"
                        htmstr += "<td>" + item["Qty 1"] + "</td>"
                        htmstr += "<td>$ " + item["Value"] + "</td>"
                        htmstr += "</tr>"

                    });
                    htmstr += "</tbody></table></div>"
                }

            }
        }


    } catch (error) {
        htmstr = '<div class="callout callout-danger">' +
            ' <h5 class="text-danger fw-bold"><i class="icon fas fa-ban"></i> Error!</h5>' +
            error.message +
            '   </div> ';
    }
    return htmstr;
}
function AbrirDocumentos(Docid, Tipo, ModalAn = true) {
    var multipbs = ["ALL", "PRE", "CUST"];
    $('#dlltfile').val(-1).trigger('change');
    $('#docsfiles').val('');
    $("#idfilename").html('');
    $("#EntryNolbl").html('');
    $("#tbldocs").html('');
    $("#framedoc").attr('src', '');
    if (multipbs.includes(Tipo)) {
        var htmstr = '<div class="callout callout-warning">' +
            ' <h5><i class="icon fas fa-exclamation-triangle"></i> Atention!</h5>' +
            '   No Data available' +
            '   </div> ';
        $("#EntryNolbl").html(Docid);
        try {

            var dat = JSON.stringify({
                TipoOpcion: 4,
                StrFechaInicio: $('#txtFechaInicial').val(),
                StrFechaFinal: $('#txtFechaFinal').val(),
                PedEmb: 0,
                StrReferencia: Docid,
                StrPREF: Tipo

            });

            var data = { datos: dat };
            var dataDocs = AjaxCallSinMSJ("POST",
                "../services/Jensa.asmx/ReporteInicialDs",
                JSON.stringify(data), false);
            if (dataDocs != undefined) {
                if (Object.keys(dataDocs).length) {
                    if (dataDocs[0].Exito == "0") {
                        htmstr = '<div class="callout callout-danger">' +
                            ' <h5 class="text-danger fw-bold"><i class="icon fas fa-ban"></i> Error!</h5>' +
                            dataDocs[0].Descripcion +
                            '   </div> '
                    } else {
                        htmstr = "<div class='table-responsive w-100'>"
                        htmstr += "<table class='table cell-border w-100 table-condensed  table-striped table-bordered fs-6 sticky-header w-100'>"
                        htmstr += "<thead>"
                        htmstr += "<tr>"
                        htmstr += "<th>Name</th>"
                        htmstr += "<th>Type</th>"
                        htmstr += "<th>FormCode</th>"
                        htmstr += "<th>Open/Download</th>"
                        htmstr += "</tr></thead><tbody>"
                        $.each(dataDocs, function (i, item) {
                            htmstr += "<tr>"
                            htmstr += "<td>" + item["FileName"] + "</td>"
                            htmstr += "<td>" + item["DocType"] + "</td>"
                            htmstr += "<td>" + item["FormCode"] + "</td>"
                            htmstr += "<td class='text-center'><button class='btn btn-sm btn-outline-success' onclick='AbriDocumento(" + item["ID"] + ")'><span class='fas fa-file-download text-success'></span></button></td>"
                            htmstr += "</tr>"
                            $("option[value='" + item["FormCode"].replace('RBS', '') + "']").remove();
                        });
                        htmstr += "</tbody></table></div>"
                    }
                }
            }
        } catch (error) {

            htmstr = '<div class="callout callout-danger">' +
                ' <h5 class="text-danger fw-bold"><i class="icon fas fa-ban"></i> Error!</h5>' +
                error.message +
                '   </div> ';
        }
        $("#tbldocs").html(htmstr);
        if (ModalAn) {
            ComboSelect2Basicolocal('dlltfile');
            $("#modalDoc").modal('show');
        }
    } else {
        AbriDocumentoByClave(Docid, Tipo);
    }

}
function Addfile() {
    if ($('#dlltfile').val() === '-1') {
        MensajeToast("Atention", "Please select a type file", "error");
        return;
    }
    if ($('#docsfiles').val() !== "") {
        var file = $('#docsfiles')[0].files;
        getBase64(file);

    } else {
        ToastBos5("Atention", "Please select a file", "error");
    }
}
function getBase64(file) {
    var reader = new FileReader();
    // console.log(file[0]);
    reader.readAsDataURL(file[0]);
    reader.onload = function () {
        // console.log(reader.result);
        var dataselect = $('#dlltfile').select2('data');
        var typef = dataselect[0].text;
        RegistraElementoFile(GenObjFile(0, reader.result, $("#EntryNolbl").html(), $('#dlltfile').val(), file[0].name + '.pdf'));
    };
    reader.onerror = function (error) {
        console.log('Error: ', error);
    };
}
function GenObjFile(Del, B64 = null, EntryNum, Codigo, Fname) {

    var Elemento_File = {};

    Elemento_File.StrTUserAdd = datosSesion.ID;
    Elemento_File.StrDelete = Del;
    Elemento_File.StrID = 0;
    Elemento_File.Base64 = B64;
    if ($("#txtidfile").val() != "") {
        Elemento_File.StrID = $("#txtidfile").val();

    }
    if (Del == 1) {
        Elemento_File.Base64 = "N/A";
    }

    Elemento_File.FechaVigencia = Codigo;
    Elemento_File.StrCompanycode = EntryNum;
    Elemento_File.StrFname = Fname;
    return Elemento_File;
}
function RegistraElementoFile(Obj) {
    try {

        var data = { datos: JSON.stringify(Obj) };
        consumirAjax("POST", "../services/Jensa.asmx/ABM_FilesRB", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);

            if (respuesta[0].Exito == "1") {
                MensajeToast("Exito", respuesta[0].Descripcion, "success");
                $('#dlltfile').val(-1).trigger('change');
                $('#docsfiles').val('');
                $("#idfilename").html('');
                AbrirDocumentos(Obj.StrCompanycode, 'PRE', false);
                CargarListado(1);

            } else {
                MensajeToast("Error", respuesta[0].Descripcion, "error");
            }


        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
};
function AbriDocumento(IDRef) {
    $("#framedoc").attr('src', '');
    try {
        var dat = JSON.stringify({
            TipoOpcion: 5,
            StrFechaInicio: $('#txtFechaInicial').val(),
            StrFechaFinal: $('#txtFechaFinal').val(),
            PedEmb: IDRef,
            StrReferencia: '',

        });
        var data = { datos: dat };
        var dataDocsA = AjaxCallSinMSJ("POST",
            "../services/Jensa.asmx/ReporteInicialDs",
            JSON.stringify(data), false);
        if (dataDocsA != undefined) {
            if (Object.keys(dataDocsA).length) {
                console.log(dataDocsA)
                if (dataDocsA[0].Exito == "0") {
                    ToastBos5("Error", dataDocsA[0].Descripcion, "error");

                } else {
                    $.each(dataDocsA, function (i, item) {
                        var docb = item["FormContent"];
                        if (item["FormContent"].includes(',')) {
                            docb = item["FormContent"].split(',')[1];
                        }
                        $("#framedoc").attr('src', 'data:' + item["MIMEType"] + ';base64,' + docb);

                    });

                }


            }
        }


    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
        ToastBos5("Error", error.message, "error");
    }
    //
}
function AbriDocumentoByClave(Embarque, Tipo) {
    $("#framedoc").attr('src', '');
    try {
        var dat = JSON.stringify({
            TipoOpcion: 55,
            StrFechaInicio: $('#txtFechaInicial').val(),
            StrFechaFinal: $('#txtFechaFinal').val(),
            PedEmb: 0,
            StrReferencia: Embarque,
            StrPREF: Tipo
        });
        var data = { datos: dat };
        var dataDocsA = AjaxCallSinMSJ("POST",
            "../services/Jensa.asmx/ReporteInicialDs",
            JSON.stringify(data), false);
        if (dataDocsA != undefined) {
            if (Object.keys(dataDocsA).length) {
                // console.log(dataDocsA)
                if (dataDocsA[0].Exito == "0") {
                    ToastBos5("Error", dataDocsA[0].Descripcion, "error");

                } else {
                    $.each(dataDocsA, function (i, item) {
                        $("#framedocb64").attr('src', 'data:' + item["MIMEType"] + ';base64,' + item["FormContent"]);

                    });

                }
                $("#modalDocb64").modal('show');

            }
        }


    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
        ToastBos5("Error", error.message, "error");
    }
    //
}