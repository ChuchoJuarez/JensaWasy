<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="ScanOc.aspx.cs" Inherits="TrazabilidadJansa.app.ScanOc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div>
        <div class="container-fluid">
            <div class="row p-1" >
                <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-3">Customer: &nbsp;<b id="lblcliente"></b></div>
                <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-3">Carrier: &nbsp;<b id="lbllinea"></b></div>
                <div class="col-12 col-sm-12 col-md-2 col-lg-2 col-xl-3">Trailer: &nbsp;<b id="lblcaja"></b></div>
                <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-3" id="dvCamara" style="display:none">
                    <select id="ddlDocumento" class="form-control limpiaDdl" name="ddlDocumento" style="width: 50%;"></select>
                    <button type="button" id="btnCamera" class="btn btn-outline-success btn-block" onclick="iniciarVideo($('#ddlDocumento option:selected').val(), $('#txtNoControl').val())"><span class='fa fa-camera'></span>&nbsp;Open Camera</button>
                </div>
            </div>
            <div class="row p-2">
                <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                    <label class="control-label labelSmall"><span class="fa fa-circle text-warning" id="spanvalidade"></span></label>
                    <label class="control-label labelSmall"><span class="item">Trailer #:</span></label>
                    <input id="txtcaja" class="form-control form-control-sm " placeholder="Trailer #" name="txtcaja" onchange="EscanearCaja();" />
                </div>
                <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                    <input id="txtArribo" type="hidden" class="form-control limpia" name="txtID" />
                    <label class="control-label labelSmall"><span class="item">NoPallet:</span></label>
                    <input id="txtSerialN" class="form-control form-control-sm limpia" placeholder="Pallet" name="txtSerialN" onchange="EscanearSerie();" />
                </div>
                <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4" id="dvFinish" style="display: none;">
                    <br />
                    <button type="button" class="btn btn-primary" id="btnFinish" data-toggle="tooltip" title="Save"><i class="fas fa-check-circle"></i>Finish</button>
                </div>
                <div class="col-3 col-sm-3 col-md-3 col-lg-3 col-xl-3">
                    <div class="container mt-5">
                        <div class="d-flex justify-content-center">
                            <div class="progress-circle" id="progressCircle" style="--progress: 75;">
                                <span id="progressText"></span>
                            </div>
                        </div>
                    </div>
                </div>

                <input id="F_tipoDoc" name="F_tipoDoc" type="hidden" />
            </div>
                            <div class="row p-2">
                    <div id="contenedor2" class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                        <input id="txtNoControl" type="hidden" class="form-control limpia" name="txtNoControl" />

                        <div class="row">
                            <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                <div class="table-responsive">
                                    <table id="tblMerchandise" class="table cell-border table-condensed w-100" style="width: 100%;">
                                        <thead id="encabezadoreporte"></thead>
                                        <tbody></tbody>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Scripts" runat="server">
    <script src='<%= ResolveUrl("../assets/libs/AjaxUtil-2.5.js") %>?v=<%= GetFileVersion("../assets/libs/AjaxUtil-2.5.js") %>'></script>
    <script src="../assets/js/token.js"></script>
    <script src='<%= ResolveUrl("../assets/js/EscanOC.js") %>?v=<%= GetFileVersion("../assets/js/EscanOC.js") %>'></script>
</asp:Content>
