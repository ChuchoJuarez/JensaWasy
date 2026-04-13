<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="Transbordos.aspx.cs" Inherits="TrazabilidadJansa.app.Transbordos" %>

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
                <select id="ddlclientes" class="form-control"></select>
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3 text-left">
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
    <div class="modal fade" id="modalInciarTransbordo" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-md ">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="staticBackdropLabel">Generate Pickin Order &nbsp; </h5>
                    <button type="button" class="close" id="btncierra1" data-bs-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="container">
                        <div class="row p-1">
                            <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                <div class="row">
                                    <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                                        <input type="hidden" id="EntradaID" />
                                        <input type="hidden" id="TransID" />
                                    </div>
                                </div>

                                <div class="row p-1">
                                    <div class="col-6 col-sm-6 col-md-6 col-lg-6 col-xl-6">
                                        <label for="txtTrailer" class="form-label">Trailer</label>
                                        <select id="txtTrailer" class="form-control" onchange="BuscarDataCaja()"></select>
                                    </div>
                                    <div class="col-6 col-sm-6 col-md-6 col-lg-6 col-xl-6">
                                        <label for="txtCarrier" class="form-label">Carrier: </label>
                                        <select id="txtCarrier" class="form-control">
                                        </select>
                                    </div>
                                </div>
                                <div class="row p-1">
                                    <div class="col-6 col-sm-6 col-md-6 col-lg-6 col-xl-6">
                                        <label for="txtPlates" class="form-label">Plates</label>
                                        <input class="form-control" id="txtPlates" placeholder="Plates" type="text" />
                                    </div>
                                    <div class="col-6 col-sm-6 col-md-6 col-lg-6 col-xl-6">
                                        <label for="txtDriver" class="form-label">Driver</label>
                                        <input class="form-control" id="txtDriver" placeholder="Driver" type="text" />
                                    </div>
                                </div>
                            <div class="row p-1">
                                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                    <label for="txtSeals" class="form-label">Seals</label>
                                    <input class="form-control" id="txtSeals" placeholder="Seals" type="text" />
                                </div>
                            </div>
                            <div class="row p-1">
                                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                    <label for="txtSpecialInstructions" class="form-label">Special Instructions: </label>
                                    <textarea class="form-control" id="txtSpecialInstructions" placeholder="SpecialInstructions"></textarea>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" id="btncierra2" data-bs-dismiss="modal">Cancel</button>
                <button type="button" class="btn appFondo" id="btnGuardar" onclick="SaveAccionTransbordo()" data-toggle="tooltip" data-placement="top" title="Save" style="background-color: #0a58ca; color: #fff;">
                    <i class="fas fa-save"></i>&nbsp;Save
                </button>
            </div>
        </div>
    </div>
    <div class="modal fade" id="modaledicion" aria-hidden="true" aria-labelledby="modaledicion" tabindex="-1">
        <div class="modal-dialog modal-dialog-top modal-x">
            <div class="modal-content">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" id="exampleModalToggleLabel">New Carrier &nbsp;<b id="controlss"></b></h5>
                    </div>
                    <div class="row" style="text-align: left">
                        <div class="col-10 col-sm-10 col-md-4 col-lg-4 col-xl-12">
                            <input id="txtCarrierNew" class="form-control form-control-sm limpia campoNoEditable" placeholder="Carrier" name="txtCarrierNew" />
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-success" onclick="RegistraCarrier()"><span class="fas fa-save"></span>&nbsp;Save</button>
                    <button type="button" class="btn btn-secondary" onclick="RegistraCarrierCerrar()"><span class="fas fa-window-close"></span>&nbsp;Close</button>
                </div>
            </div>
        </div>
    </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Scripts" runat="server">
    <script src="../assets/js/transbordos.js"></script>
</asp:Content>
