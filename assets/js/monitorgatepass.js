$(document).ready(function () {
    $('#pagename').html('Yard Monitor');
    $('#comentariosModal').on('hidden.bs.modal', function () {
        // Limpiar el backdrop si persiste
        $('.modal-backdrop').remove();
        // Restaurar el scroll del body
        $('body').css({
            'overflow': 'auto',
            'padding-right': '0'
        });
    });

    // Manejar la apertura del modal
    $('#comentariosModal').on('show.bs.modal', function () {
        // Asegurarse que solo hay un backdrop
        $('.modal-backdrop').not(':first').remove();
    });

    // Asignar el evento de guardar comentario
    $('#btnEnviarComentario').click(GuardarComentario);
    IniciaFechas();
    CargarListado();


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
function CargarCardsGt(DataSearch) {
    //console.log(DataSearch);
    vIn = 0;
    vUn = 0;
    vOut = 0;
    vPick = 0;
    vDel = 0;
    vOt = 0;
    if (DataSearch.length > 0) {
        $.each(DataSearch, function (i, item) {
            switch (item["Reason"]) {
                case 'Pick Up':
                    vPick++
                    break;
                case 'Delivery':
                    vDel++
                    break;
                case 'Only Truck':
                    vOt++
                    break;
            }
            if (item["Pass IN"].trim().length > 0) {
                vIn++;
            }
            if (item["Pass OUT"].trim().length > 0) {
                vOut++;
            }
            if (item["Dock"]==null || item["Dock"].trim().length == 0) {
                vUn++;
            }
        });
    }
    $("#countdel").html(vDel);
    $("#countpick").html(vPick);
    $("#counttruck").html(vOt);
    $("#countout").html(vOut);
    $("#countun").html(vUn);
    $("#countin").html(vIn);
    GraficaPatio();
}

function GraficaPatio() {
    try {
        // Limpiar gráfico anterior si existe
        if (window.odoChart instanceof Chart) {
            window.odoChart.destroy();
        }

        var params = [{
            StrFechaInicio: $('#txtFechaInicial').val(),
            StrFechaFinal: $('#txtFechaFinal').val(),
            TipoOpcion: 6,
            StrTipo: 0
        }];

        consumirAjax("POST", "../services/Jensa.asmx/MonitoPass",
            JSON.stringify({ datos: JSON.stringify(params) }),
            (result) => {
                try {
                    const respuesta = JSON.parse(result.d || result);

                    if (!respuesta || !respuesta[0]) {
                        console.error("Estructura de respuesta inesperada");
                        return;
                    }

                    const { Total = 1, Ocupado = 0 } = respuesta[0];
                    const disponible = Total - Ocupado;
                    const porcentaje = Math.round((Ocupado / Total) * 100);

                    // Función para determinar el color según el porcentaje
                    function getColorByPercentage(pct) {
                        if (pct < 20) return '#4CAF50';  // Verde
                        if (pct < 40) return '#FFEB3B';  // Amarillo
                        if (pct < 60) return '#FF9800';  // Naranja
                        if (pct < 80) return '#F44336';  // Rojo
                        return '#C62828';                // Rojo oscuro (80%+)
                    }

                    const colorOcupado = getColorByPercentage(porcentaje);
                    const colorDisponible = '#E0E0E0';  // Gris para lo disponible

                    const canvas = document.getElementById('odoChart');
                    if (!canvas) {
                        console.error("Canvas no encontrado");
                        return;
                    }

                    window.odoChart = new Chart(canvas, {
                        type: 'doughnut',
                        data: {
                            datasets: [{
                                data: [Ocupado, disponible],
                                backgroundColor: [colorOcupado, colorDisponible],
                                borderWidth: 0
                            }],
                            labels: [
                                `Unavailable (${Ocupado})`,
                                `Available (${disponible})`
                            ]
                        },
                        options: {
                            responsive: true,
                            maintainAspectRatio: false,
                            rotation: -90,
                            circumference: 180,
                            cutout: '70%',
                            plugins: {
                                legend: {
                                    position: 'bottom',
                                    labels: {
                                        usePointStyle: true,
                                        pointStyle: 'circle',
                                        padding: 20,
                                        font: {
                                            size: 12
                                        }
                                    }
                                },
                                tooltip: {
                                    callbacks: {
                                        label: (ctx) =>
                                            `${ctx.label}: ${ctx.raw} docks (${Math.round(ctx.raw / Total * 100)}%)`
                                    }
                                }
                            }
                        },
                        plugins: [{
                            id: 'textCenter',
                            beforeDraw(chart) {
                                const { ctx, chartArea: { width, height } } = chart;
                                ctx.restore();

                                // Título
                                ctx.font = 'bold 16px Arial';
                                ctx.fillStyle = '#333';
                                ctx.textAlign = 'center';
                                ctx.fillText('', width / 2, height / 2 - 30);

                                // Porcentaje (con color dinámico)
                                ctx.font = 'bold 30px Arial';
                                ctx.fillStyle = colorOcupado;
                                ctx.fillText(`${porcentaje}%`, width / 2, height / 2);

                                // Detalle
                                ctx.font = '14px Arial';
                                ctx.fillStyle = '#666';
                                ctx.fillText(`${Ocupado} of ${Total} docks`, width / 2, height / 2 + 30);

                                ctx.save();
                            }
                        }]
                    });

                } catch (error) {
                    console.error("Error procesando respuesta:", error);
                }
            },
            (error) => {
                console.error("Error AJAX:", error);
            }
        );

    } catch (error) {
        console.error("Error general:", error);
    }
}
function CargarListado() {
    ConfigTblColumns = [
        {
            "targets": [0],
            'className': 'details-control text-center',
            'orderable': false,
            'data': null,
        },
        {
            "targets": [1, 15, 16, 17, 20, 21, 22, 23, 25, 27, 28, 29, 30, 31, 32, 33, 35, 36, 38, 39, 40],
            "visible": false,
        },
        {

            "targets": [2],
            "visible": true,
            'className': 'text-center notexport',
            render: function (data, type, row, meta) {
                if (!row.Exit) {
                    return "<button type='button' class='btn btn-link' onclick='EditarGate(" + JSON.stringify(row) + ");'><span class='text-primary fw-bolder' >" + row['Pass IN'] + "</span></button>";
                } else {
                    return "<span class='text-dark fw-bolder'> " + row['Pass IN'] + "</span>";
                }
            }
        },
        {

            "targets": [41,42,43],
            "visible": true,
            'className': 'text-center notexport',
        },
        {
            "targets": [37], // Ajusta este índice según la posición real de tu columna
            "className": 'text-center notexport',
            "render": function (data, type, row, meta) {
                return `<button class="btn btn-sm btn-primary" 
                     onclick="ComentariosGT('${row.CommentPassIn}', '${row.CommentPassOut}', 
                     ${row.Comments}, ${row.CommentExitId}, 'ALL')">
                     <span class="fas fa-comments"></span>
                   </button>`;
            }
        },
        {
            "targets": [44],
            "className": 'text-center notexport',
            "render": function (data, type, row, meta) {
                if (row && row['Days in yard'] > 1) {  // ← Verifica que `row` y `Days in yard` existan
                    return `<button class="btn btn-sm btn-warning" 
                 onclick="NotificationOwner('${row.CommentPassIn || ''}',
                 ${row.ID || 0}, 
                 '${row.Carrier || ''}', ${row['Days in yard'] || 0},  '${row.Trailer || ''}')">
                 <span class="fas fa-envelope"></span>
               </button>`;
                }
                return ""; // ← Devuelve un string vacío si no cumple la condición
            }
        }

    ];

    var params = [];
    params.push({
        StrFechaInicio: $('#txtFechaInicial').val(),
        StrFechaFinal: $('#txtFechaFinal').val(),
        TipoOpcion: 1,
        StrTipo: 0
    });

    var data = { datos: JSON.stringify(params) };
    CargarTablaGenericaV4FxGatePass(JSON.stringify(data), 'tblmonen',
        '../services/Jensa.asmx/MonitoPass', ConfigTblColumns, false, true, false, 'encabezadomonen');

}
function DataGuias(ID) {
    var htmstr = '<div class="callout callout-warning">' +
        ' <h5><i class="icon fas fa-exclamation-triangle"></i> Atention!</h5>' +
        '   No Data available' +
        '   </div> ';
    try {

        var params = [];
        params.push({
            StrFechaInicio: $('#txtFechaInicial').val(),
            StrFechaFinal: $('#txtFechaFinal').val(),
            TipoOpcion: 3,
            StrTipo: ID
        });
        var data = { datos: JSON.stringify(params) };
        var dataDocs = AjaxCallSinMSJ("POST",
            "../services/Jensa.asmx/MonitoPass",
            JSON.stringify(data), false);
        if (dataDocs != undefined) {
            if (Object.keys(dataDocs).length) {
                if (dataDocs[0].Exito == "0") {
                    htmstr = '<div class="callout callout-danger">' +
                        ' <h5 class="text-danger fw-bold"><i class="icon fas fa-ban"></i> Error!</h5>' +
                        dataDocs[0].Descripcion +
                        '   </div> '
                } else {
                    htmstr = "<div class='table-responsive w-100'>"
                    htmstr += "<table class='table  modern-table cell-border w-100 table-bordered'>"
                    htmstr += "<thead>"
                    htmstr += "<tr>"
                    htmstr += "<th>Tracking</th>"
                    htmstr += "<th>HazMat</th>"
                    htmstr += "<th>Inbond</th>"
                    htmstr += "<th>OSD</th>"
                    htmstr += "</tr></thead><tbody>"
                    $.each(dataDocs, function (i, item) {
                        htmstr += "<tr>"
                        htmstr += "<td>" + item["NumGuia"] + "</td>"
                        htmstr += "<td class='text-center'>" +
                            (item["EsHazmat"]
                                ? '<i class="fas fa-exclamation-triangle text-warning"></i>'
                                : '') +
                            "</td>";
                        htmstr += "<td class='text-center'>" +
                            (item["EsInbon"]
                                ? '<i class="fas fa-exclamation-triangle text-warning"></i>'
                                : '') +
                            "</td>";
                        htmstr += "<td class='text-center'>" +
                            (item["OSD"]
                                ? '<i class="fas fa-exclamation-triangle text-warning"></i>'
                                : '') +
                            "</td>";
                        htmstr += "</tr>"
                    });
                    htmstr += "</tbody></table></div>"
                }
            }
        }
    } catch (error) {

        htmstr = '<div class="callout callout-danger">' +
            ' <h5 class="text-danger fw-bold"><i class="icon fas fa-ban"></i> Error!</h5>' +
            error.message +
            '   </div> ';
    }
    $("#tblguiasgt").html(htmstr);
    $("#modalguias").modal('show');
}
function DataDocs(ID) {
    var htmstr = '<div class="callout callout-warning">' +
        ' <h5><i class="icon fas fa-exclamation-triangle"></i> Atention!</h5>' +
        '   No Data available' +
        '   </div> ';
    try {

        var params = [];
        params.push({
            StrFechaInicio: $('#txtFechaInicial').val(),
            StrFechaFinal: $('#txtFechaFinal').val(),
            TipoOpcion: 4,
            StrTipo: ID
        });
        var data = { datos: JSON.stringify(params) };
        var dataDocs = AjaxCallSinMSJ("POST",
            "../services/Jensa.asmx/MonitoPass",
            JSON.stringify(data), false);
        if (dataDocs != undefined) {
            if (Object.keys(dataDocs).length) {
                if (dataDocs[0].Exito == "0") {
                    htmstr = '<div class="callout callout-danger">' +
                        ' <h5 class="text-danger fw-bold"><i class="icon fas fa-ban"></i> Error!</h5>' +
                        dataDocs[0].Descripcion +
                        '   </div> '
                } else {
                    htmstr = "<div class='table-responsive w-100'>"
                    htmstr += "<table class='table  modern-table cell-border w-100  table-striped table-bordered'>"
                    htmstr += "<thead>"
                    htmstr += "<tr>"
                    htmstr += "<th>Name</th>"
                    htmstr += "<th>Type</th>"
                    htmstr += "<th>Open/Download</th>"
                    htmstr += "</tr></thead><tbody>"
                    $.each(dataDocs, function (i, item) {
                        htmstr += "<tr>"
                        htmstr += "<td class='text-center'>" + item["File Name"] + "</td>"
                        htmstr += "<td class='text-center'>" + item["Tfile"] + "</td>"
                        htmstr += "<td class='text-center'><button class='btn btn-sm btn-outline-success' onclick='AbriDocumento(" + item["ID"] + ")'><span class='fas fa-file-download text-success'></span></button></td>"
                        htmstr += "</tr>"
                    });
                    htmstr += "</tbody></table></div>"
                }
            }
        }
    } catch (error) {

        htmstr = '<div class="callout callout-danger">' +
            ' <h5 class="text-danger fw-bold"><i class="icon fas fa-ban"></i> Error!</h5>' +
            error.message +
            '   </div> ';
    }
    $("#tbldocs").html(htmstr);
    $("#modalDoc").modal('show');
}
function AbriDocumento(ID) {
    $("#framedoc").attr('src', '');
    try {
        var params = [];
        params.push({
            StrFechaInicio: $('#txtFechaInicial').val(),
            StrFechaFinal: $('#txtFechaFinal').val(),
            TipoOpcion: 5,
            StrTipo: ID
        });
        var data = { datos: JSON.stringify(params) };
        var dataDocsA = AjaxCallSinMSJ("POST",
            "../services/Jensa.asmx/MonitoPass",
            JSON.stringify(data), false);
        if (dataDocsA != undefined) {
            if (Object.keys(dataDocsA).length) {
                console.log(dataDocsA)
                if (dataDocsA[0].Exito == "0") {
                    ToastBos5("Error", dataDocsA[0].Descripcion, "error");

                } else {
                    $.each(dataDocsA, function (i, item) {
                        var docb = item["FormContent"];
                        $("#framedoc").attr('src', docb);

                    });

                }


            }
        }


    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
        ToastBos5("Error", error.message, "error");
    }
    //
}
function NotificationOwner(FolioGt, GTId, CarrierName, Dias, Caja) {
    try {
        Swal.fire({
            title: 'Empty trailer notification',
            icon:'question',
            html: '<b>' + datosSesion.Nombre + '</b>,, Trailer <i>' + Caja + '</i> has been empty in the yard for <b><u>' +
                Dias + '</b></u> days. Do you want to notify the owner (<u>' + CarrierName +'</u>)?',
            allowOutsideClick: false,
            showCancelButton: true,
            confirmButtonText: `Yes`,
            showCloseButton: true
        }).then((result) => {
            if (result.isConfirmed) {
                var data = {
                    GatePassID: GTId,
                    Dias: Dias,
                };
                consumirAjax("POST", "../services/Jensa.asmx/NotificarCarrierOwner", JSON.stringify(data), (result) => {
                    if (result.status == 500) {
                        MensajeToast("ERROR", result.responseJSON.Message, 'error');
                        return;
                    }
                    var respuesta = JSON.parse(result);
                    if (respuesta.length > 0) {
                        if (respuesta[0].Exito == 1) {
                            MensajeToast("ERROR", respuesta[0].Descripcion, 'success');
                        }
                        else {
                            MensajeToast("ERROR", respuesta[0].Descripcion, 'error');
                        }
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

}
function EditarGate(row) {

    try {
        Swal.fire({
            title: "Edit",
            text: "Are you sure edit Gate pass in " + row['Pass IN'] + "?",
            allowOutsideClick: false,
            showCancelButton: true,
            confirmButtonText: `Ok`,
            showCloseButton: true
        }).then((result) => {
            if (result.isConfirmed) {
                var CadenaEncrypt = "usuario=" + datosSesion.ID +
                    "&idpass=" + row.ID;
                DataEncrypt = AjaxCallSinMSJ('POST', '../services/Jensa.asmx/ConverSh',
                    "{'Cadena':'" + CadenaEncrypt + "','Opcion':'CON' }", false);
                if (DataEncrypt) {
                    if (DataEncrypt.length > 0) {
                        if (DataEncrypt[0].Exito === "1") {
                            window.location = "../GatePass.aspx?token=" + DataEncrypt[0].Descripcion;
                        } else {
                            MensajeToast("Error!", DataEncrypt[0].Descripcion, 'error');
                        }
                    }
                }

            }
        })
    } catch (error) {
        console.log({
            MensajeError: error.message,
            Stack: error.stack
        });
    }
}
function PrintCaratula(ID, type) {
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
function formathtml(data) {
    if (data !== undefined) {
        var htmlr = '<div class="row"><div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12" >' +
            '<h3><span class="fas fa-truck"></span> Data IN</h3><div class="table-responsive w-100">';
        htmlr += '<table id = "tblinfo' + data.Id + '"class="table  modern-table w-100 cell-border" >' +
            '<thead id="encabezadoreporte' + data.Id + '">' +
            '<tr>' +
            '<th>Type</th>' +
            '<th>Trailer</th>' +
            '<th>Plates</th>' +
            '<th>Qty</th>' +
            '<th>Bundle</th>' +
            '<th>Seal</th>' +
            '<th>Print Gate Pass IN</th>' +
            '<th>Trackings</th>' +
            '<th>Docs</th>' +
            '<th>Comments</th>' +
            '</tr>' +
            '</thead>' +
            '<tbody id="bodyinfo' + data.ID + '">';
        htmlr += "<tr>" +
            '<td class="text-center">' + data.Type + '</td>' +
            '<td class="text-center">' + data.Trailer + '</td>' +
            '<td class="text-center">' + data['Trailer Plates'] + '</td>' +
            '<td class="text-center">' + data.Qty + '</td>' +
            '<td class="text-center">' + data.Bundle + '</td>' +
            '<td class="text-center">' + data.Seal + '</td>' +
            '<td class="text-center"><button type="button" class="btn btn-outline-primary" onclick="PrintCaratula(' + data.ID + ', 1);"><span class="text-primary"><i class="fas fa-print" style="font-size: 18px"></i></span></button></td>' +
            '<td class="text-center"><button type="button" class="btn btn-outline-dark" onclick="DataGuias(' + data.ID + ');"><span class="text-dark" ><i class="fas fa-clipboard-list" style="font-size: 18px"></i></span></button></td>' +
            '<td class="text-center"><button type="button" class="btn btn-outline-secondary" onclick="DataDocs(' + data.ID + ');"><span class="text-secondary" ><i class="fas fa-folder-open" ></td>' +
            '<td class="text-center"><button class="btn btn-sm btn-primary" onclick="ComentariosGT(\'' + data.CommentPassIn + '\', \'' + data.CommentPassOut + '\', ' + data.Comments + ', ' + data.CommentExitId + ', \'GT\')"><span class="fas fa-comments"></span></button></td>' 
            "</tr>";

        htmlr += '</tbody></table>';
        htmlr += ' </div></div>';
        htmlr += '<div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">' +
            '<h3 class="text-left">Data OUT <span class="fas fa-shipping-fast"></span></h3><div class="table-responsive w-100">';
        htmlr += '<table id = "tblinfo' + data.Id + '"class="table  modern-table w-100 cell-border" >' +
            '<thead id="encabezadoreporte' + data.Id + '">' +
            '<tr>' +
            '<th>Carrier</th>' +
            '<th>Status</th>' +
            '<th>Type</th>' +
            '<th>Trailer</th>' +
            '<th>Plates</th>' +         
            '<th>Truck</th>' +
            '<th>Plates</th>' +
            '<th>Seals</th>' +
            '<th>Load Order</th>' +
            '<th>Print Gate Pass OUT</th>' +
            '<th>Comments</th>' +
            '</tr>' +
            '</thead>' +
            '<tbody id="bodyinfo' + data.ID + '">';
        var str = "";
        var btnsalida = "";
        if (data['Exit']) {
            if (data['Out Status']) {
                str = "EMPTY";
            } else {
                str = "LOADED";
            }
            btnsalida = '<button type="button" class="btn btn-outline-primary" onclick="PrintCaratula(' + data.ExitID + ', 2);"><span class="text-primary"><i class="fas fa-print" style="font-size: 18px"></i></span></button>';
        } 
        htmlr += "<tr>" +
            '<td class="text-center">' + data['Out Carrier'] + '</td>' +
            '<td class="text-center">' + str + '</td>' +
            '<td class="text-center">' + data['Out Trailer Type'] + '</td>' +
            '<td class="text-center">' + data['Out Trailer']  + '</td>' +
            '<td class="text-center">' + data['Out Trailer Plates'] + '</td>' +
            '<td class="text-center">' + data['Out Truck'] + '</td>' +
            '<td class="text-center">' + data['Out Truck Plates'] + '</td>' +
            '<td class="text-center">' + data['Out Seal'] + '</td>' +
            '<td class="text-center">' + data['Load Order'] + '</td>' +
            '<td class="text-center">' + btnsalida + '</td>' +
            '<td class="text-center"><button class="btn btn-sm btn-primary" onclick="ComentariosGT(\'' + data.CommentPassIn + '\', \'' + data.CommentPassOut + '\', ' + data.Comments + ', ' + data.CommentExitId + ', \'OT\')"><span class="fas fa-comments"></span></button></td>'
            "</tr>";

        htmlr += '</tbody></table>';
        htmlr += ' </div></div></div>';
        return htmlr;
    }
    else {
        return "";
    }
}
function ComentariosGT(FolioGt, FolioOT, GTId, OUtID, Typo) {
    try {
        // Crear objeto con los datos del modal
        const modalData = {
            gtId: GTId,
            outId: OUtID,
            typo: Typo,
            folioGt: FolioGt,
            folioOt: FolioOT
        };

        // Guardar datos en el modal para uso posterior
        $('#comentariosModal').data(modalData);

        // Mostrar información en el modal
        $('#folioHeader').text(Typo === 'OT' ? 'Comments Out Pass' : 'Comments - Gate Pass');
        $('#folioGT').text(FolioGt || 'N/A');
        $('#folioOT').text(FolioOT || 'N/A');

        // Limpiar textarea
        $('#nuevoComentario').val('');

        // Cargar historial de comentarios
        var data = {
            Typo: Typo,
            Id: (Typo === 'OT' ? OUtID : GTId).toString()
        };

        consumirAjax("POST", "../services/Jensa.asmx/ComentariosGTOT", JSON.stringify(data), (result) => {
            var respuesta = JSON.parse(result);
            if (respuesta.length > 0) {
                // Pasar modalData como parámetro
                mostrarComentarios(respuesta, modalData);
            } else {
                $('#historialComentarios').html('<div class="text-center text-muted py-3">There are no comments registered.</div>');
            }

            var modal = new bootstrap.Modal(document.getElementById('comentariosModal'));
            modal.show();
        }, function (error) {
            console.error("Error AJAX:", error);
            mostrarAlerta('Error to load coments', 'error');
        });

    } catch (error) {
        console.error({
            MensajeError: error.message,
            Stack: error.stack
        });
        mostrarAlerta(error.message, 'error');
    }
}
function mostrarComentarios(comentarios, modalData) {
    // Agrupar comentarios
    const comentariosGT = comentarios.filter(c => c.Tipo === 'GT');
    const comentariosOT = comentarios.filter(c => c.Tipo === 'OT');

    let html = '<div class="chat-history-container p-3">';

    // Sección GT
    if (comentariosGT.length > 0 || modalData.typo === 'GT') {
        html += `
        <div class="comment-group mb-4">
            <div class="group-header d-flex align-items-center mb-3">
                <div class="header-icon bg-primary p-2 rounded-circle me-2">
                    <i class="fas fa-truck text-white"></i>
                </div>
                <h6 class="mb-0">Gate Pass: <strong>${modalData.folioGt || 'N/A'}</strong></h6>
            </div>
            <div class="group-comments">
        `;

        if (comentariosGT.length > 0) {
            comentariosGT.forEach(c => html += crearBurbujaComentario(c));
        } else {
            html += '<div class="text-center text-muted py-3">No hay comentarios</div>';
        }

        html += '</div></div>';
    }

    // Sección OT
    if (comentariosOT.length > 0 || modalData.typo === 'OT') {
        html += `
        <div class="comment-group mb-4">
            <div class="group-header d-flex align-items-center mb-3">
                <div class="header-icon bg-info p-2 rounded-circle me-2">
                    <i class="fas fa-shipping-fast text-white"></i>
                </div>
                <h6 class="mb-0">Out Pass: <strong>${modalData.folioOt || 'N/A'}</strong></h6>
            </div>
            <div class="group-comments">
        `;

        if (comentariosOT.length > 0) {
            comentariosOT.forEach(c => html += crearBurbujaComentario(c));
        } else {
            html += '<div class="text-center text-muted py-3">No comments</div>';
        }

        html += '</div></div>';
    }

    html += '</div>';
    $('#historialComentarios').html(html);
    $('.chat-history-container').scrollTop($('.chat-history-container')[0].scrollHeight);
}
// Función auxiliar para crear burbujas de comentario
function crearBurbujaComentario(comentario) {
    // Determinar si el comentario es del usuario actual
    const esMio = comentario.EsMio; // Asegúrate que esto venga del backend

    return `
    <div class="d-flex mb-3 ${esMio ? 'justify-content-end' : 'justify-content-start'}">
        <div class="chat-bubble ${esMio ? 'chat-bubble-right bg-primary' : 'chat-bubble-left bg-default'}">
            <div class="chat-bubble-header">
                <strong>${comentario.Nombre}</strong>
                <small class="text-muted ms-2">${comentario.Fecha}</small>
            </div>
            <div class="chat-bubble-content">
                ${comentario.Comentario}
            </div>
        </div>
    </div>
    `;
}
function GuardarComentario() {
    const modalData = $('#comentariosModal').data();
    const comentario = $('#nuevoComentario').val().trim();

    if (!comentario) {
        mostrarAlerta('Please entera a comment', 'warning');
        return;
    }

    const datos = {
        Id: 0,
        GetId: modalData.gtId,
        OutId: modalData.outId,
        Coment: comentario,
        Del: 0,
        User_ADD: datosSesion.ID,
        Typo: modalData.typo == "ALL" ? "GT" : modalData.typo,
    };

    const btn = $('#btnEnviarComentario');
    btn.prop('disabled', true).html('<i class="fas fa-spinner fa-spin me-1"></i> Sending...');

    fetch("../services/Jensa.asmx/ABMComentario", {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify({ datos: JSON.stringify(datos) })
    })
        .then(response => response.json())
        .then(result => {
            const respuesta = JSON.parse(result.d);
            if (respuesta[0].Exito === 1) {
                // Cerrar completamente el modal actual
                $('#comentariosModal').modal('hide');

                // Limpiar el backdrop manualmente
                $('.modal-backdrop').remove();

                // Restaurar el scroll del body
                $('body').css({
                    'overflow': 'auto',
                    'padding-right': '0'
                });

                // Volver a abrir el modal con los nuevos datos
                setTimeout(() => {
                    ComentariosGT(modalData.folioGt, modalData.folioOt, modalData.gtId, modalData.outId, modalData.typo);
                }, 300);

                $('#nuevoComentario').val('');
                mostrarAlerta('Comment saved successfully', 'success');
            } else {
                mostrarAlerta(respuesta[0]?.Descripcion || 'Erro to save comment', 'error');
            }
        })
        .catch(error => {
            console.error("Error:", error);
            mostrarAlerta('Error to save comment', 'error');
        })
        .finally(() => {
            btn.prop('disabled', false).html('<i class="fas fa-paper-plane me-1"></i> Enviar');
        });
}
function mostrarAlerta(mensaje, tipo) {
    MensajeToast(tipo, mensaje, tipo);
}