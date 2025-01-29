var GuiasArray = [];
var FilesArray = [];
$(document).ready(function () {
    $('#pagename').html('Get pass');
    ComboSelectAvanceV4("txtpatio", "Select a yard", '-1', '../services/Jensa.asmx/CargarCatalogo', 'patio', 'Id', 'Nombre', '', '', '');
    ComboSelectAvanceV4("txtipo", "Select a type", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Contenedores', 'Clave', 'desc_cont', '', '', '');
    ComboSelectAvanceV4("txtcarrier", "Select a carrier", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Transfer', 'traclave', 'tranombre', '', '', '');
    ComboSelectAvanceV4("dlltfile", "Select a type file", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cto_tipo_filespass', 'Id', 'Descripcion', 'Activo', '1', '');
    ComboSelectAvanceV4("txtptipo", "Select a unit", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cto_unidad', 'Id', 'descripcion', '', '', '');
    $("#txtscantrack").on('keydown', function (e) {
        if (e.which == 13) {
            if ($("#txtscantrack").val().length > 0) {
                Addtrack();
            }
        }
    });
    $("#docsfiles").on('change',function (e) {
        var files = $('#docsfiles')[0].files;
        $("#idfilename").html(files[0].name);
    });
});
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
        $("#txtnamedoc").html(resultob[0].typef +" / "+resultob[0].name);
        $("#framedoc").attr('src', resultob[0].b64);
        $("#modaverfile").modal('show');
    } else {
        ToastBos5("ERROR", 'File not found!', 'error');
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
    })   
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
        ComboSelectAvanceV4("txtdock", "Select a dock", '-1', '../services/Jensa.asmx/CargarCatalogo',
            'patio_anden', 'Id', 'Anden', 'Patioid', $("#txtpatio").val(), '', '','AND OCUPADO =0');
    }
}
function CrearLlegadaObject() { 
    var Llegada = {}
    Llegada.NumOperacion = "";
    Llegada.NumVehiculo = $('#txtnumt').val();
    Llegada.NumVehiculoTrk = $('#txtnum').val();
    Llegada.TipoVehiculo = $('#txtipo').val();
    Llegada.Linea = $('#txtcarrier').val();
    Llegada.Nombre_Chofer = $('#txtdriver').val();
    Llegada.Pallets = $('#txtpallets').val();
    Llegada.PatioID = $('#txtpatio').val();
    Llegada.Dock = $('#txtdock').val();
    Llegada.EsDirecto = $("#txtdirect").is(':checked');
    Llegada.Vacia = $("#txtvacia").is(':checked');
    Llegada.TelChofer = $("#txtdriverph").val();
    Llegada.LicenciaChofer = $('#txtdriverlic').val();
    Llegada.Umc = $("#txtptipo").val();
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
            var ObjR = CrearLlegadaObject();
            inciarVideo(ObjR.Nombre_Chofer, ObjR.NumVehiculo);          
        } catch (e) {
            MensajeToast('Error', e.message, 'error');
        }


    }

}

function ImprimeCaratula(Id) {

    try {

        var data = {
            IdCaratula: Id,
        };

        consumirAjax("POST", "../services/Jensa.asmx/ImprimeCaratula", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.Success == false) {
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
function GetFile(BArchivo, Tipo) {

    var regsfw = $('#tblfiles tr').length;
    var obarrn = {
        iden: (regsfw +1),
        typef: 'image/jpeg',
        b64: BArchivo,
        name: Tipo,
        tipofile: 1
    }
    FilesArray.push(obarrn);
    var data = { datos: JSON.stringify(CrearLlegadaObject()) };
           DataResults = AjaxCallSinMSJ('POST', '../services/Jensa.asmx/SaveLlegada',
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
                   ImprimeCaratula(DataResults[0].Descripcion.split('-')[0]);
                   $('#modaltomarfotos').modal('hide');
                 
               }
               MensajeToast('Atencion/Atention', DataResults[0].Descripcion, tipo);
           }
}