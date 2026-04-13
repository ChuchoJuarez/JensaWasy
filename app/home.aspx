<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="home.aspx.cs" Inherits="TrazabilidadJansa.app.home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="modern-dashboard">
    <!-- Filtros superiores -->
    <div class="filter-section mb-4">
        <div class="row align-items-center">
            <div class="col-md-8">
                <div class="row">
                    <div class="col-md-3 mb-3">
                        <div class="input-group">
                            <span class="input-group-text bg-light border-end-0">From</span>
                            <input id="txtFechaInicial" class="form-control" readonly placeholder="Date From" />
                            <button class="btn btn-outline-secondary" id="btnFechaInicial" type="button">
                                <i class="far fa-calendar-alt"></i>
                            </button>
                        </div>
                    </div>
                    <div class="col-md-3 mb-3">
                        <div class="input-group">
                            <span class="input-group-text bg-light border-end-0">To</span>
                            <input id="txtFechaFinal" class="form-control" readonly placeholder="Date To" />
                            <button class="btn btn-outline-secondary" id="btnFechaFinal" type="button">
                                <i class="far fa-calendar-alt"></i>
                            </button>
                        </div>
                    </div>
                    <div class="col-md-4 mb-3">
                        <select id="ddlcliente" class="form-select">
                            <option value="">All Customers</option>
                        </select>
                    </div>
                    <div class="col-md-2 mb-3">
                        <button id="btnBuscar" class="btn btn-primary btn-modern w-100">
                            <i class="fas fa-search"></i> Search
                        </button>
                    </div>
                </div>
            </div>
            <div class="col-md-4 text-end">
                <div class="d-flex align-items-center justify-content-end">
                    <div class="form-check form-switch me-3">
                        <input class="form-check-input" type="checkbox" id="txtsinfacturar">
                        <label class="form-check-label" for="txtsinfacturar">Without invoice</label>
                    </div>
                    <div class="form-check form-switch me-3">
                        <input class="form-check-input" type="checkbox" id="txtsinstatemant">
                        <label class="form-check-label" for="txtsinstatemant">Statement due</label>
                    </div>
                    <div class="clock-display">
                        <i class="far fa-clock me-2"></i><span id="monhora"></span>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="row">
        <!-- Fila 1 -->
        <div class="col-6 col-sm-6 col-md-3 col-lg-3 col-xl-3">
            <div class="stat-card card-pre-file">
                <i class="fas fa-shopping-bag card-icon"></i>
                <div class="card-title">PRE-FILE</div>
                <div class="card-value" id="countpre">83</div>
                <div class="card-period">this year</div>
            </div>
        </div>
        
        <div class="col-6 col-sm-6 col-md-3 col-lg-3 col-xl-3">
            <div class="stat-card card-inbond">
                <i class="fas fa-exclamation-triangle card-icon"></i>
                <div class="card-title">INBOND HOUSE</div>
                <div class="card-value" id="countinb">0</div>
                <div class="card-period">this year</div>
            </div>
        </div>
        
        <div class="col-6 col-sm-6 col-md-3 col-lg-3 col-xl-3">
            <div class="stat-card card-shipper">
                <i class="fas fa-truck-pickup card-icon"></i>
                <div class="card-title">SHIPPER</div>
                <div class="card-value" id="countship">0</div>
                <div class="card-period">this year</div>
            </div>
        </div>
        
        <div class="col-6 col-sm-6 col-md-3 col-lg-3 col-xl-3">
            <div class="stat-card card-isf">
                <i class="fas fa-lock card-icon"></i>
                <div class="card-title">ISF</div>
                <div class="card-value" id="countisf">0</div>
                <div class="card-period">this year</div>
            </div>
        </div>
        
        <!-- Fila 2 -->
        <div class="col-6 col-sm-6 col-md-3 col-lg-3 col-xl-3">
            <div class="stat-card card-invoice">
                <i class="fas fa-file-invoice-dollar card-icon"></i>
                <div class="card-title">INVOICE</div>
                <div class="card-value" id="countinv">2</div>
                <div class="card-period">this year</div>
            </div>
        </div>
        
        <div class="col-6 col-sm-6 col-md-3 col-lg-3 col-xl-3">
            <div class="stat-card card-outbond">
                <i class="fas fa-exclamation card-icon"></i>
                <div class="card-title">OUTBOND HOUSE</div>
                <div class="card-value" id="countinbe">0</div>
                <div class="card-period">this year</div>
            </div>
        </div>
        
        <div class="col-6 col-sm-6 col-md-3 col-lg-3 col-xl-3">
            <div class="stat-card card-emanifest">
                <i class="fas fa-file-archive card-icon"></i>
                <div class="card-title">E-MANIFEST</div>
                <div class="card-value" id="countem">0</div>
                <div class="card-period">this year</div>
            </div>
        </div>
        
        <div class="col-6 col-sm-6 col-md-3 col-lg-3 col-xl-3">
            <div class="stat-card card-crossdock">
                <i class="fas fa-shipping-fast card-icon"></i>
                <div class="card-title">CROSS DOCK</div>
                <div class="card-value" id="countcd">0</div>
                <div class="card-period">this year</div>
            </div>
        </div>
    </div>

    <!-- Sección de Gráficos Compactos -->
    <div class="row mt-3">
        <div class="col-md-8">
            <div class="compact-chart-container">
                <canvas id="stackedChartID"></canvas>
            </div>
        </div>
        <div class="col-md-4">
            <div class="compact-chart-container">
                <canvas id="RadialChartID"></canvas>
            </div>
        </div>
    </div>


    <!-- Tabla principal -->
    <div class="row mt-4">
        <div class="col-12">
            <div class="modern-table-container">
                <div class="table-responsive">
                    <table id="tblpo" class="table modern-table">
                        <thead id="encabezadopo"></thead>
                        <tbody></tbody>
                    </table>
                </div>
            </div>
        </div>
    </div>
