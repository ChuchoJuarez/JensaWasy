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
                "<td class='text-center'></td>" +
                "<td class='text-center'>" + Seleccionados[i].Id_inv + "</td>" +
                "<td class='text-center'>" + Seleccionados[i].Entry + "</td>" +
                "<td class='text-center'>" + Seleccionados[i]['Packlist'] + "</td>" +
                "<td class='text-center'>" + Seleccionados[i]['Part no'] + "</td>" +
                "<td class='text-center'>" + Seleccionados[i]['Description'] + "</td>" +
                "<td class='text-center'>" + Seleccionados[i]['Serial'] + "</td>" +
                "<td class='text-center'><input type='number' data-inicial='" + Seleccionados[i]['Quantity Available'] + "' class='form-control text-primary font-weight-bolder' value='" + Seleccionados[i]['Quantity Available'] + "'/></td>" +
                "<td class='text-center'>" + Seleccionados[i]['Unit'] + "</td>" +
                "<td class='text-center'></td>" +
                "</tr>"
            );
        }
        $("#ModalCierrePick").modal('show');
        directOC = false;
    });
    $("#btnGenpcik2").click(function () {
        $('#divchkdrect').css('display', 'none');
        $("#chkDirect").prop('checked', true);
        $("#txtheaderc").html('<input type="checkbox" id="selectAllMercancia" class="form-check-input text-center" style="margin-left: auto; vertical-align: top; ">');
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
           // console.log(seleccionadosOrdenados)
            for (const item of seleccionadosOrdenados) {
                const key = `${item.Entry}_${item['Part no']}`;
                const grupo = grupos[key];

                for (let j = 1; j <= parseInt(item['Arrival Qty']); j++) {
                    const currentCounter = grupo.start + j - 1;
                    const totalGlobal = globalCounter - 1;
                 //   console.log(currentCounter, totalGlobal)
                    let Subdivision = item.Subdivided == 0 ? '' : '-' + item.Subdivided;
                    const entryFormateado =
                        item.Entry+ Subdivision;
                    // Verificamos si existe en resultadosAjax
                    const existeEnAjax = resultadosAjax[item.Entry]?.some(
                        obj => obj.no_pallet === entryFormateado
                    );

                    const fila = $(
                        `<tr id='row${currentCounter}' ${existeEnAjax ? 'style="background-color: #e8f5e9;"' : ''}>
        <td class='text-center'>
            <div class='form-check'>
                ${existeEnAjax ? '' : `<input id='chkc${currentCounter}' type='checkbox' class='form-check-input row-checkbox-mercancia chk-selector' value='${currentCounter}' ${existeEnAjax ? 'disabled checked' : ''}/>`}
            </div>
        </td>
        <td class='text-center'>${item.Id_inv}</td>
        <td class='text-center'>${entryFormateado}</td>
        <td class='text-center'>${item.Packlist}</td>
        <td class='text-center'>${item['Part no']}</td>
        <td class='text-center'>${item.Description}</td>
        <td class='text-center'>${item.Serial}</td>
        <td class='text-center'>${currentCounter}/${totalGlobal}</td>
        <td class='text-center'>${item.Unit}</td>
        <td class='text-center'>
            <div>
                ${existeEnAjax ? '' : `<button id='btnsub${currentCounter}' type='button' class='btn btn-warning btn-divide' disabled><span class='fas fa-plus'></span></button>`}
            </div>
        </td>
    </tr>
    <tr id='detalle${currentCounter}' style='display:none;'>
        <td colspan='10'>
            <div class='row p-2'>
                <input type='hidden' id='Idinv${currentCounter}' value='${item.Id_inv}' />
                <div class='col-md-3'>
                    <label>Qty:</label>
                    <label id='cantidadbultoo${currentCounter}'>${item.Qty_bulto}</label>
                </div>
                <div class='col-md-3'>
                    <label>Cantidad a dividir:</label>
                    <input type='number' id='cantidad${currentCounter}' class='form-control' min='1' value='1' />
                </div>
                <div class='col-md-3'>
                    <label>Unidad: ${item.Ubulto}</label>
                </div>
                <div class='col-md-3'>
                    <button id='btnGuardar${currentCounter}' type='button' class='btn btn-success' onclick='Subvidir(${currentCounter})'>Save/button>
                </div>
            </div>
        </td>
    </tr>`
                    );

                    // Evento para checkbox que controla el botón y el resaltado
                    fila.find(`#chkc${currentCounter}`).on('change', function () {
                        const isChecked = $(this).is(':checked');
                        const btnDivide = $(`#btnsub${currentCounter}`);

                        // Habilitar/deshabilitar botón
                        btnDivide.prop('disabled', !isChecked);

                        // Resaltar fila
                        if (isChecked) {
                            $(`#row${currentCounter}`).css('background-color', '#fff3cd'); // Amarillo claro
                        } else {
                            $(`#row${currentCounter}`).css('background-color', ''); // Quitar color
                        }
                    });

                    // Evento para el botón de división (mostrar/ocultar detalles)
                    fila.find(`#btnsub${currentCounter}`).on('click', function () {
                        const detalle = $(`#detalle${currentCounter}`);
                        const icono = $(this).find('span');

                        if (detalle.is(':visible')) {
                            detalle.hide();
                            icono.removeClass('fa-minus').addClass('fa-plus');
                        } else {
                            detalle.show();
                            icono.removeClass('fa-plus').addClass('fa-minus');
                        }
                    });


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
// Reemplaza el evento actual de selectAllMercancia con esto:
$(document).on('change', '#selectAllMercancia', function () {
    var isChecked = $(this).prop('checked');

    // Seleccionar/deseleccionar todos los checkboxes
    $('.row-checkbox-mercancia').prop('checked', isChecked);

    // Colorear o quitar color de TODAS las filas
    $('.row-checkbox-mercancia').each(function () {
        var checkboxId = $(this).attr('id');
        if (checkboxId) {
            var rowNumber = checkboxId.replace('chkc', '');
            $('#row' + rowNumber).css('background-color', isChecked ? '#fff3cd' : '');
        }
    });

    // Habilitar/deshabilitar todos los botones de división
    $('.btn-divide').prop('disabled', !isChecked);
});


function Subvidir(counter) {
    const cantidadInput = $(`#cantidad${counter}`);
    const cantidadBultoLabel = $(`#cantidadbultoo${counter}`);
    const cantidadIngresada = parseInt(cantidadInput.val());
    const cantidadDisponible = parseInt(cantidadBultoLabel.text());
    const feedbackDiv = $(`#feedback${counter}`);
    const Id_invInput = $(`#Idinv${counter}`);
    const Id_inv = parseInt(Id_invInput.val());
    const checkbox = $(`#chkc${counter}`);
    const btnDivide = $(`#btnsub${counter}`);
    // Resetear estilos
    cantidadInput.removeClass('is-invalid');
    if (feedbackDiv.length) feedbackDiv.remove();

    // Validaciones
    if (isNaN(cantidadIngresada) || cantidadIngresada <= 0) {
        cantidadInput.addClass('is-invalid');
        $(`<div id="feedback${counter}" class="invalid-feedback">Ingrese una cantidad válida mayor que cero</div>`)
            .insertAfter(cantidadInput);
        cantidadInput.focus();
        return false;
    }

    if (cantidadIngresada > cantidadDisponible) {
        cantidadInput.addClass('is-invalid');
        $(`<div id="feedback${counter}" class="invalid-feedback">
            La cantidad (${cantidadIngresada}) supera la disponible (${cantidadDisponible})
           </div>`).insertAfter(cantidadInput);
        cantidadInput.focus();
        return false;
    }

    // Si pasa las validaciones
    // Aquí iría tu lógica para procesar la división
    console.log(`División válida para item ${counter}: ${cantidadIngresada}/${cantidadDisponible}`);


    const Subdivision = {
        Cantidad: cantidadIngresada,
        ID: Id_inv,
        BodegaID: 1,
        User_ADD: datosSesion.ID,

    };
    var data = { datos: JSON.stringify(Subdivision) };
    consumirAjax("POST", "../services/Jensa.asmx/Subdivide", JSON.stringify(data), (result) => {
        if (result.status == 500) {
            MensajeToast("ERROR", result.responseJSON.Message, 'error');
            return;
        }
        const respuesta = JSON.parse(result);
        if (respuesta.length > 0 && respuesta[0].Exito == "0") {
            MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
        } else {
            MensajeToast("SUCCESS", respuesta[0].Descripcion, 'success');
            $(`#detalle${counter}`).hide();
            btnDivide.find('span').removeClass('fa-minus').addClass('fa-plus');
            checkbox.prop('disabled', true).prop('checked', true);

            // 2. Deshabilitar botón de división
            btnDivide.prop('disabled', true);

            // 3. Cambiar color de la fila para indicar que ya fue procesada
            $(`#row${counter}`).css('background-color', '#e8f5e9'); // Verde claro

        }
    });



    // Ejemplo de actualización (si necesitas modificar la cantidad disponible)
    // const nuevaCantidad = cantidadDisponible - cantidadIngresada;
    // cantidadBultoLabel.text(nuevaCantidad);

    // Opcional: cerrar el panel de división


    return true;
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
    $("#btncierra1").prop("disabled", true);
    $("#btnGuardar").prop("disabled", true);
    $("#btncierra2").prop("disabled", true);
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
        Detalle: GetDataMercanciaSimple(),
        Directa: directOC ? directOC : $("#chkDirect").is(':checked')
    };

    if (Salida.Detalle.length == 0) {
        MensajeToast("ERROR", 'Pickin/OC can not be empty, please add a bundle', 'error');
        $("#btncierra1").prop("disabled", false);
        $("#btnGuardar").prop("disabled", false);
        $("#btncierra2").prop("disabled", false);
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
                $("#btncierra1").prop("disabled", false);
                $("#btnGuardar").prop("disabled", false);
                $("#btncierra2").prop("disabled", false);
                directOC = false;

                MensajeToast("Success", respuesta[0].Descripcion, 'success');
            } else {
                MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
            }

        }
    });
}

