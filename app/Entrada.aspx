<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="Entrada.aspx.cs" Inherits="TrazabilidadJansa.app.Entrada" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div>
        <div class="container-fluid">
            <div class="row">
                <div id="contenedor2" class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                    <input id="txtNoControl" type="hidden" class="form-control limpia" name="txtNoControl" />
                    <div>
                        <nav>
                            <div class="nav nav-tabs " id="nav-tab" role="tablist">
                                <button class="nav-link active" id="nav-entry-tab" data-toggle="tab" data-target="#nav-entry" type="button" role="tab" aria-controls="nav-entry" aria-selected="true">ENTRY</button>
                                <button class="nav-link" id="nav-entryDetail-tab" data-toggle="tab" data-target="#nav-entryDetail" type="button" role="tab" aria-controls="nav-entryDetail" aria-selected="true" style="">DETAILS</button>
                                <button class="nav-link" id="nav-fotos-tab" data-toggle="tab" data-target="#nav-fotos" type="button" role="tab" aria-controls="nav-fotos" aria-selected="false" style="">PICTURES</button>
                                <button class="nav-link" id="nav-labels-tab" data-toggle="tab" data-target="#nav-labels" type="button" role="tab" aria-controls="nav-labels" aria-selected="false" style="">PRINTABLES</button>
                                <button class="nav-link" id="nav-Incident-tab" data-toggle="tab" data-target="#nav-Incident" type="button" role="tab" aria-controls="nav-Incident" aria-selected="false" style="">INCIDENT</button>
                            </div>
                        </nav>
                    </div>
                    <div class="tab-content" id="nav-tabContent">
                        <div class="tab-pane fade show active" id="nav-entry" role="tabpanel" aria-labelledby="nav-entry-tab">
                            <div class="card">
                                <div class="card-body">
                                    <div class="row" id="rowConnectionSlamNet" style="display: none">
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-4" style="padding-bottom: 5px">
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-4" style="padding-bottom: 5px;" id="rowddlReferenceNet">
                                            <div class="input-group">
                                                <label class="control-label labelSmall"><span class="item" style="color: #008822">Reference Net: </span></label>
                                                <div class="input-group">
                                                    <select id="ddlReferenceNet" style="width: 100%;" class="form-control limpiaDdl" name="txtReferenceNet">
                                                        <option value="-1">--Select Reference--</option>
                                                    </select>
                                                </div>

                                            </div>
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3" style="padding-bottom: 5px;" id="rowbtnTraerDatosNet">
                                            <div class="input-group-append">
                                                <button class="btn btn-rounded-right appFondo" id="btnTraerDatosNet" type="button" data-toggle="tooltip" data-placement="top" title="Get Data" style="background-color: green"><i class="fas fa-search"></i></button>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">

                                        <div class="col-12 col-sm-12 col-md-12 col-lg-3 col-xl-5">
                                            <div class="input-group">
                                                <label class="control-label labelSmall"><span class="item" style="color: red">*</span><span class="item">Warehouse: </span></label>
                                                <div class="input-group">
                                                    <select id="ddlOficina" style="width: 100%" class="form-control limpiaDdl" name="ddlOficina"></select>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                            <label class="control-label labelSmall"><span class="fechainicial"></span><span>Arrival Date:</span></label>
                                            <div class="input-group">
                                                <input id="txtFechaEnt" class="form-control limpiaPrev campoNoEditable" placeholder="Arrival" name="txtFechaEnt" />
                                                <div class="input-group-append">
                                                    <button class="btn btn-rounded-right appFondo" id="btnFechaEnt" type="button" data-toggle="tooltip" data-placement="top" title="Arrival Date"><i class="far fa-calendar-alt"></i></button>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                            <label class="control-label labelSmall"><span class="fechainicial"></span><span>Arrival Time:</span></label>
                                            <div class="input-group">
                                                <input id="txtHoraEnt" class="form-control limpiaPrev campoNoEditable" placeholder="Arrival Time Entrada" name="txtHoraEnt" />
                                                <div class="input-group-append">
                                                    <button class="btn btn-rounded-right appFondo" id="btnHoraEnt" type="button" data-toggle="tooltip" data-placement="top" title="Arrival Time"><i class="far fa-clock"></i></button>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-5">
                                            <label class="control-label labelSmall"><span class="item" style="color: red">*</span><span class="item">Customer:</span></label>
                                            <%-- <input id="txtCliente" class="form-control form-control-sm limpia" placeholder="Customer" name="txtCliente" />--%>
                                            <select id="txtClienteCombo" class="form-control" onchange="DatosClientes()">
                                                <option value="-1">--Select Customer--</option>
                                            </select>
                                            <input id="txtClienteID" type="hidden" class="form-control limpia" name="txtClienteID" />
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                            <label class="control-label labelSmall"><span class="item">BL:</span></label>
                                            <input id="txtBL" class="form-control form-control-sm limpia" placeholder="BL (25 characters)" name="txtBL" />
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                            <label class="control-label labelSmall"><span class="item">Invoice:</span></label>
                                            <input id="txtFactura" class="form-control form-control-sm limpia" placeholder="Invoice (35 characters)" name="txtFactura" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-5" style="display: none;">
                                            <label class="control-label labelSmall"><span class="item">Vendor:</span></label>
                                            <input id="txtVendedor" class="form-control form-control-sm limpia" placeholder="Vendor" name="txtVendedor" />
                                            <input id="txtVendedorID" type="hidden" class="form-control limpia" name="txtVendedorID" />
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-4">
                                            <label class="control-label labelSmall"><span class="item" style="color: red">*</span><span class="item">Carrier:</span></label>
                                            <div class="input-group">
                                                <select id="ddlLinea" style="width: 100%" class="form-control limpiaDdl" name="ddlLinea"></select>
                                            </div>
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-1">
                                            <br />
                                            <button class="btn btn-rounded-right appFondo" id="btnAddCarrier" type="button" data-toggle="tooltip" data-placement="top" title="Add Carrier"><i class="fas fa-plus"></i></button>

                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                            <label class="control-label labelSmall"><span class="item">Customer Reference/Pedimento:</span></label>
                                            <input id="txtReferencia" class="form-control form-control-sm limpia" placeholder=" Customer Reference/Pedimento (25 characters)" name="txtReferencia" />
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                            <label class="control-label labelSmall"><span class="item">Entry:</span></label>
                                            <input id="txtEntrada" class="form-control form-control-sm limpia" placeholder="Entry (25 characters)" name="txtEntrada" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <%--<div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-4">
                                            <label class="control-label labelSmall"><span class="item">Carrier:</span></label>
                                            <div class="input-group">
                                                <select id="ddlLinea" style="width: 100%" class="form-control limpiaDdl" name="ddlLinea"></select>
                                            </div>
                                        </div>   --%>
                                        <%--<div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-1">
                                            <br />
                                            <button class="btn btn-rounded-right appFondo" id="btnAddCarrier" type="button" data-toggle="tooltip" data-placement="top" title="Add Carrier"><i class="fas fa-plus"></i></button>
                                        </div>--%>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                            <label class="control-label labelSmall"><span class="item" style="color: red">*</span><span class="item">Total Bundles:</span></label>
                                            <input type="text" id="txtTotalTarimas" class="form-control form-control-sm limpiaPrev campoNoEditable" placeholder="Total Pallets" name="totalTarimas" />
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-3 col-xl-3">
                                            <div class="input-group">
                                                <label class="control-label labelSmall"><span class="item" style="color: red">*</span><span class="item">Unit:</span></label>
                                                <div class="input-group">
                                                    <select id="ddlUnidadg" style="width: 100%" class="form-control limpiaDdl" name="ddlUnidadg"></select>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-1 col-xl-1">
                                            <div class="input-group">
                                                <label class="control-label labelSmall"><span class="item">Status:</span></label>
                                                <div class="input-group">
                                                    <select id="ddlestatus" style="width: 100%" class="form-control limpiaDdl" name="ddlestatus">
                                                        <option value="1" selected>Normal</option>
                                                        <option value="2">Urgent</option>
                                                    </select>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-1 col-xl-1">
                                            <br />
                                            <input type="checkbox" class="custom-control-input limpiaCheck" name="checkEnTransito" id="checkEnTransito">
                                            <label class="custom-control-label" for="checkEnTransito">In Transit</label>
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3" id="trailer1">
                                            <label class="control-label labelSmall"><span class="item" style="color: red">*</span><span class="item">Trailer:</span></label>
                                            <input id="txtCaja" class="form-control form-control-sm limpia" placeholder="Trailer (10 characters)" name="txtCaja" />
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3" id="trailerNippon">
                                            <label class="control-label labelSmall"><span class="item" style="color: red">*</span><span class="item" id="lblTrailerNippon">Trailer List:</span></label>
                                            <div class="input-group mb-3">
                                                <input id="txtTrailerNippon" class="form-control form-control-sm limpia" placeholder="Trailer List (10 characters)" name="txtTrailerNippon" />
                                                <button class="btn btn-rounded-right appFondo" id="btnAddtrailerNippon" type="button" data-toggle="tooltip" data-placement="top" title="Add"><i class="fas fa-plus"></i></button>
                                                <button class="btn btn-rounded-right btn-secondary" id="btnOpenCollapseNippon" data-toggle="collapse" data-target="#tblTrailerNippon" type="button" data-toggle="tooltip" data-placement="top" title="View"><i class="fas fa-eye"></i></button>
                                            </div>
                                            <div class="collapse" id="tblTrailerNippon">
                                                <ul class="list-group" id="listTrailerNippon">
                                                </ul>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-4">
                                            <label class="control-label labelSmall"><span class="item">Seals:</span></label>
                                            <input id="txtSellos" class="form-control form-control-sm limpia" placeholder="Seals (50 characters)" name="txtSellos" />

                                        </div>
                                    </div>

                                    <div class="row" id="rowNippon">
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                            <label class="control-label labelSmall"><span class="item">FTZ:</span></label>
                                            <input id="txtFTZNippon" class="form-control form-control-sm limpia" placeholder="FTZ (10 characters)" name="txtFTZNippon" maxlength="10" />
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                            <label class="control-label labelSmall"><span class="item">Weight:</span></label>
                                            <input id="txtBundleWeight" class="form-control form-control-sm limpia" placeholder="Weight (10 characters)" name="txtBundleWeight" maxlength="10" />
                                        </div>
                                    </div>


                                    <div class="row">
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-4">
                                            <label class="control-label labelSmall"><span class="item">OrderNumber:</span></label>
                                            <input id="txtNumeroOrden" class="form-control form-control-sm limpia" placeholder="Order Number (30 characters)" name="txtNumeroOrden" />
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-4">
                                            <label class="control-label labelSmall"><span class="item" style="color: red">*</span><span class="item" id="lblPackingList"></span></label>
                                            <div class="input-group mb-3">
                                                <input id="txtPackingList" class="form-control form-control-sm limpia" placeholder="Packing List (30 characters)" name="txtPackingList" />
                                                <button class="btn btn-rounded-right appFondo" id="btnAddpack" type="button" data-toggle="tooltip" data-placement="top" title="Add"><i class="fas fa-plus"></i></button>
                                                <button class="btn btn-rounded-right btn-secondary" id="btnOpenCollapse" data-toggle="collapse" data-target="#tblpcklist" type="button" data-toggle="tooltip" data-placement="top" title="View"><i class="fas fa-eye"></i></button>
                                                <button class="btn btn-rounded-right btn-danger" id="btnEditpcklist" data-toggle="collapse" data-target="#tblpcklist" type="button" data-toggle="tooltip" data-placement="top" title="Delete"><i class="fas fa-lock"></i></button>
                                            </div>
                                            <div class="collapse" id="tblpcklist">
                                                <ul class="list-group" id="listpcklist">
                                                </ul>
                                            </div>

                                        </div>

                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                            <label class="control-label labelSmall"><span class="item" id="lblPONumber"></span></label>
                                            <input id="txtPO" class="form-control form-control-sm limpia" placeholder="PO Number (40 characters)" name="txtPO" />
                                        </div>
                                    </div>
                                    <div class="row" id="MexusSeccion">
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                            <label class="control-label labelSmall"><span class="item">Ranchos:</span></label>
                                            <div class="input-group">
                                                <select id="ddlRanchosMexus" style="width: 100%" class="form-control limpiaDdl" name="ddlRanchosMexus">
                                                    <option value="-1" selected>-- Select --</option>
                                                    <option value="OL">OL</option>
                                                    <option value="DM">DM</option>
                                                </select>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-11">
                                            <label class="control-label labelSmall"><span class="item">Comments:</span></label>
                                            <textarea class="form-control obsGral rounded-0" id="txtComentarios" rows="3" name="txtCommentarios"></textarea>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-12 col-sm-6 col-md-6 col-lg-6 col-xl-6">
                                            <label class="control-label labelSmall"><span class="item"></span></label>
                                            <div class="input-group-append">
                                                <button type="button" class="btn appFondo" id="btnGuardar" data-toggle="tooltip" data-placement="top" title="Save"><i class="fas fa-save"></i>&nbsp;Save</button>
                                                <button id="btnCargos" class="btn btn-rounded-right btn-warning" type="button" onclick="CargarModalCargos()" data-toggle="tooltip" data-placement="top" title="Add Charges"><i class="fas fa-donate"></i></button>
                                                <button type="button" class="btn appFondoUpload" id="btnUploadHessen" data-toggle="tooltip" data-placement="top" title="Upload"><i class='fa fa-upload'></i></button>
                                            </div>
                                        </div>
                                        <div class="col-6 col-sm-6 col-md-6 col-lg-6 col-xl-6" style="text-align: end; display: none" id="divNotificacion">
                                            <label class="control-label labelSmall"><span class="item"></span></label>
                                            <div class="input-group-append">
                                                <button type="button" class="btn appFondoQR" id="btnNotificacion" data-toggle="tooltip" data-placement="top" title="Send Notification"><i class="fas fa-paper-plane"></i>&nbsp;Send Notification</button>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="card-footer">
                                </div>
                            </div>
                        </div>
                        <div class="tab-pane fade" id="nav-entryDetail" role="tabpanel" aria-labelledby="nav-entryDetail-tab">
                            <div class="card">
                                <div class="card-body">
                                    <div class="row p-1">
                                        <div class="col-12 col-sm-12 col-md-4 col-4 col-xl-4">
                                            <label class="control-label labelSmall"><span class="item" style="color: red">*</span><span class="item">Customer:</span></label>
                                            <label class="control-label labelSmall"><span class="item" id="lblPackingList2"></span></label>
                                            <select id="txtpacklist" class="form-control" onchange="CargarTblMercancia()">
                                                <option value="-1" selected>-- Select -- </option>
                                            </select>
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-4 col-4 col-xl-4" id="divScanNippon">
                                            <label class="control-label labelSmall"><span class="item"></span></label>
                                            <br />
                                            <button type="button" class="btn appFondoQR" id="btnScan" data-toggle="tooltip" data-placement="top" title="Scan"><i class="fas fa-qrcode"></i></button>
                                        </div>
                                        <div class="col-1 col-sm-1 col-md-1 col-1 col-xl-1" id="divTarimaConsecutivoHessen" style="display: none">
                                            <label class="control-label labelSmall"><span class="item">T-</span></label>
                                            <input id="txtTarimaConsecutivo" type="number" class="form-control limpia" min="1" max="99" value="1" name="txtTarimaConsecutivo" />
                                        </div>


                                        <div class="col-12 col-sm-12 col-md-1 col-1 col-xl-1" id="LaredoScanEntryDetail">
                                            <label class="control-label labelSmall"><span class="item">Scanner Input:</span></label>
                                            <br />
                                            <input id="txtLaredoEntryDetailScan" readonly class="form-control form-control-sm limpia" placeholder="Click & Scan Here" name="txtLaredoEntryDetailScan" onchange="laredoEntryDetailScan(this)" />
                                        </div>

                                        <div class="col-12 col-sm-12 col-md-1 col-1 col-xl-1" id="LaredoScanEntryDetailFlag">
                                            <input type="checkbox" class="custom-control-input limpiaCheck" name="checkStaging" id="checkStaging" onclick="stagingChangeHandler()">
                                            <label class="custom-control-label" for="checkStaging">Auto Stage</label>
                                        </div>


                                    </div>


                                    <div class="row">

                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                            <label class="control-label labelSmall"><span class="item" style="color: red">*</span><span class="item">Customer:</span></label>
                                            <label class="control-label labelSmall"><span class="item">Supplier Part:</span></label>
                                            <!--  <input id="txtPartNum" class="form-control form-control-sm limpia" placeholder="Part" name="txtPartNum" />-->
                                            <select id="txtPartNum" class="form-control" onchange="CargarDatos()">
                                                <option value="-1">--Select Part--</option>
                                            </select>
                                            <label id="txtDescripcion" class="labelSmall text-success"></label>
                                            <!-- <input id="txtDescripcion" type="text" readonly="readonly" class="form-control limpia" name="txtDescripcion" />-->
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-1" hidden>
                                            <br />
                                            <button class="btn btn-rounded-right appFondo" id="btnAddPart" type="button" data-toggle="tooltip" data-placement="top" title="Add Part"><i class="fas fa-plus"></i></button>
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                            <label class="control-label labelSmall"><span class="item">Customer Part:</span></label>
                                            <input readonly id="txtPartNumP" class="form-control form-control-sm limpia" placeholder="# Part" name="txtPartNumP" />
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                            <label class="control-label labelSmall"><span class="item" id="lblSerial"></span></label>
                                            <input id="txtIDReg" type="hidden" class="form-control limpia" name="txtIDReg" />
                                            <input id="txtSerie" class="form-control form-control-sm limpia" placeholder="Serial" onchange="ObtieneSerialParte();" name="txtSerie" />
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                            <label class="control-label labelSmall"><span class="item" id="lblReferenceNumber"></span></label>
                                            <input id="txtGuia" class="form-control form-control-sm limpia" placeholder="Reference Number" name="txtGuia" />
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2" id="divMexus2">
                                            <label class="control-label labelSmall"><span class="item">Categoria:</span></label>
                                            <div class="input-group">
                                                <select id="ddlCategoriaMexus" style="width: 100%" class="form-control limpiaDdl" name="ddlCategoriaMexus">
                                                    <option value="-1" selected>-- Select --</option>
                                                    <option value="Organico">Organico</option>
                                                    <option value="Convencional">Convencional</option>
                                                </select>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-1 col-xl-1">
                                            <label class="control-label labelSmall"><span class="item">Quantity:</span></label>
                                            <input type="text" id="txtCantidad" class="form-control form-control-sm limpiaPrev campoNoEditable" placeholder="Quantity" name="txtCantidad" />
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-12 col-lg-1 col-xl-1">
                                            <div class="input-group">
                                                <label class="control-label labelSmall"><span class="item">Unit:</span></label>
                                                <div class="input-group">
                                                    <select id="ddlUnidad" style="width: 100%" class="form-control limpiaDdl" name="ddlUnidad" onchange="validaQuantity();"></select>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-1 col-xl-2">
                                            <label class="control-label labelSmall"><span class="item">Total Weight (LBS):</span></label>
                                            <input type="number" id="txtPeso" class="form-control form-control-sm limpiaPrev campoNoEditable" placeholder="Total Weight (LBS)" name="txtPeso" onchange="conversionPeso()" />
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-1 col-xl-2">
                                            <label class="control-label labelSmall"><span class="item">Total Weight (KGS):</span></label>
                                            <input type="number" id="txtPesoKG" class="form-control form-control-sm limpiaPrev campoNoEditable" placeholder="Total Weight (KGS)" name="txtPeso" onchange="conversionPesoKG()" />
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                            <label class="control-label labelSmall"><span class="item">Quantity/Bundle:</span></label>
                                            <input type="text" id="txtCantidadb" class="form-control form-control-sm limpiaPrev campoNoEditable" placeholder="Quantity" name="txtCantidad" />
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-12 col-lg-2 col-xl-2">
                                            <div class="input-group">
                                                <label class="control-label labelSmall"><span class="item">Unit/Bundle:</span></label>
                                                <div class="input-group">
                                                    <select id="ddlUnidadb" style="width: 100%" class="form-control limpiaDdl" name="ddlUnidadb"></select>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-12 col-lg-3 col-xl-2" id="divExpirationDate">
                                            <div class="input-group">
                                                <label class="control-label labelSmall"><span class="fechaExpiration"></span><span>Expiration Date:</span></label>
                                                <div class="input-group">
                                                    <input id="txtFechaExpiration" class="form-control limpiaPrev campoNoEditable" placeholder="Expiration" name="txtFechaExpiration" />
                                                    <div class="input-group-append">
                                                        <button class="btn btn-rounded-right appFondo" id="btnFechaExpiration" type="button" data-toggle="tooltip" data-placement="top" title="Expiration Date"><i class="far fa-calendar-alt"></i></button>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-12 col-sm-12 col-md-12 col-lg-3 col-xl-3">
                                            <%--<div class="input-group">--%>
                                            <label class="control-label labelSmall"><span class="item">Section:</span></label>
                                            <input id="txtSeccionID" type="hidden" class="form-control limpia" name="txtSeccionID" />
                                            <%--  <input id="txtSeccion" class="form-control form-control-sm limpia" placeholder="Section" onchange="validaSeccion3();" name="txtSeccion" style="display:none" />--%>
                                            <select id="txtSeccionCombo" class="form-control" onchange="validaSeccion()" style="display: none" hidden>
                                                <option value="-1">--Select Section--</option>
                                            </select>
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-12 col-lg-3 col-xl-2">
                                            <label class="control-label labelSmall"><span class="item">Rack:</span></label>
                                            <input readonly id="txtRack" class="form-control form-control-sm limpiaPrev campoNoEditable" placeholder="Rack" name="txtRack" />
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-1 col-xl-1">
                                            <br />
                                            <input type="checkbox" class="custom-control-input limpiaCheck" name="checkDamage" id="checkDamage">
                                            <label class="custom-control-label" for="checkDamage">Damage</label>
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-1 col-xl-1">
                                            <br />
                                            <input type="checkbox" class="custom-control-input limpiaCheck" name="checkHazmat" id="checkHazmat" onclick="hazmatChangeHandler()">
                                            <label class="custom-control-label" for="checkHazmat">Hazmat</label>
                                        </div>

                                        <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2" id="NipponHazmatCode">
                                            <label class="control-label labelSmall">Hazmat Code</label>

                                            <input id="txtHazmatCode" class="form-control form-control-sm limpia" placeholder="Hazmat Code" name="txtHazmatDetail" />

                                        </div>
                                    </div>
                                    <div class="row" id="laredo-cold">
                                        <div class="row">
                                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                                <label class="control-label labelSmall"><span class="item">Withheld Amount:</span></label>
                                                <input type="number" id="txtCantidadRetenida" class="form-control form-control-sm limpiaPrev campoNoEditable" placeholder="Cantidad Retenida" value="0" name="txtCantidadRetenida" />

                                            </div>
                                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-4">
                                                <label class="control-label labelSmall"><span class="item">Withholding Code:</span></label>
                                                <div class="input-group">
                                                    <input id="txtCodigoRetencionInputId" type="hidden" class="form-control limpia" name="txtCodigoRetencionInputId" />
                                                    <select id="txtCodigoRetencion" style="width: 100%" class="form-control limpiaDdl" name="codigoRentencion">
                                                        <option value="-1">--Select Section--</option>
                                                    </select>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                                <label class="control-label labelSmall"><span class="fechainicial"></span><span>Date Pack:</span></label>
                                                <div class="input-group">
                                                    <input id="txtFechaPack" class="form-control limpiaPrev campoNoEditable" placeholder="Fecha Pack" name="txtFecha_pack" />
                                                    <div class="input-group-append">
                                                        <button class="btn btn-rounded-right appFondo" id="btnFecha_pack" type="button" data-toggle="tooltip" data-placement="top" title="fecha_pack"><i class="far fa-calendar-alt"></i></button>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                                <label class="control-label labelSmall"><span class="fechainicial"></span><span>Slaughter Date:</span></label>
                                                <div class="input-group">
                                                    <input id="txtSlaughter" class="form-control limpiaPrev campoNoEditable" placeholder="Slaughter" name="txtSlaughter" />
                                                    <div class="input-group-append">
                                                        <button class="btn btn-rounded-right appFondo" id="btnSlaughter" type="button" data-toggle="tooltip" data-placement="top" title="slaugther"><i class="far fa-calendar-alt"></i></button>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                                <label class="control-label labelSmall"><span class="item">Temperature:</span></label>
                                                <input id="txtTemperature" class="form-control form-control-sm limpia" maxlength="10" placeholder="Temperature (10 characters)" name="temperature" />
                                            </div>
                                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                                <label class="control-label labelSmall"><span class="item">Lot:</span></label>
                                                <input id="txtLote" class="form-control form-control-sm limpia" maxlength="20" placeholder="Lote (characters 20)" name="lote" />
                                            </div>
                                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2" hidden>
                                                <label class="control-label labelSmall"><span class="item">Pallet Lot:</span></label>
                                                <input id="txtLoteTarima" class="form-control form-control-sm limpia" maxlength="20" value="" name="lote-tarima" disabled />
                                            </div>
                                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                                <label class="control-label labelSmall"><span class="item">Customer Lot:</span></label>
                                                <input id="txtLoteCliente" class="form-control form-control-sm limpia" maxlength="20" placeholder="Lote Cliente (20 characters)" name="lote-cliente" />
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                                <label class="control-label labelSmall"><span class="item">Duplicate Detail:</span></label>
                                                <input type="number" id="txtMultiplyEntry" class="form-control form-control-sm limpiaPrev campoNoEditable" placeholder="Multiply Packing list detail" value="0" name="txtMultiplyEntry" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row-p-3">
                                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 p-1 text-end">
                                            <button type="button" class="btn btn-lg appFondo" id="btnLimpiar" data-toggle="tooltip" data-placement="top" title="Clear"><i class="fas fa-eraser"></i></button>
                                            <button type="button" class="btn btn-lg btn-success" id="btnAgregarItem" data-toggle="tooltip" data-placement="top" title="Add Item"><i class="fas fa-save"></i></button>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="row">
                                        <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-12">
                                            <table id="tblMerchandise" class="table cell-border  table-responsive  table-sm table-reflow table-condensed" style="width: 100%;">
                                                <thead id="encabezadoreporte"></thead>
                                                <tbody></tbody>
                                            </table>
                                        </div>
                                    </div>
                                </div>
                                <div class="card-footer">
                                </div>
                            </div>
                        </div>
                        <div class="tab-pane fade" id="nav-fotos" role="tabpanel" aria-labelledby="nav-fotos-tab">
                            <div class="card">
                                <div class="card-body">
                                    <div class="row p-1">
                                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                            <div class="row">
                                                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                                    <label class="control-label labelLarge"><span class="item" id="spanItemFotos"></span></label>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                                    <label class="control-label labelSmall"><span class="item">Document:</span></label>
                                                    <div class="input-group">
                                                        <select id="ddlDocumento" style="width: 100%" class="form-control limpiaDdl" name="ddlDocumento"></select>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row p-2">
                                                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                                    <button type="button" id="btnCamera" class="btn btn-outline-success btn-block" onclick="inciarVideo($('#ddlDocumento option:selected').val(), $('#txtNoControl').val())"><span class='fa fa-camera'></span>&nbsp;Open Camera</button>
                                                    <button style="display: none;" type="button" class="btn appFondo" id="btnSaveDocument" data-toggle="tooltip" data-placement="top" title="Save"><i class="fas fa-save"></i>&nbsp;Save</button>
                                                </div>
                                            </div>
                                            <div class="row p-2">
                                                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                                    <div class="container" id="datacargada"></div>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                                    <input id="F_key" name="F_key" type="hidden" />
                                                    <input id="F_tipoDoc" name="F_tipoDoc" type="hidden" />
                                                    <input id="F_partida" name="F_partida" type="hidden" />
                                                    <input type="file" class="campoNoEditableF" id="fUpload" multiple />
                                                    <div id="file-list"></div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-8 col-lg-8 col-xl-8" style="display: none">
                                            <iframe class="w-100" id="iframeref" style="height: 350px"></iframe>
                                        </div>
                                    </div>

                                </div>
                                <div class="card-footer">
                                </div>
                            </div>
                        </div>
                        <div id="nav-labels" class="tab-pane fade" role="tabpanel" aria-labelledby="nav-labels-tab">
                            <div class="card">
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-12 col-sm-6 col-md-3 col-lg-3 col-xl-3">
                                            <label class="control-label labelSmall"><span class="item">Report:</span></label>
                                            <div class="input-group">
                                                <select id="ddlReportes" style="width: 100%" class="form-control limpiaDdl" name="ddlReportes" onchange="CargaPalletPacking()">
                                                    <option value="pallet">Label Bundles</option>
                                                    <option value="Series">Label Series</option>
                                                </select>
                                            </div>

                                            <div class="row p-2" style="display: none" id="divseries">
                                                <div class="col-12">
                                                    <label class="control-label labelSmall"><span class="item" id="lblPackingList3"></span></label>
                                                    <div class="input-group">
                                                        <select id="ddlPallet" style="width: 100%" class="form-control limpiaDdl" name="ddlPallet">
                                                            <option value="0">--ALL--</option>
                                                        </select>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row p-2" id="divbultos">
                                                <label class="control-label labelSmall"><span class="item">Range:</span></label>
                                                <div class="col-6">
                                                    <div class="input-group input-group-sm mb-3">
                                                        <span class="input-group-text" id="inputGroup-sizing-sm">From</span>
                                                        <input type="text" id="txtdesdebulto" value="1" class="form-control" />
                                                    </div>
                                                </div>
                                                <div class="col-6">
                                                    <div class="input-group input-group-sm mb-3">
                                                        <span class="input-group-text" id="inputGroup-sizing-sm2">To</span>
                                                        <input type="text" id="txthastabulto" value="1" class="form-control" />
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row p-2" id="divConsecutivo" style="border-style: solid; color: cornflowerblue;">
                                                <label class="control-label labelSmall"><span class="item">Consecutive:</span></label>
                                                <div class="col-6">
                                                    <div class="input-group input-group-sm mb-3">
                                                        <span class="input-group-text" id="idConsecutivoBultosI">Initial</span>
                                                        <input type="text" id="txtConsecutivoBultos" value="1" class="form-control" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-sm-6 col-md-3 col-lg-3 col-xl-4">
                                            <label class="control-label labelSmall"><span class="item"></span></label>
                                            <div class="input-group-append">
                                                <button type="button" class="btn btn-secondary" id="btnPrint" data-toggle="tooltip" data-placement="top" title="Generate Report" onclick="ImprimeEtiquetas()"><i class="fas fa-print"></i>&nbsp;Print</button>
                                                <button type="button" class="btn btn-primary" id="btnPrint2" data-toggle="tooltip" data-placement="top" title="Generate Report" onclick="ImprimeEtiquetas2()"><i class="fas fa-print"></i>&nbsp;Print 2</button>
                                                <button type="button" class="btn btn-primary" id="btnPrintCaratulaSerie" data-toggle="tooltip" data-placement="top" title="Print Master Skid Number Label" onclick="ImprimeCaratulaSerie()"><i class="fas fa-folder"></i>&nbsp;Print Master Label </button>
                                            </div>
                                        </div>
                                        <div class="col-12 col-sm-6 col-md-3 col-lg-3 col-xl-4">
                                            <button type="button" class="btn btn-secondary" id="btnPrintCaratula" data-toggle="tooltip" data-placement="top" title="Generate Report" onclick="ImprimeEtiquetaCaratula()"><i class="fas fa-print"></i>&nbsp;Print Cover Label </button>
                                        </div>
                                        <div class="col-12 col-sm-6 col-md-3 col-lg-3 col-xl-4">
                                            <button type="button" class="btn btn-primary" id="btnPrintCaratulaExp" data-toggle="tooltip" data-placement="top" title="Generate Report" onclick="ImprimeEtiquetaCaratulaExpediente()"><i class="fas fa-folder"></i>&nbsp;Print Record Label </button>
                                        </div>

                                    </div>

                                </div>
                            </div>
                        </div>
                        <div id="nav-Incident" class="tab-pane fade" role="tabpanel" aria-labelledby="nav-Incident-tab">
                            <div class="card">
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-4 col-sm-4 col-md-1 col-lg-1 col-xl-1">
                                            <span class="input-group-text">ID:</span>
                                            <input type="text" class="form-control" id="txtIncidenciaID" readonly="readonly" disabled="disabled" />
                                        </div>
                                        <div class="col-4 col-sm-4 col-md-3 col-lg-3 col-xl-3">
                                            <span class="input-group-text">CEDIS:</span>
                                            <input type="text" class="form-control" id="txtIncidenciaCEDIS" />
                                        </div>
                                        <div class="col-4 col-sm-4 col-md-4 col-lg-4 col-xl-4">
                                            <span class="input-group-text">P.O:</span>
                                            <input type="text" class="form-control" id="txtIncidenciaPO" />
                                        </div>
                                        <div class="col-4 col-sm-4 col-md-4 col-lg-4 col-xl-4">
                                            <span class="input-group-text">Driver:</span>
                                            <input type="text" class="form-control" id="txtIncidenciaDriver" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-4 col-sm-4 col-md-4 col-lg-4 col-xl-4">
                                            <span class="input-group-text">Delivery:</span>
                                            <input type="text" class="form-control" id="txtIncidenciaDelivery" />
                                        </div>
                                        <div class="col-4 col-sm-4 col-md-4 col-lg-4 col-xl-4">
                                            <span class="input-group-text">Plates Truck:</span>
                                            <input type="text" class="form-control" id="txtIncidenciaPlacasTractor" />
                                        </div>
                                        <div class="col-4 col-sm-4 col-md-4 col-lg-4 col-xl-4">
                                            <span class="input-group-text">Plates Trailer:</span>
                                            <input type="text" class="form-control" id="txtIncidenciaPlacasRemolque" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                            <span class="input-group-text">During the unloading process, incidents were detected, which are detailed below: </span>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-2 col-sm-2 col-md-2 col-lg-2 col-xl-2">
                                            <span class="input-group-text"># Part (Code):</span>
                                            <input type="text" class="form-control" id="txtIncidenciaParte" onchange="getIncidenciaDescripcionParte()" />
                                        </div>
                                        <div class="col-3 col-sm-3 col-md-3 col-lg-3 col-xl-3">
                                            <span class="input-group-text">Description:</span>
                                            <input type="text" class="form-control" id="txtIncidenciaDescripcion" />
                                        </div>
                                        <div class="col-1 col-sm-1 col-md-1 col-lg-1 col-xl-1">
                                            <span class="input-group-text">Qty:</span>
                                            <input type="text" class="form-control" id="txtIncidenciaCantidad" />
                                        </div>
                                        <div class="col-2 col-sm-2 col-md-2 col-lg-2 col-xl-2">
                                            <span class="input-group-text">Incident Type:</span>
                                            <select class="form-control" name="TipoIncidencia" id="txtIncidenciaTipo" onchange="getIncidenciaTipos()">
                                                <option id="-1">-- Select --</option>
                                                <option id="Product Incidents">Product Incidents</option>
                                                <option id="Quality Incidents">Quality Incidents</option>
                                                <option id="Transportation Incidents">Transportation Incidents</option>
                                                <option id="Other Incidents">Other Incidents</option>
                                            </select>
                                        </div>
                                        <div class="col-3 col-sm-3 col-md-3 col-lg-3 col-xl-3">
                                            <span class="input-group-text">Comments:</span>
                                            <select class="form-control" name="IncidenciaComentarios" id="txtIncidenciaComentarios">
                                            </select>
                                        </div>
                                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-1">
                                            <button class="btn btn-success" id="btnAddIncidencia"><span class="fa fa-plus fa-2x"></span></button>
                                        </div>
                                    </div>
                                    <input id="entry-layout-upload" type="file" accept=".csv,application/vnd.openxmlformats-officedocument.spreadsheetml.sheet, application/vnd.ms-excel" hidden />
                                    <div class="row">
                                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                            <table id="tblIncidents" class="table cell-border  table-responsive  table-sm table-reflow table-condensed" style="width: 100%;">
                                                <thead id="encabezadoreporteIncidents"></thead>
                                                <tbody></tbody>
                                            </table>
                                        </div>
                                    </div>
                                </div>

                                <div class="card-footer">
                                    <button id="btnGuardarIncidencia" class="btn btn-success"><span class="fa fa-save"></span>&nbsp;Save</button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div id="panelmodal"></div>
    <div id="panelmodal2"></div>
    <div id="panelmodal3"></div>
    <div id="panelmodal5"></div>
    <div id="panelReporteador"></div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Scripts" runat="server">
</asp:Content>
