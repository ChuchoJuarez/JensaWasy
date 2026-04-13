<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="Packing.aspx.cs" Inherits="TrazabilidadJansa.app.Packing" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row p-1">
        <div class="col-12 col-sm-12 col-md-10 col-lg-10 col-xl-10">
            <div class="col-auto">
                <select id="ddlclientes" class="form-control" onchange="cargardatoscliente()"></select>
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-2 col-lg-2 col-xl-2 text-left">
            <div class="col-auto">
                <button id="btnBuscar" class="btn btn-md btn-primary " data-placement="top" data-toggle="tooltip" title="Search/Refresh"><i class="fas fa-search"></i>&nbsp;</button>
                <button id="btnGenpcik" class="btn btn-md btn-dark " data-placement="top" data-toggle="tooltip" title="Generate Picking"><i class="fas fa-clipboard-list"></i>&nbsp;</button>
                <button id="btnGenpcik2" class="btn btn-md btn-secondary " data-placement="top" data-toggle="tooltip" title="Generate OC"><i class="far fa-list-alt"></i>&nbsp;</button>
            </div>
        </div>
    </div>
    <div class="table-responsive">
        <table id="tblmonen" class="table  modern-table cell-border  table-condensed  table-striped table-bordered fs-6 ">
            <thead id="encabezadomonen"></thead>
            <tbody></tbody>
        </table>
    </div>
    <div class="modal fade" id="ModalCierrePick"  data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1"  aria-hidden="true">
        <div class="modal-dialog modal-xl modal-dialog-scrollable">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="staticBackdropLabel">Generate Pickin Order &nbsp; </h5>
                    <button type="button" class="close" id="btncierra1" data-bs-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row p-1">
                        <div class="col-12 col-sm-12 col-md-5 col-lg-5 col-xl-5">
                            <div class="row">
                                <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                                    <label for="txtFreightType" class="form-label">Freight Type: </label>
                                    <select class="form-control" id="selecttype">
                                        <option value="1" selected="selected">Prepaid</option>
                                        <option value="2">Collect</option>
                                        <option value="3">Third Party</option>
                                    </select>
                                </div>
                                <div class="col-12 col-sm-12 col-md-5 col-lg-5 col-xl-5">
                                    <div class="form-check form-check-inline">
                                        <input class="form-check-input" type="checkbox" id="chkNoti">
                                        <label class="form-check-label" for="chkNoti">Send Brodcast Notification</label>
                                    </div>
                                </div>
                                <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3">
                                    <div class="form-check form-check-inline" id="divchkdrect">
                                        <input class="form-check-input" type="checkbox" id="chkDirect">
                                        <label class="form-check-label" for="chkDirect">Direct Load</label>
                                    </div>
                                </div>
                            </div>
                            <div class="row p-1">
                                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                                    <label for="txtConsigna" class="form-label">Consignee: </label>
                                    <select id="txtConsigna" class="form-control">
                                        <option value="-1">-- Select -- </option>
                                    </select>
                                </div>
                            </div>
                            <div class="row p-1">
                                <div class="col-4 col-sm-12 col-md-12 col-lg-4 col-xl-4">
                                    <label for="txtReferenciaS" class="form-label">Shipping Reference</label>
                                    <input class="form-control" id="txtReferenciaS" placeholder="Shipping Reference" type="text" />
                                </div>
                                <div class="col-4 col-sm-12 col-md-12 col-lg-4 col-xl-4">
                                    <label for="txtPO" class="form-label">PO</label>
                                    <input class="form-control" id="txtPO" placeholder="PO" type="text" />
                                </div>
                                <div class="col-4 col-sm-12 col-md-12 col-lg-4 col-xl-4">
                                    <label for="txtOrderNumber" class="form-label">Order Number</label>
                                    <input class="form-control" id="txtOrderNumber" placeholder="Order Number" type="text" />
                                </div>
                            </div>
                            <div class="row p-1">
                                <div class="col-10 col-sm-10 col-md-12 col-lg-12 col-xl-12">
                                    <label for="txtCarrier" class="form-label">Carrier: </label>
                                    <select id="txtCarrier" class="form-control">
                                        <option value="-1">-- Select -- </option>
                                    </select>
                                </div>
                                <div class="col-2 col-sm-2 col-md-2 col-lg-2 col-xl-1" style="display: none">
                                    <br />
                                    <button class='btn btn-rounded-right appFondo' id='btnAddCarrier' onclick='btnAddCarrier()' type='button' data-toggle='tooltip' data-placement='top' title='Add Carrier'><i class='fas fa-plus'></i></button>
                                </div>
                            </div>
                            <div class="row p-1">
                                <div class="col-4 col-sm-4 col-md-4 col-lg-4 col-xl-4">
                                    <label for="txtTrailer" class="form-label">Trailer</label>
                                    <input class="form-control" id="txtTrailer" placeholder="Trailer" type="text" />
                                </div>
                                <div class="col-4 col-sm-4 col-md-4 col-lg-4 col-xl-4">
                                    <label for="txtPlates" class="form-label">Plates</label>
                                    <input class="form-control" id="txtPlates" placeholder="Plates" type="text" />
                                </div>
                                <div class="col-4 col-sm-4 col-md-4 col-lg-4 col-xl-4">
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
                        <div class="col-12 col-sm-12 col-md-7 col-lg-7 col-xl-7">
                            <div class="table-responsive">
                                <table id="tblMerchandise" class="table  modern-table cell-border  table-sm table-reflow table-condensed" style="width: 100%;">
                                    <thead id="encabezadoreporte">
                                        <tr>
                                            <th class='text-center' id="txtheaderc"></th>
                                            <th class='text-center'>Inventory Consecutive</th>
                                            <th class='text-center'>Entry</th>
                                            <th class='text-center'>Pack List</th>
                                            <th class='text-center'>Part No</th>
                                            <th class='text-center'>Description</th>
                                            <th class='text-center'>Serie</th>
                                            <th class='text-center'>Qty Available</th>
                                            <th class='text-center'>Unit</th>
                                            <th class='text-center'><label id="subdivision"></label></th>
                                        </tr>
                                    </thead>
                                    <tbody id="tbodymercancia"></tbody>
                                </table>
                            </div>


                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" id="btncierra2" data-bs-dismiss="modal">Cancel</button>
                    <button type="button" class="btn appFondo" id="btnGuardar" onclick="GenerarPick()" data-toggle="tooltip" data-placement="top" title="Save" style="background-color: #0a58ca; color: #fff;">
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
    <script src="../assets/js/pickin.js"></script>
</asp:Content>
