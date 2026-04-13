<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="ScanGenerate.aspx.cs" Inherits="TrazabilidadJansa.app.ScanGenerate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div>
        <div class="container-fluid">
            <div class="row">
                <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4" id="dvpallet" style="display: none;">
                    <div class="row">
                        <div class="col-4">
                            <label class="control-label labelSmall"><span class="item">Pallet/Bundle:</span></label>
                            <input id="txtpallet" class="form-control form-control-sm limpia" readonly="readonly" name="txtpallet" />
                        </div>
                        <div class="col-2">
                            <br />
                            <button type="button" class="btn btn-dark bg-primary" id="btnOpenPallet"
                                data-toggle="tooltip" title="Open Pallet" onclick="OpenClosePallet(1)">
                                <i class="fas fa-clipboard-list"></i>&nbsp;Open</button>
                        </div>
                        <div class="col-2">
                            <br />
                            <button type="button" class="btn btn-success" id="btnFinishPallet"
                                data-toggle="tooltip" title="Close Pallet" onclick="OpenClosePallet(0)">
                                <i class="fas fa-clipboard-check"></i>&nbsp;Close</button>
                        </div>
                    </div>
                </div>
                <div class="col-12 col-sm-12 col-md-2 col-lg-2 col-xl-2" id="dvtxtparte">
                    <input id="txtArribo" type="hidden" class="form-control limpia" name="txtID" />
                    <label class="control-label labelSmall" is="partNumberScan"><span class="item" id="partNumberScanSpan">Part Number:</span></label>
                    <label class="control-label labelSmall" id="laredoColdIdScan" hidden><span class="item">Scan Here:</span></label>
                    <input id="txtSerialN" class="form-control form-control-sm limpia" placeholder="" name="txtSerialN" onchange="EscanearSerie(this);" />
                </div>


                <div class="col-12 col-sm-12 col-md-1 col-lg-1 col-xl-1" id="dvFinish" style="display: none;">
                    <br />
                    <button type="button" class="btn btn-primary" id="btnFinish" data-toggle="tooltip" title="Save"><i class="fas fa-check-circle"></i>&nbsp;Finish</button>
                </div>
            </div>
            <br />
            <div class="row">
                <div id="contenedor2" class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                    <input id="txtNoControl" type="hidden" class="form-control limpia" name="txtNoControl" />
                    <div class="row">
                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                            <div class="table-responsive">
                                <table id="tblMerchandise" class="table  modern-table cell-border  table-sm table-reflow table-condensed" style="width: 100%;">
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
    <script src='<%= ResolveUrl("../assets/js/Scaneos.js") %>?v=<%= GetFileVersion("../assets/js/picking.js") %>'></script>
</asp:Content>
