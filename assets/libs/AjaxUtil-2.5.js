var datatableVariable;
var IdiomaG = 'es';
$(document).ready(function () {

    /*Metodos para los select2*/
    $(document).on('focus', '.select2-selection.select2-selection--single', function (e) {
        $(this).closest(".select2-container").siblings('select:enabled').select2('open');
    });
    $('select.select2').on('select2:closing', function (e) {
        $(e.target).data("select2").$selection.one('focus focusin', function (e) {
            e.stopPropagation();
        });
    });
});
function addZero(bulto) {
    let rturn = bulto;
    const bbs = parseInt(bulto, 10);

    if (bbs < 10) {
        rturn = "00" + bulto;
    }
    if (bbs < 100 && bbs >= 10) {
        rturn = "0" + bulto;
    }
    return rturn;
}
function ComboSelect2BasicolocalCargos(combo, placeolder, ValPlace) {
    $('#' + combo).select2({
        allowClear: true,
        placeholder: {
            id: ValPlace,
            text: placeolder
        },
        width: '100%',
        dropdownAutoWidth: true,
        dropdownParent: $('#ModalCharge')
    });
    $("#" + combo).val(ValPlace).trigger("change");
}
function getCookie(name) {
    var dc = document.cookie;
    var prefix = name + "=";
    var begin = dc.indexOf("; " + prefix);
    if (begin == -1) {
        begin = dc.indexOf(prefix);
        if (begin != 0) return null;
    }
    else {
        begin += 2;
        var end = document.cookie.indexOf(";", begin);
        if (end == -1) {
            end = dc.length;
        }
    }
    return decodeURI(dc.substring(begin + prefix.length, end));
}
function localStoragefn(dt) {

    return new Promise((resolve, reject) => {
        try {
            localStorage.setItem('session', JSON.stringify(dt));
            var session = localStorage.getItem('session');
            var sesion = JSON.parse(session);
            resolve(sesion);
        } catch (err) {
            console.log({
                ArchivoError: err.fileName,
                LineaError: err.lineNumber,
                MensajeError: err.message
            });
            reject();
        }
    });
};
function OpenCatalogo(Config) {
  
    $("#txturl").val(Config.Url);
    $("#actioncat").html(Config.ActionText);
    $("#CatalogoName").html(Config.Descripcion);
    $("#txtidcat").val(Config.Id);
    $("#txtexpress").val(Config.Express);
    $("#txtcombo").val(Config.Combo);
    $("#modalcatexpress").modal('show');
}

function CargarTablaGenericaV4FxOC(PostData, Tabla, Url, Configuracion,
    Seleccion, Anidada, Funcs = false, encabe = "encabezadoreporte", multiselect = 'os') {

    $('#' + Tabla + ' thead').empty();
    $('#' + Tabla + ' tbody').empty();
    $('#' + Tabla + ' tbody').attr("onclick", "").unbind("click");
    console.log(multiselect);
    var dataselection = false;
    if (Seleccion) {
        dataselection = {
            style: multiselect,
            selector: 'td:first-child'
        };
    }
    consumirAjax("POST", Url, PostData, (result) => {
        var DataResults = JSON.parse(result);
        if (DataResults) {
            if (DataResults.length > 0) {
                DataSearch = undefined;
                var col = [];
                var keys = Object.keys(DataResults);
                encabezado = "<tr>";
                for (var i = 0; i < keys.length; i++) {
                    var key = keys[i];
                    if (i == 0) {
                        var keys2 = Object.keys(DataResults[key]);
                        for (var j = 0; j < keys2.length; j++) {
                            var key2 = keys2[j];
                            var colname = { 'data': key2 };
                            encabezado += "<th>" + key2 + "</th>"
                            col.push(colname)
                        }
                    }
                }
                encabezado += "</tr>";

                $('#' + encabe).html(encabezado);
                datatableVariable = $('#' + Tabla).DataTable({
                    responsive: false,
                    destroy: true,
                    dom: 'Bftlip',
                    columns: col,
                    data: DataResults,
                    pageLength: 5,
                    autoWidth: true,
                    cache: false,
                    lengthMenu: [[5, 10, 20, 50, -1], [5, 10, 20, 50, 'All']],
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
                    columnDefs: Configuracion,
                    select: dataselection,
                    scrollCollapse: true,
                    scrollX: true,
                    scrollY: true,
                    fixedHeader: true,
                    initComplete: function (settings, json) {
                        $("#" + Tabla + "_filter").find('input').addClass("form-control form-control-sm");
                        $("#" + Tabla + "_length").find('select').addClass("form-control form-control-sm");
                        $("#" + Tabla + "_paginate").find('button').addClass('form-control form-control-sm');
                        $(".dataTables_length").addClass('collapse');
                    },
                    "createdRow": function (row, data, dataIndex) {
                        console.log(data["Real Date"]);
                        if (!data.Activa) {
                            // Verificar primero si tiene Load con el icono de calendario

                            // Verificar Real Date de manera más robusta
                            if (data["Real Date"] && data["Real Date"].toString().trim() !== "") {
                                $(row).addClass('salio');
                            }
                            else if (data.Load && data.Load.includes("fas fa-calendar-check text-success")) {
                                $(row).addClass('cargada');
                            }
                            // Verificar Cancel Load Order
                            else if (data["Cancel Load Order"] && data["Cancel Load Order"].toString().trim() !== "") {
                                $(row).addClass('cancelada');
                            }
                        }
                    }
                });

                datatableVariable.columns.adjust().draw();
                if (Anidada) {
                    $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                        var tr = $(this).closest('tr');
                        var row = datatableVariable.row(tr);
                        if (row.child.isShown()) {
                            row.child.hide();
                            tr.removeClass('shown');
                        } else {
                            row.child(formathtml(row.data())).show();
                            InitTablaStaticNested("tblinfo" + row.data().ID);

                            tr.addClass('shown');
                        }
                    });
                }
                if (Seleccion) {
                    if (multiselect == 'os') {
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
                                SetData(datatableVariable.row(this).data());
                            }
                        });
                    } else {
                        $('#' + Tabla + ' tbody').on('click', 'tr', function () {
                            datas = [];
                            if ($(this).hasClass('selected')) {
                                $(this).removeClass('selected');
                                DelData(datatableVariable.row(this).data());
                            }
                            else {
                                datas.push(datatableVariable.row($(this)).data());
                                $(this).addClass('selected');
                                SetData(datatableVariable.row(this).data());
                            }
                        });
                    }

                }
                DataSearch = DataResults;
            }
        }
        return
    });

}
function InitTablaStaticNested(Tabla) {
    var tableN = $('#' + Tabla).DataTable({
        responsive: false,
        destroy: true,
        dom: 'Bftlip',
        ordering: true,
        autoWidth: false,
        paging: false,
        pageLength: 5,
        info: false,
        autoWidth: true,
        cache: false,
        lengthMenu: [[5, 10, 20, -1], [5, 10, 20, 'All']],
        buttons: [],
        columnDefs: [
            {
                "targets": [0],
                'className': 'details-control2 text-center',
                'orderable': false,
            },
            {
                "targets": [0, 5, 6, 8, 9],
                'className': 'text-center',
                'orderable': false,
            },
            {
                "targets": [7],
                "visible": false,
            },
        ],
        // select: dataselection,
        scrollCollapse: true,
        scrollX: true,
        scrollY: true,
        fixedHeader: true,

    });
    $('#' + Tabla + ' tbody').on('click', 'td.details-control2', function () {
        var tr = $(this).closest('tr');
        var row = tableN.row(tr);
        if (row.child.isShown()) {
            row.child.hide();
            tr.removeClass('shown');
        } else {
            row.child(DataMercancia(row.data())).show();
            InitTablaStaticNestedGrup("tblPart" + row.data()[1].replace('/', ''))
            tr.addClass('shown');
        }
    });
}
function InitTablaStaticNestedGrup(Tabla) {
    var tableNG = $('#' + Tabla).DataTable({
        responsive: true,
        destroy: true,
        dom: 'BRfrtlip',
        ordering: true,
        info: false,
        autoWidth: false,
        paging: false,
        scrollCollapse: true,
        scrollX: true,
        scrollY: true,
        fixedHeader: true,
        lengthMenu: [[5, 10, 20, -1], [5, 10, 20, 'All']],
        buttons: [],
        columnDefs: [
            {
                "targets": [2, 3],
                'className': 'text-center',
                'orderable': false,
            },
        ],
        "order": [[0, 'asc']],
    });
}
function habilitarControlesDiv(idDiv, habilitar) {
    // Selecciona el div por su ID y luego todos los controles dentro de él
    $('#' + idDiv).find('input, textarea, select, button').each(function () {
        // Habilita o deshabilita según el parámetro
        $(this).prop('disabled', !habilitar);
    });
}
function setRequeridosDiv(idDiv, sonRequeridos, selector = '') {
    const controles = selector
        ? $('#' + idDiv).find('input, textarea, select').filter(selector)
        : $('#' + idDiv).find('input, textarea, select');

    controles.each(function () {
        $(this).prop('required', sonRequeridos);
    });
}
function habilitatooltipsv5() {
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'))
    var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl)
    })
}
function DateSqlISO(DateSql) {
    const fecha = new Date(parseFloat(DateSql.replace('/', '').split('(')[1].split(')')[0]));

    return fecha.toISOString().split('T')[0] + ' ' + fecha.toString().split(' ')[4].substring(0, 5);;
}
function DateOnlySqlISO(DateSql) {
    const fecha = new Date(parseFloat(DateSql.replace('/', '').split('(')[1].split(')')[0]));
    return fecha.toISOString().split('T')[0];;
}
function solonumeroscss() {
    $(".solonumeros").keydown(function (e) {
        if ($.inArray(e.keyCode, [46, 8, 9, 27, 13, 110, 190]) !== -1 ||
            (e.keyCode === 65 && (e.ctrlKey === true || e.metaKey === true)) ||
            (e.keyCode >= 35 && e.keyCode <= 40)) {
            return;
        }
        if ((e.shiftKey || (e.keyCode < 48 || e.keyCode > 57)) && (e.keyCode < 96 || e.keyCode > 105)) {
            e.preventDefault();
        }
    });
}
function CargarTablaNotificaciones(PostData, Tabla, Url, Configuracion, Seleccion, Anidada, Funcs = false) {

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
    DataResults = AjaxCallSinMSJ('POST', Url, PostData, false, false);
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
                        encabezado += "<th>" + key2 + "</th>"
                        col.push(colname)
                    }
                }
            }
            encabezado += "</tr>";

            $('#encabezadoreporte').html(encabezado);
            var datatableVariable = $('#' + Tabla).DataTable({
                responsive: true,
                destroy: true,
                dom: 'BRfrtlip',
                columns: col,
                data: DataResults,
                pageLength: 10,
                ordering: true,
                autoWidth: false,
                cache: false,
                lengthMenu: [[10, 20, 50, -1], [10, 10, 50, 'Todos']],
                buttons: [
                    {
                        extend: 'collection',
                        text: '<span class="fas fa-download"></span> Exportar',
                        className: "cust",
                        buttons: [
                            {
                                extend: 'copyHtml5',
                                text: '<span class="fa fa-clone"></span> Copiar',
                                titleAttr: 'Copiar',
                                className: "copiar",
                            },
                            {
                                extend: 'excelHtml5',
                                text: '<span class="fas fa-file-excel"></span> Exportar a Excel',
                                titleAttr: "Exportar a Excel",
                                message: "Exportar a Excel",
                                title: "Reporte_Ctos",
                                className: "excel",
                            },
                        ],
                    }],
                columnDefs: Configuracion,
                select: dataselection,
            });
            datatableVariable.columns.adjust().draw();

            /*    $('#' + Tabla + ' tr').on('contextmenu', function(e) {
      
                    var top = e.pageY - 10;
                    var left = e.pageX - 10;
                    
                    $("#context-menu").css({
                      display: "block",
                      top: top,
                      left: left
                    });
                    
                    return false;
                    
                  }).on("click", function() {
                  
                    $("context-menu").hide();
                    
                  });
                  
                  $("#context-menu a").on("click", function() {
                  
                    $(this).parent().hide();
                    
                  });*/

            if (Anidada) {
                $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                    var tr = $(this).closest('tr');
                    var row = datatableVariable.row(tr);

                    if (row.child.isShown()) {
                        // This row is already open - close it
                        row.child.hide();
                        tr.removeClass('shown');
                    } else {
                        // Open this row
                        row.child(formathtml(row.data())).show();
                        if (Funcs) {
                            IniciarTablaCove(row.data());
                        }
                        tr.addClass('shown');

                    }
                });

                // Handle click on "Expand All" button
                $('#btn-show-all-children').on('click', function () {
                    // Enumerate all rows
                    datatableVariable.rows().every(function () {
                        // If row has details collapsed
                        if (!this.child.isShown()) {
                            // Open this row
                            this.child(formathtml(this.data())).show();
                            $(this.node()).addClass('shown');
                        }
                    });
                });

                // Handle click on "Collapse All" button
                $('#btn-hide-all-children').on('click', function () {
                    // Enumerate all rows
                    datatableVariable.rows().every(function () {
                        // If row has details expanded
                        if (this.child.isShown()) {
                            // Collapse row details
                            this.child.hide();
                            $(this.node()).removeClass('shown');
                        }
                    });
                });
            }
            if (Seleccion) {
                $('#' + Tabla + ' tbody').on('click', 'tr', function (e) {
                    datas = [];
                    if ($(this).hasClass('selected')) {
                        $(this).removeClass('selected');
                    }
                    else {
                        datas.push(datatableVariable.row($(this)).data());
                        datatableVariable.$('tr.selected').removeClass('selected');
                        $(this).addClass('selected');
                    }
                });
                /*               $('#' + Tabla + ' tbody > tr').on('click', function (e) {
                                   var tr = datatableVariable.row($(this)).data();
                                   console.log(tr.LEIDA);
                                   if (tr.LEIDA) {
                                       $("#actionRealiza").html("<span class='fas fa-eye-slash text-danger'></span> Marcar como No Leida");
                                       $("#actionRealiza").attr("id", tr.Id+"_"+0);
                                   } else{
                                       $("#actionRealiza").html("<span class='fas fa-eye text-success'></span> Marcar como Leida");
                                       $("#actionRealiza").attr("id", tr.Id+"_"+1);
                                   }
                                   var top = e.pageY - 10;
                                   var left = e.pageX - 10;
                                   if($(e.target).hasClass('mmui')){
                                       $("context-menu").hide();
                                       $("#context-menu").css({
                                           display: "block",
                                           top: top,
                                           left: left
                                       });
                                   } 
                                   return false;
                               }).on("click", function () {
                                   $("context-menu").hide();
                               });
                               $("#context-menu a").on("click", function () {
                                   $(this).parent().hide();
                                   console.log($(this).attr('id'));
                               });
               */
            }
        }
    }
}
function MensajeToast(encabezado, body, icon) {
    Swal.fire({
        title: encabezado,
        html: body,
        timer: 3000,
        toast: true,
        icon: icon,
        timerProgressBar: false,
        position: 'top-right',
        showCancelButton: false,
        showConfirmButton: false,
        customClass: {
            popup: 'colored-toast',
        },
    })
}/*
const removeAccents = (str) => {
    return str.normalize("NFD").replace(/[\u0300-\u036f]/g, "");
}*/
function CambiarIdioma(To) {
    if (To == "en") {

        $('#atrans').html("<img src='assets/img/usa.png' width='20' height='20' alt='en'> En ");
        $('#atrans').attr('href', "javascript:CambiarIdioma('es');");
        translator.lang("en");
    } else {
        $('#atrans').html("<img src='assets/img/mex.png' width='20' height='20' alt='es'> Esp ");
        $('#atrans').attr('href', "javascript:CambiarIdioma('en');");
        translator.lang("es");
    }
    //console.log(translator);
}
function IniciarIdioma() {
    translator = $('body').translate({ lang: "en", t: dict });
    var Ubicacion = function () {
        var aux = null;
        if (navigator.geolocation) {
            navigator.geolocation.getCurrentPosition(setpos);
            function setpos(position) {
                $.ajax({
                    url: "https://maps.googleapis.com/maps/api/geocode/json?latlng="
                        + position.coords.latitude + "," + position.coords.longitude + "&sensor=true&key=AIzaSyC9aI01fqAnkNzAH2gkx5ANziLfRpWLcwY",
                    type: "GET",
                    dataType: 'json',
                    cache: false,
                    success: function (response) {
                        //console.log(response.results[0].formatted_address);
                        $('#txtubicacion').val(response.results[0].formatted_address);
                        if (removeAccents(response.results[0].formatted_address).toUpperCase().includes('MEX')) {
                            translator = $('body').translate({ lang: "es", t: dict });
                            $('#atrans').html("<img src='assets/img/mex.png' width='20' height='20' alt='es'> Esp ");
                            $('#atrans').attr('href', "javascript:CambiarIdioma('en');");
                        } else {
                            translator = $('body').translate({ lang: "en", t: dict });
                            $('#atrans').html("<img src='assets/img/usa.png' width='20' height='20' alt='en'> En ");
                            $('#atrans').attr('href', "javascript:CambiarIdioma('es');");
                        }
                    }
                });
            }
        } else {
            console.log("Geolocation is not supported by this browser.");
        }
        return aux;
    }();
}
function CambiarIdiomaint(To) {
    if (To == "en") {

        $('#atrans').html("<img src='../assets/img/usa.png' width='20' height='20' alt='en'> En ");
        $('#atrans').attr('href', "javascript:CambiarIdiomaint('es');");
        IdiomaG = "en";
        translator.lang("en");
    } else {
        $('#atrans').html("<img src='../assets/img/mex.png' width='20' height='20' alt='es'> Esp ");
        $('#atrans').attr('href', "javascript:CambiarIdiomaint('en');");
        IdiomaG = "es";
        translator.lang("es");
    }
    //console.log(translator);
}
function IniciarIdiomaint() {
    translator = $('body').translate({ lang: "en", t: dict });
    var Ubicacion = function () {
        var aux = null;
        if (navigator.geolocation) {
            navigator.geolocation.getCurrentPosition(setpos);
            function setpos(position) {
                $.ajax({
                    url: "https://maps.googleapis.com/maps/api/geocode/json?latlng="
                        + position.coords.latitude + "," + position.coords.longitude + "&sensor=true&key=AIzaSyCXAD2UmNkYiF7eT39LxZLWUxb5OGCTaPQ",
                    type: "GET",
                    dataType: 'json',
                    cache: false,
                    success: function (response) {
                        //console.log(response.results[0].formatted_address);
                        $('#txtubicacion').val(response.results[0].formatted_address);
                        if (removeAccents(response.results[0].formatted_address).toUpperCase().includes('MEX')) {
                            translator = $('body').translate({ lang: "es", t: dict });
                            $('#atrans').html("<img src='../assets/img/mex.png' width='20' height='20' alt='es'> Esp ");
                            $('#atrans').attr('href', "javascript:CambiarIdiomaint('en');");
                            IdiomaG = "es";
                        } else {
                            translator = $('body').translate({ lang: "en", t: dict });
                            $('#atrans').html("<img src='../assets/img/usa.png' width='20' height='20' alt='en'> En ");
                            $('#atrans').attr('href', "javascript:CambiarIdiomaint('es');");
                            IdiomaG = "en";
                        }
                    }
                });
            }
        } else {
            console.log("Geolocation is not supported by this browser.");
        }
        return aux;
    }();
}
function ToastBos5(encabezado, body, icon) {
    const toastLive = document.getElementById('liveToast')
    const toast = new bootstrap.Toast(toastLive)
    var classicon = "";
    var classborder = "";
    var classentoast = "";
    switch (icon) {
        case "error":
            classicon = "fas fa-times text-danger";
            classborder = "border-danger";
            classentoast = "border-bottom border-danger";
            break;
        case "success":
            classicon = "fas fa-check-circle text-success";
            classborder = "border-success";
            classentoast = "border-bottom border-success";
            break;
        case "info":
            classicon = "fas fa-info-circle text-info";
            classborder = "border-info";
            classentoast = "border-bottom border-info";
            break;
        case "warning":
            classicon = "	fas fa-exclamation-triangle text-warning";
            classborder = "border-warning";
            classentoast = "border-bottom border-warning";
            break;
        case "question":
            classicon = "fas fa-question-circle text-dark";
            classborder = "border-dark";
            classentoast = "border-bottom border-dark";
            break;
        case "primary":
            classicon = "fas fa-eye text-primary";
            classborder = "border-primary";
            classentoast = "border-bottom border-primary";
            break;
        case "notification":
            classicon = "fas fa-bell text-secondary";
            classborder = "border-secondary";
            classentoast = "border-bottom border-secondary";
            break;
        default:
    }
    $("#encabezadomsj").removeClass("border-bottom border-primary border-sucess border-danger" +
        " border-warning border-info border-warning border-secondary");
    $("#encabezadomsj").addClass(classentoast);
    $("#liveToast").removeClass("border-primary border-sucess border-danger" +
        " border-warning border-info border-warning border-secondary");
    $("#liveToast").addClass(classborder);

    $("#iconnot").removeClass();
    $("#iconnot").addClass(classicon);
    $("#encabezadotaast").html(encabezado);
    $("#messajetast").html(body);

    toast.show()
}
function CargandoMsj() {
    $("#cargandomodal").modal("show");
}
function CerrarMsjCargando() {
    $("#cargandomodal").modal("hide");
}
/*function ConfirmaError(Descripcion, url="") {
    Swal.fire({
        title: 'Atencion',
        text: Descripcion,
        icon: 'error',
        showDenyButton: false,
        showCancelButton: false,
        confirmButtonText: 'Ok',
        allowOutsideClick: false,
        denyButtonText: 'No',
    }).then((result) => {
        if (result.isConfirmed) {
            if (url === "") {
                window.history.go(-1);
            } else {
                window.location.href = url;
            }            
        }
    })
}*/

