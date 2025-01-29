
$(document).ready(() => {
    buscaCia();
   // IniciarIdioma();
});

function localStoragefn(dt) {

    return new Promise((resolve, reject) => {
        try {
            localStorage.setItem('session', JSON.stringify(dt));
            var session = localStorage.getItem('session');
            var sesion = JSON.parse(session);
            resolve(sesion);
        } catch (err) {
            console.log({
                ArchivoError: err.fileName,
                LineaError: err.lineNumber,
                MensajeError: err.message
            });
            reject();
        }
    });
};

function buscaCia() {
    try {
        consumirAjax("POST", "./services/Jensa.asmx/buscaNomCIA", "", (result) => {
            var result = JSON.parse(result);
            if (result[0].Exito === "1") {
                //$('#txtcompany').html(result[0].Descripcion);
                $(document).keydown(function (e) {
                    var code = (e.keyCode ? e.keyCode : e.which);
                    if (code == 13) {
                        login();
                    }
                });

                $("#txtUsername").focus();
               /* $('#btnlogion').on('click', function () {
                    login();
                });*/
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
function SetVersion() {
    DataResultsV = AjaxCallSinMSJ('POST', './services/Jensa.asmx/GetVersionModulo', "{" +
        " 'Modulo': 'VersionAPP'}", false);
    if (DataResultsV) {
        if (DataResultsV[0].Exito == "1") {
            $('#txtversion').html(DataResultsV[0].Descripcion);
        }
    }
}
function login() {
    if ($('#txtUsername').val().length == 0) {
        ToastBos5("Atencion", "User is required!", "warning");
        $('#txtUsername').focus();
        return;
    }
    if ($('#txtPassword').val().length == 0) {
        ToastBos5("Atencion", "Password is required!", "warning");
        $('#txtPassword').focus();
        return;
    }
    var dataJSON = {
        StrUsuarioName: $('#txtUsername').val(),
        StrPassword: $('#txtPassword').val()
    }
    var m = JSON.stringify({ datos: JSON.stringify(dataJSON) });
    consumirAjax("POST", "./services/Jensa.asmx/Login", m, (result) => {
        var result = JSON.parse(result);
        if (result == undefined) {
            ToastBos5('Atencion', 'no data to return', 'error');
            return;
        }
        console.log(result[0]);
        if (result[0].Exito ==="0") {
            swal.fire({
                title: 'Error',
                text: result[0].Descripcion,
                icon: "error",
                showConfirmButton: false,
                timer: 5000,
            });
            return;
        }
        localStoragefn(result[0])
            .then((sesion) => {
                console.log(sesion);
                var datosSesion = JSON.parse(localStorage.session);
                location.href = './app/home.aspx';
                /*if (datosSesion.strTipoLog == "U") {
                    location.href = './app/home.aspx';
                }*/
            }).catch((error) => {
                swal.fire({
                    title: 'Error',
                    html: "Can not access to sistem<br/>" + error.message,
                    icon: "error",
                    showConfirmButton: false,
                    timer: 5000,
                });
                return;
            });
    });
}
function consumirAjax(type, url, datos, callback) {

    try {
        $.ajax({
            type: type,
            contentType: "application/json",
            url: url,
            data: datos,
            crossDomain: true,
            xhrFields: {
                withCredentials: true
            }
        }).done((data) => {
            callback(data.d);
        }).fail((err) => {
            callback(err);
        }).always(function () {

        });
    } catch (err) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
};
