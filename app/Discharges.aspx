<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="Discharges.aspx.cs" Inherits="TrazabilidadJansa.app.Discharges" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row p-1">
    <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
        <div class="col-auto">
            <div class="input-group menubar mb-2 mr-sm-2">
                <span class="input-group-text bg-light">From</span>
                <input id="txtFechaInicial" class="form-control input-small" readonly placeholder="Date From" />
                <div class="input-group-append">
                    <button class="btn btn-outline-secondary appFondo" id="btnFechaInicial" type="button" data-toggle="tooltip" data-placement="top" title="Date From"><i class="far fa-calendar-alt"></i></button>
                </div>
            </div>
        </div>
    </div>
    <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
        <div class="col-auto">
            <div class="input-group menubar mb-2 mr-sm-2">
                <span class="input-group-text bg-light">To</span>
                <input id="txtFechaFinal" class="form-control input-small" readonly placeholder="Date To" />
                <div class="input-group-append">
                    <button class="btn btn-outline-secondary appFondo" id="btnFechaFinal" type="button" data-toggle="tooltip" data-placement="top" title="Date To"><i class="far fa-calendar-alt"></i></button>
                </div>
            </div>
        </div>
    </div>
    <div class="col-12 col-sm-12 col-md-2 col-lg-2 col-xl-2 text-left">
        <div class="col-auto">
            <button id="btnBuscar" class="btn btn-md btn-primary " data-placement="top" data-toggle="tooltip" title="Search/Refresh"><i class="fas fa-search"></i>&nbsp;</button>
        </div>
    </div>
</div>
<div class="table-responsive">
    <table id="tblmonen" class="table  modern-table cell-border  table-condensed  table-striped table-bordered fs-6 ">
        <thead id="encabezadomonen"></thead>
        <tbody></tbody>
    </table>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Scripts" runat="server">
     <script src="../assets/js/descargas.js"></script>
</asp:Content>
 