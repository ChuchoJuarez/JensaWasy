var CatalogoTitulo = "";
var CatalogoLeyenda = "";
var CatalogoTbl = "";
var CatalogoDiv = "";
var CatalogoClass = "";
var CatalogoEntbl = "";
var Method = "";

var byteshuella = "";
var bytesfirma = "";
var ConfigTblColumns = [];
$(document).ready(function () {
    $('#pagename').html('Catalogos');
    //console.log(datosSesion);
    SetEvents();
});
function SetEvents() {
    var link_Clientes = document.getElementById('clients');
    var link_User = document.getElementById('users');
    var btn_Editar = document.getElementById('btnedit');
    var btn_Save = document.getElementById('btnsave');
    var btn_Delete = document.getElementById('btndelete');
    var btn_new = document.getElementById('btnnew');
    var chk_activos = document.getElementById('filtroactivo');

    link_Clientes.onclick = function () {
        CatalogoTitulo = "Cliente";
        CatalogoLeyenda = "Cliente";
        CatalogoTbl = 'tblcliente';
        CatalogoEntbl = "encabezadoreportecliente";
        CatalogoDiv = 'tblclientediv';
        Method = "RegistraCliente";
        ConfigTblColumns = [
            {
                "targets": [0],
                "visible": false,
            },
            {
                "targets": [1],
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
        $("#PanelCaptura").load('catalogos/' + CatalogoTitulo + '.html');
        CargarTablaCtos(false);
        //CargarCombosGral();
    };
    link_User.onclick = function () {
        CatalogoTitulo = "Usuario";
        CatalogoLeyenda = "Usuario";
        CatalogoTbl = 'tblusuario';
        CatalogoEntbl = "encabezadoreporteusuario";
        CatalogoDiv = 'tblusuariodiv';
        Method = "RegistraUsuario";
        ConfigTblColumns = [
            {
                "targets": [0, 1, 6],
                "visible": false,
            },
            {
                "targets": [2],
                "width": "20px",
                'className': 'text-center',
                render: function (data, type, row, meta) {
                    if (data) {
                        return "<span class='fas fa-check-circle text-success'></span>"
                    } else {
                        return "<span class='	fas fa-ban text-danger'></span>"
                    }
                }
            },
        ];
        $("#PanelCaptura").load('catalogos/' + CatalogoTitulo + '.html');
        CargarTablaCtos(false);
        //CargarCombosGral();
    };
    btn_new.onclick = function () {
        $("#txtreg").val('');
        Limpiar("form" + CatalogoTitulo);
        DesbloqueoBloqueo(true, "form" + CatalogoTitulo);
    };
    btn_Editar.onclick = function () {
        if ($("#txtreg").val() != "") {
            DesbloqueoBloqueo(true, "form" + CatalogoTitulo);
        } else {
            MensajeToast("Atention", "Please select a row", "warning");
        }

    };
    btn_Save.onclick = function () {
        if (Validacion("form" + CatalogoTitulo)) {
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
    chk_activos.onclick = function () {

    };

}
function valueInTable(tableID, columnNum, searchString) {
    var found = false;
    $('#' + tableID + ' tr td:nth-child(' + columnNum + ')').each(function () {
        if ($(this).text() == searchString) {
            found = true;
            return false;
        }
    });

    return found;
}

function ConfirmarAccion(Delete) {
    var text = "Agregar nuevo " + CatalogoLeyenda + "?"
    var titles = "Nuevo " + CatalogoLeyenda + " Cofirmacion";
    if (Delete == 1) {
        text = "Borrar " + CatalogoLeyenda + "?"
        titles = "Borrar " + CatalogoLeyenda + " Confirmacion";
    } else {
        if ($("#txtreg").val() > 0) {
            text = "Actualizar  " + CatalogoLeyenda + "?"
            titles = "Actualizar  " + CatalogoLeyenda + " Confirmacion";
        }
    }

    Swal.fire({
        title: titles,
        text: text,
        icon: 'question',
        showDenyButton: true,
        confirmButtonText: 'Si',
        denyButtonText: 'No',
    }).then((result) => {
        if (result.isConfirmed) {
            RegistraElemento(GenerarObj(Delete));
            DesbloqueoBloqueo(false, "form" + CatalogoTitulo);
        }
    })
}
function GenerarObj(Del) {
    var Elemento_Catalogo = {};
    Elemento_Catalogo.StrActivo = $('#chkactivo').prop('checked') ? 1 : 0;
    Elemento_Catalogo.StrTUserAdd = datosSesion.Id;
    Elemento_Catalogo.StrDelete = Del;
    Elemento_Catalogo.StrID = 0;
    if ($("#txtreg").val() != "") {
        Elemento_Catalogo.StrID = $("#txtreg").val();
    }
    switch (CatalogoTitulo) {
        case "Cliente":
            Elemento_Catalogo.StrTNumCliente = $("#txtclientenum").val();
            Elemento_Catalogo.StrTNombre1 = $("#txtxcliente1nom").val();
            Elemento_Catalogo.StrTNombre2 = $("#txtcliente2nom").val();
            Elemento_Catalogo.StrTApellidos = $("#txtclienteapellidos").val();
            Elemento_Catalogo.StrTDireccion = $("#txtclientedir").val();
            Elemento_Catalogo.StrTCd = $("#txtclientecd").val();
            Elemento_Catalogo.StrTEdo = $("#txtclienteedo").val();
            Elemento_Catalogo.StrTPais = $("#txtclientepais").val();
            Elemento_Catalogo.StrTSexo = $("#txtclientesexo").val();
            Elemento_Catalogo.StrTRaza = $("#txtclienteraza").val();
            Elemento_Catalogo.StrTOjos = $("#txtclienteojos").val();
            Elemento_Catalogo.StrTPelo = $("#txtclientepelo").val();
            Elemento_Catalogo.StrTcp = $("#txtclientecp").val();
            Elemento_Catalogo.StrTEstatura = $("#txtclienteestatura").val();
            Elemento_Catalogo.StrTPeso = $("#txtclientepeso").val();
            Elemento_Catalogo.StrTEmail = $("#txtclienteemail").val();
            Elemento_Catalogo.StrIdenID = $("#txtclienteStrIdenID").val();
            Elemento_Catalogo.StrTFTel = $("#txtclientetel").val();
            Elemento_Catalogo.StrTB4Foto = bytesfoto;
            Elemento_Catalogo.StrTB64Firma = bytesfirma;
            Elemento_Catalogo.StrTB64Huella = byteshuella;
            Elemento_Catalogo.StrTFechaNac = $("#txtfecnacimiento").val();
            Elemento_Catalogo.StrTFechaEmi = $("#txtfecemision").val();
            Elemento_Catalogo.StrTFechaExp = $("#txtfecexpiracion").val();
            Elemento_Catalogo.StrTFechaCan = $("#txtfeccancelacion").val();
            Elemento_Catalogo.Placas = $("#txtplacas").val();
            /*if ($("#imglogo").prop("bs-asigned") == 1) {
    console.log(getBase64Image(document.getElementById("imglogo")));
    Elemento_Catalogo.StrLogoB64 = getBase64Image(document.getElementById("imglogo"));
}*/
            break;
        case "Usuario":
            Elemento_Catalogo.StrNombreUsuario = $("#txtusernamec").val();
            Elemento_Catalogo.StrPassword = $("#txtclaveuser").val();
            Elemento_Catalogo.StrEmailUsuario = $("#txtusermail").val();
            Elemento_Catalogo.StrUsuarioName = $("#txtusername").val();
            Elemento_Catalogo.StrTipoLog = $("#txtusernivel").val();
            Elemento_Catalogo.StrTNumuser = $("#txtusernum").val();
            break;
    }
   // console.log(Elemento_Catalogo);
    return Elemento_Catalogo;
}
function getBase64Image(img) {
    var canvas = document.createElement("canvas");
    var ctx = canvas.getContext("2d");
    ctx.drawImage(img, 0, 0);
    var dataURL = canvas.toDataURL("image/png");
    console.log(dataURL);
    return dataURL.split(',')[1];
}
function CargarTablaCtos(Recarga) {

    var dat = JSON.stringify({
        Catalogo: CatalogoTitulo,
        Activo: $('#filtroactivo').prop('checked') ? 1 : 0,
    });
    CargarTablaGenericaV4(dat, CatalogoTbl,
        '../services/WsRk.asmx/CargarCatalogo', ConfigTblColumns, true, '', false, CatalogoEntbl);

    $('#tblclientediv').css('display', 'none');
    $('#tblusuariodiv').css('display', 'none');

    $('#' + CatalogoDiv).css('display', '');
   

    $('#tlcatalogo').html(CatalogoLeyenda);
    if (!Recarga) {
        $('#ModalCatalogo').modal('show');
    }
    //habilitatooltipsv5();
}
function CargaEstados(PaisID) {
    ComboSelectAvanceV4("txtclienteedo", "Seleccione Estado", '-1', '../services/WsRk.asmx/CargarCatalogoCbo', 'cto_edo', 'Id', 'abreviatura', 'pais', PaisID, '');
}
function CargaCiudades(EdoID) {
    ComboSelectAvanceV4("txtclientecd", "Selecione Ciudad", '-1', '../services/WsRk.asmx/CargarCatalogoCbo', 'cto_cd', 'Id', 'abreviatura', 'edo', EdoID, '');
}
function RegistraElemento(Obj) {
    try {

        var data = { datos: JSON.stringify(Obj) };

        consumirAjax("POST", "../services/WsRk.asmx/" + Method, JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            
            if (respuesta[0].Exito == "1") {
                swal.fire({
                    title: "Exito",
                    text: CatalogoLeyenda + " ",
                    icon: "success",
                    buttons: false,
                    timer: 500,
                });
                var msh = ' exitosa';
                if (respuesta.ErrorMessage == "UPDATE") {
                    msh = 'Fue Actualizado.';
                }
                MensajeToast("Exito", "Operacion de "+CatalogoLeyenda + " " + msh, "success");
                $("#txtreg").val('');
                Limpiar("form" + CatalogoTitulo);
                $("#txtfotocliente").attr('src', "../assets/img/noimg.jpg");
                $("#txtfotofirma").attr('src', "../assets/img/noimg.jpg");
            } else {
                MensajeToast("Error", respuesta[0].Descripcion, "error");
            }
            CargarTablaCtos(true);

        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
};
function IniciarFecha() {
    $('#btnfecnacimiento').on('apply.daterangepicker', function (ev, picker) {
        $('#txtfecnacimiento').val(picker.startDate.format('YYYY-MM-DD'));
    });
    $('#btnfecnacimiento').daterangepicker({
        singleDatePicker: true,
        startDate: new Date(),
        showDropdowns: true,
        minYear: 1940,
        parentEl: "#ModalCatalogo .modal-body",
        drops: 'up'
    }
    );
    $('#btnfecemision').on('apply.daterangepicker', function (ev, picker) {
        $('#txtfecemision').val(picker.startDate.format('YYYY-MM-DD'));
    });
    $('#btnfecemision').daterangepicker({
        singleDatePicker: true,
        startDate: new Date(),
        showDropdowns: true,
        minYear: 2023,
        parentEl: "#ModalCatalogo .modal-body",
        drops: 'up'
    }
    );
    $('#btnfecexpiracion').on('apply.daterangepicker', function (ev, picker) {
        $('#txtfecexpiracion').val(picker.startDate.format('YYYY-MM-DD'));
    });
    $('#btnfecexpiracion').daterangepicker({
        singleDatePicker: true,
        startDate: new Date(),
        showDropdowns: true,
        minYear: 2023,
        parentEl: "#ModalCatalogo .modal-body",
        drops: 'up'
    }
    );
    $('#btnfeccancelacion').on('apply.daterangepicker', function (ev, picker) {
        $('#txtfeccancelacion').val(picker.startDate.format('YYYY-MM-DD'));
    });
    $('#btnfeccancelacion').daterangepicker({
        singleDatePicker: true,
        startDate: new Date(),
        showDropdowns: true,
        minYear: 2023,
        parentEl: "#ModalCatalogo .modal-body",
        drops: 'up'
    }
    );
}
function SetData(data) {
    Limpiar("form" + CatalogoTitulo);

    var actv = data.Activo;
    $("#txtreg").val(data.Id);
    switch (CatalogoTitulo) {

        case "Cliente":
            DataResultsV = AjaxCallSinMSJ('POST', "../services/WsRk.asmx/InfoCliente", "{" +
                " 'ClienteID': '" + data.Id + "'}", false);
            if (DataResultsV != undefined) {
                if (Object.keys(DataResultsV).length) {
                    $.each(DataResultsV, function (i, item) {
                        $("#txtclientenum").val(item.Numero);
                        $("#txtxcliente1nom").val(item.PrimerNombre);
                        $("#txtcliente2nom").val(item.SegundoNombre);
                        $("#txtclienteapellidos").val(item.Apellidos);
                        $("#txtclientedir").val(item.Direccion);
                        $("#txtclientepais").val(item.Pais).trigger('change');
                        $("#txtclienteedo").val(item.Edo).trigger('change');
                        $("#txtclientecd").val(item.Ciudad).trigger('change');
                        $("#txtclientesexo").val(item.Sexo).trigger('change');
                        $("#txtclienteraza").val(item.Raza).trigger('change');
                        $("#txtclienteojos").val(item.Ojos).trigger('change');
                        $("#txtclientepelo").val(item.Pelo).trigger('change');
                        $("#txtclientecp").val(item.CP);
                        $("#txtclienteestatura").val(item.Altura);
                        $("#txtclientepeso").val(item.Peso);
                        $("#txtclienteemail").val(item.email);
                        $("#txtclienteStrIdenID").val(item.IdendId);                      
                        $("#txtclientetel").val(item.telefono);
                        $("#txtplacas").val(item.Placas)
                        $("#txtfecnacimiento").val(item.fNac);
                        $("#txtfecemision").val(item.fEm);
                        $("#txtfecexpiracion").val(item.fEx);
                        $("#txtfeccancelacion").val(item.fCan);
                        bytesfoto = item.img_foto;
                        byteshuella = item.img_huella;
                        bytesfirma = item.img_firma;
                        $("#txtfotocliente").attr('src', bytesfoto);
                        $("#txtfotofirma").attr('src', bytesfirma);
                        $("#txttienefoto").val(0);
                        $("#txttienehuella").val(0);
                        $("#txttienefirma").val(0);
                        if (bytesfoto.trim().length > 0) {
                            $("#txttienefoto").val(1);
                        }
                        if (byteshuella.trim().length > 0) {
                            $("#txttienehuella").val(1);
                        }
                        if (bytesfirma.trim().length > 0) {
                            $("#txttienefirma").val(1);
                        }
                        
                        /*
                         * img_foto
                         * img_huella
                         * img_firma
                         */
                        /*
                                 *  var cocnc = "data:image/png;base64,";
                                 var asiimg = 1;
                                 if (data['Logo'] === "noimg.jpg") {
                                     cocnc = "assets/img/"
                                     asiimg = 0;
                                     $('#imglogo').attr('src', cocnc + data['Logo']);
                                 }
                                 $('#imglogo').attr('src', cocnc + data['Logo']);
                                 $("#imglogo").prop("bs-asigned", asiimg)
                        */
                    });
                }
            }

            break;

        case "Usuario":
            console.log(data);
            $("#txtusernum").val(data['Numero']);
            $("#txtusernamec").val(data['Nombre']);
            $("#txtusermail").val(data['Email']);
            $("#txtusername").val(data['User Name']);
            $("#txtclaveuser").val(data['Pwd']);
            $("#txtusernivel").val(data['TipoUser']).trigger('change');
            break;
    }
    $('#chkactivo').prop('checked', actv);
}
function InicFoto() {
        if ($("#txtxcliente1nom").val().length > 0) {
            if ($("#txttienefoto").val() == 0) {
           
                iniciarVideo($("#txtreg").val(), $("#txtxcliente1nom").val() + ' ' + $("#txtcliente2nom").val() + ' ' + $("#txtclienteapellidos").val(),0);
            } else {
                ZoomElemet("txtfotocliente", "Foto",
                    $("#txtxcliente1nom").val() + ' ' + $("#txtcliente2nom").val() +
                    ' ' + $("#txtclienteapellidos").val(), $("#txtreg").val());
            }
          
        } else {
            ToastBos5("Atencion", "Ingrese nombre de cliente", 'warning');
        }

}
function CapturarFirma() {
    if ($("#txtxcliente1nom").val().length > 0) { 
        if ($("#txttienefirma").val() == 0) {
            LanzarFirma();
        } else {
            ZoomElemet("txtfotofirma", "Firma",
                $("#txtxcliente1nom").val() + ' ' + $("#txtcliente2nom").val() +
                ' ' + $("#txtclienteapellidos").val(), $("#txtreg").val());
        }
    } else {
        ToastBos5("Atencion", "Ingrese nombre de cliente", 'warning');
    }
}
function LanzarFirma() {
    var htmlb = '<div class="container">' +
        '<h6>' + $("#txtxcliente1nom").val() + ' ' + $("#txtcliente2nom").val() + ' ' + $("#txtclienteapellidos").val()+'</h6>'+
        '<h6>Firma</h6>' +
        '<div class="row p-1"><div class="col-12"><div class="wrapper shadow-lg p-3 mb-5 bg-body rounded">' +
        '<canvas id="signature-pad" class="signature-pad" width="400px" height="200px"></canvas>' +
        '</div>' +
        '<button id="clear" type="button" class="btn btn-sm btn-warning">Corregir Firma</button></div></div></div>';

    $("#divmodalbody").html(htmlb);

    canvas = document.getElementById('signature-pad');

    /*window.onresize = resizeCanvas;
    resizeCanvas();*/
    signaturePad = new SignaturePad(canvas, {
        backgroundColor: 'rgb(255, 255, 255)' // necessary for saving image as JPEG; can be removed is only saving as PNG or SVG

    });
    document.getElementById('clear').addEventListener('click', function () {
        signaturePad.clear();
    });
    $('#modalfirma').modal({ backdrop: 'static', keyboard: false })
    $("#modalfirma").modal('show'); 
}
function FirmarCard() {

    //contexto.drawImage(canvas, 0, 0, canvas.width, canvas.height);
    bytesfirma = signaturePad.toDataURL('image/png');
    $('#txtfotofirma').attr('src', bytesfirma);
    $("#txttienefirma").val(1);
    $("#modalfirma").modal('hide');
}
function GetFile(BArchivo, Tipo) {
    $("#txtfotocliente").attr('src', BArchivo);
    $('#modaltomarfotos').modal('hide');
}
function ImprimeIDCard() {
    if ($('#txtreg').val() > 0) {
        try {
            var data = { ClienteID: $('#txtreg').val() };

            consumirAjax("POST", "../services/WsRk.asmx/ImprimeIDCard", JSON.stringify(data), (result) => {
                var respuesta = JSON.parse(result);
                if (respuesta.Success == false) {
                    ToastBos5('Error', ErrorMessage, 'error');
                } else {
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
}