/**
 * Selecciona/Deselecciona todos los ítems (para OC directa)
 */
function toggleSelectAll() {
    const $selectAll = $('#selectAllMain');
    const isChecked = $selectAll.is(':checked');

    $('.chk-selector').prop('checked', isChecked)
        .closest('tr').toggleClass('selected-row', isChecked);
}

/**
 * Valida las cantidades antes de enviar (para pick estándar)
 */
function validateQuantities() {
    let isValid = true;

    $('.quantity-input').each(function () {
        const $input = $(this);
        const value = parseFloat($input.val()) || 0;
        const max = parseFloat($input.data('inicial')) || 0;

        if (value > max) {
            $input.addClass('is-invalid');
            isValid = false;
        } else {
            $input.removeClass('is-invalid');
        }
    });

    return isValid;
}

/**
 * Maneja el evento de generación
 */
function handleGenerate() {
    if (directOC) {
        // Validar que al menos un item esté seleccionado
        if ($('.chk-selector:checked').length === 0) {
            MensajeToast("Advertencia", "Selecciona al menos un ítem", 'warning');
            return;
        }
    } else {
        // Validar cantidades
        if (!validateQuantities()) {
            MensajeToast("Error", "Revisa las cantidades ingresadas", 'error');
            return;
        }
    }

    const mercanciaData = GetDataMercanciaSimple();
    if (mercanciaData) {
        // Proceder con el envío de los datos
        console.log("Datos a enviar:", mercanciaData);
        // ... tu lógica para enviar los datos ...
    }
}

