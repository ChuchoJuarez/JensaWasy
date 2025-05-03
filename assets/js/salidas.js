$(document).ready(function () {
    $('#pagename').html('Dispatchs');   
    ComboSelectAvanceV4("txtcarrier", "Select a carrier", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Transfer', 'traclave', 'tranombre', '', '', '');
    ComboSelectAvanceV4("txtipo", "Select a type", '-1', '../services/Jensa.asmx/CargarCatalogo', 'Contenedores', 'Clave', 'desc_cont', '', '', '');

    const inputs = document.querySelectorAll('.inputs-condicionales-caja');
    inputs.forEach(input => {
        input.setAttribute('required', 'required');
    });
    const inputsc = document.querySelectorAll('.inputs-condicionales-carga');
    inputsc.forEach(inputsc => {
        inputsc.setAttribute('required', 'required');
    });
    $('#txtconcaja').change(function () {
        // Desmarca el checkbox txtcargada y actualiza su toggle
        $('#txtcargada').prop('checked', false).bootstrapToggle('off');

        if ($(this).prop('checked')) {
            $('#divconcaja').show();
        } else {
            $('#divconcaja').hide();
        }

        const inputs = document.querySelectorAll('.inputs-condicionales-caja');
        inputs.forEach(input => {
            if ($(this).prop('checked')) {
                input.setAttribute('required', 'required');
            } else {
                input.removeAttribute('required');
            }
        });
    });


    $('#txtcargada').change(function () {
        if ($(this).prop('checked')) {
            $('#divcargada').show();
        } else {
            $('#divcargada').hide();
        }  
        const inputs = document.querySelectorAll('.inputs-condicionales-carga');
        inputs.forEach(input => {
            if ($(this).prop('checked')) {
                input.setAttribute('required', 'required');
            } else {
                input.removeAttribute('required');
            }
        });
    })
    $("#txtgatepass").on('keydown', function (e) {
        if (e.which == 13) {
            if ($("#txtgatepass").val().length > 0) {
                BuscarDataPass();
            }
        }
    });
});

function BuscarDataPass() {
    var dat = {
        Control: $("#txtgatepass").val(),
        Type: 11
    };
    consumirAjax("POST", "../services/Jensa.asmx/DataByPASS", JSON.stringify(dat), (result) => {
        var respuesta = JSON.parse(result);
        if (respuesta.length > 0) {
            if (respuesta[0].Salio){
                MensajeToast("ERROR", "This Pass " + $("#txtgatepass").val() + " has already come out", 'error');
                $("#btnCheckin").prop('disabled', true);
                return;
            }
            $("#txtcarrier").val(respuesta[0].Linea).trigger('change');
            $("#txtdriverlic").val(respuesta[0].Licencia_chofer);
            $("#txtdriver").val(respuesta[0].Nombre_Chofer);
            $("#txtdriverph").val(respuesta[0].Telefono_Chofer);
            $("#txt_placas_truck").val(respuesta[0].PlacasTrck);
            $("#txt_num_truck").val(respuesta[0].NumTruck);
            $("#btnCheckin").prop('disabled', false);
        } else {
            MensajeToast("ERROR", "This Pass " + $("#txtgatepass").val() + " does not exist", 'error');
            $("#btnCheckin").prop('disabled', true);
        }
    });
}
function OutPass() {

    if (Validacion("divregistro")) {
        try {
            var data = { datos: JSON.stringify(CrearDespachoObject()) };
            DataResults = AjaxCallSinMSJ('POST', '../services/Jensa.asmx/SaveDespacho',
                JSON.stringify(data), false);
            if (DataResults) {
                tipo = 'error'
                if (DataResults[0].Exito == "1") {
                    tipo = 'success';
                    Limpiar("divregistro");
                    $('#txtconcaja').prop('checked', true);  
                    $('#divconcaja').show();
                    $('#txtcargada').prop('checked', true);  
                    $('#divcargada').show();
                    const inputs = document.querySelectorAll('.inputs-condicionales-caja');
                    inputs.forEach(input => {
                        input.setAttribute('required', 'required');
                    });
                    const inputsc = document.querySelectorAll('.inputs-condicionales-carga');
                    inputsc.forEach(inputsc => {
                        inputsc.setAttribute('required', 'required');
                    });
                    ImprimeCaratula(DataResults[0].Descripcion.split('-')[0]);
                }
                MensajeToast('Atencion/Atention', DataResults[0].Descripcion, tipo);
            }
        } catch (e) {
            MensajeToast('Error', e.message, 'error');
        }


    }
    function ImprimeCaratula(Id) {
        try {

            var data = {
                IdCaratula: Id,
                Type: 2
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

}

function CrearDespachoObject() {
    var Despacho = {}
    Despacho.NumOperacion = $('#txtgatepass').val();
    Despacho.Caja = $('#txtcaja').val();
    Despacho.NumVehiculoTrk = $('#txt_num_truck').val();
    Despacho.Placas_Caja = $('#txt_placas_caja').val();
    Despacho.Placas_truck = $('#txt_placas_truck').val();
    Despacho.Motivo = $("#txtconcaja").is(':checked') ? 4 : 5;
    Despacho.Sello = $('#txtsellos').val();
    Despacho.TipoVehiculo = $("#txtipo").val() == null ? 0 : $("#txtipo").val();
    Despacho.Linea = $('#txtcarrier').val();
    Despacho.Vacia = $("#txtcargada").is(':checked') ? 0:1;  
    Despacho.OC = $("#txtoc").val();  
    Despacho.USer = datosSesion.ID;  
    return Despacho;
}
