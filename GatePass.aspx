<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GatePass.aspx.cs" Inherits="TrazabilidadJansa.GatePass" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
    <meta content="no-cache" http-equiv="Pragma" />
    <meta content="-1" http-equiv="Expires" />
    <meta content="no-store" http-equiv="cache-control" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Jensa Gate Pass</title>
    <link href="https://fonts.googleapis.com/icon?family=Material+Icons" rel="stylesheet" />
    <link rel="stylesheet" href="assets/libs/Bootstrap5.2/dist/css/bootstrap.min.css" integrity="sha384-xOolHFLEh07PJGoPkLv1IbcEPTNtaed2xpHsD9ESMhqIYd0nLMwNLD69Npy4HI+N" crossorigin="anonymous" />
    <link href="assets/libs/SbAdmin/css/styles.css" rel="stylesheet" />
    <link rel="stylesheet" href="assets/libs/select2/select2.min.css" type="text/css" media="all" />
    <link rel="stylesheet" href="assets/libs/DataTables-2.1.8/css/dataTables.bootstrap4.min.css" type="text/css" />
    <link rel="stylesheet" href="assets/libs/Buttons-3.2.0/css/buttons.bootstrap4.min.css" type="text/css" />
    <link rel="stylesheet" href="assets/libs/FixedColumns-5.0.4/css/fixedColumns.dataTables.min.css" type="text/css" />
    <link rel="stylesheet" href="assets/libs/Select-2.1.0/css/select.bootstrap4.min.css" type="text/css" />
    <link rel="stylesheet" href="assets/libs/fontawesome-all.min.css" type="text/css" />
    <link rel="stylesheet" href="assets/libs/sweetalert/sweetalert2.min.css" />
    <link rel="stylesheet" href="assets/libs/daterangepicker.css" type="text/css" />
    <link rel="stylesheet" href="assets/libs/Charts/Chart.css" />
    <link href="https://cdn.jsdelivr.net/gh/gitbrent/bootstrap4-toggle@3.6.1/css/bootstrap4-toggle.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="assets/libs/Responsive-3.0.3/css/responsive.bootstrap4.css" />
    <link rel="stylesheet" href="assets/libs/FixedHeader-4.0.1/css/fixedHeader.bootstrap4.min.css" type="text/css" />
    <link rel="stylesheet" href="assets/libs/camara/camara.css" />

    <link rel="stylesheet" href="assets/styles/jensa.css" type="text/css" />
    <svg xmlns="http://www.w3.org/2000/svg" style="display: none;">
        <symbol id="check-circle-fill" fill="currentColor" viewBox="0 0 16 16">
            <path d="M16 8A8 8 0 1 1 0 8a8 8 0 0 1 16 0zm-3.97-3.03a.75.75 0 0 0-1.08.022L7.477 9.417 5.384 7.323a.75.75 0 0 0-1.06 1.06L6.97 11.03a.75.75 0 0 0 1.079-.02l3.992-4.99a.75.75 0 0 0-.01-1.05z" />
        </symbol>
        <symbol id="info-fill" fill="currentColor" viewBox="0 0 16 16">
            <path d="M8 16A8 8 0 1 0 8 0a8 8 0 0 0 0 16zm.93-9.412-1 4.705c-.07.34.029.533.304.533.194 0 .487-.07.686-.246l-.088.416c-.287.346-.92.598-1.465.598-.703 0-1.002-.422-.808-1.319l.738-3.468c.064-.293.006-.399-.287-.47l-.451-.081.082-.381 2.29-.287zM8 5.5a1 1 0 1 1 0-2 1 1 0 0 1 0 2z" />
        </symbol>
        <symbol id="exclamation-triangle-fill" fill="currentColor" viewBox="0 0 16 16">
            <path d="M8.982 1.566a1.13 1.13 0 0 0-1.96 0L.165 13.233c-.457.778.091 1.767.98 1.767h13.713c.889 0 1.438-.99.98-1.767L8.982 1.566zM8 5c.535 0 .954.462.9.995l-.35 3.507a.552.552 0 0 1-1.1 0L7.1 5.995A.905.905 0 0 1 8 5zm.002 6a1 1 0 1 1 0 2 1 1 0 0 1 0-2z" />
        </symbol>
        <symbol id="chat-left-dots-fill" fill="currentColor" viewBox="0 0 16 16">
            <path d="M0 2a2 2 0 0 1 2-2h12a2 2 0 0 1 2 2v8a2 2 0 0 1-2 2H4.414a1 1 0 0 0-.707.293L.854 15.146A.5.5 0 0 1 0 14.793V2zm5 4a1 1 0 1 0-2 0 1 1 0 0 0 2 0zm4 0a1 1 0 1 0-2 0 1 1 0 0 0 2 0zm3 1a1 1 0 1 0 0-2 1 1 0 0 0 0 2z" />
        </symbol>
    </svg>