var getUrlParameter = function getUrlParameter(sParam) {
    var sPageURL = window.location.search.substring(1),
        sURLVariables = sPageURL.split('&'),
        sParameterName,
        i;

    for (i = 0; i < sURLVariables.length; i++) {
        sParameterName = sURLVariables[i].split('=');

        if (sParameterName[0] === sParam) {
            return sParameterName[1] === undefined ? true : decodeURIComponent(sParameterName[1]);
        }
    }
};
function IniciarFiltros(txt, lista) {
    $("#" + txt).on("keyup", function () {
        var value = $(this).val().toLowerCase();
        $("#" + lista + " li").filter(function () {
            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
        });
    });
}
var getUrlParameter = function getUrlParameter(sParam) {
    var sPageURL = window.location.search.substring(1),
        sURLVariables = sPageURL.split('&'),
        sParameterName,
        i;

    for (i = 0; i < sURLVariables.length; i++) {
        sParameterName = sURLVariables[i].split('=');

        if (sParameterName[0] === sParam) {
            return sParameterName[1] === undefined ? true : decodeURIComponent(sParameterName[1]);
        }
    }
};
function getUrlVars() {
    var vars = [], hash;
    var hashes = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
    for (var i = 0; i < hashes.length; i++) {
        hash = hashes[i].split('=');
        vars.push(hash[0]);
        vars[hash[0]] = hash[1];
    }
    return vars;
}
function getParameterByName(name, url = window.location.href) {
    name = name.replace(/[\[\]]/g, '\\$&');
    var regex = new RegExp('[?&]' + name + '(=([^&#]*)|&|#|$)'),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, ' '));
}

function ValidarHayArchivoCargado(InputID, NombreDato, MSJ) {
    var HAY = true;
    if (document.getElementById(InputID).files.length == 0) {
        HAY = false;
        if (MSJ) {
            MensajeToast("Atencion!", "No se ha cargado el archivo </b>" + NombreDato + "</b>", 'warning');
        }
    }
    return HAY;
}

