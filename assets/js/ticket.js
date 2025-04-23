var ObjTem = {};
var Tfoto = 0;
var fttemporal = 0;
var DCliente = "";
var TicketObj = {
    id: 0,
    cliente: 0,
    productos: 0,
    total: 0,
    folio: "",
    estatus: 1,
    estatustxt: "Abierto",
    notas: "",
    StrDelete: 0,
    Expediente: {
        Folioticket: "",
        id:0,
        ticket_id:0,
        evidencia: "",
        foto_cara: "",
        identificacion: "",
        vehiculo: "",
        firma: "",
        idbarcode: "",
        huella:"",
        StrDelete: 0
    },
    Detalle: []
};
const calculator = {
    displayValue: '0',
    firstOperand: null,
    waitingForSecondOperand: false,
    operator: null,
};
$(document).ready(function () {
    $('#pagename').html('Nuevo Ticket');

    SetEvents();
   // ComboSelectAvanceV4("txtbatunidad", "Selecione Unidad", '-1', '../services/WsRk.asmx/CargarCatalogoCbo', 'cto_um', 'Id', 'Descripcion', '', '', "ModalProducto");
    $("#ModalProducto").on("hidden.bs.modal", function () {

    });
   /* $("#ModalProducto").on("shown.bs.modal", function () {
        $('#txtfotoproducto').css('display', "none");
        $('#txtfotoproducto').attr('src', "");
        $('#btncapfoto').prop('disabled', true);
    });*/
    $("#ModalProducto").on("shown.bs.modal", function () {
        $('#txtfotoproducto').css('display', "none");
        $('#txtfotoproducto').attr('src', "");
        $('#btncapfoto').prop('disabled', true);
        if ($("#spncantdad").val() == 0) {
            $("#spncantdad").val("");
            $("#spnprecio").val("");
            $("#spncantdad").focus();
        } else {
            if ($("#spnprecio").val() == 0) {
                $("#spnprecio").val("");
                $("#spnprecio").focus();
            } 

        }

    });

    
    $('#txtticketid').val(11);
    if ($('#txtticketid').val() == 0) {
        $('#btnprint').prop('disabled', true);
    }
  
    $('#txtfotoproducto').on('load', function () {
        if ($('#txtfotoproducto').attr('src').length > 0 && parseFloat($("#spntotalp").html()) > 0) {
            $('#btnaddproducto').attr('disabled', false);
        } else {
            $('#btnaddproducto').attr('disabled', true);
        }
    });
    $("#spntotal").html(TicketObj.total);
    $("#spnnotas").html(TicketObj.notas);
    SetEstatus();
    TicketObj.user_add = datosSesion.Id;
    TicketObj.Expediente.user_add = datosSesion.Id;
    solonumeros('spnprecio');
    solonumeros('spncantdad');
});
function ImprimirTicket() {
    console.log($('#txtticketid').val());
    if ($('#txtticketid').val() > 0) {
        try {
            var data = { TicketID: $('#txtticketid').val() };

            consumirAjax("POST", "../services/WsRk.asmx/ImprimeTicket", JSON.stringify(data), (result) => {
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
function AgregarDetalle() {

    if ($("#txtproducto").val().length > 0) {
        if ($("#spncantdad").val().length > 0) {
            console.log($('input[name=txtbatunidad]:checked').val());
            if ($('input[name=txtbatunidad]:checked').val() > 0) {
                ObjTem.foliop = $("#txtproducto").val();
                ObjTem.Neto = $("#spnneto").val();
               // var datau = $('#txtbatunidad').select2('data')
                var Cl = $('input[name=txtbatunidad]:checked').val();
                if (Cl == 1) {
                    ObjTem.UnidadTxt = 'PZA';
                } else {
                    ObjTem.UnidadTxt = 'Lb';
                }
              
                ObjTem.UnidadId = Cl;
                ObjTem.cantidad = $("#spncantdad").val();
                ObjTem.precio = $("#spnprecio").val().replace("$", '');

                $('#tblventa').append('<tr id="trpro' + ObjTem.Pos + '">' +
                    '<td>' + ObjTem.Tipo + '</td>' +
                    '<td>' + ObjTem.foliop + '</td>' +
                    //'<td>' + ObjTem.Bruto+'</td>' +
                    //'<td>' + ObjTem.Tara+'</td>' +
                    '<td>' + ObjTem.cantidad + '</td>' +
                    '<td>' + ObjTem.UnidadTxt + '</td>' +
                 //   '<td>' + ObjTem.Neto + '</td>' +
                    '<td>' + ObjTem.precio + '</td>' +
                    '<td>' + (ObjTem.precio * ObjTem.cantidad) + '</td>' +
                    '<td><button onclick="TomarFotoIn(' + ObjTem.Pos + ')" class="btn btn-sm btn-primary" ><span class="fas fa-camera"></span></button></td>' +
                    '<td><button onclick="EliminarProducto(' + ObjTem.Pos + ')" class="btn btn-sm btn-danger" ><span class="fas fa-trash"></span></button></td>' +
                    '</tr>');
                TicketObj.Detalle.push(ObjTem);
                TicketObj.productos =TicketObj.Detalle.length;
                TicketObj.total += parseFloat(ObjTem.precio * ObjTem.cantidad);
                $("#spntotal").html(TicketObj.total);
                ObjTem = {};
                if (TicketObj.Detalle.length == 1) {
                    $("#tblventa").DataTable({
                     /*   columnDefs: [{
                            "targets": [6, 7],
                            'className': 'text-center',
                        }]*/
                    });
                }
               
                $("#ModalProducto").modal('hide')

            } else {
                ToastBos5("Atencion", "Seleccione unidad", 'warning');
            }
        } else {
            ToastBos5("Atencion", "Ingrese Peso", 'warning');
        }
    } else {
        ToastBos5("Atencion", "Ingrese codigo de producto", 'warning');
    }
}
function SetEstatus() {
    $("#spnstatus").removeClass('badge badge-succes');
    $("#spnstatus").removeClass('badge badge-danger');
    $("#spnstatus").removeClass('badge badge-warning');
    $("#spnstatus").removeClass('badge badge-primary');
    $("#spnstatus").removeClass('badge badge-secondary');
    switch (TicketObj.estatus) {
        case 1:
            $("#spnstatus").addClass('badge badge-succes');
            break;
        case 2:
            $("#spnstatus").addClass('badge badge-danger');
            break;
        case 3:
            $("#spnstatus").addClass('badge badge-warning');
            break;
        case 4:
            $("#spnstatus").addClass('badge badge-primary');
            break;
        case 5:
            $("#spnstatus").addClass('badge badge-secondary');
            break;
    }
    $("#spnstatus").html(TicketObj.estatustxt);
}
function TomarFotoIn(ID) {
    fttemporal = ID;
    InicFotoProducto(ID);    
   // $('#ModalFProducto').modal('show');
}
function EliminarProducto(ID) {
    Swal.fire({
        title: 'Confirmacion de accion',
        text: 'Esta seguro de eliminar el producto del ticket?',
        icon: 'question',
        showDenyButton: false,
        confirmButtonText: 'Si estoy seguro',
        denyButtonText: 'No, cancelar accion',
    }).then((result) => {
        if (result.isConfirmed) {
            $('#trpro' + ID).remove();
            let obj = TicketObj.Detalle.find(o => o.Pos === ID)

            TicketObj.total = TicketObj.total - (obj.precio * obj.cantidad);
            EliminaElProducto(ID);
            $("#spntotal").html(TicketObj.total);
        }
    })
}
function ExisteProductos(obj) {
    for (i = 0; i < TicketObj.Detalle.length; i++) {
        if (TicketObj.Detalle[i].producto === obj) {
            return true;
        }
    }
    return false;
}
function EliminaElProducto(val) {
    TicketObj.Detalle = TicketObj.Detalle.filter(function (obj) {
        return obj.Pos !== val;
    });
}
function SetEvents() {
    var link_Bateria = document.getElementById('bateria');
    var link_Metal = document.getElementById('metal');
    var link_Catalizador = document.getElementById('catalizador');
    link_Bateria.onclick = function () {
        CargarProductos(1);
    };
    link_Metal.onclick = function () {
        CargarProductos(2);
    };
    link_Catalizador.onclick = function () {
        CargarProductos(3);
    };
}
function CargarProductos(Tipo) {
    $("#productlist").html('');
    $("#btnbateria").removeClass('border border-dark bg-secondary');
    $("#btnmetal").removeClass('border border-dark bg-secondary');
    $("#btncatalizador").removeClass('border border-dark bg-secondary');
    var dat = JSON.stringify({
        Producto: Tipo,
        Activo: 1,
    });
    var htmlList = "<div class='col-2 col-md-2 col-sm-2 col-xs-2 col-xl-2 col-lg-2'><div class='card-body shadow bg-body bg-success rounded text-center text-primary' " +
        "onclick = 'CargarDataProducto(0," + Tipo + ")' style='cursor:pointer' ><span class='fas fa-plus'></span> Nuevo</div></div> ";
    ProductosArray = AjaxCallSinMSJ('POST', "../services/WsRk.asmx/CargarProductos", dat, false);
    if (ProductosArray != undefined) {
        if (Object.keys(ProductosArray).length) {

            $.each(ProductosArray, function (i, item) {
                htmlList += "<div class='col-2 col-md-2 col-sm-2 col-xs-2 col-xl-2 col-lg-2'><div class='card-body shadow bg-body rounded text-center text-primary' " +
                    "onclick = 'CargarDataProducto(" + item.Id + "," + Tipo + ")' style='cursor:pointer' > " + item.folio + " </div></div> ";
            });
            switch (Tipo) {
                case 1:
                    $("#btnbateria").addClass('border border-dark bg-secondary');
                    break;
                case 2:
                    $("#btnmetal").addClass('border border-dark bg-secondary');
                    break;
                case 3:
                    $("#btncatalizador").addClass('border border-dark bg-secondary');
                    break;
            }
        }
    }
    $("#productlist").html(htmlList);
}
function CargarDataProducto(ProductoID, Tipo) {
    var Tt = "";
    switch (Tipo) {
        case 1:
            Tt = "Baterias";
            break;
        case 2:
            Tt = "Metales";
            break;
        case 3:
            Tt = "Catalizadores";
            break;
    }
    $("#txtpreciop").val(0);
    $("#spnbruto").html('');
    $("#spntara").html('');
    $("#spnneto").val('');
    $("#spnprecio").val('1');
    $("#spnunidad").html('');
    $("#spncantdad").val();
    $("#spntotalp").html('');
    $('#txtfotoproducto').attr('src', '');
    $("#txttienefotoproducto").val(0);
    if (ProductoID == 0) {
        ObjTem.id = 0;
        ObjTem.producto = 0;
        ObjTem.cantidad = 0;
        ObjTem.precio = 0;
        ObjTem.ticket_Id = 0;
        ObjTem.foto_producto = "";
        ObjTem.evidencia = "";
        ObjTem.user_add = datosSesion.Id;
        ObjTem.StrDelete = 0;
        ObjTem.Folioticket = "";
        ObjTem.Pos = TicketObj.Detalle.length + 1;
        ObjTem.productoName = Tt;
        ObjTem.Tipo = Tt;
        ObjTem.Bruto = 1;
        ObjTem.Neto = 1;
        ObjTem.foliop = "";
        ObjTem.UnidadTxt = 'PZA';
        ObjTem.UnidadId = 1;
        ObjTem.Tara = 0;
        // $("#txtbatunidad").val() == null ? -1 : $("#txtbatunidad").val()
        //
       // $("#txtbatunidad").val(ObjTem.UnidadId).trigger('change');
        if (ObjTem.UnidadId == 1) {
            $("#txtpza").prop("checked", true);
        } else {
            $("#txtlib").prop("checked", true);
        }
        $("#txtpreciop").val(0);
       // $("#spnbruto").html(ObjTem.Bruto);
       // $("#spntara").html(ObjTem.Tara);
        $("#spnneto").val(ObjTem.Neto);
        $("#txtproducto").val(ObjTem.foliop);
        $("#spnprecio").val(ObjTem.precio);
        $("#spncantdad").val(ObjTem.cantidad);
      //  $("#spnunidad").html(ObjTem.UnidadTxt);
      //  $("#spntotalp").html(ObjTem.precio);
       // calculator.firstOperand = ObjTem.precio;
        AbrirTeclado(Tt, ObjTem.productoName);
    } else {
        DataResultsV = AjaxCallSinMSJ('POST', "../services/WsRk.asmx/InfoProducto", "{" +
            " 'ProductoID': '" + ProductoID + "'}", false);
        if (DataResultsV != undefined) {
            if (Object.keys(DataResultsV).length) {

                $.each(DataResultsV, function (i, item) {
                    ObjTem.id = 0;
                    ObjTem.producto = item.Idp;
                    ObjTem.cantidad = 1;
                    ObjTem.precio = item.precio_compra;
                    ObjTem.ticket_Id = 0;
                    ObjTem.foto_producto = "";
                    ObjTem.evidencia = "";
                    ObjTem.user_add = datosSesion.Id;
                    ObjTem.StrDelete = 0;
                    ObjTem.Folioticket = "";
                    ObjTem.Pos = TicketObj.Detalle.length + 1;
                    ObjTem.productoName = item.nombre;
                    ObjTem.Tipo = Tt;
                    ObjTem.Bruto = item.PesoBruto;
                    ObjTem.Neto = item.PesoNeto;
                    ObjTem.UnidadTxt = item.UM;
                    ObjTem.UnidadId = item.UID;
                    ObjTem.foliop = item.folio;
                    ObjTem.Tara = item.Tare;
                    $("#txtpreciop").val(ObjTem.precio ); 
                    //$("#spnbruto").html(item.PesoBruto);
                    $("#txtproducto").val(item.folio);
                //    $("#spntara").html(item.Tare);
                    $("#spnneto").val(item.PesoNeto);
                    $("#spnprecio").val(item.precio_compra);
                    //$("#txtbatunidad").val(item.UID).trigger('change');

                    if (item.UID == 1) {
                        $("#txtpza").prop("checked", true);
                    } else {
                        $("#txtlib").prop("checked", true);
                    }
                    
                //    $("#spnunidad").html(item.UM);
                 //   $("#spntotalp").html(item.precio_compra);
                    $("#spncantdad").val(1);

                    AbrirTeclado(Tt, item.folio);

                });
            }
        }
    }

}
function AbrirTeclado(Categoria, Producto) {
    $('#ModalProducto').modal({ backdrop: 'static', keyboard: false })
    $("#brdcategoria").html(Categoria);
    $("#brdproducto").html(Producto);
    $('#btnaddproducto').attr('disabled', true);
    $("#ModalProducto").modal('show');
   // resetCalculator();
    //updateDisplay();
}
function InicFotoProducto(Id) {
  //  if (parseFloat($("#spntotalp").html()) > 0) {
        if ($("#txttienefotoproducto").val() == 0) {
            iniciarVideo(1, "Foto Producto", 1);
            Tfoto = 1;
        } else {
            let indice = TicketObj.Detalle.findIndex((obj => obj.Pos == Id));
            console.log(TicketObj.Detalle[indice].evidencia);
            $("#txtfotoproducto").attr('src',  TicketObj.Detalle[indice].evidencia)
            ZoomElemet("txtfotoproducto", "Foto",
                'Foto Producto');
        }
    /*} else {
        ToastBos5("Atencion", "Ingrese una cantidad de compra antes", 'warning');
    }*/

}
function InicFoto() {


}
function inputDigit(digit) {
    const { displayValue, waitingForSecondOperand } = calculator;

    if (waitingForSecondOperand === true) {
        calculator.displayValue = digit;
        calculator.waitingForSecondOperand = false;
    } else {
        calculator.displayValue = displayValue === '0' ? digit : displayValue + digit;
    }
}
function inputDecimal(dot) {
    // If the `displayValue` does not contain a decimal point
    if (!calculator.displayValue.includes(dot)) {
        // Append the decimal point
        calculator.displayValue += dot;
    }
}
function handleOperator(nextOperator) {
    const { firstOperand, displayValue, operator } = calculator
    const inputValue = parseFloat(displayValue);

    if (operator && calculator.waitingForSecondOperand) {
        calculator.operator = nextOperator;
        return;
    }

    if (firstOperand == null) {
        calculator.firstOperand = inputValue;
        $("#spncantdad").val(inputValue);
    } else if (operator) {
        console.log(operator);
        const currentValue = firstOperand || 0;
        const result = performCalculation[operator](currentValue, inputValue);
        if (operator == "*") {
            $("#spntotalp").html(result);
            $("#spncantdad").val(currentValue);
            $("#spnprecio").val(inputValue);
            $('#btncapfoto').prop('disabled', false);
        }
        calculator.displayValue = String(result);
        calculator.firstOperand = result;
    }

    calculator.waitingForSecondOperand = true;
    calculator.operator = nextOperator;
}
const performCalculation = {
    '/': (firstOperand, secondOperand) => firstOperand / secondOperand,

    '*': (firstOperand, secondOperand) => firstOperand * secondOperand,

    '+': (firstOperand, secondOperand) => firstOperand + secondOperand,

    '-': (firstOperand, secondOperand) => firstOperand - secondOperand,

    '=': (firstOperand, secondOperand) => firstOperand
};
function resetCalculator() {
    calculator.displayValue = '0';
    calculator.firstOperand = null;
    calculator.waitingForSecondOperand = false;
    calculator.operator = null;
    $("#spntotalp").html(0);
    $("#spncantdad").val(0);
    $("#spnprecio").val(0);
}
function updateDisplay() {
    const display = document.querySelector('.calculator-screen');
    display.value = calculator.displayValue;
}

//updateDisplay();
/*
const keys = document.querySelector('.calculator-keys');
keys.addEventListener('click', (event) => {
    const { target } = event;
    if (!target.matches('button')) {
        return;
    }

    if (target.classList.contains('operator')) {
        handleOperator(target.value);
        updateDisplay();
        return;
    }

    if (target.classList.contains('decimal')) {
        inputDecimal(target.value);
        updateDisplay();
        return;
    }

    if (target.classList.contains('all-clear')) {
        resetCalculator();
        updateDisplay();
        return;
    }

    inputDigit(target.value);
    updateDisplay();
});*/
function GetFile(BArchivo, Tipo) {
    // console.log(Tipo, BArchivo);
    switch (parseInt(Tipo)) {
        case 1:
            if (Tfoto == 1) {
                $("#txttienefotoproducto").val(1);
                $('#txtfotoproducto').attr('src', BArchivo);
                $('#txtfotoproducto').css('display', "");
                let indice = TicketObj.Detalle.findIndex((obj => obj.Pos == fttemporal));
                TicketObj.Detalle[indice].evidencia = BArchivo;
                fttemporal = 0;
                //console.log(TicketObj.Detalle[indice]);
            }
            break;
        case 2:
            $('#foto_card').attr('src', BArchivo);
            TicketObj.Expediente.identificacion = BArchivo.split(',')[1];
            break;
        case 3:
            $('#foto_carro').attr('src', BArchivo);
            TicketObj.Expediente.vehiculo = BArchivo.split(',')[1];
            break;
        case 4:
            $('#foto_id').attr('src', BArchivo);
            TicketObj.Expediente.idbarcode = BArchivo.split(',')[1];
            //LeerPDF417  ImgB64
            try {

                var data = { ImgB64: TicketObj.Expediente.idbarcode, UserID:datosSesion.Id };

                consumirAjax("POST", "../services/WsRk.asmx/LeerPDF417", JSON.stringify(data), (result) => {
                    var respuesta = JSON.parse(result);

                    if (respuesta[0].Exito == "1") {
                        TicketObj.cliente = respuesta[0].Descripcion.split('%')[0];
                        swal.fire({
                            title: "Exito",
                            html: respuesta[0].Descripcion.split('%')[1],
                            icon: "success",
                            buttons: true,
                        });
                        DCliente = respuesta[0].Descripcion.split('%')[1];

                    } else {
                        ToastBos5("Error", respuesta[0].Descripcion, "error");
                    }

                });
            } catch (error) {
                console.log({
                    MensajeError: error.message,
                    Stack: error.stack
                });
            }

            break;
        case 6:
            $('#foto_huella').attr('src', BArchivo);
            TicketObj.Expediente.huella = BArchivo.split(',')[1];
            break;
    }
    if (location.protocol === 'https:') {
        $video.play();
    }
    if ((location.hostname === "localhost") || (location.hostname === "127.0.0.1")) {
        $video.play();
    }
    $('#modaltomarfotos').modal('hide');
}
function InfoCliente() {
    if (DCliente.length > 0) {
        swal.fire({
            title: "Exito",
            html: DCliente,
            icon: "success",
            buttons: true,
        });
    }
}
function LanzarFirma() {
    var htmlb = '<div class="container">' +
        /*        '<h6>' + $("#txtxcliente1nom").val() + ' ' + $("#txtcliente2nom").val() + ' ' + $("#txtclienteapellidos").val() + '</h6>' +*/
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
    TicketObj.Expediente.firma = signaturePad.toDataURL('image/png');
    $('#foto_firma').attr('src', TicketObj.Expediente.firma);
    $("#modalfirma").modal('hide');

}
function GenExpediente(Opcion) {
    //console.log('evento carrusel');
    switch (Opcion) {
        case 2:
            InicFotoExpediente("Foto ID Front", Opcion);
            break;
        case 3:
            InicFotoExpediente("Foto Vehiculo", Opcion);
            break;
        case 4:
            InicFotoExpediente("Foto ID Barcode", Opcion);
            break;
        case 5:
            LanzarFirma();
            break;
        case 6:
            InicFotoExpediente("Foto Huella", Opcion);
            break;
    }

} function InicFotoExpediente(Text, Tipo) {
    switch (Tipo) {
        case 2:
            if (TicketObj.Expediente.identificacion.length > 0) {
                ZoomElemet("foto_card", "Foto",
                    'Foto ID Front');
            } else {
                iniciarVideo(Tipo, Text, Tipo);
            }
            break;
        case 3:
            if (TicketObj.Expediente.vehiculo.length > 0) {
                ZoomElemet("foto_carro", "Foto",
                    'Foto Vehiculo');
            } else {
                iniciarVideo(Tipo, Text, Tipo);
            }
            break;

        case 4:
            if (TicketObj.Expediente.idbarcode.length > 0) {
                ZoomElemet("foto_id", "Foto",
                    'Foto ID Barcode');
            } else {
                iniciarVideo(Tipo, Text, Tipo);
            }
            break;
        case 6:
            if (TicketObj.Expediente.huella.length > 0) {
                ZoomElemet("foto_huella", "Foto",
                    'Foto Huella');
            } else {
                iniciarVideo(Tipo, Text, Tipo);
            }
            break;
        default:
    }

}
function GuardarTicket() {
    if (ValidarTicket()) {
        /*TicketObj.Expediente = JSON.stringify(TicketObj.Expediente);
        TicketObj.Detalle = JSON.stringify(TicketObj.Detallet);*/
        var data = { datos: TicketObj };

        consumirAjax("POST", "../services/WsRk.asmx/RegistraTicket", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);

            if (respuesta[0].Exito == "1") {
                ToastBos5("Exito", respuesta[0].Descripcion, 'success');
                $('#txtticketid').val(respuesta[0].Descripcion);
                $('#btnprint').prop('disabled', false);
            } else {
                ToastBos5("Error", respuesta[0].Descripcion, "error");
            }

        });
    }
}
function Limpiar() {
    $("#spnstatus").html('');
    $("#spntotal").html('0');
    $("#spnnotas").html('');
    $("#tblventa > tbody").html("");
     ObjTem = {};
     Tfoto = 0;
     TicketObj = {
        id: 0,
        cliente: 0,
        productos: 0,
        total: 0,
        folio: "",
        estatus: 1,
        estatustxt: "Abierto",
        user_add: datosSesion.Id,
        notas: "",
        StrDelete: 0,
        Expediente: {
            Folioticket: "",
            id: 0,
            ticket_id: 0,
            evidencia: "",
            foto_cara: "",
            identificacion: "",
            vehiculo: "",
            firma: "",
            idbarcode: "",
            huella: "",
            user_add: datosSesion.Id,
            StrDelete: 0
        },
        Detalle: []
    };
}
function ValidarTicket() {
    var Exito = true;
    if (TicketObj.Detalle.length == 0) {
        ToastBos5("Atencion", "No se puede guardar un ticket sin detalle", 'warning');
        Exito = false;
    }
    if (TicketObj.Expediente.firma.length == 0) {
        ToastBos5("Atencion", "La firma es requerida", 'warning');
        Exito = false;
    }
    if (TicketObj.Expediente.huella.length == 0) {
        ToastBos5("Atencion", "La huella es requerida", 'warning');
        Exito = false;
    }
    if (TicketObj.Expediente.identificacion.length == 0) {
        ToastBos5("Atencion", "Foto de ID Frontal es requerida", 'warning');
        Exito = false;
    }
    if (TicketObj.Expediente.vehiculo.length == 0) {
        ToastBos5("Atencion", "Foto de placas es requerida", 'warning');
        Exito = false;
    }
    if (TicketObj.Expediente.idbarcode.length == 0) {
        ToastBos5("Atencion", "Foto de ID es requerida", 'warning');
        Exito = false;
    }
    return Exito;
}