</div>

    <div class="modal fade" id="modalDoc">
        <div class="modal-dialog modal-xl">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Entry documents</h4>
                    <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row p-1">
                        <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6 border border-2">
                            <h4 id="EntryNolbl"></h4>
                            <div class="table-responsive" id="tbldocs"></div>
                            <div class="">
                                <div class="row p-1">
                                    <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 p-1">
                                        <select class="form-control" name="Type File" id="dlltfile">
                                            <option value="-1" selected="selected">select a Type</option>
                                            <option value="CERO">Cert of orig/decla for goods made by forced labor, etc.</option>
                                            <option value="INVO">Commercial Invoice</option>
                                            <option value="MANI">Manifest</option>
                                            <option value="EXPC">All</option>
                                        </select>
                                    </div>
                                    <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 p-1">
                                        <div class="input-group p-1">
                                            <div class="custom-file w-100">
                                                <label class="custom-file-upload w-100">
                                                    <input type="file" id='docsfiles' accept="application/pdf" />
                                                    <span class="fa fa-folder" id="idfilename"></span>Load File
                                                </label>
                                            </div>
                                        </div>
                                        <button class="btn btn-success btn-lg btn-block" id="inputGroupFileAddon02" onclick="Addfile()"><span class="fas fa-upload"></span></button>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6 shadow-lg p-3 mb-5 bg-body rounded ">
                            <iframe id="framedoc" class="w-100" style="height: 450px"></iframe>
                        </div>
                    </div>


                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
            <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
    </div>
    <div class="modal fade" id="modalDocb64">
        <div class="modal-dialog modal-xl">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Entry documents</h4>
                    <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row p-1">
                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 shadow-lg p-3 mb-5 bg-body rounded ">
                            <iframe id="framedocb64" class="w-100" style="height: 450px"></iframe>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
            <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Scripts" runat="server">
    <script src="../assets/js/home.js"></script>
</asp:Content>