function cargartablainformativa(Columnas, PostData, Tabla) {
    $.ajax({
        type: "POST",
        url: Url,
        contentType: "application/json; charset=utf-8",
        data: PostData,
        dataType: "json",
        success: function (dat) {
            datatableVariable = $('#' + Tabla).DataTable({
                responsive: true,
                destroy: true,
                data: $.parseJSON(dat.d),
                columns: Columnas
            });
            return true;
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            MensajeToast(errorThrown, "Error: " + textStatus, "error");
        }
    });
}
function InitTablaStatic(Tabla) {
    var table = $('#' + Tabla).DataTable({
        responsive: true,
        destroy: true,
        //data: DataResults,
        dom: 'BRfrtlip',
        ordering: true,
        autoWidth: false,
        lengthMenu: [[5, 10, 20, -1], [5, 10, 20, 'Todos']],
        buttons: [
            {
                extend: 'collection',
                text: '<span class="fa fa-download"></span> Exportar',
                className: "cust",
                buttons: [
                    {
                        extend: 'copyHtml5',
                        text: '<span class="fa fa-clone"></span> Copiar',
                        titleAttr: 'Copiar',
                        className: "copiar",
                    },
                    {
                        extend: 'excelHtml5',
                        text: '<span class="fas fa-file-excel"></span> Reporte ',
                        titleAttr: "Exportar a Excel",
                        message: "Exportar a Excel",
                        title: "Reporte",
                        className: "excel",
                    },
                ],
            }],
    });
}
function AjaxCall(Type, URL, DATA) {
    var datareturn = [];
    $.ajax({
        type: Type,
        url: URL,
        contentType: "application/json; charset=utf-8",
        data: DATA,
        dataType: "json",
        async: false,
        success: function (dat) {
            data = $.parseJSON(dat.d);
            if (data.length > 0) {
                datareturn = data;
            } else {
                console.log('Sin Informacion que regresar');
                MensajeToast("Atencion!", 'Sin Informacion que regresar', "error");
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            console.log("Error" + textStatus);
            MensajeToast(errorThrown, "Error" + textStatus, "error");
        }
    });
    if (datareturn.length > 0) {
        return datareturn;
    }
}
function AbrirModalDrag() {
    $("<div>This is  content</div>")
        .dialog({
            "title": "This is dialog title",
            "buttons": { "OK": function () { $(this).dialog("close"); } }
        })
        .dialogExtend({
            "closable": true,
            "maximizable": true,
            "minimizable": true,
            "collapsable": true,
            "dblclick": "collapse",
            "titlebar": "transparent",
            "minimizeLocation": "right",
            "icons": {
                "close": "ui-icon-circle-close",
                "maximize": "ui-icon-circle-plus",
                "minimize": "ui-icon-circle-minus",
                "collapse": "ui-icon-triangle-1-s",
                "restore": "ui-icon-bullet"
            },
            "load": function (evt, dlg) { alert(evt.type); },
            "beforeCollapse": function (evt, dlg) { alert(evt.type); },
            "beforeMaximize": function (evt, dlg) { alert(evt.type); },
            "beforeMinimize": function (evt, dlg) { alert(evt.type); },
            "beforeRestore": function (evt, dlg) { alert(evt.type); },
            "collapse": function (evt, dlg) { alert(evt.type); },
            "maximize": function (evt, dlg) { alert(evt.type); },
            "minimize": function (evt, dlg) { alert(evt.type); },
            "restore": function (evt, dlg) { alert(evt.type); }
        });

}

function GetTipoCambioAPI() {
    var datareturn;
    $.ajax({
        url: 'https://www.banxico.org.mx/SieAPIRest/service/v1/series/SF43784,SF43787/datos/oportuno?token=934cfdfe85b478caeb9f2e2702b854b404afc1f103946d1c185a2e0135c3fb40',
        jsonp: 'callback',
        dataType: 'jsonp', //Se utiliza JSONP para realizar la consulta cross-site
        success: function (response) {
            var series = response.bmx.series;

            //Se carga una tabla con los registros obtenidos
            for (var i in series) {
                var serie = series[i];
                if (serie.idSerie == "SF43784") {
                    /*Venta*/
                    $("#ventalbl").html(serie.datos[0].dato);
                } else {
                    /*Compra*/
                    //$("#compralbl").html(serie.datos[0].dato);

                }
            }
        }
    });
    return datareturn;
}
function AjaxCallSinMSJ(Type, URL, DATA, Msj, Wjson, CompleteR = false, Asc = false) {
    var datareturn = [];
    $.ajax({
        type: Type,
        url: URL,
        contentType: "application/json; charset=utf-8",
        data: DATA,
        dataType: "json",
        async: Asc,
        cache: false,
        beforeSend: function () {
            showLoader();
        },
        complete: function () {
            hideLoader();
        },
        success: function (dat) {

            if (Wjson) {
                data = $.parseJSON(dat.d);
                if (data.Response.length > 0) {
                    datareturn = data.Response;
                } else {
                    if (Msj) {
                        MensajeToast("Atencion!", 'Sin Informacion que regresar', "error");
                    }
                }
            }
            else if (CompleteR) {
                data = dat.d;
                if (data.length > 0) {
                    datareturn = data;
                } else {
                    if (Msj) {
                        MensajeToast("Atencion!", 'Sin Informacion que regresar', "error");
                    }
                }
            } else {
                data = $.parseJSON(dat.d);
                if (data.length > 0) {
                    datareturn = data;
                } else {
                    if (Msj) {
                        MensajeToast("Atencion!", 'Sin Informacion que regresar', "error");
                    }
                }
            }

        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            console.log("Error" + textStatus);
            MensajeToast(errorThrown, "Error" + textStatus, "error");
            hideLoader();
        }
    });
    if (datareturn.length > 0) {
        hideLoader();
        return datareturn;

    }
}
function SerH(Type, URL, DATA) {

    Data1 = AjaxCallSinMSJ(Type, URL, DATA, false, false, true);
    if (Data1 != undefined) {
        if (Data1.length > 0) {
            Data2 = $.parseJSON(Data1);
            Data3 = $.parseJSON(Data2.d);
            return Data3
        }
        else {
            return "";
        }
    } else {
        return "";
    }

}
function AjaxCallJsonP(Type, URL, DATA, Msj, Asc = false) {
    var datareturn = [];
    $.ajax({
        type: Type,
        url: URL,
        contentType: "application/json; charset=utf-8",
        jsonp: 'callback',
        data: DATA,
        dataType: "jsonp",
        async: Asc,
        cache: false,
        success: function (response) {
            console.log(response);
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            console.log("Error" + textStatus);
            MensajeToast(errorThrown, "Error" + textStatus, "error");
        }
    });
    if (datareturn.length > 0) {
        return datareturn;
    }
}
function ValidaCampo(tipo, control, campo) {
    $('#' + control).removeClass('errorvalidacion');
    corecto = true;
    mensaje = "";
    switch (tipo) {
        case 'text':
            if ($('#' + control).val().length == 0) { corecto = false, mensaje = campo + " Can not be empty" }
            break;
        case 'select':
            if (($('#' + control).val() < 0) || ($('#' + control).val() == null)) { corecto = false, mensaje = "Plase select a: " + campo }
            break;
        case 'number':
            if ($('#' + control).val().length == 0) { corecto = false, mensaje = campo + " Can not be empty" }
            break;
        case 'email':
            if ($('#' + control).val().length == 0) { corecto = false, mensaje = campo + " Can not be empty" }
            break;
        case 'textarea':
            if ($('#' + control).val().length == 0) { corecto = false, mensaje = campo + " Can not be empty" }
            break;
        default:
            break;
    }
    if (!corecto) {
        MensajeToast("Atencion!", mensaje, "warning");
        $('#' + control).focus();
        $('#' + control).addClass('errorvalidacion');

    }
    return corecto;
}
function Validacion(contenedor) {
    cumplido = true;
    $("#" + contenedor + " input").each(function () {
        if ($(this).attr('required') == "required") {
            if ($(this).attr('type') == 'text') {
                if (!ValidaCampo('text', $(this).attr('id'), $(this).attr('name'))) { cumplido = false; return cumplido; }
            }
            else if ($(this).attr('type') == 'number') {
                if (!ValidaCampo('text', $(this).attr('id'), $(this).attr('name'))) { cumplido = false; return cumplido; }
            }
            else if ($(this).attr('type') == 'email') {
                if (!ValidaCampo('text', $(this).attr('id'), $(this).attr('name'))) { cumplido = false; return cumplido; }
            }
            else if ($(this).attr('data-type') == 'datepicker') {
                if (!ValidaCampo('text', $(this).attr('id'), $(this).attr('name'))) { cumplido = false; return cumplido; }
            }
        }
    });
    $("#" + contenedor + " select").each(function () {
        if ($(this).attr('required') == "required") {
            if (!ValidaCampo('select', $(this).attr('id'), $(this).attr('name'))) { cumplido = false; return cumplido; }
        }
    });
    $("#" + contenedor + " textarea").each(function () {
        if ($(this).attr('required') == "required") {
            if (!ValidaCampo('textarea', $(this).attr('id'), $(this).attr('name'))) { cumplido = false; return cumplido; }
        }
    });
    return cumplido;
}
function SetDataHTMLResults(URL, controlname) {
    $.ajax({
        type: "POST",
        url: URL,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (dat) {
            $('#' + controlname).html(dat.d);
            iniciartooltips();
            $("#divload").css('display', 'none');
        }
    });
}
function CargaFiles(formData, URL) {
    var datareturn = [];
    $.ajax({
        type: "POST",
        url: URL,
        data: formData,
        async: false,
        cache: false,
        contentType: false,
        processData: false,
        success: function (data) {
            if (data.length > 0) {
                datareturn = data;
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            MensajeToast(errorThrown, "Error" + textStatus, "error");
        }
    });
    if (datareturn.length > 0) {
        return datareturn;
    }
}
function ComboSelect2Basico(combo, placeolder, url) {
    $('#' + combo).select2({
        placeholder: {
            id: '-1',
            text: placeolder
        },
        allowClear: true,
        selectOnClose: true,
        ajax: {
            type: "POST",
            url: url,
            contentType: "application/json; charset=utf-8",
            dataType: 'json'
        }
    });
}
function ComboSelect2Basicolocal(combo, placeolder, ValPlace) {
    $('#' + combo).select2({
        placeholder: {
            id: ValPlace,
            text: placeolder
        },
        allowClear: true,
        selectOnClose: true,
        width: '100%',
        dropdownAutoWidth: true,
    });
    $("#" + combo).val(-1).trigger("change");
}
function ComboSelectAvance(combo, placeolder, url, datas) {
    $('#' + combo).select2({
        allowClear: true,
        selectOnClose: true,
        ajax: {
            type: "POST",
            url: url,
            data: datas,
            contentType: "application/json; charset=utf-8",
            dataType: 'json',
            results: function (data) {
                //console.log(data)
            }
        },
        placeholder: {
            id: '-1',
            text: placeolder
        },
    });
}
function ComboSelectAvanceV2(combo, placeolder, url, datas) {
    FillComboHtml(combo, url, datas)
    $("#" + combo).select2({
        selectOnClose: true,
        placeholder: {
            'id': '-1',
            'text': placeolder,
            'width': '100%',
        },
        width: '100%',
        dropdownAutoWidth: true,
    });
    $("#" + combo).val("-1").trigger("change");
}
function ComboSelectAvanceV4(combo, placeolder, valplceholder, url, catalogo, valor, texto, campo, validacion,
    padre = '', agrupado = '', ands = '') {

    FillComboHtmlv3(combo, url, catalogo, valor, texto, campo, validacion, agrupado, ands);

    var $select = $("#" + combo);
    var config = {
        selectOnClose: true,
        allowClear: true,
        placeholder: {
            'id': valplceholder,
            'text': placeolder,
            'width': '100%',
        },
        width: '100%',
        dropdownAutoWidth: true,
    };

    // Si no se especificó padre, buscar automáticamente si está dentro de un modal
    if (!padre || padre.length === 0) {
        var modalParent = $select.closest('.modal');
        if (modalParent.length) {
            config.dropdownParent = modalParent;
            console.log('Auto-asignado dropdownParent para ' + combo + ' al modal:', modalParent.attr('id'));
        }
    } else {
        config.dropdownParent = $('#' + padre);
    }

    var sel = $select.select2(config);
    $select.val(valplceholder).trigger("change");
}
function ComboSelectAvanceVAg4(combo, placeolder, valplceholder, url, catalogo, valor, texto, agrupado) {
    FillComboHtmlv3Ag(combo, url, catalogo, valor, texto, agrupado)
    $("#" + combo).select2({
        selectOnClose: true,
        placeholder: {
            'id': valplceholder,
            'text': placeolder,
            'width': '100%',
        },
        width: '100%',
        dropdownAutoWidth: true,
    });
    $("#" + combo).val(valplceholder).trigger("change");
}
function LlenarComboAutoComplete(combo, placeolder, url, catalogo, valor, texto) {
    $('#' + combo).select2({
        placeholder: placeolder,
        minimumInputLength: 1,
        allowClear: true,
        quietMillis: 50,
        selectOnClose: true,
        ajax: {
            type: "POST",
            url: url,
            contentType: "application/json; charset=utf-8",
            data: function (term, page) {
                return JSON.stringify({
                    search: term,
                    page_limit: 10,
                    apend: {
                        cat: catalogo,
                        val: valor,
                        text: texto
                    }
                });
            },
            processResults: function (data) {
                dataresult = $.parseJSON(data.d)
                var myResults = [];
                $.each(dataresult, function (index, item) {
                    myResults.push({
                        'id': item.ID,
                        'text': item.Nombre
                    });

                });
                return {
                    results: myResults
                };
                function formatCustom(state) {
                    return $(
                        '<div><div>' + state.text + '</div><div class="foo">'
                        + $(state.element).attr('data-foo')
                        + '</div></div>'
                    );
                }
            }

        }
    });
}
function FillComboHtml(controlname, URL, Data) {
    $.ajax({
        type: "POST",
        url: URL,
        data: Data,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,
        success: function (dat) {
            $('#' + controlname).html(dat.d);
        }
    });
}
function FillComboHtmlv3(controlname, URL, catalogo, valor, texto, campo, validacion, agrupado = '', ands = '') {
    var dat = JSON.stringify({
        Catalogo: catalogo,
        Value: valor,
        Text: texto,
        Validacion: validacion,
        Validacionfield: campo,
        agrupado: agrupado,
        ands: ands,
    })
    $.ajax({
        type: "POST",
        url: URL,
        data: dat,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,
        success: function (dat) {
            $('#' + controlname).html(dat.d);
        }
    });
}
function FillComboHtmlv3Ag(controlname, URL, catalogo, valor, texto, agrupado) {
    var dat = JSON.stringify({

        tabla: catalogo,
        value: valor,
        text: texto,
        agrupado: agrupado,

    })
    $.ajax({
        type: "POST",
        url: URL,
        data: dat,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,
        success: function (dat) {
            $('#' + controlname).html(dat.d);
        }
    });
}
function Limpiar(contenedor) {
    $("#" + contenedor + " input").each(function () {
        if ($(this).attr('type') == 'text' || $(this).attr('type') == 'email' || $(this).attr('type') == 'number') {
            $(this).val("");
        }
    });
    $("#" + contenedor + " select").each(function () {
        $(this).val("-1").trigger("change");
    });
    $("#" + contenedor + " textarea").each(function () {
        $(this).val("");
    });
}
function DesbloqueoBloqueo(desbloquear, contenedor) {
    if (!desbloquear) {
        $("#" + contenedor + " input").each(function () {
            if ($(this).attr('type') == 'text' || $(this).attr('type') == 'email' || $(this).attr('type') == 'number' || $(this).attr('type') == 'tel') {
                $(this).attr('readonly', true);
            }
            if ($(this).attr('type') == 'checkbox') {
                $(this).attr('disabled', true);
            }

        });
        $("#" + contenedor + " select").each(function () {
            $(this).attr('disabled', true);
        });
        $("#" + contenedor + " textarea").each(function () {
            $(this).attr('readonly', true);
        });
    } else {
        $("#" + contenedor + " input").each(function () {
            if ($(this).attr('type') == 'text' || $(this).attr('type') == 'email' || $(this).attr('type') == 'number') {
                $(this).removeAttr('readonly');
            }
            if ($(this).attr('type') == 'checkbox') {
                $(this).attr('disabled', false);
            }
        });
        $("#" + contenedor + " select").each(function () {
            $(this).attr('disabled', false);
        });
        $("#" + contenedor + " textarea").each(function () {
            $(this).removeAttr('readonly');
        });
    }
}
function formatDate(da) {
    var ff = new Date(da);
    var monthNames = [
        "Enero", "Febrero", "Marzo",
        "Abril", "Mayo", "Junio", "Julio",
        "Augosto", "Septiembre", "Octubre",
        "Noviembre", "Deciembre"
    ];
    var day = ff.getDate();
    var monthIndex = ff.getMonth();
    var year = ff.getFullYear();
    var hora = ff.getHours();
    var min = ff.getMinutes();
    return day + ' ' + monthNames[monthIndex] + ' ' + year + ' ' + addzerohormin(hora) + ':' + addzerohormin(min);
}
function addzerohormin(num) {
    if (num < 10) {
        return '0' + num;
    } else {
        return num;
    }
}
/*estos metodo solo funciona con bootbox*/
function AbrirDialogoCargando(titulo, texto) {

    var dialog = bootbox.dialog({
        title: titulo,
        message: '<p><i class="fa fa-spin fa-spinner"></i> ' + texto + '...</p>',
        closeButton: false
    });
    return dialog;
}
function DialogoInformativo(titulo, html, animacion) {
    bootbox.alert({
        title: titulo,
        message: html,
        className: animacion
    });
}
/*fin bootbox*/
function solonumeros(txt) {
    $("#" + txt).keydown(function (e) {
        if ($.inArray(e.keyCode, [46, 8, 9, 27, 13, 110, 190]) !== -1 ||
            (e.keyCode === 65 && (e.ctrlKey === true || e.metaKey === true)) ||
            (e.keyCode >= 35 && e.keyCode <= 40)) {
            return;
        }
        if ((e.shiftKey || (e.keyCode < 48 || e.keyCode > 57)) && (e.keyCode < 96 || e.keyCode > 105)) {
            e.preventDefault();
        }
    });
}
function IniciarFechaHora(control, tipo) {
    if (tipo == 'fecha') {
        $('#' + control).datepicker({
            autoclose: true
        });
    } else {
        $('#' + control).timepicker({
            showInputs: false
        });
    }
}
function IniciaSelect2Simple(control, placeholder) {
    $('#' + control).select2({
        placeholder: {
            'id': '-1',
            'text': placeholder,
            'width': '100%',
        },
        //allowClear: true,
        selectOnClose: true,
        width: '100%',
        dropdownAutoWidth: true
    });

    $("#" + control).val("-1").trigger("change");
}
function SetDataPicker(control, ancho) {
    $('#' + control).datepicker({
        uiLibrary: 'bootstrap4',
        format: 'dd/mm/yyyy',
        width: ancho,
        autoclose: true,
        startDate: '-3d',
    });
}
function GenerarCurpRFC(Nombre, Apaterno, Amaterno, Fecha, Estado, Genero, Tipo) {
    ano = Number(Fecha.slice(6, 10));
    var CURP = [];
    CURP[0] = Apaterno.charAt(0).toUpperCase();
    CURP[1] = Apaterno.slice(1).replace(/\a\e\i\o\u/gi, "").charAt(0).toUpperCase();
    CURP[2] = Amaterno.charAt(0).toUpperCase();
    CURP[3] = Nombre.charAt(0).toUpperCase();
    CURP[4] = ano.toString().slice(2);
    CURP[5] = Fecha.slice(3, 5);
    CURP[6] = Fecha.slice(0, 2);
    if (Tipo == "CURP") {
        CURP[7] = Genero.toUpperCase();
        CURP[8] = Estado
        CURP[9] = Apaterno.slice(1).replace(/[aeiou]/gi, "").charAt(0).toUpperCase();
        CURP[10] = Amaterno.slice(1).replace(/[aeiou]/gi, "").charAt(0).toUpperCase();
        CURP[11] = Nombre.slice(1).replace(/[aeiou]/gi, "").charAt(0).toUpperCase();
    }
    return CURP.join("");
}
function iniciartooltips() {
    $(function () {
        $('[data-toggle="tooltip"]').tooltip()
    })
}
function Iniciarpopovers() {
    $(function () {
        $('[data-toggle="popover"]').popover()
    })
}
function CargarTablaMonitorKiosko(PostData, Tabla, Url, Configuracion) {

    $('#' + Tabla + ' thead').empty();
    $('#' + Tabla + ' tbody').empty();
    $('#' + Tabla + ' tbody').attr("onclick", "").unbind("click");
    DataResults = AjaxCallSinMSJ('POST', Url, PostData, false, false);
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
                        encabezado += "<th>" + key2 + "</th>"
                        col.push(colname)
                    }
                }
            }
            encabezado += "</tr>";

            $('#encabezadoreporte').html(encabezado);
            datatableVariable = $('#' + Tabla).DataTable({
                responsive: true,
                destroy: true,
                dom: 'BRfrtlip',
                columns: col,
                data: DataResults,
                pageLength: 10,
                ordering: true,
                autoWidth: false,
                cache: false,
                lengthMenu: [[10, 20, 50, -1], [10, 10, 50, 'Todos']],
                buttons: [
                    {
                        extend: 'collection',
                        text: '<span class="fas fa-download"></span> Exportar',
                        className: "cust",
                        buttons: [
                            {
                                extend: 'copyHtml5',
                                text: '<span class="fa fa-clone"></span> Copiar',
                                titleAttr: 'Copiar',
                                className: "copiar",
                            },
                            {
                                extend: 'excelHtml5',
                                text: '<span class="fas fa-file-excel"></span> Exportar a Excel',
                                titleAttr: "Exportar a Excel",
                                message: "Exportar a Excel",
                                title: "Reporte_Ctos",
                                className: "excel",
                            },
                        ],
                    },
                    {
                        text: '<span class="fas fa-info"></span> Ayuda',
                        className: "cust",
                        action: function (e, dt, node, config) {
                            VerAyuda();
                        }
                    }],
                columnDefs: Configuracion,
                createdRow: function (row, data, dataIndex) {
                    /*Validacion en base a monitor de cliente welldex solo fechas sin importar estatus*/
                    var Verde = 30;
                    var Amarillo = 60;
                    //console.log(data);
                    if (data.PrioridadID == 2 || data.PrioridadID == 3) {
                        $(row).addClass('cell-red');
                    } else {
                        if (data.Inicio == "---") {
                            if (data.PrioridadID == 4) {
                                $(row).addClass('cell-CornflowerBlue');
                            } else if (data.PrioridadID == 5) {
                                $(row).addClass('row-LightSalmon');
                            }
                            else {
                                var today = new Date();
                                var registro = new Date(data.Registro)
                                var MilisTranscurridos = (today - registro);
                                var Dias = Math.floor(MilisTranscurridos / 86400000);
                                var Minutos = Math.round(((MilisTranscurridos % 86400000) % 3600000) / 60000) + ((Dias * 24) * 60);
                                if (Minutos < Verde) {
                                    $(row).addClass('cell-lawngreen');
                                } else if (Minutos >= Verde && Minutos < Amarillo) {
                                    $(row).addClass('cell-yellow');
                                } else {
                                    $(row).addClass('cell-orange');
                                }
                            }

                        }
                    }
                }
            });
            datatableVariable.columns.adjust().draw();
        }
    }
}
/*function CargarTablaGenericaV4(PostData, Tabla, Url, Configuracion, Seleccion) {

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
    DataResults = AjaxCallSinMSJ('POST', Url, PostData, false, false);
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
                        encabezado += "<th>" + key2 + "</th>"
                        col.push(colname)
                    }
                }
            }
            encabezado += "</tr>";

            $('#encabezadoreporte').html(encabezado);
           datatableVariable = $('#' + Tabla).DataTable({
                responsive: true,
                destroy: true,
                dom: 'BRfrtlip',
                columns: col,
                data: DataResults,
                pageLength: 10,
                ordering: true,
                autoWidth: false,
                cache: false,
                lengthMenu: [[10, 20, 50, -1], [10, 10, 50, 'Todos']],
                buttons: [
                    {
                        extend: 'collection',
                        text: '<span class="fas fa-download"></span> Exportar',
                        className: "cust",
                        buttons: [
                            {
                                extend: 'copyHtml5',
                                text: '<span class="fa fa-clone"></span> Copiar',
                                titleAttr: 'Copiar',
                                className: "copiar",
                            },
                            {
                                extend: 'excelHtml5',
                                text: '<span class="fas fa-file-excel"></span> Exportar a Excel',
                                titleAttr: "Exportar a Excel",
                                message: "Exportar a Excel",
                                title: "Reporte_Ctos",
                                className: "excel",
                            },
                        ],
                    }],
                columnDefs: Configuracion,
                select: dataselection,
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
}*/
function CargarTablaGenericaV4(PostData, Tabla, Url, Configuracion, Seleccion, Anidada, Funcs = false, encabe = "encabezadoreporte", ordens = 1) {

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
    DataResults = AjaxCallSinMSJ('POST', Url, PostData, false, false);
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
                        encabezado += "<th>" + key2 + "</th>"
                        col.push(colname)
                    }
                }
            }
            encabezado += "</tr>";

            $('#' + encabe).html(encabezado);
            datatableVariable = $('#' + Tabla).DataTable({
                responsive: true,
                destroy: true,
                dom: 'BRfrtlip',
                columns: col,
                data: DataResults,
                pageLength: 10,
                //ordering: true,
                autoWidth: true,
                // order: [[ordens, 'desc']],
                cache: false,
                lengthMenu: [[10, 20, 50, -1], [10, 10, 50, 'Todos']],
                buttons: [
                    {
                        extend: 'collection',
                        text: '<span class="fas fa-download"></span> Exportar',
                        className: "cust",
                        buttons: [
                            {
                                extend: 'copyHtml5',
                                text: '<span class="fa fa-clone"></span> Copiar',
                                titleAttr: 'Copiar',
                                className: "copiar",
                            },
                            {
                                extend: 'excelHtml5',
                                text: '<span class="fas fa-file-excel"></span> Exportar a Excel',
                                titleAttr: "Exportar a Excel",
                                message: "Exportar a Excel",
                                title: "Reporte_Ctos",
                                className: "excel",
                            },
                        ],
                    }],
                columnDefs: Configuracion,
                select: dataselection,
            });
            datatableVariable.columns.adjust().draw();
            if (Anidada) {
                $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                    var tr = $(this).closest('tr');
                    var row = datatableVariable.row(tr);

                    if (row.child.isShown()) {
                        // This row is already open - close it
                        row.child.hide();
                        tr.removeClass('shown');
                    } else {
                        // Open this row
                        row.child(formathtml(row.data())).show();
                        if (Funcs) {
                            IniciarTablaCove(row.data());
                        }
                        tr.addClass('shown');

                    }
                });

                // Handle click on "Expand All" button
                $('#btn-show-all-children').on('click', function () {
                    // Enumerate all rows
                    datatableVariable.rows().every(function () {
                        // If row has details collapsed
                        if (!this.child.isShown()) {
                            // Open this row
                            this.child(formathtml(this.data())).show();
                            $(this.node()).addClass('shown');
                        }
                    });
                });

                // Handle click on "Collapse All" button
                $('#btn-hide-all-children').on('click', function () {
                    // Enumerate all rows
                    datatableVariable.rows().every(function () {
                        // If row has details expanded
                        if (this.child.isShown()) {
                            // Collapse row details
                            this.child.hide();
                            $(this.node()).removeClass('shown');
                        }
                    });
                });
            }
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
                        SetData(datatableVariable.row(this).data());
                    }
                });
            }
        }
    }
}
function showLoader() {
    $("#cargandod").css("display", "");
}

