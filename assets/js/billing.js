var Seleccionados = [];
$(document).ready(function () {
    $('#pagename').html('Generate Pre-Invoice');
    IniciaFechas();
    $("#filterType").select2();
    ComboSelectAvanceV4("ddlcliente", "Select a customer", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cliente', 'Id', 'nom', 'Activo', '1', '');
});
function IniciaFechas() {
    var d = new Date();

    $('#txtFechaInicial').val(d.getFullYear() + '-' + (d.getMonth() + 1) + '-1');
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
        let cliente = $("#ddlcliente").val() == null ? '' : $("#ddlcliente").val();
        if (cliente == '') {
            MensajeToast("Atention", "Please select a customer", "error");
        } else {
            $("#h4leyenda").css('display', 'none');
            loadBillingOperations();
            Seleccionados = [];
        }

    });
}

function loadBillingOperations() {

    var params = {
        StrFechaInicio: $('#txtFechaInicial').val(),
        StrFechaFinal: $('#txtFechaFinal').val(),
        ClienteID: $('#ddlcliente').val(),
        StrBodega: 1,
        TipoOpcion: 1,
        StrReferencia: "",
        StrTipo:0
    };

    var data = { datos: JSON.stringify(params) };

    consumirAjax("POST", '../services/Jensa.asmx/CargosSinFacturar', JSON.stringify(data), (result) => {
        var data = JSON.parse(result);
        var groups = { ARRIVALS: [], DISPATCHES: [] };

        // Agrupar datos
        data.forEach(item => {
            if (!groups[item.TypeControl]) return;

            // Buscar si ya existe el control en el grupo
            var control = groups[item.TypeControl].find(c => c.Control === item.Control);

            if (!control) {
                control = {
                    Control: item.Control,
                    TypeControl: item.TypeControl,
                    Total: 0,
                    Items: []
                };
                groups[item.TypeControl].push(control);
            }

            control.Items.push(item);
            control.Total += item.Total || 0;
        });

        // Renderizar
        renderOperationGroups(groups);
        setupEventHandlers();
    });
}

function renderOperationGroups(groups) {
    var container = $('#operationGroups');
    container.empty();

    // Renderizar llegadas
    if (groups.ARRIVALS.length > 0) {
        container.append(`
      <div class="operation-type-header arrivals-header">
        <h4><i class="fas fa-ship"></i> Arrivals <b>IN</b> (${groups.ARRIVALS.length})</h4>
      </div>
      <div class="arrivals-group" id="arrivalsGroup"></div>
    `);

        groups.ARRIVALS.forEach(control => {
            renderControlCard(control, '#arrivalsGroup');
        });
    }

    // Renderizar despachos
    if (groups.DISPATCHES.length > 0) {
        container.append(`
      <div class="operation-type-header dispatches-header">
        <h4><i class="fas fa-truck"></i> Dispatches <b>OUT</b> (${groups.DISPATCHES.length})</h4>
      </div>
      <div class="dispatches-group" id="dispatchesGroup"></div>
    `);

        groups.DISPATCHES.forEach(control => {
            renderControlCard(control, '#dispatchesGroup');
        });
    }
}

