$(document).ready(function () {
    $("#pagename").html("Monitor Tickets");
    IniciaFechas();
    CargarListado();
    setInterval(function () { CargarListado(); }, 300000);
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
    var dat = JSON.stringify({
        Finicio: $('#txtFechaInicial').val(),
        Ffin: $('#txtFechaFinal').val(),
    });
    CargarTablaPendientesGlosa(dat, 'tblinfo',
        '../services/WsRk.asmx/MonitorTickets',
        [{
            "targets": [0],
            "visible": false,
        },
            {
                "targets": [8,9,10,11],
                'className': 'text-center',
            },
        ],
        true,
        false);

}
function ImprimirTicket(Id) {
        try {
            var data = { TicketID: Id };

            consumirAjax("POST", "../services/WsRk.asmx/ImprimeTicket", JSON.stringify(data), (result) => {
                var respuesta = JSON.parse(result);
                if (respuesta.Success == false) {
                    ToastBos5('Error', respuesta.ErrorMessage, 'error');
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
function XmlTicket(Id) {
    try {
        var data = { TicketID: Id };

        consumirAjax("POST", "../services/WsRk.asmx/GenerarXML", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.Success == false) {
                ToastBos5('Error', respuesta.ErrorMessage, 'error');
            } else {
                var d = new Date,
                    dformat = [d.getMonth() + 1,
                    d.getDate(),
                    d.getFullYear()].join('') + '' +
                        [d.getHours(),
                        d.getMinutes(),
                        d.getSeconds()].join('');
                var element = document.createElement('a');
                element.setAttribute('href', 'data:text/plain;charset=utf-8,' + encodeURIComponent(respuesta.Response));
                element.setAttribute('download', Id + '_' + dformat+'.xml');
                element.style.display = 'none';
                document.body.appendChild(element);
                element.click();
                document.body.removeChild(element);
            }
        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }

}
function EditarTicket(Id) {

}
function PagarTicket(Id) {

}