function hideLoader() {
    setTimeout(function () {
        $("#cargandod").css("display", "none");
    }, 1000);
}
function CargarTablaGenericaV4FxGatePass(PostData, Tabla, Url, Configuracion,
    Seleccion, Anidada, Funcs = false, encabe = "encabezadoreporte", multiselect = 'os') {

    $('#' + Tabla + ' thead').empty();
    $('#' + Tabla + ' tbody').empty();
    $('#' + Tabla + ' tbody').attr("onclick", "").unbind("click");
    var dataselection = false;
    if (Seleccion) {
        dataselection = {
            style: multiselect,
            selector: 'td:first-child'
        };
        /* Configuracion.unshift({
             orderable: false,
             render: $.fn.dataTable.render.select(),
             targets: 0
         });*/
    }
    consumirAjax("POST", Url, PostData, (result) => {
        var DataResults = JSON.parse(result);
        if (DataResults) {
            if (DataResults.length > 0) {
                DataSearch = undefined;
                var col = [];
                var keys = Object.keys(DataResults);
                encabezado = "<tr>";
                for (var i = 0; i < keys.length; i++) {
                    var key = keys[i];
                    if (i == 0) {
                        var keys2 = Object.keys(DataResults[key]);
                        for (var j = 0; j < keys2.length; j++) {
                            var key2 = keys2[j];
                            var colname = { 'data': key2 };
                            encabezado += "<th>" + key2 + "</th>"
                            col.push(colname)
                        }
                    }
                }
                encabezado += "</tr>";

                $('#' + encabe).html(encabezado);
                datatableVariable = $('#' + Tabla).DataTable({
                    responsive: false,
                    destroy: true,
                    dom: 'Bftlip',
                    columns: col,
                    data: DataResults,
                    pageLength: 5,
                    //ordering: true,              
                    autoWidth: true,
                    //order: [[ordens, 'desc']],
                    cache: false,
                    //fixedColumns: fxnodo,
                    lengthMenu: [[5, 10, 20, 50, -1], [5, 10, 20, 50, 'All']],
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
                    columnDefs: Configuracion,
                    select: dataselection,
                    scrollCollapse: true,
                    scrollX: true,
                    scrollY: true,
                    fixedHeader: true,
                    "createdRow": function (row, data, dataIndex) {
                        if (data.Exit) {
                            $(row).addClass('table-success');
                        } else if (data.Dock) {
                            $(row).addClass('table-warning');
                        }
                    }
                    // scrollY: 300
                });

                datatableVariable.columns.adjust().draw();
                if (Anidada) {
                    $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                        var tr = $(this).closest('tr');
                        var row = datatableVariable.row(tr);

                        if (row.child.isShown()) {
                            // This row is already open - close it
                            row.child.hide();
                            tr.removeClass('shown');
                        } else {
                            // Open this row
                            row.child(formathtml(row.data())).show();
                            if (Funcs) {
                                // IniciarTablaCove(row.data());
                            }
                            tr.addClass('shown');

                        }
                    });

                    // Handle click on "Expand All" button
                    $('#btn-show-all-children').on('click', function () {
                        // Enumerate all rows
                        datatableVariable.rows().every(function () {
                            // If row has details collapsed
                            if (!this.child.isShown()) {
                                // Open this row
                                this.child(formathtml(this.data())).show();
                                $(this.node()).addClass('shown');
                            }
                        });
                    });

                    // Handle click on "Collapse All" button
                    $('#btn-hide-all-children').on('click', function () {
                        // Enumerate all rows
                        datatableVariable.rows().every(function () {
                            // If row has details expanded
                            if (this.child.isShown()) {
                                // Collapse row details
                                this.child.hide();
                                $(this.node()).removeClass('shown');
                            }
                        });
                    });
                }
                if (Seleccion) {
                    if (multiselect == 'os') {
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
                                SetData(datatableVariable.row(this).data());
                            }
                        });
                    } else {
                        $('#' + Tabla + ' tbody').on('click', 'tr', function () {
                            datas = [];
                            if ($(this).hasClass('selected')) {
                                $(this).removeClass('selected');
                                DelData(datatableVariable.row(this).data());
                            }
                            else {
                                datas.push(datatableVariable.row($(this)).data());
                                $(this).addClass('selected');
                                SetData(datatableVariable.row(this).data());
                            }
                        });
                    }

                }
                DataSearch = DataResults;
                CargarCardsGt(DataResults);
            }
        }
        return
    });

}

function CargarTablaGenericaV4FxDescargos(PostData, Tabla, Url, Configuracion,
    Seleccion, Anidada, Funcs = false, encabe = "encabezadoreporte", multiselect = 'os') {

    $('#' + Tabla + ' thead').empty();
    $('#' + Tabla + ' tbody').empty();
    $('#' + Tabla + ' tbody').attr("onclick", "").unbind("click");
    var dataselection = false;
    if (Seleccion) {
        dataselection = {
            style: multiselect,
            selector: 'td:first-child'
        };
    }
    consumirAjax("POST", Url, PostData, (result) => {
        var DataResults = JSON.parse(result);
        if (DataResults) {
            if (DataResults.length > 0) {
                DataSearch = undefined;
                var col = [];
                var keys = Object.keys(DataResults);
                encabezado = "<tr>";
                for (var i = 0; i < keys.length; i++) {
                    var key = keys[i];
                    if (i == 0) {
                        var keys2 = Object.keys(DataResults[key]);
                        for (var j = 0; j < keys2.length; j++) {
                            var key2 = keys2[j];
                            var colname = { 'data': key2 };
                            encabezado += "<th>" + key2 + "</th>"
                            col.push(colname)
                        }
                    }
                }
                encabezado += "</tr>";

                $('#' + encabe).html(encabezado);
                datatableVariable = $('#' + Tabla).DataTable({
                    responsive: false,
                    destroy: true,
                    dom: 'Bftlip',
                    columns: col,
                    data: DataResults,
                    pageLength: 5,
                    //ordering: true,              
                    autoWidth: true,
                    //order: [[ordens, 'desc']],
                    cache: false,
                    //fixedColumns: fxnodo,
                    lengthMenu: [[5, 10, 20, 50, -1], [5, 10, 20, 50, 'All']],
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
                    columnDefs: Configuracion,
                    select: dataselection,
                    scrollCollapse: true,
                    scrollX: true,
                    scrollY: true,
                    fixedHeader: true,
                    "createdRow": function (row, data, dataIndex) {
                      
                        if (data['Finish User']) {
                            $(row).addClass('table-success');
                        } else {
                            if (data['Start User'].length > 0) {
                                $(row).addClass('table-warning');
                            } 
                        }
                        
                    }
                    // scrollY: 300
                });

                datatableVariable.columns.adjust().draw();
                if (Anidada) {
                    $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                        var tr = $(this).closest('tr');
                        var row = datatableVariable.row(tr);

                        if (row.child.isShown()) {
                            // This row is already open - close it
                            row.child.hide();
                            tr.removeClass('shown');
                        } else {
                            // Open this row
                            row.child(formathtml(row.data())).show();
                            if (Funcs) {
                                // IniciarTablaCove(row.data());
                            }
                            tr.addClass('shown');

                        }
                    });

                    // Handle click on "Expand All" button
                    $('#btn-show-all-children').on('click', function () {
                        // Enumerate all rows
                        datatableVariable.rows().every(function () {
                            // If row has details collapsed
                            if (!this.child.isShown()) {
                                // Open this row
                                this.child(formathtml(this.data())).show();
                                $(this.node()).addClass('shown');
                            }
                        });
                    });

                    // Handle click on "Collapse All" button
                    $('#btn-hide-all-children').on('click', function () {
                        // Enumerate all rows
                        datatableVariable.rows().every(function () {
                            // If row has details expanded
                            if (this.child.isShown()) {
                                // Collapse row details
                                this.child.hide();
                                $(this.node()).removeClass('shown');
                            }
                        });
                    });
                }
                if (Seleccion) {
                    if (multiselect == 'os') {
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
                                SetData(datatableVariable.row(this).data());
                            }
                        });
                    } else {
                        $('#' + Tabla + ' tbody').on('click', 'tr', function () {
                            datas = [];
                            if ($(this).hasClass('selected')) {
                                $(this).removeClass('selected');
                                DelData(datatableVariable.row(this).data());
                            }
                            else {
                                datas.push(datatableVariable.row($(this)).data());
                                $(this).addClass('selected');
                                SetData(datatableVariable.row(this).data());
                            }
                        });
                    }

                }
            }
        }
        return
    });

}

function CargarTablaGenericaV4FxOriginal(PostData, Tabla, Url, Configuracion,
    Seleccion, Anidada, Funcs = false, encabe = "encabezadoreporte", multiselect = 'os') {

    $('#' + Tabla + ' thead').empty();
    $('#' + Tabla + ' tbody').empty();
    $('#' + Tabla + ' tbody').attr("onclick", "").unbind("click");
    console.log(multiselect);
    var dataselection = false;
    if (Seleccion) {
        dataselection = {
            style: multiselect,
            selector: 'td:first-child'
        };
        /* Configuracion.unshift({
             orderable: false,
             render: $.fn.dataTable.render.select(),
             targets: 0
         });*/
    }
    consumirAjax("POST", Url, PostData, (result) => {
        var DataResults = JSON.parse(result);
        if (DataResults) {
            if (DataResults.length > 0) {
                DataSearch = undefined;
                var col = [];
                var keys = Object.keys(DataResults);
                encabezado = "<tr>";
                for (var i = 0; i < keys.length; i++) {
                    var key = keys[i];
                    if (i == 0) {
                        var keys2 = Object.keys(DataResults[key]);
                        for (var j = 0; j < keys2.length; j++) {
                            var key2 = keys2[j];
                            var colname = { 'data': key2 };
                            encabezado += "<th>" + key2 + "</th>"
                            col.push(colname)
                        }
                    }
                }
                encabezado += "</tr>";

                $('#' + encabe).html(encabezado);
                datatableVariable = $('#' + Tabla).DataTable({
                    responsive: false,
                    destroy: true,
                    dom: 'Bftlip',
                    columns: col,
                    data: DataResults,
                    pageLength: 5,
                    //ordering: true,              
                    autoWidth: true,
                    //order: [[ordens, 'desc']],
                    cache: false,
                    //fixedColumns: fxnodo,
                    lengthMenu: [[5, 10, 20, 50, -1], [5, 10, 20, 50, 'All']],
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
                    'initComplete': function () {                      
                        $('#selectAll').on('change', function () {
                            var isChecked = $(this).prop('checked');
                            $('.row-checkbox').prop('checked', isChecked);
                        });
                    },
                    'drawCallback': function () {
                        $('#selectAll').off('change').on('change', function () {
                            var isChecked = $(this).prop('checked');
                            $('.row-checkbox').prop('checked', isChecked);
                        });
                    },
                    columnDefs: Configuracion,
                    select: dataselection,
                    scrollCollapse: true,
                    scrollX: true,
                    scrollY: true,
                    fixedHeader: true,
                    // scrollY: 300
                });

                datatableVariable.columns.adjust().draw();
                if (Anidada) {
                    $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                        var tr = $(this).closest('tr');
                        var row = datatableVariable.row(tr);

                        if (row.child.isShown()) {
                            // This row is already open - close it
                            row.child.hide();
                            tr.removeClass('shown');
                        } else {
                            // Open this row
                            row.child(formathtml(row.data())).show();
                            if (Funcs) {
                                // IniciarTablaCove(row.data());
                            }
                            tr.addClass('shown');

                        }
                    });

                    // Handle click on "Expand All" button
                    $('#btn-show-all-children').on('click', function () {
                        // Enumerate all rows
                        datatableVariable.rows().every(function () {
                            // If row has details collapsed
                            if (!this.child.isShown()) {
                                // Open this row
                                this.child(formathtml(this.data())).show();
                                $(this.node()).addClass('shown');
                            }
                        });
                    });

                    // Handle click on "Collapse All" button
                    $('#btn-hide-all-children').on('click', function () {
                        // Enumerate all rows
                        datatableVariable.rows().every(function () {
                            // If row has details expanded
                            if (this.child.isShown()) {
                                // Collapse row details
                                this.child.hide();
                                $(this.node()).removeClass('shown');
                            }
                        });
                    });
                }
                if (Seleccion) {
                    if (multiselect == 'os') {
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
                                SetData(datatableVariable.row(this).data());
                            }
                        });
                    } else {
                        $('#' + Tabla + ' tbody').on('click', 'tr', function () {
                            datas = [];
                            if ($(this).hasClass('selected')) {
                                $(this).removeClass('selected');
                                DelData(datatableVariable.row(this).data());
                            }
                            else {
                                datas.push(datatableVariable.row($(this)).data());
                                $(this).addClass('selected');
                                SetData(datatableVariable.row(this).data());
                            }
                        });
                    }

                }
                DataSearch = DataResults;
            }
        }
        return
    });

}


