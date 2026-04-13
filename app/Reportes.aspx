<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="Reportes.aspx.cs" Inherits="TrazabilidadJansa.app.Reportes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row p-1 mt-2">
        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
            <div class="col-auto">
                <label class="form-label">Please Select a Report</label>
                <select id="txtreporte" class="form-control" onchange="cargardatareport()"></select>
            </div>
        </div>
    </div>
    <div class="row p-1" id="divfiltros">
        <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3" id="divFechaInicio" style=" display:none">
            <div class="col-auto">
                <label class="control-label labelSmall"><span class="item">From:</span></label>
                <div class="input-group menubar mb-2 mr-sm-2">
                    <input id="txtFechaInicio" class="form-control input-small" readonly placeholder="Date From" />
                    <div class="input-group-append">
                        <button class="btn btn-outline-secondary appFondo" id="btnFechaInicio" type="button" data-toggle="tooltip" data-placement="top" title="Date From"><i class="far fa-calendar-alt"></i></button>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3" id="divFechaFin" style=" display:none">
            <div class="col-auto">
                <label class="control-label labelSmall"><span class="item">To:</span></label>
                <div class="input-group menubar mb-2 mr-sm-2">
                    <input id="txtFechaFin" class="form-control input-small" readonly placeholder="Date To" />
                    <div class="input-group-append">
                        <button class="btn btn-outline-secondary appFondo" id="btnFechaFin" type="button" data-toggle="tooltip" data-placement="top" title="Date To"><i class="far fa-calendar-alt"></i></button>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3" id="divClienteId" style=" display:none">
            <div class="col-auto">
                <label class="control-label labelSmall"><span class="item">Customer:</span></label>
                <select id="txtClienteId" class="form-control"></select>
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3" id="divBodegaId" style=" display:none">
            <div class="col-auto">
                <label class="control-label labelSmall"><span class="item">Warehouse:</span></label>
                <select id="txtBodegaId" class="form-control" onchange="CargarSecciones()"></select>
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-12 col-lg-2 col-xl-2" id="divSeccion" style=" display:none">
            <label class="control-label labelSmall"><span class="item">Section:</span></label>
            <select id="txtSeccionId" class="form-control" onchange="CargarRacks()">
            </select>
        </div>
        <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3" id="divRackId" style=" display:none">
            <div class="col-auto">
                <label class="control-label labelSmall"><span class="item">Rack:</span></label>
                <select id="txtRackId" class="form-control"></select>
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3" id="divPatioId" style=" display:none">
            <div class="col-auto">
                <label class="control-label labelSmall"><span class="item">Yard:</span></label>
                <select id="txtPatioId" class="form-control"></select>
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3" id="divTop" style=" display:none">
            <div class="col-auto">
                <label class="control-label labelSmall"><span class="item">Top:</span></label>
                <input type="number" class="form-control" id="txtTop" value="10" min="5" max="50" />
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-1 col-lg-1 col-xl-1" id="divPagada" style=" display:none">
            <div class="col-auto">
                <div class="form-check">
                    <input class="form-check-input" type="checkbox" value="" id="txtPagada">
                    <label class="form-check-label" for="txtPagada">
                        Paid
                    </label>
                </div>

            </div>
        </div>
    </div>
    <div class="row p-1">
        <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
            <div class="d-grid gap-2">
                <button id="btnBuscar" class="btn btn-md btn-primary " data-placement="top" data-toggle="tooltip" title="Search/Refresh"><i class="fas fa-search"></i>&nbsp;</button>
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
            <div class="d-grid gap-2">
                <button id="btnexcel" class="btn btn-md btn-success " data-placement="top" data-toggle="tooltip" title="Generate Excel"><i class="fas fa-file-excel"></i>&nbsp;</button>
            </div>
        </div>
    </div>
    <div class="row p-1">
    <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 text-left">
        <div class="table-responsive">
            <table id="tblinfo" class="table  modern-table cell-border  table-striped table-bordered  ">
                <thead id="encabezadoinfo"></thead>
                <tbody></tbody>
            </table>
        </div>
    </div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Scripts" runat="server">
    <script src="../assets/js/reportes.js"></script>
</asp:Content>
