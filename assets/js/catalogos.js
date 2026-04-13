var Config = {}
$(document).ready(function () {
   
    $('#modalcatexpress').on('shown.bs.modal', function () {
        Config.Id = parseInt($("#txtidcat").val());
        Config.Descripcion = $("#CatalogoName").html();
        Config.Url = $("#txturl").val();
        Config.Permisos = "";
        Config.ActionText = $("#actioncat").html();
        Config.Desc_Esp = $("#CatalogoName").html();
        Config.Express = parseInt($("#txtexpress").val());
        Config.Combo = $("#txtcombo").val();
        setEvents();
        SetScreens();


        if (Config.Express == 1) {
            DesbloqueoBloqueo(true, "form" + Config.Descripcion);
        }

    });
   
});
function setEvents() {
    var btn_Editar = document.getElementById('btneditcat');
    var btn_Save = document.getElementById('btnsavecat');
    var btn_Delete = document.getElementById('btndeletecat');
    var btn_new = document.getElementById('btnnewcat');
    var chk_activo = document.getElementById('chkactivo');
    if (!btn_Editar || !btn_Save || !btn_Delete || !btn_new || !chk_activo) {
        console.error('Uno o más elementos no fueron encontrados');
        return;
    }

    if (Config.Express == 1) {
        btn_Editar.classList.add('oculto');
        btn_Delete.classList.add('oculto');
        btn_new.classList.add('oculto');

        // Versión reforzada para deshabilitar
        chk_activo.disabled = true;
        chk_activo.setAttribute('disabled', 'disabled');
        $('#chkactivo').prop('disabled', true); // Versión jQuery por si acaso

        // Visual feedback
        chk_activo.style.opacity = '0.6';
        chk_activo.style.cursor = 'not-allowed';
    }


    btn_new.onclick = function () {
        $("#txtreg").val('');
        Limpiar("form" + Config.Descripcion);
        DesbloqueoBloqueo(true, "form" + Config.Descripcion);
        if (Config.Descripcion === "Partes") {
            $("#txtpartepeso").val(0);
            $("#txtparteprecio").val(0);
            $("#txtcantconversion1").val(1);
        }
        if (Config.Descripcion === "Usuario") {
            $("#txtnivel").val(1);
        }
    };
    btn_Editar.onclick = function () {
        if ($("#txtreg").val() != "") {
            DesbloqueoBloqueo(true, "form" + Config.Descripcion);
        } else {
            MensajeToast("Atention", "Please select a row", "warning");
        }

    };
    btn_Save.onclick = function () {
        console.log('entrando a validar ')
        ValidaInfoCatalogo();   
    };
    btn_Delete.onclick = function () {
        if ($("#txtreg").val() != "") {
            ConfirmarAccion(1);
        } else {
            MensajeToast("Atention", "Please select a row", "warning");
        }
    };

}
function ConfirmarAccion(Delete) {
    var text = "Add new " + Config.Descripcion + "?"
    var titles = "New " + Config.Descripcion + " confirm";
    if (Delete == 1) {
        text = "Delete " + Config.Descripcion + "?"
        titles = "Delete " + Config.Descripcion + " confirm";
    } else {
        if ($("#txtreg").val() > 0) {
            text = "Update  " + Config.Descripcion + "?"
            titles = "Update  " + Config.Descripcion + " confirm";
        }
    }

    Swal.fire({
        title: Config.Descripcion,
        text: text,
        icon: 'question',
        showDenyButton: true,
        confirmButtonText: 'Yes',
        denyButtonText: 'No',
    }).then((result) => {
        if (result.isConfirmed) { Config.Id
            CrearObjetoGenerico(Delete,0);
            DesbloqueoBloqueo(false, "form" + Config.Descripcion);
        }
    })
}

function RegistraElemento(Obj) {
    try {

        var data = { datos: JSON.stringify(Obj) };

        consumirAjax("POST", "../services/Jensa.asmx/" + Config.Url, JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta[0].Exito == 1) {
                if (Config.Express == 1) {
                    //   if (window.location.href.toLowerCase().indexOf('gatepass') > -1) {
                    if (Config.Descripcion == "Carrier") {                        
                        ComboSelectAvanceV4(Config.Combo, "Select a carrier", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Transfer', 'traclave', 'tranombre', '', '', '');
                        $("#" + Config.Combo).val(respuesta[0].Descripcion.split('-')[0]).trigger("change");
                    }
                     
                   // }
                }
                else {
                    MensajeToast("Success", respuesta[0].Descripcion, 'success');
                }             
                $("#txtreg").val('');
            } else {
                MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
            }

        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
    $("#modalcatexpress").modal('hide');
};
function SetScreens() {
    $.ajax({
        url: "../app/CatalogosBody/" + Config.Descripcion +".html",
        type: 'get',
        async: false,
        success: function (data) {
            $("#bodycatalog").html(data);
        }
    });
}
function ValidaInfoCatalogo() {
   
    if (Config.Express == 1) {
        $('#form' + Config.Descripcion).find('input, select, textarea').removeAttr('required');

        if ($('#' + Config.Descripcion + "name").val().trim().length === 0) { 
            MensajeToast("Atention!", "Name is required, please enter a name from " + Config.Descripcion, "warning");
            $('#' + Config.Descripcion + "name").focus();
            return false;
        }
        CrearObjetoGenerico(0,0);

    } else {
        if (Validacion("form" + Config.Descripcion))
        {
            ConfirmarAccion(0);
        }
    }
}

function CrearObjetoGenerico(Del, Select) {
    switch (Config.Id) {
        case 1:
            RegistraElemento(CrearCarrierObject(Del, Select));
            break;
        default:
    }
}
function CrearCarrierObject(Del, Select) {
    var mapeoCampos = {
        'Del': Del,
        'Select': Select,
        'EXPRESS': Config.Express,
        'traClave': '#txtidcon',
        'tranombre': '#Carriername',
        'tradireccion': '#Carrierdir',
        'traciudad': '#Carriercd',
        'traEstado': '#Carrieredo',
        'traCP': '#Carriercp',
        'tratelefono': '#Carriertel',
        'trafax': '',
        'tracontacto': '#Carriercontacto',
        'traemail': '#Carrieremail',
        'OBS': '#CarrierOBS',
        'RFC': '#CarrierRFC',
        'CURP': '#CarrierCURP',
        'CLAVE_PAIS': '#Carrierpais',
        'IDENTIFICADOR': '',
        'ULTIMA_MOD': null,
        'USUARIO_ID': (typeof datosSesion === 'undefined' || !datosSesion || datosSesion.Id === undefined) ? 0 : datosSesion.Id,
        'CAAT': 'CarrierCAAT',
        'SCAC': 'CarriertSCAC',
        'FLEREMAUT':false,
        'SCAC_CODE': '#CarriertSCAC',
        'TRANUM': '',
        'ACTIVO': '#chkactivo',
        'CTPAT': $("#CarrierCTPAT").val().trim().length > 0 ? true : false,
        'Date_ADD': null,
        'CTPATCODE': '#CarrierCTPAT',
    };

    var arrays = [];

    return crearObjetoEntidad(Config.Descripcion, mapeoCampos, arrays);
}

function AddCarrier(cbo ='txtcarrier') {
    var Config = {
        Id: 1,
        Descripcion: "Carrier",
        Url: "AbmTransfer",
        Permisos: "",
        ActionText: "Add",
        Desc_Esp: "Transportista",
        Express: 1,
        Combo: cbo

    }
    OpenCatalogo(Config);
}