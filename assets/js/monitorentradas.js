$(document).ready(function () {
    $('#pagename').html('Entry Monitor');
    ComboSelectAvanceV4("ddlclientes", "Select a customer", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cliente', 'Id', 'nom', 'Activo', '1', '');
    IniciaFechas();
    CargarListado();
    
});
function IniciaFechas() {
    var d = new Date();

    $('#txtFechaInicial').val(d.getFullYear() + '-' + (d.getMonth() + 1) + '-' + d.getDate());
    $('#txtFechaFinal').val(d.getFullYear() + '-' + (d.getMonth() + 1) + '-' + d.getDate());

    $('#btnFechaInicial').on('apply.daterangepicker', function (ev, picker) {
        $('#txtFechaInicial').val(picker.startDate.format('YYYY-MM-DD'));
    });
    $('#btnFechaInicial').daterangepicker({
        singleDatePicker: true,
        startDate: new Date(),
        showDropdowns: true,
        minYear: 2010
    }
    );
    $('#btnFechaFinal').on('apply.daterangepicker', function (ev, picker) {
        $('#txtFechaFinal').val(picker.startDate.format('YYYY-MM-DD'));
    });
    $('#btnFechaFinal').daterangepicker({
        singleDatePicker: true,
        startDate: new Date(),
        showDropdowns: true,
        minYear: 2010
    }
    );
    $("#btnBuscar").click(function () {
        CargarListado();
    });
}
function CargarListado() {
    ConfigTblColumns = [
        {
            "targets": [0],
            'className': 'details-control text-center',
            'orderable': false,
            'data': null,
        },
        {
            "targets": [1,2],
            "visible": false,
        },
        {
            "targets": [16],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (data) {
                    return "<span class='fas fa-check text-success'></span>";
                } else {
                    return '';
                }
            }
        },
        {
            "targets": [17],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (data) {
                    return "<span class='fas fa-check text-success'></span>";

                } else {
                    return '';
                }
            }
        },
        {
            "targets": [18],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (!row.Closed) {  
                    return "<button type='button' class='btn btn-outline-warning' onclick='Editarentry(" + JSON.stringify(row) + ");'><span class='text-warning' ><i class='fas fa-edit' style='font-size: 18px'></i></span></button>";               
                } else {
                    return '';
                }
            }
        },
        {
            "targets": [19],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {

                return "<button type='button' class='btn btn-outline-primary' onclick='PrintLabelentry(" + JSON.stringify(row) + ");'><span class='text-primary' ><i class='fas fa-print' style='font-size: 18px'></i></span></button>";
            }
        },
        {
            "targets": [22],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (!row.Closed) {
                    return "<button type='button'   class='btn btn-danger' onclick='DeleteEntry(" + JSON.stringify(row) + ")'><span class='fas fa-trash'></span></button>"
                } else {
                    return "";
                }
            }
        },
        {
            "targets": [20],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (data) {
                    return "<span class='fas fa-check text-success'></span>";

                } else {
                    return "<span class='fas fa-ban text-danger'></span>";
                }
            }
        },
    ];

    var params = [];
    params.push({
        StrFechaInicio: $('#txtFechaInicial').val(),
        StrFechaFinal: $('#txtFechaFinal').val(),
        ClienteID: $("#ddlclientes").val() == null ? '-1' : $("#ddlclientes").val(),
        TipoOpcion: 1,
        StrReferencia: ""
    });

    var data = { datos: JSON.stringify(params) };
    CargarTablaGenericaV4Fx(JSON.stringify(data), 'tblmonen',
        '../services/Jensa.asmx/MonitorEntrys', ConfigTblColumns, false, true, false, 'encabezadomonen');


}

