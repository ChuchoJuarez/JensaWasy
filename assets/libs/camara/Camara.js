var $video, $canvas, $boton, $estado, $strem, $Sonido; var ArrayFiles = []
$(document).ready(function () {
    ArrayFiles = [];
    SetDialogs();
    InicializaCamara();
    $('#txtDocumento').val("D001");
    $('#txtDocumento').select2();
    $('#F_tipoDoc').val($('#txtDocumento option:selected').val());
    
    $('#selectdispositivos').select2();
});
function InicializaCamara() { 
    $('#modaltomarfotos').on('hidden.bs.modal', function () {
        if (location.protocol === 'https:') {
            $strem.getTracks().forEach(function (track) { track.stop(); })
        }
        if ($('#spamcuentafotos').html() > 0) {
            ArchivosCargados();
        }
    });
    $('[data-toggle="tooltip"]').tooltip()
    $boton = document.getElementById("captura");
    $boton.addEventListener("click", function () {
        TomarFoto();
    });
    $("#filesgaleria").change(function (e) {
        
        var files = $('#filesgaleria')[0].files;
        for (var i = 0, f; f = files[i]; i++) {
            getBase64(f, (parseInt($('#spamcuentafotos').html()) + 1));
            $('#spamcuentafotos').html((parseInt($('#spamcuentafotos').html()) + 1));
        }
    });
}
function SetDialogs() {
    $.ajax({
        url: "../../assets/libs/camara/camara.html",
        type: 'get',
        async: false,
        success: function (data) {            
            $("#contencamara").html(data);
        }
    });
}
function TomarFoto() {
    $Sonido.play();
    //Pausar reproducción
    $video.pause();
    //Obtener contexto del canvas y dibujar sobre él
    var contexto = $canvas.getContext("2d");
    $canvas.width = $video.videoWidth + 800;
    $canvas.height = $video.videoHeight + 400;
    contexto.drawImage($video, 0, 0, $canvas.width, $canvas.height);
    //var foto = $canvas.toDataURL(); //Esta es la foto, en base 64
   var foto = $canvas.toDataURL("image/jpeg",1); //Esta es la foto, en base 64
    GetFile(foto, (parseInt($('#spamcuentafotos').html()) + 1), false);
    $('#spamcuentafotos').html((parseInt($('#spamcuentafotos').html()) + 1) );
}
function getBase64(file, Num) {
    
    var reader = new FileReader();
    reader.readAsDataURL(file);
    reader.onload = function () {
        var EsFile = true;
        var exts = file.type.split('/')[1];
        var size = (file.size/1024)/1024;

         
        var ararpic =  ["JPG", "JPEG", "JPE", "PNG" ];
        if (ararpic.includes(exts.toUpperCase())) {
            EsFile = false;
            //console.log(file);
            GetFile(reader.result, Num, EsFile);
           //  imageToDataUri(reader.result, Num, EsFile);
            
      
        } else {
            
            GetFile(reader.result, Num, EsFile);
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
function GetFile(BArchivo, fotunumgral, isfile) {
    /*Cuando son Cargados de la galeria
    Se agregan en iframe para usar los bytes en base64 para la vista maximizada de lo que se ha cargado, y para usar esos mismos bytes    
    en si es un contenedor temporal de los bytes
    Cuando son fotos se usa un img como contenedor
    */
   
    var numnuevo = fotunumgral;
    var contenedor = "listpics"
    var base64encodeSrc = ' src="' + BArchivo + '"  ';
    var imghtml = "";
    if (isfile) {
         
        imghtml = '<div class="containerPic col-auto" data-toggle="confirm"' +
            ' data-id="' + numnuevo + '_' + $("#txtcontrolid").val() + '_' + $('#F_tipoDoc').val() +  '"' +
            ' id="div_' + numnuevo + '_' + $("#txtcontrolid").val() + '_' + $('#F_tipoDoc').val() +  '">' +
            '<div class="card card-body text-center border-primary" style="cursor:pointer">' +
            '<p class="lead text-info"><span class="fas fa-upload"></span> ' + numnuevo + '</p></div>' +
            ' <iframe id="' + numnuevo + '_' + $("#txtcontrolid").val() + '_' + $('#F_tipoDoc').val() +  '"' +
            '  width="25px" height="25px" style="display:none"' +
            base64encodeSrc +
            '  /> </div>';
        contenedor = "listfiles"; 
    } else {
        imghtml = '<div class="containerPic col-auto" ' +
            ' id="div_' + numnuevo + '_' + $("#txtcontrolid").val() + '_' + $('#F_tipoDoc').val() +  '">' +
            ' <img id="' + numnuevo + '_' + $("#txtcontrolid").val() + '_' + $('#F_tipoDoc').val() +  '"' +
            ' data-toggle="confirm"' +
            ' data-id="' + numnuevo + '_' + $("#txtcontrolid").val() + '_' + $('#F_tipoDoc').val() +  '"' +
            base64encodeSrc +
            ' class="img-responsive" /> </div>';
    }
    $('#' + contenedor).append(imghtml);
    $('[data-toggle="confirm"]').jConfirm({
        question: 'Eliminar Archivo',
        confirm_text: 'Si',
    }).unbind('confirm').on('confirm', function (e) {
        var btn = $(this);
        EliminarFotos(btn.data('id'))
        })

    if (location.protocol !== 'https:') {
        

    } else {
        if (!isfile) {
            $video.play();
        }
    };

    
}
function EliminarFotos(ID) {
  
    $("#div_" + ID).remove();
    fotunumgralres = $('#spamcuentafotos').html();
    $('#spamcuentafotos').html(parseInt(fotunumgralres) - 1);
}
function tieneSoporteUserMedia() {
    return !!(navigator.getUserMedia || (navigator.mozGetUserMedia || navigator.mediaDevices.getUserMedia) || navigator.webkitGetUserMedia || navigator.msGetUserMedia)
}
function _getUserMedia() {
    return (navigator.getUserMedia || (navigator.mozGetUserMedia || navigator.mediaDevices.getUserMedia) || navigator.webkitGetUserMedia || navigator.msGetUserMedia).apply(navigator, arguments);
}
function iniciarVideo(idcontrol, desc,sFactura) {
    try {
       
        if (location.protocol !== 'https:') {
            if ((location.hostname === "localhost") || (location.hostname === "127.0.0.1")) {
                mostrarVideo(idcontrol, desc, sFactura);
            } else {
                NoCamara(idcontrol, desc, sFactura);
            }
        } else {
            if (iOS()) {
                NoCamara(idcontrol, desc, sFactura);
            } else {
                mostrarVideo(idcontrol, desc, sFactura);
            }
        }

       
    } catch (e) {
        alert('iniciar camara....' + e);
    }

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

function mostrarVideo(idcontrol, desc, sFactura) {
    try {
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
                        optioni.text = "Seleccione Camara";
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

                        if (idcontrol > 0) {
                            $("#modaltomarfotosPartida").html("     Factura: " + sFactura + "  Partida: " + idcontrol  + " ");

                        };

                        

                        $("#txtcontrolid").val(idcontrol);
                        $("#txtFactura").val(sFactura);
                        var conteofoto = 0
                        DataJs = GetDataJson();
                        if (DataJs) {
                            if (Object.keys(DataJs).length > 0) {
                                conteofoto = Object.keys(DataJs).length
                            };
                        }

                        $('#spamcuentafotos').html(conteofoto); //Contador de Fotos ==CERO REINICIO==
                        $('#listpics').html("");//Se LIMPIA LISTADO DE FOTOS
                        $('#listfiles').html("");//Se limpia listado de archivos
                        document.getElementById("filesgaleria").value = "";
                        $('#modaltomarfotos').modal('show');

                    }, function (error) {
                        console.log("Permiso denegado o error: ", error);
                        $estado.innerHTML = "No se puede acceder a la cámara, o no diste permiso.";
                    });
            }
        } else {
            alert("Lo siento. Tu navegador no soporta esta característica");
        }
    } catch (e) {
        alert('iniciar camara....' + e);
    }

}
function NoCamara(idcontrol, desc, sFactura) {
   
    $('#verVideo').css('display', 'none');
    $('#selectdispositivos').attr("style", "display:none");

    $("#modaltomarfotosLabel").html(desc);
    $("#modaltomarfotosPartida").html(" ");
    if (idcontrol > 0) {
        $("#modaltomarfotosPartida").html("     Factura: " + sFactura + "  Partida: " + idcontrol + " ");

    };

    $("#txtcontrolid").val(idcontrol);
    $("#txtFactura").val(sFactura);
    var conteofoto = 0
    DataJs = GetDataJson();
    if (DataJs) {
        if (Object.keys(DataJs).length > 0) {
            conteofoto = Object.keys(DataJs).length
        };
    }

    $('#spamcuentafotos').html(conteofoto); //Contador de Fotos ==CERO REINICIO==
    $('#listpics').html("");//Se LIMPIA LISTADO DE FOTOS
    $('#listfiles').html("");//Se limpia listado de archivos
    document.getElementById("filesgaleria").value = "";
    $('#modaltomarfotos').modal('show');

}