</head>
<body>
    <nav class="sb-topnav navbar navbar-expand  navcall">
        <label class="navbar-brand ps-3"><b class="text-white h3">Gate pass</b></label>
        <form class="d-none d-md-inline-block form-inline ms-auto me-0 me-md-3 my-2 my-md-0">
            <label id="monhora"></label>
        </form>
    </nav>
    <div class="container">
        <div class="row p-2">
            <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 text-center">
                <h3 class=" trn" data-trn-key="instruccion_reg">Control yard</h3>
                <input type="hidden" id="txtllegadaid" value="0" />
            </div>
        </div>
        <div class="row p-1" id="divregistro">
            <div class="align-items-center" id="cargandod" style="display: none">
                <strong class="text-primary">Loading...</strong>
                <div class="spinner-grow text-primary p-2" role="status">
                </div>
                <div class="spinner-grow text-primary p-2" role="status">
                </div>
                <div class="spinner-grow text-primary p-2" role="status">
                </div>
                <div class="spinner-grow text-primary p-2" role="status">
                </div>
            </div>
            <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12" id="divoperador">
                <div class="row mb-3">
                    <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3">
                        <input class="form-check-input" type="checkbox" id="txtvacia" style="display: none" />
                        <label class="form-check-label trn" data-trn-key="txtdiect_reg" for="txtvacia">Reason</label>
                        <select class="form-control" name="motivo" required="required" id="txtrazon" onchange="changerazon()">
                        </select>

                    </div>
                    <div class="col-12 col-sm-12 col-md-7 col-lg-7 col-xl-7">
                        <label for="txtcarrier" data-trn-key="txtcarrier_reg" class="form-label trn">Carrier</label>
                        <select class="form-control" name="Linea/Carrier" required="required" id="txtcarrier">
                        </select>
                    </div>
                    <div class="col-12 col-sm-12 col-md-2 col-lg-2 col-xl-2 d-flex align-items-end justify-content-sm-end justify-content-lx-start justify-content-lg-start mt-1">
                        <button class="btn btn-warning" id="btnnewcarrier"><span class="fa fa-plus"></span></button>
                    </div>
                </div>
                <div class="row mb-3" id="divcaja">
                    <div class="col-12 col-sm-12 col-md-6 col-lg6 col-xl-6">
                        <label for="txtnum " data-trn-key="txtnum_reg" class="form-label trn">Num Truck</label>
                        <input type="text" class="form-control trn" data-trn-key="txtnumph_reg" name="Num Truck" required="required" id="txt_num_truck" placeholder="Num Truck" />
                    </div>
                    <div class="col-12 col-sm-12 col-md-6 col-lg6 col-xl-6">
                        <label for="txtnum " data-trn-key="txtnum_reg" class="form-label trn">Plates Truck</label>
                        <input type="text" class="form-control trn" data-trn-key="txtnumph_reg" name="Placas Tractor/Plates Truck" required="required" id="txt_placas_truck" placeholder="License Plates Truck" />
                    </div>
                </div>
                <div class="row mb-3" id="divchof">
                    <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
                        <label for="txtdriverlic" data-trn-key="txtdriver_lic" class="form-label trn">Driver License *</label>
                        <div class="input-group mb-2">
                            <div class="input-group-prepend">
                                <button class="btn btn-primary" id="btnverdocs" onclick="VerFotos()"><span class="fas fa-eye"></span></button>
                                <button class="btn btn-warning" id="btncamara" onclick="FotoLicencia()"><span class="fas fa-camera"></span></button>
                            </div>
                            <input type="text" class="form-control trn" name="Licencia Chofer/Driver License" required="required" data-trn-key="txtdriverph_reg" id="txtdriverlic" placeholder="Enter your License" />
                        </div>
                    </div>
                    <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4" style="display:none">
                        <label for="txtdriver" data-trn-key="txtdriver_reg" class="form-label trn">Driver Name </label>
                        <input type="text" class="form-control trn" name="Nombre Chofer/Driver Name"  data-trn-key="txtdriverph_reg" id="txtdriver" placeholder="Enter your name" />
                    </div>
                    <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
                        <label for="txtdriverph" data-trn-key="txtdriver_reg" class="form-label trn">Driver Phone *</label>
                        <input type="text" class="form-control trn" name="Tel Chofer/Driver Pho" required="required" data-trn-key="txtdriverph_reg" id="txtdriverph" placeholder="Enter your Phone" />
                    </div>
                </div>
                <div class="row mb-3" id="divconcaja">
                    <div class="col-12 col-sm-12 col-md-2 col-lg-2 col-xl-2 align-middle">
                        <div class="form-check form-check-inline">
                            <input class="form-check-input" type="radio" name="estatuscaja" id="rdvacia" value="0" checked="checked" />
                            <label class="form-check-label" for="rdvacia">Empty</label>
                        </div>
                        <div class="form-check form-check-inline">
                            <input class="form-check-input" type="radio" name="estatuscaja" id="rdcargada" value="1" />
                            <label class="form-check-label" for="rdcargada">Loaded</label>
                        </div>
                    </div>
                    <div class="col-12 col-sm-12 col-md-5 col-lg-5 col-xl-5">
                        <label for="txtnum " data-trn-key="txtnum_reg" class="form-label trn">Num Trailer</label>
                        <input type="text" class="form-control trn" data-trn-key="txtnumph_reg" name="Num Trailer" required="required" id="txtcaja" placeholder="Num Trailer" />
                    </div>

                    <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3" style="display:none">
                        <label for="txtnum " data-trn-key="txtnum_reg" class="form-label trn" >Plates Trailer</label>
                        <input type="text" class="form-control trn" data-trn-key="txtnumph_reg" name="Placas Trailer/Plates Trailer" id="txt_placas_caja" placeholder="License Plates Trailer" />
                    </div>
                    <div class="col-12 col-sm-12 col-md-5 col-lg-5 col-xl-5">
                        <label for="txtipo" data-trn-key="txtipo_reg" class="form-label trn">Type</label>
                        <select class="form-control" name="Tipo/Type" required="required" id="txtipo">
                        </select>
                    </div>
                </div>
                <div class="row mb-3" id="divcargada">
                    <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                        <label for="txtpallets" data-trn-key="txtpallets_reg" class="form-label text-danger trn">Unit Reciving (Optional)</label>
                        <select class="form-control" name="Tipo/Type" id="txtptipo"></select>
                    </div>
                    <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                        <label for="txtpallets" data-trn-key="txtpallets_reg" class="form-label text-danger trn">Qty (Optional)</label>
                        <input type="number" class="form-control trn" value="0" min="0" name="Cantidad Tarima/Total Pallets" data-trn-key="txtpalletsph_reg" id="txtpallets" placeholder="Enter Total Qty" />
                    </div>
                    <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                        <label for="txtdock" data-trn-key="txtdock_reg" class="form-label text-danger trn">Seals (Optional)</label>
                        <input type="text" class="form-control trn" min="0" name="Sello/Seals" data-trn-key="txtpalletsph_reg" id="txtsellos" placeholder="Seals" />
                    </div>
                </div>
                <div class="row p-1">
                    <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 text-center">
                        <div class="d-grid gap-2">
                            <button id="btnCheckin" type="button" onclick="GetPass(1)" class="btn btn-lg btn-primary">
                                <span class="fa fa-check"></span>
                                <span class="bold trn" data-trn-key="btnCheckin_reg">Get Pass</span>
                            </button>
                        </div>

                    </div>
                </div>
            </div>
            <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6" id="divcodumentos" style="display: none">
                <div class="card">
                    <div class="card-header">
                        Scan every Tracking number / BL related to shipment
                    </div>
                    <div class="card-body">
                        <div class="mb-1">
                            <label for="txtscanbl" data-trn-key="txtscanbl_reg" class="form-label trn">Tracking No</label>
                            <input type="text" class="form-control trn" data-trn-key="txtscanph_reg" id="txtscantrack" placeholder="Scan TrackingNo / BL" />
                        </div>
                        <div class="row mb-1">
                            <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                <div class="table-responsive">
                                    <table class="table table-striped" id="tblguias">
                                        <thead>
                                            <tr>
                                                <th class="trn" data-trn-key="thincl_reg">Tracking</th>
                                                <th class="trn" data-trn-key="thhazmat_reg">Is HazMat</th>
                                                <th class="trn" data-trn-key="thinbond_reg">Is Inbond</th>
                                                <th class="trn" data-trn-key="thremove_reg">Remove</th>
                                            </tr>
                                        </thead>
                                        <tbody id="bodyguias"></tbody>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row p-1">
                    <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                        <div class="card">
                            <div class="card-header">
                                Upload files
                            </div>
                            <div class="card-body">
                                <div class="row mb-1 border border-5 p-1">
                                    <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                        <div class="row p-1">
                                            <div class="col-12 col-sm-6 col-md-4 col-lg-4 col-xl-4">
                                                <select class="form-control" name="Type File" id="dlltfile">
                                                </select>
                                            </div>
                                            <div class="col-12 col-sm-6 col-md-8 col-lg-8 col-xl-8">
                                                <div class="input-group p-1">
                                                    <div class="custom-file">
                                                        <label class="custom-file-upload">
                                                            <input type="file" id='docsfiles' />
                                                            <span class="fa fa-folder" id="idfilename"></span>Load File
                                                        </label>
                                                    </div>
                                                    <div class="input-group-append">
                                                        <button class=" btn btn-success input-group-text" id="inputGroupFileAddon02" onclick="Addfile()"><span class="fas fa-plus"></span></button>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="table-responsive">
                                            <table class="table table-striped" id="tblfiles">
                                                <thead>
                                                    <tr>
                                                        <th class="trn" data-trn-key="thincl_reg">Type</th>
                                                        <th class="trn" data-trn-key="thhazmat_reg">File</th>
                                                        <th class="trn" data-trn-key="thhazmat_reg">Show</th>
                                                        <th class="trn" data-trn-key="thremove_reg">Remove</th>
                                                    </tr>
                                                </thead>
                                                <tbody id="bodyfiles"></tbody>
                                            </table>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="row mb-3" id="divpatio" style="display: none">
                    <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3">
                        <label for="txtpatio" data-trn-key="txtpatio_reg" class="form-label trn">Gate Pass</label>
                        <input type="text" class="form-control trn" data-trn-key="txtpatio_reg" name="Patio/Yard" id="txtnooperacion" readonly="true" disabled="disabled" />
                    </div>
                    <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                        <label for="txtpatio" data-trn-key="txtpatio_reg" class="form-label trn">Yard *</label>
                        <select class="form-control" name="Patio/Yard" onchange="CargarPatios();" required="required" id="txtpatio">
                        </select>
                    </div>
                    <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3">
                        <label for="txtdock" data-trn-key="txtdock_reg" class="form-label trn">Dock *</label>
                        <select disabled="disabled" class="form-control" name="Puerta/Dock" onchange="setDockr()" id="txtdock">
                        </select>
                    </div>
                    <div class="col-12 col-sm-12 col-md-32 col-lg-2 col-xl-2">
                        <label for="txtdock" data-trn-key="txtdock_reg" class="form-label trn">Dock *</label>
                        <input type="text" disabled="disabled" readonly="readonly" class="form-control" id="txtdockr" />
                    </div>
                </div>
                <div class="row p-1">
                    <div class="col-4 col-sm-4 col-md-4 col-lg-4 col-xl-4 text-center">
                        <div class="d-grid gap-2">
                            <button id="btnDarDock" type="button" onclick="GetPass(2)" class="btn btn-lg btn-success">
                                <span class="fas fa-save"></span>
                                <span class="bold trn" data-trn-key="btnCheckin_reg">Save/Set Ubication</span>
                            </button>                           
                        </div>

                    </div>
                    <div class="col-4 col-sm-4 col-md-4 col-lg-4 col-xl-4 text-center oculto" id="divedi" >
                        <div class="d-grid gap-2">
                            <button id="btnEditDock" type="button" onclick="EditDock()" class="btn btn-lg btn-warning">
                                <span class="fa fa-edit"></span>
                                <span class="bold trn" data-trn-key="btnCheckin_reg">Edit</span>
                            </button>
                        </div>
                    </div>
                    <div class="col-4 col-sm-4 col-md-4 col-lg-4 col-xl-4 text-center">
                        <div class="d-grid gap-2">
                            <button id="btnreturn" type="button" onclick="ReturnMonitorYard()" class="btn btn-lg btn-secondary">
                                <span class="fas fa-undo"></span>
                                <span class="bold trn" data-trn-key="btnCheckin_reg">Return</span>
                            </button>
                        </div>

                    </div>
                </div>
            </div>
        </div>

    </div>
    <div class="modal fade" id="modaverfile" data-backdrop="static" data-keyboard="false" aria-labelledby="modadocsucix" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header bg-primary">
                    <h5 class="modal-title">Viewer files
                    </h5>
                </div>
                <div class="modal-body">
                    <div class="row p-1">
                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                            <div class="card-title" id="txtnamedoc"></div>
                        </div>
                    </div>

                    <div class="row p-1">
                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                            <div class="container">
                                <iframe id="framedoc" style="width: 100%; height: 450px"></iframe>
                            </div>

                        </div>
                    </div>

                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal"><span class="fas fa-times"></span>&nbsp;Cerrar</button>
                </div>
            </div>
        </div>
    </div>
    <div class="toast-container position-fixed top-0 end-0 p-3 ">
        <div id="liveToast" class="toast border" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header " id="encabezadomsj">
                <span id="iconnot"></span>&nbsp;
                    <strong class="me-auto" id="encabezadotaast"></strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body" id="messajetast">
            </div>
        </div>
    </div>
    <div id="panelReporteador"></div>
    <div class="modal fade" tabindex="-1" id='modalfirma'>
        <div class="modal-dialog modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Signature</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="container" id='divmodalbody'>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-success" onclick="FirmarCard()"><span class="fas fa-signature"></span>&nbsp;Firmar</button>
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade" id="ModalVistaPRevia" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" role="dialog" aria-labelledby="ModalVistaPRevia" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title"><b id="lblModalVistaPRevia"></b></h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="container" id="VisorFile">
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-warning" onclick="EdicionData()" d="btnaccionedicion"><span class="fas fa-refresh"></span>&nbsp;<span id="leyendabtn"></span></button>
                    <button type="button" class="btn btn-danger" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
        </div>

    </div>
    <div class="modal fade" id="ModalFotos" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" role="dialog" aria-labelledby="ModalVistaPRevia" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title"><b id="lbomodaldocs"></b></h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="container">
                        <div class="table-responsive" id="tblfotos"></div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-warning" onclick="EdicionData()" d="btnaccionedicion"><span class="fas fa-refresh"></span>&nbsp;<span id="leyendabtn"></span></button>
                    <button type="button" class="btn btn-danger" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
        </div>

    </div>
    <div id="contencamara"></div>
    <div id="panelmodal"></div>
    <div id="panelmodal2"></div>
    <div id="panelmodal3"></div>
    <div id="panelmodal5"></div>
    <footer class="footergt text-center">
        <div class="float-right d-none d-sm-block">
            <b>Version</b> &nbsp;<small id="txtversion">---</small>
            <strong>Copyright &copy; 2025 &nbsp;<span style="text-align: center" id="comanylbl"></span>&nbsp;<a href="#" class="fw-bold">SIJA</a>.</strong>&nbsp;<span class="trn" data-trn-key="spn_copyr">All rights reserved</span>.

        </div>
    </footer>
        <!-- #include file="app/CatalogosExpress.html" -->
