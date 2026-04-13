var bytesfoto = "";
var $video, $canvas, $boton, $estado, $stream, $Sonido; var ArrayFiles = []
var camaraActual = 'environment'; // 'environment' (trasera) o 'user' (frontal)
var $btnCamaraTrasera, $btnCamaraFrontal;

$(document).ready(function () {
    ArrayFiles = [];
    SetDialogs();
    InicializaCamara();
    /* $('#selectdispositivos').select2({
         width: '100%',
         dropdownAutoWidth: true,
     }
     );*/
    $('#divselectdispositivos').css('display', 'none');
    if (location.protocol === 'https:') {
        $('#divselectdispositivos').css('display', '');
    }
    if ((location.hostname === "localhost") || (location.hostname === "127.0.0.1")) {
        $('#divselectdispositivos').css('display', '');
    }
    $('#btnAceptarFoto').click(function () {
        if (bytesfoto) {
            GetFile(bytesfoto, $("#txtReferenciaid").val());
            $('#modaltomarfotos').modal('hide');
        }
    });

    $('#btnCancelarFoto').click(function () {
        $('#verVideo').css('display', '');
        $('#verGaleria').css('display', 'none');
        $('#fotogaleria').attr('src', '');
        $video.play();
        $('#btnAceptarFoto').hide();
    });

});
function InicializaCamara() {
    $('#modaltomarfotos').on('hidden.bs.modal', function () {
        // Función mejorada para detener la cámara
        detenerCamara();

        // Limpiar foto actual
        bytesfoto = "";
        $('#fotogaleria').attr('src', '');
        $('#btnAceptarFoto').hide();
    });
    $('#modaltomarfotos').on('shown.bs.modal', function () {
        if (location.protocol === 'https:' ||
            (location.hostname === "localhost" || location.hostname === "127.0.0.1")) {
            $('#verVideo').css('display', '');
            $('#verGaleria').css('display', 'none');
        } else {
            $('#verVideo').css('display', 'none');
            $('#verGaleria').css('display', '');
            $('#fotogaleria').attr('src', '');
        }
    });

    $('[data-toggle="tooltip"]').tooltip();
    $boton = document.getElementById("captura");
    if ($boton) {
        $boton.addEventListener("click", function () {
            TomarFoto();
        });
    }
    if (iOS()) {
        $('#divCamaraSelector').show();
        $('#divselectdispositivos').hide();
        $btnCamaraTrasera = $('#btnCamaraTrasera');
        $btnCamaraFrontal = $('#btnCamaraFrontal');
        $btnCamaraTrasera.click(function () {
            if (camaraActual !== 'environment') {
                camaraActual = 'environment';
                $btnCamaraTrasera.addClass('active');
                $btnCamaraFrontal.removeClass('active');
                reiniciarCamara();
            }
        });

        $btnCamaraFrontal.click(function () {
            if (camaraActual !== 'user') {
                camaraActual = 'user';
                $btnCamaraFrontal.addClass('active');
                $btnCamaraTrasera.removeClass('active');
                reiniciarCamara();
            }
        });
    } 

   

    $("#filesgaleria").change(function (e) {
        // Mantener el código original del cambio de archivos
    });
}

// 2. Modificar la función detenerCamara
function detenerCamara() {
    console.log("Iniciando cierre de cámara...");

    // Detener el stream de la cámara
    if (window.$stream) { // Usar window para asegurar acceso global
        try {
            console.log("Deteniendo stream...");
            window.$stream.getTracks().forEach(function (track) {
                console.log("Deteniendo track:", track.kind);
                track.stop();
            });
            window.$stream = null;
            console.log("Stream completamente detenido");
        } catch (e) {
            console.error("Error al detener stream:", e);
        }
    }

    // Limpiar el elemento de video
    if (window.$video) {
        try {
            console.log("Limpiando video...");
            window.$video.pause();
            window.$video.srcObject = null;
            console.log("Video limpiado");
        } catch (e) {
            console.error("Error al limpiar video:", e);
        }
    }

    // Limpiar el canvas
    if (window.$canvas) {
        try {
            console.log("Limpiando canvas...");
            const context = window.$canvas.getContext('2d');
            context.clearRect(0, 0, window.$canvas.width, window.$canvas.height);
            console.log("Canvas limpiado");
        } catch (e) {
            console.error("Error al limpiar canvas:", e);
        }
    }

    // Resetear estado para iOS
    if (iOS()) {
        console.log("Reseteando para iOS...");
        $('#verVideo').html(`
            <div class="text-center py-4">
                <button id="btnStartCameraIOS" class="btn btn-primary btn-lg">
                    <i class="fas fa-camera me-2"></i> Activate Camera
                </button>
            </div>
        `);
    }

    console.log("Proceso de cierre de cámara completado");
}


