
$(document).ready(function () {
    //const Sesion = localStorage.getItem('session');
    //if (Sesion) {
    //    datosSesion = JSON.parse(localStorage.session);
    //  // console.log(datosSesion);
    //    buscaCia();
    //    ahusuario = datosSesion.Nombre;
    //    $('#lbluser').html(ahusuario /*+ " | "*/);
    //    $('#lbluser2').html(ahusuario /*+ " | "*/);
    //    $('[data-bs-toggle="tooltip"]').tooltip({ trigger: 'hover' });
    //    $("#panelReporteador").load('Visor2.html');
    //    IniciarIdiomaint();
    //} else {
    //    window.location.href = "../default.aspx";
    //}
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
         buscaCia();
        ahusuario = datosSesion.Nombre;
        $('#lbluser').html(ahusuario /*+ " | "*/);
        $('#lbluser2').html(ahusuario /*+ " | "*/);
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

        
});

function buscaCia() {
    try {
        consumirAjax("POST", "../services/Jensa.asmx/buscaNomCIA", "", (result) => {
            var result = JSON.parse(result);
            if (result[0].Exito === "1") {
                $('#comanylbl').html(result[0].Descripcion);
               /* $(document).keydown(function (e) {
                    var code = (e.keyCode ? e.keyCode : e.which);
                    if (code == 13) {
                        login();
                    }
                });*/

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
    document.getElementById("monfecha").innerHTML = f +" ";
    //document.getElementById("monhora").innerHTML = t + " ";
}
function SetVersion() {
    DataResultsV = AjaxCallSinMSJ('POST', '../services/Jensa.asmx/GetVersionModulo', "{" +
        " 'Modulo': 'VersionAPP'}", false);
    if (DataResultsV) {
        if (DataResultsV[0].Exito == "1") {
            $('#txtversion').html(DataResultsV[0].Descripcion);
        }
    }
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
    $("#lblModalVistaPRevia").html(Tipo+" De "+Nombrepersona);
    $("#VisorFile").html('');
    $("#idreg").val(IReg);
    var Imgb = $("#"+ ID).attr('src');
    var Comp = "<img src='" + Imgb + "' class='d-block w-100' alt='...'>";
    $("#VisorFile").html(Comp);
    if (Tipo=="Foto") {
        $("#leyendabtn").html("Actualizar Foto");
    } else if (Tipo=="Firma") {
        $("#leyendabtn").html("Actualizar Firma");
    } else {
        $("#leyendabtn").html("Actualizar Huella");
    }
    $('#ModalVistaPRevia').modal('show');
}
function EdicionData() {
    if ($("#lblModalVistaPRevia").html().includes("Foto")) {
        $('#ModalVistaPRevia').modal('hide');
        inciarVideo($("#idreg").val(), $("#lblModalVistaPRevia").html().split('De')[1]);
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