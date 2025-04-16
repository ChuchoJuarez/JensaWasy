var varControl = getParameter('control');
var varBodega = getParameter('bodega');
var orderpl = JSON.parse(localStorage.getItem('orderpl'));
var detalle = [];
var configuracionTablaMercancia = [{
    "targets": [8,9,10,11, 12,],
    "visible": false,
    'className': 'notexport',
}];
$(document).ready(() => {
    $('#dvNuevo').hide();
    $('#collapseDivFormulario').hide();
    $('#btnOcultaFormulario').hide();

    $('#txtNoControl').val(varControl);
    $('#pagename').html("<b/>No. Control:  " + $('#txtNoControl').val() + " <b>");

    //$('#pageorder').html("Order: <b/>" + orderpl.order + "<b>");
    //$('#pagetrailer').html("Trailer: <b/>" + worder.trailer + "<b>");
    //$('#pagecarrier').html("Carrier: <b/>" + worder.carrier + "<b>");
    //$('#pagecustomer').html("Customer: <b/>" + worder.cliente + "<b>");

    GenerarTablaMercanciaEntrada(varControl, varBodega, configuracionTablaMercancia);
});
//======================================================================


//var varControl = $.getUrlVar('control');
//var varBodega = $.getUrlVar('bodega');

var datosSesion = JSON.parse(localStorage.session);

$('#spanUsuario').text(datosSesion[0].strNombreUsuario);

function GenerarTablaMercanciaEntrada(control, bodega, StrConfiguracion) {
    var params = {};
    params.StrNoControl = control;
    params.StrBodega = bodega;

    var data = { datos: JSON.stringify(params) };
    CargarTablaGenericaV4E3(JSON.stringify(data), 'tblMerchandise',
        '../ServiceDistribucion.asmx/ObtieneDatosMercanciaSalida',
        StrConfiguracion,
        false, '', false);
}

function regresar() {
    window.location.replace("Outs.aspx");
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
