<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="home.aspx.cs" Inherits="TrazabilidadJansa.app.home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row p-1">
        <div class="col-12 col-sm-12 col-md-2 col-lg-2 col-xl-2">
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
        <div class="col-12 col-sm-12 col-md-2 col-lg-2 col-xl-2">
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
        <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3">
            <div class="col-auto">
                <select id="ddlcliente" class="form-control"></select>
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3 text-left">
            <div class="col-auto">
                <div class="form-check form-check-inline">
                    <input class="form-check-input" type="checkbox" id="txtsinfacturar" value="0">
                    <label class="form-check-label" for="txtsinfacturar">Without invoice</label>
                </div>
                <div class="form-check form-check-inline">
                    <input class="form-check-input" type="checkbox" id="txtsinstatemant" value="0">
                    <label class="form-check-label" for="txtsinstatemant">Statement due</label>
                </div>
                <button id="btnBuscar" class="btn btn-md btn-primary " data-placement="top" data-toggle="tooltip" title="Search/Refresh"><i class="fas fa-search"></i>&nbsp;</button>

            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-2 col-lg-2 col-xl-2 text-right ">
            <div class="col-auto text-right">
                <h3><i class="far fa-clock"></i>&nbsp;<span id="monhora" class="fs-3" style="font-size: x-large;"></span></h3>
            </div>
        </div>
    </div>
    <div class="row p-1 align-content-end">
        <div class="col-12 col-sm-12 col-md-5 col-lg-5 col-xl-5 p-1">
            <div class="input-group">
                <div class="input-group-text">
                    <div class="form-check-inline">
                        <input class="form-check-input" type="radio" name="tipobusqueda" id="porentry" checked="checked" value="entry">
                        <label class="form-check-label" for="porentry">Entry Number</label>
                    </div>
                    <div class="form-check form-check-inline">
                        <input class="form-check-input" type="radio" name="tipobusqueda" id="portrafico" value="traffic">
                        <label class="form-check-label" for="portrafico">Traffic</label>
                    </div>
                </div>
                <input type="text" class="form-control" style="font-size:large" id="txtsearchdata" aria-describedby="BusquedaXDato">
                <button class="btn btn-dark" onclick="CargarListado(2);" id="btnBusquedaXDato">
                    <span class="fas fa-search-plus"></span>
                </button>
            </div>
        </div>

    </div>
    <div class="row p-1">
        <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6 border border-2">

            <div class="row">
                <div class="col-3 col-sm-3 col-md-3 col-lg-3 col-xl-3">
                    <!-- small box -->
                    <div class="small-box bg-info">
                        <div class="inner">
                            <h3 id="countpre">0</h3>
                            <p>Pre-File</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-shopping-bag"></i>
                        </div>
                    </div>
                </div>
                <!-- ./col -->
                <div class="col-3 col-sm-3 col-md-3 col-lg-3 col-xl-3">
                    <!-- small box -->
                    <div class="small-box bg-danger">
                        <div class="inner">
                            <h3 id="countinb">0</h3>
                            <p>Inbond House</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-exclamation-triangle"></i>
                        </div>
                    </div>
                </div>
                <!-- ./col -->
                <div class="col-3 col-sm-3 col-md-3 col-lg-3 col-xl-3">
                    <!-- small box -->
                    <div class="small-box bg-warning">
                        <div class="inner">
                            <h3 id="countship">0</h3>
                            <p>Shipper</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-truck-pickup"></i>
                        </div>
                    </div>
                </div>
                <div class="col-3 col-sm-3 col-md-3 col-lg-3 col-xl-3">
                    <!-- small box -->
                    <div class="small-box bg-primary">
                        <div class="inner">
                            <h3 id="countisf">0</h3>
                            <p>ISF</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-lock"></i>
                        </div>
                    </div>
                </div>
                <!-- ./col -->
            </div>

            <div class="row">
                <div class="col-3 col-sm-3 col-md-3 col-lg-3 col-xl-3">
                    <!-- small box -->
                    <div class="small-box bg-success">
                        <div class="inner">
                            <h3 id="countinv">0</h3>
                            <p>Invoice</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-file-invoice-dollar"></i>
                        </div>
                    </div>
                </div>
                <!-- ./col -->
                <div class="col-3 col-sm-3 col-md-3 col-lg-3 col-xl-3">
                    <!-- small box -->
                    <div class="small-box bg-secondary">
                        <div class="inner">
                            <h3 id="countinbe">0</h3>
                            <p>Outbond House</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-exclamation"></i>
                        </div>
                    </div>
                </div>
                <div class="col-3 col-sm-3 col-md-3 col-lg-3 col-xl-3">
                    <!-- small box -->
                    <div class="small-box bg-dark">
                        <div class="inner">
                            <h3 id="countem">0</h3>
                            <p>E-Manifest</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-file-archive"></i>
                        </div>
                    </div>
                </div>
                <!-- ./col -->
                <div class="col-3 col-sm-3 col-md-3 col-lg-3 col-xl-3">
                    <!-- small box -->
                    <div class="small-box bg-light">
                        <div class="inner">
                            <h3 id="countcd">0</h3>
                            <p>Cross Dock</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-shipping-fast"></i>
                        </div>
                    </div>
                </div>

                <!-- ./col -->
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
            <div class="chart-container table-responsive" style="overflow-x: auto; max-height: 250px;">
                <canvas id="stackedChartID"></canvas>
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-2 col-lg-2 col-xl-2">
            <div class="chart-container table-responsive">
                <div class="chart-container table-responsive">
                    <canvas id="RadialChartID"></canvas>
                </div>
            </div>
        </div>
    </div>


    <div class="table-responsive">
        <table id="tblpo" class="table cell-border  table-condensed  table-striped table-bordered fs-6 ">
            <thead id="encabezadopo"></thead>
            <tbody></tbody>
        </table>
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
