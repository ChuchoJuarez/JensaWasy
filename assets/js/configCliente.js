var CompanyKeyCode = '';
var Interno = 0;
$(document).ready(function () {
    $('#pagename').html('Customer Configurations');
    $("#rowselectcliente").css('display', 'none');
    $("#rowclienteconfig").css('display', 'none');
    console.log(datosSesion);
    if (datosSesion.Interno === 'False') {
        $("#rowselectcliente").css('display', 'none');
        $("#rowclienteconfig").css('display', '');
        $("#lblcliente").html(datosSesion.Company);
        CompanyKeyCode = datosSesion.KeyCompany;
        Interno = 0;
        CargarUserscliente();
        CargarFilesCliente();
        HabilitarBtn();
    }
    else {
        CargaClientes();
        $("#rowselectcliente").css('display', '');
        $("#rowclienteconfig").css('display', 'none');
    }
    SetEvents();
    ComboSelectAvanceV4("txttusuario", "Select Type User", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Cto_Tipo_User', 'Id', 'Descripcion', '', '', '');
    ComboSelectAvanceV4("ddltipedoc", "Select Type File", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Cto_Tipo_FileCliente', 'Id', 'Descripcion', '', '', '');
    IniciaFechas();
    var btnM2 = document.getElementById('btncargacw');
    var inputM2 = document.getElementById('input-uploadcw');
    var uploadAreaM2 = document.getElementById('upload-areacw');
    var fileNameM2 = document.getElementById('file-namecw');
    btnM2.addEventListener('click', () => {
        inputM2.click();
    });
    uploadAreaM2.addEventListener('dragover', (event) => {
        event.preventDefault();
        uploadAreaM2.classList.add('dragover');
    });

    uploadAreaM2.addEventListener('dragleave', (event) => {
        event.preventDefault();
        uploadAreaM2.classList.remove('dragover');
    });

    uploadAreaM2.addEventListener('drop', (event) => {
        event.preventDefault();
        uploadAreaM2.classList.remove('dragover');
        var files = event.dataTransfer.files;
        inputM.files = files;

        if (files.length > 1) {
            fileNameM2.innerHTML = files.length + "files";
        } else {
            fileNameM2.innerHTML = files[0].name;
        }
    });

    inputM2.addEventListener('change', (event) => {
        event.preventDefault();
        var files = inputM2.files;
        if (files.length > 1) {
            var strf = "";
            for (var f = 0; f < files.length; f++) {
                strf += files[f].name + "<br/>";
            }
            fileNameM2.innerHTML = strf;
            //fileNameM2.innerHTML = files.length + "files";
        } else {
            fileNameM2.innerHTML = files[0].name;
        }
    });
});
function IniciaFechas() {
    var d = new Date();
    
    $('#txtFechavigencia').val(d.getFullYear() + '-12-31');
   
    $('#btnFechavigencia').on('apply.daterangepicker', function (ev, picker) {
        $('#txtFechavigencia').val(picker.startDate.format('YYYY-MM-DD'));
    });
    $('#btnFechavigencia').daterangepicker({
        singleDatePicker: true,
        startDate: new Date(),
        showDropdowns: true,
        minYear: 2010
    }
    );
}
function CargaClientes() {
    ComboSelectAvanceV4('ddlcliente', "Select a Customer", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Clientes', '[Key]', 'Name', '', '', '');
}
function CargarInfoClientedll() {

    if ($("#ddlcliente").val() != null) {
        CompanyKeyCode = $("#ddlcliente").val();
        Interno = 1;
        CargarUserscliente();
        CargarFilesCliente();
        HabilitarBtn();
    }
}
function CargarUserscliente() {

    ConfigTblColumns = [
        {
            "targets": [0, 4, 5, 6, 7, 8, 9, 11],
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
        Keycompany: CompanyKeyCode,
    });
    CargarTablaGenericaV4Fx(dat, 'tblusecliente',
        '../services/Jensa.asmx/CargarUsuariosCliente', ConfigTblColumns, true, '', false, 'encabezadousecliente');
}
function CargarFilesCliente() {
    $("#bodycl").html('');
    ConfigTblColumns = [
        {
            "targets": [0,1],
            "visible": false,
        },        
    ];
    var dat = JSON.stringify({
        Keycompany: CompanyKeyCode,
        id:0
    });
    CargarTablaGenericaV4FxFilesCliente(dat, 'tblusefiles',
        '../services/Jensa.asmx/CargarFilesCliente', ConfigTblColumns, false, '', false, 'encabezadousefiles');
}
function SetDataCliente(Data) {

}
function DeleteFile(IDRow) {
    $("#txtidfile").val(IDRow);
    ConfirmarAccionFile(1);
}
function ShowFile(IDRow) {   
    $("#framedoc").attr('src', '');
    var dat = {
        Keycompany: CompanyKeyCode,
        id: IDRow
    };
    consumirAjax("POST", "../services/Jensa.asmx/CargarFilesCliente", JSON.stringify(dat), (result) => {
        var respuesta = JSON.parse(result);
           console.log(respuesta);
        if (respuesta.length > 0) {

            $("#framedoc").attr('src', respuesta[0].Base64);
            $("#modaverfile").modal('show');
        } else {
            ToastBos5("ERROR", respuesta[0].Descripcion, 'error');
        }
    });
}
function SetData(data) {
    $("#chkactivo").prop('checked', data.Activo);
    $("#txtreg").val(data.ID);
    $("#txtusernamec").val(data.Nombre);
    $("#txtusermail").val(data.Email);
    $("#txtcel").val(data.Cel);
    $("#txtusername").val(data.Usuario);
    $("#txtclaveuser").val(data.Clave);
    $("#txttusuario").val(data.Tipo).trigger('change');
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
}

function RegistraElemento(Obj) {
    try {

        var data = { datos: JSON.stringify(Obj) };
        consumirAjax("POST", "../services/Jensa.asmx/ABM_UsuariosCliente", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);

            if (respuesta[0].Exito == "1") {
                MensajeToast("Exito", respuesta[0].Descripcion, "success");
                $("#txtreg").val('');
                LimpiarC();
                CargarUserscliente();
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
    Elemento_Catalogo.StrInterno = 0;
    Elemento_Catalogo.StrArea = $("#txtarea").val();
    Elemento_Catalogo.StrCelUsuario = $("#txtcel").val();
    Elemento_Catalogo.StrCompanycode = CompanyKeyCode;
    return Elemento_Catalogo;

}
function GuardarFile() {

    if (document.getElementById("input-uploadcw").files.length > 0) {
        if ($("#ddltipedoc").val() != null) {            
            var file = document.getElementById('input-uploadcw').files[0];
            getBase64(file)
        } else {
            MensajeToast("Atention", "Plaese select a type doc", "warning");
        }
    } else {
        MensajeToast("Atention", "Plaese load a file", "warning");
    }
}
function getBase64(file) {
    var reader = new FileReader();
    reader.readAsDataURL(file);
    reader.onload = function () {
        ConfirmarAccionFile(0, reader.result);
    };
    reader.onerror = function (error) {
        console.log('Error: ', error);
    };
}
function RegistraElementoFile(Obj) {
    try {

        var data = { datos: JSON.stringify(Obj) };
        consumirAjax("POST", "../services/Jensa.asmx/ABM_FilesCliente", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);

            if (respuesta[0].Exito == "1") {
                MensajeToast("Exito", respuesta[0].Descripcion, "success");
                $("#txtidfile").val('');
                LimpiarCFi();
                CargarFilesCliente();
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
function LimpiarCFi() {
    $("#txtidfile").val('0');
    $("#input-uploadcw").val('');
    //$("#upload-areacw").html('');
    $("#file-namecw").html('');
}
function GenObjFile(Del, B64 = null) {

    var Elemento_File = {};

    Elemento_File.FechaVigencia = $("#txtFechavigencia").val();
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
   
    Elemento_File.Tipo = $("#ddltipedoc").val() == null ? 0 : $("#ddltipedoc").val() ;
    Elemento_File.StrCompanycode = CompanyKeyCode;
    Elemento_File.StrInterno = Interno;
    return Elemento_File;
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
function ConfirmarAccionFile(Delete, B64 = null) {
    var data = $('#ddltipedoc').select2('data');
    if (Delete == 0) {
        var text = "Add new file <b>" + data[0].text + "</b>?"
    }
    
    var titles = "Confirmation";
    if (Delete == 1) {
        text = "Delete file?"
    } else {
        if ($("#txtidfile").val() > 0) {
            text = "Update  file  <b>" + $data[0].text + " </b>?"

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
            RegistraElementoFile(GenObjFile(Delete, B64));
        }
    })
}
function HabilitarBtn() {
    $("#btnedit").prop("disabled", false);
    $("#btnsave").prop("disabled", false);
    $("#btndelete").prop("disabled", false);
    $("#btnnew").prop("disabled", false);
    $("#btnsavefile").prop("disabled", false);    
}
function SetEvents() {

    var btn_Editar = document.getElementById('btnedit');
    var btn_Save = document.getElementById('btnsave');
    var btn_Delete = document.getElementById('btndelete');
    var btn_new = document.getElementById('btnnew');
    var btn_newFile = document.getElementById('btnsavefile');
    btn_new.onclick = function () {
        $("#txtreg").val('');
        Limpiar("formUsuario");
        DesbloqueoBloqueo(true, "formUsuario");
        $("#txtoficina").val(datosSesion.Oficina).trigger('change');
    };
    btn_Editar.onclick = function () {
        if ($("#txtreg").val() != "") {
            DesbloqueoBloqueo(true, "formUsuario");
        } else {
            MensajeToast("Atention", "Plaese select a row", "warning");
        }

    };
    btn_newFile.onclick = function () {
        GuardarFile();        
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