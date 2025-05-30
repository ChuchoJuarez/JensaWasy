var Seleccionados = [];
$(document).ready(function () {
    $('#pagename').html('Generate Invoice');
    IniciaFechas();
    $("#filterType").select2();
    ComboSelectAvanceV4("ddlcliente", "Select a customer", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cliente', 'Id', 'nom', 'Activo', '1', '');
});
function IniciaFechas() {
    var d = new Date();

    $('#txtFechaInicial').val(d.getFullYear() + '-' + (d.getMonth() + 1) + '-1' );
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
        StrReferencia: ""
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
        <h4><i class="fas fa-ship"></i> Arrivals (${groups.ARRIVALS.length})</h4>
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
        <h4><i class="fas fa-truck"></i> Dispatches (${groups.DISPATCHES.length})</h4>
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
      <div class="form-check item-check-container">
        <input class="form-check-input item-checkbox" type="checkbox" 
               data-control="${control.Control}" 
               data-amount="${item.Total || 0}" 
               id="item_${item.ID}">
        <label class="form-check-label" for="item_${item.ID}">
          ${item.Description || 'Sin descripción'}
        </label>
      </div>
      <div class="item-details">
        <div class="movement-detail">
          <span class="detail-label">Movimientos:</span>
          <span class="detail-value">${item.Moves || 0}</span>
        </div>
        <div class="value-detail">
          <span class="detail-label">Valor Unitario:</span>
          <span class="detail-value">$${(item['Unit Value'] || 0).toFixed(2)}</span>
        </div>
        <div class="amount-detail">
          <span class="detail-label">Total:</span>
          <span class="detail-value">$${(item.Total || 0).toFixed(2)}</span>
        </div>
      </div>
    </div>
  `).join('');

    // Resto del código permanece igual...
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
        $('.item-checkbox:checked').each(function () {
            selectedItems.push({
                id: $(this).attr('id').replace('item_', ''),
                control: $(this).data('control'),
                amount: $(this).data('amount')
            });
        });

        // Aquí iría tu lógica para procesar la facturación
        console.log('Items seleccionados:', selectedItems);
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