function renderControlCard(control, containerSelector) {

    var itemsHtml = control.Items.map(item => `
    <div class="operation-item" data-id="${item.ID}">
      <div class="form-check">
        <input class="form-check-input item-checkbox" type="checkbox" 
               data-control="${control.Control}" 
               data-amount="${item.Total || 0}" 
               id="item_${item.ID}">
        <label class="form-check-label" for="item_${item.ID}">
          ${item.Description || 'Sin descripción'}
        </label>
      </div>
      <div class="item-details">
        <span class="text-secondary">Qty: ${item.Moves || 0}</span>
        <span class="text-primary">Unit Value: $${item['Unit Value'] || 0}</span>
        <span class="amount">Total $${item.Total || 0}</span>
      </div>
    </div>
  `).join('');

    var cardHtml = `
    <div class="control-card" data-control="${control.Control}">
      <div class="control-header">
        <div class="form-check">
          <input class="form-check-input control-checkbox" type="checkbox" 
                 data-control="${control.Control}" 
                 data-amount="${control.Total}">
          <label class="form-check-label">
            <strong>Control: ${control.Control}</strong>
          </label>
        </div>
        <div class="control-total">
          <span class="badge bg-success">Total: $${control.Total}</span>
          <button class="btn btn-sm btn-toggle" data-bs-toggle="collapse" 
                  data-bs-target="#items_${control.Control}">
            <i class="fas fa-chevron-down"></i>
          </button>
        </div>
      </div>
      <div class="control-items collapse show" id="items_${control.Control}">
        ${itemsHtml}
      </div>
    </div>
  `;

    $(containerSelector).append(cardHtml);

}