function CargarTablaGenericaV4Fx(PostData, Tabla, Url, Configuracion,
    Seleccion, Anidada, Funcs = false, encabe = "encabezadoreporte", multiselect = 'os') {

    $('#' + Tabla + ' thead').empty();
    $('#' + Tabla + ' tbody').empty();
    $('#' + Tabla + ' tbody').attr("onclick", "").unbind("click");
    console.log(multiselect);

    var dataselection = false;
    if (Seleccion) {
        dataselection = {
            style: multiselect,
            selector: 'td:first-child'
        };
    }

    consumirAjax("POST", Url, PostData, (result) => {
        var DataResults = JSON.parse(result);
        if (DataResults) {
            if (DataResults.length > 0) {
                DataSearch = undefined;
                var col = [];
                var keys = Object.keys(DataResults);
                encabezado = "<tr>";

                for (var i = 0; i < keys.length; i++) {
                    var key = keys[i];
                    if (i == 0) {
                        var keys2 = Object.keys(DataResults[key]);
                        for (var j = 0; j < keys2.length; j++) {
                            var key2 = keys2[j];
                            var colname = { 'data': key2 };
                            encabezado += "<th>" + key2 + "</th>"
                            col.push(colname)
                        }
                    }
                }
                encabezado += "</tr>";

                $('#' + encabe).html(encabezado);

                // Modificar los datos para agregar el checkbox en la primera columna
              /*  if (Seleccion) {
                    // Agregar campo vacío al inicio de cada fila para el checkbox
                    DataResults = DataResults.map(row => {
                        return { 'checkbox': '', ...row };
                    });

                    // Agregar columna de checkbox al inicio del array de columnas
                    col.unshift({ 'data': 'checkbox' });
                }*/

                datatableVariable = $('#' + Tabla).DataTable({
                    responsive: false,
                    destroy: true,
                    dom: 'Bftlip',
                    columns: col,
                    data: DataResults,
                    pageLength: 5,
                    autoWidth: true,
                    cache: false,
                    lengthMenu: [[5, 10, 20, 50, -1], [5, 10, 20, 50, 'All']],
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
                    'initComplete': function () {
                        if (Seleccion) {
                            // Usar setTimeout para asegurar que datatableVariable esté disponible
                            setTimeout(function () {
                                inicializarCheckboxes(Tabla, multiselect);
                            }, 100);
                        }
                    },
                    'drawCallback': function () {
                        if (Seleccion) {
                            // Verificar que datatableVariable existe antes de usarla
                            if (typeof datatableVariable !== 'undefined' && datatableVariable) {
                                inicializarCheckboxes(Tabla, multiselect);
                            } else {
                                // Si no existe, esperar un poco
                                setTimeout(function () {
                                    if (typeof datatableVariable !== 'undefined' && datatableVariable) {
                                        inicializarCheckboxes(Tabla, multiselect);
                                    }
                                }, 200);
                            }
                        }
                    },                  
                    columnDefs: Configuracion,
                    select: dataselection,
                    scrollCollapse: true,
                    scrollX: true,
                    scrollY: true,
                    fixedHeader: true,
                    // Agregar createdRow para insertar el checkbox HTML
                    createdRow: function (row, data, dataIndex) {
                        if (Seleccion) {
                            // Insertar checkbox en la primera celda
                            $('td:eq(0)', row).html('<input type="checkbox" class="row-checkbox form-check-input" style="transform: scale(1.5);">');
                        }
                    }
                });

                datatableVariable.columns.adjust().draw();

                // Resto del código para Anidada...
                if (Anidada) {
                    $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                        var tr = $(this).closest('tr');
                        var row = datatableVariable.row(tr);

                        if (row.child.isShown()) {
                            row.child.hide();
                            tr.removeClass('shown');
                        } else {
                            row.child(formathtml(row.data())).show();
                            if (Funcs) {
                                // IniciarTablaCove(row.data());
                            }
                            tr.addClass('shown');
                        }
                    });

                    $('#btn-show-all-children').on('click', function () {
                        datatableVariable.rows().every(function () {
                            if (!this.child.isShown()) {
                                this.child(formathtml(this.data())).show();
                                $(this.node()).addClass('shown');
                            }
                        });
                    });

                    $('#btn-hide-all-children').on('click', function () {
                        datatableVariable.rows().every(function () {
                            if (this.child.isShown()) {
                                this.child.hide();
                                $(this.node()).removeClass('shown');
                            }
                        });
                    });
                }

                DataSearch = DataResults;
            }
        }
        return
    });
}
function CargarTablaGenericaV4FxTl(PostData, Tabla, Url, Configuracion,
    Seleccion, Anidada, Funcs = false, encabe = "encabezadoreporte", multiselect = 'os') {

    $('#' + Tabla + ' thead').empty();
    $('#' + Tabla + ' tbody').empty();
    $('#' + Tabla + ' tbody').attr("onclick", "").unbind("click");
    console.log(multiselect);

    var dataselection = false;
    if (Seleccion) {
        dataselection = {
            style: multiselect,
            selector: 'td:first-child'
        };
    }

    consumirAjax("POST", Url, PostData, (result) => {
        var DataResults = JSON.parse(result);
        if (DataResults) {
            if (DataResults.length > 0) {
                DataSearch = undefined;
                var col = [];
                var keys = Object.keys(DataResults);
                encabezado = "<tr>";

                for (var i = 0; i < keys.length; i++) {
                    var key = keys[i];
                    if (i == 0) {
                        var keys2 = Object.keys(DataResults[key]);
                        for (var j = 0; j < keys2.length; j++) {
                            var key2 = keys2[j];
                            var colname = { 'data': key2 };
                            encabezado += "<th>" + key2 + "</th>"
                            col.push(colname)
                        }
                    }
                }
                encabezado += "</tr>";

                $('#' + encabe).html(encabezado);

                // Modificar los datos para agregar el checkbox en la primera columna
                /*  if (Seleccion) {
                      // Agregar campo vacío al inicio de cada fila para el checkbox
                      DataResults = DataResults.map(row => {
                          return { 'checkbox': '', ...row };
                      });
  
                      // Agregar columna de checkbox al inicio del array de columnas
                      col.unshift({ 'data': 'checkbox' });
                  }*/

                datatableVariable = $('#' + Tabla).DataTable({
                    responsive: false,
                    destroy: true,
                    dom: 'Bftlip',
                    columns: col,
                    data: DataResults,
                    pageLength: 5,
                    autoWidth: true,
                    cache: false,
                    lengthMenu: [[5, 10, 20, 50, -1], [5, 10, 20, 50, 'All']],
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
                    'initComplete': function () {
                        if (Seleccion) {
                            // Usar setTimeout para asegurar que datatableVariable esté disponible
                            setTimeout(function () {
                                inicializarCheckboxes(Tabla, multiselect);
                            }, 100);
                        }
                    },
                    'drawCallback': function () {
                        if (Seleccion) {
                            // Verificar que datatableVariable existe antes de usarla
                            if (typeof datatableVariable !== 'undefined' && datatableVariable) {
                                inicializarCheckboxes(Tabla, multiselect);
                            } else {
                                // Si no existe, esperar un poco
                                setTimeout(function () {
                                    if (typeof datatableVariable !== 'undefined' && datatableVariable) {
                                        inicializarCheckboxes(Tabla, multiselect);
                                    }
                                }, 200);
                            }
                        }
                    },
                    "rowCallback": function (row, data, index) {
                        if (data.Status == 2) {
                            $(row).css('background-color', '#d4edda'); 
                        }
                        else if (data.Status == 3) {
                            $(row).css('background-color', '#ede7d4'); 
                        } 
                        else {
                            
                        }
                    },
                    columnDefs: Configuracion,
                    select: dataselection,
                    scrollCollapse: true,
                    scrollX: true,
                    scrollY: true,
                    fixedHeader: true,
                    // Agregar createdRow para insertar el checkbox HTML
                    createdRow: function (row, data, dataIndex) {
                        if (Seleccion) {
                            // Insertar checkbox en la primera celda
                            $('td:eq(0)', row).html('<input type="checkbox" class="row-checkbox form-check-input" style="transform: scale(1.5);">');
                        }
                    }
                });

                datatableVariable.columns.adjust().draw();

                // Resto del código para Anidada...
                if (Anidada) {
                    $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                        var tr = $(this).closest('tr');
                        var row = datatableVariable.row(tr);

                        if (row.child.isShown()) {
                            row.child.hide();
                            tr.removeClass('shown');
                        } else {
                            row.child(formathtml(row.data())).show();
                            if (Funcs) {
                                // IniciarTablaCove(row.data());
                            }
                            tr.addClass('shown');
                        }
                    });

                    $('#btn-show-all-children').on('click', function () {
                        datatableVariable.rows().every(function () {
                            if (!this.child.isShown()) {
                                this.child(formathtml(this.data())).show();
                                $(this.node()).addClass('shown');
                            }
                        });
                    });

                    $('#btn-hide-all-children').on('click', function () {
                        datatableVariable.rows().every(function () {
                            if (this.child.isShown()) {
                                this.child.hide();
                                $(this.node()).removeClass('shown');
                            }
                        });
                    });
                }

                DataSearch = DataResults;
            }
        }
        return
    });
}

// Función para inicializar los checkboxes - SOLO FILAS VISIBLES
function inicializarCheckboxes(Tabla, multiselect) {
    // Array global para datos seleccionados
    window.selectedData = window.selectedData || [];

    // Manejar "Seleccionar Todos" - SOLO FILAS VISIBLES
    $('#selectAll').off('change').on('change', function () {
        var isChecked = $(this).prop('checked');

        // Obtener SOLO las filas visibles en la página actual
        var visibleRows = datatableVariable.rows({ page: 'current' }).nodes();
        var visibleData = datatableVariable.rows({ page: 'current' }).data().toArray();
        var visibleCheckboxes = $(visibleRows).find('.row-checkbox');

        // Actualizar checkboxes visualmente (solo los visibles)
        visibleCheckboxes.prop('checked', isChecked);

        if (isChecked) {
            // SELECCIONAR SOLO FILAS VISIBLES
            if (multiselect == 'os') {
                // Single select: solo la primera fila visible
                if (visibleData.length > 0) {
                    // Deseleccionar todo primero
                    $('.row-checkbox').prop('checked', false);
                    $('tr.selected').removeClass('selected');

                    // Seleccionar solo la primera fila visible
                    $(visibleRows[0]).find('.row-checkbox').prop('checked', true);
                    $(visibleRows[0]).addClass('selected');

                    window.selectedData = [visibleData[0]];
                    SetData(visibleData[0]);
                }
            } else {
                // Multi select: seleccionar todas las filas visibles

                // Opción 1: Reemplazar selección solo con las visibles
                // window.selectedData = [...visibleData];

                // Opción 2: Agregar las visibles a la selección existente (sin duplicados)
                var newData = visibleData.filter(data =>
                    !window.selectedData.some(item => compareObjects(item, data))
                );

                window.selectedData.push(...newData);

                // Marcar filas como seleccionadas visualmente
                $(visibleRows).addClass('selected');

                // Llamar a SetData para cada nueva fila (o usar SetDataBulk)
                newData.forEach(data => SetData(data));
            }
        } else {
            // DESELECCIONAR SOLO FILAS VISIBLES
            if (multiselect != 'os') {
                // Quitar de selectedData solo las que están en la página actual
                window.selectedData = window.selectedData.filter(item =>
                    !visibleData.some(data => compareObjects(item, data))
                );

                // Quitar clase selected de filas visibles
                $(visibleRows).removeClass('selected');

                // Llamar a DelData para cada fila visible
                visibleData.forEach(data => DelData(data));
            } else {
                // Single select: solo si la fila visible es la seleccionada
                if (visibleData.some(data => compareObjects(data, window.selectedData[0]))) {
                    window.selectedData = [];
                    $(visibleRows).removeClass('selected');
                    visibleData.forEach(data => DelData(data));
                }
            }
        }

        // Pequeña optimización: actualizar el estado del checkbox de "todos"
        // después de cualquier cambio individual
        setTimeout(() => actualizarSelectAllVisible(), 50);
    });

    // Manejar checkbox individual (sin cambios)
    $('.row-checkbox').off('change').on('change', function (e) {
        e.stopPropagation();
        var row = datatableVariable.row($(this).closest('tr'));
        var data = row.data();
        var $tr = $(this).closest('tr');

        if ($(this).prop('checked')) {
            if (multiselect == 'os') {
                $('.row-checkbox').prop('checked', false);
                $('tr.selected').removeClass('selected');

                $(this).prop('checked', true);
                $tr.addClass('selected');

                window.selectedData = [data];
                SetData(data);
            } else {
                if (!isDataSelected(data)) {
                    window.selectedData.push(data);
                }
                $tr.addClass('selected');
                SetData(data);
            }
        } else {
            if (multiselect != 'os') {
                window.selectedData = window.selectedData.filter(item => !compareObjects(item, data));
            }
            $tr.removeClass('selected');
            DelData(data);
        }

        actualizarSelectAllVisible();
    });

    // Sincronizar clic en fila
    $('#' + Tabla + ' tbody').off('click', 'tr').on('click', 'tr', function (e) {
        if ($(e.target).is('input:checkbox')) {
            return;
        }

        var checkbox = $(this).find('.row-checkbox');
        var data = datatableVariable.row(this).data();

        if (checkbox.length) {
            if (multiselect == 'os') {
                if (!checkbox.prop('checked')) {
                    $('.row-checkbox').prop('checked', false);
                    $('tr.selected').removeClass('selected');

                    checkbox.prop('checked', true);
                    $(this).addClass('selected');

                    window.selectedData = [data];
                    SetData(data);
                }
            } else {
                checkbox.prop('checked', !checkbox.prop('checked'));

                if (checkbox.prop('checked')) {
                    if (!isDataSelected(data)) {
                        window.selectedData.push(data);
                    }
                    $(this).addClass('selected');
                    SetData(data);
                } else {
                    window.selectedData = window.selectedData.filter(item => !compareObjects(item, data));
                    $(this).removeClass('selected');
                    DelData(data);
                }

                actualizarSelectAllVisible();
            }
        }
    });

    // Escuchar eventos de búsqueda y paginación
    datatableVariable.on('search.dt page.dt', function () {
        actualizarSelectAllVisible();
    });
}

// Función actualizada para verificar "Seleccionar Todos" solo con filas visibles
// Función para actualizar "Seleccionar Todos" solo con filas visibles
function actualizarSelectAllVisible() {
    // Verificar que datatableVariable existe
    if (typeof datatableVariable === 'undefined' || !datatableVariable) {
        return;
    }

    try {
        // Obtener SOLO las filas visibles
        var visibleRows = datatableVariable.rows({ page: 'current' }).nodes();
        var visibleCheckboxes = $(visibleRows).find('.row-checkbox');

        var totalVisibles = visibleCheckboxes.length;
        var checkedVisibles = visibleCheckboxes.filter(':checked').length;

        // Actualizar el checkbox de "Seleccionar Todos"
        if (totalVisibles > 0) {
            $('#selectAll').prop('checked', totalVisibles === checkedVisibles);
            // CORREGIDO: checkedVisibles (con b), no checkedVisiles
            $('#selectAll').prop('indeterminate', checkedVisibles > 0 && checkedVisibles < totalVisibles);
        } else {
            $('#selectAll').prop('checked', false);
            $('#selectAll').prop('indeterminate', false);
        }
    } catch (error) {
        console.error("Error actualizando select all:", error);
    }
}
// También necesitas actualizar la función compareObjects si no existe
function compareObjects(obj1, obj2) {
    if (!obj1 || !obj2) return false;

    // Intenta comparar por ID si existe
    if (obj1.Id || obj1.id) {
        return (obj1.Id || obj1.id) === (obj2.Id || obj2.id);
    }

    // Si no hay ID, compara por todas las propiedades
    return JSON.stringify(obj1) === JSON.stringify(obj2);
}

// Función auxiliar para verificar si un dato está seleccionado
function isDataSelected(data) {
    return window.selectedData.some(item => compareObjects(item, data));
}




function CargarTablaGenericaV4FxFilesCliente(PostData, Tabla, Url, Configuracion,
    Seleccion, Anidada, Funcs = false, encabe = "encabezadoreporte", ordens = 1, fxnodo) {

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
    DataResults = AjaxCallSinMSJ('POST', Url, PostData, false, false);
    if (DataResults) {
        if (DataResults.length > 0) {
            DataSearch = undefined;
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
                        encabezado += "<th>" + key2 + "</th>"
                        col.push(colname)
                    }
                }
            }
            encabezado += "</tr>";

            $('#' + encabe).html(encabezado);
            datatableVariable = $('#' + Tabla).DataTable({
                responsive: false,
                destroy: true,
                dom: 'Bftlip',
                columns: col,
                data: DataResults,
                pageLength: 5,
                //ordering: true,              
                autoWidth: true,
                //order: [[ordens, 'desc']],
                cache: false,
                //fixedColumns: fxnodo,
                lengthMenu: [[5, 10, 20, 50, -1], [5, 10, 20, 50, 'All']],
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
                columnDefs: Configuracion,
                select: dataselection,
                scrollCollapse: true,
                scrollX: true,
                scrollY: true,
                fixedHeader: true,
                rowCallback: function (row, data, index) {
                    //  console.log(index);
                    if (parseInt(data['Process Due/Pre-File']) <= 5) {
                        $(row).find('td:eq(11)').css('background', '#80FF00').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                    } else if (parseInt(data['Process Due/Pre-File']) > 5 && parseInt(data['Process Due/Pre-File']) < 9) {
                        $(row).find('td:eq(11)').css('background', '#F4FA58').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                    } else {
                        $(row).find('td:eq(11)').css('background', '#FA5858').addClass('text-white').addClass('fw-bold').addClass('h4').addClass('text-center');
                    }
                    if (parseInt(data['Process Payment and Closed']) <= 3) {
                        $(row).find('td:eq(17)').css('background', '#80FF00').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                    } else if (parseInt(data['Process Payment and Closed']) > 3 && parseInt(data['Process Payment and Closed']) < 8) {
                        $(row).find('td:eq(17)').css('background', '#F4FA58').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                    } else {
                        $(row).find('td:eq(17)').css('background', '#FA5858').addClass('text-white').addClass('fw-bold').addClass('h4').addClass('text-center');
                    }
                    if (parseInt(data['Process Billed']) == 1) {
                        $(row).find('td:eq(48)').css('background', '#80FF00').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                    } else if (parseInt(data['Process Billed']) == 2) {
                        $(row).find('td:eq(48)').css('background', '#F4FA58').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                    } else {
                        $(row).find('td:eq(48)').css('background', '#FA5858').addClass('text-white').addClass('fw-bold').addClass('h4').addClass('text-center');
                    }

                    if (parseInt(data['Process Payment Duty']) == 3) {
                        $(row).find('td:eq(24)').css('background', '#80FF00').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                    } else {
                        $(row).find('td:eq(24)').css('background', '#FA5858').addClass('text-white').addClass('fw-bold').addClass('h4').addClass('text-center');
                    }
                },
                // scrollY: 300
            });
            datatableVariable.columns.adjust().draw();
            if (Anidada) {
                $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                    var tr = $(this).closest('tr');
                    var row = datatableVariable.row(tr);

                    if (row.child.isShown()) {
                        // This row is already open - close it
                        row.child.hide();
                        tr.removeClass('shown');
                    } else {
                        // Open this row
                        row.child(formathtml(row.data())).show();
                        if (Funcs) {
                            // IniciarTablaCove(row.data());
                        }
                        tr.addClass('shown');

                    }
                });

                // Handle click on "Expand All" button
                $('#btn-show-all-children').on('click', function () {
                    // Enumerate all rows
                    datatableVariable.rows().every(function () {
                        // If row has details collapsed
                        if (!this.child.isShown()) {
                            // Open this row
                            this.child(formathtml(this.data())).show();
                            $(this.node()).addClass('shown');
                        }
                    });
                });

                // Handle click on "Collapse All" button
                $('#btn-hide-all-children').on('click', function () {
                    // Enumerate all rows
                    datatableVariable.rows().every(function () {
                        // If row has details expanded
                        if (this.child.isShown()) {
                            // Collapse row details
                            this.child.hide();
                            $(this.node()).removeClass('shown');
                        }
                    });
                });
            }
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
                        SetDataCliente(datatableVariable.row(this).data());
                    }
                });
            }
            DataSearch = DataResults;
        }
    }
}

