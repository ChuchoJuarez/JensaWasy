<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="ConfigCliente.aspx.cs" Inherits="TrazabilidadJansa.app.ConfigCliente" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row" id="rowselectcliente">
        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
            <label class="form-label" for="ddlcliente">Customer</label>
            <select id="ddlcliente" class="form-control" onchange="CargarInfoClientedll()"></select>
        </div>
    </div>
    <div class="row" id="rowclienteconfig">
        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
            <h3 id="lblcliente" class="h3"></h3>
        </div>
    </div>
    <div class="row border border-1" id="rowusers">
        <div class="col-12 col-sm-12 col-md-5 col-lg-5 col-xl-5">
            <div class="table-responsive">
                <table id="tblusecliente" class="table  modern-table cell-border  table-condensed  table-striped table-bordered fs-6 ">
                    <thead id="encabezadousecliente"></thead>
                    <tbody></tbody>
                </table>
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-7 col-lg-7 col-xl-7">
            <div class="row p-1">
                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                    <div class="card form" id="formUsuario">
                        <div class="card-header bg-transparent">
                            <div class="row p-1 d-flex justify-content-end">
                                <div class="col-6 col-sm-6 col-md-2 col-lg-2 col-xl-2">
                                    <div class="form-check form-switch">
                                        <input class="form-check-input" type="checkbox" id="chkactivo" checked disabled="disabled">
                                        <label class="form-check-label" for="chkactivo">Active</label>
                                    </div>
                                </div>
                                <div class="col-6 col-sm-6 col-md-3 col-lg-3 col-xl-3">
                                    <div class="input-group mb-3">
                                        <span class="input-group-text" id="txtreglbl">Id</span>
                                        <input type="text" id="txtreg" disabled="disabled" class="form-control" />
                                    </div>
                                </div>

                            </div>
                        </div>
                        <div class="card-body text-dark" id="PanelCaptura">
                            <div>
                                <div class="row">
                                    <div class="col-md-12 col-sm-12 col-xs-12 col-xl-12 col-lg-12">
                                        <label for="txtusermail" class="form-label">Name</label>
                                        <input type="text" readonly class="form-control" id="txtusernamec" name="Name" required placeholder="Name">
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6 col-sm-12 col-xs-12 col-xl-6 col-lg-6">
                                        <label for="txtusermail" class="form-label">Email</label>
                                        <input type="email" readonly class="form-control" id="txtusermail" name="Email" required placeholder="example@domain.com">
                                    </div>
                                    <div class="col-md-6 col-sm-12 col-xs-12 col-xl-6 col-lg-6">
                                        <label for="txtcel" class="form-label">Mobil</label>
                                        <input type="text" readonly class="form-control" id="txtcel" name="Mobil" placeholder="###-###-###">
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-12 col-sm-12 col-xs-12 col-xl-4 col-lg-4">
                                        <label for="txtclaveuser" class="form-label">User Name</label>
                                        <input type="text" readonly class="form-control" id="txtusername" maxlength="8" name="Alias" required placeholder="Username Max 8 Characters">
                                    </div>
                                    <div class="col-md-12 col-sm-12 col-xs-12 col-xl-4 col-lg-4">
                                        <label for="txtclaveuser" class="form-label">Password</label>
                                        <input type="text" readonly class="form-control" id="txtclaveuser" maxlength="8" name="Password" required placeholder="Password Max 8 Characters">
                                    </div>
                                    <div class="col-md-12 col-sm-12 col-xs-12 col-xl-4 col-lg-4">
                                        <label for="txtclaveuser" class="form-label">Level</label>
                                        <select class="form-control" id="txttusuario" disabled="disabled" required></select>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="card-footer bg-transparent">
                            <div class="row p-1">
                                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 text-end">
                                    <button type="button" id="btnnew" disabled="disabled" class="btn  btn-lg btn-outline-primary">
                                        <span class="fas fa-plus"></span>&nbsp;New</button>
                                    <button type="button" id="btnedit" disabled="disabled" class="btn  btn-lg btn-outline-warning">
                                        <span class="fas fa-edit"></span>&nbsp;Edit</button>
                                    <button type="button" id="btnsave" disabled="disabled" class="btn  btn-lg btn-outline-success">
                                        <span class="fas fa-save"></span>&nbsp;Save</button>
                                    <button type="button" id="btndelete" disabled="disabled" class="btn  btn-lg btn-outline-danger">
                                        <span class="fas fa-trash"></span>&nbsp;Delete</button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <h4>Customer Files</h4>
            <hr />
            <div class="row border border-1" id="rowfiles">
                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                    <div class="row p-1">
                        <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3">
                                <select class="form-control" id="ddltipedoc"></select>
                            <input id="txtidfile" type="hidden" />
                        </div>
                        <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                            <%-- <input type="file" id="fileb64" />--%>
                            <div class="container">
                                <div id="upload-areacw" class="form upload-area">
                                    <div class="upload-ui text-center">
                                        <label><i class="fas fa-cloud-upload-alt"></i>
                                            <br />
                                            Load PDF Drop Here</label>
                                        <div id="file-namecw" class="file-name p-1"></div>
                                        <input class="input-upload" id="input-uploadcw" type="file" accept=".pdf, application/pdf">
                                        <button class=" btn btn-primary btn-sm" id="btncargacw">Or Click here</button>
                                        <%--  <div class="d-grid gap-2 p-1 w-100">
                                            <button class=" btn btn-success btn-lg" id="btncargarcw"><i class="fas fa-upload"></i>&nbsp; CARGAR</button>
                                        </div>--%>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                            <div class="col-auto">
                                <div class="input-group menubar mb-2 mr-sm-2">
                                    <span class="input-group-text bg-light">Expiration date</span>
                                    <input id="txtFechavigencia" class="form-control input-small" readonly placeholder="Expiration date" />
                                    <div class="input-group-append">
                                        <button class="btn btn-outline-primary appFondo" id="btnFechavigencia" type="button" data-toggle="tooltip" data-placement="top" title="Expiration date"><i class="far fa-calendar-alt text-primary"></i></button>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="col-12 col-sm-12 col-md-1 col-lg-1 col-xl-1">
                            <button class="btn btn-success" id="btnsavefile" disabled="disabled"><span class="fas fa-save"></span></button>
                        </div>
                    </div>
                    <div class="row p-1">
                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                            <div class="table-responsive">
                                <table id="tblusefiles" class="table  modern-table cell-border  table-condensed  table-striped table-bordered fs-6 ">
                                    <thead id="encabezadousefiles"></thead>
                                    <tbody id="bodycl"></tbody>
                                </table>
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
                <h5 class="modal-title">
                    Viewer files
                </h5>
            </div>
            <div class="modal-body">
                <div class="row p-1">
                    <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
                        <div class="container">
                            <iframe id="framedoc" style="width: 100%; height: 450px"></iframe>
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
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Scripts" runat="server">
    <script src="../assets/js/configCliente.js"></script>
</asp:Content>