function GetDataMercancia() {
    var ArrayMercancia = [];
    var error = false;
    var rowIndex = 0;

    try {
        var configTblMerchandise = [{
            targets: [0], // Columna de selección
            orderable: false,
            className: 'select-checkbox'
        }, {
            targets: [1,2,3,4,5,6,7,8,9], // ID_INV
            visible: true
        }
        ];

        var table = $('#tblMerchandise').DataTable({
            columns: [
                { data: null, defaultContent: '' }, // Columna de checkbox
                { data: 'Id_inv' },
                { data: 'Entry' },
                { data: 'Packlist' },
                { data: 'Part no' },
                { data: 'Description' },
                { data: 'Serial' },
                { data: 'Qty Avalaible' },
                { data: 'Unit' },
                { data: 'Subdivide' },
            ],
            columnDefs: configTblMerchandise,
            // ... otras opciones
        });
        if (!table) {
            console.error("DataTable no está inicializada");
            return false;
        }

        table.rows().every(function (rowIdx) {
            try {
                var rowData = this.data();
                var rowNode = this.node();

                if (!rowData || !rowNode) {
                    console.warn("Fila sin datos válidos", rowIdx);
                    return true; // Continuar con siguiente fila
                }

                // Cuando directOC es true
                if (directOC) {
                    var checkbox = $(rowNode).find('input[type="checkbox"]');
                    if (!checkbox.length || !checkbox.is(':checked')) {
                        return true;
                    }

                    // Validar estructura de datos esperada
                    if (typeof rowData !== 'object') {
                        console.error("Estructura de datos inesperada", rowData);
                        return true;
                    }

                    // Usar nombres de propiedades en lugar de índices
                    ArrayMercancia.push({
                        ID: 0,
                        ID_INV: rowData.Id_inv || '',
                        UserAdd: datosSesion.ID,
                        Bodega: 1,
                        no_controle: rowData.Entry || '',
                        Packlist: rowData.Packlist || '',
                        no_parte: rowData['Part no'] || '',
                        descripcion: rowData.Description || '',
                        Serie: rowData.Serial || '',
                        Cantidad_Salida: 1,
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
                        ConsecutivoOC: parseInt(checkbox.val()) || 0
                    });
                }
                // Cuando directOC es false
                else {
                    var input = $(rowNode).find('td:eq(7) input');
                    var cantidadSalida = input.length ? parseFloat(input.val()) || 0 : 0;
                    var maxDisponible = input.length ? parseFloat(input.attr('data-inicial')) || 0 : 0;

                    if (cantidadSalida > maxDisponible) {
                        MensajeToast("ERROR", `The output quantity cannot exceed ${maxDisponible} the available quantity.`, 'error');
                        input.focus().css('border', '2px solid red');
                        error = true;
                        return false;
                    }

                    ArrayMercancia.push({
                        ID: 0,
                        ID_INV: rowData.Id_inv || '',
                        UserAdd: datosSesion.ID,
                        Bodega: 1,
                        no_controle: rowData.Id_inv || '',
                        Packlist: rowData.Packlist || '',
                        no_parte: rowData['Part no'] || '',
                        descripcion: rowData.Description || '',
                        Serie: rowData.Serial || '',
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
                        ConsecutivoOC: (++rowIndex)
                    });
                }
                return true;
            } catch (e) {
                console.error("Error procesando fila", rowIdx, e);
                return true;
            }
        });
    } catch (e) {
        console.error("Error general en GetDataMercancia", e);
        return false;
    }

    return error ? false : ArrayMercancia;
}

