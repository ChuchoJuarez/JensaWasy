<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="Entrada.aspx.cs" Inherits="TrazabilidadJansa.app.Entrada" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <div class="container-fluid">
            <div class="row">
                <div id="contenedorEntrada" class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                    <input id="txtEntradaId" type="hidden" class="form-control limpia" name="txtEntradaId" value="1" />
                    <input id="txtNoControl" type="hidden" class="form-control limpia" name="txtNoControl" />
                    <div class="container-fluid">
                        <nav class=" navbar-light container-fluid" style="background-color: #5197c9; border-radius: 5px">
                            <div class="mailbox-controls">
                                <!-- Check all button -->
                                <button class="btn btn-default" id="entryDetail-btn" d type="button"><i class="fas fa-list text-dark p-1"></i>DETAILS</button>
                                <button class="btn btn-default" style="display:none" id="fotos-btn" type="button"><i class="fas fa-camera text-dark p-1"></i>PICTURES</button>
                                <button class="btn btn-default" id="labels-btn" type="button"><i class="fas fa-print text-dark p-1"></i>PRINTABLES</button>
                                <button class="btn btn-default" style="display:none" id="Incident-btn" type="button"><i class="fas fa-times-circle text-dark p-1"></i>NCP</button>
                                <div class="float-right">
                                    <div class="btn-group">
                                        <button type="button" class="btn btn-default" id="SaveEntrada">
                                            <i class="fas fa-save text-success"></i>
                                        </button>
                                        <button type="button" class="btn btn-default" id="CargosEntrada">
                                            <i class="fas fa-cash-register text-warning"></i>
                                        </button>
                                        <button type="button" style="display:none" class="btn btn-default" id="DocumentosEntrada">
                                            <i class="fas fa-upload text-secondary"></i>
                                        </button>
                                        <button type="button" style="display:none" class="btn btn-default" id="NuevaEntrada">
                                            <i class="fas fa-plus text-primary"></i>
                                        </button>
                                        <button type="button" class="btn btn-default" id="CompartirEntrada" style="display: none">
                                            <i class="fas fa-share text-dark"></i>
                                        </button>
                                        <button type="button" style="display:none" class="btn btn-default" id="EliminarEntrada">
                                            <i class="far fa-trash-alt text-danger"></i>
                                        </button>

                                    </div>


                                </div>

                            </div>
                        </nav>
                    </div>
                    <div class="container-fluid" id="Gralentrada">
                        <div class="card">
                            <div class="card-body">
                                <div class="row">
                                </div>
                                <div class="row">
                                    <div class="col-12 col-sm-12 col-md-6 col-lg-3 col-xl-3">
                                        <label class="control-label labelSmall"><span class="item">Entry:</span></label>
                                        <input id="txtEntrada" class="form-control form-control-sm limpia" placeholder="Entry" name="txtEntrada" />
                                    </div>
                                    <div class="col-12 col-sm-12 col-md-6 col-lg-3 col-xl-3">
                                        <label class="control-label labelSmall"><span class="item">Gate Pass:</span></label>
                                        <input id="txtpass" class="form-control form-control-sm limpia" placeholder="Enter Gate Pass" name="txtgatepass" />
                                    </div>
                                    <div class="col-12 col-sm-12 col-md-6 col-lg-3 col-xl-3">
                                        <label class="control-label labelSmall"><span class="item">Traffic Reference:</span></label>
                                        <input id="txtReferencia" class="form-control form-control-sm limpia" placeholder="Traffic Reference (25 characters)" name="txtReferencia" />
                                    </div>
                                    <div class="col-12 col-sm-12 col-md-6 col-lg-3 col-xl-3">
                                        <label class="control-label labelSmall"><span class="fechainicial"></span><span>Arrival Date Time:</span></label>
                                        <div class="input-group">
                                            <input id="txtFechaEnt" class="form-control limpiaPrev campoNoEditable" placeholder="Arrival" name="txtFechaEnt" />
                                            <div class="input-group-append">
                                                <button class="btn btn-rounded-right appFondo" id="btnFechaEnt" type="button" data-toggle="tooltip" data-placement="top" title="Arrival Date"><i class="far fa-calendar-alt"></i></button>
                                            </div>
                                        </div>
                                    </div>

                                </div>
                                <div class="row">
                                    <div class="col-12 col-sm-12 col-md-6 col-lg-3 col-xl-3">
                                        <div class="input-group">
                                            <label class="control-label labelSmall"><span class="item">Warehouse: </span></label>
                                            <div class="input-group">
                                                <select id="dllbodega" style="width: 100%" class="form-control limpiaDdl" name="dllbodega" onchange="CargarSecciones()"></select>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-12 col-sm-12 col-md-6 col-lg-1 col-xl-1 float-right">
                                        <div class="input-group">
                                            <label class="control-label labelSmall"><span class="item">Status:</span></label>
                                            <div class="input-group">
                                                <select id="ddlestatus" class="form-control limpiaDdl" name="ddlestatus">
                                                    <option value="1" selected>Normal</option>
                                                    <option value="2">Urgent</option>
                                                </select>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-12 col-sm-12 col-md-6 col-lg-4 col-xl-4">
                                        <label class="control-label labelSmall"><span class="item">Carrier:</span></label>
                                        <select id="dllcarrier" class="form-control limpiaDdl" name="dllcarrier"></select>
                                    </div>
                                    <div class="col-12 col-sm-12 col-md-6 col-lg-4 col-xl-4">
                                        <label class="control-label labelSmall"><span class="item">Customer:</span></label>
                                        <select id="dllcliente" class="form-control" onchange="CargarNumParteByCliente()">
                                        </select>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3" id="trailer">
                                        <label class="control-label labelSmall"><span class="item">Trailer:</span></label>
                                        <input id="txtCaja" class="form-control form-control-sm limpia" placeholder="Trailer (10 characters)" name="txtCaja" />
                                    </div>
                                    <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                        <label class="control-label labelSmall"><span class="item">BL/Pedimento:</span></label>
                                        <input id="txtBL" class="form-control form-control-sm limpia" placeholder="BL (25 characters)" name="txtBL" />
                                    </div>
                                    <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                        <label class="control-label labelSmall"><span class="item">Invoice:</span></label>
                                        <input id="txtFactura" class="form-control form-control-sm limpia" placeholder="Invoice (35 characters)" name="txtFactura" />
                                    </div>
                                    <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                        <label class="control-label labelSmall"><span class="item" id="lblPONumber">PO Number</span></label>
                                        <input id="txtPO" class="form-control form-control-sm limpia" placeholder="PO Number (40 characters)" name="txtPO" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                        <label class="control-label labelSmall"><span class="item">Total Bundles:</span></label>
                                        <input type="text" id="txtTotalTarimas" class="form-control form-control-sm limpiaPrev campoNoEditable" placeholder="Total Pallets" name="totalTarimas" value="1" />
                                    </div>
                                    <div class="col-12 col-sm-12 col-md-6 col-lg-3 col-xl-3">
                                        <div class="input-group">
                                            <label class="control-label labelSmall"><span class="item">Unit:</span></label>
                                            <div class="input-group">
                                                <select id="ddlUnidadg" style="width: 100%" class="form-control limpiaDdl" name="Unit"></select>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
                                        <label class="control-label labelSmall"><span class="item">Seals:</span></label>
                                        <input id="txtSellos" class="form-control form-control-sm limpia" placeholder="Seals (50 characters)" name="txtSellos" />
                                    </div>


                                </div>
                                <div class="row">
                                    <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-4">
                                        <label class="control-label labelSmall"><span class="item" id="lblPackingList"></span></label>
                                        <div class="input-group mb-3">
                                            <label class="control-label labelSmall"><span class="item">Packing:</span></label>
                                            <input id="txtPackingList" class="form-control form-control-sm limpia" placeholder="Packing List (30 characters)" name="txtPackingList" />
                                            <div class="mailbox-controls">
                                                <button class="btn btn-rounded-right btn-primary" id="btnAddpack" type="button" data-toggle="tooltip" data-placement="top" title="Add"><i class="fas fa-plus"></i></button>
                                                <button class="btn btn-rounded-right btn-secondary" id="btnOpenCollapse" data-bs-toggle="collapse" data-bs-target="#tblpcklist" type="button" data-bs-placement="top" title="View"><i class="fas fa-eye"></i></button>
                                                <%--<button class="btn btn-rounded-right btn-danger" id="btnEditpcklist" data-toggle="collapse" data-target="#tblpcklist" type="button" data-placement="top" title="Delete"><i class="fas fa-trash"></i></button>--%>
                                            </div>
                                        </div>
                                        <div class="collapse" id="tblpcklist">
                                            <ul class="list-group" id="listpcklist">
                                            </ul>
                                        </div>

                                    </div>

                                    <div class="col-12 col-sm-12 col-md-12 col-lg-2 col-xl-2" style="display: none">
                                        <label class="control-label labelSmall"><span class="item">Section:</span></label>
                                        <select id="dllseccionbodega" class="form-control" onchange="CargarRacks()">
                                        </select>
                                    </div>
                                    <div class="col-12 col-sm-12 col-md-12 col-lg-2 col-xl-2" style="display: none">
                                        <label class="control-label labelSmall"><span class="item">Rack:</span></label>
                                        <select id="dllrack" class="form-control"></select>
                                    </div>
                                    <div class="col-12 col-sm-12 col-md-6 col-lg-8 col-xl-8">
                                        <label class="control-label labelSmall"><span class="item">Comments:</span></label>
                                        <textarea class="form-control obsGral rounded-0" id="txtComentarios" rows="3" name="txtCommentarios"></textarea>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                        <div class="form-check form-check-inline" style="display: none">
                                            <input class="form-check-input" type="checkbox" id="txtdanada" value="1">
                                            <label class="form-check-label" for="txtdanada">Damage</label>
                                        </div>
                                        <div class="form-check form-check-inline" style="display: none">
                                            <input class="form-check-input" type="checkbox" id="txtdirecto" value="1">
                                            <label class="form-check-label" for="txtdirecto">Direct</label>
                                        </div>
                                        <div class="form-check form-check-inline" style="display: none">
                                            <input class="form-check-input" type="checkbox" id="txtpl" value="2">
                                            <label class="form-check-label" for="txtpl">PL</label>
                                        </div>
                                        <div class="form-check form-check-inline">
                                            <input class="form-check-input" type="checkbox" id="txttransbordo" value="1">
                                            <label class="form-check-label" for="txttransbordo">Transbord</label>
                                        </div>
                                        <div class="form-check form-check-inline">
                                            <input class="form-check-input" type="checkbox" id="txtfinaliza" value="1">
                                            <label class="form-check-label" for="txtfinaliza">Finish and Send Notification</label>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                        <hr />
                                        <div class="table-responsive">
                                            <table id="tblMerchandise" class="table cell-border  table-sm table-reflow table-condensed" style="width: 100%;">
                                                <thead id="encabezadoreporte">
                                                    <tr>
                                                        <th>Ident</th>
                                                        <th>Packing</th>
                                                        <th>Part No</th>
                                                        <th>Supplier Part No</th>
                                                        <th>Description</th>
                                                        <th>Serie</th>
                                                        <th>Reference</th>
                                                        <th>Qty</th>
                                                        <th>Unit</th>
                                                        <th>Weight (Lbs)</th>
                                                        <th>Damage</th>
                                                        <th>Hazmat</th>
                                                        <th>Edit</th>
                                                        <th>Delete</th>
                                                    </tr>
                                                </thead>
                                                <tbody id="tbodymercancia"></tbody>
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


        <div class="modal fade" id="ModalDetalle" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1">
            <div class="modal-dialog modal-xl">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">Detail entry</h5>
                        <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body" id="detalleentrada">
                        <div class="row p-1">
                            <div class="col-12 col-sm-12 col-md-4 col-4 col-xl-4">
                                <label class="control-label labelSmall"><span class="item">Packing List:</span></label>
                                <label class="control-label labelSmall"><span class="item" id="lblPackingList2"></span></label>
                                <select id="txtpacklist" class="form-control">
                                    <option value="-1" selected>-- Select -- </option>
                                </select>
                            </div>
                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                <label class="control-label labelSmall"><span class="item">Temperature:</span></label>
                                <input id="txtTemperature" class="form-control form-control-sm limpia" maxlength="10" placeholder="Temperature (10 characters)" name="temperature" />
                            </div>
                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                <label class="control-label labelSmall"><span class="item">Lot:</span></label>
                                <input id="txtLote" class="form-control form-control-sm limpia" maxlength="20" placeholder="Lote (characters 20)" name="lote" />
                            </div>
                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                <label class="control-label labelSmall"><span class="item">HTSUSA:</span></label>
                                <input id="txthtsusa" class="form-control form-control-sm limpia" maxlength="20" name="lote" />
                            </div>
                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                <label class="control-label labelSmall"><span class="item">HTSMX:</span></label>
                                <input id="txthtsmx" class="form-control form-control-sm limpia" maxlength="20" name="lote" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-3">
                                <label class="control-label labelSmall"><span class="item">Part:</span></label>
                                <%--<select id="txtPartNum" class="form-control" onchange="CargarDatosNumParte()">
                                </select>--%>
                                <input type="text" id="txtDescripcion" placeholder="Descripcion" class="form-control form-control-sm limpia" />

                                <input id="txtPartNum" class="form-control form-control-sm limpia" placeholder="# Part" name="txtPartNumP" />
                            </div>
                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-1" hidden>
                                <br />
                                <button class="btn btn-rounded-right appFondo" id="btnAddPart" type="button" data-toggle="tooltip" data-placement="top" title="Add Part"><i class="fas fa-plus"></i></button>
                            </div>
                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                <label class="control-label labelSmall"><span class="item">Supplier Part:</span></label>
                                <input id="txtPartNumP" class="form-control form-control-sm limpia" placeholder="# Part" name="txtPartNumP" />
                            </div>
                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                <label class="control-label labelSmall"><span class="item" id="lblSerial">Serie</span></label>
                                <input id="txtIDReg" type="hidden" class="form-control limpia" name="txtIDReg" value="0" />
                                <input id="EsEdicion" type="hidden" class="form-control limpia" name="EsEdicion" value="0" />
                                <input id="ParteId" type="hidden" class="form-control limpia" name="ParteId" value="0" />
                                <input id="txtSerie" class="form-control form-control-sm limpia" placeholder="Serial" name="txtSerie" />
                            </div>
                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                <label class="control-label labelSmall"><span class="item" id="lblReferenceNumber">Reference</span></label>
                                <input id="txtGuia" class="form-control form-control-sm limpia" placeholder="Reference Number" name="txtGuia" />
                            </div>
                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                <label class="control-label labelSmall"><span class="item">Category:</span></label>
                                <div class="input-group">
                                    <select id="ddlCategoria" style="width: 100%" class="form-control" name="ddlCategoria">
                                        <option value="Organico">Organic</option>
                                        <option value="InOrganic" selected>In Organic</option>
                                    </select>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-12 col-sm-12 col-md-6 col-lg-1 col-xl-1">
                                <label class="control-label labelSmall"><span class="item">Quantity:</span></label>
                                <input type="text" id="txtCantidad" class="form-control form-control-sm limpiaPrev campoNoEditable" placeholder="Quantity" name="txtCantidad" value="1" />
                            </div>
                            <div class="col-12 col-sm-12 col-md-12 col-lg-1 col-xl-1">
                                <div class="input-group">
                                    <label class="control-label labelSmall"><span class="item">Unit:</span></label>
                                    <div class="input-group">
                                        <select id="ddlUnidad" required="required" style="width: 100%" class="form-control limpiaDdl" name="Unit"></select>
                                    </div>
                                </div>
                            </div>
                            <div class="col-12 col-sm-12 col-md-6 col-lg-1 col-xl-2">
                                <label class="control-label labelSmall"><span class="item">Total Weight (LBS):</span></label>
                                <input type="number" id="txtPeso" required="required" onchange="conversionPeso()" class="form-control form-control-sm limpiaPrev campoNoEditable" placeholder="Total Weight (LBS)" name="txtPeso" />
                            </div>
                            <div class="col-12 col-sm-12 col-md-6 col-lg-1 col-xl-2">
                                <label class="control-label labelSmall"><span class="item">Total Weight (KGS):</span></label>
                                <input type="number" id="txtPesoKG" required="required" onchange="conversionPesoKG()" class="form-control form-control-sm limpiaPrev campoNoEditable" placeholder="Total Weight (KGS)" name="txtPeso" />
                            </div>
                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2">
                                <label class="control-label labelSmall"><span class="item">Quantity/Bundle:</span></label>
                                <input type="text" id="txtCantidadb" class="form-control form-control-sm limpiaPrev campoNoEditable" value="1" placeholder="Quantity" name="txtCantidad" />
                            </div>
                            <div class="col-12 col-sm-12 col-md-12 col-lg-2 col-xl-2">
                                <div class="input-group">
                                    <label class="control-label labelSmall"><span class="item">Unit/Bundle:</span></label>
                                    <div class="input-group">
                                        <select id="ddlUnidadb" required="required" style="width: 100%" class="form-control limpiaDdl" name="Unit Bundle"></select>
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
                                <label class="control-label labelSmall"><span class="item">Section:</span></label>
                                <select id="txtSeccionCombo" class="form-control" onchange="CargaRacksDetalle()">
                                </select>
                            </div>
                            <div class="col-12 col-sm-12 col-md-12 col-lg-3 col-xl-2">
                                <label class="control-label labelSmall"><span class="item">Rack:</span></label>
                                <select id="dllrackD" class="form-control"></select>
                            </div>
                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2 text-right">
                                <br />
                                <input type="checkbox" class="form-check-input " name="checkDamage" id="checkDamage">
                                <label class="form-check-label trn" for="checkDamage">Damage</label>
                            </div>
                            <div class="col-12 col-sm-12 col-md-6 col-lg-2 col-xl-2 text-right">
                                <br />
                                <input type="checkbox" class="form-check-input" name="checkHazmat" id="checkHazmat">
                                <label class="form-check-label trn" for="checkHazmat">Hazmat</label>
                            </div>

                            <div class="col-12 col-sm-12 col-md-6 col-lg-3 col-xl-3">
                                <label class="control-label labelSmall"><span>Hazmat Code:</span></label>
                                <input id="txtHazmatCode" class="form-control form-control-sm limpia" placeholder="Hazmat Code" name="txtHazmatDetail" />
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-success" id="btnsavedetalle"><span class="fas fa-plus-square"></span>&nbsp;ADD</button>
                    </div>
                </div>
            </div>
        </div>
        <div class="modal fade" id="ModalFotos" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog modal-xl">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">Detail entry</h5>
                        <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body">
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
                                        <button type="button" id="btnCamera" class="btn btn-outline-success btn-block" onclick="iniciarVideo($('#ddlDocumento option:selected').val(), $('#txtNoControl').val())"><span class='fa fa-camera'></span>&nbsp;Open Camera</button>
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
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                    </div>
                </div>
            </div>
        </div>
        <div class="modal fade" id="ModalImpresiones" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog modal-xl">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">Printables of entry</h5>
                        <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body">
                        <div class="row">
                            <div class="col-12 col-sm-6 col-md-6 col-lg-6 col-xl-6">
                                <label class="control-label labelSmall"><span class="item">Type:</span></label>
                                <div class="input-group">
                                    <select id="ddlReportes" style="width: 100%" class="form-control limpiaDdl" name="ddlReportes" onchange="CargaPalletPacking()">
                                        <option value="0" selected="selected">Select Type Label</option>
                                        <option value="pallet">Bundles/Pallets</option>
                                        <option value="Series">Parts</option>
                                        <option value="Entry">Entry</option>
                                        <option value="Folder">Folder</option>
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
                                <div class="row p-2" id="divbultos" style="display: none">