function setupEventHandlers() {
    // Selección/deselección de todos los items de un control
    $('.control-checkbox').change(function () {
        var control = $(this).data('control');
        var isChecked = $(this).is(':checked');

        $(`.item-checkbox[data-control="${control}"]`).prop('checked', isChecked);
        updateSummary();
    });

    // Manejar selección individual de items
    $('.item-checkbox').change(updateSummary);

    // Botón para procesar facturación
    $('#btnProcess').click(function () {
        var selectedItems = [];
        if ($('.item-checkbox:checked').length == 0) {
            MensajeToast("Atention", "Please select at least one charge to billing", "warning");
            return;
        }
        var totalFactura = 0; // Variable para acumular el total
        $('.item-checkbox:checked').each(function () {
            var $checkbox = $(this);
            var $details = $checkbox.closest('.operation-item').find('.item-details');

            // Extraer valores
            var quantity = parseFloat($details.find('span:contains("Qty:")').text().split(':')[1].trim()) || 0;
            var unitValue = parseFloat($details.find('span:contains("Unit Value:")').text().replace(/[^\d.]/g, '')) || 0;

            // Calcular total para este ítem (cantidad × valor unitario)
            var totalItem = quantity * unitValue;


            selectedItems.push({
                StrUsuario: datosSesion.ID,
                Delete: 0,
                ID: $checkbox.attr('id').replace('item_', ''),
                Bodega: 1,
                ClienteID: "",
                Control: $checkbox.data('control'),
                Referencia: "",
                Mpg: "",
                Cantidad: quantity,
                Para: "",
                Responsable: 1,
                Concepto: 0,
                quantity: quantity,
                unitValue: unitValue,
                total: totalItem,
                description: $checkbox.next('.form-check-label').text().trim()
            });
            totalFactura += totalItem;
        });
        var Factura = {};
        Factura.ID = 0;
        Factura.Folio = "";
        Factura.Total = totalFactura;
        Factura.Fecha_Pago="";
        Factura.Pagada = 0;
        Factura.Cancelada = 0;
        Factura.Fecha_Cancela = 0;
        Factura.MotivoCancelada = 0;
        Factura.User_add = datosSesion.ID;
        Factura.Del = 0;
        Factura.Cliente = $("#ddlcliente").val();
        Factura.Select = 0;
        Factura.TipoUser = datosSesion.ID;
        Factura.Detalle = selectedItems;
        var data_Cliente = $('#ddlcliente').select2('data');
        var HtmlBody = generarHtmlConfirmacion(Factura.Detalle, totalFactura, data_Cliente[0].text);
        try {
            Swal.fire({
                title: 'Generate the invoice?',
                html: HtmlBody,
                width: 700,
                allowOutsideClick: false,
                showCloseButton: true,
                showCancelButton: true,
                confirmButtonText: 'Acept',
                focusConfirm: false,
            }).then((result) => {
                if (result.isConfirmed) {
                    var data = { datos: JSON.stringify(Factura) };
                    consumirAjax("POST", "../services/Jensa.asmx/ABM_Factura", JSON.stringify(data), (result) => {
                        if (result.status == 500) {
                            MensajeToast("ERROR", result.responseJSON.Message, 'error');
                            return;
                        }
                        var respuesta = JSON.parse(result);
                        if (respuesta.Success == false) {
                        } else {
                            $("#h4leyenda").css('display', 'none');
                            loadBillingOperations();                            
                            Seleccionados = [];
                            $("#selectedItems").html('0');
                            $("#totalAmount").html('0.0');
                            $("#selectedOperations").html('0');
                            $("#framereporte").attr('src', 'data:application/pdf;base64,' + respuesta.Response);
                            $("#ModalReporteador").modal('show');
                        }

                    });
                }
            });
        } catch (error) {
            console.log({
                MensajeError: error.message,
                Stack: error.stack
            });
        }
    });

    // Actualizar filtros
    $('#searchControl, #filterType').on('input change', function () {
        var searchTerm = $('#searchControl').val().toLowerCase();
        var filterType = $('#filterType').val();

        $('.control-card').each(function () {
            var control = $(this).data('control');
            var type = $(this).closest('.arrivals-group').length ? 'ARRIVALS' : 'DISPATCHES';

            var matchesSearch = control.toLowerCase().includes(searchTerm);
            var matchesType = filterType === 'all' || type === filterType;

            $(this).toggle(matchesSearch && matchesType);
        });
    });
}
function generarHtmlConfirmacion(items, total, Cliente) {
    return `
    <div style="max-width: 800px; text-align: left;">
        <h5 style="color: #2c3e50; border-bottom: 1px solid #eee; padding-bottom: 10px; text-align:center">
       Billing Summary for Cusmtomer: ${Cliente}</h5>
        
        <table style="width: 100%; border-collapse: collapse; margin-bottom: 20px;">
            <thead>
                <tr style="background-color: #90afe8;">
                    <th style="padding: 8px; text-align: left;">Control</th>
                    <th style="padding: 8px; text-align: left;">Descripción</th>
                    <th style="padding: 8px; text-align: right;">Cantidad</th>
                    <th style="padding: 8px; text-align: right;">Valor Unitario</th>
                    <th style="padding: 8px; text-align: right;">Total</th>
                </tr>
            </thead>
            <tbody>
                ${items.map(item => `
                <tr style="border-bottom: 1px solid #eee;">
                    <td style="padding: 8px;">${item.Control}</td>
                    <td style="padding: 8px;">${item.description}</td>
                    <td style="padding: 8px; text-align: right;">${item.quantity}</td>
                    <td style="padding: 8px; text-align: right;">$${item.unitValue.toFixed(2)}</td>
                    <td style="padding: 8px; text-align: right;">$${item.total.toFixed(2)}</td>
                </tr>
                `).join('')}
            </tbody>
            <tfoot>
                <tr>
                    <td colspan="4" style="padding: 8px; text-align: right; font-weight: bold;">Total Factura:</td>
                    <td style="padding: 8px; text-align: right; font-weight: bold; color: #e74c3c;">$${total.toFixed(2)}</td>
                </tr>
            </tfoot>
        </table>
    </div>`;
}
function updateSummary() {
    var selectedItems = $('.item-checkbox:checked').length;
    var selectedControls = $('.control-card').filter(function () {
        return $(this).find('.item-checkbox:checked').length > 0;
    }).length;

    var totalAmount = 0;
    $('.item-checkbox:checked').each(function () {
        totalAmount += parseFloat($(this).data('amount')) || 0;
    });

    $('#selectedItems').text(selectedItems);
    $('#selectedOperations').text(selectedControls);
    $('#totalAmount').text(totalAmount.toFixed(2));
}
function PrintFactura(ID, type) {
    try {
        var data = {
            IdCaratula: ID,
            Type: type
        };

        consumirAjax("POST", "../services/Jensa.asmx/ImprimeGatePass", JSON.stringify(data), (result) => {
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
