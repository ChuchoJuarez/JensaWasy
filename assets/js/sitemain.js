
$(document).ready(function () {
   
    var JensaCookie = getCookie("JensaCookie");

    if (JensaCookie == null) {
        window.location.href = "../default.aspx";
    }
    else {
        var ArraySesion = JensaCookie.split('&');
        var output = {};
        for (var is = 0; is < ArraySesion.length; is++) {
            output[ArraySesion[is].split('=')[0].replace('"', '').replace('"', '')] = ArraySesion[is].split('=')[1];
        }
        localStoragefn(output);
    }
    const Sesion = localStorage.getItem('session');

    if (Sesion) {
        datosSesion = JSON.parse(localStorage.session);
        ConfiguracionDePerfil(datosSesion);
        buscaCia();
        ahusuario = datosSesion.Nombre;
        $('#lbluser').html(ahusuario /*+ " | "*/);
        $('#lbluser2').html(ahusuario /*+ " | "*/);
        $('#userspan').html(ahusuario /*+ " | "*/);        
        $('[data-bs-toggle="tooltip"]').tooltip({ trigger: 'hover' });
        $("#panelReporteador").load('Visor2.html');
        //IniciarIdiomaint();

    } else {
        console.log("No sesion iniciada");
    }
    $('#sidebarCollapse').on('click', function () {
        $('#sidebar').toggleClass('active');
    });
    GetTipoCambioAPI();
    QueFechaEs();
    const myModalEl = document.getElementById('ModalCharge')
    myModalEl.addEventListener('show.bs.modal', event => {
        totalSpnCargos = 0;
        ComboSelect2BasicolocalCargos("txtresp", "Select", "-1");
        ComboSelectAvanceV4("txtcharge", "Select a Charge", '-1', '../services/Jensa.asmx/CargarCatalogo', 'cto_gastos', 'Id', 'Descrpcion', '', '', '');
        CargarCargosReferencia();
    })

});
function ConfiguracionDePerfil(Sesion) {
    //console.log(Sesion);

    // Obtener todos los elementos del menú
    const menuHeadings = document.querySelectorAll('.sb-sidenav-menu-heading');
    const navLinks = document.querySelectorAll('.nav-link');

    // Si el tipo es menor que 4, mostrar todo y salir
    if (parseInt(Sesion.Tipo) < 4) {
        return; // Mostrar todo (ya está visible por defecto)
    }

    // Ocultar todo primero
    menuHeadings.forEach(heading => heading.style.display = 'none');
    navLinks.forEach(link => link.style.display = 'none');

    // Mostrar RB Entry Report siempre (de la sección Core)


    // Mostrar secciones según el área
    const area = parseInt(Sesion.Area);

    // Área 5: YARD y RB Entry Report (ya mostrado)
    if (area === 5) {

        document.querySelector('.nav-link[href="../app/home.aspx"]').style.display = '';
        // Mostrar encabezado YARD
        document.querySelectorAll('.sb-sidenav-menu-heading')[1].style.display = '';

        // Mostrar links de YARD
        document.querySelector('.nav-link[href="../app/Llegadas.aspx"]').style.display = '';
        document.querySelector('.nav-link[href="../app/salidas.aspx"]').style.display = '';
    }
    // Área 6: WMS y YARD
    else if (area === 6) {
        // Mostrar encabezados YARD y WMS
        document.querySelectorAll('.sb-sidenav-menu-heading')[1].style.display = '';
        document.querySelectorAll('.sb-sidenav-menu-heading')[2].style.display = '';

        // Mostrar links de YARD
        document.querySelector('.nav-link[href="../app/Llegadas.aspx"]').style.display = '';
        document.querySelector('.nav-link[href="../app/salidas.aspx"]').style.display = '';

        // Mostrar links de WMS
        document.querySelector('.nav-link[href="../app/Entrada.aspx"]').style.display = '';
        document.querySelector('.nav-link[href="../app/Entradas.aspx"]').style.display = '';
        document.querySelector('.nav-link[href="../app/Packing.aspx"]').style.display = '';
        document.querySelector('.nav-link[href="../app/Packings.aspx"]').style.display = '';
        document.querySelector('.nav-link[href="../app/Ocs.aspx"]').style.display = '';
        document.querySelector('.nav-link[href="../app/Inventario.aspx"]').style.display = '';
    }
    // Área 7: Solo WMS
    else if (area === 7) {
        // Mostrar encabezado WMS
        document.querySelectorAll('.sb-sidenav-menu-heading')[2].style.display = '';

        // Mostrar links de WMS
        document.querySelector('.nav-link[href="../app/Entrada.aspx"]').style.display = '';
        document.querySelector('.nav-link[href="../app/Entradas.aspx"]').style.display = '';
        document.querySelector('.nav-link[href="../app/Packing.aspx"]').style.display = '';
        document.querySelector('.nav-link[href="../app/Packings.aspx"]').style.display = '';
        document.querySelector('.nav-link[href="../app/Ocs.aspx"]').style.display = '';
        document.querySelector('.nav-link[href="../app/Inventario.aspx"]').style.display = '';
    }

    // Para cualquier área, si el tipo no es <4, ocultar Configs
    document.querySelectorAll('.sb-sidenav-menu-heading')[3].style.display = 'none';
    document.querySelector('.nav-link[href="../app/ConfigCliente.aspx"]').style.display = 'none';
    document.querySelector('.nav-link[data-bs-target="#collapseLayouts"]').style.display = 'none';
    document.querySelector('#collapseLayouts').style.display = 'none';
}
function AbriCargos(Control, or = 0, Bodega = null, ReferenciaS = null, ClienteID = null) {
    $("#spncontrol").html(Control);
    if (or == 1) {
        $("#txtclienteid").val(ClienteID);
        $("#spnreferencia").html(ReferenciaS);
    }    
    $('#ModalCharge').modal('show');
}


