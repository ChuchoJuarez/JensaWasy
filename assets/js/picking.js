var detalle = [];
var fileName = 'Pick List';
var editor;



var configuracion = [{
        "targets": [0,11,12,13,14,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32],
        "visible": false,
        'className': 'notexport',
    },
    {
        "targets": [2],
        'className': 'text-center notexport',
        render: function (data, type, row, meta) {
            return "<span class='text-dark' onclick='editar(" + JSON.stringify(row) + ");'><i class='fas fa-list' style='font-size: 18px'></i></span>";
        }
    },
    {
        "targets": [8],
        'className': 'text-center notexport',
        render: function (data, type, row, meta) {
            return "<span class='text-dark' onclick='imprimeReporte(" + JSON.stringify(row) + ");'><i class='fas fa-print' style='font-size: 18px'></i></span>";
        }
    },
    {
        "targets": [9],
        'className': 'text-center notexport',
        render: function (data, type, row, meta) {
            row.Opcion = 'P';
            if (row['No Control'] !== null && row.valSNP === null) {
                return "<span class='text-dark' onclick='validarSeries(" + JSON.stringify(row) + ");'><i class='far fa-calendar-times text-danger' style='font-size: 18px'></i></span>";

            } else {
                return "<span class='far fa-calendar-check text-success' style='font-size: 18px'></span>";
            }
        }
    },
    {
        "targets": [10],
        'className': 'text-center notexport',
        render: function (data, type, row, meta) {
            row.Opcion = 'I';
            if (row.valSNP !== null && row.valSNI === null) {
                if (row.OC == null) {
                    return "<span class='text-dark' onclick='validarSeries(" + JSON.stringify(row) + ");'><i class='far fa-calendar-times text-danger' style='font-size: 18px'></i></span>";
                } else {
                    return "<span class='far fa-calendar-check text-success' style='font-size: 18px'></span>";
                }
            } else {
                return "<span class='far fa-calendar-times text-danger' style='font-size: 18px'></span>";
            }
        }
    },
    {
        "targets": [15],
        'className': 'text-center notexport',
        render: function (data, type, row, meta) {
            return "<span class='text-dark' onclick='EdicionPick(" + JSON.stringify(row) + ");'><i class='fas fa-edit' style='font-size: 18px'></i></span>";
        }
    },
    {
        "targets": [17],
        'className': 'text-center notexport',
        render: function (data, type, row, meta) {
            return "<span class='text-dark' onclick='imprimeBL(" + JSON.stringify(row) + ");'><i class='fas fa-print' style='font-size: 18px'></i></span>";
        }
    },
    {
        "targets": [16],
        'className': 'text-center notexport',
        render: function (data, type, row, meta) {
            return "<span class='text-danger' onclick='DeletePick(" + JSON.stringify(row) + ");'><i class='fas fa-trash' style='font-size: 18px'></i></span>";
        }
    }
];
$(document).ready(() => {    
    $('#pagename').html("Pick List Monitor");
    CrearTabla($('#txtFechaInicial').val(), $('#txtFechaFinal').val(), fileName, configuracion);
    ComboSelectAvanceV4("txtcliente", "Select a customer", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cliente', 'Id', 'nom', 'Activo', '1', '');
    ComboSelectAvanceV4("ddlCarrier", "Select a carrier", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Transfer', 'traclave', 'tranombre', '', '', '');

});
function cargardatoscliente(CLIENTEID = 0) {
    CLIENTB = CLIENTEID == 0 ? $("#txtcliente").val() : CLIENTEID;
    ComboSelectAvanceV4("ddlCansignatario", "Select a conssinge", '-1',
        '../services/Jensa.asmx/CargarCatalogo', 'ConsignatariosBodega',
        'Id', 'Nombre', 'cliente_id', CLIENTB, '');

}
var dashboard;
var datosSesion = JSON.parse(localStorage.session);

var d = new Date();
$('#txtFechaInicial').val(d.getFullYear() + '-' + (d.getMonth() + 1) + '-' + d.getDate());
$('#txtFechaFinal').val(d.getFullYear() + '-' + (d.getMonth() + 1) + '-' + d.getDate());
$('#spanUsuario').text(datosSesion.Nombre);
$('#btnFechaInicial').on('apply.daterangepicker', function (ev, picker) {
    $('#txtFechaInicial').val(picker.startDate.format('YYYY-MM-DD'));
});
$('#btnFechaInicial').daterangepicker({
    singleDatePicker: true,
    startDate: new Date(),
    showDropdowns: true,
    minYear: 2010
});
$('#btnFechaFinal').on('apply.daterangepicker', function (ev, picker) {
    $('#txtFechaFinal').val(picker.startDate.format('YYYY-MM-DD'));
});
$('#btnFechaFinal').daterangepicker({
    singleDatePicker: true,
    startDate: new Date(),
    showDropdowns: true,
    minYear: 2010
});


$('#btnBuscar').on('click', function () {    
    var dteFechaInicial = new Date($('#txtFechaInicial').val());
    var dteFechaFinal = new Date($('#txtFechaFinal').val());

    if (dteFechaInicial > dteFechaFinal) {
        swal.fire({
            title: $('#mainPage').prop('lang') === "en" ? "Warning" : 'Alerta',
            text: $('#mainPage').prop('lang') === "en" ? "Final Date must be greater than Start Date" : "La Fecha Inicial no puede ser mayor que la Fecha Final",
            icon: "warning",
            showConfirmButton: false,
            timer: 1000,
        });
        return;
    }
    CrearTabla($('#txtFechaInicial').val(), $('#txtFechaFinal').val(), fileName, configuracion);
});
function getHorasMinutos() {
    var d = new Date();
    var h = addZero(d.getHours());
    var m = addZero(d.getMinutes());
    var s = addZero(d.getSeconds());
    return h + ":" + m + ":" + s;
}
function addZero(i) {
    if (i < 10) {
        i = "0" + i;
    }
    return i;
}
function CrearTabla(StrFechaInicio, StrFechaFinal, StrFileName, StrConfiguracion) {
    var params = [];
    
    let Btns = [{
        extend: 'excelHtml5',
        text: '<span class="fa fa-file-excel"></span> Export to Excel',
        title: "",
        filename: StrFileName,
        className: "excel",
        exportOptions: {
            columns: ':not(.notexport)'
        }
    }];



    params.push({
        StrFechaInicio: StrFechaInicio,
        StrFechaFinal: StrFechaFinal,
        ClienteID: $("#txtcliente").val() == null ? "-1" : $("#txtcliente").val(),
        StrBodega: 1            
    });

    var menucontextual = [];

    menucontextual.push({ title: "Print BL", cmd: "pbl" });
    
    var data = { datos: JSON.stringify(params) };
    CargarTablaGenericaV4Fx(JSON.stringify(data), 'tblpor',
        '../services/Jensa.asmx/ObtieneDatosPickListMonitor', StrConfiguracion, false, '', false, 'encabezadopor');

}
var Controltemporal;

function comboProveedor() {
    var ResultProveedor = AjaxCallSinMSJ('POST', '../modules/ServiceCatalogosSlam.asmx/ObtieneDatosCatalogos', JSON.stringify({ strTipoCatalogo: "Z", strValor: '', strCli: 0 }), false, true);
    if (ResultProveedor) {
        if (ResultProveedor.length > 0) {
            $.map(ResultProveedor, (item, key) => {
                $("#txtProveedorInvoice").append("<option value='" + item.StrProvId + "'>" + item.strNombre + "</option>");
            });
            $("#txtProveedorInvoice").select2(
                {
                    width: '100%',
                    dropdownParent: $("#ModalGenerarInvoice")
                }
            );
            $("#txtProveedorInvoice").change(function () {
                //CambiaCliente();
            });
        }
    }
}

function editar(registro) {
    //console.log(registro);
    localStorage.removeItem('orderpl');
    var objOrder = {
        control: registro['No Control'],
        bodega: registro.BodegaID,
        carrier: registro.Carrier,
        trailer: registro.Trailer,
        cliente: registro.Customer
        //consignatario:
    };
    localStorage.setItem('orderpl', JSON.stringify(objOrder));
    window.location.replace("DelPl.aspx?control=" + registro['No Control'] + "&bodega=" + registro.BodegaID + "&p=PM");
}
function eliminar(registro) {
    Swal.fire({
        title: "Delete",
        text: "Are you sure to delete Entry?",
        allowOutsideClick: false,
        showCancelButton: true,
        confirmButtonText: `Ok`,
        showCloseButton: true
    }).then((result) => {
        if (result.isConfirmed) {
            var params = {};
            params.StrNoControl = registro['No Control'];
            params.StrBodega = registro.BodegaID;
            EliminarEntrada(params);
        }
    })
}
function EliminarEntrada(registro) {
    try {

        var data = { datos: JSON.stringify(registro) };

        consumirAjax("POST", "../services/Jensa.asmx/EliminarEntrada", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.Success === true) {
                swal.fire({
                    title: "success",
                    text: "Record was deleted.",
                    icon: "success",
                    buttons: false,
                    timer: 1500,
                });
            }
            CrearTabla($('#txtFechaInicial').val(), $('#txtFechaFinal').val(), fileName, configuracion);
            

        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
};

function imprimeReporte(registro) {
    var params = {};
    params.control = registro['No Control'];
    params.bodegaId = registro.BodegaID;
    try {
        var data = { datos: JSON.stringify(params) };

        consumirAjax("POST", "../services/Jensa.asmx/GenerarReportePickList", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.Success === false) {
             MensajeToast('Atention:', respuesta.ErrorMessage, 'error');    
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
};
function cargarsalidas() {
    var params = {};
    params.StrNoControl = "1";
    params.StrBodega = 1;
    var data = { datos: JSON.stringify(params) };

    $("#ModalUnirSalidas").modal('show');
    CargarTablaGenericaV4Picking(JSON.stringify(data), 'tblSalidas',
        '../services/Jensa.asmx/ObtienedatosSalidas',
        [
            {
                "targets": [7, 11, 13, 14],
                "visible": false,
                'className': 'notexport',
            },
            {
                "targets": [12],
                'className': 'text-center notexport',
                render: function (data, type, row, meta) {
                    return "<span class='text-dark' onclick='GenerateDeparture(" + JSON.stringify(row) + ");'><i class='fas fa-save fa-2x'></i></span>";
                }
            }, {
                "targets": [0],
                'className': 'text-center notexport',
                render: function (data, type, row, meta) {
                    return "<input id='chkActive" + row['NoControl'].replace('/', '0') + "' onclick='chkactive(" + JSON.stringify(row) + ")' type='checkbox' class='editor-active'>";
                }
            }
        ],
        false, "", false, 'encabezadoreporteSalidas',[],[]);
}
$('#btnConsolidar').on('click', function () {
    cargarsalidas();
});
var itemsSalida2 = [];
var itemsSalida = [];
function chkactive(row) {
    var check = $("#chkActive" + row['NoControl'].replace('/', '0')).is(':checked') ? 1 : 0;
    
    if (check == 1) {
        var params = {};
        params.StrBodega = row['BodegaID'];
        params.StrNoControl = row['NoControl'];
        params.StrUsuario = datosSesion.ID;
        params.StrCliente = row['ClienteID'];
        params.StrCaja = row['Trailer'];
        params.StrLinea = row['LineaID'];
        itemsSalida2.push(params);
    } else {       
        itemsSalida2 = itemsSalida2.filter(function (valor) {
            return valor !== row['NoControl'];
        });
    }    
}
function btnUnir() {
    console.log(itemsSalida2);

    Swal.fire({
        title: "Sure you want to consolidate them in the same loading order?",
        showCancelButton: true,
        confirmButtonText: "Yes, confirm"        
    }).then((result) => {
        if (result.isConfirmed) {
            GenerarOrdendecarga(itemsSalida2);
        }
    });


}
function GenerateDeparture(row) {

    var params = {};
    params.StrBodega = row['BodegaID'];
    params.StrNoControl = row['NoControl'];
    params.StrUsuario = datosSesion.ID;
        params.StrCliente = row['ClienteID'];
    params.StrCaja = row['Trailer'];
    params.StrLinea = row['LineaID'];
    itemsSalida.push(params);
    Swal.fire({
        title: "Sure you want to generate this loading order?",
        showCancelButton: true,
        confirmButtonText: "Yes, confirm"
    }).then((result) => {
        if (result.isConfirmed) {
            GenerarOrdendecarga(itemsSalida);
        }
    });


}
function GenerarOrdendecarga(row) {
    try {             
        var data = { datos: JSON.stringify(row)};
        consumirAjax("POST", "../services/Jensa.asmx/GenerarOrdenDeCarga", JSON.stringify(data), (result) => {
            var result = JSON.parse(result);
            if (result.Success === true) {
                swal.fire({
                    title: "success",
                    text: "Order successfully generated..",
                    icon: "success",
                    buttons: true,
                });
                cargarsalidas();
                itemsSalida2 = [];
                itemsSalida = [];
            }          
        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }   

}
function validarSeries(registro) {

    try {
        var params1 = {};      
        params1.StrNoControl = registro['No Control'];
        params1.StrOpcion = registro.Opcion;
        var data = { datos: JSON.stringify(params1) };
        consumirAjax("POST", "../services/Jensa.asmx/VerificarSalida", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.Success === true) {
                swal.fire({
                    title: "Atention",
                    text: "You can't get in because it's a direct.",
                    icon: "info",
                    buttons: false,
                    timer: 1500,
                });
            }
            else {
                localStorage.removeItem('orderpl');
        var objOrder = {
            control: registro['No Control'],
            bodega: registro.BodegaID
        }
                localStorage.setItem('orderpl', JSON.stringify(objOrder));
                window.location.replace("ScanGenerate.aspx?control=" + registro['No Control'] + "&bodega=" + registro.BodegaID + "&op=" + registro.Opcion + "&p=PM");
            }
        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }


}
function imprimeBL(Control) {  

    var params = {};
    params.control = Control['No Control'];
    params.bodegaId = Control.BodegaID;
    try {
        var data = { datos: JSON.stringify(params) };

        consumirAjax("POST", "../services/Jensa.asmx/GenerarReporteBL", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.Success == false) {
                MensajeToast('Atention:', respuesta.ErrorMessage, 'error');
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
};




function DeletePick(registro) {

    try {

        Swal.fire({
            title: "Delete",
            text: "Are you sure to delete pick list " + registro['No Control'] +"?",
            allowOutsideClick: false,
            showCancelButton: true,
            confirmButtonText: `Ok`,
            showCloseButton: true
        }).then((result) => {
            if (result.isConfirmed) {
                var Dts = { numero_orden: registro['No Control'], USER: datosSesion.ID };
                var data = { datos: JSON.stringify(Dts) };
               

                consumirAjax("POST", "../services/Jensa.asmx/EliminarPackin", JSON.stringify(data), (result) => {
                    var respuesta = JSON.parse(result);
                    if (respuesta.Success === true) {
                        swal.fire({
                            title: "success",
                            text: "Record was canceled.",
                            icon: "success",
                            showCancelButton: false,
                            showDenyButton: false,
                        });
                    } else {
                        swal.fire({
                            title: "Atention",
                            text: respuesta.ErrorMessage,
                            icon: "error",
                            showCancelButton: false,
                            showDenyButton: false,
                        });
                    }
                    CrearTabla($('#txtFechaInicial').val(), $('#txtFechaFinal').val(), fileName, configuracion);                    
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
function EdicionPick(registro) {
    try {
        console.log(registro);
        cargardatoscliente(registro.cliente);
        $("#txtrowid").val(registro.SalidaID)
        $("#txtclientid").val(registro.cliente)
        $("#ddlCansignatario").val(registro.Consignatario).trigger('change');
        $("#ddlCarrier").val(registro.linea).trigger('change');
         $("#txtTrailer").val(registro.Trailer);
         $("#txtPlates").val(registro.placas);                     
         $("#txtSeal").val(registro.sellos);
        $("#txtbodegaid").val(registro.BodegaID);
        $("#txtPO").val(registro.PO);
        $("#txtOrder").val(registro.OrderNumber);
        $("#txtReference").val(registro.Reference);
         $("#controlss").html(registro['No Control']);
         $("#txtcoment").val(registro.especial_instructions);
        $("#selecttype").val(registro.TipoF).trigger('change'),
         $("#modaledicion").modal('show');        
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
};
function IrEditar() {

    Swal.fire({
        title: "Update Pick List: " + $("#controlss").html(),        
        showCancelButton: true,
        icon: "question",
        confirmButtonText: "Yes, confirm"
    }).then((result) => {
        if (result.isConfirmed) {
            let consigna = $("#ddlCansignatario").val() == null ? "-1" : $("#ddlCansignatario").val();
            let carrier = $("#ddlCarrier").val() == null ? "-1" : $("#ddlCarrier").val();
            if (consigna == '-1') {
                MensajeToast("Atention", "Please select a consignee", "error");
                return;
            }
            if (carrier == '-1') {
                MensajeToast("Atention", "Please select a carrier", "error");
                return;
            }

            let Salida = {
                ID: $("#txtrowid").val(),
                no_control: $("#controlss").html(),
                bodega: 1,
                cliente: $("#txtcliente").val() == null ? $("#txtclientid").val() : $("#txtcliente").val(),
                linea: carrier,
                caja: $("#txtTrailer").val(),
                placas: $("#txtPlates").val(),
                sellos: $("#txtSeal").val(),
                USER_ADD: datosSesion.ID,
                trackingBOL: '',
                gps: '',
                especial_instructions: $("#txtcoment").val(),
                shipto: $("#ddlCansignatario option:selected").text(),
                packing: '',
                Consignatario: consigna,
                TipoF: $("#selecttype").val(),
                Directo: 0,
                Cantidad_Salida_Tarimas: 0,
                Notificado: false,
                PO: $("#txtPO").val(),
                ORDERNUMBER: $("#txtOrder").val(),
                DRIVER: $("#txtDriver").val(),
                CAPTURA_FINALIZADA: 0,
                REFERENCIAS: $("#txtReference").val(),
                Detalle: []
            };


            RegistraSalida(Salida);
        }
    });
    
}

function RegistraSalida(registro) {
    try {

        var data = { datos: JSON.stringify(registro) };

        consumirAjax("POST", "../services/Jensa.asmx/SaveSalida", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.length > 0) {
                if (respuesta[0].Exito == "1") {
                    CrearTabla($('#txtFechaInicial').val(), $('#txtFechaFinal').val(), fileName, configuracion);
                    $("#modaledicion").modal('hide');  
                    MensajeToast("Success", respuesta[0].Descripcion, 'success');
                } else {
                    MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
                }

            }
        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
}


function comboLinea(cliente) {
    var ResultProveedor = AjaxCallSinMSJ('POST', '../modules/ServiceCatalogosSlam.asmx/ObtieneDatosCatalogos', JSON.stringify({ strTipoCatalogo: "W", strValor: '', strCli: cliente }), false, true);
    if (ResultProveedor) {
        if (ResultProveedor.length > 0) {
            $.map(ResultProveedor, (item, key) => {
                $("#ddlCarrier").append("<option value='" + item.strIdLinea + "'>" + item.strLinea + "</option>");
            });
            $("#ddlCarrier").select2(
                {
                    width: '100%',
                    dropdownParent: $("#modaledicion")
                }
            );
            $("#ddlCarrier").change(function () {
                //CambiaCliente();
            });
        }
    }
}

function comboConsignatario(cliente) {
    var ResultProveedor = AjaxCallSinMSJ('POST', '../modules/ServiceCatalogosSlam.asmx/ObtieneDatosCatalogos', JSON.stringify({ strTipoCatalogo: "X", strValor: '', strCli: cliente }), false, true);
    if (ResultProveedor) {
        if (ResultProveedor.length > 0) {
            $.map(ResultProveedor, (item, key) => {
                $("#ddlCansignatario").append("<option value='" + item.strIdConsignatario + "'>" + item.strConsignatario + "</option>");
            });
            $("#ddlCansignatario").select2(
                {
                    width: '100%',
                    dropdownParent: $("#modaledicion")
                }
            );
            $("#ddlCansignatario").change(function () {
                //CambiaCliente();
            });
        }

    }
}