<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="TrazabilidadJansa._default" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
    <meta content="no-cache" http-equiv="Pragma" />
    <meta content="-1" http-equiv="Expires" />
    <meta content="no-store" http-equiv="cache-control" />
    <link rel="stylesheet" href="assets/libs/Bootstrap5.2/dist/css/bootstrap.min.css" />
    <link href="assets/libs/adminlte/css/adminlte.min.css" rel="stylesheet" />
    <link href="assets/libs/fontawesome-all.min.css" rel="stylesheet" />
    <link href="assets/libs/sweetalert/sweetalert2.min.css" rel="stylesheet" />
    <link href="assets/styles/jensa.css" rel="stylesheet" />
    <title>Jensa Group LLC</title>
    <script src="assets/libs/jquery-3.6.0.min.js"></script>
    <script src="assets/libs/Bootstrap5.2/dist/js/bootstrap.bundle.min.js" type="text/javascript"></script>
    <script src="assets/libs/adminlte/js/adminlte.min.js"></script>
    <script src="assets/libs/sweetalert/sweetalert2.min.js"></script>
    <script src="assets/libs/fontawesome/all.min.js"></script>
    <script src="assets/libs/dict.js"></script>
    <script src="assets/libs/jquery.translate.js"></script>
    <script src="assets/libs/AjaxUtil-2.5.js"></script>
    <script src="assets/js/default.js"></script>

</head>

<body class="login-page" style="padding-top: 0px; background-color: #CEECF5">
    <div class="login-box">
        <!-- /.login-logo -->

        <div class="card card-outline card-Jensa shadow-lg p-3 mb-5 bg-body rounded">
            <%-- <div class="row p-1">
                <div class="col-12 col-sm-12 col-md-12 col-lg-12 col-xl-12 text-star">
                    <span class="badge "><a class="text-primary" href="javascript:CambiarIdioma('es');" role="button" id="atrans">
                        <img src="assets/img/mex.png" width="20" height="20" alt="es" />
                        Esp 
                    </a></span>
                </div>
            </div>--%>
            <div class="card-header text-center">
                <a href="#" class="h1">
                    <img class="responsive-img mt-5" style="display: block; margin: auto; width: 95px; height: 95px;" src="assets/img/Logo.png" /></a>
            </div>
            <div class="card-body">


                <p class="login-box-msg trn" data-trn-key="sp_accestxt">Enter Your Credentials</p>
                <h5 class="card-title companytop in text-primary trn" data-trn-key="spn_access" id="txtcompany">Access</h5>

                <form class="card-body" runat="server">
                    <div class="input-group mb-3">
                        <div class="input-group-append">
                            <div class="input-group-text">
                                <span class="fas fa-key"></span>&nbsp;
                              <span class="trn" data-trn-key="spn_clave">Company Code</span>
                            </div>
                        </div>
                        <input type="password" class="form-control input-lg" id="CompanyCode" runat="server" />

                    </div>
                    <div class="input-group mb-3">
                        <div class="input-group-append">
                            <div class="input-group-text">
                                <span class="fas fa-user"></span>&nbsp;
                                   <span class="trn" data-trn-key="spn_user">User</span>
                            </div>
                        </div>
                        <input type="text" class="form-control input-lg" id="txtUsername" runat="server" />

                    </div>
                    <div class="input-group mb-3">
                        <div class="input-group-append">
                            <div class="input-group-text">
                                <span class="fas fa-lock"></span>&nbsp;
                                <span class="trn" data-trn-key="spn_clave">Password</span>
                            </div>
                        </div>
                        <input type="password" class="form-control input-lg" id="txtPassword" runat="server" />

                    </div>
                    <div class="row">
                        <%--  <div class="col-8">
                            <div class="icheck-primary">
                                <input type="checkbox" id="remember" />
                                <label for="remember">
                                    Remember Me
                                </label>
                            </div>
                        </div>--%>
                        <!-- /.col -->
                        <div class="col-12">
                            <button type="submit" value="1" name="btnLogIn" class="btn bg-primary btn-block" id="btnLogIn"><span class="fas fa-sign-in-alt"></span></button>
                        </div>
                        <!-- /.col -->
                    </div>
                </form>

                <p class="mb-1 card-text text-center">
                    <small class="text-muted"><small id="txtversion">Version</small></small>
                </p>
                <p class="mb-0 card-text text-center">
                    <small class="text-muted">2024 SIJA</small>
                </p>
            </div>
            <!-- /.card-body -->
        </div>
        <!-- /.card -->
    </div>
    <div class="toast-container position-fixed top-0 end-0 p-3 ">
        <div id="liveToast" class="toast border" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header " id="encabezadomsj">
                <span id="iconnot"></span>&nbsp;
                    <strong class="me-auto" id="encabezadotaast"></strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body" id="messajetast">
            </div>
        </div>
    </div>
    <!-- /.login-box -->

</body>
</html>