var totalSpnCargos = 0;
function AccionCargo(Opcion, ID) {
    var del = 0;
    if (Opcion == 2) {
        del = 1;
    }
    try {
        var data = { datos: JSON.stringify(CrearObj(del, ID)) };
        consumirAjax("POST", "../services/Jensa.asmx/AbmCharges", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.Success === true) {
                var msh = 'was added.';
                if (respuesta.ErrorMessage == "UPDATE") {
                    msh = 'was updated.';
                }
                MensajeToast("Success", "Charge " + msh + " succesfully", "success");
                CargarCargosReferencia();
            } else {
                MensajeToast("Error", respuesta.ErrorMessage, "error");
            }
        });
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
}

function ImpresionRecibo(ID) {
    var params = {};
    params.StrReferencia = $("#spncontrol").html();
    params.ClienteID = ID;
    params.StrBodega = 1;
    try {
        var data = { datos: JSON.stringify(params) };

        consumirAjax("POST", "../services/Jensa.asmx/ChargeInvoice", JSON.stringify(data), (result) => {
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

function ImpresionRecibos() {
    var params = {};
    params.StrReferencia = $("#spncontrol").html();
    params.ClienteID = 0;
    params.StrBodega = 1;
    try {
        var data = { datos: JSON.stringify(params) };

        consumirAjax("POST", "../services/Jensa.asmx/ChargeInvoice", JSON.stringify(data), (result) => {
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

function CrearObj(Del, ID) {
    var ElementoCargo = {};
    ElementoCargo.StrUsuario = datosSesion.ID;
    ElementoCargo.Delete = Del;
    ElementoCargo.ID = ID;
    ElementoCargo.Bodega = 1;
    ElementoCargo.ClienteID = $("#txtClienteID").val();
    ElementoCargo.Control = $("#spncontrol").html().trim();
    ElementoCargo.Referencia = $("#spnreferencia").html().trim();
    ElementoCargo.Mpg = "";
    if (ID > 0) {
        ElementoCargo.Cantidad = $("#txtcantidad" + ID).val();
        ElementoCargo.Para = $("#txtresps" + ID).val();
        ElementoCargo.Responsable = $("#txtrespd" + ID).val();
        //ElementoCargo.Mpg = $("#txtmpg" + ID).val();
        ElementoCargo.Concepto = 0;
    } else {
        ElementoCargo.Concepto = $("#txtcharge").val();
        ElementoCargo.Cantidad = $("#txtcantidad").val();
        ElementoCargo.Para = $("#txtto").val();
        ElementoCargo.Responsable = $("#txtresp").val();
        //ElementoCargo.Mpg = $("#txtmpg").val();
    }
    return ElementoCargo;
}
function CargarCargosReferencia() {
    $('#bodycargos').children().remove();
    totalSpnCargos = 0;
    $("#totalcargosspn").html(totalSpnCargos);
    var ResultCargos = AjaxCallSinMSJ('POST', '../services/Jensa.asmx/GetCharges', JSON.stringify({ Control: $("#spncontrol").html() }), false, true);
    if (ResultCargos) {
        if (ResultCargos.length > 0) {


            $.map(ResultCargos, (item, key) => {

                var html = "<tr>" +
                    "<td style='font-size:smaller'><label>" + item.Concepto + "</label></td>" +
                    "<td style='font-size:smaller;'><input type='text' class='form-control' id='txtcantidad" + item.ID + "' value='" + item.Cantidad + "' /></td>" +
                    "<td style='font-size:smaller;'><input type='text' class='form-control' readonly id='txtcosto" + item.ID + "' value='" + item.Costo + "' /></td>" +
                    "<td style='font-size:smaller;'><input type='text' class='form-control' readonly id='txttotal" + item.ID + "' value='" + item.Total + "' /></td>" +
                    "<td style='font-size:smaller'><input type='text' class='form-control' id='txtresps" + item.ID + "' value='" + item.Para + "' /></td>" +
                    "<td style='font-size:smaller;'>" +
                    "<select type='text' class='form-control' id='txtrespd" + item.ID + "' value='" + item.Responsable + "'>";
                //console.log(item.Responsable);
                if (item.Responsable == 1) {
                    html += "<option value='1' selected>Customer</option>" +
                        "<option value= '2'>Supplier</option>" +
                        "<option value= '3'>Forwarding</option>";
                } else if (item.Responsable == 2) {
                    html += "<option value='1'>Customer</option>" +
                        "<option value= '2' selected>Supplier</option>" +
                        "<option value= '3'>Forwarding</option>";
                } else {
                    html += "<option value='1'>Customer</option>" +
                        "<option value= '2' >Supplier</option>" +
                        "<option value= '3' selected> Forwarding</option>";
                }

                html += "</select>" +
                    "</td>" +
                    //  "<td style='font-size:smaller;'><input type='text' class='form-control' id='txtmpg" + item.ID + "' value='" + item.Mpg + "' /></td>" +
                    "<td style='font-size:smaller; '>" +
                    "<div class='btn-group btn-group-sm' role='group' aria-label='Small button group'>" +
                    "<button type='button' class='btn btn-outline-success' onclick='AccionCargo(1," + item.ID + ")'><span class='fas fa-save'></span></button>" +
                    "<button type='button' class='btn btn-outline-danger' onclick='AccionCargo(2," + item.ID + ")'><span class='fas fa-trash'></span></button>" +
                    "<button type='button' class='btn btn-outline-primary' onclick='ImpresionRecibo(" + item.ID + ")'><span class='fas fa-print'></span></button>" +
                    "</div>" +
                    "</td>" +
                    "</tr>";
                //  console.log(html);
                totalSpnCargos += item.Total;
                $('#bodycargos').append(html);
            });
            $("#totalcargosspn").html(totalSpnCargos);
        }
    }
}
function buscaCia() {
    try {
        consumirAjax("POST", "../services/Jensa.asmx/buscaNomCIA", "", (result) => {
            var result = JSON.parse(result);
            if (result[0].Exito === "1") {
                $('#comanylbl').html(result[0].Descripcion);
                $("#txtUsername").focus();
                $('#btnlogion').on('click', function () {
                    login();
                });
                SetVersion();
            }
            return
        });
    }
    catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
    return;
};
function QueFechaEs() {
    const options = {
        weekday: "long",
        year: "numeric",
        month: "long",
        day: "numeric",
    };
    var d = new Date();
    //var t = d.toLocaleTimeString();
    var f = d.toLocaleDateString("en-US", options);
    document.getElementById("monfecha").innerHTML = f + " ";
    //document.getElementById("monhora").innerHTML = t + " ";
}
async function SetVersion() {

    try {
        var data = { Modulo: 'VersionAPP' };
        consumirAjax("POST", "../services/Jensa.asmx/GetVersionModulo", JSON.stringify(data), (result) => {
            var result = JSON.parse(result);
            if (result[0].Exito === "1") {
                $('#txtversion').html(result[0].Descripcion);
            }
            return
        });


    }
    catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
    return;
}
function LogOut() {
    DataResults = AjaxCall("POST", "../services/Jensa.asmx/LogOut");
    $.each(DataResults, function (i, item) {
        Exito = item.Exito.toString();
        Mensaje = item.Descripcion.toString();
        if (Exito == "0") {
            ToastBos5('ERROR', Mensaje, 'error');
        }
        else {
            localStorage.removeItem("session");
            window.location.href = Mensaje;
        }
    });
}
function VerCamarasPuentes() {
    $("#ModalCamaras").modal('show');
}
function VerPuente(Opcion) {
    var UriPuente = '';
    // $("#frameCamaras").attr('src', UriPuente);
    switch (Opcion) {
        case '1':
            UriPuente = "https://www.openlaredo.com/bridge/BridgeWebCamStills/bridge1MEX.jpg"
            break;
        case '1A':
            UriPuente = "https://www.openlaredo.com/bridge/BridgeWebCamStills/bridge1US.jpg"
            break;
        case '2':
            UriPuente = "https://www.openlaredo.com/bridge/BridgeWebCamStills/bridge2MEX.jpg"
            break;
        case '2A':
            UriPuente = "https://www.openlaredo.com/bridge/BridgeWebCamStills/bridge2US.jpg"
            break;
        case '3':
            UriPuente = "https://www.openlaredo.com/bridge/BridgeWebCamStills/bridge3MEX.jpg"
            break;
        case '3A':
            UriPuente = "https://www.openlaredo.com/bridge/BridgeWebCamStills/bridge3US.jpg"
            break;
        case '4':
            UriPuente = "https://www.openlaredo.com/bridge/BridgeWebCamStills/bridge4Mex.jpg"
            break;
        case '4A':
            UriPuente = "https://www.openlaredo.com/bridge/BridgeWebCamStills/bridge4US.jpg"
            break;
    }
    window.open(
        UriPuente, "_blank");
    //$("#frameCamaras").attr('src', UriPuente);
}
function ZoomElemet(ID, Tipo, Nombrepersona, IReg) {
    $("#lblModalVistaPRevia").html(Tipo + " De " + Nombrepersona);
    $("#VisorFile").html('');
    $("#idreg").val(IReg);
    var Imgb = $("#" + ID).attr('src');
    var Comp = "<img src='" + Imgb + "' class='d-block w-100' alt='...'>";
    $("#VisorFile").html(Comp);
    if (Tipo == "Foto") {
        $("#leyendabtn").html("Actualizar Foto");
    } else if (Tipo == "Firma") {
        $("#leyendabtn").html("Actualizar Firma");
    } else {
        $("#leyendabtn").html("Actualizar Huella");
    }
    $('#ModalVistaPRevia').modal('show');
}
function EdicionData() {
    if ($("#lblModalVistaPRevia").html().includes("Foto")) {
        $('#ModalVistaPRevia').modal('hide');
        iniciarVideo($("#idreg").val(), $("#lblModalVistaPRevia").html().split('De')[1]);
    } else if ($("#lblModalVistaPRevia").html().includes("Firma")) {
        $('#ModalVistaPRevia').modal('hide');
        LanzarFirma();
    } else {

    }

}
function TraduceHd(Palabra, idioma) {
    console.log(Palabra);
    return dict[Palabra][idioma];
}