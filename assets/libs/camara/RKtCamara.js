var bytesfoto = "";
var $video, $canvas, $boton, $estado, $strem, $Sonido; var ArrayFiles = []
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
   /* $('#modaltomarfotos').on('hidden.bs.modal', function () {
        $strem.getTracks().forEach(function (track) { track.stop(); })
        if ($('#spamcuentafotos').html() > 0) {
            ArchivosCargados();
        }
    });*/
    $('#modaltomarfotos').on('hidden.bs.modal', function () {
       // console.log(bytesfoto);
        if (location.protocol === 'https:') {
            $strem.getTracks().forEach(function (track) { track.stop(); })
        }
        if ((location.hostname === "localhost") || (location.hostname === "127.0.0.1")) {
            $strem.getTracks().forEach(function (track) { track.stop(); });
        }
        
       /* if ($('#spamcuentafotos').html() > 0) {
            ArchivosCargados();
        }*/
    });
    $('#modaltomarfotos').on('shown.bs.modal', function () {
        // console.log(bytesfoto);
        if (location.protocol === 'https:') {
            $('#verVideo').css('display', '');
            $('#verGaleria').css('display', 'none');
        } else {
            $('#verVideo').css('display', 'none');
            $('#verGaleria').css('display', '');
            $('#fotogaleria').attr('src', '');
        }
        if ((location.hostname === "localhost") || (location.hostname === "127.0.0.1")) {
            $('#verVideo').css('display', '');
            $('#verGaleria').css('display', 'none');
        }

        /* if ($('#spamcuentafotos').html() > 0) {
             ArchivosCargados();
         }*/
    });
    $('[data-toggle="tooltip"]').tooltip()
    $boton = document.getElementById("captura");
    $boton.addEventListener("click", function () {
        TomarFoto();
    });
    $("#filesgaleria").change(function (e) {
        if (location.protocol === 'https:') {
            $strem.getTracks().forEach(function (track) { track.stop(); })
        }
        if ((location.hostname === "localhost") || (location.hostname === "127.0.0.1")) {
            $strem.getTracks().forEach(function (track) { track.stop(); })
        }
        var files = $('#filesgaleria')[0].files;
        for (var i = 0, f; f = files[i]; i++) {
            getBase64(f, (parseInt($('#spamcuentafotos').html()) + 1));
          //  $('#spamcuentafotos').html((parseInt($('#spamcuentafotos').html()) + 1));
        }
    });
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
function TomarFoto() {
    try {
        $Sonido.play();
        $video.pause();

        var contexto = $canvas.getContext("2d");
        $canvas.width = $video.videoWidth;
        $canvas.height = $video.videoHeight;
        contexto.drawImage($video, 0, 0, $canvas.width, $canvas.height);

        bytesfoto = $canvas.toDataURL("image/jpeg", 1);

        // Mostrar la foto tomada en el visor de galería
        $('#verVideo').css('display', 'none');
        $('#verGaleria').css('display', '');
        $('#fotogaleria').attr('src', bytesfoto);

        // No cerrar el modal automáticamente
        // GetFile(bytesfoto, $("#txtReferenciaid").val()); // Esto lo moveremos a un botón "Aceptar"
        $('#btnAceptarFoto').show();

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
function inciarVideo(idcontrol, desc, Typo) {
    $("#txtReferenciaid").val(desc);
    $("#txttypof").val(Typo);
    try {

        if (location.protocol !== 'https:') {
            if ((location.hostname === "localhost") || (location.hostname === "127.0.0.1")) {
                mostrarVideo(idcontrol, desc);
            } else {
                console.log("No camara");
                NoCamara(idcontrol, desc);
            }
        } else {
            if (iOS()) {
                NoCamara(idcontrol, desc);
            } else {
                mostrarVideo(idcontrol, desc);
            }
        }


    } catch (e) {
        //alert('iniciar camara....' + e);
    }


}

function mostrarVideo(idcontrol, desc) {

    try {
        const isUnsecureHTTP = location.protocol !== 'https:' &&
            !(location.hostname === "localhost" || location.hostname === "127.0.0.1");

        if (iOS() || isUnsecureHTTP) {
            NoCamara(idcontrol, desc);
            return;
        }

        const $listaDeDispositivos = document.querySelector("#selectdispositivos");
        const llenarSelectConDispositivosDisponibles = () => {
            navigator
                .mediaDevices
                .enumerateDevices()
                .then(function (dispositivos) {
                    const dispositivosDeVideo = [];
                    dispositivos.forEach(function (dispositivo) {
                        const tipo = dispositivo.kind;
                        if (tipo === "videoinput") {
                            dispositivosDeVideo.push(dispositivo);
                        }
                    });

                    // Vemos si encontramos algún dispositivo, y en caso de que si, entonces llamamos a la función
                    if (dispositivosDeVideo.length > 0) {
                        // Llenar el select de las camaras disponibles
                        $("#selectdispositivos").empty();
                        const optioni = document.createElement('option');
                        optioni.value = -1;
                        optioni.text = "Select Source";
                        $listaDeDispositivos.appendChild(optioni);
                        dispositivosDeVideo.forEach(dispositivo => {
                            const option = document.createElement('option');
                            option.value = dispositivo.deviceId;
                            option.text = dispositivo.label;
                            $listaDeDispositivos.appendChild(option);
                        });
                    }
                });
        }
        if (tieneSoporteUserMedia()) {
            navigator
                .mediaDevices
                .enumerateDevices()
                .then(function (dispositivos) {
                    // Vamos a filtrarlos y guardar aquí los de vídeo
                    const dispositivosDeVideo = [];
                    // Recorrer y filtrar por dispositvo de video
                    dispositivos.forEach(function (dispositivo) {
                        const tipo = dispositivo.kind;
                        if (tipo === "videoinput") {
                            dispositivosDeVideo.push(dispositivo);
                        }
                    });
                    // Vemos si encontramos algún dispositivo, y en caso de que si, entonces llamamos a la función
                    // y le pasamos el id de dispositivo
                    if (dispositivosDeVideo.length > 0) {
                        // Mostrar stream con el ID del primer dispositivo, luego el usuario puede cambiar
                        dispositivosDeVideo.reverse();
                        mostrarStream(dispositivosDeVideo[0].deviceId);
                    }
                });
            const mostrarStream = idDeDispositivo => {
                _getUserMedia(
                    {
                        video: {
                            // Justo aquí indicamos cuál dispositivo usar EL QUE ESTA SELECCIONADO
                            deviceId: idDeDispositivo,
                        }
                    },
                    function (streamObtenido) {
                        // Aquí ya tenemos permisos, ahora sí llenamos el select,
                        // pues si no, no nos daría el nombre de los dispositivos
                        llenarSelectConDispositivosDisponibles();

                        // Escuchar cuando seleccionen otra opción y entonces llamar a esta función
                        $listaDeDispositivos.onchange = () => {
                            // Detener el stream
                            if (stream) {
                                stream.getTracks().forEach(function (track) {
                                    track.stop();
                                });
                            }
                            // Mostrar el nuevo stream con el dispositivo seleccionado
                            mostrarStream($listaDeDispositivos.value);
                        }
                        // Simple asignación
                        stream = streamObtenido;
                        // Mandamos el stream de la cámara al elemento de vídeo
                        $video = document.getElementById("video");
                        $canvas = document.getElementById("canvas");
                        $Sonido = document.getElementById('clickcamara');
                        $video.srcObject = stream;
                        $strem = stream;
                        $video.play();
                        $("#modaltomarfotosLabel").html(desc);
                        $("#modaltomarfotosPartida").html(" ");

                        $("#txtcontrolid").val(idcontrol);
                        var conteofoto = 0
                        DataJs = GetDataJson();
                        if (DataJs) {
                            if (Object.keys(DataJs).length > 0) {
                                conteofoto = Object.keys(DataJs).length
                            };
                        }

                       // $('#spamcuentafotos').html(conteofoto); //Contador de Fotos ==CERO REINICIO==
                        $('#listpics').html("");//Se LIMPIA LISTADO DE FOTOS
                        $('#listfiles').html("");//Se limpia listado de archivos
                        document.getElementById("filesgaleria").value = "";
                        $('#modaltomarfotos').modal('show');

                    }, function (error) {
                        console.log("Error: Access denied: ", error);
                        //$estado.innerHTML = "We can not access the camera.";
                    });
            }
        } else {
            alert("We're sorry, your browser does not support this capability.");
        }
    } catch (e) {
        console.error('Error al mostrar video:', e);
        NoCamara(idcontrol, desc);
    }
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
    return [
        'iPad Simulator',
        'iPhone Simulator',
        'iPod Simulator',
        'iPad',
        'iPhone',
        'iPod'
    ].includes(navigator.platform)
        // iPad on iOS 13 detection
        || (navigator.userAgent.includes("Mac") && "ontouchend" in document)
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
                $("#modaltomarfotosLabel").html() +  "_" + $(this).attr('id') +  "." + extension,
                $("#modaltomarfotosLabel").html(),
                doctype,
                datosSesion[0].strNombreUsuario,
                notas,
                $("#modaltomarfotosLabel").html() +  "_" + $(this).attr('id'), 0,'');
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
//function asignaDoc() {

//    $('#F_tipoDoc').val("D001");

//    $('.campoNoEditableF').prop('disabled', true);
//    if ($('#F_tipoDoc').val() != "") {
//        $('.campoNoEditableF').prop('disabled', false);

//    };
//}

function close() {
    console.log("aaa");
}