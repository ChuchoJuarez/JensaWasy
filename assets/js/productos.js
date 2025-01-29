var CatalogoTitulo = "";
var CatalogoLeyenda = "";
var CatalogoTbl = "";
var CatalogoDiv = "";
var CatalogoClass = "";
var CatalogoEntbl = "";
var Method = "";
var TipoProducto = 0;
var ConfigTblColumns = [];
$(document).ready(function () {
    $('#pagename').html('Productos');
    SetEvents();

});
function SetEvents() {
    var link_Bateria = document.getElementById('bateria');
    var link_Metal = document.getElementById('metal');
    var link_Catalizador = document.getElementById('catalizador');
    var btn_Editar = document.getElementById('btnedit');
    var btn_Save = document.getElementById('btnsave');
    var btn_Delete = document.getElementById('btndelete');
    var btn_new = document.getElementById('btnnew');
    var chk_activos = document.getElementById('filtroactivo');

    link_Bateria.onclick = function () {
        TipoProducto = 1;
        CatalogoTitulo = "Bateria";
        CatalogoLeyenda = "Bateria";
        CatalogoTbl = 'tblbateria';
        CatalogoEntbl = "encabezadoreportebateria";
        CatalogoDiv = 'tblbateriadiv';
        Method = "RegistraProducto";
        ConfigTblColumns = [
            {
                "targets": [0],
                "visible": false,
            },
        ];
        CargarTablaCtos(false);
    };
    link_Metal.onclick = function () {
        TipoProducto = 2;
        CatalogoTitulo = "Metal";
        CatalogoLeyenda = "Metal";
        CatalogoTbl = 'tblmetal';
        CatalogoEntbl = "encabezadoreportemetal";
        CatalogoDiv = 'tblmetaldiv';
        Method = "RegistraProducto";
        ConfigTblColumns = [
            {
                "targets": [0],
                "visible": false,
            },
        ];
        CargarTablaCtos(false);
    };
    link_Catalizador.onclick = function () {
        TipoProducto = 3;
        CatalogoTitulo = "Catalizador";
        CatalogoLeyenda = "Catalizador";
        CatalogoTbl = 'tblcatalizador';
        CatalogoEntbl = "encabezadoreportecatalizador";
        CatalogoDiv = 'tblcatalizadordiv';
        Method = "RegistraProducto";
        ConfigTblColumns = [
            {
                "targets": [0],
                "visible": false,
            },        
        ];
        CargarTablaCtos(false);
    };

    btn_new.onclick = function () {
        $("#txtreg").val('');
        $("#foliocode").val('');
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
        confirmButtonText: 'Yes',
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
    Elemento_Catalogo.Activo = $('#chkactivo').prop('checked') ? 1 : 0;
    Elemento_Catalogo.user_add = datosSesion.Id;
    Elemento_Catalogo.StrDelete = Del;
    Elemento_Catalogo.id = 0;
    Elemento_Catalogo.EsMetal = 0;
    Elemento_Catalogo.Tipo_Metal = 0;
    Elemento_Catalogo.Tipo_producto_id = TipoProducto;
    Elemento_Catalogo.tipo = CatalogoTitulo;
    Elemento_Catalogo.folio = $("#foliocode").val();
    if ($("#txtreg").val() != "") {
        Elemento_Catalogo.id = $("#txtreg").val();
    }
    switch (CatalogoTitulo) {
        case "Bateria":
            Elemento_Catalogo.marca = $("#txtbatmarca").val();
            Elemento_Catalogo.modelo = $("#txtbatmodelo").val();
            Elemento_Catalogo.serie = $("#txtbatserie").val();
            Elemento_Catalogo.precio_venta = $("#txtbatventa").val();
            Elemento_Catalogo.precio_compra = $("#txtbatcompra").val();
            Elemento_Catalogo.PesoBruto = $("#txtbatbruto").val();
            Elemento_Catalogo.PesoNeto = $("#txtbatneto").val();
            Elemento_Catalogo.Tare = Elemento_Catalogo.PesoBruto - Elemento_Catalogo.PesoNeto;
            Elemento_Catalogo.Unidad = $("#txtbatunidad").val() == null ? -1 : $("#txtbatunidad").val();
            Elemento_Catalogo.descripcion = $("#txtbatdescripcion").val();
            Elemento_Catalogo.notas = $("#txtbatnotas").val();
            Elemento_Catalogo.nombre = $("#txtbatnombre").val();
            Elemento_Catalogo.anio = $("#txtbatanio").val();
            break;
        case "Metal":
            Elemento_Catalogo.EsMetal = 1;
            Elemento_Catalogo.Tipo_Metal = $("#txtmetaltipo").val();
            Elemento_Catalogo.marca = $("#txtmetalmarca").val();
            Elemento_Catalogo.modelo = $("#txtmetalmodelo").val();
            Elemento_Catalogo.serie = $("#txtmetalserie").val();
            Elemento_Catalogo.precio_venta = $("#txtmetalventa").val();
            Elemento_Catalogo.precio_compra = $("#txtmetalcompra").val();
            Elemento_Catalogo.PesoBruto = $("#txtmetalbruto").val();
            Elemento_Catalogo.PesoNeto = $("#txtmetalneto").val();
            Elemento_Catalogo.Tare = Elemento_Catalogo.PesoBruto - Elemento_Catalogo.PesoNeto;
            Elemento_Catalogo.Unidad = $("#txtmetalunidad").val() == null ? -1 : $("#txtmetalunidad").val();
            Elemento_Catalogo.descripcion = $("#txtmetaldescripcion").val();
            Elemento_Catalogo.notas = $("#txtmetalnotas").val();
            Elemento_Catalogo.nombre = $("#txtmetalnombre").val();
            Elemento_Catalogo.anio = $("#txtmetalanio").val();
            break;
        case "Catalizador":
            Elemento_Catalogo.marca = $("#txtcatmarca").val();
            Elemento_Catalogo.modelo = $("#txtcatmodelo").val();
            Elemento_Catalogo.serie = $("#txtcatserie").val();
            Elemento_Catalogo.precio_venta = $("#txtcatventa").val();
            Elemento_Catalogo.precio_compra = $("#txtcatcompra").val();
            Elemento_Catalogo.PesoBruto = $("#txtcatbruto").val();
            Elemento_Catalogo.PesoNeto = $("#txtcatneto").val();
            Elemento_Catalogo.Tare = Elemento_Catalogo.PesoBruto - Elemento_Catalogo.PesoNeto;
            Elemento_Catalogo.Unidad = $("#txtcatunidad").val() == null ? -1 : $("#txtcatunidad").val();
            Elemento_Catalogo.descripcion = $("#txtcatdescripcion").val();
            Elemento_Catalogo.notas = $("#txtcatnotas").val();
            Elemento_Catalogo.nombre = $("#txtcatnombre").val();
            Elemento_Catalogo.anio = $("#txtcatanio").val();
            break;
    }
    console.log(Elemento_Catalogo);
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
    console.log()
    var dat = JSON.stringify({
        Producto: TipoProducto,
        Activo: $('#filtroactivo').prop('checked') ? 1 : 0,
    });
    CargarTablaGenericaV4(dat, CatalogoTbl,
        '../services/WsRk.asmx/CargarProductos', ConfigTblColumns, true, '', false, CatalogoEntbl);
    $('#tblbateriadiv').css('display', 'none');
    $('#tblcatalizadordiv').css('display', 'none');
    $('#tblmetaldiv').css('display', 'none');
    $('#' + CatalogoDiv).css('display', '');
    $("#PanelCaptura").load('productos/' + CatalogoTitulo + '.html');
    $('#tlcatalogo').html(CatalogoLeyenda);
    if (!Recarga) {
        $('#ModalProductos').modal('show');
    }
    habilitatooltipsv5();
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
                MensajeToast("Exito", "Operacion de " + CatalogoLeyenda + " " + msh, "success");
                $("#txtreg").val('');
                $("#foliocode").val('');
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
function SetData(data) {
    //console.log(data);
    Limpiar("form" + CatalogoTitulo);
    DataResultsV = AjaxCallSinMSJ('POST', "../services/WsRk.asmx/InfoProducto", "{" +
        " 'ProductoID': '" + data.Id + "'}", false);
    if (DataResultsV != undefined) {
        if (Object.keys(DataResultsV).length) {
            $.each(DataResultsV, function (i, item) {
                var actv = data.Active;
                $("#txtreg").val(data.Id);
                $("#foliocode").val(data.folio);
                switch (CatalogoTitulo) {

                    case "Bateria":
                        $("#txtbatunidad").val(item.Unidad).trigger('change');
                        $("#txtbatmarca").val(item.marca);
                        $("#txtbatmodelo").val(item.modelo);
                        $("#txtbatserie").val(item.serie);
                        $("#txtbatventa").val(item.precio_venta);
                        $("#txtbatcompra").val(item.precio_compra);
                        $("#txtbatbruto").val(item.PesoBruto);
                        $("#txtbatneto").val(item.PesoNeto);
                        $("#txtbatdescripcion").val(item.descripcion);
                        $("#txtbatnotas").val(item.notas);
                        $("#txtbatnombre").val(item.nombre);
                        $("#txtbatanio").val(item.anio);
                        break;

                    case "Metal":
                        $("#txtmetaltipo").val(item.Tipo_Metal).trigger('change');
                        $("#txtmetalunidad").val(item.Unidad).trigger('change');
                        $("#txtmetalmarca").val(item.marca);
                        $("#txtmetalmodelo").val(item.modelo);
                        $("#txtmetalserie").val(item.serie);
                        $("#txtmetalventa").val(item.precio_venta);
                        $("#txtmetalcompra").val(item.precio_compra);
                        $("#txtmetalbruto").val(item.PesoBruto);
                        $("#txtmetalneto").val(item.PesoNeto);
                        $("#txtmetaldescripcion").val(item.descripcion);
                        $("#txtmetalnotas").val(item.notas);
                        $("#txtmetalnombre").val(item.nombre);
                        $("#txtmetalanio").val(item.anio);
                        break;
                    case "Catalizador":
                        $("#txtcatunidad").val(item.Unidad).trigger('change');
                        $("#txtcatmarca").val(item.marca);
                        $("#txtcatmodelo").val(item.modelo);
                        $("#txtcatserie").val(item.serie);
                        $("#txtcatventa").val(item.precio_venta);
                        $("#txtcatcompra").val(item.precio_compra);
                        $("#txtcatbruto").val(item.PesoBruto);
                        $("#txtcatneto").val(item.PesoNeto);
                        $("#txtcatdescripcion").val(item.descripcion);
                        $("#txtcatnotas").val(item.notas);
                        $("#txtcatnombre").val(item.nombre);
                        $("#txtcatanio").val(item.anio);
                        break;
                }
                $('#chkactivo').prop('checked', actv);
               
            });
        }
    }

}