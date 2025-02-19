var GuiasArray = [];
var FilesArray = [];
$(document).ready(function () {
    $('#pagename').html('Entry');
    ComboSelectAvanceV4("dllbodega", "Select a Warehouse", '-1', '../services/Jensa.asmx/CargarCatalogo', 'BODEGAS', 'Id', 'Nombre', '', '', '');
    ComboSelectAvanceV4("dllcarrier", "Select a carrier", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Transfer', 'traclave', 'tranombre', '', '', '');
    ComboSelectAvanceV4("dllcliente", "Select a customer", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cliente', 'Id', 'nom', 'Activo', '1', '');
    ComboSelectAvanceV4("ddlUnidadg", "Select a unit", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cto_unidad', 'Id', 'descripcion', '', '', '');
    $("#dllbodega").val(1).trigger('change');
    $("#ddlestatus").select2();
    IniciarBtn();
    $("#txtpass").on('keydown', function (e) {
        if (e.which == 13) {
            if ($("#txtpass").val().length > 0) {
                BuscarDataPass();
            }
        }
    });
    $('#txtCantidad').on("change", function () {
        if (partsWeightMap.get($('#txtPartNum').val()) != undefined && Number.isInteger(parseInt($('#txtCantidad').val()))) {
            $('#txtPeso').val(partsWeightMap.get($('#txtPartNum').val()) * $('#txtCantidad').val());
            $('#txtPesoKG').val(($('#txtPeso').val() / 0.4536));
       }        
    });

});
function IniciarBtn() {
    var BtnAddPackList = document.getElementById('btnAddpack');
    var BtnDetalle = document.getElementById('entryDetail-btn');
    var BtnFotos = document.getElementById('fotos-btn');
    var BtnImpresiones = document.getElementById('labels-btn');
    var BtnPNC = document.getElementById('Incident-btn');
    BtnAddPackList.onclick = function () {

        if ($("#txtPackingList").val() != "") {
            var exists = $('#listpcklist li:contains(' + $("#txtPackingList").val() + ')').length;
            let packing = $("#txtPackingList").val();
            if (exists == 0) {
                $("#listpcklist").append('<li class="list-group-item d-flex justify-content-between align-items-center" id="pckl' + $("#txtPackingList").val() + '">' +
                    '<label>' + $("#txtPackingList").val() + '</label>' +
                    '<span class= "badge bg-danger rounded-pill pe-auto" style="cursor:pointer" onclick="RemoverPackList(\'' + $("#txtPackingList").val() + '\') " > X</span >' +
                    '</li> ');
            } else {

                ToastBos5('Atention', `Packing: ${packing} is already in use`, 'warning');
            }
        } else {
            ToastBos5('Atention', 'Please enter a packing list', 'warning');
        }
    };
   
    $('#btnFechaEnt').on('apply.daterangepicker', function (ev, picker) {
        $('#txtFechaEnt').val(picker.startDate.format('YYYY-MM-DD'));
    });
    $('#btnFechaEnt').daterangepicker({
        singleDatePicker: true,
        startDate: new Date(),
        showDropdowns: true,
        minYear: 2010
    }
    );
    BtnDetalle.onclick = function () {      
        if ($("#txtEntradaId").val() == 0) {
            MensajeToast('Atention', 'Please before save a Entry', 'warning');
            return;
        }
        $('#ModalDetalle').modal('show');
    };
    BtnFotos.onclick = function () {
        if ($("#txtEntradaId").val() == 0) {
            MensajeToast('Atention', 'Please before save a Entry', 'warning');
            return;
        }       
        $('#ModalFotos').modal('show');
    };
    BtnImpresiones.onclick = function () {
        if ($("#txtEntradaId").val() == 0) {
            MensajeToast('Atention', 'Please before save a Entry', 'warning');
            return;
        }
        $('#ModalImpresiones').modal('show');
    };
    BtnPNC.onclick = function () {
        if ($("#txtEntradaId").val() == 0) {
            MensajeToast('Atention', 'Please before save a Entry', 'warning');
            return;
        }
        $('#ModalNPC').modal('show');
    };


}
function CargarNumParteByCliente() {
    if ($("#dllcliente").val() != null) {
        ComboSelectAvanceV4("txtPartNum", "Select a part", '-1', '../services/Jensa.asmx/CargarCatalogo',
            'NumPartes', 'Id', "'['+numparte+'] '+ description", 'Cliente_id', $("#dllcliente").val(), 'ModalDetalle', '', '');
    }
}
function CargarDatosNumParte() {

}
function RemoverPackList(PcList) {
    try {
        Swal.fire({
            title: "Delete",
            text: "Are you sure to delete packing?",
            allowOutsideClick: false,
            showCancelButton: true,
            confirmButtonText: `Ok`,
            showCloseButton: true
        }).then((result) => {
            if (result.isConfirmed) {
                $("#pckl" + PcList).remove();
                swal.fire({
                    title: "Atention",
                    text: "Please save the entry to complete the deletion process.",
                    icon: "info",
                    buttons: false,
                });
            }
        })
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }

}


function BuscarDataPass() {
    var dat = {
        Control: $("#txtpass").val(),
        Type: 1
    };
    consumirAjax("POST", "../services/Jensa.asmx/DataByPASS", JSON.stringify(dat), (result) => {
        var respuesta = JSON.parse(result);
        if (respuesta.length > 0) {                                                
            $("#dllcarrier").val(respuesta[0].Linea).trigger('change');
            $("#ddlUnidadg").val(respuesta[0].UmCPallet).trigger('change');
            $("#txtCaja").val(respuesta[0].NumVehiculo);
            $("#txtTotalTarimas").val(respuesta[0].Pallets);
            $("#txtFechaEnt").val(DateSqlISO(respuesta[0].FechaReg));            
            CagarPackingDePass(respuesta[0].Id);

        } else {
            ToastBos5("ERROR", respuesta[0].Descripcion, 'error');
        }
    });
}
function CagarPackingDePass(IdPass) {
    var dat = {
        Control: IdPass,
        Type: 2
    };
    consumirAjax("POST", "../services/Jensa.asmx/DataByPASS", JSON.stringify(dat), (result) => {
        var respuesta = JSON.parse(result);
        if (respuesta.length > 0) {
            $.each(respuesta, function (i, item) {
                if (item.NumGuia != "") {
                    var exists = $('#listpcklist li:contains(' + item.NumGuia + ')').length;
                    let packing = item.NumGuia;
                    if (exists == 0) {
                        $("#listpcklist").append('<li class="list-group-item d-flex justify-content-between align-items-center" id="pckl' + $("#txtPackingList").val() + '">' +
                            '<label>' + packing + '</label>' +
                            '<span class= "badge bg-danger rounded-pill pe-auto" style="cursor:pointer" onclick="RemoverPackList(\'' + $("#txtPackingList").val() + '\') " > X</span >' +
                            '</li> ');
                    } else {

                        ToastBos5('Atention', `Packing: ${packing} is already in use`, 'warning');
                    }
                } else {
                    ToastBos5('Atention', 'Please enter a packing list', 'warning');
                }
            });
            
          

        } else {
            ToastBos5("ERROR", respuesta[0].Descripcion, 'error');
        }
    });
}

function cargarDataentrada() {

}
function CargarDetalleentrada() {

}
function CargarPackingentry() {

}
function CargarRacks() {
    if ($("#dllseccionbodega").val() != null) {
        ComboSelectAvanceV4("dllrack", "Select a section", '-1', '../services/Jensa.asmx/CargarCatalogo',
            'Racks', 'Id', 'descripcion', 'SeccionID', $("#dllseccionbodega").val(), '', '','');
    }
}
function CargarSecciones() {
    if ($("#dllbodega").val() != null) {
        ComboSelectAvanceV4("dllseccionbodega", "Select a rack", '-1', '../services/Jensa.asmx/CargarCatalogo',
            'SeccionesBodega', 'Id', 'descripcion', 'BodegaId', $("#dllbodega").val(), '', '', '');
    }
}
function CrearEntradaObject(Del=0, Select=0) { 
    var Entrada = {}
    Entrada.Del = Del;
    Entrada.Select = Select;
    Entrada.ID = $("#txtEntradaId").val();
    Entrada.bodegaId = $("#").val();
    Entrada.cliente = $("#").val();
    Entrada.linea = $("#").val();
    Entrada.total_tarimas = $("#").val();
    Entrada.USER = 0;
    Entrada.UnidadG = $("#").val();
    Entrada.Status = $("#").val();
    Entrada.Total_Tarimas2 = $("#").val();


    Entrada.fecha_llegada = null;        
    Entrada.Fecha_Descar = null;          
    Entrada.hora_llegada = "";            


    Entrada.control = $("#").val();
    Entrada.bl = $("#").val();
    Entrada.factura = $("#").val();
    Entrada.referencia_cliente = $("#").val();
    Entrada.entrada = $("#").val();
    Entrada.caja = $("#").val();
    Entrada.sellos = $("#").val();
    Entrada.comentarios = $("#").val();
    Entrada.gatepass = $("#").val();
    Entrada.numero_orden = $("#").val();
    Entrada.po = $("#").val();
    Entrada.IniD = $("#").val();
    Entrada.FinD = $("#").val();

    Entrada.danada = false;
    Entrada.pl = false;
    Entrada.Directo = false;
    Entrada.CAPTURAFINALIZADA = false;

    Entrada.Detalle = [];
    Entrada.PckList = [];     
    return Entrada;
}
function AgregarDetalle(){

}
function CrearObjetoDetalle() {
    var inventariovivo = {}
    inventariovivo.Del = 0;
    inventariovivo.Select = 0;
    inventariovivo.ID = $("#txtEntradaId").val();
    inventariovivo.no_control = $("#").val();
    inventariovivo.bodega = $("#").val();
    inventariovivo.serie = $("#").val();
    inventariovivo.no_parte = $("#").val();
    inventariovivo.descripcion = $("#").val();
    inventariovivo.numero_referencia = $("#").val();
    inventariovivo.cantidad = $("#").val();
    inventariovivo.cantidad_disponible = $("#").val();
    inventariovivo.unidad = $("#").val();
    inventariovivo.peso = $("#").val();
    inventariovivo.seccion = $("#").val();
    inventariovivo.no_controlS = '';
    inventariovivo.cantidad_salida = $("#").val();
    inventariovivo.USER = 0;
    inventariovivo.no_pallet = $("#").val();
    inventariovivo.no_parte_c = $("#").val();
    inventariovivo.rma = $("#").val();
    inventariovivo.Packlist = $("#").val();
    inventariovivo.Cliente = $("#").val();
    inventariovivo.cantidad_bulto = $("#").val();
    inventariovivo.unidad_bulto = $("#").val();
    inventariovivo.Damage = false;
    inventariovivo.HAZMAT = false;
    inventariovivo.STATUS = $("#").val();
    inventariovivo.EXPIRATIONDATE = null;
    inventariovivo.cantidad_retencion = $("#").val();
    inventariovivo.codigo_retencion = $("#").val();
    inventariovivo.lote_tarima = $("#").val();
    inventariovivo.temperature = $("#").val();
    inventariovivo.lote_cliente = $("#").val();
    inventariovivo.CANTIDAD_RENTENCION = $("#").val();
    inventariovivo.LOTE = $("#").val();
    inventariovivo.HAZMAT_CODE = $("#").val();

    return inventariovivo;
}