</body>
<script src="assets/libs/jquery-3.3.1.min.js"></script>
<script src="assets/libs/jquery-ui.min.js"></script>
<script src="../assets/libs/Bootstrap5.2/dist/js/bootstrap.bundle.min.js" type="text/javascript"></script>
<%--<script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-Fy6S3B9q64WdZWQUiU+q4/2Lc9npb8tCaSX9FK7E8HnRr0Jz8D6OP9dO5Vg3Q9ct" crossorigin="anonymous"></script>--%>
<script src="assets/libs/SbAdmin/js/scripts.js"></script>
<script src="assets/libs/select2/select2.full.min.js"></script>
<script src="assets/libs/DataTables-2.1.8/js/dataTables.min.js"></script>
<script src="assets/libs/DataTables-2.1.8/js/dataTables.bootstrap4.min.js"></script>
<script src="assets/libs/Buttons-3.2.0/js/dataTables.buttons.js"></script>
<script src="assets/libs/JSZip-2.5.0/jszip.min.js"></script>
<script src="assets/libs/Buttons-3.2.0/js/buttons.html5.min.js"></script>
<script src="assets/libs/Buttons-3.2.0/js/buttons.bootstrap4.min.js"></script>
<script src="assets/libs/moment.min.js"></script>
<script src="assets/libs/sweetalert/sweetalert2.min.js"></script>
<script src="assets/libs/daterangepicker.js"></script>
<script src="assets/libs/Charts/Chart.js"></script>
<script src="assets/libs/tooltipconfirm/jConfirm.js"></script>
<script src="assets/libs/camara/RKtCamara.js?v=1.0.2"></script>
<script src="assets/libs/signature_pad.umd.min.js"></script>
<script src="https://code.highcharts.com/highcharts.js"></script>
<script src="assets/libs/Responsive-3.0.3/js/dataTables.responsive.min.js"></script>
<script src="assets/libs/Responsive-3.0.3/js/responsive.bootstrap4.min.js"></script>
<script src="assets/libs/FixedHeader-4.0.1/js/dataTables.fixedHeader.min.js"></script>
<script src="assets/libs/FixedHeader-4.0.1/js/fixedHeader.bootstrap4.js"></script>
<script src="assets/libs/pdfmake-0.1.36/pdfmake.min.js"></script>
<script src="assets/libs/pdfmake-0.1.36/vfs_fonts.js"></script>
<script src="assets/libs/Charts/Chart.min.js"></script>
<script src="assets/libs/filesaver/FileSaver.min.js"></script>
<script src="https://cdn.jsdelivr.net/gh/gitbrent/bootstrap4-toggle@3.6.1/js/bootstrap4-toggle.min.js"></script>
<script src="assets/libs/dict.js"></script>
<script src="assets/libs/jquery.translate.js"></script>
<script src="assets/libs/AjaxUtil-2.5.js?v=1.0.2"></script>
<script src="assets/js/llegadas.js?v=1.0.2"></script>
<script src="assets/js/catalogos.js?v=1.0.2"></script>
</html>