<%--                                    <div class="col-12 col-sm-6 col-md-6 col-lg-6 col-xl-6">
                                        <div class="input-group">
                                            <span class="input-group-text">From</span>
                                            <input type="text" id="txtdesdebulto" value="1" class="form-control" />
                                        </div>
                                    </div>
                                    <div class="col-12 col-sm-6 col-md-6 col-lg-6 col-xl-6">
                                        <div class="input-group">
                                            <span class="input-group-text">To</span>
                                            <input type="text" id="txthastabulto" value="1" class="form-control" />
                                        </div>
                                    </div>--%>
                                </div>
                                <div class="row">
                                    <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 p-2">
                                        <button type="button" class="btn btn-primary btn-lg btn-block" id="btnPrint" data-toggle="tooltip" data-placement="top" title="Generate Report" onclick="ImprimeEtiquetas()"><i class="fas fa-print"></i>&nbsp;Print</button>
                                    </div>
                                </div>
                            </div>
                            <div class="col-12 col-sm-6 col-md-6 col-lg-6 col-xl-6">
                                <iframe class="w-100" id="frmlabels" style="height: 350px"></iframe>
                            </div>
                        </div>



                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                    </div>
                </div>
            </div>
        </div>
        <div class="modal fade" id="ModalNPC" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog modal-xl">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">Detail entry</h5>
                        <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body">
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
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                    </div>
                </div>
            </div>
        </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Scripts" runat="server">
    <script src="../assets/js/entrada.js"></script>
</asp:Content>
