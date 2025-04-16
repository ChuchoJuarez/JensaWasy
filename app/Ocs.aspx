<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="Ocs.aspx.cs" Inherits="TrazabilidadJansa.app.Ocs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div>
        <div class="row">
            <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6" id="divclient">
                <label class="control-label labelSmall" for="txtcliente"><span class="label"></span><span>Customer</span></label>
                <div class="input-group menubar w-100 ">
                    <select id="txtcliente" class="form-control w-100">
                        <option value="-1">--Select--</option>
                    </select>
                </div>
            </div>
            <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3">
                <label class="control-label labelSmall" for="txtFechaInicial"><span class="fechainicial"></span><span>Start Date:</span></label>
                <div class="input-group menubar mb-2 mr-sm-2">
                    <input id="txtFechaInicial" class="form-control input-small" readonly placeholder="Start Date" />
                    <div class="input-group-append">
                        <button class="btn btn-dark btn-rounded-right appFondo" id="btnFechaInicial" type="button" ><i class="far fa-calendar-alt"></i></button>
                    </div>
                </div>
            </div>
            <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3">
                <label class="control-label labelSmall" for="txtFechaFinal"><span class="fechafinal"></span><span>End Date:</span></label>
                <div class="input-group menubar mb-2 mr-sm-2">
                    <input id="txtFechaFinal" class="form-control input-small" readonly placeholder="End Date" />
                    <div class="input-group-append">
                        <button class="btn btn-dark btn-rounded-right appFondo" id="btnFechaFinal" type="button" ><i class="far fa-calendar-alt"></i></button>
                        &nbsp;
                        <button id="btnBuscar" class="btn btn-primary btn-rounded-right appFondo" data-placement="top" data-toggle="tooltip" title="Search"><i class="fas fa-search"></i>&nbsp;</button>
                    </div>
                </div>
            </div>
        </div>
        <div class="container-fluid">
            <div class="row">
                <div id="contenedor2" class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                    <div class="table-responsive">
                        <table id="tblDeparturesMonitor" class="table cell-border   table-striped table-bordered fs-6 ">
                            <thead id="encabezadoreporte"></thead>
                            <tbody></tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <div class="modal" tabindex="-1" id="modalinfopallet">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Pallet Detail &nbsp;&nbsp;<b id="ttpallet"></b></h5>
                </div>
                <div class="modal-body">
                    <div class="row p-1">
                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 p-1">
                            <div class="container" id="tbldetail"></div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                    <button type="button" class="btn btn-success"><i class="fas fa-check-circle"></i>&nbsp;OK</button>
                </div>
            </div>
        </div>
    </div>

    <div id="DepartureUploadDocumentmodal" style="position: relative"></div>
    <div class="modal" tabindex="-1" id="modalsetrealtime">
        <div class="modal-dialog modal-sm">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Set Real Time To Departure &nbsp;&nbsp;<b id="ttoc"></b></h5>
                </div>
                <div class="modal-body">
                    <div class="row p-1">
                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 p-1">
                            <div class="container">
                                <input id="txtocidm" type="hidden" />
                                <input id="txtbodegaim" type="hidden" />
                                <div class="row">
                                    <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 p-1">
                                        <label class="control-label labelSmall"><span class="fechainicial"></span><span>Real Departure Date:</span></label>
                                        <div class="input-group">
                                            <input id="txtFechaSalidam" class="form-control limpiaPrev campoNoEditable" placeholder="Real Departure Time" name="txtFechaSalidam" />
                                            <div class="input-group-append">
                                                <button class="btn btn-rounded-right appFondo" id="btnFechasalidam" type="button" data-toggle="tooltip" data-placement="top" title="Arrival Date"><i class="far fa-calendar-alt"></i></button>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 p-1">
                                        <label class="control-label labelSmall"><span class="fechainicial"></span><span>Real Departure Time:</span></label>
                                        <div class="input-group">
                                            <input id="txtHoraSalida" class="form-control limpiaPrev campoNoEditable" placeholder="Real Departure Time" name="txtHoraSalida" />
                                            <div class="input-group-append">
                                                <button class="btn btn-rounded-right appFondo" id="btnHoraSalida" type="button" data-toggle="tooltip" data-placement="top" title="Arrival Time"><i class="far fa-clock"></i></button>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                    <button type="button" class="btn btn-success" onclick="SetRealTime()"><i class="fas fa-check-circle"></i>&nbsp;OK</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Scripts" runat="server">
    <script src='<%= ResolveUrl("../assets/libs/AjaxUtil-2.5.js") %>?v=<%= GetFileVersion("../assets/libs/AjaxUtil-2.5.js") %>'></script>
    <script src="../assets/js/DstCamara.js"></script>
    <script src='<%= ResolveUrl("../assets/js/Ocs.js") %>?v=<%= GetFileVersion("../assets/js/Ocs.js") %>'></script>
</asp:Content>
