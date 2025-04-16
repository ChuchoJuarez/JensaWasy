var detalle = [];
var fileName = 'Pick List';
var configuracion = [{
        "targets": [8],
        "visible": false,
        'className': 'notexport',
    },
    {
        "targets": [1],
        'className': 'text-center notexport',
        render: function (data, type, row, meta) {
            //row.Transaccion = 1;
            //row.Title = 'Edit Office';
            return "<span class='text-dark' onclick='editar(" + JSON.stringify(row) + ");'><i class='fas fa-list' style='font-size: 18px'></i></span>";
        }
    },
    {
        "targets": [7],
        'className': 'text-center notexport',
        render: function (data, type, row, meta) {
            return "<span class='text-dark' onclick='imprimeReporte(" + JSON.stringify(row) + ");'><i class='fas fa-print' style='font-size: 18px'></i></span>";
        }
    }
    //,{
    //    "targets": [8],
    //    'className': 'text-center notexport',
    //    render: function (data, type, row, meta) {
    //        //row.Transaccion = 1;
    //        //row.Title = 'Edit Office';
    //        return "<span class='text-dark' onclick='eliminar(" + JSON.stringify(row) + ");'><i class='far fa-trash-alt' style='font-size: 18px'></i></span>";
    //    }
    //}
];
$(document).ready(() => {
    $('#dvNuevo').hide();
    CrearTabla($('#txtFechaInicial').val(), $('#txtFechaFinal').val(), fileName, configuracion);
    $("#panelReporteador").load('Visor2.html');
});

//======================================================================
var dashboard;

var datosSesion = JSON.parse(localStorage.session);

var d = new Date();

$('#txtFechaInicial').val(d.getFullYear() + '-' + (d.getMonth() + 1) + '-' + d.getDate());
$('#txtFechaFinal').val(d.getFullYear() + '-' + (d.getMonth() + 1) + '-' + d.getDate());


$('#spanUsuario').text(datosSesion[0].strNombreUsuario);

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

function addZero(i) {
    if (i < 10) {
        i = "0" + i;
    }
    return i;
}

function CrearTabla(StrFechaInicio, StrFechaFinal, StrFileName, StrConfiguracion) {
    var params = [];
    params.push({
        StrFechaInicio: StrFechaInicio,
        StrFechaFinal: StrFechaFinal
    });

    var data = { datos: JSON.stringify(params) };
    CargarTablaGenericaV4E3(JSON.stringify(data), 'tblQuickScanMonitor',
        '../ServiceDistribucion.asmx/ObtieneDatosMonitorSalida',
        StrConfiguracion,
        false, StrFileName, false);
}

function editar(registro) {
    //console.log(registro);
    localStorage.removeItem('orderpl');
    var objOrder = {
        control: registro['No Control'],
        bodega: registro.BodegaID,
        carrier: registro.Carrier,
        trailer: registro.Trailer,
        cliente: registro.Customer
    };
    localStorage.setItem('orderpl', JSON.stringify(objOrder));
    window.location.replace("OutsDet.aspx?control=" + registro['No Control'] + "&bodega=" + registro.BodegaID);
}

function eliminar(registro) {
    Swal.fire({
        title: "Delete",
        text: "Are you sure to delete Entry?",
        allowOutsideClick: false,
        showCancelButton: true,
        confirmButtonText: `Ok`,
        showCloseButton: true
    }).then((result) => {
        if (result.isConfirmed) {
            var params = {};
            params.StrNoControl = registro['No Control'];
            params.StrBodega = registro.BodegaID;
            EliminarEntrada(params);
        }
    })
}

function EliminarEntrada(registro) {
    try {

        var data = { datos: JSON.stringify(registro) };

        consumirAjax("POST", "../ServiceDistribucion.asmx/EliminarEntrada", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.Success === true) {
                swal.fire({
                    title: "success",
                    text: "Record was deleted.",
                    icon: "success",
                    buttons: false,
                    timer: 1500,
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
};

function imprimeReporte(registro) {
    var params = {};
    params.StrNoControl = registro['No Control'];
    params.StrBodega = registro.BodegaID;

   // console.log(params);
    try {
        var data = { datos: JSON.stringify(params) };

        consumirAjax("POST", "../ServiceDistribucion.asmx/GenerarReportePickList", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.Success == false) {
            } else {
               // window.open("../../visor_rep.aspx?url=" + respuesta.Response, '_newtab');
              //  window.open("data:application/pdf;base64," + encodeURI(respuesta.Response), '_newtab');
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

