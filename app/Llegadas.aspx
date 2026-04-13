<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="Llegadas.aspx.cs" Inherits="TrazabilidadJansa.app.Llegadas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row p-1">
        <div class="col-12 col-sm-12 col-md-5 col-lg-5 col-xl-5">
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
        <div class="col-12 col-sm-12 col-md-5 col-lg-5 col-xl-5">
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
    <div class="row">
        <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
            <div class="row">
                <div class="col-2 col-sm-2 col-md-2 col-lg-2 col-xl-2">
                    <!-- small box -->
                    <div class="small-box bg-primary">
                        <div class="inner">
                            <h3 id="countin">0</h3>
                            <p>Ins</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-file-import"></i>
                        </div>
                    </div>
                </div>
                <!-- ./col -->
                <div class="col-2 col-sm-2 col-md-2 col-lg-2 col-xl-2">
                    <!-- small box -->
                    <div class="small-box bg-warning">
                        <div class="inner">
                            <h3 id="countun">0</h3>
                            <p>Unssignaed</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-hourglass-half"></i>
                        </div>
                    </div>
                </div>
                <!-- ./col -->
                <div class="col-2 col-sm-2 col-md-2 col-lg-2 col-xl-2">
                    <!-- small box -->
                    <div class="small-box bg-success">
                        <div class="inner">
                            <h3 id="countout">0</h3>
                            <p>Outs</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-file-export"></i>
                        </div>
                    </div>
                </div>
                <div class="col-2 col-sm-2 col-md-2 col-lg-2 col-xl-2">
                    <!-- small box -->
                    <div class="small-box bg-info">
                        <div class="inner">
                            <h3 id="countdel">0</h3>
                            <p>Delivery</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-file-export"></i>
                        </div>
                    </div>
                </div>
                <div class="col-2 col-sm-2 col-md-2 col-lg-2 col-xl-2">
                    <!-- small box -->
                    <div class="small-box bg-dark">
                        <div class="inner">
                            <h3 id="countpick">0</h3>
                            <p>Pick Up</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-file-export"></i>
                        </div>
                    </div>
                </div>
                <div class="col-2 col-sm-2 col-md-2 col-lg-2 col-xl-2">
                    <!-- small box -->
                    <div class="small-box bg-light">
                        <div class="inner">
                            <h3 id="counttruck">0</h3>
                            <p>Only Truck</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-file-export"></i>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6 d-flex justify-content-center">
            <h5>Status Yard</h5>
            <div style="width: 400px; height: 150px;">
                <canvas id="odoChart"></canvas>
            </div>
        </div>
    </div>

    <div class="row">
    </div>
    <div class="row p-1">
        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 text-left">
            <%--            <h3>INS</h3>--%>
            <div class="table-responsive">
                <table id="tblmonen" class="table  modern-table cell-border  table-striped table-bordered  ">
                    <thead id="encabezadomonen"></thead>
                    <tbody></tbody>
                </table>
            </div>
        </div>
    </div>


    <div class="modal fade" id="modalDoc">
        <div class="modal-dialog modal-xl">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Gate pass documents</h4>
                    <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row p-1">
                        <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6 border border-2">
                            <h4 id="EntryNolbl"></h4>
                            <div class="table-responsive" id="tbldocs"></div>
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
    <div class="modal fade" id="modalguias" data-backdrop="static" data-keyboard="false" aria-labelledby="modadocsucix" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header bg-primary">
                    <h5 class="modal-title">Tracking Viewer 
                    </h5>
                </div>
                <div class="modal-body">
                    <div class="row p-1">
                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                            <div class="container" id="tblguiasgt">
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal"><span class="fas fa-times"></span>&nbsp;Cerrar</button>
                </div>
            </div>
        </div>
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
    <div class="modal fade" id="comentariosModal" tabindex="-1" aria-labelledby="comentariosModalLabel" aria-hidden="true">
    <div class="modal-dialog modal-lg">
        <div class="modal-content">
            <div class="modal-header bg-primary text-white">
                <h5 class="modal-title" id="comentariosModalLabel">
                    <i class="fas fa-comments me-2"></i>
                    Comments History
                </h5>
                <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
            </div>
            <div class="modal-body">
                <!-- Contenedor principal del chat -->
                <div id="historialComentarios" class="chat-history-container"></div>
                
                <!-- Área para nuevo comentario -->
                <div class="mt-3">
                    <textarea id="nuevoComentario" class="form-control" rows="3" 
                              placeholder="Enter your comments here..." maxlength="500"></textarea>
                    <div class="d-flex justify-content-between mt-2">
                        <small class="text-muted"> 500 character max</small>
                        <button id="btnEnviarComentario" class="btn btn-primary">
                            <i class="fas fa-paper-plane me-1"></i> Send
                        </button>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Scripts" runat="server">
    <script src="../assets/js/monitorgatepass.js"></script>
</asp:Content>