function ArchivosCargados() {

    
    var IdIdentificador = $("#txtcontrolid").val();
    
    var NombreObjeto = $("#modaltomarfotosLabel").html();
 
    var Recorridos = ["listpics img", "listfiles iframe"]
    var ArcObject = {};
    ArcObject.ID = IdIdentificador ; //Identificador del objeto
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
            ArchivosNom.push($(this).attr('id') );
            objFilename = $(this).attr('id');
          
            tipoDoc = $(this).attr('id').split("_");
            tipoimage = $(this).attr('src').split(";")[0].split("/");

            if (tipoimage[0].split(":")[1] != "image") {
                extension = tipoimage[1]
            }

           notas = datosSesion[1].entradatipo + ": " + $("#modaltomarfotosLabel").html()

            if (tipoDoc[1] != "0") {
                partida = tipoDoc[1]
                notas += "FACTURA: " + $("#txtFactura").val() + "   PARTIDA: " + partida 
            }

         //   alert("va a sendataDigital");


            //slammovil31.digital1.UploadFileSlamSinReferencia($(this).attr('src'), objFileName, $("#txtcontrolid").val(), "D303" , datosSesion[0].strNombreUsuario, notas, "0", SucceededCallback);
            SendDataDigital($(this).attr('src'),
                $("#modaltomarfotosLabel").html() +
                "_" + $(this).attr('id') + 
                "." + extension,
                $("#modaltomarfotosLabel").html(),
                tipoDoc[2], 
                datosSesion[0].strNombreUsuario,
               notas,
                $("#modaltomarfotosLabel").html() +
                "_" + $(this).attr('id'), partida, $("#txtFactura").val());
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
    /*document.getElementById("imgtato").src = img;
    document.getElementById("canvastato").style.display = "";*/
    base_image = new Image();
    base_image.crossOrigin = "anonymous";  
    base_image.outerHTML;
    base_image.onload = function () {
        ctxs.drawImage(base_image, 0, 0, $canvas.width, $canvas.height);
        GetFile(canvas.toDataURL('image/jpeg', quality), Num, EsFile);
    }; 
    base_image.src = img;  
      var quality = 1.0;
    //document.getElementById("canvastato").style.display = "";
  
    // create an off-screen canvas
  
    // draw source image into the off-screen canvas:
    //ctx.drawImage("<img src = " + img+">", 0, 0 , $canvas.width, $canvas.height);

    // encode image to data-uri with base64 version of compressed image
   
}

