var Seleccionados = [];
var directOC = false;
$(document).ready(function () {
    $('#pagename').html('Pick list/load plan Generator');
    ComboSelectAvanceV4("ddlclientes", "Select a customer", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cliente', 'Id', 'nom', 'Activo', '1', '');
    ComboSelectAvanceV4("txtCarrier", "Select a carrier", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Transfer', 'traclave', 'tranombre', '', '', '');
    ComboSelectAvanceV4("txtConsigna", "Select a conssinge", '-1',
        '../services/Jensa.asmx/CargarCatalogo', 'ConsignatariosBodega',
        'Id', 'Nombre', '', '', '');
    IniciaFechas();
    //CargarListado();

});
function IniciaFechas() {
    $("#btnBuscar").click(function () {
        let cliente = $("#ddlclientes").val() == null ? '' : $("#ddlclientes").val();
        if (cliente == '') {
            MensajeToast("Atention", "Please select a customer", "error");
        } else {
            CargarListado();
            Seleccionados = [];
        }

    });
    $("#btnGenpcik").click(function () {
        $('#divchkdrect').css('display', '');
        $("#chkDirect").prop('checked', false);
        $("#txtheaderc").html('');
        $("#subdivision").html('');
        
        if (datatableVariable == undefined) {
            MensajeToast("Atention", "Please load a inventory", "error");
            return;
        }
        if (Seleccionados.length == 0) {
            MensajeToast("Atention", "Please select at least one row", "error");
            return;
        }
        LimpiarModal();
        for (var i = 0; i < Seleccionados.length; i++) {
            $("#tbodymercancia").append(
                "<tr>" +
                "<td></td>" +
                "<td>" + Seleccionados[i].Id_inv + "</td>" +
                "<td>" + Seleccionados[i].Entry + "</td>" +
                "<td>" + Seleccionados[i]['Packlist'] + "</td>" +
                "<td>" + Seleccionados[i]['Part no'] + "</td>" +
                "<td>" + Seleccionados[i]['Description'] + "</td>" +
                "<td>" + Seleccionados[i]['Serial'] + "</td>" +
                "<td><input type='number' data-inicial='" + Seleccionados[i]['Quantity Available'] + "' class='form-control text-primary font-weight-bolder' value='" + Seleccionados[i]['Quantity Available'] + "'/></td>" +
                "<td>" + Seleccionados[i]['Unit'] + "</td>" +
                "<td></td>" +
                "</tr>"
            );
        }
        $("#ModalCierrePick").modal('show');
        directOC = false;
    });
    $("#btnGenpcik2").click(function () {
        $('#divchkdrect').css('display', 'none');
        $("#chkDirect").prop('checked', true);
        $("#txtheaderc").html('Select');
        $("#subdivision").html('Subdivide');
        if (datatableVariable == undefined) {
            MensajeToast("Atention", "Please load a inventory", "error");
            return;
        }
        if (Seleccionados.length == 0) {
            MensajeToast("Atention", "Please select at least one row", "error");
            return;
        }

        LimpiarModal();

        // 1. Identificar Entries únicos para evitar AJAX duplicados
        const entriesUnicos = [...new Set(Seleccionados.map(item => item.Entry))];
        const resultadosAjax = {}; // Almacenará { Entry: resultado }

        // 2. Función para procesar un Entry y guardar su resultado
        const procesarEntry = (entry) => {
            return new Promise((resolve) => {
                const data = { EntryNO: entry };
                consumirAjax("POST", "../services/Jensa.asmx/PalletsUsadasDirectas", JSON.stringify(data), (result) => {
                    if (result.status == 500) {
                        MensajeToast("ERROR", result.responseJSON.Message, 'error');
                        resolve(false);
                        return;
                    }
                    const respuesta = JSON.parse(result);
                    if (respuesta.length > 0 && respuesta[0].Exito == "0") {
                        MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
                        resolve(false);
                    } else {
                        resultadosAjax[entry] = respuesta; // Guardamos el resultado
                        resolve(true);
                    }
                });
            });
        };

        // 3. Procesar todos los Entries únicos antes de generar las filas
        (async () => {
            for (const entry of entriesUnicos) {
                const exito = await procesarEntry(entry);
                if (!exito) return; // Si falla, detenemos todo
            }

            // 4. Ordenar y generar las filas (similar a antes)
            const seleccionadosOrdenados = [...Seleccionados].sort((a, b) => a['Part no'].localeCompare(b['Part no']));
            const grupos = {};
            let globalCounter = 1;

            seleccionadosOrdenados.forEach(item => {
                const key = `${item.Entry}_${item['Part no']}`;
                if (!grupos[key]) {
                    grupos[key] = {
                        entry: item.Entry,
                        partNo: item['Part no'],
                        arrivalQty: parseInt(item['Arrival Qty']),
                        start: globalCounter,
                        end: globalCounter + parseInt(item['Arrival Qty']) - 1
                    };
                    globalCounter += parseInt(item['Arrival Qty']);
                }
            });

            // 5. Generar las filas (sin AJAX redundante)
            for (const item of seleccionadosOrdenados) {
                const key = `${item.Entry}_${item['Part no']}`;
                const grupo = grupos[key];

                for (let j = 1; j <= parseInt(item['Arrival Qty']); j++) {
                    const currentCounter = grupo.start + j - 1;
                    const totalGlobal = globalCounter - 1;

                    const entryFormateado =
                        item.Entry +
                        addZero(currentCounter) +
                        addZero(totalGlobal);
                    console.log(entryFormateado, resultadosAjax);
                    // Verificamos si existe en resultadosAjax
                    const existeEnAjax = resultadosAjax[item.Entry]?.some(
                        obj => obj.no_pallet === entryFormateado
                    );

                    const fila = $(
                        `<tr ${existeEnAjax ? 'style="background-color: #e8f5e9;"' : ''}>
                <td>
                    <div class='form-check'>
                        ${existeEnAjax ? '' : `<input id='chkc${currentCounter}' type='checkbox' class='form-check-input' value='${currentCounter}'/>`}
                    </div>
                </td>
                <td>${entryFormateado}</td>
                <td>${item.Entry}</td>
                <td>${item.Packlist}</td>
                <td>${item['Part no']}</td>
                <td>${item.Description}</td>
                <td>${item.Serial}</td>
                <td>${currentCounter}/${totalGlobal}</td>
                <td>${item.Unit}</td>
                <td>
                    <div>
                        ${existeEnAjax ? '' : `<button id='btnsub${currentCounter}' type='button' class='btn btn-warning'><span class='fas fa-'></span></button>`}
                    </div>
                </td>
            </tr>`
                    );

                    // 3. Opcional: Añadir clase CSS si existe en AJAX
                    if (existeEnAjax) {
                        fila.addClass("fila-verde");
                    }

                    $("#tbodymercancia").append(fila);
                }
            }

            $("#ModalCierrePick").modal('show');
            directOC = true;
        })();
    });

}
function LimpiarModal() {
    $("#tbodymercancia").html("");
    $("#txtConsigna").val(-1).trigger('change');
    $("#txtCarrier").val(-1).trigger('change');
    $("#txtReferenciaS").val('');
    $("#txtPO").val('');
    $("#txtOrderNumber").val('');
    $("#txtTrailer").val('');
    $("#txtPlates").val('');
    $("#txtDriver").val('');
    $("#txtSeals").val('');
    $("#selecttype").val(1).trigger('change');
    $("#txtSpecialInstructions").val('');
    $('#chkNoti').prop('checked', false);
    $('#chkDirect').prop('checked', false);

}
function GenerarPick() {
    let consigna = $("#txtConsigna").val() == null ? "-1" : $("#txtConsigna").val();
    let carrier = $("#txtCarrier").val() == null ? "-1" : $("#txtCarrier").val();
    if (consigna == '-1') {
        MensajeToast("Atention", "Please select a consignee", "error");
        return;
    }
    if (carrier == '-1') {
        MensajeToast("Atention", "Please select a carrier", "error");
        return;
    }

    let Salida = {
        ID: 0,
        no_control: '',
        bodega: 1,
        cliente: $("#ddlclientes").val() == null ? '' : $("#ddlclientes").val(),
        linea: carrier,
        caja: $("#txtTrailer").val(),
        placas: $("#txtPlates").val(),
        sellos: $("#txtSeals").val(),
        USER_ADD: datosSesion.ID,
        trackingBOL: '',
        gps: '',
        especial_instructions: $("#txtSpecialInstructions").val(),
        shipto: $("#txtConsigna option:selected").text(),
        packing: '',
        Consignatario: consigna,
        TipoF: $("#selecttype").val(),
        Directo: 0,
        Cantidad_Salida_Tarimas: 0,
        Notificado: $("#chkNoti").is(':checked'),
        PO: $("#txtPO").val(),
        ORDERNUMBER: $("#txtOrderNumber").val(),
        DRIVER: $("#txtDriver").val(),
        CAPTURA_FINALIZADA: 0,
        REFERENCIAS: $("#txtReferenciaS").val(),
        Detalle: GetDataMercancia(),
        Directa: directOC ? directOC : $("#chkDirect").is(':checked')
    };

    if (Salida.Detalle.length==0) {
        MensajeToast("ERROR", 'Pickin/OC can not be empty, please add a bundle', 'error');
        return;
    }
    var data = { datos: JSON.stringify(Salida) };

    consumirAjax("POST", "../services/Jensa.asmx/SaveSalida", JSON.stringify(data), (result) => {
        var respuesta = JSON.parse(result);
        if (respuesta.length > 0) {
            if (respuesta[0].Exito == "1") {
                CargarListado();
                Seleccionados = [];
                $("#ModalCierrePick").modal('hide');
                directOC = false;
                MensajeToast("Success", respuesta[0].Descripcion, 'success');
            } else {
                MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
            }

        }
    });
}


function GetDataMercancia() {
    var ArrayMercancia = [];
    var table = $('#tblMerchandise').DataTable();
    var error = false;
    var rowIndex = 0; // Contador para ConsecutivoOC cuando directOC es false

    table.rows().every(function (rowIdx) {
        var data = this.data();
        var rowNode = this.node();

        // Cuando directOC es true, verificar el checkbox
        if (directOC) {
            var checkbox = $(rowNode).find('input[type="checkbox"]');
            // Si el checkbox no está marcado, saltar esta fila
            if (!checkbox.is(':checked')) {
                return true; // Continuar con la siguiente fila
            }

            var checkboxValue = parseInt(checkbox.val()) || 0;
            var cantidadSalida = 1;
            var maxDisponible = 1;

            ArrayMercancia.push({
                ID: 0,
                ID_INV: data[1],
                UserAdd: datosSesion.ID,
                Bodega: 1,
                no_controle: data[2],
                Packlist: data[3],
                no_parte: data[4],
                descripcion: data[5],
                Serie: data[6],
                Cantidad_Salida: cantidadSalida,
                unidad: 0,
                Peso: 0,
                Seccion: 1,
                numero_referencia: "",
                cantidad_bulto: 0,
                unidad_bulto: 0,
                LOTE_TARIMA: 0,
                LOTE_CLIENTE: 0,
                LOTE: 0,
                TARIMA: 0,
                PACKLIST: "",
                DirectaOC: directOC,
                ConsecutivoOC: checkboxValue // Usar el valor del checkbox
            });

            return true; // Continuar con la siguiente fila
        }
        else {
            // Código original para cuando directOC es false
            var cantidadSalida = 1;
            var maxDisponible = 1;
            var input = $(rowNode).find('td:eq(7) input');

            if (input.length) {
                cantidadSalida = parseFloat(input.val()) || 0;
                maxDisponible = parseFloat(input.attr('data-inicial')) || 0;
            }

            // Validación
            if (cantidadSalida > maxDisponible) {
                MensajeToast("ERROR", `The output quantity cannot exceed ${maxDisponible} the available quantity.`, 'error');
                input.focus().css('border', '2px solid red');
                error = true;
                return false; // Detiene la ejecución
            }

            ArrayMercancia.push({
                ID: 0,
                ID_INV: data[0],
                UserAdd: datosSesion.ID,
                Bodega: 1,
                no_controle: data[0],
                Packlist: data[1],
                no_parte: data[2],
                descripcion: data[3],
                Serie: data[4],
                Cantidad_Salida: cantidadSalida,
                unidad: 0,
                Peso: 0,
                Seccion: 1,
                numero_referencia: "",
                cantidad_bulto: 0,
                unidad_bulto: 0,
                LOTE_TARIMA: 0,
                LOTE_CLIENTE: 0,
                LOTE: 0,
                TARIMA: 0,
                PACKLIST: "",
                DirectaOC: directOC,
                ConsecutivoOC: (++rowIndex) // Incrementar el contador
            });

            return true; // Continuar con la siguiente fila
        }
    });

    if (error) {
        ArrayMercancia = []; // Limpia el array si hay error
        return false;
    }

    return ArrayMercancia;
}


function cargardatoscliente() {
    /* ComboSelectAvanceV4("txtConsigna", "Select a conssinge", '-1',
         '../services/Jensa.asmx/CargarCatalogo', 'ConsignatariosBodega',
         'Id', 'Nombre', 'cliente_id', $("#ddlclientes").val(), '');
         */
}
function CargarListado() {
    ConfigTblColumns = [
        {
            orderable: false,
            className: 'select-checkbox',
            targets: 0
        },
        {
            "targets": [17],
            "visible": false,
        },

        {
            "targets": [14],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (data) {
                    return "<span class='fas fa-biohazard text-warning'></span>";

                } else {
                    return '';
                }
            }
        },
        {
            "targets": [13],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (data) {
                    return "<span class='fas fa-exclamation-triangle text-danger'></span>";

                } else {
                    return '';
                }
            }
        },
        {
            "targets": [3, 2, 12, 13],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                return "<span class='font-weight-bolder'>" + data + "</span>";
            }
        },
        {
            "targets": [10],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                return "<span class='font-weight-bolder text-success'>" + data + "</span>";
            }
        },
    ];


    var data = {
        Cliente: $("#ddlclientes").val() == null ? '' : $("#ddlclientes").val(),
        Bodega: 1,
        Type: 1
    };
    CargarTablaGenericaV4Fx(JSON.stringify(data), 'tblmonen',
        '../services/Jensa.asmx/InventarioPickin', ConfigTblColumns, true, true, false, 'encabezadomonen', 'multi');


}
function SetData(Row) {
    Seleccionados.push(Row);
}
function DelData(Row) {
    const findIndex = Seleccionados.findIndex(a =>
        a.Entry === Row.Entry &&
        a['Part no'] === Row['Part no'] &&
        a['Quantity Available'] === Row['Quantity Available']
    )
    findIndex !== -1 && Seleccionados.splice(findIndex, 1)
}