function Editarentry(row) {
    try {
        Swal.fire({
            title: "Edit",
            text: "Are you sure edit entry " + row.Entry +"?",
            allowOutsideClick: false,
            showCancelButton: true,
            confirmButtonText: `Ok`,
            showCloseButton: true
        }).then((result) => {
            if (result.isConfirmed) {
                window.location = "../app/Entrada.aspx?token=" + row.Id
               /* var CadenaEncrypt = "EID=" + row.Id;
                DataEncrypt = AjaxCallSinMSJ('POST', '../services/Jensa.asmx/ConverSh',
                    "{'Cadena':'" + CadenaEncrypt + "','Opcion':'CON' }", false);
                if (DataEncrypt) {
                    if (DataEncrypt.length > 0) {
                        if (DataEncrypt[0].Exito === "1") {
                            window.location = "../app/Entrada.aspx?token=" + DataEncrypt[0].Descripcion;
                        } else {
                            MensajeToast("Error!", DataEncrypt[0].Descripcion, 'error');
                        }
                    }
                }*/
            }
        })
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
}
function DeleteEntry(row) {
    try {
        Swal.fire({
            title: "Delete",
            text: "Are you sure delete entry " + row.Entry + "?",
            allowOutsideClick: false,
            showCancelButton: true,
            confirmButtonText: `Ok`,
            showCloseButton: true
        }).then((result) => {
            if (result.isConfirmed) {
                var objsend = CrearEntradaObject(row,1, 0);
                var data = { datos: JSON.stringify(objsend) };
                consumirAjax("POST", "../services/Jensa.asmx/AMBC_Entrada", JSON.stringify(data), (result) => {
                    var respuesta = JSON.parse(result);
                    if (respuesta.length > 0) {
                            if (respuesta[0].Exito == "1") {
                                CargarListado();
                                MensajeToast("SUCCESS", respuesta[0].Descripcion, 'success');
                            } else {
                                MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
                            }
                    }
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
function CrearEntradaObject(data, Del = 0, Select = 0) {
    var Entrada = {}
    Entrada.Del = Del;
    Entrada.Select = Select;
    Entrada.ID = data.Id;
    Entrada.bodegaId = data.bodegaid;
    Entrada.cliente = 0;
    Entrada.linea =0;
    Entrada.total_tarimas = data.Qty;
    Entrada.USER = datosSesion.ID;
    Entrada.UnidadG =0;
    Entrada.Status = 0;
    Entrada.Total_Tarimas2 = data.Qty;


    Entrada.fecha_llegada = "";
    Entrada.Fecha_Descar = null;
    Entrada.hora_llegada = "";


    Entrada.control = data.Entry;
    Entrada.bl = data.Bl;
    Entrada.factura = data.Invoice;
    Entrada.referencia_cliente = data["RB Reference"];
    Entrada.entrada = data.Entry;
    Entrada.caja = "";
    Entrada.sellos = "";
    Entrada.comentarios = "";
    Entrada.gatepass = data["Gate Pass"];
    Entrada.numero_orden = data.PO;
    Entrada.po = data.PO;
    Entrada.IniD = null;
    Entrada.FinD = null;

    Entrada.danada = 0;
    Entrada.pl = 0;
    Entrada.Directo = 0;
    Entrada.CAPTURAFINALIZADA = 0;
    Entrada.Transbordo =0;
    Entrada.Ltl = 0;
    Entrada.Detalle = [];
    Entrada.PckList = [];
    return Entrada;
}
function PrintLabelentry(row) {   
    var data = {
        StrNoControl: row.Entry,
        Packing: '',
        TipoImpresion: 'Entry',
        EntradaID: row.Id,
        BodegaID: row.bodegaid,
        Desde: '',
        Hasta: '',
        TotalBultos: row.Qty,
    };
    consumirAjax("POST", "../services/Jensa.asmx/GenerarEtiquetasEntrada", JSON.stringify(data), (result) => {
        var respuesta = JSON.parse(result);
        if (respuesta.Success == false) {
        } else {
            $("#framereporte").attr('src', 'data:application/pdf;base64,' + respuesta.Response);
            $("#ModalReporteador").modal('show');
        }
    });
}
function formathtml(data) {
    if (data !== undefined) {
        var params = [];
        params.push({
            StrFechaInicio: '',
            StrFechaFinal: '',
            ClienteID: '-1',
            TipoOpcion: 2,
            StrReferencia: data.Entry
        });

        var dataj = { datos: JSON.stringify(params) };
        var htmlr = '<div class="table-responsive w-100">';
        DataIncs = AjaxCallSinMSJ('POST', '../services/Jensa.asmx/MonitorEntrys',
            JSON.stringify(dataj), false);
        if (DataIncs) {
            if (DataIncs.length > 0) {
                htmlr += '<table id = "tblinfo' + data.Id + '"class="table w-100 cell-border  table-reflow table-condensed" >' +
                    '<thead id="encabezadoreporte' + data.Id + '">' +
                    '<tr>' +
                    '<th>Packlist</th>' +
                    '<th>Part No</th>' +
                    '<th>Serie</th>' +
                    '<th>Qty</th>' +
                    '<th>Unit</th>' +
                    '<th>Qty x Bundle</th>' +
                    '<th>Unit x Bundle</th>' +
                    '<th>Weight</th>' +
                    '<th>Description</th>'+                    
                    '<th>Section</th>' +
                    '<th>Rack</th>' +
                    '</tr>' +
                    '</thead>' +
                    '<tbody id="bodyinfo' + data.ID + '">';
                $.each(DataIncs, function (i, item) {
                    htmlr += "<tr>" +
                        '<td>' + item.Packlist + '</td>' +
                        '<td>' + item.no_parte + '</td>' +
                        '<td>' + item.Serial + '</td>' +
                        '<td>' + item.cantidad + '</td>' +    
                        '<td>' + item.u1 + '</td>' +  
                        '<td>' + item.cantidad_bulto + '</td>' +
                        '<td>' + item.u2 + '</td>' +  
                        '<td>' + item.peso + '</td>' +
                        '<td>' + item.descripcion + '</td>' +
                        '<td>' + item.Seccion + '</td>' +       
                        '<td>' + item.Rack + '</td>' +  
                        "</tr>";
                });

                htmlr += '</tbody></table>';
            }
        }
        htmlr += ' </div>';
        return htmlr;
    }
    else {
        return "";
    }
}