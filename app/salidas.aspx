<%@ Page Title="" Language="C#" MasterPageFile="~/app/Jensa.Master" AutoEventWireup="true" CodeBehind="salidas.aspx.cs" Inherits="TrazabilidadJansa.app.salidas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container w-75">
            <div class="row" id="divregistro">
        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12">
            <div class="row p-1">
                <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3 d-flex justify-content-right flex-nowrap">
                    <input type="checkbox" checked id="txtconcaja" data-toggle="toggle" data-size="lg" data-weight="100" data-on="With Trailer" data-off="Only Tractor" data-onstyle="primary" class="mr-3">
                </div>
                <div class="col-9 col-sm-9 col-md-9 col-lg-9 col-xl-9">
                    <label for="txtdriverlic" data-trn-key="txtdriver_lic" class="form-label trn">Scan/Enter Gate Pass</label>
                    <div class="input-group mb-2">
                        <div class="input-group-text">
                            <span class="fas fa-qrcode"></span>
                        </div>
                        <input type="text" class="form-control trn" name="Get Pass" required="required" data-trn-key="txtdriverph_reg" id="txtgatepass" placeholder="Scan a gate pass" />
                    </div>
                </div>
            </div>
            <div class="row mb-3">
                <div class="col-12 col-sm-12 col-md-96 col-lg-6 col-xl-6">
                    <label for="txtcarrier" data-trn-key="txtcarrier_reg" class="form-label trn">Carrier</label>
                    <select class="form-control" name="Linea/Carrier" required="required" id="txtcarrier">
                    </select>
                </div>
                <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3">
                    <label for="txtnum " data-trn-key="txtnum_reg" class="form-label trn">Num Truck</label>
                    <input type="text" class="form-control trn" data-trn-key="txtnumph_reg" name="Num Truck" required="required" id="txt_num_truck" placeholder="Num Truck" />
                </div>
                <div class="col-12 col-sm-12 col-md-3 col-lg-3 col-xl-3">
                    <label for="txtnum " data-trn-key="txtnum_reg" class="form-label trn">Plates Truck</label>
                    <input type="text" class="form-control trn" data-trn-key="txtnumph_reg" name="Placas Tractor/Plates Truck" required="required" id="txt_placas_truck" placeholder="License Plates Truck" />
                </div>
            </div>

            <div class="row mb-3">
                <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                    <label for="txtdriverlic" data-trn-key="txtdriver_lic" class="form-label trn">Driver License *</label>
                    <input type="text" class="form-control trn" name="Licencia Chofer/Driver License" redonly="true" data-trn-key="txtdriverph_reg" id="txtdriverlic" placeholder="Enter your License" />

                </div>
                <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                    <label for="txtdriver" data-trn-key="txtdriver_reg" class="form-label trn">Driver Name *</label>
                    <input type="text" class="form-control trn" name="Nombre Chofer/Driver Name" redonly="true" data-trn-key="txtdriverph_reg" id="txtdriver" placeholder="Enter your name" />
                </div>
                <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                    <label for="txtdriverph" data-trn-key="txtdriver_reg" class="form-label trn">Driver Phone *</label>
                    <input type="text" class="form-control trn" name="Tel Chofer/Driver Pho" redonly="true" data-trn-key="txtdriverph_reg" id="txtdriverph" placeholder="Enter your Phone" />
                </div>
            </div>

            <div class="row p-1" id="divconcaja">
                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 border rounded border-primary">
                    <div class="row p-2">
                        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 d-flex justify-content-left flex-nowrap">
                            <input type="checkbox" id="txtcargada" checked data-toggle="toggle" data-size="lg" data-weight="100" data-on="Loaded" data-off="Empty" data-onstyle="warning" class="mr-3">
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                            <label for="txtnum " data-trn-key="txtnum_reg" class="form-label trn">Num Trailer</label>
                            <input type="text" class="form-control trn inputs-condicionales-caja" data-trn-key="txtnumph_reg" name="Num Trailer" id="txtcaja" placeholder="Num Trailer" />
                        </div>

                        <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                            <label for="txtnum " data-trn-key="txtnum_reg" class="form-label trn">Plates Trailer</label>
                            <input type="text" class="form-control trn inputs-condicionales-caja" data-trn-key="txtnumph_reg" name="Placas Trailer/Plates Trailer" id="txt_placas_caja" placeholder="License Plates Trailer" />
                        </div>
                        <div class="col-12 col-sm-12 col-md-4 col-lg-4 col-xl-4">
                            <label for="txtipo" data-trn-key="txtipo_reg" class="form-label trn inputs-condicionales-caja">Type</label>
                            <select class="form-control inputs-condicionales-caja" name="Tipo/Type" id="txtipo">
                            </select>
                        </div>
                    </div>
                    <div class="row mb-3" id="divcargada">
                        <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
                            <label for="txtdock" data-trn-key="txtdock_reg" class="form-label trn">Load Order</label>
                            <div class="input-group mb-2">
                                <div class="input-group-text">
                                    <span class="fas fa-qrcode"></span>
                                </div>
                                <input type="text" class="form-control trn inputs-condicionales-carga" name="Load Order" data-trn-key="txtdriverph_reg" id="txtoc" placeholder="Scan a load order" />
                            </div>
                        </div>
                        <div class="col-12 col-sm-12 col-md-6 col-lg-6 col-xl-6">
                            <label for="txtdock" data-trn-key="txtdock_reg" class="form-label trn">Seals</label>
                            <input type="text" class="form-control trn inputs-condicionales-carga" min="0" name="Sello/Seals" data-trn-key="txtpalletsph_reg" id="txtsellos" placeholder="Seals" />
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </div>
    <div class="row p-1">
        <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 text-center">
            <div class="d-grid gap-2">
                <button id="btnCheckin" type="button" onclick="OutPass()" class="btn btn-lg btn-success">
                    <span class="fa fa-sign-out-alt"></span>
                    <span class="bold trn" data-trn-key="btnCheckin_reg">Get Out</span>
                </button>
            </div>

        </div>
    </div>
    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Scripts" runat="server">
    <script src='<%= ResolveUrl("../assets/libs/AjaxUtil-2.5.js") %>?v=<%= GetFileVersion("../assets/libs/AjaxUtil-2.5.js") %>'></script>
    <script src="../assets/js/DstCamara.js"></script>
    <script src='<%= ResolveUrl("../assets/js/salidas.js") %>?v=<%= GetFileVersion("../assets/js/salidas.js") %>'></script>
</asp:Content>
