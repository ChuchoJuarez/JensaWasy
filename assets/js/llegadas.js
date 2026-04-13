var GuiasArray = [];
var FilesArray = [];
var Tokeninfo = undefined;
var userid = 0;
$(document).ready(function () {
    $('#pagename').html('Get pass');
    ComboSelectAvanceV4("txtpatio", "Select a yard", '-1', 'services/Jensa.asmx/CargarCatalogo', 'patio', 'Id', 'Nombre', '', '', '');
    ComboSelectAvanceV4("txtipo", "Select a type", '-1', 'services/Jensa.asmx/CargarCatalogo', 'Contenedores', 'Clave', 'desc_cont', '', '', '');
    ComboSelectAvanceV4("txtcarrier", "Select a carrier", '-1', 'services/Jensa.asmx/CargarCatalogo', 'Transfer', 'traclave', 'tranombre', '', '', '');
    ComboSelectAvanceV4("dlltfile", "Select a type file", '-1', 'services/Jensa.asmx/CargarCatalogo', 'cto_tipo_filespass', 'Id', 'Descripcion', 'Activo', '1', '');
    ComboSelectAvanceV4("txtptipo", "Select a unit", '-1', 'services/Jensa.asmx/CargarCatalogo', 'cto_unidad', 'Id', 'descripcion', '', '', '');
    ComboSelectAvanceV4("txtrazon", "Select a reason", '-1', 'services/Jensa.asmx/CargarCatalogo', 'cto_motivos', 'Id', 'descripcion', 'Deentrada', '1', '');
    $("#txtscantrack").on('keydown', function (e) {
        if (e.which == 13) {
            if ($("#txtscantrack").val().length > 0) {
                Addtrack();
            }
        }
    });
    $("#txtdriver").on('focus', function (e) {
        if (FilesArray.length == 0 && Tokeninfo == undefined) {
            MensajeToast('Atencion/Atention', "The photo license is required", 'warning');
            return;
        }
    });

    var btnaddaccier = document.getElementById('btnnewcarrier');
    btnaddaccier.onclick = function () {
        AddCarrier();
    };
    
    $("#docsfiles").on('change', function (e) {
        var files = $('#docsfiles')[0].files;
        $("#idfilename").html(files[0].name);
    });
    var TimeSet = setInterval(QueHoraEs, 1000);
    SetVersion();
    $("#panelReporteador").load('app/Visor2.html');

    $("input[name='estatuscaja']").change(function () {
        var statuscaja = $("input[type='radio'][name='estatuscaja']:checked").val();
        if (statuscaja == "0") {
            $('#divcargada').css('display', 'none');
            setRequeridosDiv('divcargada', false);
            $("#txtvacia").prop('checked', true);
        } else if (statuscaja == "1") {
            $('#divcargada').css('display', '');
            setRequeridosDiv('divcargada', true);
            $("#txtvacia").prop('checked', false);
        } else {
            $('#divcargada').css('display', '');
            setRequeridosDiv('divcargada', false);
            $("#txtvacia").prop('checked', true);
        }
        $("#txt_placas_caja").prop('required', false);
        $("#txtptipo").prop('required', false);
        $("#txtptipo").prop('required', false);
        $("#txtpallets").prop('required', false);
        $("#txtsellos").prop('required', false);

    })

    Tokeninfo = getParameterByName('token');
    $('#txtllegadaid').val(0);
    userid = 0;
    setRequeridosDiv('divpatio', false);
    $("#txt_placas_caja").prop('required', false);
    $("#txtptipo").prop('required', false);
    $("#txtptipo").prop('required', false);
    $("#txtpallets").prop('required', false);
    $("#txtsellos").prop('required', false);
    if (Tokeninfo != undefined) {
        var data = { Cadena: Tokeninfo, Opcion: 'DESC' };
        consumirAjax("POST", "services/Jensa.asmx/ConverSh", JSON.stringify(data), (result) => {
            var result = JSON.parse(result);
            if (result[0].Exito === "1") {
                var CadenaArray = result[0].Descripcion.split('&');
                userid = CadenaArray[0].split('=')[1];
                $('#txtllegadaid').val(CadenaArray[1].split('=')[1]);
                BuscarDataPass();
            }
        });

        $('#divoperador').removeClass("col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12");
        $('#divoperador').addClass("col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6");
        $('#divpatio').css('display', '');
        $('#divcodumentos').css('display', '');
        $('#btnCheckin').css('display', 'none');
        $('#btnDarDock').css('display', '');
        habilitarControlesDiv('divoperador', false);
        setRequeridosDiv('divpatio', true);
        $("#txtdock").prop('required', false);
        $("#txt_placas_caja").prop('required', false);
        $("#txtptipo").prop('required', false);
        $("#txtptipo").prop('required', false);
        $("#txtpallets").prop('required', false);
        $("#txtsellos").prop('required', false);

    }
});
function BuscarDataPass() {
    var dat = {
        Control: $('#txtllegadaid').val(),
        Type: 3
    };
    consumirAjax("POST", "../services/Jensa.asmx/DataByPASS", JSON.stringify(dat), (result) => {
        var respuesta = JSON.parse(result);
        if (respuesta.length > 0) {
            $('#txt_num_truck').val(respuesta[0].NumTruck);
            $('#txt_placas_caja').val(respuesta[0].PlacasCaja);
            $('#txt_placas_truck').val(respuesta[0].PlacasTrck);
            $('#txtdriver').val(respuesta[0].Nombre_Chofer);
            $('#txtdriverph').val(respuesta[0].Telefono_Chofer);
            $('#txtdriverlic').val(respuesta[0].Licencia_chofer);
            $('#txtpallets').val(respuesta[0].Pallets);
            $('#txtrazon').val(respuesta[0].Motivo).trigger('change');
            $('#txtpatio').val(respuesta[0].PatioId).trigger('change');
            $('#txtipo').val(respuesta[0].TipoVehiculo).trigger('change');
            $('#txtptipo').val(respuesta[0].UmCPallet).trigger('change');
            $('#txtdockr').val(respuesta[0].Dock);
            if (respuesta[0].Dock.trim().length == 0) {
                EditDock();
                $("#divedi").addClass("oculto");
            } else {
                $("#divedi").removeClass("oculto");
            }
            $('#txtcaja').val(respuesta[0].NumVehiculo);
            $('#txtsellos').val(respuesta[0].Sello);
            $('#txtcarrier').val(respuesta[0].Linea).trigger('change');
            $('#txtvacia').prop('checked', respuesta[0].Vacia);
            if (respuesta[0].Vacia) {
                $('#rdvacia').prop('checked', true);
                $('#rdcargada').prop('checked', false);
            } else {
                $('#rdcargada').prop('checked', true);
                $('#rdvacia').prop('checked', false);
            }
            $('#txtnooperacion').val(respuesta[0].NumOperacion);
            if (respuesta[0].EsDirecto) {
                $("#txtdirect").prop("checked", true);
            } else {
                $("#txtdirect").prop("checked", false);
            }
            if (respuesta[0].Vacia) {
                $("#rdvacia").prop("checked", true).trigger('change');
                $("#rdcargada").prop("checked", false);
                $('#divcargada').css('display', 'none');
            } else {
                $("#xrdvacia").prop("checked", false).trigger('change');
                $("#rdcargada").prop("checked", true);
                $('#divcargada').css('display', '');
            }
            CagarPackingDePass(respuesta[0].Id);
        } else {
            MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
        }
    });
}
function CagarPackingDePass(IdPass) {
    var dat = {
        Control: IdPass,
        Type: 22
    };
    consumirAjax("POST", "../services/Jensa.asmx/DataByPASS", JSON.stringify(dat), (result) => {
        var respuesta = JSON.parse(result);
        if (respuesta.length > 0) {
            $.each(respuesta, function (i, item) {
                console.log(item);
                if (item.Exito == 0) {
                    return;
                }
                var EsHazmat = "";
                if (item.EsHazmat) {
                    EsHazmat = "checked='checked'";
                }
                var Inbond = "";
                if (item.EsInbon) {
                    Inbond = "checked='checked'";
                }
                if (!(GuiasArray.includes(item.NumGuia))) {
                    var regs = $('#tblguias tr').length;
                    var html = "<tr id='trguia" + regs + "'>" +
                        "<td style='width:70%; font-size:smaller'><label id='txtguia" + regs + "'>" + item.NumGuia + "</label></td>" +
                        "<td style='font-size:smaller;  text-align:center'><input type='checkbox' " + EsHazmat + " id='txtguiahazmat" + regs + "' class='form-check-input'/></td>" +
                        "<td style='font-size:smaller;  text-align:center'><input type='checkbox' " + Inbond + " id='txtguiainbond" + regs + "' class='form-check-input'/></td>" +
                        "<td style='font-size:smaller; text-align:center'><span class='fa fa-trash' style='cursor:pointer;color:red' onclick='DeleteGuia(" + regs + ")'></span></td>" +
                        "</tr>";
                    $('#bodyguias').append(html);
                    GuiasArray.push(item.NumGuia);
                    $("#txtscantrack").val('');
                }
            });
        }
    });
    CagarFilesDePass(IdPass);
}
function CagarFilesDePass(IdPass) {
    var dat = {
        Control: IdPass,
        Type: 4
    };
    consumirAjax("POST", "../services/Jensa.asmx/DataByPASS", JSON.stringify(dat), (result) => {
        var respuesta = JSON.parse(result);
        if (respuesta.length > 0) {
            console.log(respuesta);
            $.each(respuesta, function (i, item) {
                var typef = item.Type;
                const found = FilesArray.some(el => el.typef === typef);
                if (!found) {

                    var regsf = $('#tblfiles tr').length;
                    var html = "<tr id='trfile" + regsf + "'>" +
                        "<td style='width:70%; font-size:smaller'><label id='txttfile" + regsf + "'>" + typef + "</label></td>" +
                        "<td style='font-size:smaller; text-align:center'>" + item.FilenameDoc + "</td>" +
                        "<td style='font-size:smaller; text-align:center'><button class='btn btn-link' onclick='VerDoc(" + regsf + ")'><span class='fas fa-external-link-alt'></span></button></td>" +
                        "<td style='font-size:smaller; text-align:center'><span class='fa fa-trash' style='cursor:pointer;color:red' onclick='DeleteFile(" + regsf + ")'></span></td>" +
                        "</tr>";
                    var obarr = {
                        iden: regsf,
                        typef: typef,
                        b64: item.B64,
                        name: item.FilenameDoc,
                        tipofile: item.TipoFile
                    }
                    FilesArray.push(obarr);
                    $('#bodyfiles').append(html);
                    $('#dlltfile').val(-1).trigger('change');
                    $('#docsfiles').val('');
                    $("#idfilename").html('');
                }
            });
        }
    });
}
function QueHoraEs() {
    const options = {
        weekday: "long",
        year: "numeric",
        month: "long",
        day: "numeric",
    };
    var d = new Date();
    var t = d.toLocaleTimeString();
    document.getElementById("monhora").innerHTML = t + " ";
}
async function SetVersion() {
    try {
        var data = { Modulo: 'VersionAPP' };
        consumirAjax("POST", "services/Jensa.asmx/GetVersionModulo", JSON.stringify(data), (result) => {
            var result = JSON.parse(result);
            if (result[0].Exito === "1") {
                $('#txtversion').html(result[0].Descripcion);
            }
            return
        });
    }
    catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
    return;
}
function Addtrack() {
    if (!(GuiasArray.includes($("#txtscantrack").val()))) {
        var regs = $('#tblguias tr').length;
        var html = "<tr id='trguia" + regs + "'>" +
            "<td style='width:70%; font-size:smaller'><label id='txtguia" + regs + "'>" + $("#txtscantrack").val() + "</label></td>" +
            "<td style='font-size:smaller; text-align:center'><input type='checkbox' id='txtguiahazmat" + regs + "' class='form-check-input'/></td>" +
            "<td style='font-size:smaller; text-align:center'><input type='checkbox' id='txtguiainbond" + regs + "' class='form-check-input'/></td>" +
            "<td style='font-size:smaller; text-align:center'><span class='fa fa-trash' style='cursor:pointer;color:red' onclick='DeleteGuia(" + regs + ")'></span></td>" +
            "</tr>";
        $('#bodyguias').append(html);
        GuiasArray.push($("#txtscantrack").val());
        $("#txtscantrack").val('');
    }
}
function Addfile() {
    if ($('#docsfiles').val() !== "") {
        var file = $('#docsfiles')[0].files;
        getBase64F(file);
    } else {
        MensajeToast("Atention", "Please select a file", "error");
    }
}
function changerazon() {
    if ($("#txtrazon").val() == 1) {
        $('#divconcaja').css('display', '');
        $('#divcargada').css('display', 'none');
        setRequeridosDiv('divcargada', false);
        setRequeridosDiv('divconcaja', true);
        $("#rdvacia").prop("checked", true);

    } else if ($("#txtrazon").val() == 2) {
        $('#divconcaja').css('display', '');
        $('#divcargada').css('display', 'none');
        setRequeridosDiv('divcargada', false);
        setRequeridosDiv('divconcaja', true);
        $("#rdvacia").prop("checked", true);

    } else if ($("#txtrazon").val() == 3) {
        $('#divconcaja').css('display', 'none');
        $('#divcargada').css('display', 'none');
        setRequeridosDiv('divconcaja', false);
        setRequeridosDiv('divcargada', false);

    } else if ($("#txtrazon").val() == 6) {
       // $('#divconcaja').css('display', 'none');
        //$('#divcargada').css('display', 'none');
        setRequeridosDiv('divconcaja', false);
       // setRequeridosDiv('divcargada', false);
        setRequeridosDiv('divcaja', false);
        setRequeridosDiv('divchof', false);
        $("#rdvacia").prop("checked", false);
        $("#rdcargada").prop("checked", true);
        $("#txtsellos").prop('required', false);
    }
    else {
        $('#divconcaja').css('display', '');
        $('#divcargada').css('display', '');
    }
    $("#txt_placas_caja").prop('required', false);
    $("#txtptipo").prop('required', false);
    $("#txtptipo").prop('required', false);
    $("#txtpallets").prop('required', false);
    $("#txtsellos").prop('required', false);

}
function getBase64F(file) {
    var reader = new FileReader();
    // console.log(file[0]);
    reader.readAsDataURL(file[0]);
    reader.onload = function () {
        // console.log(reader.result);
        var dataselect = $('#dlltfile').select2('data');
        var typef = dataselect[0].text;
        const found = FilesArray.some(el => el.typef === typef);
        if (!found) {

            var regsf = $('#tblfiles tr').length;
            var html = "<tr id='trfile" + regsf + "'>" +
                "<td style='width:70%; font-size:smaller'><label id='txttfile" + regsf + "'>" + typef + "</label></td>" +
                "<td style='font-size:smaller; text-align:center'>" + file[0].name + "</td>" +
                "<td style='font-size:smaller; text-align:center'><button class='btn btn-link' onclick='VerDoc(" + regsf + ")'><span class='fas fa-external-link-alt'></span></button></td>" +
                "<td style='font-size:smaller; text-align:center'><span class='fa fa-trash' style='cursor:pointer;color:red' onclick='DeleteFile(" + regsf + ")'></span></td>" +
                "</tr>";
            var obarr = {
                iden: regsf,
                typef: typef,
                b64: reader.result,
                name: file[0].name,
                tipofile: $('#dlltfile').val()
            }
            FilesArray.push(obarr);
            $('#bodyfiles').append(html);
            $('#dlltfile').val(-1).trigger('change');
            $('#docsfiles').val('');
            $("#idfilename").html('');
        }
    };
    reader.onerror = function (error) {
        console.log('Error: ', error);
    };
}
function VerDoc(Id) {
    // $("#framedoc").attr('src', '');
    var resultob = FilesArray.filter(obj => {
        return obj.iden === Id
    });
    if (resultob != undefined) {
        $("#txtnamedoc").html(resultob[0].typef + " / " + resultob[0].name);
        $("#framedoc").attr('src', resultob[0].b64);
        $("#modaverfile").modal('show');
    } else {
        MensajeToast("ERROR", 'File not found!', 'error');
    }
}
function DeleteGuia(Id) {
    Swal.fire({
        title: "Confirm action",
        text: 'Are you sure remove the tracking from list?',
        icon: 'question',
        showDenyButton: true,
        confirmButtonText: 'Yes sure',
        denyButtonText: 'No, Cancel',
    }).then((result) => {
        if (result.isConfirmed) {
            RemoverGuia($('#txtguia' + Id).html());
            $('#trguia' + Id).remove();
        }
    });
}
function DeleteFile(Id) {
    Swal.fire({
        title: "Confirm action",
        text: 'Are you sure remove the file from list?',
        icon: 'question',
        showDenyButton: true,
        confirmButtonText: 'Yes sure',
        denyButtonText: 'No, Cancel',
    }).then((result) => {
        if (result.isConfirmed) {
            removeByAttr(FilesArray, 'iden', Id);
            $('#trfile' + Id).remove();
            console.log(FilesArray);
        }
    })

}
function CargarPatios() {
    if ($("#txtpatio").val() != null) {
        ComboSelectAvanceV4("txtdock", "Select a dock", '-1', 'services/Jensa.asmx/CargarCatalogo',
            'patio_anden', 'Id', 'Anden', 'Patioid', $("#txtpatio").val(), '', '', 'AND OCUPADO =0');
    }
}
function setDockr() {
    $("#txtdockr").val($("#txtdock").val())
}
function CrearLlegadaObject() {
    var Llegada = {}
    Llegada.Id = $('#txtllegadaid').val();
    Llegada.Del = 0;
    Llegada.NumOperacion = "";
    Llegada.Caja = $('#txtcaja').val();
    Llegada.NumVehiculoTrk = $('#txt_num_truck').val();
    Llegada.Placas_Caja = $('#txt_placas_caja').val();
    Llegada.Placas_truck = $('#txt_placas_truck').val();
    Llegada.Motivo = $('#txtrazon').val();
    Llegada.Sello = $('#txtsellos').val();
    Llegada.TipoVehiculo = $("#txtipo").val() == null ? 0 : $("#txtipo").val();
    Llegada.Linea = $('#txtcarrier').val();
    Llegada.Nombre_Chofer = $('#txtdriver').val();
    Llegada.Pallets = $('#txtpallets').val();
    Llegada.PatioID = $("#txtpatio").val() == null ? 0 : $("#txtpatio").val();
    Llegada.Dock = $("#txtdockr").val().length == 0 ? 0 : $("#txtdockr").val();
    Llegada.EsDirecto = $("#txtdirect").is(':checked'); 
    Llegada.Vacia = $("#rdvacia").is(':checked');
    Llegada.TelChofer = $("#txtdriverph").val();
    Llegada.LicenciaChofer = $('#txtdriverlic').val();
    Llegada.Umc = $("#txtptipo").val() == null ? 0 : $("#txtptipo").val();
    Llegada.User = (typeof datosSesion === 'undefined' || !datosSesion || datosSesion.Id === undefined) ? 0 : datosSesion.Id;
    Llegada.Guias = ListadoGuias();
    Llegada.FilesLlegada = FilesArray;
    return Llegada;
}
function ListadoGuias() {
    var ArrayObject = [];
    $('#tblguias tbody tr').each(function () {
        var Guia = {}
        var IDROW = $(this).attr('id').replace('trguia', '');
        Guia.NumGuia = $("#txtguia" + IDROW).html();
        Guia.EsHazmat = $("#txtguiahazmat" + IDROW).is(':checked');
        Guia.EsInbond = $("#txtguiainbond" + IDROW).is(':checked');
        Guia.OSD = false
        ArrayObject.push(Guia);
    });
    return ArrayObject;
}
function RemoverGuia(value) {
    const index = GuiasArray.indexOf(value);
    if (index > -1) {
        GuiasArray.splice(index, 1);
    }
}
var removeByAttr = function (arr, attr, value) {
    var i = arr.length;
    while (i--) {
        if (arr[i]
            && arr[i].hasOwnProperty(attr)
            && (arguments.length > 2 && arr[i][attr] === value)) {

            arr.splice(i, 1);

        }
    }
    return arr;
}
function GetPass() {

    if (Validacion("divregistro")) {
        try {
            if ($("#txtrazon").val() != 6) {
                if (FilesArray.length == 0 && Tokeninfo == undefined) {
                    MensajeToast('Atencion/Atention', "The photo license is required", 'warning');
                    return;
                }
            }
            var data = { datos: JSON.stringify(CrearLlegadaObject()) };
            DataResults = AjaxCallSinMSJ('POST', 'services/Jensa.asmx/SaveLlegada',
                JSON.stringify(data), false);
            if (DataResults) {
                tipo = 'error'
                if (DataResults[0].Exito == "1") {
                    tipo = 'success';
                    Limpiar("divregistro");
                    $("#bodyguias").empty();
                    $("#bodyfiles").empty();
                    $('#txtdirect').prop('checked', false);
                    GuiasArray = [];
                    FilesArray = [];
                    $('#txtllegadaid').val(0);
                    $('#txtpallets').val(0);
                    if (Tokeninfo == undefined) {
                        ImprimeCaratula(DataResults[0].Descripcion.split('-')[0], DataResults[0].Descripcion.split('-')[2]);
                    } else {
                        MensajeToast('Atencion/Atention', DataResults[0].Descripcion, tipo);
                        window.location = "../app/Llegadas.aspx";
                    }

                    //$('#modaltomarfotos').modal('hide');

                }
                MensajeToast('Atencion/Atention', DataResults[0].Descripcion, tipo);
            }
        } catch (e) {
            MensajeToast('Error', e.message, 'error');
        }


    }

}
function FotoLicencia() {
    try {
        //var ObjR = CrearLlegadaObject();        
        $("#divlicencias").css('display', '');
        $('#txtlicencia').html('Please take your face (Selfie)');
        iniciarVideo('', $('#txt_num_truck').val(), 'CodeLic');

    } catch (e) {
        MensajeToast('Error', e.message, 'error');
    }
}
function esIOS() {
    return [
        'iPad Simulator',
        'iPhone Simulator',
        'iPod Simulator',
        'iPad',
        'iPhone',
        'iPod'
    ].includes(navigator.platform)
        // iPad on iOS 13+ detection
        || (navigator.userAgent.includes("Mac") && "ontouchend" in document);
}
function ImprimeCaratula(Id,Folio) {
    try {
        var data = {
            IdCaratula: Id,
            Type: 1
        };
        consumirAjax("POST", "services/Jensa.asmx/ImprimeGatePass", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.Success == false) {
            } else {
                $("#framereporte").attr('src', 'data:application/pdf;base64,' + respuesta.Response);
                $("#ModalReporteador").modal('show');
                descargarPDF(respuesta.Response, Folio+".pdf");
            }
        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
}
function base64ToBlob(base64Data) {
    const base64WithoutPrefix = base64Data.split(',')[1] || base64Data;
    const byteCharacters = atob(base64WithoutPrefix);
    const byteArrays = new Uint8Array(byteCharacters.length);
    for (let i = 0; i < byteCharacters.length; i++) {
        byteArrays[i] = byteCharacters.charCodeAt(i);
    }
    return new Blob([byteArrays], { type: 'application/pdf' });
}

function descargarPDF(base64Data, nombreArchivo = 'documento.pdf') {
    const blob = base64ToBlob(base64Data);
    const url = URL.createObjectURL(blob);

    if (/iPad|iPhone|iPod/.test(navigator.userAgent)) {
        // Crear una URL con el nombre del archivo como parámetro
        const downloadUrl = `${url}#filename=${encodeURIComponent(nombreArchivo)}`;
        window.open(downloadUrl, '_blank');

        // Instrucciones para el usuario
        alert("Toque el ícono de compartir (↑) y seleccione 'Guardar en Archivos'. El archivo se guardará como: " + nombreArchivo);
    } else {
        // Descarga estándar para Android/PC
        const link = document.createElement('a');
        link.href = url;
        link.download = nombreArchivo;
        link.click();
    }
    setTimeout(() => URL.revokeObjectURL(url), 10000);
}
function GetFile(BArchivo, Tipo) {
    try {
        ttf = 4;
        if ($("#txttypof").val() == "CodeLic") {
            ttf = 6;
        }

        var newFile = {
            iden: FilesArray.length + 1,
            typef: 'image/jpeg',
            b64: BArchivo,
            name: Tipo,
            tipofile: ttf
        };

        const existingIndex = FilesArray.findIndex(file => file.tipofile === ttf);

        if (existingIndex >= 0) {
            FilesArray[existingIndex] = newFile;
        } else {
            FilesArray.push(newFile);
        }
        console.log(FilesArray);
        if (typeof ttf !== 'undefined' && ttf === 6) {
            // Esperar a que el modal se oculte completamente
            $('#modaltomarfotos').one('hidden.bs.modal', async function () {
                // Cambiar el mensaje para la segunda foto
                $('#txtlicencia').html('Now please take the front side of the license with your face');

                // Esperar breve momento antes de reabrir
                await new Promise(resolve => setTimeout(resolve, 800));

                // Volver a abrir el modal para la segunda foto
                iniciarVideo('', $('#txt_num_truck').val(), 'Back License');
            });

            // Cerrar modal
            $('#modaltomarfotos').modal('hide');
        } else {
            $('#modaltomarfotos').modal('hide');
        }

    } catch (e) {
        console.error("Error en GetFile:", e);
        MensajeToast("Error", "Could not save photo", "error");
        $('#modaltomarfotos').modal('hide');
    }
}

function VerFotos() {
    // Filtrar solo las fotos de tipo 1 y 6
    let fotos = FilesArray.filter(file => file.tipofile == 4 || file.tipofile == 6);

    if (fotos.length === 0) {
        MensajeToast("Information", "No photos found in the files array", "info");
        return;
    }

    // Mostrar el carrusel
    mostrarCarousel(fotos);
}

// Función para mostrar el carrusel (ahora es accesible globalmente)

function mostrarCarousel(fotos) {
    let carouselHTML = `
    <div id="fotosCarousel" class="carousel slide" data-bs-ride="carousel">
        <div class="carousel-indicators mb-2">`;  // Añadí mb-2 para margen inferior

    // Añadir indicadores
    fotos.forEach((foto, index) => {
        carouselHTML += `<button type="button" data-bs-target="#fotosCarousel" data-bs-slide-to="${index}" ${index === 0 ? 'class="active" aria-current="true"' : ''} aria-label="Slide ${index + 1}"></button>`;
    });

    carouselHTML += `</div><div class="carousel-inner">`;

    // Añadir items del carrusel con botón de eliminar
    fotos.forEach((foto, index) => {
        carouselHTML += `
        <div class="carousel-item ${index === 0 ? 'active' : ''} position-relative">
            <img src="${foto.b64}" class="d-block w-100 img-carousel" alt="${foto.typef}">
            
            <!-- Contenedor del botón con posición ajustada -->
            <div class="position-absolute bottom-0 start-0 end-0 pb-4 mb-3 text-center">
                <button class="btn btn-danger btn-sm shadow-sm" onclick="eliminarFoto(${foto.iden})">
                    <i class="fas fa-trash me-1"></i> Delete
                </button>
            </div>
            
            <!-- Texto descriptivo solo en desktop -->
            <div class="carousel-caption d-none d-md-block">
                <h5>${foto.typef}</h5>
                <p>${foto.name}</p>
            </div>
        </div>`;
    });

    carouselHTML += `
        </div>
        <button class="carousel-control-prev" type="button" data-bs-target="#fotosCarousel" data-bs-slide="prev">
            <span class="carousel-control-prev-icon" aria-hidden="true"></span>
            <span class="visually-hidden">Previous</span>
        </button>
        <button class="carousel-control-next" type="button" data-bs-target="#fotosCarousel" data-bs-slide="next">
            <span class="carousel-control-next-icon" aria-hidden="true"></span>
            <span class="visually-hidden">Next</span>
        </button>
    </div>`;

    // Mostrar el modal con el carrusel
    Swal.fire({
        title: 'Photos Gallery',
        html: carouselHTML,
        width: window.innerWidth <= 768 ? '95%' : '80%',
        showCloseButton: true,
        showConfirmButton: false,
        customClass: {
            popup: 'custom-carousel-popup'
        },
        didOpen: () => {
            // Inicializar el carrusel de Bootstrap
            new bootstrap.Carousel(document.getElementById('fotosCarousel'));

            // Ajustes específicos para móviles
            if (window.innerWidth <= 768) {
                const carousel = document.getElementById('fotosCarousel');
                carousel.style.maxHeight = '70vh';

                // Ajustar posición de los indicadores
                const indicators = carousel.querySelector('.carousel-indicators');
                indicators.style.bottom = 'auto';
                indicators.style.top = '10px';

                // Ajustar margen del botón
                const deleteButtons = carousel.querySelectorAll('.btn-danger');
                deleteButtons.forEach(btn => {
                    btn.style.marginBottom = '20px';
                });
            }
        }
    });
}
// Función para eliminar foto (ahora es global)
function eliminarFoto(iden) {
    Swal.fire({
        title: "Confirm delete",
        text: 'Are you sure you want to delete this photo?',
        icon: 'question',
        showDenyButton: true,
        confirmButtonText: 'Yes, delete',
        denyButtonText: 'Cancel',
        customClass: {
            container: 'swal-confirm-container'
        }
    }).then((result) => {
        if (result.isConfirmed) {
            // Eliminar la foto del FilesArray
            removeByAttr(FilesArray, 'iden', iden);

            // Eliminar la fila correspondiente en la tabla
            $(`#trfile${iden}`).remove();

            // Mostrar mensaje de éxito
            Swal.fire({
                title: 'Deleted!',
                text: 'Photo deleted successfully',
                icon: 'success',
                timer: 1500,
                showConfirmButton: false
            });

            // Volver a cargar el carrusel con las fotos actualizadas
            const fotosActualizadas = FilesArray.filter(file => file.tipofile == 4 || file.tipofile == 6);

            if (fotosActualizadas.length === 0) {
                Swal.close();
            } else {
                setTimeout(() => {
                    mostrarCarousel(fotosActualizadas);
                }, 1500);
            }
        }
    });
}
function ReturnMonitorYard() {
    window.location = "../app/Llegadas.aspx";
}
function EditDock() {
    $("#txtdock").removeAttr('disabled');
}