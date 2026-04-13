<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="TrazabilidadJansa.app.Usuarios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
            <div class="table-responsive" id="tblusuariodiv">
                <table id="tblusuario" class="table  modern-table cell-border  table-condensed  table-striped table-bordered fs-6">
                    <thead id="encabezadoreporteusuario"></thead>
                    <tbody></tbody>
                </table>
            </div>
        </div>
        <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6 border border-2 rounded">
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
                                <div class="row">
                                    <div class="col-md-6 col-sm-12 col-xs-12 col-xl-6 col-lg-6">
                                        <label for="txtusername" class="form-label">Office</label>
                                        <select class="form-control" id="txtoficina" disabled="disabled" required onchange="CargarAreas()"></select>
                                    </div>
                                    <div class="col-md-6 col-sm-12 col-xs-12 col-xl-6 col-lg-6">
                                        <label for="txtusername" class="form-label">Area</label>
                                        <select class="form-control" id="txtarea" disabled="disabled" required></select>
                                    </div>

                                </div>
                            </div>
                        </div>
                        <div class="card-footer bg-transparent">
                            <div class="row p-1">
                                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 text-end">
                                    <button type="button" id="btnnew" class="btn  btn-lg btn-outline-primary">
                                        <span class="fas fa-plus"></span>&nbsp;New</button>
                                    <button type="button" id="btnedit" class="btn  btn-lg btn-outline-warning">
                                        <span class="fas fa-edit"></span>&nbsp;Edit</button>
                                    <button type="button" id="btnsave" class="btn  btn-lg btn-outline-success">
                                        <span class="fas fa-save"></span>&nbsp;Save</button>
                                    <button type="button" id="btndelete" class="btn  btn-lg btn-outline-danger">
                                        <span class="fas fa-trash"></span>&nbsp;Delete</button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Scripts" runat="server">
    <script src="../assets/js/usuarios.js"></script>
</asp:Content>