//function subirDigital() {
//    foreach(Archivo Foto in ListaArchivos)
//    {
//        byte[] Binario = Convert.FromBase64String(Foto.Base64);
//        slammovil31.digital1.SubirDocumentoFotoPrevio($.trim(key), "", notas, "ENTRADA", tipo, objFileName, datosSesion[0].strNombreUsuario, partida, SucceededCallback);

//        //Aqui guardar data
//        // Cliente.UploadFileSlamSinReferencia(Binario, Foto.FileName, RefControl, "D001", "PRUEBAS", "-" + Tipo + "- REMOLQUE:" + Dt.Rows[0]["R_NUMERO"].ToString() + " PLACAS:" + Dt.Rows[0]["R_PLACAS"].ToString(), "INTERCAMBIO");
//    }
  
//}

function SendDataDigital(b64, FileName, RefControl, Tipo, User, notas, referencia2,partida,numFactura) {
    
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
    
    DataSubirFile = AjaxCallSinMSJ('POST', '../digital1.asmx/UploadFileSlamSinReferenciaB64',
        DataSend, false);
   
    if (DataSubirFile) {
        console.log(DataSubirFile);
    }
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
                ArchivoC.FileName = ArrayFiles[i].Descripcion + "_" + ArrayFiles[i].ArchivosNom[j]  + "." + ArchivoC.ContenType.split('/')[1];
                ArchivoC.Base64 = ArrayFiles[i].ArchivosBin[j].split(",")[1];
                ArchivosJson.push(ArchivoC);
            }
        }
    }
    return ArchivosJson;
}
function asignaDoc() {
   // var x = (a.options[a.selectedIndex]);
 //  var texto = ( a.options[a.selectedIndex]);

    $('#F_tipoDoc').val($('#txtDocumento option:selected').val());
        
    $('.campoNoEditableF').prop('disabled', true);
    if ($('#F_tipoDoc').val() != "") {
        $('.campoNoEditableF').prop('disabled', false);

    };
}