<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="Packings.aspx.cs" Inherits="TrazabilidadJansa.app.Packings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3" id="divclient">
                <label class="control-label labelSmall" for="txtcliente"><span class="label"></span><span>Client</span></label>
                <div class="input-group menubar w-100 ">
                    <select id="txtcliente" class="form-control w-100" onchange="cargardatoscliente()">
                        <option value="-1">--Select--</option>
                    </select>
                </div>
            </div>
            <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3">
                <label class="control-label labelSmall" for="txtFechaInicial"><span class="fechainicial"></span><span>Start Date:</span></label>
                <div class="input-group menubar mb-2 mr-sm-2">
                    <input id="txtFechaInicial" class="form-control input-small" readonly placeholder="Start Date" />
                    <div class="input-group-append">
                        <button class="btn btn-dark  btn-rounded-right appFondo" id="btnFechaInicial" type="button" data-toggle="tooltip" data-placement="top" title="Fecha Inicial"><i class="far fa-calendar-alt"></i></button>
                    </div>
                </div>
            </div>
            <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3">
                <label class="control-label labelSmall" for="txtFechaFinal"><span class="fechafinal"></span><span>End Date:</span></label>
                <div class="input-group menubar mb-2 mr-sm-2">
                    <input id="txtFechaFinal" class="form-control input-small" readonly placeholder="End Date" />
                    <div class="input-group-append">
                        <button class="btn btn-dark btn-rounded-right appFondo" id="btnFechaFinal" type="button" data-toggle="tooltip" data-placement="top" title="Fecha Final"><i class="far fa-calendar-alt"></i></button>
                    </div>
                </div>
            </div>
            <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3 d-flex align-items-center">
                <div class="d-flex justify-content-center align-items-center gap-2 w-100">
                    <button id="btnBuscar"
                        class="btn btn-primary btn-rounded-right mr-2"
                        data-placement="top"
                        data-toggle="tooltip"
                        title="Search">
                        <i class="fas fa-search"></i>
                    </button>
                   <%-- <button id="btnConsolidar"
                        type="button"
                        class="btn btn-success">
                        <span class="fas fa-plus"></span>Generate Departure
                    </button>--%>
                </div>
            </div>
        </div>
    </div>
    <div class="table-responsive">
        <table id="tblpor" class="table  modern-table cell-border  table-condensed  table-striped table-bordered fs-6 ">
            <thead id="encabezadopor"></thead>
            <tbody></tbody>
        </table>
    </div>

    <div class="modal fade" id="modaledicion" aria-hidden="true" aria-labelledby="modaledicion" tabindex="-1">
        <div class="modal-dialog modal-dialog-centered modal-xl">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="exampleModalToggleLabel">Edit Pick List &nbsp;<b id="controlss"></b></h5>
                    <input type="hidden" value="0" id="txtbodegaid" />
                    <input type="hidden" value="0" id="txtrowid" />
                     <input type="hidden" value="0" id="txtclientid" />
                </div>
                <div class="modal-body">
                    <div class='row'>
                        <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
                            <label for="txtFreightType" class="form-label">Freight Type: </label>
                            <select class="form-control" id="selecttype">
                                <option value="1" selected="selected">Prepaid</option>
                                <option value="2">Collect</option>
                                <option value="3">Third Party</option>
                            </select>
                        </div>
                    </div>
                    <div class='row'>
                        <div class='col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4'>
                            <label for="txtReference" class="form-label">Reference</label>
                            <input id='txtReference' class='form-control form-control-sm limpia campoNoEditable' placeholder='Reference' name='txtReference' />
                        </div>
                        <div class='col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4'>
                            <label for="txtPO" class="form-label">PO Number</label>
                            <input id='txtPO' class='form-control form-control-sm limpia campoNoEditable' placeholder='PO #' name='txtPO' />
                        </div>
                        <div class='col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4'>
                            <label for="txtOrder" class="form-label">Order Number</label>
                            <input id='txtOrder' class='form-control form-control-sm limpia campoNoEditable' placeholder='Order #' name='txtOrder' />
                        </div>
                    </div>
                    <div class='row'>
                        <div class='col-12 col-sm-12 col-md-3 col-lg-3 col-xl-6'>
                            <label for="ddlCarrier" class="form-label">Carrier</label>
                            <div class='input-group'>
                                <select id='ddlCarrier' style='width: 100%' class='form-control limpiaDdl' name='ddlCarrier'>
                                </select>
                            </div>
                        </div>
                        <div class='col-12 col-sm-12 col-md-3 col-lg-3 col-xl-6'>
                            <label for="ddlCansignatario" class="form-label">Consignee</label>
                            <div class='input-group'>
                                <select id='ddlCansignatario' style='width: 100%' class='form-control limpiaDdl' name='ddlConsigna'>
                                </select>
                            </div>
                        </div>
                    </div>
                    <div class='row'>
                        <div class='col-12 col-sm-12 col-md-3 col-lg-3 col-xl-6'>
                            <label for="txtTrailer" class="form-label">Trailer</label>
                            <input id='txtTrailer' class='form-control form-control-sm limpia campoNoEditable' placeholder='Trailer #' name='txtTrailer' />
                        </div>
                        <div class='col-12 col-sm-12 col-md-3 col-lg-3 col-xl-6'>
                            <label for="txtPlates" class="form-label">Plates</label>
                            <input id='txtPlates' class='form-control form-control-sm limpia campoNoEditable' placeholder='Plates' name='txtPlates' />
                        </div>
                    </div>
                    <div class='row'>
                        <div class='col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12'>
                            <label for="txtSeal" class="form-label">Seal</label>
                            <input id='txtSeal' class='form-control form-control-sm limpia campoNoEditable' placeholder='Seal' name='txtSeal' />
                        </div>
                    </div>
                    <div class='row'>
                        <div class='col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12'>
                            <label for="txtcoment" class="form-label">Special Instructions</label>
                            <textarea id='txtcoment' class='form-control form-control-sm limpia campoNoEditable' placeholder='Special Instructions' name='txtcoment' rows='3'></textarea>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">&nbsp;Close</button>
                    <button type="button" class="btn btn-success" onclick="IrEditar()"><span class="fas fa-save"></span>&nbsp;Save</button>
                </div>
            </div>

        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Scripts" runat="server">
    <script src='<%= ResolveUrl("../assets/libs/AjaxUtil-2.5.js") %>?v=<%= GetFileVersion("../assets/libs/AjaxUtil-2.5.js") %>'></script>
    <script src='<%= ResolveUrl("../assets/js/picking.js") %>?v=<%= GetFileVersion("../assets/js/picking.js") %>'></script>
</asp:Content>