function SetDialogs() {
    $.ajax({
        url: "../assets/libs/camara/RKCamara.html",
        type: 'get',
        async: false,
        success: function (data) {
            $("#contencamara").html(data);
        }
    });
}
function reiniciarCamara() {
    if (!$stream) return;

    // Detener la cámara actual
    $stream.getTracks().forEach(track => track.stop());

    // Obtener el idcontrol y desc actuales
    const idcontrol = $("#txtcontrolid").val();
    const desc = $("#modaltomarfotosLabel").html();

    // Volver a iniciar la cámara
    if (iOS()) {
        mostrarVideoIOS(idcontrol, desc);
    } else {
        mostrarVideo(idcontrol, desc);
    }
}
function TomarFoto() {
    try {
        if (!$video || !$canvas) {
            console.error("Elementos de cámara no inicializados");
            return;
        }

        // Reproducir sonido
        if ($Sonido) $Sonido.play();

        // Pausar el video
        $video.pause();

        // Configurar canvas
        $canvas.width = $video.videoWidth;
        $canvas.height = $video.videoHeight;
        var contexto = $canvas.getContext("2d");
        contexto.drawImage($video, 0, 0, $canvas.width, $canvas.height);

        // Obtener la foto en base64
        bytesfoto = $canvas.toDataURL("image/jpeg", 0.8);

        // Mostrar la foto tomada
        $('#verVideo').css('display', 'none');
        $('#verGaleria').css('display', '');
        $('#fotogaleria').attr('src', bytesfoto);

        // Mostrar botón de aceptar con animación suave
        $('#btnAceptarFoto').fadeIn(200).css({
            'display': 'inline-flex',
            'align-items': 'center'
        });

    } catch (e) {
        console.error('Error al tomar foto:', e);
        MensajeToast("Error", "Could not take photo", "error");
    }
}
function getBase64(file, Num) {
    $('#verVideo').css('display', 'none');
    $('#verGaleria').css('display', '');
    var reader = new FileReader();
    reader.readAsDataURL(file);
    reader.onload = function () {
        var EsFile = true;
        var exts = file.type.split('/')[1];
        var size = (file.size / 1024) / 1024;

        var ararpic = ["JPG", "JPEG", "JPE", "PNG"];
        if (ararpic.includes(exts.toUpperCase())) {
            EsFile = false;
            $('#fotogaleria').attr('src', reader.result);
            GetFile(reader.result, $("#txtReferenciaid").val());


        } else {
            GetFile(reader.result, $("#txtReferenciaid").val());
        };

    };
    reader.onerror = function (error) {
        console.log('Error: ', error);
    };
}
var removeByAttr = function (arr, attr, value) {
    /*Usar este metodo para limpiar el objeto que ya no se cargara */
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

function EliminarFotos(ID) {

    $("#div_" + ID).remove();
    //fotunumgralres = $('#spamcuentafotos').html();
    // $('#spamcuentafotos').html(parseInt(fotunumgralres) - 1);
}
function tieneSoporteUserMedia() {
    return !!(navigator.getUserMedia || (navigator.mozGetUserMedia || navigator.mediaDevices.getUserMedia) || navigator.webkitGetUserMedia || navigator.msGetUserMedia)
}
function _getUserMedia() {
    return (navigator.getUserMedia || (navigator.mozGetUserMedia || navigator.mediaDevices.getUserMedia) || navigator.webkitGetUserMedia || navigator.msGetUserMedia).apply(navigator, arguments);
}
function iniciarVideo(idcontrol, desc, Typo) {
    $("#txtReferenciaid").val(desc);
    $("#txttypof").val(Typo);

    try {
        if (location.protocol !== 'https:' &&
            !(location.hostname === "localhost" || location.hostname === "127.0.0.1")) {
            NoCamara(idcontrol, desc);
            return;
        }

        // Mostrar el modal
        $('#modaltomarfotos').modal('show');

        // Configuración específica para iOS
        if (iOS()) {
            // Mostrar botón de activación para iOS
            $('#verVideo').html(`
                <div class="text-center py-4">
                    <button id="btnStartCameraIOS" class="btn btn-primary btn-lg">
                        <i class="fas fa-camera me-2"></i> Activate Camera
                    </button>
                </div>
            `);

            $('#btnStartCameraIOS').off('click').on('click', function () {
                $(this).prop('disabled', true).html('<i class="fas fa-spinner fa-spin me-2"></i> Loading...');
                mostrarVideoIOS(idcontrol, desc);
            });
        } else {
            // Para otros dispositivos
            mostrarVideo(idcontrol, desc);
        }
    } catch (e) {
        console.error('Error al iniciar video:', e);
        NoCamara(idcontrol, desc);
    }
}
// Función para mostrar video (común para otros dispositivos)
function mostrarVideo(idcontrol, desc) {
    try {
        const constraints = {
            video: {
                // Para otros dispositivos, usa el selector de dispositivos
                deviceId: $('#selectdispositivos').val() ? { exact: $('#selectdispositivos').val() } : undefined,
                width: { ideal: 1280 },
                height: { ideal: 720 }
            }
        };
        const $listaDeDispositivos = document.querySelector("#selectdispositivos");

        // Verificar soporte para mediaDevices
        if (!tieneSoporteUserMedia()) {
            alert("We're sorry, your browser does not support this capability.");
            return;
        }

        // Configurar constraints


        // Obtener stream de la cámara
        navigator.mediaDevices.getUserMedia(constraints)
            .then(function (stream) {
                // Configurar elementos
                $video = document.getElementById("video");
                $canvas = document.getElementById("canvas");
                $Sonido = document.getElementById('clickcamara');
                $boton = document.getElementById("captura");

                if (!$video || !$canvas) {
                    throw new Error("Video or canvas elements not found");
                }

                // Asignar stream
                $video.srcObject = stream;
                $stream = stream;

                // Configurar interfaz
                $("#modaltomarfotosLabel").html(desc);
                $("#txtcontrolid").val(idcontrol);

                // Configurar botón de captura
                if ($boton) {
                    $boton.addEventListener("click", TomarFoto);
                }

                // Reproducir video
                $video.onloadedmetadata = function () {
                    $video.play().catch(e => {
                        console.error("Error al reproducir video:", e);
                        NoCamara(idcontrol, desc);
                    });
                };

                // Llenar select de dispositivos
                llenarSelectConDispositivosDisponibles();
            })
            .catch(function (error) {
                console.error("Error al acceder a la cámara:", error);
                NoCamara(idcontrol, desc);
            });
    } catch (e) {
        console.error('Error al mostrar video:', e);
        NoCamara(idcontrol, desc);
    }
}
// Función mejorada para llenar select de dispositivos
function llenarSelectConDispositivosDisponibles() {
    // No mostrar selector de dispositivos en iOS (usamos nuestro propio control)
    if (iOS()) {
        $('#divselectdispositivos').hide();
        return;
    }

    const $listaDeDispositivos = document.querySelector("#selectdispositivos");

    navigator.mediaDevices.enumerateDevices()
        .then(function (dispositivos) {
            const dispositivosDeVideo = dispositivos.filter(d => d.kind === "videoinput");

            if (dispositivosDeVideo.length > 0) {
                $("#selectdispositivos").empty();

                // Crear y añadir las opciones
                dispositivosDeVideo.forEach((dispositivo, index) => {
                    const option = document.createElement('option');
                    option.value = dispositivo.deviceId;
                    option.text = dispositivo.label || `Camera ${index + 1}`;
                    $listaDeDispositivos.appendChild(option);
                });

                // Seleccionar automáticamente la primera opción (índice 0)
                $listaDeDispositivos.selectedIndex = 0;

                // Obtener el deviceId del primer dispositivo
                const primerDeviceId = dispositivosDeVideo[0].deviceId;

                // Iniciar directamente con el primer dispositivo
                const constraints = {
                    video: {
                        deviceId: { exact: primerDeviceId },
                        width: { ideal: 1280 },
                        height: { ideal: 720 }
                    }
                };

                navigator.mediaDevices.getUserMedia(constraints)
                    .then(function (stream) {
                        $video.srcObject = stream;
                        $stream = stream;
                        $video.play();
                    })
                    .catch(function (error) {
                        console.error("Error al iniciar dispositivo:", error);
                    });

                // Manejar cambio de dispositivo
                $listaDeDispositivos.onchange = () => {
                    if ($stream) {
                        $stream.getTracks().forEach(track => track.stop());
                    }

                    const constraints = {
                        video: {
                            deviceId: $listaDeDispositivos.value ? { exact: $listaDeDispositivos.value } : undefined,
                            width: { ideal: 1280 },
                            height: { ideal: 720 }
                        }
                    };

                    navigator.mediaDevices.getUserMedia(constraints)
                        .then(function (stream) {
                            $video.srcObject = stream;
                            $stream = stream;
                            $video.play();
                        })
                        .catch(function (error) {
                            console.error("Error al cambiar dispositivo:", error);
                        });
                };
            }
        })
        .catch(error => {
            console.error("Error enumerando dispositivos:", error);
        });
}
function cambiarCamaraIOS() {
    if (!window.currentStream) return;

    const tracks = window.currentStream.getVideoTracks();
    if (tracks.length === 0) return;

    const track = tracks[0];
    const settings = track.getSettings();
    const newFacingMode = settings.facingMode === "user" ? "environment" : "user";

    track.applyConstraints({
        facingMode: newFacingMode
    }).catch(error => {
        console.error("Error al cambiar cámara en iOS:", error);
    });
}

// Función para obtener mensajes de error
function getErrorMessage(error) {
    if (error.name === 'NotAllowedError') {
        return "Permiso denegado. Por favor habilita el acceso a la cámara en configuración.";
    } else if (error.name === 'NotFoundError') {
        return "No se encontró cámara disponible";
    } else if (error.name === 'NotReadableError') {
        return "La cámara está siendo usada por otra aplicación";
    }
    return "Error al acceder a la cámara";
}


// Nueva función específica para iOS
function mostrarVideoIOS(idcontrol, desc) {
    const constraints = {
        video: {
            facingMode: camaraActual, // Usar la selección actual
            width: { ideal: 1280 },
            height: { ideal: 720 }
        }
    };


    navigator.mediaDevices.getUserMedia(constraints)
        .then(function (stream) {
            // Configurar elementos
            $video = document.getElementById("video");
            $canvas = document.getElementById("canvas");
            $Sonido = document.getElementById('clickcamara');

            // Mostrar vista de cámara normal
            $('#verVideo').html(`
                <div class="ratio ratio-16x9 bg-dark">
                    <video id="video" playsinline class="object-fit-cover" autoplay></video>
                </div>
                <div class="card-footer bg-white text-center py-3">
                    <button id="captura" class="btn btn-primary btn-circle btn-xl shadow" type="button">
                        <i class="fas fa-camera fa-lg"></i>
                    </button>
                </div>
            `);

            // Reasignar elementos después del reemplazo del DOM
            $video = document.getElementById("video");
            $boton = document.getElementById("captura");

            // Configurar stream
            $video.srcObject = stream;
            $stream = stream;

            // Configurar botón de captura
            $boton.onclick = function () {
                TomarFoto();
            };

            // Configurar interfaz
            $("#modaltomarfotosLabel").html(desc);
            $("#txtcontrolid").val(idcontrol);

            // Reproducir video
            $video.onloadedmetadata = function () {
                $video.play().catch(e => {
                    console.error("Error al reproducir video:", e);
                    NoCamara(idcontrol, desc);
                });
            };
        })
        .catch(function (error) {
            console.error("Error al acceder a la cámara:", error);
            $('#verVideo').html(`
                <div class="alert alert-danger">
                    <i class="fas fa-camera-slash me-2"></i> ${getErrorMessage(error)}
                    <div class="mt-2">
                        <button class="btn btn-sm btn-primary" onclick="mostrarVideoIOS(${idcontrol}, '${desc}')">
                            Try Again
                        </button>
                        <button class="btn btn-sm btn-secondary ms-2" onclick="NoCamara(${idcontrol}, '${desc}')">
                            Use Gallery
                        </button>
                    </div>
                </div>
            `);
        });
}
function NoCamara(idcontrol, desc, sFactura) {
    $('#verVideo').css('display', 'none');
    $('#verGaleria').css('display', '');
    $('#selectdispositivos').attr("style", "display:none");
    $("#modaltomarfotosLabel").html(desc);
    $("#txtcontrolid").val(idcontrol);
    var conteofoto = 0
    DataJs = GetDataJson();
    if (DataJs) {
        if (Object.keys(DataJs).length > 0) {
            conteofoto = Object.keys(DataJs).length
        };
    }
    $('#spamcuentafotos').html(conteofoto); //Contador de Fotos ==CERO REINICIO==
    //$('#listpics').html("");//Se LIMPIA LISTADO DE FOTOS
    //$('#listfiles').html("");//Se limpia listado de archivos
    document.getElementById("filesgaleria").value = "";
    $('#modaltomarfotos').modal('show');

}



function iOS() {
    return /iPad|iPhone|iPod/.test(navigator.userAgent) ||
        (navigator.platform === 'MacIntel' && navigator.maxTouchPoints > 1);
}

function ArchivosCargados() {
    var IdIdentificador = $("#txtcontrolid").val();

    var NombreObjeto = $("#modaltomarfotosLabel").html();

    var Recorridos = ["listpics img", "listfiles iframe"]
    var ArcObject = {};
    ArcObject.ID = IdIdentificador; //Identificador del objeto
    ArcObject.Descripcion = NombreObjeto; //A que pertenencen estas fotos

    var ArchivosBin = [];
    var ArchivosNom = [];
    var objFilename = "";
    var partida = "";
    var Consecutivo = 1;
    var tipoDoc = [];
    var tipoimage = [];
    var notas = "";
    var extension = "jpeg"; // cuando es image 
    for (var index = 0; index < Recorridos.length; index++) {
        $("#" + Recorridos[index]).each(function () {
            ArchivosBin.push($(this).attr('src'));
            ArchivosNom.push($(this).attr('id'));
            objFilename = $(this).attr('id');

            tipoDoc = $(this).attr('id').split("_");
            tipoimage = $(this).attr('src').split(";")[0].split("/");

            if (tipoimage[0].split(":")[1] != "image") {
                extension = tipoimage[1]
            }

            //notas = datosSesion[1].entradatipo + ": " + $("#modaltomarfotosLabel").html()

            doctype = $('#F_tipoDoc').val();
            console.log("doctype:" + doctype);

            SendDataDigital($(this).attr('src'),
                $("#modaltomarfotosLabel").html() + "_" + $(this).attr('id') + "." + extension,
                $("#modaltomarfotosLabel").html(),
                doctype,
                datosSesion[0].strNombreUsuario,
                notas,
                $("#modaltomarfotosLabel").html() + "_" + $(this).attr('id'), 0, '');
            Consecutivo++;
        });
    }
    ArcObject.ArchivosBin = ArchivosBin;
    ArcObject.ArchivosNom = ArchivosNom;

    ArrayFiles.push(ArcObject);
}
function imageToDataUri(img, Num, EsFile) {
    var canvas = document.getElementById("canvastato")
    var ctxs = canvas.getContext('2d');

    console.log(img);

    base_image = new Image();
    base_image.crossOrigin = "anonymous";
    base_image.outerHTML;
    base_image.onload = function () {
        ctxs.drawImage(base_image, 0, 0, $canvas.width, $canvas.height);
        GetFile(canvas.toDataURL('image/jpeg', quality), Num, EsFile);
    };
    base_image.src = img;
    var quality = 1.0;
}


function SendDataDigital(b64, FileName, RefControl, Tipo, User, notas, referencia2, partida, numFactura) {

    var DataSend = JSON.stringify({
        B64: b64.split(',')[1],
        fileName: FileName,
        sRef: RefControl,
        DocType: Tipo,
        sUser: User,
        sNotes: notas,
        sRef2: referencia2,
        sPartida: partida,
        sNumFactura: numFactura
    });
    DataSubirFile = AjaxCallSinMSJ('POST', '../modules/digital1.asmx/UploadFileSlamSinReferenciaB64',
        DataSend, false);
    if (DataSubirFile) {
        console.log(DataSubirFile);
    }

    //$('#btnSaveW').click();
    $('#btnSaveDocument').click();
}

function VerArchivosCargados(contenedor) {
    DataJs = GetDataJson();
    if (DataJs) {
        if (Object.keys(DataJs).length > 0) {
            $("#" + contenedor).html("");
            var Carrusel = "<table class='table table-sm table-bordered table-striped' >";
            Carrusel += "<thead class='thead-light'>";
            Carrusel += "<tr>";
            Carrusel += "<th>Nombre</th>";
            Carrusel += "<th>Tipo</th>";
            Carrusel += "<th><span class='fa fa-search-plus'></span></th>";
            Carrusel += "</tr>";
            Carrusel += "</thead><tbody>";
            $.each(DataJs, function (i, item) {
                var elemento = "data:" + item.ContenType + ";base64," + item.Base64 + "";
                var con = "iframe";
                if (item.ContenType.includes('image')) {
                    con = 'img';
                }
                Carrusel += "<tr>";
                Carrusel += "<td>" + item.FileName + "</td>";
                Carrusel += "<td>" + item.ContenType + "</td>";
                Carrusel += "<td><button type='button' class='btn btn-outline-dark btn-sm' onclick='Zoom(\"" + elemento + "\",\"" +
                    con + "\")' id='accionzom" + i + "'><span class='fa fa-eye'></span></button></td>";
                Carrusel += "</tr>";
            });
            Carrusel += "</tbody></table>";
            $("#" + contenedor).html(Carrusel);

        }
    }
}
function Zoom(b64, elemento) {
    $("#lblModalVistaPRevia").html("Algo");
    $("#VisorFile").html('');
    var Comp = "<" + elemento + " src='" + b64 + "' class='d-block w-100' alt='...'>";
    $("#VisorFile").html(Comp);
    $('#ModalVistaPRevia').modal('show');
}
function SenDataServer(formData, URL) {
    try {
        headert = "";
        tipot = "";
        bodyt = "";
        exito = "";
        /*"Aqui se agregan los archivos al objeto que vaya al hanldler"*/
        formData.append('Archivos', JSON.stringify(GetDataJson()));
        /*Aqui se enviara a la peticion */
        $.ajax({
            type: "POST",
            url: URL,
            data: formData,
            async: false,
            cache: false,
            contentType: false,
            processData: false,
            success: function (data) {
                if (data.length > 0) {
                    bodyt = data[0].Descripcion;
                    exito = data[0].Exito;
                }
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                headert = errorThrown;
                tipot = "error";
                bodyt = "Error" + textStatus;
            }
        });
    } catch (e) {
        headert = "ERROR";
        tipot = "error";
        bodyt = e.message;
    }
    Swal.fire({
        title: headert,
        text: bodyt,
        icon: tipot,
        confirmButtonText: 'OK',
    });
}
function CleanObj(ID) {
    removeByAttr(ArrayFiles, 'ID', ID);
}
function GetDataJson() {
    var ArchivosJson = [];
    for (i = 0; i < ArrayFiles.length; i++) {
        for (j = 0; j < ArrayFiles[i].ArchivosBin.length; j++) {
            if (!(ArrayFiles[i].ArchivosBin[j] === undefined)) {

                var ArchivoC = {}
                ArchivoC.ContenType = ArrayFiles[i].ArchivosBin[j].split(",")[0].split(':')[1].split(';')[0];
                ArchivoC.FileName = ArrayFiles[i].Descripcion + "_" + ArrayFiles[i].ArchivosNom[j] + "." + ArchivoC.ContenType.split('/')[1];
                ArchivoC.Base64 = ArrayFiles[i].ArchivosBin[j].split(",")[1];
                ArchivosJson.push(ArchivoC);
            }
        }
    }
    return ArchivosJson;
}
function close() {
    console.log("aaa");
}