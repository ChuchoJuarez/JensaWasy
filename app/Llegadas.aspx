<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="Llegadas.aspx.cs" Inherits="TrazabilidadJansa.app.Llegadas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row p-2">
        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 text-center">
            <h3 class=" trn" data-trn-key="instruccion_reg"><b class="text-primary h3">Gate pass</b> <br />Control yard</h3>
        </div>
        <%-- <div class="col-12 col-sm-12 col-md-2 col-lg-2 col-xl-2 float-right">
                      <button id="btnCancel" type="button" class="btn btn-sm btn-danger" onclick="SweetToast()"><span class="fa fa-ban"></span>
                <span class="bold trn" data-trn-key="btnCancel_reg">Cancel</span>
            </button>
        </div>--%>
    </div>
    <div class="row p-1" id="divregistro">
        <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
            <div class="row mb-3">
                <div class="col-6 col-sm-6 col-md-12 col-lg-6 col-xl-6">
                    <div class="form-check form-switch">
                        <input class="form-check-input" type="checkbox" id="txtdirect" />
                        <label class="form-check-label trn" data-trn-key="txtdiect_reg" for="txtdirect">DIRECT</label>
                    </div>
                </div>
                <div class="col-6 col-sm-6 col-md-12 col-lg-6 col-xl-6">
                    <div class="form-check form-switch">
                        <input class="form-check-input" type="checkbox" id="txtvacia" />
                        <label class="form-check-label trn" data-trn-key="txtdiect_reg" for="txtvacia">EMPTY</label>
                    </div>
                </div>
            </div>
            <div class="row mb-3">
                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                    <label for="txtcarrier" data-trn-key="txtcarrier_reg" class="form-label trn">Carrier</label>
                    <select class="form-control" name="Linea/Carrier" required="required" id="txtcarrier">
                    </select>
                </div>
            </div>
            <div class="row mb-3">
                <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3">
                    <label for="txtnum " data-trn-key="txtnum_reg" class="form-label trn">Plates Truck</label>
                    <input type="text" class="form-control trn" data-trn-key="txtnumph_reg" name="Placas/Plates Truck" required="required" id="txtnum" placeholder="License Plates Truck" />
                </div>
                <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3">
                    <label for="txtnum " data-trn-key="txtnum_reg" class="form-label trn">Plates Trailer</label>
                    <input type="text" class="form-control trn" data-trn-key="txtnumph_reg" name="Placas/Plates Trailer" required="required" id="txtnumt" placeholder="License Plates Trailer" />
                </div>
                <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
                    <label for="txtipo" data-trn-key="txtipo_reg" class="form-label trn">Type</label>
                    <select class="form-control" name="Tipo/Type" required="required" id="txtipo">
                    </select>
                </div>
            </div>
            <div class="row mb-3">
                <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                    <label for="txtdriverlic" data-trn-key="txtdriver_lic" class="form-label trn">Driver License *</label>
                    <input type="text" class="form-control trn" name="Licencia Chofer/Driver License" required="required" data-trn-key="txtdriverph_reg" id="txtdriverlic" placeholder="Enter your License" />
                </div>
                <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                    <label for="txtdriver" data-trn-key="txtdriver_reg" class="form-label trn">Driver Name *</label>
                    <input type="text" class="form-control trn" name="Nombre Chofer/Driver Name" required="required" data-trn-key="txtdriverph_reg" id="txtdriver" placeholder="Enter your name" />
                </div>
                <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                    <label for="txtdriverph" data-trn-key="txtdriver_reg" class="form-label trn">Driver Phone *</label>
                    <input type="text" class="form-control trn" name="Tel Chofer/Driver Pho" required="required" data-trn-key="txtdriverph_reg" id="txtdriverph" placeholder="Enter your Phone" />
                </div>
            </div>
            <div class="row mb-3">
                <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
                    <label for="txtpallets" data-trn-key="txtpallets_reg" class="form-label trn">Unit Reciving</label>
                    <select class="form-control" name="Tipo/Type" required="required" id="txtptipo"></select>
                </div>
                <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
                    <label for="txtpallets" data-trn-key="txtpallets_reg" class="form-label trn">Qty</label>
                    <input type="number" class="form-control trn" min="0" name="Cantidad Tarima/Total Pallets" required="required" data-trn-key="txtpalletsph_reg" id="txtpallets" placeholder="Enter Total Qty" />
                </div>
            </div>
            <div class="row mb-3">
                <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
                    <label for="txtpatio" data-trn-key="txtpatio_reg" class="form-label trn">Yard *</label>
                    <select class="form-control" name="Patio/Yard" onchange="CargarPatios();" required="required" id="txtpatio">
                    </select>
                </div>
                <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
                    <label for="txtdock" data-trn-key="txtdock_reg" class="form-label trn">Dock *</label>
                    <select class="form-control" name="Puerta/Dock" required="required" id="txtdock">
                    </select>
                </div>
            </div>
            <div class="row p-1">
                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 text-center">
                    <div class="d-grid gap-2">
                        <button id="btnCheckin" type="button" onclick="GetPass()" class="btn btn-lg btn-primary">
                            <span class="fa fa-check"></span>
                            <span class="bold trn" data-trn-key="btnCheckin_reg">Get Pass</span>
                        </button>
                    </div>

                </div>
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
            <div class="card">
                <div class="card-header">
                    Scan every Tracking number / BL related to shipment
                </div>
                <div class="card-body">
                    <div class="mb-1">
                        <label for="txtscanbl" data-trn-key="txtscanbl_reg" class="form-label trn">Tracking No</label>
                        <input type="text" class="form-control trn" data-trn-key="txtscanph_reg" id="txtscantrack" placeholder="Scan TrackingNo / BL" />
                    </div>
                    <div class="row mb-1">
                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                            <div class="table-responsive">
                                <table class="table table-striped" id="tblguias">
                                    <thead>
                                        <tr>
                                            <th class="trn" data-trn-key="thincl_reg">Tracking</th>
                                            <th class="trn" data-trn-key="thhazmat_reg">Is HazMat</th>
                                            <th class="trn" data-trn-key="thinbond_reg">Is Inbond</th>
                                            <th class="trn" data-trn-key="thremove_reg">Remove</th>
                                        </tr>
                                    </thead>
                                    <tbody id="bodyguias"></tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row p-1">
                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                    <div class="card">
                        <div class="card-header">
                            Upload files
                        </div>
                        <div class="card-body">
                            <div class="row mb-1 border border-5 p-1">
                                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                    <div class="row p-1">
                                        <div class="col-12 col-sm-6 col-md-4 col-lg-4 col-xl-4">
                                            <select class="form-control" name="Type File" id="dlltfile">
                                            </select>
                                        </div>
                                        <div class="col-12 col-sm-6 col-md-8 col-lg-8 col-xl-8">
                                            <div class="input-group p-1">
                                                <div class="custom-file">
                                                    <%--  <input type="file" class="custom-file-input" id="docsfiles">
                                                    <label class="custom-file-label" for="docsfiles">Choose file</label>--%>
                                                    <label class="custom-file-upload">
                                                        <input type="file" id='docsfiles' />
                                                        <span class="fa fa-folder" id="idfilename"></span>Load File
                                                    </label>
                                                </div>
                                                <div class="input-group-append">
                                                    <button class=" btn btn-success input-group-text" id="inputGroupFileAddon02" onclick="Addfile()"><span class="fas fa-plus"></span></button>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="table-responsive">
                                        <table class="table table-striped" id="tblfiles">
                                            <thead>
                                                <tr>
                                                    <th class="trn" data-trn-key="thincl_reg">Type</th>
                                                    <th class="trn" data-trn-key="thhazmat_reg">File</th>
                                                    <th class="trn" data-trn-key="thhazmat_reg">Show</th>
                                                    <th class="trn" data-trn-key="thremove_reg">Remove</th>
                                                </tr>
                                            </thead>
                                            <tbody id="bodyfiles"></tbody>
                                        </table>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade" id="modaverfile" data-backdrop="static" data-keyboard="false" aria-labelledby="modadocsucix" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header bg-primary">
                    <h5 class="modal-title">Viewer files
                    </h5>
                </div>
                <div class="modal-body">
                    <div class="row p-1">
                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                            <div class="card-title" id="txtnamedoc"></div>
                        </div>
                    </div>

                    <div class="row p-1">
                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                            <div class="container">
                                <iframe id="framedoc" style="width: 100%; height: 450px"></iframe>
                            </div>

                        </div>
                    </div>

                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal"><span class="fas fa-times"></span>&nbsp;Cerrar</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Scripts" runat="server">
    <script src="../assets/js/llegadas.js"></script>
</asp:Content>
