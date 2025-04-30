$(document).ready(function () {
    $('#pagename').html('Usuarios');
    SetEvents();
    ComboSelectAvanceV4("txtoficina", "Selecione office", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Oficinas', 'Id', 'Nombre', '', '', '');
    ComboSelectAvanceV4("txttusuario", "Selec user type", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Cto_Tipo_User', 'Id', 'Descripcion', '', '', '');
    ComboSelectAvanceV4("txtarea", "Select a area", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Areas', 'Id', 'Descripcion', '', '', '');

    $("#txtoficina").val(datosSesion.Oficina).trigger('change');
    CargarListado();
   
});
function CargarAreas() {
    //if ($("#txtoficina").val() != null && $("#txtoficina").val() > 0) {
    //    ComboSelectAvanceV4("txtarea", "Seleccione Area", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Areas', 'Id', 'Nombre', 'Oficina', $("#txtoficina").val(), '');
    //}
    
}
function CargarListado() {
    ConfigTblColumns = [
        {
            "targets": [0,4,5,6,7,8,9,11],
            "visible": false,
        },
        {
            "targets": [10],
            "width": "20px",
            'className': 'text-center',
            "title": 'Activo',
            render: function (data, type, row, meta) {
                if (data) {
                    return "<span class='fas fa-check-circle text-success'></span>"
                } else {
                    return "<span class='	fas fa-ban text-danger'></span>"
                }
            }  
        },
    ];
    var dat = JSON.stringify({
        Oficina: datosSesion.Oficina,
    });
    CargarTablaGenericaV4Fx(dat, 'tblusuario',
        '../services/Jensa.asmx/CargarUsuarios', ConfigTblColumns, true, '', false, 'encabezadoreporteusuario');

}
function SetData(data ) {

    $("#chkactivo").prop('checked', data.Activo);
    $("#txtreg").val(data.ID);
    $("#txtusernamec").val(data.Nombre);
    $("#txtusermail").val(data.Email);
    $("#txtcel").val(data.Cel);
    $("#txtusername").val(data.Usuario);
    $("#txtclaveuser").val(data.Clave);
    $("#txttusuario").val(data.Tipo).trigger('change');
    $("#txtoficina").val(data.Oficina).trigger('change');
    $("#txtarea").val(data.Area).trigger('change');
}
function LimpiarC() {
    $("#chkactivo").prop('checked', true);
    $("#txtreg").val('');
    $("#txtusernamec").val('');
    $("#txtusermail").val('');
    $("#txtcel").val('');
    $("#txtusername").val('');
    $("#txtclaveuser").val('');
    $("#txttusuario").val(-1).trigger('change');
    $("#txtarea").val(-1).trigger('change');
    $("#txtoficina").val(-1).trigger('change');
}

function RegistraElemento(Obj) {
    try {

        var data = { datos: JSON.stringify(Obj) };
        consumirAjax("POST", "../services/Jensa.asmx/ABM_Usuarios" , JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);

            if (respuesta[0].Exito == "1") {
                MensajeToast("Exito", respuesta[0].Descripcion, "success");               
                $("#txtreg").val('');
                LimpiarC();
                CargarListado();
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
function GenerarObj(Del) {
    var Elemento_Catalogo = {};
    Elemento_Catalogo.StrActivo = $('#chkactivo').prop('checked') ? 1 : 0;
    Elemento_Catalogo.StrTUserAdd = datosSesion.ID;
    Elemento_Catalogo.StrDelete = Del;
    Elemento_Catalogo.StrID = 0;
    if ($("#txtreg").val() != "") {
        Elemento_Catalogo.StrID = $("#txtreg").val();
    }
    Elemento_Catalogo.StrNombreUsuario = $("#txtusernamec").val();
    Elemento_Catalogo.StrPassword = $("#txtclaveuser").val();
    Elemento_Catalogo.StrEmailUsuario = $("#txtusermail").val();
    Elemento_Catalogo.StrUsuarioName = $("#txtusername").val();
    Elemento_Catalogo.StrTipoLog = $("#txttusuario").val();
    Elemento_Catalogo.StrNivel = $("#txttusuario").val();
    Elemento_Catalogo.StrInterno = 1;
    Elemento_Catalogo.StrArea = $("#txtarea").val();
    Elemento_Catalogo.StrOficina = $("#txtoficina").val();
    Elemento_Catalogo.StrCelUsuario = $("#txtcel").val();
    return Elemento_Catalogo;

}
function ConfirmarAccion(Delete) {
    var text = "Add new user <b>" + $("#txtusernamec").val() + "</b>?"
    var titles = "Confirmation";
    if (Delete == 1) {
        text = "Delete User  <b>" + $("#txtusernamec").val() + "</b>?"
    } else {
        if ($("#txtreg").val() > 0) {
            text = "Update  User  <b>" + $("#txtusernamec").val() + " </b>?"

        }
    }

    Swal.fire({
        title: titles,
        html: text,
        icon: 'question',
        showDenyButton: true,
        confirmButtonText: 'Yes',
        denyButtonText: 'No',
    }).then((result) => {
        if (result.isConfirmed) {
            RegistraElemento(GenerarObj(Delete));
            DesbloqueoBloqueo(false, "formUsuario");
        }
    })
}
function SetEvents() {

    var btn_Editar = document.getElementById('btnedit');
    var btn_Save = document.getElementById('btnsave');
    var btn_Delete = document.getElementById('btndelete');
    var btn_new = document.getElementById('btnnew');

    btn_new.onclick = function () {
        $("#txtreg").val('');
        Limpiar("formUsuario" );
        DesbloqueoBloqueo(true, "formUsuario");
        $("#txtoficina").val(datosSesion.Oficina).trigger('change');
    };
    btn_Editar.onclick = function () {
        if ($("#txtreg").val() != "") {
            DesbloqueoBloqueo(true, "formUsuario" );
        } else {
            MensajeToast("Atention", "Please Select a Row", "warning");
        }

    };
    btn_Save.onclick = function () {
        if (Validacion("formUsuario")) {
            ConfirmarAccion(0);
        }
    };
    btn_Delete.onclick = function () {
        if ($("#txtreg").val() != "") {
            ConfirmarAccion(1);
        } else {
            MensajeToast("Atention", "Please select a row", "warning");
        }
    };
}