/**
 * Obtiene los datos de mercancía seleccionada sin usar DataTables
 * @returns {Array|boolean} Array de objetos con los datos seleccionados o false si hay error
 */
function GetDataMercanciaSimple() {
    const selectedData = [];
    let hasError = false;
    let rowIndex = 0;

    // Recorrer todas las filas de la tabla
    $('#tblMerchandise tbody tr').each(function () {
        const $row = $(this);
        const rowId = $row.attr('id') ? $row.attr('id').replace('row', '') : '';

        // Para el caso de OC directa (con checkboxes)
        if (directOC) {
            const $checkbox = $row.find('.chk-selector');

            // Solo procesar ítems seleccionados
            if (!$checkbox.length || !$checkbox.is(':checked')) {
                return true; // Continuar con siguiente fila
            }

            // Obtener datos de la fila
            const rowData = {
                Id_inv: $row.find('td:eq(1)').text().trim(),
                Entry: $row.find('td:eq(2)').text().trim(),
                Packlist: $row.find('td:eq(3)').text().trim(),
                'Part no': $row.find('td:eq(4)').text().trim(),
                Description: $row.find('td:eq(5)').text().trim(),
                Serial: $row.find('td:eq(6)').text().trim()
            };

            // Validar datos mínimos
            if (!rowData.Id_inv || !rowData.Entry) {
                console.warn('Fila con datos incompletos', rowId, rowData);
                return true;
            }

            selectedData.push({
                ID: 0,
                ID_INV: rowData.Id_inv,
                UserAdd: datosSesion.ID,
                Bodega: 1,
                no_controle: rowData.Entry,
                Packlist: rowData.Packlist,
                no_parte: rowData['Part no'],
                descripcion: rowData.Description,
                Serie: rowData.Serial,
                Cantidad_Salida: 1,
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
                DirectaOC: true,
                ConsecutivoOC: parseInt($checkbox.val()) || 0
            });
        }
        // Para el caso estándar (con inputs de cantidad)
        else {
            const $input = $row.find('.quantity-input');
            const cantidadSalida = $input.length ? parseFloat($input.val()) || 0 : 0;
            const maxDisponible = $input.length ? parseFloat($input.data('inicial')) || 0 : 0;

            // Validar cantidad
            if (cantidadSalida > maxDisponible) {
                MensajeToast("ERROR", `La cantidad (${cantidadSalida}) no puede exceder ${maxDisponible}`, 'error');
                $input.focus().addClass('is-invalid');
                hasError = true;
                return false; // Detener el each
            }

            // Obtener datos de la fila
            const rowData = {
                Id_inv: $row.find('td:eq(1)').text().trim(),
                Packlist: $row.find('td:eq(3)').text().trim(),
                'Part no': $row.find('td:eq(4)').text().trim(),
                Description: $row.find('td:eq(5)').text().trim(),
                Serial: $row.find('td:eq(6)').text().trim()
            };

            selectedData.push({
                ID: 0,
                ID_INV: rowData.Id_inv,
                UserAdd: datosSesion.ID,
                Bodega: 1,
                no_controle: rowData.Id_inv,
                Packlist: rowData.Packlist,
                no_parte: rowData['Part no'],
                descripcion: rowData.Description,
                Serie: rowData.Serial,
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
                DirectaOC: false,
                ConsecutivoOC: ++rowIndex
            });
        }
    });

    return hasError ? false : selectedData;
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
            className: ' text-center',
            targets: 0,
            title:' <input type="checkbox" id="selectAll" class="form-check-input text-center" style=" transform: scale(1.5); margin-left: auto; vertical-align: top; " />'
        },
        {
            "targets": [17,18,19,20,21,22],
            "visible": false,
        },

        {
            "targets": [14],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (data == 'Si') {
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
                if (data == 'Si') {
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
        '../services/Jensa.asmx/InventarioPickin', ConfigTblColumns, true, false, false, 'encabezadomonen', 'multi');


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