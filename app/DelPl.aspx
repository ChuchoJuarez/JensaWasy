<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="DelPl.aspx.cs" Inherits="TrazabilidadJansa.app.DelPl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div>
        <div class="container-fluid">
            <div class="row">
                <div id="contenedor2" class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                    <input id="txtNoControl" type="hidden" class="form-control limpia" name="txtNoControl" />
                    <div class="row">
                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                            <div class="table-responsive">
                                <table id="tblMerchandise" class="table  modern-table cell-border  table-condensed  table-striped table-bordered fs-6 ">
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
    <script src='<%= ResolveUrl("../assets/js/plDet.js") %>?v=<%= GetFileVersion("../assets/js/plDet.js") %>'></script>
</asp:Content>