function CargarTablaGenericaV4FxMonitor(PostData, Tabla, Url, Configuracion,
    Seleccion, Anidada, Funcs = false, encabe = "encabezadoreporte", ordens = 1, fxnodo) {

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
    consumirAjax("POST", Url, PostData, (result) => {
        var DataResults = JSON.parse(result);
        console.log(DataResults.length);
        if (DataResults) {
            if (DataResults.length > 0) {
                DataSearch = undefined;
                var col = [];
                var keys = Object.keys(DataResults);
                encabezado = "<tr>";
                for (var i = 0; i < keys.length; i++) {
                    var key = keys[i];
                    if (i == 0) {
                        var keys2 = Object.keys(DataResults[key]);
                        for (var j = 0; j < keys2.length; j++) {
                            var key2 = keys2[j];
                            var colname = { 'data': key2 };
                            encabezado += "<th>" + key2 + "</th>"
                            col.push(colname)
                        }
                    }
                }
                encabezado += "</tr>";

                $('#' + encabe).html(encabezado);
                datatableVariable = $('#' + Tabla).DataTable({
                    responsive: false,
                    destroy: true,
                    dom: 'Bftlip',
                    columns: col,
                    data: DataResults,
                    pageLength: 5,
                    //ordering: true,              
                    autoWidth: true,
                    // order: [[ordens, 'desc']],
                    cache: false,
                    //fixedColumns: fxnodo,
                    lengthMenu: [[5, 10, 20, 50, -1], [5, 10, 20, 50, 'All']],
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
                    columnDefs: Configuracion,
                    select: dataselection,
                    scrollX: false,
                    scrollY: true,
                    fixedHeader: true,
                    orderCellsTop: true,
                    rowCallback: function (row, data, index) {
                        //  console.log(index);
                        if (data['Statement Date'] == null) {



                            if (parseInt(data['Process and Closed']) <= 3) {
                                $(row).find('td:eq(25)').css('background', '#80FF00').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                            } else if (parseInt(data['Process Payment and Closed']) > 3 && parseInt(data['Process Payment and Closed']) < 8) {
                                $(row).find('td:eq(25)').css('background', '#F4FA58').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                            } else {
                                $(row).find('td:eq(25)').css('background', '#FA5858').addClass('text-white').addClass('fw-bold').addClass('h4').addClass('text-center');
                            }
                            if (parseInt(data['Process Payment Duty']) == 3) {
                                $(row).find('td:eq(23)').css('background', '#80FF00').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                            } else {
                                $(row).find('td:eq(23)').css('background', '#FA5858').addClass('text-white').addClass('fw-bold').addClass('h4').addClass('text-center');
                            }
                        }
                        if (parseInt(data['Process Billed']) <= 1 && data['Invoice Number'].length == 0) {
                            $(row).find('td:eq(48)').css('background', '#80FF00').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                        } else if (parseInt(data['Process Billed']) == 2 && data['Invoice Number'].length == 0) {
                            $(row).find('td:eq(48)').css('background', '#F4FA58').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                        }
                        else if (parseInt(data['Process Billed']) >= 3 && data['Invoice Number'].length == 0) {
                            $(row).find('td:eq(48)').css('background', '#FA5858').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                        }
                        else if (data['Invoice Number'].length > 0) {
                            $(row).find('td:eq(48)').css('background', '#80FF00').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                        }
                        else {
                            $(row).find('td:eq(48)').css('background', '#FA5858').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                        }
                        if (parseInt(data['Process Due/Pre-File']) <= 4 && data['Notice Arrival'] == null) {
                            $(row).find('td:eq(10)').css('background', '#80FF00').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                        } else if (parseInt(data['Process Due/Pre-File']) >= 5 && parseInt(data['Process Due/Pre-File']) < 8 && data['Notice Arrival'] == null) {
                            $(row).find('td:eq(10)').css('background', '#F4FA58').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                        } else {
                            $(row).find('td:eq(10)').css('background', '#80FF00').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                        }
                    },
                    // scrollY: 300
                });

                datatableVariable.columns.adjust().draw();
                if (Anidada) {
                    $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                        var tr = $(this).closest('tr');
                        var row = datatableVariable.row(tr);

                        if (row.child.isShown()) {
                            // This row is already open - close it
                            row.child.hide();
                            tr.removeClass('shown');
                        } else {
                            // Open this row
                            row.child(formathtml(row.data())).show();
                            if (Funcs) {
                                // IniciarTablaCove(row.data());
                            }
                            tr.addClass('shown');

                        }
                    });

                    // Handle click on "Expand All" button
                    $('#btn-show-all-children').on('click', function () {
                        // Enumerate all rows
                        datatableVariable.rows().every(function () {
                            // If row has details collapsed
                            if (!this.child.isShown()) {
                                // Open this row
                                this.child(formathtml(this.data())).show();
                                $(this.node()).addClass('shown');
                            }
                        });
                    });

                    // Handle click on "Collapse All" button
                    $('#btn-hide-all-children').on('click', function () {
                        // Enumerate all rows
                        datatableVariable.rows().every(function () {
                            // If row has details expanded
                            if (this.child.isShown()) {
                                // Collapse row details
                                this.child.hide();
                                $(this.node()).removeClass('shown');
                            }
                        });
                    });
                }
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
                            SetData(datatableVariable.row(this).data());
                        }
                    });
                }

                CargarGrafica(DataResults);
                CargarCards(DataResults);
                CargarGraficaEspacio(DataResults);


            }
        }
        return
    });

}

function CargarTablaGenericaV4FxMonitorv2(PostData, Tabla, Url, Configuracion,
    Seleccion, Anidada, Funcs = false, encabe = "encabezadoreporte", ordens = 1, fxnodo) {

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
    consumirAjax("POST", Url, PostData, (result) => {
        var DataResults = JSON.parse(result);
        console.log(DataResults.length);
        if (DataResults) {
            if (DataResults.length > 0) {
                DataSearch = undefined;
                var col = [];
                var keys = Object.keys(DataResults);
                encabezado = "<tr>";
                for (var i = 0; i < keys.length; i++) {
                    var key = keys[i];
                    if (i == 0) {
                        var keys2 = Object.keys(DataResults[key]);
                        for (var j = 0; j < keys2.length; j++) {
                            var key2 = keys2[j];
                            var colname = { 'data': key2 };
                            encabezado += "<th style='white-space: nowrap; overflow: visible;'>" + key2 + "</th>"
                            col.push(colname)
                        }
                    }
                }
                encabezado += "</tr>";

                $('#' + encabe).html(encabezado);
                datatableVariable = $('#' + Tabla).DataTable({
                    responsive: false,
                    destroy: true,
                    dom: 'Bftlip',
                    columns: col,
                    data: DataResults,
                    pageLength: 5,
                    //ordering: true,              
                    autoWidth: true,
                    // order: [[ordens, 'desc']],
                    cache: false,
                    //fixedColumns: fxnodo,
                    lengthMenu: [[5, 10, 20, 50, -1], [5, 10, 20, 50, 'All']],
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
                    columnDefs: Configuracion,
                    select: dataselection,
                    scrollX: true,
                    scrollY: false,
                    fixedHeader: {
                        header: true,
                        footer: false
                    },
                    scrollY: "300px", // Altura fija para el cuerpo
                    paging: false,
                    orderCellsTop: true,
                    rowCallback: function (row, data, index) {
                        //  console.log(index);
                        if (data['Statement Date'] == null) {



                            if (parseInt(data['Process and Closed']) <= 3) {
                                $(row).find('td:eq(25)').css('background', '#80FF00').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                            } else if (parseInt(data['Process Payment and Closed']) > 3 && parseInt(data['Process Payment and Closed']) < 8) {
                                $(row).find('td:eq(25)').css('background', '#F4FA58').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                            } else {
                                $(row).find('td:eq(25)').css('background', '#FA5858').addClass('text-white').addClass('fw-bold').addClass('h4').addClass('text-center');
                            }
                            if (parseInt(data['Process Payment Duty']) == 3) {
                                $(row).find('td:eq(23)').css('background', '#80FF00').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                            } else {
                                $(row).find('td:eq(23)').css('background', '#FA5858').addClass('text-white').addClass('fw-bold').addClass('h4').addClass('text-center');
                            }
                        }
                        if (parseInt(data['Process Billed']) <= 1 && data['Invoice Number'].length == 0) {
                            $(row).find('td:eq(48)').css('background', '#80FF00').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                        } else if (parseInt(data['Process Billed']) == 2 && data['Invoice Number'].length == 0) {
                            $(row).find('td:eq(48)').css('background', '#F4FA58').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                        }
                        else if (parseInt(data['Process Billed']) >= 3 && data['Invoice Number'].length == 0) {
                            $(row).find('td:eq(48)').css('background', '#FA5858').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                        }
                        else if (data['Invoice Number'].length > 0) {
                            $(row).find('td:eq(48)').css('background', '#80FF00').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                        }
                        else {
                            $(row).find('td:eq(48)').css('background', '#FA5858').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                        }
                        if (parseInt(data['Process Due/Pre-File']) <= 4 && data['Notice Arrival'] == null) {
                            $(row).find('td:eq(10)').css('background', '#80FF00').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                        } else if (parseInt(data['Process Due/Pre-File']) >= 5 && parseInt(data['Process Due/Pre-File']) < 8 && data['Notice Arrival'] == null) {
                            $(row).find('td:eq(10)').css('background', '#F4FA58').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                        } else {
                            $(row).find('td:eq(10)').css('background', '#80FF00').addClass('text-dark').addClass('fw-bold').addClass('h4').addClass('text-center');
                        }
                    },
                    // scrollY: 300
                });

                datatableVariable.columns.adjust().draw();
                if (Anidada) {
                    $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                        var tr = $(this).closest('tr');
                        var row = datatableVariable.row(tr);

                        if (row.child.isShown()) {
                            // This row is already open - close it
                            row.child.hide();
                            tr.removeClass('shown');
                        } else {
                            // Open this row
                            row.child(formathtml(row.data())).show();
                            if (Funcs) {
                                // IniciarTablaCove(row.data());
                            }
                            tr.addClass('shown');

                        }
                    });

                    // Handle click on "Expand All" button
                    $('#btn-show-all-children').on('click', function () {
                        // Enumerate all rows
                        datatableVariable.rows().every(function () {
                            // If row has details collapsed
                            if (!this.child.isShown()) {
                                // Open this row
                                this.child(formathtml(this.data())).show();
                                $(this.node()).addClass('shown');
                            }
                        });
                    });

                    // Handle click on "Collapse All" button
                    $('#btn-hide-all-children').on('click', function () {
                        // Enumerate all rows
                        datatableVariable.rows().every(function () {
                            // If row has details expanded
                            if (this.child.isShown()) {
                                // Collapse row details
                                this.child.hide();
                                $(this.node()).removeClass('shown');
                            }
                        });
                    });
                }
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
                            SetData(datatableVariable.row(this).data());
                        }
                    });
                }

                CargarGrafica(DataResults);
                CargarCards(DataResults);
                CargarGraficaEspacio(DataResults);


            }
        }
        return
    });

}


