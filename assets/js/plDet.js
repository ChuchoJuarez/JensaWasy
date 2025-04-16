var varControl = getParameter('control');
var varBodega = getParameter('bodega');
var varPagina = getParameter('p');
var orderpl = JSON.parse(localStorage.getItem('orderpl'));
var detalle = [];
var configuracionTablaMercancia = [{
    "targets": [11, 12, 13, 14, 15, 17, 18, 19, 20,16,21],
    "visible": false,
    'className': 'notexport',
}];
$(document).ready(() => {
    $('#dvNuevo').hide();
    $('#collapseDivFormulario').hide();
    $('#btnOcultaFormulario').hide();

    $('#txtNoControl').val(varControl);
    $('#pagename').html("<b/>No. Control:  " + $('#txtNoControl').val() + " <b>");

    GenerarTablaMercanciaEntrada(varControl, varBodega, configuracionTablaMercancia);
});
var datosSesion = JSON.parse(localStorage.session);
$('#spanUsuario').text(datosSesion.Nombre);

function GenerarTablaMercanciaEntrada(control, bodega, StrConfiguracion) {
    var params = {};
    params.no_controls = control;
    params.Bodega = bodega;

    var data = { datos: JSON.stringify(params) };
    CargarTablaGenericaV4Fx(JSON.stringify(data), 'tblMerchandise',
        '../services/Jensa.asmx/ObtieneDatosMercanciaSalida', StrConfiguracion, false, '', false,);
}


function regresar() {
    if (varPagina === "PM")
        window.location.replace("DelPl.aspx");
    else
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
