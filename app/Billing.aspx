<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="Billing.aspx.cs" Inherits="TrazabilidadJansa.app.Billing" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row p-1">
        <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3">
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
        <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3">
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
        <div class="col-12 col-sm-12 col-md-5 col-lg-5 col-xl-5">
            <div class="col-auto">
                <select id="ddlcliente" class="form-control"></select>
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-1 col-lg-1 col-xl-1">
            <div class="col-auto">
                <button id="btnBuscar" class="btn btn-md btn-primary " data-placement="top" data-toggle="tooltip" title="Search/Refresh"><i class="fas fa-search"></i>&nbsp;</button>
            </div>
        </div>

    </div>
    <h4 id="h4leyenda" style="display: none">Unbilled charges</h4>
    <div class="invoice-container">
        <!-- Filtros -->
        <div class="filter-section">
            <div class="row">
                <div class="col-md-4">
                    <input type="text" class="form-control" id="searchControl" placeholder="Search a control...">
                </div>
                <div class="col-md-4">
                    <select class="form-control" id="filterType">
                        <option value="all">All Controls</option>
                        <option value="ARRIVALS">ARRIVALS</option>
                        <option value="DISPATCHES">DISPATCHES</option>
                    </select>
                </div>
                <div class="col-md-4">
                    <button class="btn btn-primary" id="btnProcess">Process selected billing</button>
                </div>
            </div>
        </div>

        <!-- Contenedor de grupos -->
        <div class="operation-groups" id="operationGroups">
            <!-- Las operaciones se cargarán aquí dinámicamente -->
        </div>

        <!-- Resumen -->
        <div class="summary-section">
            <div class="summary-card">
                <h5>Summary Billing</h5>
                <div class="summary-content">
                    <div><span class="text-primary">Selected Controls:</span> <span id="selectedOperations">0</span></div>
                    <div><span class="text-secondary">Selected Charges:</span> <span id="selectedItems">0</span></div>
                    <div><span class="text-success">Total to Billing:</span><b class="text-success">  $</b><b class="text-success"  id="totalAmount">0.00</b></div>
                </div>
<%--                <button class="btn btn-success" id="btnGenerateInvoice">Generate Invoice</button>--%>
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Scripts" runat="server">
    <script src="../assets/js/billing.js"></script>
</asp:Content>