function OnlyDecimal(txt) {
    $("input[id*='" + txt + "']").keydown(function (event) {


        if (event.shiftKey == true) {
            event.preventDefault();
        }

        if ((event.keyCode >= 48 && event.keyCode <= 57) ||
            (event.keyCode >= 96 && event.keyCode <= 105) ||
            event.keyCode == 8 || event.keyCode == 9 || event.keyCode == 37 ||
            event.keyCode == 39 || event.keyCode == 46 || event.keyCode == 190) {

        } else {
            event.preventDefault();
        }

        if ($(this).val().indexOf('.') !== -1 && event.keyCode == 190)
            event.preventDefault();
        //if a decimal has been added, disable the "."-button

    });
}
function CargarTablaGenericaV4Sub(PostData, Tabla, Url, Configuracion, Seleccion, Anidada, Cove) {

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
    DataResults = AjaxCallSinMSJ('POST', Url, PostData, false, false);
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
                        encabezado += "<th>" + key2 + "</th>"
                        col.push(colname)
                    }
                }
            }
            encabezado += "</tr>";

            $('#encabezadoreporte' + Cove).html(encabezado);
            datatableVariable = $('#' + Tabla).DataTable({
                responsive: true,
                destroy: true,
                dom: 'BRfrtlip',
                columns: col,
                data: DataResults,
                pageLength: 10,
                ordering: true,
                autoWidth: false,
                cache: false,
                lengthMenu: [[10, 20, 50, -1], [10, 10, 50, 'Todos']],
                buttons: [
                    {
                        extend: 'collection',
                        text: '<span class="fas fa-download"></span> Exportar',
                        className: "cust",
                        buttons: [
                            {
                                extend: 'copyHtml5',
                                text: '<span class="fa fa-clone"></span> Copiar',
                                titleAttr: 'Copiar',
                                className: "copiar",
                            },
                            {
                                extend: 'excelHtml5',
                                text: '<span class="fas fa-file-excel"></span> Exportar a Excel',
                                titleAttr: "Exportar a Excel",
                                message: "Exportar a Excel",
                                title: "Reporte_Ctos",
                                className: "excel",
                            },
                        ],
                    }],
                columnDefs: Configuracion,
                select: dataselection,
            });
            datatableVariable.columns.adjust().draw();
            if (Anidada) {
                $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                    var tr = $(this).closest('tr');
                    var row = datatableVariable.row(tr);

                    if (row.child.isShown()) {
                        // This row is already open - close it
                        row.child.hide();
                        tr.removeClass('shown');
                    } else {
                        // Open this row
                        row.child(formathtml(row.data())).show();

                        tr.addClass('shown');

                    }
                });

                // Handle click on "Expand All" button
                $('#btn-show-all-children').on('click', function () {
                    // Enumerate all rows
                    datatableVariable.rows().every(function () {
                        // If row has details collapsed
                        if (!this.child.isShown()) {
                            // Open this row
                            this.child(formathtml(this.data())).show();
                            $(this.node()).addClass('shown');
                        }
                    });
                });

                // Handle click on "Collapse All" button
                $('#btn-hide-all-children').on('click', function () {
                    // Enumerate all rows
                    datatableVariable.rows().every(function () {
                        // If row has details expanded
                        if (this.child.isShown()) {
                            // Collapse row details
                            this.child.hide();
                            $(this.node()).removeClass('shown');
                        }
                    });
                });
            }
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
function CargarTablaKipSeg(PostData, Tabla, Url, Configuracion, Seleccion, Anidada, Encs) {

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
    DataResults = AjaxCallSinMSJ('POST', Url, PostData, false, false);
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
                        encabezado += "<th>" + key2 + "</th>"
                        col.push(colname)
                    }
                }
            }
            encabezado += "</tr>";

            $('#' + Encs).html(encabezado);
            datatableVariableKipS = $('#' + Tabla).DataTable({
                responsive: true,
                destroy: true,
                dom: 'BRfrtlip',
                columns: col,
                data: DataResults,
                pageLength: 10,
                ordering: true,
                autoWidth: false,
                cache: false,
                lengthMenu: [[10, 20, 50, -1], [10, 10, 50, 'Todos']],
                buttons: [
                    {
                        extend: 'collection',
                        text: '<span class="fas fa-download"></span> Exportar',
                        className: "cust",
                        buttons: [
                            {
                                extend: 'copyHtml5',
                                text: '<span class="fa fa-clone"></span> Copiar',
                                titleAttr: 'Copiar',
                                className: "copiar",
                            },
                            {
                                extend: 'excelHtml5',
                                text: '<span class="fas fa-file-excel"></span> Exportar a Excel',
                                titleAttr: "Exportar a Excel",
                                message: "Exportar a Excel",
                                title: "Reporte_Ctos",
                                className: "excel",
                            },
                        ],
                    }],
                columnDefs: Configuracion,
                select: dataselection,
            });
            datatableVariableKipS.columns.adjust().draw();
            if (Anidada) {
                $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                    var tr = $(this).closest('tr');
                    var row = datatableVariableKipS.row(tr);

                    if (row.child.isShown()) {
                        // This row is already open - close it
                        row.child.hide();
                        tr.removeClass('shown');
                    } else {
                        // Open this row
                        row.child(formathtml(row.data())).show();


                        tr.addClass('shown');

                    }
                });

                // Handle click on "Expand All" button
                $('#btn-show-all-children').on('click', function () {
                    // Enumerate all rows
                    datatableVariableKipS.rows().every(function () {
                        // If row has details collapsed
                        if (!this.child.isShown()) {
                            // Open this row
                            this.child(formathtml(this.data())).show();
                            $(this.node()).addClass('shown');
                        }
                    });
                });

                // Handle click on "Collapse All" button
                $('#btn-hide-all-children').on('click', function () {
                    // Enumerate all rows
                    datatableVariableKipS.rows().every(function () {
                        // If row has details expanded
                        if (this.child.isShown()) {
                            // Collapse row details
                            this.child.hide();
                            $(this.node()).removeClass('shown');
                        }
                    });
                });
            }
            if (Seleccion) {
                $('#' + Tabla + ' tbody').on('click', 'tr', function () {
                    datas = [];
                    if ($(this).hasClass('selected')) {
                        $(this).removeClass('selected');
                    }
                    else {
                        datas.push(datatableVariableKipS.row($(this)).data());
                        datatableVariableKipS.$('tr.selected').removeClass('selected');
                        $(this).addClass('selected');
                        //console.log(datas);
                        //SetData(datatableVariable.row(this).data());
                    }
                });
            }
        }
    }
}
function CargarTablaGenericaV5(PostData, Tabla, Url, Configuracion, Seleccion, Anidada, encabezadom) {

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
    DataResults = AjaxCallSinMSJ('POST', Url, PostData, false, false);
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
                        encabezado += "<th>" + key2 + "</th>"
                        col.push(colname)
                    }
                }
            }
            encabezado += "</tr>";

            $('#' + encabezadom).html(encabezado);
            var datatableVariableN = $('#' + Tabla).DataTable({
                responsive: true,
                destroy: true,
                dom: 'BRfrtlip',
                columns: col,
                data: DataResults,
                pageLength: 10,
                ordering: true,
                autoWidth: false,
                cache: false,
                lengthMenu: [[10, 20, 50, -1], [10, 10, 50, 'Todos']],
                buttons: [
                    {
                        extend: 'collection',
                        text: '<span class="fas fa-download"></span> Exportar',
                        className: "cust",
                        buttons: [
                            {
                                extend: 'copyHtml5',
                                text: '<span class="fa fa-clone"></span> Copiar',
                                titleAttr: 'Copiar',
                                className: "copiar",
                            },
                            {
                                extend: 'excelHtml5',
                                text: '<span class="fas fa-file-excel"></span> Exportar a Excel',
                                titleAttr: "Exportar a Excel",
                                message: "Exportar a Excel",
                                title: "Reporte_Ctos",
                                className: "excel",
                            },
                        ],
                    }],
                columnDefs: Configuracion,
                select: dataselection,
            });
            datatableVariableN.columns.adjust().draw();
            $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                var tr = $(this).closest('tr');
                var row = datatableVariableN.row(tr);

                if (row.child.isShown()) {
                    // This row is already open - close it
                    row.child.hide();
                    tr.removeClass('shown');
                } else {
                    // Open this row
                    row.child(formathtml(row.data())).show();
                    tr.addClass('shown');
                }
            });

            // Handle click on "Expand All" button
            $('#btn-show-all-children').on('click', function () {
                // Enumerate all rows
                datatableVariableN.rows().every(function () {
                    // If row has details collapsed
                    if (!this.child.isShown()) {
                        // Open this row
                        this.child(formathtml(this.data())).show();
                        $(this.node()).addClass('shown');
                    }
                });
            });

            // Handle click on "Collapse All" button
            $('#btn-hide-all-children').on('click', function () {
                // Enumerate all rows
                datatableVariableN.rows().every(function () {
                    // If row has details expanded
                    if (this.child.isShown()) {
                        // Collapse row details
                        this.child.hide();
                        $(this.node()).removeClass('shown');
                    }
                });
            });

            if (Seleccion) {
                $('#' + Tabla + ' tbody').on('click', 'tr', function () {
                    datas = [];
                    if ($(this).hasClass('selected')) {
                        $(this).removeClass('selected');
                    }
                    else {
                        datas.push(datatableVariableN.row($(this)).data());
                        datatableVariableN.$('tr.selected').removeClass('selected');
                        $(this).addClass('selected');
                        //console.log(datas);
                        console.log(Tabla, datatableVariableN.row(this).data());
                        if (Tabla === "tblinfoReglas") {
                            SetDataReglas(datatableVariableN.row(this).data());
                        }
                        if (Tabla === "tblinfoValidaciones") {
                            SetDataValidaciones(datatableVariableN.row(this).data());
                        }
                    }
                });
            }
        }
    }
}
function CargarTablaGenericaAgrupadaConHeaders(PostData, Tabla, Url, Configuracion, groupColumn1, groupColumn2, Seleccion, Encb = "encabezadoreporte") {
    $('#' + Tabla + ' thead').empty();
    $('#' + Tabla + ' tbody').empty();
    $('#' + Tabla + ' tbody').attr("onclick", "").unbind("click");

    consumirAjax("POST", Url, PostData, (result) => {
        var DataResults = JSON.parse(result);
        if (DataResults && DataResults.length > 0) {
            // Preparar columnas
            var col = [];
            var encabezado = "";
            var keys = Object.keys(DataResults[0]);

            // Generar el string del encabezado
            keys.forEach(key => {
                var colname = { 'data': key };

                if (key !== "TypeControl") {
                    if (key !== "Control") {
                        encabezado += "<th>" + key + "</th>";
                    }
                }
                col.push(colname);

            });
            encabezado = "<tr>" + encabezado + "</tr>";

            // Ocultar el encabezado principal ya que lo mostraremos en cada grupo
            $('#' + Encb).html("").hide();

            // Crear DataTable
            datatableVariable = $('#' + Tabla).DataTable({
                responsive: true,
                destroy: true,
                dom: 'BRfrtlip',
                columns: col,
                data: DataResults,
                pageLength: 10,
                ordering: true,
                autoWidth: false,
                cache: false,
                lengthMenu: [[5, 10, 20, -1], [5, 10, 20, 'Todos']],
                buttons: [
                    {
                        extend: 'collection',
                        text: '<span class="fas fa-download"></span> Exportar',
                        className: "cust",
                        buttons: [
                            {
                                extend: 'copyHtml5',
                                text: '<span class="fa fa-clone"></span> Copiar',
                                titleAttr: 'Copiar',
                                className: "copiar",
                            },
                            {
                                extend: 'excelHtml5',
                                text: '<span class="fa fa-file-excel"></span> Exportar a Excel',
                                titleAttr: "Exportar a Excel",
                                message: "Exportar a Excel",
                                title: "Reporte_Descargas",
                                className: "excel",
                            },
                        ],
                    }
                ],
                columnDefs: Configuracion,
                select: Seleccion ? {
                    style: 'os',
                    selector: 'td:first-child'
                } : false,
                "order": [[groupColumn1, 'asc'], [groupColumn2, 'asc']],
                "drawCallback": function (settings) {
                    var api = this.api();
                    var rows = api.rows({ page: 'current' }).nodes();
                    var lastGroup1 = null;
                    var lastGroup2 = null;

                    api.rows({ page: 'current' }).data().each(function (row, i) {
                        var currentGroup1 = row[groupColumn1];
                        var currentGroup2 = row[groupColumn2];

                        // Primer nivel de agrupación (TypeControl)
                        if (lastGroup1 !== currentGroup1) {
                            // Insertar header del grupo principal
                            $(rows).eq(i).before(
                                '<tr class="group-level1"><td colspan="' + (col.length - 2) + '">' +
                                '<table class="subtable-header" width="100%"><thead>' + encabezado + '</thead></table>' +
                                '</td></tr>' +
                                '<tr class="group-level1-title"><td colspan="' + (col.length - 2) + '" class="headerGrupoNivel1">' +
                                '<b>' + currentGroup1 + '</b></td></tr>'
                            );
                            lastGroup1 = currentGroup1;
                            lastGroup2 = null; // Reset para el segundo nivel
                        }

                        // Segundo nivel de agrupación (Control)
                        if (lastGroup2 !== currentGroup2) {
                            $(rows).eq(i).before(
                                '<tr class="group-level2"><td colspan="' + (col.length - 2) + '" class="headerGrupoNivel2 pl-4">' +
                                '<i class="fas fa-folder-open mr-2"></i>' + currentGroup2 + '</td></tr>'
                            );
                            lastGroup2 = currentGroup2;
                        }
                    });
                }
            });

            // Ajustar columnas y dibujar tabla
            datatableVariable.columns.adjust().draw();

            // Manejar selección si está habilitada
            if (Seleccion) {
                $('#' + Tabla + ' tbody').on('click', 'tr:not(.group-level1):not(.group-level2):not(.group-level1-title)', function () {
                    datas = [];
                    if ($(this).hasClass('selected')) {
                        $(this).removeClass('selected');
                    } else {
                        datas.push(datatableVariable.row($(this)).data());
                        datatableVariable.$('tr.selected').removeClass('selected');
                        $(this).addClass('selected');
                    }
                });
            }

            // Manejar clic en grupos para expandir/colapsar
            $('#' + Tabla + ' tbody').on('click', 'tr.group-level1-title', function () {
                var group = $(this);
                var rowsToToggle = group.nextUntil('tr.group-level1-title');
                rowsToToggle.toggle();
                group.find('b').toggleClass('collapsed');
            });

            $('#' + Tabla + ' tbody').on('click', 'tr.group-level2', function () {
                var group = $(this);
                var rowsToToggle = group.nextUntil('tr.group-level1-title, tr.group-level2');
                rowsToToggle.toggle();
                group.find('i').toggleClass('fa-folder-open fa-folder');
            });
        }
    });
} function CargarTablaAgrupada(PostData, Tabla, Url, Configuracion, groupColumn, Seleccion, Encb = "encabezadoreporte") {
    $('#' + Tabla + ' thead').empty();
    $('#' + Tabla + ' tbody').empty();
    $('#' + Tabla + ' tbody').attr("onclick", "").unbind("click");
    DataResults = AjaxCallSinMSJ('POST', Url, PostData, false, false);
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
                        encabezado += "<th>" + key2 + "</th>"
                        col.push(colname)
                    }
                }
            }
            encabezado += "</tr>";

            $('#' + Encb).html(encabezado);
            datatableVariable = $('#' + Tabla).DataTable({
                responsive: true,
                destroy: true,
                dom: 'BRfrtlip',
                columns: col,
                data: DataResults,
                pageLength: 10,
                ordering: true,
                autoWidth: false,
                cache: false,
                lengthMenu: [[5, 10, 20, -1], [5, 10, 20, 'Todos']],
                buttons: [
                    {
                        extend: 'collection',
                        text: '<span class="fas fa-download"></span> Exportar',
                        className: "cust",
                        buttons: [
                            {
                                extend: 'copyHtml5',
                                text: '<span class="fa fa-clone"></span> Copiar',
                                titleAttr: 'Copiar',
                                className: "copiar",
                            },
                            {
                                extend: 'excelHtml5',
                                text: '<span class="fa fa-file-excel"></span> Exportar a Excel',
                                titleAttr: "Exportar a Excel",
                                message: "Exportar a Excel",
                                title: "Reporte_Descargas",
                                className: "excel",
                            },
                        ],
                    }],
                columnDefs: Configuracion,
                select: {
                    style: 'os',
                    selector: 'td:first-child'
                },
                "order": [[groupColumn, 'asc']],
                "drawCallback": function (settings) {
                    var api = this.api();
                    var rows = api.rows({ page: 'current' }).nodes();
                    var last = null;

                    api.column(groupColumn, { page: 'current' }).data().each(function (group, i) {
                        if (last !== group) {
                            var classtext = "";
                            var ngroup = "";
                            if (group.includes("Detenida")) {
                                classtext = "text-warning";
                                ngroup = group.replace('Detenida', 'Detenidas');
                            } else if (group.includes("Cancelada")) {
                                classtext = "text-danger";
                                ngroup = group.replace('Cancelada', 'Canceladas');
                            }
                            else if (group.includes("Terminada")) {
                                classtext = "text-success";
                                ngroup = group.replace('Terminada', 'Terminadas');
                            }
                            else {
                                classtext = "text-primary";
                                ngroup = group;
                            }
                            $(rows).eq(i).before(

                                '<tr class="group"><td colspan="20" class="headerGrupotbl ' + classtext + '"><b>' + ngroup + '</b></td></tr>'

                            );

                            last = group;
                        }
                    });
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
                    }
                });
            }
            $('#' + Tabla + ' tbody').on('click', 'tr.group', function () {
                var currentOrder = datatableVariable.order()[0];
                if (currentOrder[0] === groupColumn && currentOrder[1] === 'asc') {
                    datatableVariable.order([groupColumn, 'desc']).draw();
                }
                else {
                    datatableVariable.order([groupColumn, 'asc']).draw();
                }
            });
        }
    }
}
function CargarTablaAgrupadaAsignador(PostData, Tabla, Url, Configuracion, groupColumn, Seleccion, groupColumn2) {
    $('#' + Tabla + ' thead').empty();
    $('#' + Tabla + ' tbody').empty();
    $('#' + Tabla + ' tbody').attr("onclick", "").unbind("click");
    DataResults = AjaxCallSinMSJ('POST', Url, PostData, false, false);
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
                        encabezado += "<th>" + key2 + "</th>"
                        col.push(colname)
                    }
                }
            }
            encabezado += "</tr>";

            $('#encabezadoreporte').html(encabezado);
            datatableVariable = $('#' + Tabla).DataTable({
                responsive: true,
                destroy: true,
                dom: 'BRfrtlip',
                columns: col,
                data: DataResults,
                pageLength: 10,
                ordering: true,
                autoWidth: false,
                cache: false,
                lengthMenu: [[5, 10, 20, -1], [5, 10, 20, 'Todos']],
                buttons: [
                    {
                        extend: 'collection',
                        text: '<span class="fas fa-download"></span> Exportar',
                        className: "cust",
                        buttons: [
                            {
                                extend: 'copyHtml5',
                                text: '<span class="fa fa-clone"></span> Copiar',
                                titleAttr: 'Copiar',
                                className: "copiar",
                            },
                            {
                                extend: 'excelHtml5',
                                text: '<span class="fa fa-file-excel"></span> Exportar a Excel',
                                titleAttr: "Exportar a Excel",
                                message: "Exportar a Excel",
                                title: "Reporte_Descargas",
                                className: "excel",
                            },
                        ],
                    }],
                columnDefs: Configuracion,
                createdRow: function (row, data, dataIndex) {
                    //console.log(data);
                    if (data.Urgente) {
                        $(row).addClass('table-danger');
                    }
                },
                select: {
                    style: 'os',
                    selector: 'td:first-child'
                },
                "order": [[groupColumn2, 'asc'], [groupColumn, 'asc']],
                rowGroup: {
                    dataSrc: ["Sucursal", "Sector"]
                },
                /* "drawCallback": function (settings) {
                       var api = this.api();
                       var rows = api.rows({ page: 'current' }).nodes();
                       var last = null;
   
                      api.column(groupColumn, { page: 'current' }).data().each(function (group, i) {
                           if (last !== group) {
                               var classtext = "";
                               var ngroup = "";
                               if (group.includes("Detenida")) {
                                   classtext = "text-warning";
                                   ngroup = group.replace('Detenida', 'Detenidas');
                               } else if (group.includes("Cancelada")) {
                                   classtext = "text-danger";
                                   ngroup = group.replace('Cancelada', 'Canceladas');
                               }
                               else if (group.includes("Terminada")) {
                                   classtext = "text-success";
                                   ngroup = group.replace('Terminada', 'Terminadas');
                               }
                               else {
                                   classtext = "text-primary";
                                   ngroup = group;
                               }
                               $(rows).eq(i).before(
   
                                   '<tr class="group"><td colspan="20" class="headerGrupotbl ' + classtext + '"><b>' + ngroup + '</b></td></tr>'
   
                               );
   
                               last = group;
                           }
                       });
                   }*/
            });
            /*   datatableVariable.columns.adjust().draw();
                 $('#' + Tabla + ' tbody').on('click', 'tr.group', function () {
                   var currentOrder = datatableVariable.order()[0];
                   if (currentOrder[0] === groupColumn && currentOrder[1] === 'asc') {
                       datatableVariable.order([groupColumn, 'desc']).draw();
                   }
                   else {
                       datatableVariable.order([groupColumn, 'asc']).draw();
                   }
               });*/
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
                    }
                });
            }

        }
    }
}
function Llenarddls(CatalogoObj, Extra, Agrupado, EsUSA) {
    var TipoCat = "CargaCatalogos";
    if (Agrupado) {
        TipoCat = "CargaCatalogosAgrupados"
    }
    FillComboHtml(CatalogoObj["Combo"],
        '../RH/RegistraCandidato.aspx/' + TipoCat,
        "{'Catalogo':'" + CatalogoObj["Catalogo"] + "','Extra':'" + Extra + "','EsUSA':'" + EsUSA + "'}")
    $("#" + CatalogoObj["Combo"]).select2({
        placeholder: {
            'id': '-1',
            'text': CatalogoObj["Leyenda"],
            'width': '100%',
        },
        allowClear: true,
        width: '100%',
        dropdownAutoWidth: true
    });
    $("#" + CatalogoObj["Combo"]).val("-1").trigger("change");
}
function CargarTablaMisGlosas(PostData, Tabla, Url, Configuracion, Seleccion, Anidada, Funcs = false, encabe = "encabezadoreporte", ordens = 1) {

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
    DataResults = AjaxCallSinMSJ('POST', Url, PostData, false, false);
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
                        encabezado += "<th>" + key2 + "</th>"
                        col.push(colname)
                    }
                }
            }
            encabezado += "</tr>";

            $('#' + encabe).html(encabezado);
            datatableVariable = $('#' + Tabla).DataTable({
                responsive: true,
                destroy: true,
                dom: 'BRfrtlip',
                columns: col,
                data: DataResults,
                pageLength: 10,
                //ordering: true,
                autoWidth: false,
                // order: [[ordens, 'desc']],
                cache: false,
                lengthMenu: [[10, 20, 50, -1], [10, 10, 50, 'Todos']],
                buttons: [
                    {
                        extend: 'collection',
                        text: '<span class="fas fa-download"></span> Exportar',
                        className: "cust",
                        buttons: [
                            {
                                extend: 'copyHtml5',
                                text: '<span class="fa fa-clone"></span> Copiar',
                                titleAttr: 'Copiar',
                                className: "copiar",
                            },
                            {
                                extend: 'excelHtml5',
                                text: '<span class="fas fa-file-excel"></span> Exportar a Excel',
                                titleAttr: "Exportar a Excel",
                                message: "Exportar a Excel",
                                title: "Reporte_Ctos",
                                className: "excel",
                            },
                        ],
                    }],
                columnDefs: Configuracion,
                select: dataselection,
                createdRow: function (row, data, dataIndex) {
                    if (data.Acciones) {
                        if (data.Acciones.includes('G') && data.Acciones.includes('V') && data.Acciones.includes('P')) {
                            $(row).addClass('table-success');
                        }/* else if (data.Acciones.includes('G') && data.Acciones.includes('V')){

                        }
                        else if (data.Acciones.includes('G') && data.Acciones.includes('P')) {

                        }
                        else if (data.Acciones.includes('V') && data.Acciones.includes('P')) {

                        }*/
                        else if (data.Acciones.includes('G')) {
                            $(row).addClass('table-danger');
                        }
                        else if (data.Acciones.includes('V')) {
                            $(row).addClass('table-warning');
                        }
                        else if (data.Acciones.includes('P')) {
                            $(row).addClass('table-primary');
                        }
                    }
                },
            });
            datatableVariable.columns.adjust().draw();
            if (Anidada) {
                $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                    var tr = $(this).closest('tr');
                    var row = datatableVariable.row(tr);

                    if (row.child.isShown()) {
                        // This row is already open - close it
                        row.child.hide();
                        tr.removeClass('shown');
                    } else {
                        // Open this row
                        row.child(formathtml(row.data())).show();
                        if (Funcs) {
                            IniciarTablaCove(row.data());
                        }
                        tr.addClass('shown');

                    }
                });

                // Handle click on "Expand All" button
                $('#btn-show-all-children').on('click', function () {
                    // Enumerate all rows
                    datatableVariable.rows().every(function () {
                        // If row has details collapsed
                        if (!this.child.isShown()) {
                            // Open this row
                            this.child(formathtml(this.data())).show();
                            $(this.node()).addClass('shown');
                        }
                    });
                });

                // Handle click on "Collapse All" button
                $('#btn-hide-all-children').on('click', function () {
                    // Enumerate all rows
                    datatableVariable.rows().every(function () {
                        // If row has details expanded
                        if (this.child.isShown()) {
                            // Collapse row details
                            this.child.hide();
                            $(this.node()).removeClass('shown');
                        }
                    });
                });
            }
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
function AjaxAction(data, URL) {
    DataResults = AjaxCall('POST', URL, data);
    $.each(DataResults, function (i, item) {
        Exito = item.Exito.toString();
        Mensaje = item.Descripcion.toString();
        if (Exito == "0") {
            //MensajeToast("right", "top", "Error!", Mensaje, "error");
        }
        else {
            //MensajeToast("right", "top", "Exito!", Mensaje, "success");
            CargaInformacion();
            Limpiar();
        }
    });
}
function IniciaModProceso(data) {
    DataResults = AjaxCall('POST', '../RH/Procesos.aspx/IniciarProceso', data);
    $.each(DataResults, function (i, item) {
        Exito = item.Exito.toString();
        Mensaje = item.Descripcion.toString();
        if (Exito == "0") {
            //MensajeToast("right", "top", "Error!", Mensaje, "error");
        }
        else {
            //MensajeToast("right", "top", "Exito!", Mensaje, "success");
        }
    });
}
function ipLookUp() {
    var pais = "";
    $.ajax({
        url: "http://ip-api.com/json",
        async: false,
        success: function (dat) {
            pais = dat.countryCode
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            //MensajeToast("right", "top", errorThrown, "Error" + textStatus, "error");
        }
    });
    return pais;
}
function CargarTablaGenericaV4Picking(PostData, Tabla, Url, Configuracion,
    Seleccion, NombreArchivo, Anidada, encabezadot = 'encabezadoreporte',
    Btns, menucontextual
) {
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
    DataResults = AjaxCallSinMSJ('POST', Url, PostData, false, false);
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

            $('#' + encabezadot).html(encabezado);
            var datatableVariable = $('#' + Tabla).DataTable({
                //responsive: true,
                destroy: true,
                dom: 'BRfrtlip',
                columns: col,
                data: DataResults,
                pageLength: 10,
                ordering: true,
                autoWidth: false,
                cache: false,
                //colReorder: true,
                lengthMenu: [[10, 25, 50, -1], [10, 25, 50, 'All']],
                buttons: Btns,
                oLanguage: {
                    sSearch: "Quick Search:"
                },
                columnDefs: Configuracion,
                columns: col,
                data: DataResults,
                select: dataselection,


            });
            datatableVariable.columns.adjust().draw();

            $(document).contextmenu({
                delegate: ".dataTable td",
                menu: menucontextual,
                select: function (event, ui) {
                    var $row = ui.target.closest('tr');
                    var rowData = datatableVariable.row($row).data();
                    var celltext = ui.target.text();
                    var colvindex = ui.target.parent().children().index(ui.target);
                    var colindex = $('table tbody tr td:eq(' + colvindex + ')').data('column-index');

                    switch (ui.cmd) {
                        case "pbl":
                            imprimeBL(rowData);
                            break;
                        case "prelease":
                            imprimeRelease(rowData);
                            break;
                        case "pblNippon":
                            imprimeBLNippon(rowData);
                            break;
                        case "pfacturamccain":
                            imprimeFacturaMCCain(rowData);
                            break;
                    }
                }
            });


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
                        SetData(datatableVariable.row(this).data());
                    }
                });
            }

            if (Anidada) {
                $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                    var tr = $(this).closest('tr');
                    var row = datatableVariable.row(tr);
                    //console.log(row.data());
                    if (row.child.isShown()) {
                        // This row is already open - close it
                        row.child.hide();
                        tr.removeClass('shown');
                    } else {
                        // Open this row
                        row.child(formathtml(row.data())).show();
                        InitTablaStaticNested("tblinfo" + row.data().ID);
                        tr.addClass('shown');
                    }
                });
            }

            datatableVariable.columns.adjust().draw();
        }
    }
}
function CargarTablaPendientesGlosa(PostData, Tabla, Url, Configuracion, Seleccion, Anidada, Funcs = false) {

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
    DataResults = AjaxCallSinMSJ('POST', Url, PostData, false, false);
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
                        encabezado += "<th>" + key2 + "</th>"
                        col.push(colname)
                    }
                }
            }
            encabezado += "</tr>";

            $('#encabezadoreporte').html(encabezado);
            datatableVariable = $('#' + Tabla).DataTable({
                responsive: true,
                destroy: true,
                dom: 'BRfrtlip',
                columns: col,
                data: DataResults,
                pageLength: 10,
                ordering: true,
                autoWidth: false,
                cache: false,
                lengthMenu: [[10, 20, 50, -1], [10, 10, 50, 'Todos']],
                buttons: [
                    {
                        extend: 'collection',
                        text: '<span class="fas fa-download"></span> Exportar',
                        className: "cust",
                        buttons: [
                            {
                                extend: 'copyHtml5',
                                text: '<span class="fa fa-clone"></span> Copiar',
                                titleAttr: 'Copiar',
                                className: "copiar",
                            },
                            {
                                extend: 'excelHtml5',
                                text: '<span class="fas fa-file-excel"></span> Exportar a Excel',
                                titleAttr: "Exportar a Excel",
                                message: "Exportar a Excel",
                                title: "Reporte_Ctos",
                                className: "excel",
                            },
                        ],
                    }],
                columnDefs: Configuracion,
                select: dataselection,
                createdRow: function (row, data, dataIndex) {
                    //console.log(data);
                    if (data.Urgente) {
                        $(row).addClass('table-danger');
                    }
                }

            });
            datatableVariable.columns.adjust().draw();
            if (Anidada) {
                $('#' + Tabla + ' tbody').on('click', 'td.details-control', function () {
                    var tr = $(this).closest('tr');
                    var row = datatableVariable.row(tr);

                    if (row.child.isShown()) {
                        // This row is already open - close it
                        row.child.hide();
                        tr.removeClass('shown');
                    } else {
                        // Open this row
                        row.child(formathtml(row.data())).show();
                        if (Funcs) {
                            IniciarTablaCove(row.data());
                        }
                        tr.addClass('shown');

                    }
                });

                // Handle click on "Expand All" button
                $('#btn-show-all-children').on('click', function () {
                    // Enumerate all rows
                    datatableVariable.rows().every(function () {
                        // If row has details collapsed
                        if (!this.child.isShown()) {
                            // Open this row
                            this.child(formathtml(this.data())).show();
                            $(this.node()).addClass('shown');
                        }
                    });
                });

                // Handle click on "Collapse All" button
                $('#btn-hide-all-children').on('click', function () {
                    // Enumerate all rows
                    datatableVariable.rows().every(function () {
                        // If row has details expanded
                        if (this.child.isShown()) {
                            // Collapse row details
                            this.child.hide();
                            $(this.node()).removeClass('shown');
                        }
                    });
                });
            }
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
function crearObjetoEntidad(entidad, mapeoCampos = {}, arrays = [], valoresFijos = {}) {
    try {
        var objeto = {};

        // 1. Asignar valores del mapeo de campos (pueden ser selectores o valores directos)
        for (var propiedad in mapeoCampos) {
            var valorOrSelector = mapeoCampos[propiedad];

            // Si el valor empieza con # o . asumimos que es un selector
            if (typeof valorOrSelector === 'string' && (valorOrSelector.startsWith('#') || valorOrSelector.startsWith('.'))) {
                // Es un selector HTML
                var selector = valorOrSelector;

                if ($(selector).is(':checkbox')) {
                    objeto[propiedad] = $(selector).is(':checked');
                } else if ($(selector).is('select')) {
                    objeto[propiedad] = $(selector).val() || 0;
                } else {
                    var valor = $(selector).val();
                    objeto[propiedad] = valor === "" ? null : valor;
                }
            } else {
                // Es un valor directo
                objeto[propiedad] = valorOrSelector;
            }
        }

        // 2. Asignar arrays si existen
        arrays.forEach(arr => {
            objeto[arr.nombre] = arr.valor;
        });

        // 3. Asignar valores fijos (tienen máxima prioridad)
        for (var key in valoresFijos) {
            objeto[key] = valoresFijos[key];
        }

        // 4. Asignar Acción basada en ID (INSERT/UPDATE)
        objeto.Accion = (objeto.ID === "0" || objeto.ID === 0 || !objeto.ID) ? "INSERT" : "UPDATE";

        return objeto;

    } catch (e) {
        console.error("Error al crear objeto " + entidad + ":", e);
        MensajeToast('Error', 'Error al crear objeto ' + entidad, 'error');
        return null;
    }
}
function getDatosSucursalE(ListaPref, pref) {
    try {
        var ResultsSucursal = AjaxCallSinMSJ('POST', '../app/WsSlamGlosador.asmx/ObtieneSucursal', JSON.stringify({ strValor: ListaPref }), false, true);
        if (ResultsSucursal) {
            if (ResultsSucursal.length > 0) {
                $('#ddlSucursalF').children().remove();
                $('#ddlSucursalF').append($('<option>').val("").text("Todas las sucursales"));
                $.map(ResultsSucursal, (item, key) => {
                    $('#ddlSucursalF').append($('<option>').val(item.pref).text(item.nombre));
                });
                $('#ddlSucursalF').val("");
                $('#ddlSucursalF').select2();
            }
        }
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
};
function getDatosSectores() {
    try {
        var ResultsSectores = AjaxCallSinMSJ('POST', '../app/WsSlamGlosador.asmx/ObtieneSectores', "", false, true);
        if (ResultsSectores) {
            if (ResultsSectores.length > 0) {
                $('#ddlSector').children().remove();
                $('#ddlSector').append($('<option>').val("ALL").text("Todo"));
                $.map(ResultsSectores, (item, key) => {
                    $('#ddlSector').append($('<option>').val(item.SectorID).text(item.Sector));
                });
                $('#ddlSector').val("");
                $('#ddlSector').select2();
                $("#ddlSector").val("ALL").trigger("change");

            }
        }
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
};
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
        SetData();
    });
}
function FiltroTablaIniciar(txt, tabla) {
    $("#" + txt).on("keyup", function () {
        var value = $(this).val().toLowerCase();
        $("#" + tabla + " tr").filter(function () {
            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
        });
    });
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
            },
            beforeSend: function () {
                showLoader(); // Muestra el spinner
            },
            complete: function () {
                hideLoader(); // Oculta el spinner al finalizar
            },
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
        MensajeToast("ERROR", error.message, 'error');
        return;
    }

};
function AlertaSweet(titulo, body, icon) {
    Swal.fire({
        title: '<strong><u>' + titulo + '</u></strong>',
        icon: icon,
        html: body,
        showCloseButton: true,
        confirmButtonText:
            '<i class="fa fa-thumbs-up"></i> OK',
        confirmButtonAriaLabel: 'OK!',
    })
}
(function ($) {
    $.fn.doubleTap = function (doubleTapCallback) {
        return this.each(function () {
            var elm = this;
            var lastTap = 0;
            $(elm).bind('vmousedown', function (e) {
                var now = (new Date()).valueOf();
                var diff = (now - lastTap);
                lastTap = now;
                if (diff < 250) {
                    if ($.isFunction(doubleTapCallback)) {
                        doubleTapCallback.call(elm);
                    }
                }
            });
        });
    }
})(jQuery);