<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="Inventario.aspx.cs" Inherits="TrazabilidadJansa.app.Inventario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row p-1">
        <div class="col-12 col-sm-12 col-md-10 col-lg-10 col-xl-10">
            <div class="col-auto">
                <select id="ddlclientes" class="form-control"></select>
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
    <script src="../assets/js/inventario.js"></script>
</asp:Content>
