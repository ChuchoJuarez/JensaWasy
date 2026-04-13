var Detalle = [];
var CRow = 0;
var Tokeninfo = undefined;
var TotalPallets = 0;

$(document).ready(function () {

    $('#pagename').html('Entry');
    ComboSelectAvanceV4("dllbodega", "Select a Warehouse", '-1', '../services/Jensa.asmx/CargarCatalogo', 'BODEGAS', 'Id', 'Nombre', '', '', '');
    ComboSelectAvanceV4("dllcarrier", "Select a carrier", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Transfer', 'traclave', 'tranombre', '', '', '');
    ComboSelectAvanceV4("dllcliente", "Select a customer", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cliente', 'Id', 'nom', 'Activo', '1', '');
    ComboSelectAvanceV4("ddlUnidadg", "Select a unit", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cto_unidad', 'Id', 'descripcion', '', '', '');
    ComboSelectAvanceV4("ddlUnidad", "Select a unit", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cto_unidad', 'Id', 'descripcion', '', '', '');
    ComboSelectAvanceV4("ddlUnidadb", "Select a unit", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cto_unidad', 'Id', 'descripcion', '', '', '');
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
    let partsWeightMap = new Map();
    $('#txtCantidad').on("change", function () {
        if (partsWeightMap.get($('#txtPartNum').val()) != undefined && Number.isInteger(parseInt($('#txtCantidad').val()))) {
            $('#txtPeso').val(partsWeightMap.get($('#txtPartNum').val()) * $('#txtCantidad').val());
            $('#txtPesoKG').val(($('#txtPeso').val() / 0.4536));
        }
    });
    $('#ModalImpresiones').on('show.bs.modal', function () {
        $('#currentEntryNumber').text($("#txtEntrada").val());
    });

    var btnaddaccier = document.getElementById('btnnewcarrier');
    btnaddaccier.onclick = function () {
        AddCarrier('dllcarrier');
    };

    Tokeninfo = getParameterByName('token');
    var EntradaID = 0
    var Select = 1;
    if (Tokeninfo != undefined) {

        EntraURl = Tokeninfo;
        if (EntraURl != undefined) {
            if (EntraURl != null) {
                EntradaID = parseInt(EntraURl) > 0 ? parseInt(EntraURl) : 0;
                $("#txtEntradaId").val(EntradaID);
                if (EntradaID == 0) {
                    Select = 0;
                }
                DataEntrada(Select);
            }
        }
       /* var data = { Cadena: Tokeninfo, Opcion: 'DESC' };
        consumirAjax("POST", "../services/Jensa.asmx/ConverSh", JSON.stringify(data), (result) => {
            var result = JSON.parse(result);
            if (result[0].Exito === "1") {
                var CadenaArray = result[0].Descripcion;
                EntraURl = CadenaArray.split('=')[1];
                if (EntraURl != undefined) {
                    if (EntraURl != null) {
                        EntradaID = parseInt(EntraURl) > 0 ? parseInt(EntraURl) : 0;
                        $("#txtEntradaId").val(EntradaID);
                        if (EntradaID == 0) {
                            Select = 0;
                        }
                        DataEntrada(Select);
                    }
                }

            }
        });*/

    } else {
        $("#txtEntradaId").val(EntradaID);
        if (EntradaID == 0) {
            Select = 0;
        }
        DataEntrada(Select);
    }
});
function LoadCharges() {
    if ($("#dllcliente").val() == null) {
        MensajeToast('Atention', 'Please select a customer', 'warning');
        $("#dllcliente").focus();
        return;
    }
    AbriCargos($("#txtEntrada").val(), 0, null, $("#txtReferencia").val(), $("#dllcliente").val());
}

function IniciarBtn() {
    var BtnAddPackList = document.getElementById('btnAddpack');
    var BtnDetalle = document.getElementById('entryDetail-btn');
    var BtnFotos = document.getElementById('fotos-btn');
    var BtnImpresiones = document.getElementById('labels-btn');
    var BtnPNC = document.getElementById('Incident-btn');
    var BtnSave = document.getElementById('SaveEntrada');
    var BtnCargos = document.getElementById('CargosEntrada');
    var BtnDocs = document.getElementById('DocumentosEntrada');
    var BtnNueva = document.getElementById('NuevaEntrada');
    var BtnDelete = document.getElementById('EliminarEntrada');
    var BtnShare = document.getElementById('CompartirEntrada');
    var BtnSaveDetalle = document.getElementById('btnsavedetalle');

    BtnAddPackList.onclick = function () {

        if ($("#txtPackingList").val() != "") {
            var exists = $('#listpcklist li:contains(' + $("#txtPackingList").val() + ')').length;
            let packing = $("#txtPackingList").val();
            if (exists == 0) {
                $("#listpcklist").append('<li class="list-group-item d-flex justify-content-between align-items-center" id="pckl' + $("#txtPackingList").val() + '">' +
                    '<label>' + $("#txtPackingList").val() + '</label>' +
                    '<span class= "badge bg-danger rounded-pill pe-auto" style="cursor:pointer" onclick="RemoverPackList(\'' + $("#txtPackingList").val() + '\') " > X</span >' +
                    '</li> ');
                $("#txtPackingList").val('');
                $("#txtPackingList").focus();
            } else {

                MensajeToast('Atention', `Packing: ${packing} is already in use`, 'warning');
            }
        } else {
            MensajeToast('Atention', 'Please enter a packing list', 'warning');
        }
    };
    var d = new Date();
    $('#txtFechaEnt').val(d.getFullYear() + '-' + (d.getMonth() + 1) + '-' + d.getDate() + ' ' + d.getHours() + ':' + d.getMinutes());
    $('#btnFechaEnt').on('apply.daterangepicker', function (ev, picker) {
        $('#txtFechaEnt').val(picker.startDate.format('YYYY-MM-DD H:mm'));
    });
    $('#btnFechaEnt').daterangepicker({
        timePicker: true,
        locale: {
            format: 'YYYY-MM-DD H:mm'
        },
        singleDatePicker: true,
        startDate: new Date(),
        showDropdowns: true,
        minYear: 2010
    }
    );


    $('#txtFechaExpiration').val(d.getFullYear() + '-' + (d.getMonth() + 1) + '-' + d.getDate());
    $('#btnFechaExpiration').on('apply.daterangepicker', function (ev, picker) {
        $('#txtFechaExpiration').val(picker.startDate.format('YYYY-MM-DD'));
    });
    $('#btnFechaExpiration').daterangepicker({
        singleDatePicker: true,
        startDate: new Date(),
        showDropdowns: true,
        minYear: 2010
    }
    );
    BtnDetalle.onclick = function () {
        if ($("#dllcliente").val() == null) {
            MensajeToast('Atention', 'Please select a customer', 'warning');
            $("#dllcliente").focus();
            return;
        }
        if (!CargarPacking()) {
            MensajeToast('Atention', 'Please enter at least one packing or tracking', 'warning');
            $("#txtPackingList").focus();
            return;
        }
        Limpiar('detalleentrada');
        $("#EsEdicion").val(0);
        $("#txtCantidad").val(1);
        $("#txtCantidadb").val(1);
        $("#txtCantidad").prop('readonly', false);
        $("#ParteId").val(0);
        document.getElementById('ddlCategoria').value = "InOrganic";
        $('#ModalDetalle').modal('show');
    };
    BtnSaveDetalle.onclick = function () {
        ValidarDetalle();
    };
    BtnFotos.onclick = function () {
        if (TotalPallets == 0) {
            MensajeToast('Atention', 'Please select a customer', 'warning');
            return;
        }
        $('#ModalFotos').modal('show');
    };
    BtnSave.onclick = function () {
        var bultos_totales = parseInt($("#txtTotalTarimas").val());
        if (bultos_totales == 0) {
            MensajeToast("ERROR", "The total bundles/pallets entry can not be zero", 'error');
            $("#txtTotalTarimas").focus();
            return;
        }
        const totalInventario = Detalle.reduce((sum, item) => sum + item.cantidad, 0);
       // console.log(totalInventario, bultos_totales);
        if (totalInventario === bultos_totales) {
        } else if (totalInventario > bultos_totales) {
            MensajeToast("ERROR", "The total bundles/pallets of the entry detail can not be more than Total bundles/pallets of entry", 'error');
            $("#txtTotalTarimas").focus();
            return;
        } else {
            MensajeToast("ERROR", "The total bundles/pallets of the entry detail can not be less than Total bundles/pallets of entry", 'error');
            $("#txtTotalTarimas").focus();
            return;
        }
        Swal.fire({
            title: "Confirm Save entry data: " + $("#txtEntrada").val(),
            text: 'Are you sure save the entry information?',
            icon: 'question',
            showDenyButton: true,
            confirmButtonText: 'Yes sure',
            denyButtonText: 'No, Cancel',
        }).then((result) => {
            if (result.isConfirmed) {
                DataEntrada(0, 0);
            }
        })

    };
    BtnCargos.onclick = function () {
        LoadCharges();
    };
    BtnDelete.onclick = function () {
        EliminaEntrada();
    };
    BtnDocs.onclick = function () {
        CargarDocumentos();
    };
    BtnNueva.onclick = function () {
        NuevaEntrada();
    };
    BtnShare.onclick = function () {
        CompartirEntrada();
    };
    BtnImpresiones.onclick = function () {


        if (TotalPallets == 0) {
            MensajeToast('Atention', 'Please add details to the entry', 'warning');
            return;
        }

        var ResultCargos = AjaxCallSinMSJ('POST', '../services/Jensa.asmx/GetCharges', JSON.stringify({ Control: $("#txtEntrada").val() }), false, true);

        console.log("Resultados de cargos:", ResultCargos); // Para depuración

        if (ResultCargos) {
            if (ResultCargos.length > 0) {
                // Versión segura para mostrar el modal
                setTimeout(function () {
                    var modalElement = document.getElementById('ModalImpresiones');
                    if (modalElement) {
                        // Para Bootstrap 5:
                        // new bootstrap.Modal(modalElement).show();

                        // Para Bootstrap 3/4:
                        $('#ModalImpresiones').modal('show');
                    } else {
                        console.error('Modal no encontrado en el DOM');
                    }
                }, 100);
            } else {
                Swal.fire({
                    title: "Entry charges",
                    text: 'There are no charges registered, do you want to register any to entry: ' + $("#txtEntrada").val() + '?',
                    icon: 'question',
                    showDenyButton: true,
                    confirmButtonText: 'Yes',
                    denyButtonText: 'No, i will be register they later.',
                }).then((result) => {
                    if (result.isConfirmed) {
                        LoadCharges();
                    } else {
                        setTimeout(function () {
                            $('#ModalImpresiones').modal('show');
                        }, 100);
                    }
                });
            }
        } else {
            Swal.fire({
                title: "Entry charges",
                text: 'There are no charges registered, do you want to register any to entry: ' + $("#txtEntrada").val() + '?',
                icon: 'question',
                showDenyButton: true,
                confirmButtonText: 'Yes',
                denyButtonText: 'No, i will be register they later.',
            }).then((result) => {
                if (result.isConfirmed) {
                    LoadCharges();
                } else {
                    setTimeout(function () {
                        $('#ModalImpresiones').modal('show');
                    }, 100);
                }
            });
        }
      
       
    };
    BtnPNC.onclick = function () {
        $('#ModalNPC').modal('show');
    };
}
function ValidarDetalle() {

    if ($("#txtpacklist").val() != "-1") {
        if (Validacion("detalleentrada")) {

            if (parseInt($("#EsEdicion").val()) > 0) {
                removeByAttr(Detalle, 'Row', parseInt($("#EsEdicion").val()));
                document.getElementById("TrDet" + $("#EsEdicion").val()).remove();
            }

            var bultos_totales = parseInt($("#txtTotalTarimas").val());
           
            const totalInventario = Detalle.reduce((sum, item) => sum + item.cantidad, 0);


            if ((totalInventario + parseInt($("#txtCantidad").val())) > bultos_totales) {
                MensajeToast("ERROR", "The total sum of the detail cannot be greater than the entry, please verify.", 'error');
                $("#txtCantidad").focus();
                return;
            }



            if (!$("#directCheck").is(':checked')) {
                // Procesar solo un registro
                var DetalleObj = CrearObjetoDetalle();

                var data = { datos: JSON.stringify(DetalleObj) };
                consumirAjax("POST", "../services/Jensa.asmx/SaveDetalleEntrada", JSON.stringify(data), (result) => {
                    // Tu lógica de éxito aquí
                    ProcesarRespuesta(result, DetalleObj);
                });
            } else {
                // Procesar múltiples registros (ciclo)
                for (var i = 0; i < parseInt($("#txtCantidad").val()); i++) {
                    var DetalleObj = CrearObjetoDetalle(0,0,(i+1));

                    var data = { datos: JSON.stringify(DetalleObj) };
                    consumirAjax("POST", "../services/Jensa.asmx/SaveDetalleEntrada", JSON.stringify(data), (result) => {
                        // Tu lógica de éxito aquí
                        ProcesarRespuesta(result, DetalleObj);
                    });
                }
            }

            $("#ModalDetalle").modal('hide');

        }
    } else {
        MensajeToast("ERROR", "Please select a packing", 'error');
        $("#txtpacklist").focus();
    }

}
// Función para manejar la respuesta (extraída para no repetir código)
function ProcesarRespuesta(result, DetalleObj) {
    if (result.status == 500) {
        MensajeToast("ERROR", result.responseJSON.Message, 'error');
        return;
    }
    var respuesta = JSON.parse(result);
    if (respuesta.length > 0) {
        if (respuesta[0].Exito == 0) {
            MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
            return;
        }
    }
    CRow++;
    DetalleObj.Row = CRow;
    var strrow = "<tr id='TrDet" + CRow + "'><td>" + CRow + "</td>" +
        "<td>" + DetalleObj.Packlist + "</td>" +
        "<td>" + DetalleObj.no_parte + "</td>" +
        "<td>" + DetalleObj.no_parte_c + "</td>" +
        "<td>" + DetalleObj.descripcion + "</td>" +
        "<td>" + DetalleObj.serie + "</td>" +
        "<td>" + DetalleObj.numero_referencia + "</td>" +
        "<td>" + DetalleObj.cantidad + "</td>" +
        "<td>" + DetalleObj.unidadtxt + "</td>" +
        "<td>" + DetalleObj.peso + "</td>";

    if (DetalleObj.Damage) {
        strrow += "<td><span class='fas fa-times text-danger'></span></td>";
    } else {
        strrow += "<td></td>";
    }

    if (DetalleObj.HAZMAT) {
        strrow += "<td><span class='fas fa-radiation text-primary'></span></td>";
    } else {
        strrow += "<td></td>";
    }

    DetalleObj.ID = respuesta[0].Descripcion.split('-')[0];
    strrow += "<td><button class='btn btn-warning' onclick='EditarDetalle(" + JSON.stringify(DetalleObj) + ")'><span class='fas fa-edit' ></span></button></td>" +
        "<td><button class='btn btn-danger' onclick='EliminarDetalle(" + JSON.stringify(DetalleObj) + ")'><span class='fas fa-trash' ></span></button></td></tr>"

    $("#tbodymercancia").append(strrow);
    Detalle.push(DetalleObj);
    TotalPallets += DetalleObj.cantidad;

    Limpiar('detalleentrada');
}
function conversionPeso() {
    let pesoKG = $('#txtPeso').val() * 0.453592;
    $('#txtPesoKG').val(pesoKG);
}
function CargarPacking() {
    var ValidaPacking = false;
    $("#txtpacklist").html(''); // Limpiar select

    var ListaPacking = GetPcklis();
    if (ListaPacking != null && ListaPacking.length > 0) {
        // Agregar opciones al select
        for (var i = 0; i < ListaPacking.length; i++) {
            $("#txtpacklist").append('<option value="' + ListaPacking[i] + '">' + ListaPacking[i] + '</option>');
        }

        // Inicializar Select2
        $("#txtpacklist").select2({ width: '100%' });

        // Seleccionar el primer elemento (índice 0)
        setTimeout(function () {
            $('#txtpacklist').val($('#txtpacklist option:first').val()).trigger('change.select2');
        }, 100); // Pequeño delay para asegurar que Select2 esté listo
        ValidaPacking = true;
    }

    return ValidaPacking;
}
function GetPcklis() {
    var Lista = [];
    var listItems = $("#listpcklist li");
    listItems.each(function (idx, li) {
        Lista.push($(li).children()[0].innerHTML);
    });
    return Lista;
}
function conversionPesoKG() {
    let pesoLbs = $('#txtPesoKG').val() * 2.20462;
    $('#txtPeso').val(pesoLbs);
}
function CargarNumParteByCliente() {
    /*  if ($("#dllcliente").val() != null) {
          ComboSelectAvanceV4("txtPartNum", "Select a part", '-1', '../services/Jensa.asmx/CargarCatalogo',
              'NumPartes', 'Id', "'['+numparte+'] '+ description", 'Cliente_id', $("#dllcliente").val(), 'ModalDetalle', '', '');
      }*/
}
function CargarDatosNumParte() {
    if ($("#txtPartNum").val() != null) {
        var dat = {
            NoParteID: parseInt($("#txtPartNum").val()),
            Type: 1,
            ClienteId: parseInt($("#dllcliente").val()),
        };
        consumirAjax("POST", "../services/Jensa.asmx/DataNumParte", JSON.stringify(dat), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.length > 0) {
                SetDataParte(respuesta[0])

            } else {
                MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
            }
        });
    }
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
            if (respuesta[0].Exito == "0") {
                MensajeToast("Atention!", respuesta[0].Descripcion, 'warning');
                return;
            }
            $("#dllcarrier").val(respuesta[0].Linea).trigger('change');
            $("#ddlUnidadg").val(respuesta[0].UmCPallet).trigger('change');
            $("#txtCaja").val(respuesta[0].NumVehiculo);
            $("#txtTotalTarimas").val(respuesta[0].Pallets);
            $("#txtFechaEnt").val(DateSqlISO(respuesta[0].FechaReg));
            $("#txtSellos").val(respuesta[0].Sello);
            CagarPackingDePass(respuesta[0].Id);


        } else {
            MensajeToast("ATENTION", "404 NOT FOUND", 'warning');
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

                        MensajeToast('Atention', `Packing: ${packing} is already in use`, 'warning');
                    }
                } else {
                    MensajeToast('Atention', 'Please enter a packing list', 'warning');
                }
            });



        } else {
            MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
        }
    });
}
function CargarDetalleentrada(ControlEntry) {
    var dat = {
        Control: ControlEntry,
        Type: 2
    };
    consumirAjax("POST", "../services/Jensa.asmx/DataByControl", JSON.stringify(dat), (result) => {
        var respuesta = JSON.parse(result);
        if (respuesta.length > 0) {
            $.each(respuesta, function (i, item) {
                CRow++;
                var DetalleObj = CrearObjetoDetalleBd(item);
                //var Row = $('#tbodymercancia tr').length + 1;
                DetalleObj.Row = CRow;
                var strrow = "<tr id='TrDet" + CRow + "'><td>" + CRow + "</td>" +
                    "<td>" + DetalleObj.Packlist + "</td>" +
                    "<td>" + DetalleObj.no_parte + "</td>" +
                    "<td>" + DetalleObj.no_parte_c + "</td>" +
                    "<td>" + DetalleObj.descripcion + "</td>" +
                    "<td>" + DetalleObj.serie + "</td>" +
                    "<td>" + DetalleObj.numero_referencia + "</td>" +
                    "<td>" + DetalleObj.cantidad + "</td>" +
                    "<td>" + DetalleObj.unidadtxt + "</td>" +
                    "<td>" + DetalleObj.peso + "</td>";
                if (DetalleObj.Damage) {
                    strrow += "<td><span class='fas fa-times text-danger'></span></td>";
                } else {
                    strrow += "<td></td>";
                }
                if (DetalleObj.HAZMAT) {
                    strrow += "<td><span class='fas fa-radiation text-primary'></span></td>";
                } else {
                    strrow += "<td></td>";
                }
  
                strrow += "<td><button class='btn btn-warning' onclick='EditarDetalle(" + JSON.stringify(DetalleObj) + ")'><span class='fas fa-edit' ></span></button></td>" +
                    "<td><button class='btn btn-danger' onclick='EliminarDetalle(" + JSON.stringify(DetalleObj) + ")' ><span class='fas fa-trash' ></span></button></td></tr>"
                $("#tbodymercancia").append(strrow);
                Detalle.push(DetalleObj);
                TotalPallets += DetalleObj.cantidad;
                $("#ModalDetalle").modal('hide');
                Limpiar('detalleentrada');
            });
        } else {
            //  MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
        }
    });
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
function EliminarDetalle(Row) {
    console.log(Row);
    try {
        Swal.fire({
            title: "Delete",
            text: "Are you sure to delete detail from entry?",
            allowOutsideClick: false,
            showCancelButton: true,
            confirmButtonText: `Ok`,
            showCloseButton: true
        }).then((result) => {
            if (result.isConfirmed) {

                var DetalleObj = CrearObjetoDetalle(1);
                DetalleObj.ID = Row.ID
                var data = { datos: JSON.stringify(DetalleObj) };
                consumirAjax("POST", "../services/Jensa.asmx/SaveDetalleEntrada", JSON.stringify(data), (result) => {
                    if (result.status == 500) {
                        MensajeToast("ERROR", result.responseJSON.Message, 'error');
                        return;
                    }
                    var respuesta = JSON.parse(result);
                    if (respuesta.length > 0) {
                        if (respuesta[0].Exito == 0) {
                            MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
                            return;
                        }
                    }

                    removeByAttr(Detalle, 'Row', Row.Row);
                    document.getElementById("TrDet" + Row.Row).remove();
                    console.log(Detalle);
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
function EditarDetalle(Row) {
    Limpiar('detalleentrada');
    CargarPacking();
    $("#txtIDReg").val(Row.ID);
    $("#EsEdicion").val(Row.Row);
    $("#txtEntrada").val(Row.no_control);
    $("#dllbodega").val(Row.bodega).trigger('change');
    $("#dllcliente").val(Row.Cliente).trigger('change');
    $("#txtSerie").val(Row.serie);
    $("#txtGuia").val(Row.numero_referencia);
    $("#txtCantidad").val(Row.cantidad);
    $("#txtCantidad").prop('readonly', true);
    $("#ddlUnidad").val(Row.unidad).trigger('change');
    $("#txtPeso").val(Row.peso);
    $("#txtSeccionCombo").val(Row.seccion).trigger('change');
    $("#txtPartNumP").val(Row.no_parte_c);
    $("#txtpacklist").val(Row.Packlist).trigger('change');
    $("#txtCantidadb").val(Row.cantidad_bulto);
    $("#ddlUnidadb").val(Row.unidad_bulto).trigger('change');
    $('#checkDamage').prop('checked', Row.Damage);
    $('#checkHazmat').prop('checked', Row.HAZMAT);
    $("#txtTemperature").val(Row.temperature);
    $("#txtLote").val(Row.LOTE);
    $("#txtHazmatCode").val(Row.HAZMAT_CODE);
    $("#txtFechaExpiration").val(Row.EXPIRATIONDATE);
    //$("#txtPartNum").val(Row.ParteID).trigger('change');
    $("#txtPartNum").val(Row.no_parte);
    $("#txtDescripcion").val(Row.descripcion);
    $("#ParteId").val(Row.ParteID);
    $("#dllrackD").val(Row.rack).trigger('change');
    $('#directCheck').prop('checked', true);
    if (Row.cantidad>1) {
        $('#directCheck').prop('checked', false);
    }
    conversionPeso();
    $('#ModalDetalle').modal('show');

}
function SetDataParte(Parte) {

    $("#txthtsusa").val(Parte.HTSUSA);
    $("#txthtsmx").val(Parte.HTSMX);
    $("#ParteId").val(Parte.ID);

    $("#ddlUnidad").val(Parte.Unidad1).trigger('change');
    $("#ddlUnidadb").val(Parte.Unidad2).trigger('change');
    $("#txtPartNumP").val(Parte.numeroparteprov);
    $("#ddlCategoria").val(Parte.Categoria).trigger('change');
    $("#txtPeso").val(Parte.weightlbs);
    $('#checkHazmat').prop('checked', Parte.HAZMAT);
    $('#txtDescripcion').val(Parte.description);

    conversionPeso();

}
function ImprimeEtiquetas() {

    try {
      /*  if ($('#txthastabulto').val() > TotalPallets) {
            MensajeToast('Atention', 'the final number of labels cannot be greater than the total number of bundles', 'warning');
            return;
        }
        if ($('#txtdesdebulto').val() > parseInt($('#txthastabulto').val())) {
            MensajeToast('Atention', 'the from number of labels cannot be greater than the to number', 'warning');

            return;
        }*/
        if ($('#ddlPallet').val() === '-1') {
            MensajeToast('Atention', 'Select packing', 'warning');
            return;
        }
        var data = {
            StrNoControl: $('#txtEntrada').val(),
            Packing: $('#ddlPallet').val(),
            TipoImpresion: $('#ddlReportes').val(),
            EntradaID: $('#txtEntradaId').val(),
            BodegaID: $('#dllbodega').val(),
            Desde: 0,
            Hasta: 0,
            TotalBultos: $('#txtTotalTarimas').val().replace(',', ''),
        };
        consumirAjax("POST", "../services/Jensa.asmx/GenerarEtiquetasEntrada", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.Success == false) {
            } else {
                $("#frmlabels").attr('src', 'data:application/pdf;base64,' + respuesta.Response);
            }
        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
}
function CargaPalletPacking() {
    $('#ddlPallet').html('');

    var TipoReporte = $('#ddlReportes').val();

    if (TipoReporte === 'Series') {
        $('#divseries').css('display', '');
        $('#divbultos').css('display', 'none');
        $('#ddlPallet').append('<option value="0">All</option>');
        var ListaPacking = GetPcklis();
        if (ListaPacking != null) {
            if (ListaPacking.length > 0) {
                for (var i = 0; i < ListaPacking.length; i++) {
                    $("#ddlPallet").append('<option value="' + ListaPacking[i] + '">' + ListaPacking[i] + '</option> ');

                }
                $("#ddlPallet").select2({ width: '100%' });
            }

        }
    } else if (TipoReporte == 'pallet') {
        $('#txthastabulto').val($('#txtTotalTarimas').val().replace(',', ''));
        $('#divseries').css('display', 'none');
        $('#divbultos').css('display', '');
    }
    else {
        $('#divseries').css('display', 'none');
        $('#divbultos').css('display', 'none');
    }

}
function EnviaNotificacionFinalizacion(registro) {
    try {

        var data = { datos: JSON.stringify(registro) };

        consumirAjax("POST", "../services/Jensa.asmx/NotificarFinalizacion", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            $('#btnNotificacion').css('background-color', 'red');
            $('#btnNotificacion').html('<i class="fas fa-paper-plane"></i> Re-send');
            
        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
    window.location = "../app/Entrada.aspx?token=" + registro.ID;

};
function CargarPackingentry(ControlEntry) {
    var dat = {
        Control: ControlEntry,
        Type: 1
    };
    consumirAjax("POST", "../services/Jensa.asmx/DataByControl", JSON.stringify(dat), (result) => {
        var respuesta = JSON.parse(result);
        if (respuesta.length > 0) {
            $.each(respuesta, function (i, item) {
                if (item.Packlist != "") {
                    var exists = $('#listpcklist li:contains(' + item.Packlist + ')').length;
                    let packing = item.Packlist;
                    if (exists == 0) {
                        $("#listpcklist").append('<li class="list-group-item d-flex justify-content-between align-items-center" id="pckl' + $("#txtPackingList").val() + '">' +
                            '<label>' + packing + '</label>' +
                            '<span class= "badge bg-danger rounded-pill pe-auto" style="cursor:pointer" onclick="RemoverPackList(\'' + $("#txtPackingList").val() + '\') " > X</span >' +
                            '</li> ');
                    } else {

                        MensajeToast('Atention', `Packing: ${packing} is already in use`, 'warning');
                    }
                } else {
                    MensajeToast('Atention', 'Please enter a packing list', 'warning');
                }
            });



        } else {
            // MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
        }
    });
}
function CargarRacks() {
    if ($("#dllseccionbodega").val() != null) {
        ComboSelectAvanceV4("dllrack", "Select a rack", '-1', '../services/Jensa.asmx/CargarCatalogo',
            'Racks', 'Id', 'descripcion', 'SeccionID', $("#dllseccionbodega").val(), '', '', '');
        $("#txtSeccionCombo").val($("#dllseccionbodega").val()).trigger('change');
    }
}
function CargaRacksDetalle() {
    if ($("#txtSeccionCombo").val() != null) {
        ComboSelectAvanceV4("dllrackD", "Select a rack", '-1', '../services/Jensa.asmx/CargarCatalogo',
            'Racks', 'Id', 'descripcion', 'SeccionID', $("#txtSeccionCombo").val(), '', '', '');
    }
}
function CargarSecciones() {
    if ($("#dllbodega").val() != null) {
        ComboSelectAvanceV4("dllseccionbodega", "Select a section", '-1', '../services/Jensa.asmx/CargarCatalogo',
            'SeccionesBodega', 'Id', 'descripcion', 'BodegaId', $("#dllbodega").val(), '', '', '');
        ComboSelectAvanceV4("txtSeccionCombo", "Select a section", '-1', '../services/Jensa.asmx/CargarCatalogo',
            'SeccionesBodega', 'Id', 'descripcion', 'BodegaId', $("#dllbodega").val(), '', '', '');
    }
}
function CrearEntradaObject(Del = 0, Select = 0) {
    var Entrada = {}
    Entrada.Del = Del;
    Entrada.Select = Select;
    Entrada.ID = $("#txtEntradaId").val();
    Entrada.bodegaId = $("#dllbodega").val() == null ? 1 : $("#dllbodega").val();
    Entrada.cliente = $("#dllcliente").val() == null ? 0 : $("#dllcliente").val();
    Entrada.linea = $("#dllcarrier").val() == null ? 0 : $("#dllcarrier").val();
    Entrada.total_tarimas = $("#txtTotalTarimas").val();
    Entrada.USER = datosSesion.ID;
    Entrada.UnidadG = $("#ddlUnidadg").val() == null ? 1 : $("#ddlUnidadg").val();
    Entrada.Status = $("#ddlestatus").val() == null ? 1 : $("#ddlestatus").val();
    Entrada.Total_Tarimas2 = $("#txtTotalTarimas").val();


    Entrada.fecha_llegada = $("#txtFechaEnt").val();
    Entrada.Fecha_Descar = null;
    Entrada.hora_llegada = "";


    Entrada.control = $("#txtEntrada").val();
    Entrada.bl = $("#txtBL").val();
    Entrada.factura = $("#txtFactura").val();
    Entrada.referencia_cliente = $("#txtReferencia").val();
    Entrada.entrada = $("#txtEntrada").val();
    Entrada.caja = $("#txtCaja").val();
    Entrada.sellos = $("#txtSellos").val();
    Entrada.comentarios = $("#txtComentarios").val();
    Entrada.gatepass = $("#txtpass").val();
    Entrada.numero_orden = $("#txtPO").val();
    Entrada.po = $("#txtPO").val();
    Entrada.IniD = null;
    Entrada.FinD = null;

    Entrada.danada = $("#txtdanada").is(':checked');
    Entrada.pl = $("#txtpl").is(':checked');
    Entrada.Directo = $("#txtdirecto").is(':checked');
    Entrada.CAPTURAFINALIZADA = $("#txtfinaliza").is(':checked');
    Entrada.Transbordo = $("#txttransbordo").is(':checked');
    Entrada.Ltl = $("#txtltl").is(':checked');
    Entrada.Detalle = Detalle;
    Entrada.PckList = GetPcklis();
    return Entrada;
}
function NuevaEntrada() {

}
function EliminaEntrada() {

}
function CargarDocumentos() {

}
function CompartirEntrada() {

}
function AgregarDetalle() {

}
function CrearObjetoDetalle(Del=0, Sel=0, Consecutivo=1) {
    var inventariovivo = {}
    inventariovivo.Del = Del;
    inventariovivo.Select = Sel;
    inventariovivo.ID = $("#txtIDReg").val();
    inventariovivo.no_control = $("#txtEntrada").val();
    inventariovivo.bodega = $("#dllbodega").val();
    inventariovivo.serie = $("#txtSerie").val();
    inventariovivo.no_parte = $("#txtPartNum").val();//$("#txtPartNum option:selected").text().split(']')[0].split('[')[1];
    inventariovivo.descripcion = $("#txtDescripcion").val(); //$("#txtPartNum option:selected").text().split(']')[1];
    inventariovivo.numero_referencia = $("#txtGuia").val();
    inventariovivo.cantidad = Del == 1 ? 0 : $("#directCheck").is(':checked') ? 1 : $("#txtCantidad").val();
    inventariovivo.cantidad_disponible = Del == 1 ? 0 : $("#directCheck").is(':checked') ? 1 : $("#txtCantidad").val();
    inventariovivo.unidad = Del==1? 0: $("#ddlUnidad").val();
    inventariovivo.unidadtxt = $("#ddlUnidad option:selected").text();
    inventariovivo.peso = Del == 1 ? 0 : $("#txtPeso").val();
    inventariovivo.seccion = $("#txtSeccionCombo").val() == null ? 1 : $("#txtSeccionCombo").val();
    inventariovivo.rack = $("#dllrackD").val() == null ? 1 : $("#dllrackD").val();
    inventariovivo.no_controlS = '';
    inventariovivo.cantidad_salida = 0;
    inventariovivo.USER = datosSesion.ID;
    inventariovivo.no_pallet = "";
    inventariovivo.no_parte_c = $("#txtPartNumP").val();
    inventariovivo.rma = "";
    inventariovivo.Packlist = $("#txtpacklist").val();
    inventariovivo.Cliente = $("#dllcliente").val() == null ? 0 : $("#dllcliente").val();
    inventariovivo.cantidad_bulto = Del == 1 ? 0 : $("#txtCantidadb").val();
    inventariovivo.unidad_bulto = Del == 1 ? 0 : $("#ddlUnidadb").val();
    inventariovivo.unidad_bultotxt = $("#ddlUnidadb option:selected").text();
    inventariovivo.Damage = $("#checkDamage").is(':checked');
    inventariovivo.HAZMAT = $("#checkHazmat").is(':checked');
    inventariovivo.STATUS = "";
    inventariovivo.EXPIRATIONDATE = $("#txtFechaExpiration").val();
    inventariovivo.cantidad_retencion = 0;
    inventariovivo.codigo_retencion = "";
    inventariovivo.lote_tarima = "";
    inventariovivo.temperature = $("#txtTemperature").val();
    inventariovivo.lote_cliente = "";
    inventariovivo.CANTIDAD_RENTENCION = 0;
    inventariovivo.LOTE = $("#txtLote").val();
    inventariovivo.HAZMAT_CODE = $("#txtHazmatCode").val();
    inventariovivo.ParteID = parseInt($("#ParteId").val());
    inventariovivo.Consecutivo = Consecutivo
    return inventariovivo;
}
function CrearObjetoDetalleBd(item) {
    var inventariovivo = {}
    inventariovivo.Del = 0;
    inventariovivo.Select = 0;
    inventariovivo.ID = item.ID;
    inventariovivo.no_control = item.no_control;
    inventariovivo.bodega = item.bodega;
    inventariovivo.serie = item.serie;
    inventariovivo.no_parte = item.no_parte;
    inventariovivo.descripcion = item.descripcion;
    inventariovivo.numero_referencia = item.numero_referencia;
    inventariovivo.cantidad = item.cantidad;
    inventariovivo.cantidad_disponible = item.cantidad_disponible;
    inventariovivo.unidad = item.unidad;
    inventariovivo.unidadtxt = item.u1txt;
    inventariovivo.peso = item.peso;
    inventariovivo.rack = item.rack;
    inventariovivo.seccion = item.seccion;
    inventariovivo.no_controlS = item.no_controlS;
    inventariovivo.cantidad_salida = item.cantidad_salida;
    inventariovivo.USER = datosSesion.ID;
    inventariovivo.no_pallet = item.no_pallet;
    inventariovivo.no_parte_c = item.no_parte_c;
    inventariovivo.rma = item.rma;
    inventariovivo.Packlist = item.Packlist;;
    inventariovivo.Cliente = item.Cliente;;
    inventariovivo.cantidad_bulto = item.cantidad_bulto;;
    inventariovivo.unidad_bulto = item.unidad_bulto;;
    inventariovivo.unidad_bultotxt = item.u2txt;
    inventariovivo.Damage = item.Damage;;
    inventariovivo.HAZMAT = item.HAZMAT;;
    inventariovivo.STATUS = item.STATUS;
    inventariovivo.EXPIRATIONDATE = DateOnlySqlISO(item.EXPIRATIONDATE);
    inventariovivo.cantidad_retencion = item.CANTIDAD_RENTENCION;
    inventariovivo.codigo_retencion = item.codigo_retencion;
    inventariovivo.lote_tarima = item.lote_tarima;
    inventariovivo.temperature = item.temperature;
    inventariovivo.lote_cliente = item.lote_cliente;
    inventariovivo.CANTIDAD_RENTENCION = item.cantidad_retencion;
    inventariovivo.LOTE = item.LOTE;
    inventariovivo.HAZMAT_CODE = item.HAZMAT_CODE;
    inventariovivo.ParteID = item.ParteId;
    return inventariovivo;
}


function DataEntrada(Select, Del = 0) {
    if (Validacion("Gralentrada")) {
        var objsend = CrearEntradaObject(Del, Select);
        if ($("#txtReferencia").val().trim().length == 0 && Select == 0 && Del == 0 && objsend.ID >0) {
            MensajeToast("Atention", "RB Traffic is required", "warning");
            $("#txtReferencia").focus();
            return;
        }
      
        var data = { datos: JSON.stringify(objsend) };
        consumirAjax("POST", "../services/Jensa.asmx/AMBC_Entrada", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.length > 0) {
                if (Select == 0) {

                    if (respuesta[0].Exito == "1") {
                        CRow = 0
                     /*   var CadenaEncrypt = "EID=" + respuesta[0].Descripcion.split('-')[0];
                        DataEncrypt = AjaxCallSinMSJ('POST', '../services/Jensa.asmx/ConverSh',
                            "{'Cadena':'" + CadenaEncrypt + "','Opcion':'CON' }", false);
                        if (DataEncrypt) {
                            if (DataEncrypt.length > 0) {
                                if (DataEncrypt[0].Exito === "1") {
                                    if (objsend.CAPTURAFINALIZADA) {
                                        EnviaNotificacionFinalizacion(objsend);
                                    } else {
                                        window.location = "../app/Entrada.aspx?token=" + DataEncrypt[0].Descripcion;

                                    }
                                } else {
                                    MensajeToast("Error!", DataEncrypt[0].Descripcion, 'error');
                                }
                            }
                        }*/
                        if (objsend.CAPTURAFINALIZADA) {
                            EnviaNotificacionFinalizacion(objsend);
                        } else {
                            window.location = "../app/Entrada.aspx?token=" + respuesta[0].Descripcion.split('-')[0];

                        }
                    } else {
                        MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
                    }

                } else {
                    SetDataEntrada(respuesta[0])
                }

            }
        });
    }
}
function SetDataEntrada(Entrada) {
    Limpiar("Gralentrada");
    $("#dllbodega").val(Entrada.bodegaId).trigger('change');
    $("#dllcliente").val(Entrada.cliente).trigger('change');
    $("#dllcarrier").val(Entrada.linea).trigger('change');
    $("#txtTotalTarimas").val(Entrada.total_tarimas);
    $("#ddlUnidadg").val(Entrada.UnidadG).trigger('change');
    $("#ddlestatus").val(Entrada.Status).trigger('change');
    $("#txtFechaEnt").val(DateSqlISO(Entrada.fecha_llegada));
    $("#txtEntrada").val(Entrada.control);
    $("#txtBL").val(Entrada.bl);
    $("#txtFactura").val(Entrada.factura);
    $("#txtReferencia").val(Entrada.referencia_cliente);
    $("#txtCaja").val(Entrada.caja);
    $("#txtSellos").val(Entrada.sellos);
    $("#txtComentarios").val(Entrada.comentarios);
    $("#txtpass").val(Entrada.gate_pass);
    $("#txtPO").val(Entrada.po);
    $('#txtdanada').prop('checked', Entrada.danada);
    $('#txtpl').prop('checked', Entrada.pl);
    $('#txtdirecto').prop('checked', Entrada.Directo);
    $('#txtltl').prop('checked', Entrada.LTL);    
    $('#txtfinaliza').prop('checked', Entrada.CAPTURAFINALIZADA);
    $('#txttransbordo').prop('checked', Entrada.Transbordo);
    CargarPackingentry(Entrada.control);
    CargarDetalleentrada(Entrada.control);
}
