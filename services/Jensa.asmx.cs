using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using TrazabilidadJansa.clases;
using Newtonsoft.Json;
using System.Configuration;
using System.Text;
using System.IO;
using System.Data.SqlClient;
using TrazabilidadJansa.app;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using MongoDB.Driver.Builders;
using Org.BouncyCastle.Asn1.Crmf;
using System.Web.Script.Serialization;
using Newtonsoft.Json.Linq;
using System.Web.DynamicData;
using System.Drawing;
using ZXing;
using ZXing.Common;
using ZXing.PDF417;

namespace TrazabilidadJansa.services
{
    /// <summary>
    /// Descripción breve de Jensa
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public partial class Jensa : System.Web.Services.WebService
    {

        StandardResponse resp = new StandardResponse();
        [WebMethod]
        public string Login(string datos)
        {
            return MetodosDB.Login(datos);
        }
        [WebMethod]
        public string GetVersionModulo(string Modulo)
        {
            return UtileriasJJ.GetVersion(Modulo);
        }
        [WebMethod]
        public string buscaNomCIA()
        {
            DataTable TableRespuesta = UtileriasJJ.TablaResponse();
            try
            {
                String nomCIA = System.Configuration.ConfigurationManager.AppSettings["CiaName"];
                TableRespuesta.Rows.Add("1", nomCIA);
            }
            catch (Exception ex)
            {
                TableRespuesta.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(TableRespuesta);
        }
        [WebMethod]
        public string LogOut()
        {
            DataTable Result = UtileriasJJ.TablaResponse();
            String ciaName = System.Configuration.ConfigurationManager.AppSettings["CiaName"].ToString();
            Result.Rows.Add("1", "../default.aspx");
            return UtileriasJJ.tablaserializada(Result);
        }
        [WebMethod]
        public string CargarCatalogo(string Catalogo,
            string Value, string Text, string Validacion, string Validacionfield, string agrupado, string ands = "")
        {
            string Tbl = Catalogo;
            string Tx = Text;
            string Conexion = "ConectJensa";
            switch (Catalogo)
            {
                case "Tusuario":
                    Tbl = "Rpt_Cto_Reportes";
                    Tx = "Nombre";
                    break;
                case "TAreas":
                    Tbl = "Rpt_Cto_Reportes";
                    Tx = "Nombre";
                    break;
                case "TOficinas":
                    Tbl = "Oficinas";
                    Tx = "Nombre";
                    break;
                default:
                    break;
            }
            if (agrupado.Trim().Length > 0)
            {
                return UtileriasJJ.RegresarCatalogoAgrupado(Tbl, Value, Tx, agrupado);
            }
            else
            {
                return UtileriasJJ.ComboBasico(Tbl, Value, Tx, Conexion, Validacion, Validacionfield, ands);
            }

        }
        [WebMethod]
        public string AbmCharges(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Catalogos.Cargos>(datos);
                ServiceSQL data = new ServiceSQL("SpiU_ChargesWms", true);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@Control", parametros.Control);
                data.SetParameters("@Concepto", parametros.Concepto);
                data.SetParameters("@Cantidad", parametros.Cantidad);
                data.SetParameters("@Para", parametros.Para);
                data.SetParameters("@Responsable", parametros.Responsable);
                data.SetParameters("@Bodega", parametros.Bodega);
                data.SetParameters("@Mpg", parametros.Mpg);
                data.SetParameters("@Delete", parametros.Delete);
                data.SetParameters("@UserID", parametros.StrUsuario);
                data.SetParameters("@Referencia", parametros.Referencia);
                data.SetParameters("@ClienteID", parametros.ClienteID);
                data.GetExecuteNonQueryR();
                string mensaje = "INSERT";
                if (parametros.ID > 0)
                    mensaje = "UPDATE";

                resp.Success = true;
                resp.ErrorMessage = mensaje;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string GetCharges(string Control)
        {
            try
            {
                ServiceSQL data = new ServiceSQL("Sps_chargeswms", true);
                data.SetParameters("@Control", Control);
                resp.Response = data.GetDataTable();
                resp.Success = true;
                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string ChargeInvoice(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Parametros>(datos);
                string nomarch = "Inv_" + parametros.StrReferencia.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("spS_Invoicechargewms", true);
                data.SetParameters("@Id", parametros.ClienteID);
                data.SetParameters("@Control", parametros.StrReferencia);
                data.SetParameters("@Bodega", parametros.StrBodega);

                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    string document = PDF_ReciboCargo.GenerarReporte(nomarch, parametros, dt);
                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string LeerLicencia(string ImgB64, string Typo)
        {
            DataTable TableRespuesta = UtileriasJJ.TablaResponse();
            try
            {
                string imgb = ImgB64.Contains(',') ? ImgB64.Split(',')[1] : ImgB64;
                byte[] byteBuffer = Convert.FromBase64String(imgb);
                Bitmap ImgDeco;

                using (MemoryStream memoryStream = new MemoryStream(byteBuffer))
                {
                    ImgDeco = new Bitmap(memoryStream);
                }

                // Configuración común para ambos tipos (PDF417 y QR)
                var readerOptions = new BarcodeReader
                {
                    Options = new DecodingOptions
                    {
                        PossibleFormats = Typo == "USA"
                            ? new List<BarcodeFormat> { BarcodeFormat.PDF_417 }
                            : new List<BarcodeFormat> { BarcodeFormat.QR_CODE },
                        TryHarder = true,       // Fuerza una lectura más precisa
                        PureBarcode = false,    // Permite códigos en imágenes complejas
                    },
                    AutoRotate = true,          // Rota la imagen si es necesario
                };

                // Convertir Bitmap a LuminanceSource (requerido por ZXing)
                var luminanceSource = new BitmapLuminanceSource(ImgDeco);
                var result = readerOptions.Decode(luminanceSource);

                if (result == null)
                {
                    string errorMessage = Typo == "USA"
        ? "No valid PDF417 code was detected on the license. Please capture it manually."
        : "No se detectó un código QR válido en la licencia. Favor de capturarlo manualmente.";

                    TableRespuesta.Rows.Add("0", errorMessage);
                }
                else
                {
                    TableRespuesta.Rows.Add("1", result.Text);
                }

                ImgDeco.Dispose();
            }
            catch (Exception ex)
            {
                TableRespuesta.Rows.Add("0", $"Error: {ex.Message}");
            }

            return UtileriasJJ.tablaserializada(TableRespuesta);
        }

        [WebMethod]
        public string ABM_Usuarios(string datos)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                var parametros = JsonConvert.DeserializeObject<Usuario>(datos);
                ServiceSQL data = new ServiceSQL("SP_UI_Usuarios", true);
                data.SetParameters("@Id", parametros.StrID);
                data.SetParameters("@Nombre", parametros.StrNombreUsuario);
                data.SetParameters("@UserN", parametros.StrUsuarioName);
                data.SetParameters("@Clave", parametros.StrPassword);
                data.SetParameters("@Tipo", parametros.StrTipoLog);
                data.SetParameters("@Nivel", parametros.StrNivel);
                data.SetParameters("@Interno", parametros.StrInterno);
                data.SetParameters("@Area", parametros.StrArea);
                data.SetParameters("@Oficina", parametros.StrOficina);
                data.SetParameters("@Email", parametros.StrEmailUsuario);
                data.SetParameters("@Cel", parametros.StrCelUsuario);
                data.SetParameters("@Activo", parametros.StrActivo);
                data.SetParameters("@User", parametros.StrTUserAdd);
                data.SetParameters("@Del", parametros.StrDelete);
                Resp = data.GetDataTable();

            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string ABM_UsuariosCliente(string datos)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                var parametros = JsonConvert.DeserializeObject<Usuario>(datos);
                ServiceSQL data = new ServiceSQL("SP_UI_UsuariosCliente", true);
                data.SetParameters("@Id", parametros.StrID);
                data.SetParameters("@Nombre", parametros.StrNombreUsuario);
                data.SetParameters("@CompanyKey", parametros.StrCompanycode);
                data.SetParameters("@UserN", parametros.StrUsuarioName);
                data.SetParameters("@Clave", parametros.StrPassword);
                data.SetParameters("@Tipo", parametros.StrTipoLog);
                data.SetParameters("@Nivel", parametros.StrNivel);
                data.SetParameters("@Interno", parametros.StrInterno);
                data.SetParameters("@Area", parametros.StrArea);
                data.SetParameters("@Oficina", parametros.StrOficina);
                data.SetParameters("@Email", parametros.StrEmailUsuario);
                data.SetParameters("@Cel", parametros.StrCelUsuario);
                data.SetParameters("@Activo", parametros.StrActivo);
                data.SetParameters("@User", parametros.StrTUserAdd);
                data.SetParameters("@Del", parametros.StrDelete);
                Resp = data.GetDataTable();

            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string ABM_FilesCliente(string datos)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                var parametros = JsonConvert.DeserializeObject<FileCliente>(datos);
                ServiceSQL data = new ServiceSQL("SP_UI_FilesClientes", true);
                data.SetParameters("@Id", parametros.StrID);
                data.SetParameters("@CompanyKey", parametros.StrCompanycode);
                data.SetParameters("@FechaVigencia", parametros.FechaVigencia);
                data.SetParameters("@Tipo", parametros.Tipo);
                data.SetParameters("@Base64", parametros.Base64);
                data.SetParameters("@User", parametros.StrTUserAdd);
                data.SetParameters("@Del", parametros.StrDelete);
                data.SetParameters("@Interno", parametros.StrInterno);
                Resp = data.GetDataTable();

            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string ABM_FilesRB(string datos)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                var parametros = JsonConvert.DeserializeObject<FileCliente>(datos);
                ServiceSQL data = new ServiceSQL("SP_UI_FilesRb", true);
                data.SetParameters("@Id", parametros.StrID);
                data.SetParameters("@DocId", parametros.StrCompanycode);
                data.SetParameters("@FormCode", parametros.FechaVigencia);
                data.SetParameters("@FormContent", parametros.Base64);
                data.SetParameters("@FileName", parametros.StrFname);
                data.SetParameters("@User_add", parametros.StrTUserAdd);
                data.SetParameters("@Del", parametros.StrDelete);
                Resp = data.GetDataTable();

            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string CargarUsuarios(string Oficina)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                ServiceSQL data = new ServiceSQL("SPS_TblUsuarios", true);
                data.SetParameters("@Oficina", Oficina);
                Resp = data.GetDataTable();
            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string CargarUsuariosCliente(string Keycompany)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                ServiceSQL data = new ServiceSQL("SPS_TblUsuariosCliente", true);
                data.SetParameters("@KeyCompany", Keycompany);
                Resp = data.GetDataTable();
            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string CargarFilesCliente(string Keycompany, int id)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                ServiceSQL data = new ServiceSQL("SPS_TblFilesCliente", true);
                data.SetParameters("@CompanyKey", Keycompany);
                data.SetParameters("@ID", id);
                Resp = data.GetDataTable();
            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string MonitorEntrys(string datos)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                var parametros = JsonConvert.DeserializeObject<List<Parametros>>(datos);
                ServiceSQL data = new ServiceSQL("SPS_Monitorentradas", true);
                data.SetParameters("@fechaInicio", parametros[0].StrFechaInicio);
                data.SetParameters("@fechaFinal", parametros[0].StrFechaFinal);
                data.SetParameters("@ClienteID", parametros[0].ClienteID);
                data.SetParameters("@Opcion", parametros[0].TipoOpcion);
                data.SetParameters("@Control", parametros[0].StrReferencia);
                Resp = data.GetDataTable();
            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string MonitoPass(string datos)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                var parametros = JsonConvert.DeserializeObject<List<Parametros>>(datos);
                ServiceSQL data = new ServiceSQL("SPS_MonitorLlegadas", true);
                data.SetParameters("@fechaInicio", parametros[0].StrFechaInicio);
                data.SetParameters("@fechaFinal", parametros[0].StrFechaFinal);
                data.SetParameters("@Opcion", parametros[0].TipoOpcion);
                data.SetParameters("@IdSalida", parametros[0].StrTipo);
                Resp = data.GetDataTable();
            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }

        [WebMethod]
        public string ReporteInicialDs(string datos)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                var parametros = JsonConvert.DeserializeObject<Parametros>(datos);
                if (parametros.StrTipo == "Emb")
                {
                    ServiceSQL data = new ServiceSQL("SPS_MonitorEmbarquesDin", true);
                    data.SetParameters("@Tipo", parametros.TipoOpcion);
                    data.SetParameters("@FechaF", parametros.StrFechaInicio);
                    data.SetParameters("@FechaT", parametros.StrFechaFinal);
                    data.SetParameters("@Embarque", parametros.StrReferencia);
                    data.SetParameters("@Trafico", parametros.StrTipoArribo);
                    data.SetParameters("@NoFacturdos", parametros.StrReporte);
                    data.SetParameters("@PorVencerSta", parametros.PedEmb);
                    data.SetParameters("@ClienteCode", parametros.ClienteID);
                    Resp = data.GetDataTable();
                }
                else
                {
                    ServiceSQL data = new ServiceSQL("SPS_MonitorEmbarques", true);
                    data.SetParameters("@Tipo", parametros.TipoOpcion);
                    data.SetParameters("@FechaF", parametros.StrFechaInicio);
                    data.SetParameters("@FechaT", parametros.StrFechaFinal);
                    data.SetParameters("@PedEmbID", parametros.PedEmb);
                    data.SetParameters("@Embarque", parametros.StrReferencia);
                    data.SetParameters("@Clave", parametros.StrPREF);
                    Resp = data.GetDataTable();
                }
            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string DataByControl(string Control, int Type)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                ServiceSQL data = new ServiceSQL("SPS_DataEntradaByControl", true);
                data.SetParameters("@Control", Control);
                data.SetParameters("@Type", Type);
                Resp = data.GetDataTable();
            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string DataByPASS(string Control, int Type)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                ServiceSQL data = new ServiceSQL("SPS_DataByGetPass", true);
                data.SetParameters("@Control", Control);
                data.SetParameters("@Type", Type);
                Resp = data.GetDataTable();
            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string InventarioPickin(string Cliente, string Bodega, int Type)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                ServiceSQL data = new ServiceSQL("SPS_InventarioPickin", true);
                data.SetParameters("@Tipo", Type);
                data.SetParameters("@ClienteId", Cliente);
                data.SetParameters("@Bodega", Bodega);
                Resp = data.GetDataTable();
            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string DataNumParte(int NoParteID, int Type, int ClienteId)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                ServiceSQL data = new ServiceSQL("SPS_DataNumParte", true);
                data.SetParameters("@NumParteID", NoParteID);
                data.SetParameters("@ClienteID", ClienteId);
                data.SetParameters("@Type", Type);
                Resp = data.GetDataTable();
            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string SaveLlegada(string datos)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                var parametros = JsonConvert.DeserializeObject<Llegada>(datos);
                string Prefijo = "GT" + DateTime.Now.ToString("yyMMdd");
                parametros.NumOperacion = Prefijo + MetodosDB.GetLastOperationNum(Prefijo);
                ServiceSQL data = new ServiceSQL("SP_I_Llegada", true);
                data.SetParameters("@NumOperacion", parametros.NumOperacion);
                data.SetParameters("@Caja", parametros.Caja);
                data.SetParameters("@NumTruck", parametros.NumVehiculoTrk);
                data.SetParameters("@TipoVehiculo", parametros.TipoVehiculo);
                data.SetParameters("@Linea", parametros.Linea);
                data.SetParameters("@Nombre_Chofer", parametros.Nombre_Chofer);
                data.SetParameters("@Pallets", parametros.Pallets);
                data.SetParameters("@Dock", parametros.Dock);
                data.SetParameters("@EsVacio", parametros.Vacia);
                data.SetParameters("@EsDirecto", parametros.EsDirecto);
                data.SetParameters("@PatioId", parametros.PatioID);
                data.SetParameters("@Telefono_Chofer", parametros.TelChofer);
                data.SetParameters("@Licencia_chofer", parametros.LicenciaChofer);
                data.SetParameters("@UmCPallet", parametros.Umc);
                data.SetParameters("@PlacasCaja", parametros.Placas_Caja);
                data.SetParameters("@PlacasTruck", parametros.Placas_truck);
                data.SetParameters("@Motivo", parametros.Motivo);
                data.SetParameters("@Sello", parametros.Sello);
                data.SetParameters("@LlegadaID", parametros.Id);
                data.SetParameters("@Del", parametros.Del);
                data.SetParameters("@Asigno", parametros.User);
                Resp = data.GetDataTable();
                if (Resp.Rows.Count > 0)
                {
                    if (Resp.Rows[0]["Exito"].ToString() == "1")
                    {
                        string Lledadai = Resp.Rows[0]["Descripcion"].ToString().Split('-')[0];
                        if (parametros.Id > 0)
                        {
                            Lledadai = parametros.Id.ToString();
                        }
                        if (parametros.Guias.Length > 0)
                        {
                            ServiceSQL datadel = new ServiceSQL("spD_DDataLlegada", true);
                            datadel.SetParameters("@IdLlegada", Lledadai);
                            datadel.SetParameters("@Op", 2);
                            datadel.GetExecuteNonQueryR();
                            foreach (Guias Guia in parametros.Guias)
                            {
                                ServiceSQL datag = new ServiceSQL("SP_I_LlegadaGuia", true);
                                datag.SetParameters("@Id_Registro", int.Parse(Lledadai));
                                datag.SetParameters("@NumGuia", Guia.NumGuia);
                                datag.SetParameters("@EsHazmat", Guia.EsHazmat);
                                datag.SetParameters("@EsInbon", Guia.EsInbond);
                                datag.SetParameters("@OSD", Guia.OSD);
                                DataTable AuxGuia = datag.GetDataTable();
                            }
                        }
                        if (parametros.FilesLlegada.Length > 0)
                        {
                            ServiceSQL datadel2 = new ServiceSQL("spD_DDataLlegada", true);
                            datadel2.SetParameters("@IdLlegada", Lledadai);
                            datadel2.SetParameters("@Op", 1);
                            datadel2.GetExecuteNonQueryR();
                            foreach (Llegada_files File in parametros.FilesLlegada)
                            {
                                ServiceSQL dataf = new ServiceSQL("SP_I_LlegadaDocumento", true);
                                dataf.SetParameters("@LlegadaId", int.Parse(Lledadai));
                                dataf.SetParameters("@TipoFile", File.tipofile);
                                dataf.SetParameters("@Base64", File.b64);
                                dataf.SetParameters("@FilenameDoc", File.name);
                                DataTable AuxFile = dataf.GetDataTable();
                            }
                        }
                    }

                }
                else
                {
                    Resp.Rows.Add("0", "system error, save arrival can not be register");
                }

            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string SaveDespacho(string datos)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                string Prefijo = "OT" + DateTime.Now.ToString("yyMMdd");
                string SalidaP = Prefijo + MetodosDB.GetLastOperationNum(Prefijo, "OT");
                var parametros = JsonConvert.DeserializeObject<Llegada>(datos);
                ServiceSQL data = new ServiceSQL("SP_I_Despacho", true);
                data.SetParameters("@GatePass", parametros.NumOperacion);
                data.SetParameters("@Caja", parametros.Caja);
                data.SetParameters("@NumTruck", parametros.NumVehiculoTrk);
                data.SetParameters("@Motivo", parametros.Motivo);
                data.SetParameters("@Linea", parametros.Linea);
                data.SetParameters("@TipoCaja", parametros.TipoVehiculo);
                data.SetParameters("@Oc", parametros.OC);
                data.SetParameters("@User_Add", parametros.User);
                data.SetParameters("@vacia", parametros.Vacia);
                data.SetParameters("@PlacasTruck", parametros.Placas_truck);
                data.SetParameters("@Placascaja", parametros.Placas_Caja);
                data.SetParameters("@Sello", parametros.Sello);
                data.SetParameters("@NoSalida", SalidaP);
                Resp = data.GetDataTable();
            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string SaveDetalleEntrada(string datos)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                var Det = JsonConvert.DeserializeObject<inventariovivo>(datos);
                string Accion = ValidaAccion(Det.ID, Det.Del, Det.Select);
                ServiceSQL dataginv = new ServiceSQL("sp_inventariovivo", true);
                dataginv.SetParameters("@Accion", Accion);
                dataginv.SetParameters("@ID", Det.ID);
                dataginv.SetParameters("@no_control", Det.no_control);
                dataginv.SetParameters("@bodega", Det.bodega);
                dataginv.SetParameters("@serie", Det.serie);
                dataginv.SetParameters("@no_parte", Det.no_parte);
                dataginv.SetParameters("@descripcion", Det.descripcion);
                dataginv.SetParameters("@numero_referencia", Det.numero_referencia);
                dataginv.SetParameters("@cantidad", Det.cantidad);
                dataginv.SetParameters("@cantidad_disponible", Det.cantidad_disponible);
                dataginv.SetParameters("@unidad", Det.unidad);
                dataginv.SetParameters("@peso", Det.peso);
                dataginv.SetParameters("@seccion", Det.seccion);
                dataginv.SetParameters("@rack", Det.rack);
                dataginv.SetParameters("@no_controlS", Det.no_controlS);
                dataginv.SetParameters("@cantidad_salida", Det.cantidad_salida);
                dataginv.SetParameters("@USER", Det.USER);
                dataginv.SetParameters("@no_pallet", Det.no_pallet);
                dataginv.SetParameters("@no_parte_c", Det.no_parte_c);
                dataginv.SetParameters("@rma", Det.rma);
                dataginv.SetParameters("@Packlist", Det.Packlist);
                dataginv.SetParameters("@Cliente", Det.Cliente);
                dataginv.SetParameters("@cantidad_bulto", Det.cantidad_bulto);
                dataginv.SetParameters("@unidad_bulto", Det.unidad_bulto);
                dataginv.SetParameters("@Damage", Det.Damage);
                dataginv.SetParameters("@HAZMAT", Det.HAZMAT);
                dataginv.SetParameters("@STATUS", Det.STATUS);
                dataginv.SetParameters("@EXPIRATIONDATE", Det.EXPIRATIONDATE);
                dataginv.SetParameters("@cantidad_retencion", Det.cantidad_retencion);
                dataginv.SetParameters("@codigo_retencion", Det.codigo_retencion);
                dataginv.SetParameters("@lote_tarima", Det.lote_tarima);
                dataginv.SetParameters("@temperature", Det.temperature);
                dataginv.SetParameters("@lote_cliente", Det.lote_cliente);
                dataginv.SetParameters("@CANTIDAD_RENTENCION", Det.cantidad_retencion);
                dataginv.SetParameters("@LOTE", Det.LOTE);
                dataginv.SetParameters("@HAZMAT_CODE", Det.HAZMAT_CODE);
                dataginv.SetParameters("@ParteID", Det.ParteID);
                Resp = dataginv.GetDataTable();
            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }

        [WebMethod]
        public string ConverSh(string Cadena, string Opcion)
        {
            DataTable R = UtileriasJJ.TablaResponse();
            try
            {
                if (Opcion == "CON")
                {
                    R.Rows.Add("1", UtileriasJJ.Encrypt(Cadena));
                }
                else
                {
                    R.Rows.Add("1", UtileriasJJ.Decrypt(Cadena));
                }
            }
            catch (Exception ex)
            {
                R.Rows.Add("0", "ERROR: " + ex.Message);
                throw;
            }
            return UtileriasJJ.tablaserializada(R);
        }
        [WebMethod]
        public string SaveSalida(string datos)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                var parametros = JsonConvert.DeserializeObject<Salidas>(datos);

                ServiceSQL data = new ServiceSQL("SP_UI_Salidas", true);
                string Accion = ValidaAccion(parametros.ID, parametros.Del, parametros.Select);
                if (Accion == "INSERT")
                {
                    string Prefijo = "OT" + DateTime.Now.ToString("yyMMdd");
                    parametros.no_control = Prefijo + MetodosDB.GetLastOperationNum(Prefijo, "Salida");
                }
                List<string> PalletsLst = new List<string>();
                data.SetParameters("@Accion", Accion);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@no_control", parametros.no_control);
                data.SetParameters("@bodega", parametros.bodega);
                data.SetParameters("@cliente", parametros.cliente);
                data.SetParameters("@linea", parametros.linea);
                data.SetParameters("@caja", parametros.caja);
                data.SetParameters("@placas", parametros.placas);
                data.SetParameters("@sellos", parametros.sellos);
                data.SetParameters("@USER", parametros.USER_ADD);
                data.SetParameters("@trackingBOL", parametros.trackingBOL);
                data.SetParameters("@gps", parametros.gps);
                data.SetParameters("@especial_instructions", parametros.especial_instructions);
                data.SetParameters("@shipto", parametros.shipto);
                data.SetParameters("@Consignatario", parametros.Consignatario);
                data.SetParameters("@TipoF", parametros.TipoF);
                data.SetParameters("@Directo", parametros.Directo);
                data.SetParameters("@Cantidad_Salida_Tarimas", parametros.Cantidad_Salida_Tarimas);
                data.SetParameters("@Notificado", parametros.Notificado);
                data.SetParameters("@PO", parametros.PO);
                data.SetParameters("@ORDERNUMBER", parametros.ORDERNUMBER);
                data.SetParameters("@DRIVER", parametros.DRIVER);
                data.SetParameters("@CAPTURA_FINALIZADA", parametros.CAPTURA_FINALIZADA);
                data.SetParameters("@REFERENCIAS", parametros.REFERENCIAS);
                Resp = data.GetDataTable();
                if (Resp.Rows.Count > 0)
                {
                    if (Resp.Rows[0]["Exito"].ToString() == "1")
                    {
                        if (parametros.Detalle.Length > 0)
                        {
                            string ControlS = Resp.Rows[0]["Descripcion"].ToString().Split('-')[1];
                            foreach (inventarioDesalida Det in parametros.Detalle)
                            {
                                ServiceSQL dataRinv = new ServiceSQL("SP_UI_InventariovivoActualiza", true);

                                dataRinv.SetParameters("@cantidad", Det.Cantidad_Salida);
                                dataRinv.SetParameters("@cantidadB", Det.cantidad_bulto);
                                dataRinv.SetParameters("@ID", Det.ID_INV);
                                dataRinv.SetParameters("@bodega", Det.Bodega);
                                dataRinv.SetParameters("@controlE", Det.no_controle);
                                dataRinv.SetParameters("@controlS", ControlS);
                                dataRinv.SetParameters("@usuario", Det.UserAdd);
                                dataRinv.GetExecuteNonQueryR();

                                SQLDBConn.Crearconexion("ConectJensa");
                                DataTable InformacionInventario = SQLDBConn.DevolverTabla("Select * from inventariovivo" +
                                    " where id =" + Det.ID_INV.ToString());
                                if (InformacionInventario.Rows.Count > 0)
                                {
                                    if (parametros.Directa)
                                    {
                                        for (int i = 0; i < Det.Cantidad_Salida; i++)
                                        {
                                            ServiceSQL dataginv = new ServiceSQL("sp_inventarioDesalida", true);
                                            dataginv.SetParameters("@Accion", "INSERT");
                                            dataginv.SetParameters("@ID", Det.ID);
                                            dataginv.SetParameters("@ID_INV", Det.ID_INV);
                                            dataginv.SetParameters("@no_controls", ControlS);
                                            dataginv.SetParameters("@no_parte", InformacionInventario.Rows[0]["no_parte"]);
                                            dataginv.SetParameters("@descripcion", InformacionInventario.Rows[0]["descripcion"]);
                                            dataginv.SetParameters("@unidad", InformacionInventario.Rows[0]["unidad"]);
                                            dataginv.SetParameters("@UserAdd", Det.UserAdd);
                                            dataginv.SetParameters("@Bodega", InformacionInventario.Rows[0]["bodega"]);
                                            dataginv.SetParameters("@peso", InformacionInventario.Rows[0]["peso"]);
                                            dataginv.SetParameters("@Serie", InformacionInventario.Rows[0]["serie"]);
                                            dataginv.SetParameters("@Seccion", InformacionInventario.Rows[0]["seccion"]);
                                            dataginv.SetParameters("@numero_referencia", InformacionInventario.Rows[0]["numero_referencia"]);
                                            dataginv.SetParameters("@no_controle", InformacionInventario.Rows[0]["no_control"]);
                                            dataginv.SetParameters("@cantidad_bulto", InformacionInventario.Rows[0]["cantidad_bulto"]);
                                            dataginv.SetParameters("@unidad_bulto", InformacionInventario.Rows[0]["unidad_bulto"]);
                                            dataginv.SetParameters("@LOTE_TARIMA", InformacionInventario.Rows[0]["lote_tarima"]);
                                            dataginv.SetParameters("@LOTE_CLIENTE", InformacionInventario.Rows[0]["lote_cliente"]);
                                            dataginv.SetParameters("@LOTE", InformacionInventario.Rows[0]["lote"]);
                                            dataginv.SetParameters("@PACKLIST", InformacionInventario.Rows[0]["packlist"]);
                                            try
                                            {
                                                //no_controle
                                                string PalletNo = "";
                                                if (Det.DirectaOC)
                                                {
                                                    SQLDBConn.Crearconexion("ConectJensa");
                                                    string TotalBultosEntry = SQLDBConn.DevolverValor("Select sum(cantidad) from inventariovivo" +
                                                        " where no_control ='" + InformacionInventario.Rows[0]["no_control"].ToString() + "'");
                                                    if (TotalBultosEntry != null)
                                                    {
                                                        TotalBultosEntry = TotalBultosEntry.ToString();
                                                    }

                                                    else
                                                    {
                                                        TotalBultosEntry = "0";
                                                    }

                                                    PalletNo = InformacionInventario.Rows[0]["no_control"].ToString() +
                                                        PDF_EtPallets.AddZero(Det.ConsecutivoOC) + PDF_EtPallets.AddZero(TotalBultosEntry);
                                                }
                                                Pallets PalletDirecta = new Pallets
                                                {
                                                    D3 = "N",
                                                    no_pallet = PalletNo,
                                                    USER_ADD = Det.UserAdd,
                                                    TipoBulto = int.Parse(InformacionInventario.Rows[0]["unidad"].ToString()),
                                                    Secuencia = 1
                                                };
                                                DataTable FD = ObtienePalletObj(PalletDirecta);

                                                if (FD.Rows.Count > 0)
                                                {
                                                    PalletNo = FD.Rows[0]["NOPALLET"].ToString();
                                                }

                                                //InformacionInventario.Rows[0]["no_control"]
                                                if (!string.IsNullOrEmpty(PalletNo))
                                                {
                                                    dataginv.SetParameters("@Pallet", PalletNo);
                                                }

                                                PalletDirecta.D3 = "C";
                                                PalletDirecta.no_pallet = PalletNo;
                                                ObtienePalletObj(PalletDirecta);
                                                PalletsLst.Add(PalletNo);
                                                dataginv.SetParameters("@Cantidad_Salida", 1);
                                                DataTable AuxGuia = dataginv.GetDataTable();
                                                SQLDBConn.Crearconexion("ConectJensa");
                                                SQLDBConn.Ejecutar($"UPDATE Pallets SET no_controls = '{ControlS}' WHERE no_pallet = '{PalletNo.ToString()}'");

                                            }
                                            catch (JsonException jex)
                                            {
                                                Console.WriteLine($"Error JSON en iteración {i}: {jex.Message}");
                                                continue;
                                            }
                                            catch (Exception ex)
                                            {
                                                Console.WriteLine($"Error general en iteración {i}: {ex.Message}");
                                                continue;
                                            }
                                        }
                                        SQLDBConn.Crearconexion("ConectJensa");
                                        SQLDBConn.Ejecutar($"UPDATE Salidas set " +
                                            $" date_end_validateSNP = GETDATE()," +
                                            $" finalizada=1," +
                                            $" fecha_fin=getdate(), " +
                                            $" user_validateSNP = {parametros.USER_ADD}" +
                                            $" WHERE no_control = '{ControlS}'");
                                        if (PalletsLst.Count > 0)
                                        {
                                            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ConectJensa"].ConnectionString;
                                            SqlConnection SqlConnection = new SqlConnection(connectionString);
                                            SqlCommand cmd = new SqlCommand("spUI_OrdenDeCarga", SqlConnection);
                                            cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                            cmd.Parameters.AddWithValue("@Pallet", PalletsLst[0]);
                                            cmd.Parameters.AddWithValue("@ControlS", ControlS);
                                            cmd.Parameters.AddWithValue("@Carrier", parametros.linea);
                                            cmd.Parameters.AddWithValue("@Caja", parametros.caja);
                                            cmd.Parameters.AddWithValue("@Cliente", parametros.cliente);
                                            cmd.Parameters.AddWithValue("@User", parametros.USER_ADD);
                                            cmd.Parameters.AddWithValue("@Cierre", 0);
                                            cmd.Parameters.AddWithValue("@OCID", 0);
                                            cmd.Parameters.AddWithValue("@bodega", parametros.bodega);
                                            cmd.Parameters.Add("@Result", SqlDbType.Int);
                                            cmd.Parameters.Add("@ResultMsj", SqlDbType.VarChar, 255);
                                            cmd.Parameters["@Result"].Direction = System.Data.ParameterDirection.Output;
                                            cmd.Parameters["@ResultMsj"].Direction = System.Data.ParameterDirection.Output;
                                            cmd.CommandTimeout = 60;
                                            SqlConnection.Open();
                                            cmd.ExecuteNonQuery();
                                            SqlConnection.Close();
                                        }

                                    }
                                    else
                                    {
                                        ServiceSQL dataginv = new ServiceSQL("sp_inventarioDesalida", true);
                                        dataginv.SetParameters("@Accion", "INSERT");
                                        dataginv.SetParameters("@ID", Det.ID);
                                        dataginv.SetParameters("@ID_INV", Det.ID_INV);
                                        dataginv.SetParameters("@no_controls", ControlS);
                                        dataginv.SetParameters("@no_parte", InformacionInventario.Rows[0]["no_parte"]);
                                        dataginv.SetParameters("@descripcion", InformacionInventario.Rows[0]["descripcion"]);
                                        dataginv.SetParameters("@unidad", InformacionInventario.Rows[0]["unidad"]);
                                        dataginv.SetParameters("@UserAdd", Det.UserAdd);
                                        dataginv.SetParameters("@Bodega", InformacionInventario.Rows[0]["bodega"]);
                                        dataginv.SetParameters("@peso", InformacionInventario.Rows[0]["peso"]);
                                        dataginv.SetParameters("@Serie", InformacionInventario.Rows[0]["serie"]);
                                        dataginv.SetParameters("@Seccion", InformacionInventario.Rows[0]["seccion"]);
                                        dataginv.SetParameters("@numero_referencia", InformacionInventario.Rows[0]["numero_referencia"]);
                                        dataginv.SetParameters("@no_controle", InformacionInventario.Rows[0]["no_control"]);
                                        dataginv.SetParameters("@cantidad_bulto", InformacionInventario.Rows[0]["cantidad_bulto"]);
                                        dataginv.SetParameters("@unidad_bulto", InformacionInventario.Rows[0]["unidad_bulto"]);
                                        dataginv.SetParameters("@LOTE_TARIMA", InformacionInventario.Rows[0]["lote_tarima"]);
                                        dataginv.SetParameters("@LOTE_CLIENTE", InformacionInventario.Rows[0]["lote_cliente"]);
                                        dataginv.SetParameters("@LOTE", InformacionInventario.Rows[0]["lote"]);
                                        dataginv.SetParameters("@PACKLIST", InformacionInventario.Rows[0]["packlist"]);
                                        dataginv.SetParameters("@Cantidad_Salida", InformacionInventario.Rows[0]["cantidad_salida"]);
                                        DataTable AuxGuia = dataginv.GetDataTable();
                                    }


                                }
                            }
                        }
                    }

                }
                else
                {
                    Resp.Rows.Add("0", "system error, save arrival can not be register");
                }

            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string AMBC_Entrada(string datos)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                ServiceSQL data = new ServiceSQL("SP_UI_Entrada", true);
                string Accion = ValidaAccion(parametros.ID, parametros.Del, parametros.Select);
                if (Accion == "INSERT")
                {
                    string Prefijo = "IN" + DateTime.Now.ToString("yyMMdd");
                    parametros.control = Prefijo + MetodosDB.GetLastOperationNum(Prefijo, "Entrada");
                }
                data.SetParameters("@Accion", Accion);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@control", parametros.control);
                data.SetParameters("@bodegaId", parametros.bodegaId);
                data.SetParameters("@fecha_llegada", parametros.fecha_llegada);
                data.SetParameters("@hora_llegada", parametros.hora_llegada);
                data.SetParameters("@cliente", parametros.cliente);
                data.SetParameters("@bl", parametros.bl);
                data.SetParameters("@factura", parametros.factura);
                data.SetParameters("@referencia_cliente", parametros.referencia_cliente);
                data.SetParameters("@entrada", parametros.entrada);
                data.SetParameters("@linea", parametros.linea);
                data.SetParameters("@caja", parametros.caja);
                data.SetParameters("@sellos", parametros.sellos);
                data.SetParameters("@comentarios", parametros.comentarios);
                data.SetParameters("@total_tarimas", parametros.total_tarimas);
                data.SetParameters("@USER", parametros.USER);
                data.SetParameters("@numero_orden", parametros.numero_orden);
                data.SetParameters("@gate_pass", parametros.gatepass);
                data.SetParameters("@po", parametros.po);
                data.SetParameters("@danada", parametros.danada);
                data.SetParameters("@pl", parametros.pl);
                data.SetParameters("@UnidadG", parametros.UnidadG);
                data.SetParameters("@Status", parametros.Status);
                data.SetParameters("@Directo", parametros.Directo);
                data.SetParameters("@Total_Tarimas2", parametros.total_tarimas);
                data.SetParameters("@Fecha_Descar", parametros.Fecha_Descar);
                data.SetParameters("@IniD", parametros.IniD);
                data.SetParameters("@FinD", parametros.FinD);
                data.SetParameters("@CAPTURAFINALIZADA", parametros.CAPTURAFINALIZADA);
                data.SetParameters("@Transbordo", parametros.Transbordo);
                Resp = data.GetDataTable();
                if (Resp.Rows.Count > 0)
                {
                    if (Accion != "SELECT")
                    {
                        if (Resp.Rows[0]["Exito"].ToString() == "1")
                        {
                            if (parametros.Transbordo)
                            {
                                ServiceSQL datac = new ServiceSQL("SpiU_ChargesWms", true);
                                datac.SetParameters("@ID", 0);
                                datac.SetParameters("@Control", parametros.control);
                                datac.SetParameters("@Concepto", 84);
                                datac.SetParameters("@Cantidad", 1);
                                datac.SetParameters("@Para", "CUSTOMER");
                                datac.SetParameters("@Responsable", 1);
                                datac.SetParameters("@Bodega", 1);
                                datac.SetParameters("@Mpg", "");
                                datac.SetParameters("@Delete", 0);
                                datac.SetParameters("@UserID", parametros.USER);
                                datac.SetParameters("@Referencia", parametros.referencia_cliente);
                                datac.SetParameters("@ClienteID", parametros.cliente);
                                datac.GetExecuteNonQueryR();
                            }
                            /*if (parametros.Detalle.Length > 0)
                            {  
                                if (Accion == "DELETE" || Accion == "UPDATE")
                                {
                                    ServiceSQL datadel = new ServiceSQL("spD_Detentry", true);
                                    datadel.SetParameters("@noControl", parametros.control);
                                    datadel.GetExecuteNonQueryR();
                                }
                                if (Accion == "UPDATE")
                                {

                                    foreach (inventariovivo Det in parametros.Detalle)
                                    {
                                        ServiceSQL dataginv = new ServiceSQL("sp_inventariovivo", true);
                                        dataginv.SetParameters("@Accion", "INSERT");
                                        dataginv.SetParameters("@ID", Det.ID);
                                        dataginv.SetParameters("@no_control", Det.no_control);
                                        dataginv.SetParameters("@bodega", Det.bodega);
                                        dataginv.SetParameters("@serie", Det.serie);
                                        dataginv.SetParameters("@no_parte", Det.no_parte);
                                        dataginv.SetParameters("@descripcion", Det.descripcion);
                                        dataginv.SetParameters("@numero_referencia", Det.numero_referencia);
                                        dataginv.SetParameters("@cantidad", Det.cantidad);
                                        dataginv.SetParameters("@cantidad_disponible", Det.cantidad_disponible);
                                        dataginv.SetParameters("@unidad", Det.unidad);
                                        dataginv.SetParameters("@peso", Det.peso);
                                        dataginv.SetParameters("@seccion", Det.seccion);
                                        dataginv.SetParameters("@rack", Det.rack);
                                        dataginv.SetParameters("@no_controlS", Det.no_controlS);
                                        dataginv.SetParameters("@cantidad_salida", Det.cantidad_salida);
                                        dataginv.SetParameters("@USER", Det.USER);
                                        dataginv.SetParameters("@no_pallet", Det.no_pallet);
                                        dataginv.SetParameters("@no_parte_c", Det.no_parte_c);
                                        dataginv.SetParameters("@rma", Det.rma);
                                        dataginv.SetParameters("@Packlist", Det.Packlist);
                                        dataginv.SetParameters("@Cliente", Det.Cliente);
                                        dataginv.SetParameters("@cantidad_bulto", Det.cantidad_bulto);
                                        dataginv.SetParameters("@unidad_bulto", Det.unidad_bulto);
                                        dataginv.SetParameters("@Damage", Det.Damage);
                                        dataginv.SetParameters("@HAZMAT", Det.HAZMAT);
                                        dataginv.SetParameters("@STATUS", Det.STATUS);
                                        dataginv.SetParameters("@EXPIRATIONDATE", Det.EXPIRATIONDATE);
                                        dataginv.SetParameters("@cantidad_retencion", Det.cantidad_retencion);
                                        dataginv.SetParameters("@codigo_retencion", Det.codigo_retencion);
                                        dataginv.SetParameters("@lote_tarima", Det.lote_tarima);
                                        dataginv.SetParameters("@temperature", Det.temperature);
                                        dataginv.SetParameters("@lote_cliente", Det.lote_cliente);
                                        dataginv.SetParameters("@CANTIDAD_RENTENCION", Det.cantidad_retencion);
                                        dataginv.SetParameters("@LOTE", Det.LOTE);
                                        dataginv.SetParameters("@HAZMAT_CODE", Det.HAZMAT_CODE);
                                        dataginv.SetParameters("@ParteID", Det.ParteID);
                                        DataTable AuxGuia = dataginv.GetDataTable();
                                    }

                                }
                            }*/
                            if (parametros.PckList.Length >= 0)
                            {
                                if (Accion == "DELETE" || Accion == "UPDATE")
                                {
                                    ServiceSQL datadelpl = new ServiceSQL("spD_PackEntry", true);
                                    datadelpl.SetParameters("@noControl", parametros.control);
                                    datadelpl.GetExecuteNonQueryR();
                                }
                                if (Accion == "UPDATE")
                                {
                                    foreach (string Pkl in parametros.PckList)
                                    {
                                        ServiceSQL dataPk = new ServiceSQL("spI_EntradaPckList", true);
                                        dataPk.SetParameters("@Entrada", parametros.control);
                                        dataPk.SetParameters("@Packlist", Pkl);
                                        dataPk.SetParameters("@UserInsert", parametros.USER);
                                        dataPk.GetExecuteNonQueryR();
                                    }
                                }
                            }
                        }
                    }

                }
                else
                {
                    Resp.Rows.Add("0", "system error, save entry can not be register");
                }

            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        public string ValidaAccion(int id, int del, int select)
        {
            string Operacion = "INSERT";

            if (id > 0)
            {
                Operacion = "UPDATE";
            }
            if (del == 1)
            {
                Operacion = "DELETE";
            }
            if (select == 1)
            {
                Operacion = "SELECT";
            }

            return Operacion;
        }
        [WebMethod]
        public string ImprimeGatePass(string IdCaratula, int Type)
        {
            try
            {
                string nomarch = "GATEPASS_" + IdCaratula.Replace("/", "-") + "_" + IdCaratula + ".pdf";
                ServiceSQL data = new ServiceSQL("SPS_InfoBasicallegada", true);
                data.SetParameters("@LlegadaID", IdCaratula);
                data.SetParameters("@OP", Type);
                DataTable dt = data.GetDataTable();

                if (dt.Rows.Count > 0)
                {
                    string document = PDF_Pase.GenerarReporte(nomarch, dt, Type);
                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };
                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string GenerarReportePickList(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<TrazabilidadJansa.clases.EntradaBodega>(datos);
                string nomarch = "PL_" + parametros.control.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("PDF_PickList", true);
                data.SetParameters("@noControl", parametros.control);
                data.SetParameters("@bodega", parametros.bodegaId);
                DataTable dt = data.GetDataTable();

                if (dt.Rows.Count > 0)
                {
                    string document = "";


                    document = PDF_PickList.GenerarReporte(nomarch, parametros, dt);

                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string GenerarEtiquetaSerie(string StrNoControl, string Packing, string
            BodegaID, string ClienteID)
        {

            string document = "";
            try
            {
                string nomarch = "LBL_Master_" + StrNoControl.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("Dst_spr_etiquetaBulto", true);
                data.SetParameters("@noControl", StrNoControl);
                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    document = PDF_EtMercanciaSerie.GenerarReporte(nomarch, dt, Packing, BodegaID, ClienteID);
                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = "";
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string GenerarEtiquetasEntrada(string StrNoControl, string Packing, string
            TipoImpresion, string EntradaID, string BodegaID,
            string Desde, string Hasta, string TotalBultos)
        {
            string document = "";
            try
            {
                SQLDBConn.Crearconexion("ConectJensa");
                string nomarch = "Label_" + TipoImpresion + "_" + StrNoControl.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("PDF_ImpresionesBultoPartes", true);
                data.SetParameters("@noControl", StrNoControl);
                data.SetParameters("@Type", TipoImpresion);
                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    if (TipoImpresion == "Series")
                    {
                        document = PDF_EtMercancia.GenerarReporte(nomarch, dt, Packing, BodegaID);

                    }
                    else if (TipoImpresion == "Entry")
                    {
                        document = PDF_EtCaratula.GenerarReporte(nomarch, dt, Desde, Hasta, TotalBultos, BodegaID);

                    }
                    else if (TipoImpresion == "Folder")
                    {
                        document = PDF_EtControlFolder.GenerarReporte(nomarch, dt);
                    }
                    else
                    {
                        document = PDF_EtPallets.GenerarReporte(nomarch, dt, Desde, Hasta, TotalBultos, BodegaID);
                    }

                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = "";
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string GenerarEtiquetaCaratulaExpediente(string StrNoControl, string Packing, string
TipoImpresion, string EntradaID, string BodegaID, string Desde, string Hasta, string TotalBultos)
        {
            try
            {
                string nomarch = "LBLC_" + TipoImpresion + "_" + StrNoControl.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("Dst_spr_etiquetaBulto", true);
                data.SetParameters("@noControl", StrNoControl);
                DataTable dt = data.GetDataTable();

                if (dt.Rows.Count > 0)
                {
                    string document = PDF_EtCaratulaExpediente.GenerarReporte(nomarch, dt, Desde, Hasta, TotalBultos, BodegaID);
                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string GenerarEtiquetaTrailerSalida(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<TrazabilidadJansa.clases.Salidas>(datos);
                string nomarch = "LBL_Pallet_" + parametros.OC.Replace("/", "-") + "_" + parametros.caja + ".pdf";
                ServiceSQL data = new ServiceSQL("PDF_etiquetaTrailerSalida", true);
                data.SetParameters("@OC", parametros.OC);
                data.SetParameters("@No_Control", parametros.no_control);
                data.SetParameters("@Opcion", parametros.caja);

                DataTable dt = data.GetDataTable();

                if (dt.Rows.Count > 0)
                {
                    string document = PDF_EtTrailerSalida.GenerarReporte(nomarch, dt);
                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };
                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string GenerarEtiquetaPalletSalida(string StrNoControl, string StrPallet, string Bodega)
        {
            try
            {
                string nomarch = "LBL_Pallet_" + StrNoControl.Replace("/", "-") + "_" + StrPallet + ".pdf";
                ServiceSQL data = new ServiceSQL("PDF_EtiquetaSalida", true);
                data.SetParameters("@noControl", StrNoControl);
                data.SetParameters("@Pallet", StrPallet);
                DataTable dt = data.GetDataTable();

                if (dt.Rows.Count > 0)
                {
                    string document;

                    document = PDF_EtPalletSalida.GenerarReporte(nomarch, dt, StrPallet, Bodega, StrNoControl);


                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };
                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }



        //REFACTORIZAR ESTOS METODOS
        [WebMethod]
        public string EliminarPackininglist(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                SQLDBConn.Crearconexion("ConectJensa");
                string InfoEntrada = SQLDBConn.DevolverValor("SELECT COUNT(PACKLIST) FROM inventariovivo WHERE PACKLIST = '" + parametros.PckList + "'");
                if (Convert.ToInt32(InfoEntrada) > 0)
                {
                    resp.Response = "You cannot delete a packing list that has records in inventory.";
                    resp.Success = false;
                }
                else
                {
                    resp.Success = true;
                }

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string ObtieneDatosCatalogos(string strTipoCatalogo, string strValor, string ParamExtra = "0")
        {
            try
            {
                ServiceSQL data = new ServiceSQL("sps_obtenercatalogos", true);
                data.SetParameters("@tipoCatalogo", strTipoCatalogo);
                data.SetParameters("@valor", strValor);
                data.SetParameters("@ParamExtra", ParamExtra);
                DataTable dt = data.GetDataTable();

                resp.Response = dt;
                resp.Success = false;

                if (dt.Rows.Count > 0)
                    resp.Success = true;

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string ObtieneDatosOficina()
        {

            try
            {
                ServiceSQL data = new ServiceSQL("Dst_spS_CatOficina", true);
                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string PalletsUsadasDirectas(string EntryNO)
        {

            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                string Query = "select no_pallet from Pallets where no_pallet like '" + EntryNO + "%'";
                SQLDBConn.Crearconexion("ConectJensa");
                Resp = SQLDBConn.DevolverTabla(Query);
            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }

        [WebMethod]
        public string EliminarOficina(int numero)
        {
            try
            {
                ServiceSQL data = new ServiceSQL("Dst_spD_CatOficina", true);
                data.SetParameters("@ID", numero);
                data.GetExecuteNonQueryR();
                resp.Success = true;

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string LastBundleS(string Salida)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                string Query = "select no_pallet from Pallets where no_pallet =" +
                     " (select top 1 no_pallet from inventarioDesalida where no_controls =" +
                     " '" + Salida + " ' and no_pallet is not null order by id desc) and fecha_cierre is null";
                SQLDBConn.Crearconexion("ConectJensa");
                DataTable Res = SQLDBConn.DevolverTabla(Query);
                if (Res.Rows.Count > 0)
                {
                    Resp.Rows.Add("1", Res.Rows[0][0].ToString());
                }
                else
                {
                    Resp.Rows.Add("0", "");
                }

            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }

        [WebMethod]
        public string VerificarSalida(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                SQLDBConn.Crearconexion("ConectJensa");
                string InfoEntrada = SQLDBConn.DevolverValor("select directo from salidas where no_control ='" + parametros.control + "'");
                if (InfoEntrada == "True")
                {
                    if (parametros.bl == "I")
                    {
                        resp.Response = "Cannot delete an entry that already has a picklist";
                        resp.Success = true;
                    }
                    else
                    {
                        resp.Success = false;
                    }
                }
                else
                {
                    resp.Success = false;
                }


                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string ConteoPallets(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<OrdenesDeCarga>(datos);
                SqlConnection sqlcon = new SqlConnection("ConectJensa");
                SqlCommand sqlCommand = new SqlCommand();

                DataTable dtpallets = new DataTable();
                sqlCommand.CommandText = "Dst_spS_ConteoPallets";
                sqlCommand.Parameters.AddWithValue("@OCID", parametros.Id);
                sqlCommand.CommandTimeout = 96000;
                sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
                sqlCommand.Connection = sqlcon;
                sqlcon.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(sqlCommand);
                adapter.Fill(dtpallets);
                sqlcon.Close();

                resp.Success = true;
                resp.Response = dtpallets;

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string VerificarPalletReinicio(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Salidas>(datos);
                SqlConnection sqlcon = new SqlConnection("ConectJensa");
                SqlCommand sqlCommand = new SqlCommand();

                DataTable dtpallets = new DataTable();
                sqlCommand.CommandText = "Dst_spS_VerificarPallets";
                sqlCommand.Parameters.AddWithValue("@Pallet", parametros.sellos);
                sqlCommand.Parameters.AddWithValue("@OCID", parametros.OC);
                sqlCommand.Parameters.AddWithValue("@Opcion", '1');
                sqlCommand.CommandTimeout = 96000;
                sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
                sqlCommand.Connection = sqlcon;
                sqlcon.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(sqlCommand);
                adapter.Fill(dtpallets);
                sqlcon.Close();

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string VerificarPallet(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Salidas>(datos);
                SqlConnection sqlcon = new SqlConnection("ConectJensa");
                SqlCommand sqlCommand = new SqlCommand();

                if (parametros.no_control != parametros.caja)
                {
                    resp.Response = "Scanned trailer does not correspond to that of the loading order.";
                    resp.Success = false;
                }
                else
                {
                    DataTable dtpallets = new DataTable();
                    sqlCommand.CommandText = "Dst_spS_VerificarPallets";
                    sqlCommand.Parameters.AddWithValue("@Pallet", parametros.gps);
                    sqlCommand.Parameters.AddWithValue("@OCID", parametros.OC);
                    sqlCommand.Parameters.AddWithValue("@consecutivePalletFlag", parametros.no_control);
                    sqlCommand.CommandTimeout = 96000;
                    sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
                    sqlCommand.Connection = sqlcon;
                    sqlcon.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlCommand);
                    adapter.Fill(dtpallets);
                    sqlcon.Close();

                    if (dtpallets.Rows.Count > 0 && dtpallets.Rows[0]["respuesta"].ToString() == "10")
                    {
                        resp.Success = true;
                        resp.Response = dtpallets.Rows[0]["respuesta"].ToString();
                    }
                    else
                    {
                        resp.Success = false;
                        resp.Response = " Duplicate or incorrect pallet";
                    }
                }


                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string EliminarTrailerlist(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                SQLDBConn.Crearconexion("ConectJensa");
                string InfoEntrada = SQLDBConn.DevolverValor("SELECT COUNT(PACKLIST) FROM DST_INVENTARIO WHERE PACKLIST = '" + parametros.PckList + "'");
                if (Convert.ToInt32(InfoEntrada) > 0)
                {
                    resp.Response = "You cannot delete a trailer that has records in inventory.";
                    resp.Success = false;
                }
                else
                {
                    resp.Success = true;
                }

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string EliminarPackin(string datos)
        {
            try
            {//CE0000367/24
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                SQLDBConn.Crearconexion("ConectJensa");
                DataTable InfoEntrada = SQLDBConn.DevolverTabla("select * from OrdenesDeCarga where  (CANCELADA = 0 or Cancelada is null) and id in(" +
                        "select Orden_carga from Pallets where no_pallet in " +
                        "(select no_pallet from inventarioDesalida where no_controls = '" + parametros.control + "'))");
                if (InfoEntrada.Rows.Count > 0)
                {
                    resp.Response = "Cannot delete an picklist that already has a load order";
                    resp.Success = false;
                }
                else
                {

                    ServiceSQL data = new ServiceSQL("spUI_CancelarPick", true);
                    data.SetParameters("@Folio_Salida", parametros.numero_orden);
                    data.SetParameters("@UserId", parametros.USER);
                    data.GetExecuteNonQueryR();
                    resp.Success = true;
                }

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string CancelarOC(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<OrdenesDeCarga>(datos);

                ServiceSQL data = new ServiceSQL("spUI_CancelaOC", true);
                data.SetParameters("@OCID", parametros.Id);
                data.SetParameters("@Opcion", parametros.Select);
                data.SetParameters("@UserId", parametros.UserAdd);
                data.GetExecuteNonQueryR();
                resp.Success = true;

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string ObtieneDatosEntrada(string control, string bodega)
        {
            try
            {
                ServiceSQL data = new ServiceSQL("Dst_spS_Entry", true);
                data.SetParameters("@control", control);
                data.SetParameters("@bodega", bodega);
                DataTable dt = data.GetDataTable();

                resp.Response = dt;
                resp.Success = false;

                if (dt.Rows.Count > 0)
                    resp.Success = true;

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string ObtieneDatosMercanciaEntrada(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<inventariovivo>(datos);
                ServiceSQL data = new ServiceSQL("Dst_spS_EntryDetail", true);
                data.SetParameters("@control", parametros.no_control);
                data.SetParameters("@bodega", parametros.bodega);
                data.SetParameters("@pcklist", parametros.Packlist);
                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }


        [WebMethod]
        public string ObtienePackingLists(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<inventariovivo>(datos);
                ServiceSQL data = new ServiceSQL("Dst_sps_packinglist", true);
                data.SetParameters("@control", parametros.no_controlS);
                data.SetParameters("@bodega", parametros.bodega);
                DataTable dt = data.GetDataTable();

                resp.Response = dt;
                resp.Success = false;

                if (dt.Rows.Count > 0)
                    resp.Success = true;

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }


        [WebMethod]
        public string EditPackingList(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<inventariovivo>(datos);
                ServiceSQL data = new ServiceSQL("Dst_spu_packingList", true);
                data.SetParameters("@Packing", parametros.Packlist);
                data.SetParameters("@PackingNew", parametros.Packlist);
                data.SetParameters("@noControl", parametros.no_control);
                data.GetExecuteNonQueryR();

                string mensaje = "UPDATE";
                resp.Success = true;
                resp.ErrorMessage = mensaje;

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string ObtieneDatosMonitorSalida(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<List<Parametros>>(datos);
                ServiceSQL data = new ServiceSQL("Dst_spS_OutsMonitor", true);
                data.SetParameters("@fechaInicio", parametros[0].StrFechaInicio);
                data.SetParameters("@fechaFinal", parametros[0].StrFechaFinal);
                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }


        [WebMethod]
        public string ObtieneDatosInventario(string ClienteID, string Bodega, string SortType)
        {
            try
            {
                ServiceSQL data = new ServiceSQL("Dst_spS_Inventory", true);
                data.SetParameters("@ClienteID", ClienteID);
                data.SetParameters("@Bodega", Bodega);
                data.SetParameters("@SortType", SortType);



                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string ObtienedatosSalidas(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<inventariovivo>(datos);
                ServiceSQL data = new ServiceSQL("Dst_spS_ShippingDeparture", true);
                data.SetParameters("@control", parametros.no_controlS);
                data.SetParameters("@bodega", parametros.bodega);
                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string GenerarOrdenDeCarga(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<List<EntradaBodega>>(datos);
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ConectJensa"].ConnectionString;
                SqlConnection Conection = new SqlConnection(connectionString);

                List<string> control = new List<string>();
                foreach (EntradaBodega registrosalida in parametros)
                {
                    control.Add(registrosalida.control);
                }
                var control2 = string.Join(",", control);

                SqlCommand cmd = new SqlCommand("Dst_spUI_OrdenDeCarga", Conection);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Pallet", "");
                cmd.Parameters.AddWithValue("@Carrier", parametros[0].linea);
                cmd.Parameters.AddWithValue("@Caja", parametros[0].caja);
                cmd.Parameters.AddWithValue("@Cliente", parametros[0].cliente);
                cmd.Parameters.AddWithValue("@User", parametros[0].USER);
                cmd.Parameters.AddWithValue("@Cierre", 0);
                cmd.Parameters.AddWithValue("@OCID", 0);
                cmd.Parameters.AddWithValue("@bodega", parametros[0].bodegaId);
                cmd.Parameters.AddWithValue("@ControlS", control2);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters.Add("@ResultMsj", SqlDbType.VarChar, 255);
                cmd.Parameters["@Result"].Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters["@ResultMsj"].Direction = System.Data.ParameterDirection.Output;
                cmd.CommandTimeout = 60;
                Conection.Open();
                cmd.ExecuteNonQuery();
                Conection.Close();
                resp.Success = true;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }


        [WebMethod]
        public string ActualizaRealtimeOC(string OCID, string BodegaID, string FechaSalida, string HoraSalida)
        {
            try
            {
                DataTable dt = UtileriasJJ.TablaResponse();
                SQLDBConn.Crearconexion("ConectJensa");
                if (SQLDBConn.Ejecutar("UPDATE OrdenesDeCarga set" +
                    " Fecha_salida_real ='" + FechaSalida + "', Hora_Salida_real='" + HoraSalida + "' " +
                    " where Id=" + OCID + " and Bodega=" + BodegaID))
                {
                    dt.Rows.Add("1", "Departure Date/Tme Updated Successfully");
                }
                else
                {
                    dt.Rows.Add("0", "Departure Date/Tme can not be Updated");
                }
                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string GetQRCode(string pallet)
        {
            try
            {
                ServiceSQL data = new ServiceSQL("Dst_spS_PalletQRCode", true);
                data.SetParameters("@pallet", pallet);

                string respuesta = data.GetExecuteEscalar("DEFAULT").ToString();
                return respuesta;

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string ObtieneDatosMercanciaSalida(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<inventarioDesalida>(datos);
                ServiceSQL data = new ServiceSQL("spS_PickListDetalle", true);
                data.SetParameters("@control", parametros.no_controls);
                data.SetParameters("@bodega", parametros.Bodega);
                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string RegistrarCarrier(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                ServiceSQL data = new ServiceSQL("Dst_spI_Carrier", true);
                data.SetParameters("@carrier", parametros.linea);
                data.SetParameters("@UserInsert", parametros.USER);
                data.SetParameters("@tipo", parametros.bl);

                DataTable dt = data.GetDataTable();

                resp.Response = dt;
                resp.Success = true;

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string ObtieneDatosPickListMonitor(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<List<Parametros>>(datos);
                ServiceSQL data = new ServiceSQL("spS_PickinListMonitor", true);
                data.SetParameters("@fechaInicio", parametros[0].StrFechaInicio);
                data.SetParameters("@fechaFinal", parametros[0].StrFechaFinal);
                data.SetParameters("@ClienteID", parametros[0].ClienteID);
                data.SetParameters("@Bodega", parametros[0].StrBodega);
                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string ValidaOrdenDeCarga(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                ServiceSQL data = new ServiceSQL("Dst_sp_ValidaOrdenDeCarga", true);
                data.SetParameters("@Carrier", parametros.linea);
                data.SetParameters("@Trailer", parametros.caja);
                DataTable dt = data.GetDataTable();

                if (dt.Rows.Count > 0)
                {
                    resp.Response = data.GetDataTable();
                    resp.Success = true;
                }
                else
                {
                    resp.Success = false;
                }

                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string RegistraValidacionSeries(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                ServiceSQL data = new ServiceSQL("spU_ValidateSerialNumbers", true);
                data.SetParameters("@opcion", parametros.sellos);
                data.SetParameters("@control", parametros.control);
                data.SetParameters("@bodega", parametros.bodegaId);
                data.SetParameters("@linea", parametros.linea);
                data.SetParameters("@caja", parametros.caja);
                data.SetParameters("@trackingBOL", parametros.bl);
                data.SetParameters("@gps", parametros.entrada);
                data.SetParameters("@packing", parametros.Fecha_Descar);
                data.SetParameters("@usuario", parametros.USER);
                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    resp.Response = data.GetDataTable();
                    resp.Success = true;
                }
                else
                {
                    resp.Success = false;
                }
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string EdicionPackList(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Salidas>(datos);
                ServiceSQL data = new ServiceSQL("Dst_spU_EditPack", true);
                data.SetParameters("@control", parametros.no_control);
                data.SetParameters("@bodega", parametros.bodega);
                data.SetParameters("@linea", parametros.linea);
                data.SetParameters("@caja", parametros.caja);
                data.SetParameters("@trackingBOL", parametros.trackingBOL);
                data.SetParameters("@gps", parametros.gps);
                data.SetParameters("@consignatario", parametros.Consignatario);
                data.SetParameters("@tipof", parametros.TipoF);
                data.SetParameters("@coment", parametros.placas);
                data.SetParameters("@sello", parametros.sellos);
                data.SetParameters("@placas", parametros.placas);
                data.SetParameters("@shipto", parametros.shipto);
                data.SetParameters("@usuario", parametros.USER_ADD);
                data.SetParameters("@PO", parametros.PO);
                data.SetParameters("@OrderNumber", parametros.ORDERNUMBER);
                data.SetParameters("@Reference", parametros.OC);
                data.GetExecuteNonQueryR();
                resp.Success = true;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string ObtienePallet(string datos)
        {
            try
            {

                var parametros = JsonConvert.DeserializeObject<Pallets>(datos);
                SQLDBConn.Crearconexion("ConectJensa");
                DataTable InfoEntrada = SQLDBConn.DevolverTabla("select * from OrdenesDeCarga where  (CANCELADA = 0 or Cancelada is null) and id in(" +
                       "select Orden_carga from Pallets where no_pallet in " +
                       "(select no_pallet from inventarioDesalida where no_controls = '" + parametros.No_ControlS + "'))");

                if (InfoEntrada.Rows.Count > 0)
                {

                    resp.ErrorMessage = "Cannot generate a pallet because this control already added to a load order";
                    resp.Success = false;
                }
                else
                {
                    ServiceSQL data = new ServiceSQL("sp_Pallets", true);
                    data.SetParameters("@opcion", parametros.D3);
                    data.SetParameters("@noPallet", parametros.no_pallet);
                    data.SetParameters("@usuario", parametros.USER_ADD);
                    data.SetParameters("@TipoBulto", parametros.TipoBulto);
                    data.SetParameters("@Bodega", parametros.Secuencia);
                    DataTable dt = data.GetDataTable();
                    resp.Response = dt;
                    resp.Success = true;
                }

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };
            }
            return JsonConvert.SerializeObject(resp, Formatting.None);
        }
        public DataTable ObtienePalletObj(Pallets parametros)
        {
            DataTable dt = new DataTable();
            try
            {
                SQLDBConn.Crearconexion("ConectJensa");
                DataTable InfoEntrada = SQLDBConn.DevolverTabla("select * from OrdenesDeCarga where  (CANCELADA = 0 or Cancelada is null) and id in(" +
                       "select Orden_carga from Pallets where no_pallet in " +
                       "(select no_pallet from inventarioDesalida where no_controls = '" + parametros.No_ControlS + "'))");

                if (InfoEntrada.Rows.Count > 0)
                {

                    resp.ErrorMessage = "Cannot generate a pallet because this control already added to a load order";
                    resp.Success = false;
                }
                else
                {
                    ServiceSQL data = new ServiceSQL("sp_Pallets", true);
                    data.SetParameters("@opcion", parametros.D3);
                    data.SetParameters("@noPallet", parametros.no_pallet);
                    data.SetParameters("@usuario", parametros.USER_ADD);
                    data.SetParameters("@TipoBulto", parametros.TipoBulto);
                    data.SetParameters("@Bodega", parametros.Secuencia);
                    dt = data.GetDataTable();

                }

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };
            }
            return dt;
        }
        [WebMethod]
        public string CancelarPickList(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                ServiceSQL data = new ServiceSQL("Dst_sp_CancelarPickList", true);
                data.SetParameters("@opcion", parametros.Status);
                data.SetParameters("@customerPO", parametros.po);
                data.SetParameters("@control", parametros.control);
                data.SetParameters("@bodega", parametros.bodegaId);
                data.SetParameters("@usuario", parametros.USER);
                data.GetExecuteNonQueryR();
                resp.Success = true;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string DeparturePickList(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                ServiceSQL data = new ServiceSQL("Dst_sp_DeparturePickList", true);
                data.SetParameters("@control", parametros.control);
                data.SetParameters("@bodega", parametros.bodegaId);
                data.SetParameters("@usuario", parametros.USER);
                data.GetExecuteNonQueryR();
                resp.Success = true;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string CerrarOc(string datos)
        {
            try
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ConectJensa"].ConnectionString;
                SqlConnection SqlConnection = new SqlConnection(connectionString);
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                SqlCommand cmd = new SqlCommand("spUI_OrdenDeCarga", SqlConnection);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Pallet", parametros.control);
                cmd.Parameters.AddWithValue("@Carrier", 0);
                cmd.Parameters.AddWithValue("@Caja", 0);
                cmd.Parameters.AddWithValue("@Cliente", 0);
                cmd.Parameters.AddWithValue("@User", parametros.USER);
                cmd.Parameters.AddWithValue("@Cierre", 1);
                cmd.Parameters.AddWithValue("@OCID", parametros.Status);
                cmd.Parameters.AddWithValue("@bodega", parametros.bodegaId);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters.Add("@ResultMsj", SqlDbType.VarChar, 255);
                cmd.Parameters["@Result"].Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters["@ResultMsj"].Direction = System.Data.ParameterDirection.Output;
                cmd.CommandTimeout = 60;
                SqlConnection.Open();
                cmd.ExecuteNonQuery();
                SqlConnection.Close();
                resp.Success = true;
                resp.ErrorMessage = "Load order " + parametros.control + " has been close succesfully!";
                DescuentoInventario(parametros.FinD);
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string DescuentoInventario(string OCID)
        {
            try
            {

                ServiceSQL data = new ServiceSQL("Dst_spU_DescuentoInventario", true);
                data.SetParameters("@OCID", int.Parse(OCID));

                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string ObtieneDatosDepartureMonitor(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<List<Parametros>>(datos);
                ServiceSQL data = new ServiceSQL("spS_OCMonitor", true);
                data.SetParameters("@fechaInicio", parametros[0].StrFechaInicio);
                data.SetParameters("@fechaFinal", parametros[0].StrFechaFinal);
                data.SetParameters("@ClienteID", parametros[0].ClienteID);
                data.SetParameters("@Bodega", parametros[0].StrBodega);

                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string ObtieneDatosDepartureMonitorNested(string OCID)
        {
            try
            {
                ServiceSQL data = new ServiceSQL("spS_DetalleOCAnidado", true);
                data.SetParameters("@OCID", int.Parse(OCID));
                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string ObtieneDatosBitacoraNested(string control)
        {
            try
            {
                ServiceSQL data = new ServiceSQL("Dst_spS_ReporteBitacoraNested", true);
                data.SetParameters("@control", control);
                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string ObtieneDatosDepartureMonitorNestedMercancia(string datos)
        {
            try
            {


                var parametros = JsonConvert.DeserializeObject<Salidas>(datos);
                ServiceSQL data = new ServiceSQL("SPS_AnidadaPalletInfo", true);
                data.SetParameters("@ControlS", parametros.no_control);
                data.SetParameters("@ControlSalida", parametros.packing);




                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string ObtienedatosInventarioDetalle(string entrada)
        {
            try
            {
                var parametrosentrada = JsonConvert.DeserializeObject<List<EntradaBodega>>(entrada);
                List<string> control = new List<string>();
                foreach (EntradaBodega registroentrada in parametrosentrada)
                {
                    control.Add(registroentrada.control);
                }
                var control2 = string.Join(",", control);
                ServiceSQL data = new ServiceSQL("Dst_spS_ObtienedatosInventarioDetalle", true);
                data.SetParameters("@Control", control2);
                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string ObtienedatosInventarioSalidaDetalle(string entrada)
        {
            try
            {
                ServiceSQL data = new ServiceSQL("Dst_spS_ObtienedatosInventarioSalidaDetalle", true);
                data.SetParameters("@Control", entrada);
                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string ObtieneFolioOC(string OcId)
        {
            try
            {
                SQLDBConn.Crearconexion("ConectJensa");
                DataTable dt = SQLDBConn.DevolverTabla("select Oc.Folio" +

                    " from OrdenesDeCarga Oc " +

                    " where oc.Id = " + OcId);

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }


        [WebMethod]
        public string ObtieneDatosOC(string OcId)
        {
            try
            {
                SQLDBConn.Crearconexion("ConectJensa");
                DataTable dt = SQLDBConn.DevolverTabla("select Oc.Caja, L.tranombre as Linea," +
                    " C.Nom as Cliente " +
                    " from OrdenesDeCarga Oc " +
                    " left join transfer L on L.traclave = OC.Carrier " +
                    " left join Cliente C on C.id = Oc.Cliente " +
                    " where oc.Id = " + OcId);

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string ObtieneDatosMercanciaSalidaScan(string OCid, bool consecutivePalletFlag)
        {
            try
            {
                ServiceSQL data = new ServiceSQL("SP_UI_EscenosOc", true);
                data.SetParameters("@OCID", OCid);
                data.SetParameters("@ConsecutivePalletFlag", consecutivePalletFlag);
                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string ObtieneDatosDepartureMonitorNestedPallet(string OC)
        {
            try
            {

                ServiceSQL data = new ServiceSQL("spS_palletsDeOC", true);
                data.SetParameters("@ControlS", OC);
                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string ObtieneDatosReporte(string datos)
        {


            try
            {
                string sp = "";
                var parametros = JsonConvert.DeserializeObject<Parametros>(datos);
                switch (parametros.StrReporte)
                {
                    case 1:
                        sp = "Dst_spS_ReporteEntradas";
                        System.Diagnostics.Debug.WriteLine("Dst_spS_ReporteEntradas");
                        break;
                    case 2:
                        sp = "Dst_spS_ReporteSalidas";
                        System.Diagnostics.Debug.WriteLine("Dst_spS_ReporteSalidas");
                        break;
                    case 3:
                        sp = "Dst_spS_ReporteFisico";
                        System.Diagnostics.Debug.WriteLine("Dst_spS_ReporteFisico");
                        break;
                    case 4:
                        sp = "Dst_spS_ReporteInventarioCiclico";
                        System.Diagnostics.Debug.WriteLine("Dst_spS_ReporteInventarioCiclico");
                        break;
                    case 5:
                        sp = "Dst_spS_ReporteCostos";
                        break;
                    case 6:
                        sp = "Dst_spS_ReporteCargos";
                        break;
                    case 7:
                        sp = "Dst_spS_ReporteBitacora";
                        break;
                    case 8:
                        sp = "Dst_spS_ReporteDespachos";
                        break;
                    case 9:
                        sp = "Dst_spS_ReporteInventarioAgrupado";
                        System.Diagnostics.Debug.WriteLine("Dst_spS_ReporteInventarioAgrupado");
                        break;
                    case 10:
                        sp = "Dst_spS_ReporteHistorico";
                        break;
                    case 11:
                        sp = "Dst_spS_ReporteInventarioxSKU";
                        System.Diagnostics.Debug.WriteLine("Dst_spS_ReporteInventarioxSKU");
                        break;
                    default:
                        break;
                }
                ServiceSQL data = new ServiceSQL(sp, true);
                data.SetParameters("@fechaInicio", parametros.StrFechaInicio + " 00:00:00");
                data.SetParameters("@fechaFinal", parametros.StrFechaFinal + " 23:59:59");
                data.SetParameters("@ClienteID", parametros.ClienteID);
                data.SetParameters("@Bodega", parametros.StrBodega);
                if (parametros.StrReporte == 6)
                {
                    data.SetParameters("@OP", parametros.StrTipo);
                    data.SetParameters("@Control", parametros.StrReferencia);
                }

                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string ObtieneDatosNP(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<inventariovivo>(datos);
                ServiceSQL data = new ServiceSQL("Dst_spS_DatosNP", true);
                data.SetParameters("@numParte", parametros.no_parte);
                data.SetParameters("@clienteID", parametros.Cliente);
                resp.Response = data.GetDataTable();
                resp.Success = true;
                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string DatosOC(string OCID)
        {
            DataTable TableResponese = UtileriasJJ.TablaResponse();
            try
            {
                SQLDBConn.Crearconexion("ConectJensa");
                string OOFolio = SQLDBConn.DevolverValor("Select Folio from OrdenesDeCarga where id =" + OCID);
                if (OOFolio != "")
                {
                    TableResponese.Rows.Add("1", OOFolio);
                }
                else
                {
                    TableResponese.Rows.Add("0", "OC not found!");
                }
            }
            catch (Exception ex)
            {
                TableResponese.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(TableResponese);
        }

        [WebMethod]
        public string EnviaNotificacionSalidas(EntradaBodega parametros, string ncontrolS, string bodega)
        {
            //correo 
            try
            {
                string envia = SQLDBConn.DevolverValor("" +
                     "select ISNULL(NotificaCaga,0) as Envio from Clientes where Cliente_id  = (select cliente from salidas where no_control ='" + ncontrolS + "')");

                string ListaEmail = UtileriasJJ.ListaMailsInternosNotificacion("NotificaCaga");
                if (envia == "True")
                {

                    string emailcliente = SQLDBConn.DevolverValor("SELECT EMAIL FROM CLIENTES WHERE Cliente_id=(select top 1 cliente from salidas where no_control='" + ncontrolS + "')");

                    ListaEmail += ";" + emailcliente;

                }

                ServiceSQL data = new ServiceSQL("Dst_spS_Salida", true);
                data.SetParameters("@controlS", ncontrolS);
                data.SetParameters("@bodega", parametros.bodegaId);
                DataTable dt = data.GetDataTable();

                if (dt.Rows.Count > 0)
                {
                    string linkcorreo = "";

                    List<Archivo> ListaArchivos = new List<Archivo>();


                    ServiceSQL dataNoti;
                    dataNoti = new ServiceSQL("Dst_sp_NotificacionSorting", true);

                    dataNoti.SetParameters("@controlS", ncontrolS);
                    dataNoti.SetParameters("@bodega", parametros.bodegaId);
                    DataTable dtNoti = dataNoti.GetDataTable();

                    string Detalle = dtNoti.Rows[0]["DETALLE"].ToString() +
                        "<tr><td>Link Digital: <a href=" + linkcorreo + ">" + ncontrolS + "</a></td></tr>" +
                        "</tbody></table>";

                    EnviosMail.SendMail("",
                    dtNoti.Rows[0]["SUBJECT"].ToString(),
                     "",
                     ListaEmail,
                     false,
                    "",
                     false, ListaArchivos,
                     "Notificacion_Generica.html",
                     "Sorting Notice",
                     "",
                     "Sorting Notice"
                     );


                    resp.ErrorMessage = "Mail send succesfully!";
                    resp.Success = true;
                }
                else
                {
                    resp.Success = true;
                    resp.ErrorMessage = "Cant send mail!";
                }
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string EnviaNotificacionSeries(string datos)
        {
            try
            {
                //correo 2
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                SQLDBConn.Crearconexion("ConectJensa");
                string envia = SQLDBConn.DevolverValor("" +
                    "select ISNULL(NotificaSurtido,0) as Envio from Cliente where Cliente_id  = (select cliente from salidas where no_control ='" + parametros.control + "')");
                string cc = "";
                string ListaEmail = "desarrollo@jensagroup.com";
                //string ListaEmail = UtileriasJJ.ListaMailsInternosNotificacion("NotificaSurtido");

                /* if (envia == "True")
                 {
                     cc = System.Configuration.ConfigurationManager.AppSettings["DistribucionCliente"];

                     string emailcliente = SQLDBConn.DevolverValor("SELECT EMAIL FROM CLIENTES WHERE Cliente_id=(select top 1 cliente from salidas where no_control='" + parametros.control + "')");

                     ListaEmail += ";" + emailcliente;
                 }*/

                ServiceSQL data = new ServiceSQL("PDF_PickList", true);
                data.SetParameters("@noControl", parametros.control);
                data.SetParameters("@bodega", parametros.bodegaId);
                DataTable dt = data.GetDataTable();

                if (dt.Rows.Count > 0)
                {
                    List<Archivo> ListaArchivos = new List<Archivo>();
                    string DataGeneral = "<table style='width:65%;align-content:center;'>" +
                        "<tr><td colspan='3'>You are notified that the pickin/sorting has been completed </td></tr>" +
                        "<tr><td colspan='3'>Control No: &nbsp; " + dt.Rows[0]["no_control"].ToString() + "</td></tr>" +
                        "<tr><td colspan='3'>Validation Date: &nbsp; " + dt.Rows[0][1].ToString() + "&nbsp;Hour: &nbsp;" + dt.Rows[0][2].ToString() + "</td></tr>" +
                        "<tr><td colspan='3'>Customer: &nbsp;" + dt.Rows[0]["Nom"].ToString() + "</td></tr>" +
                        "<tr><td colspan='3'>Carrier: &nbsp;" + dt.Rows[0]["Linea"].ToString() + "</td></tr>" +
                        "<tr><td>Trailer: &nbsp; " + dt.Rows[0]["caja"].ToString() + "</td><td>Seals: &nbsp; " + dt.Rows[0]["sellos"].ToString() + "</td><td>Qty: &nbsp; " + dt.Rows[0]["qty"].ToString() + "</td></tr>" +
                        "<tr><td  colspan='3' >Ship to: &nbsp;" + dt.Rows[0]["shipto"].ToString() + "</td></tr>" +
                        "<tr><td  colspan='3' >Special Instructions: &nbsp;" + dt.Rows[0]["especial_instructions"].ToString() + "</td></tr>" +
                    "</table>";
                    string Detalle = "<table style='width:85%;align-content:center;'><thead><tr>";

                    Detalle += "<th style = 'border-bottom: 1px solid #000'>Part</th>" +
               "<th style='border-bottom: 1px solid #000'>Description</th>" +
               "<th style='border-bottom: 1px solid #000'>Reference Number</th>" +
               "<th style = 'border-bottom: 1px solid #000'>Serial Number </th>" +
               "<th style='border-bottom: 1px solid #000'>Quantity</th>" +
               "<th style='border-bottom: 1px solid #000'>Unit</th>" +
               "<th style='border-bottom: 1px solid #000'>Weight</th>" +
               "<th style='border-bottom: 1px solid #000'>Section</th>" +
                       "</tr><thead><tbody>";
                    string PackiActual = "";
                    foreach (DataRow dr in dt.Rows)
                    {




                        Detalle += "<tr style='text-align: center'><td>" + dr["no_parte"].ToString() + "</td> ";


                        Detalle +=
                                "<td style='text-align: center'>" + dr["descripcion"].ToString() + "</td> " +
                                "<td style='text-align: center'>" + dr["numero_referencia"].ToString() + "</td> " +
                                 "<td style='text-align: center'>" + dr["serie"].ToString() + "</td> " +
                                "<td style='text-align: center'>" + dr["cantidad_salida"].ToString() + "</td> " +
                                "<td style='text-align: center'>" + dr["descripcion"].ToString() + "</td> " +
                                "<td style='text-align: center'>" + dr["peso"].ToString() + "</td> " +
                                "<td style='text-align: center'>" + dr["Seccion"].ToString() + "</td></tr> ";
                        PackiActual = dr["Packlist"].ToString();
                    }
                    Detalle += "</tbody></table>";
                    var docBL = JsonConvert.DeserializeObject<StandardResponse>(GenerarReporte(datos));
                    EnviosMail.SendMail("",
                    "Pick List Validation Notice ||" + parametros.control,
                     cc,
                     ListaEmail,
                     false,
                     "",
                     false, ListaArchivos,
                     "Notificacion_Generica.html",
                     "Part Number Validation Notice",
                     "",
                     "Part Number Validation Notice");


                    resp.ErrorMessage = "Mail send succesfully!";
                    resp.Success = true;
                }
                else
                {
                    resp.Success = true;
                    resp.ErrorMessage = "Cant send mail!";
                }

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string EnviaNotificacionSalidaEmbarque(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                SQLDBConn.Crearconexion("ConectJensa");
                string envia = SQLDBConn.DevolverValor("" +
                    "select ISNULL(NotificaCaga,0) as Envio from Clientes where Cliente_id  = (select cliente from  OrdenesDeCarga where folio ='" + parametros.control + "')");

                string ListaEmail = UtileriasJJ.ListaMailsInternosNotificacion("NotificaCaga");
                string cc = "";
                if (envia == "True")
                {
                    cc = System.Configuration.ConfigurationManager.AppSettings["DistribucionCliente"];

                    string emailcliente = SQLDBConn.DevolverValor("SELECT EMAIL FROM CLIENTES WHERE Cliente_id=(select cliente from  OrdenesDeCarga where folio='" + parametros.control + "')");

                    ListaEmail += ";" + emailcliente;
                }
                ServiceSQL data = new ServiceSQL("Dst_spR_RelSalida", true);
                data.SetParameters("@FolioOC", parametros.control);
                data.SetParameters("@bodega", parametros.bodegaId);
                DataTable dt = data.GetDataTable();

                if (dt.Rows.Count > 0)
                {
                    string linkcorreo = "";
                    List<Archivo> ListaArchivos = new List<Archivo>();

                    ServiceSQL dataNoti;
                    dataNoti = new ServiceSQL("Dst_sp_NotificacionSalidaEmbarque", true);



                    dataNoti.SetParameters("@FolioOC", parametros.control);
                    dataNoti.SetParameters("@bodega", parametros.bodegaId);
                    DataTable dtNoti = dataNoti.GetDataTable();

                    string Detalle = dtNoti.Rows[0]["DETALLE"].ToString() +
                        "<tr><td>Link Digital: <a href=" + linkcorreo + ">" + parametros.control + "</a></td></tr>" +
                        "</tbody></table>";
                    var docBL = JsonConvert.DeserializeObject<StandardResponse>(GenerarReporte(datos));
                    EnviosMail.SendMail("",
                    dtNoti.Rows[0]["SUBJECT"].ToString(),
                     "",
                     ListaEmail,
                     false,
                     "",
                     false, ListaArchivos,
                     "Notificacion_Generica.html",
                     "Loading Notice",
                     "",
                     "Loading Notice");

                    resp.ErrorMessage = "Mail send succesfully!";
                    resp.Success = true;
                }
                else
                {
                    resp.Success = true;
                    resp.ErrorMessage = "Cant send mail!";
                }
                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string EnviaNotificacionRecibo(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                string envia = SQLDBConn.DevolverValor("" +
                     "select ISNULL(NotificaArribo,0) as Envio from Clientes where Cliente_id  = (select cliente from dst_entrada where no_control ='" + parametros.control + "')");

                string ListaEmail = UtileriasJJ.ListaMailsInternosNotificacion("NotificaArribo");
                string cc = "";
                if (envia == "True")
                {
                    cc = System.Configuration.ConfigurationManager.AppSettings["DistribucionCliente"];

                    string emailcliente = SQLDBConn.DevolverValor("SELECT EMAIL FROM CLIENTES WHERE Cliente_id=(select top 1 cliente from dst_entrada where no_control='" + parametros.control + "')");

                    ListaEmail += ";" + emailcliente;

                }

                ServiceSQL data = new ServiceSQL("Dst_spR_EntryBL", true);
                data.SetParameters("@noControl", parametros.control);
                data.SetParameters("@bodega", parametros.bodegaId);
                data.SetParameters("@Notificado", 1);
                DataTable dt = data.GetDataTable();

                if (dt.Rows.Count > 0)
                {
                    string linkcorreo = "";

                    List<Archivo> ListaArchivos = new List<Archivo>();

                    ServiceSQL dataNoti = new ServiceSQL("Dst_sp_NotificacionRecibo", true);
                    dataNoti.SetParameters("@control", parametros.control);
                    dataNoti.SetParameters("@bodega", parametros.bodegaId);
                    DataTable dtNoti = dataNoti.GetDataTable();

                    string Detalle = dtNoti.Rows[0]["DETALLE"].ToString() +
                        "<tr><td>Link Digital: <a href=" + linkcorreo + ">" + parametros.control + "</a></td></tr>" +
                        "</tbody></table>";

                    var docBL = JsonConvert.DeserializeObject<StandardResponse>(GenerarReporte(datos));
                    EnviosMail.SendMail("",
                    dtNoti.Rows[0]["SUBJECT"].ToString(),
                     "",
                     ListaEmail,
                     false,
                    "",
                     false, ListaArchivos,
                     "Notificacion_Generica.html",
                     "Arrival Notice",
                     "",
                     "Arrival Notice");


                    resp.ErrorMessage = "Mail send succesfully!";
                    resp.Success = true;
                }
                else
                {
                    resp.Success = true;
                    resp.ErrorMessage = "Cant send mail!";
                }
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }


        [WebMethod]
        public string GenerarReportePackingSlip(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                string nomarch = "PS_" + parametros.control.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("Dst_spR_PackingSlip", true);
                data.SetParameters("@noControl", parametros.control);
                data.SetParameters("@bodega", parametros.bodegaId);
                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    string document = PDF_PackinSlip.GenerarReporte(nomarch, parametros, dt);
                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string GenerarReporte(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                string nomarch = "BL_" + parametros.control.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("Dst_spR_EntryBL", true);
                data.SetParameters("@noControl", parametros.control);
                data.SetParameters("@bodega", parametros.bodegaId);
                DataTable dt = data.GetDataTable();


                if (dt.Rows.Count > 0)
                {
                    string document = PDF_EntrBL.GenerarReporte(nomarch, parametros, dt);
                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string DeletePackingList(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                ServiceSQL data = new ServiceSQL("Dst_spD_packingList", true);
                data.SetParameters("@Control", parametros.control);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@PackingList", parametros.PckList);
                data.SetParameters("@Bodega", parametros.bodegaId);
                data.SetParameters("@User", parametros.USER);
                data.GetExecuteNonQueryR();

                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    resp.Response = dt;
                }

                string mensaje = "UPDATE";
                resp.Success = true;
                resp.ErrorMessage = mensaje;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }


        [WebMethod]
        public string currentLocation(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Salidas>(datos);
                ServiceSQL data = new ServiceSQL("Dst_spUI_moveLocation", true);
                data.SetParameters("@CurrentLocation", parametros.gps);
                data.SetParameters("@Opcion", 1);
                data.GetExecuteNonQueryR();

                DataTable dt = data.GetDataTable();
                resp.Success = false;
                if (dt.Rows.Count > 0)
                {
                    resp.Response = dt;
                    resp.Success = true;
                }

                string mensaje = "UPDATE";

                resp.ErrorMessage = mensaje;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }





        [WebMethod]
        public string GenerarReporteBL(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                string nomarch = "BLS_" + parametros.control.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("PDF_BlRpt", true);
                data.SetParameters("@noControl", parametros.control);
                data.SetParameters("@bodega", parametros.bodegaId);
                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    string document = PDF_BL.GenerarReporte(nomarch, parametros, dt);
                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }


        [WebMethod]
        public string GenerarReportePACKING(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                string nomarch = "PL_" + parametros.control.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("PDF_spR_PackingList", true);
                data.SetParameters("@noControl", parametros.control);
                data.SetParameters("@bodega", parametros.bodegaId);
                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    string document = PDF_PackingList.GenerarReporte(nomarch, parametros, dt);
                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string GenerarReporteRELSALIDA(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                string nomarch = "RS_" + parametros.control.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("PDF_spR_RelSalida", true);
                data.SetParameters("@FolioOC", parametros.control);
                data.SetParameters("@bodega", parametros.bodegaId);
                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    string document = PDF_RelSalida.GenerarReporte(nomarch, parametros, dt);
                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }



        [WebMethod]
        public string GenerarEtiquetaPalletMerc(string StrNoControl, string Packing, string
            TipoImpresion, string EntradaID, string BodegaID, string Desde, string Hasta, string TotalBultos, int btn2, int Consecutivo)
        {

            string document = "";
            try
            {

                bool consecutivePalletFlag = false;
                SQLDBConn.Crearconexion("ConectJensa");

                DataTable consecutivePalletFlagResult = SQLDBConn.DevolverTabla($"(select ISNULL(consecutive_pallet, '') as consecutivePallet from clientes where Cliente_id=(select e.cliente from [dbo].[dst_entrada] e where e.no_control ='{StrNoControl}'))");

                //System.Diagnostics.Debug.WriteLine("consecutive flag: ");


                if (consecutivePalletFlagResult.Rows.Count > 0 && consecutivePalletFlagResult.Rows[0]["consecutivePallet"].ToString() != "")
                {
                    System.Diagnostics.Debug.WriteLine("consecutive flag: " + consecutivePalletFlagResult.Rows[0]["consecutivePallet"]);
                    consecutivePalletFlag = (bool)consecutivePalletFlagResult.Rows[0]["consecutivePallet"];
                }



                string nomarch = "LBL_" + TipoImpresion + "_" + StrNoControl.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("Dst_spr_etiquetaBulto", true);
                data.SetParameters("@noControl", StrNoControl);
                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    if (TipoImpresion == "Series")
                    {
                        if (consecutivePalletFlag == true)
                        {
                            System.Diagnostics.Debug.WriteLine("consecutive flag: true");
                            document = PDF_EtMercanciaConsecutivePallet.GenerarReporte(nomarch, dt, Packing, BodegaID);
                        }
                        else
                        {

                            if (btn2 == 1)
                            {

                                document = PDF_EtMercancia2.GenerarReporte(nomarch, dt, Packing, BodegaID);
                            }
                            else
                            {

                                document = PDF_EtMercancia.GenerarReporte(nomarch, dt, Packing, BodegaID);

                            }

                        }

                    }

                    else
                    {
                        document = PDF_EtPallets.GenerarReporte(nomarch, dt, Desde, Hasta, TotalBultos, BodegaID);
                    }

                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = "";
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string GenerarEtiquetaControl(string OC_ID)
        {
            string document = "";
            try
            {
                string nomarch = "LBL_Control_" + OC_ID.Replace("/", "-") + ".pdf";
                SQLDBConn.Crearconexion("ConectJensa");

                DataTable dt = SQLDBConn.DevolverTabla("select * from OrdenesDeCarga where id = " + OC_ID);
                if (dt.Rows.Count > 0)
                {
                    document = PDF_EtControlFolder.GenerarReporte(nomarch, dt, true);

                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = "";
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {

                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string GenerarEtiquetaCaratula(string StrNoControl, string Packing, string
    TipoImpresion, string EntradaID, string BodegaID, string Desde, string Hasta, string TotalBultos)
        {
            try
            {
                string nomarch = "LBLC_" + TipoImpresion + "_" + StrNoControl.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("Dst_spr_etiquetaBulto", true);
                data.SetParameters("@noControl", StrNoControl);
                DataTable dt = data.GetDataTable();

                if (dt.Rows.Count > 0)
                {
                    string document = PDF_EtCaratula.GenerarReporte(nomarch, dt, Desde, Hasta, TotalBultos, BodegaID);
                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string GenerarReporteCostosEntrada(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Parametros>(datos);
                string nomarch = "CF_" + parametros.StrReferencia.Replace("/", "-") + ".pdf";

                DataTable dtEntrada = new DataTable();
                DataTable dtSalida = new DataTable();
                string ControlE = "";
                string ControlS = "";
                SQLDBConn.Crearconexion("ConectJensa");
                DataTable InfoCliente = SQLDBConn.DevolverTabla("select * from Clientes where cliente_id = " + parametros.ClienteID);
                if (parametros.StrTipo == "DISPATCHS")
                {
                    ServiceSQL data = new ServiceSQL("Dst_spS_Cargos", true);
                    data.SetParameters("@Control", parametros.StrReferencia);
                    dtSalida = data.GetDataTable();
                    DataTable InfoEntrada = SQLDBConn.DevolverTabla("select no_controle from inventarioDesalida where no_controls = '" + parametros.StrReferencia + "'");
                    if (InfoEntrada.Rows.Count > 0)
                    {
                        ServiceSQL data2 = new ServiceSQL("Dst_spS_Cargos", true);
                        data2.SetParameters("@Control", InfoEntrada.Rows[0]["no_controle"].ToString());
                        dtEntrada = data2.GetDataTable();
                        ControlE = InfoEntrada.Rows[0]["no_controle"].ToString();
                    }
                    ControlS = parametros.StrReferencia;
                }
                if (parametros.StrTipo == "ARRIVALS")
                {
                    ServiceSQL data = new ServiceSQL("Dst_spS_Cargos", true);
                    data.SetParameters("@Control", parametros.StrReferencia);
                    dtEntrada = data.GetDataTable();
                    DataTable InfoSalida = SQLDBConn.DevolverTabla("select no_controls from inventarioDesalida where no_controle = '" + parametros.StrReferencia + "'");
                    if (InfoSalida.Rows.Count > 0)
                    {
                        ServiceSQL data2 = new ServiceSQL("Dst_spS_Cargos", true);
                        data2.SetParameters("@Control", InfoSalida.Rows[0]["no_controls"].ToString());
                        dtSalida = data2.GetDataTable();
                        ControlS = InfoSalida.Rows[0]["no_controls"].ToString();
                    }
                    ControlE = parametros.StrReferencia;
                }

                if (dtEntrada.Rows.Count > 0 || dtSalida.Rows.Count > 0)
                {
                    string document = PDF_CostoXControl.GenerarReporte(nomarch, parametros,
                        dtEntrada, dtSalida, InfoCliente, ControlE, ControlS);
                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string GenerarReporteCargosAlmacenaje(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Parametros>(datos);
                string nomarch = "CA_" + parametros.StrReferencia.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("Dst_spS_ReporteCostosXCliente", true);
                data.SetParameters("@fechaInicio", parametros.StrFechaInicio);
                data.SetParameters("@fechaFinal", parametros.StrFechaFinal);
                data.SetParameters("@ClienteID", parametros.ClienteID);
                data.SetParameters("@Bodega", parametros.StrBodega);
                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    string documentB64 = PDF_ReporteAlmacenaje.GenerarReporte(nomarch, parametros, dt);

                    resp.Response = documentB64;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string GenerarReporteBitacora(string datos)
        {
            //paso 4
            try
            {
                var parametros = JsonConvert.DeserializeObject<Parametros>(datos);
                string nomarch = "Log_" + parametros.StrReferencia.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("Dst_spS_ReporteBitacoraPDF", true);
                data.SetParameters("@fechaInicio", parametros.StrFechaInicio);
                data.SetParameters("@fechaFinal", parametros.StrFechaFinal);
                data.SetParameters("@ClienteID", parametros.ClienteID);
                data.SetParameters("@Bodega", parametros.StrBodega);

                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    string documentB64 = PDF_RptDistribucion.Reporte(nomarch, parametros, dt);

                    resp.Response = documentB64;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
                //return nomarch;

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string GenerarReporteEntrada(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Parametros>(datos);
                string nomarch = "Log_" + parametros.StrReferencia.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("Dst_spS_ReporteEntradas", true);
                data.SetParameters("@fechaInicio", parametros.StrFechaInicio);
                data.SetParameters("@fechaFinal", parametros.StrFechaFinal);
                data.SetParameters("@ClienteID", parametros.ClienteID);
                data.SetParameters("@Bodega", parametros.StrBodega);


                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    string documentB64 = PDF_RptEntradas.GenerarReporte(nomarch, parametros, dt);

                    resp.Response = documentB64;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
                //return nomarch;

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string GenerarReporteSalidas(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Parametros>(datos);
                string nomarch = "Log_" + parametros.StrReferencia.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("Dst_spS_ReporteSalidas", true);
                data.SetParameters("@fechaInicio", parametros.StrFechaInicio);
                data.SetParameters("@fechaFinal", parametros.StrFechaFinal);
                data.SetParameters("@ClienteID", parametros.ClienteID);
                data.SetParameters("@Bodega", parametros.StrBodega);

                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    string documentB64 = PDF_RptSalidas.GenerarReporte(nomarch, parametros, dt);

                    resp.Response = documentB64;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
                //return nomarch;

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string GenerarReporteInventario(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Parametros>(datos);
                string nomarch = "Log_" + parametros.StrReferencia.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("Dst_spS_ReporteFisico", true);
                data.SetParameters("@fechaInicio", parametros.StrFechaInicio);
                data.SetParameters("@fechaFinal", parametros.StrFechaFinal);
                data.SetParameters("@ClienteID", parametros.ClienteID);
                data.SetParameters("@Bodega", parametros.StrBodega);


                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    string documentB64 = PDF_RptInventario.GenerarReporte(nomarch, parametros, dt);

                    resp.Response = documentB64;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
                //return nomarch;

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string GenerarReporteSimplified(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Parametros>(datos);
                string nomarch = "Log_" + parametros.StrReferencia.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("Dst_spS_ReporteSimplified", true);
                data.SetParameters("@fechaInicio", parametros.StrFechaInicio);
                data.SetParameters("@fechaFinal", parametros.StrFechaFinal);
                data.SetParameters("@ClienteID", parametros.ClienteID);
                data.SetParameters("@Bodega", parametros.StrBodega);

                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    string documentB64 = PDF_RptSimplified.GenerarReporte(nomarch, parametros, dt);

                    resp.Response = documentB64;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
                //return nomarch;

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string GenerarReporteReciboCargo(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Parametros>(datos);
                string nomarch = "RC_" + parametros.StrReferencia.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("Dst_spS_ReciboCargo", true);
                data.SetParameters("@Id", parametros.ClienteID);
                data.SetParameters("@Control", parametros.StrReferencia);
                data.SetParameters("@Bodega", parametros.StrBodega);

                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    string document = PDF_ReciboCargo.GenerarReporte(nomarch, parametros, dt);
                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string ValidaSerie(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<inventariovivo>(datos);
                ServiceSQL dat = new ServiceSQL("Dst_sp_validaSerie", true);
                dat.SetParameters("@serie", parametros.serie);

                resp.Success = true;
                resp.Response = 0;

                if (dat.GetExecuteEscalar("DEFAULT").ToString().Equals("1"))
                {
                    resp.Success = false;
                    resp.Response = 1;
                }

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        /*[WebMethod]
        public string CargarCatalogo(string Catalogo, string Activo)
        {
            string query = "Exec Sps_CatalogosTbl '" + Catalogo + "', " + Activo + " ;";
            return UtileriasJJ.tablaserializada(UtileriasJJ.TableResults(query, "ConectJensa"));
        }*/
        [WebMethod]
        public string ClaveCargarCat(string ClaveValidacion)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                if (System.Configuration.ConfigurationManager.AppSettings["ClaveCargarCatalogo"].ToString() == ClaveValidacion)
                {
                    Resp.Rows.Add("1", "User Confimed");
                }
                else
                {
                    Resp.Rows.Add("0", "Wrong Password!");
                }

            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(Resp);
        }
        [WebMethod]
        public string CargarCatalogoCbo(string Catalogo, string Value, string Text, string Validacion, string Validacionfield)
        {
            return UtileriasJJ.DllhtmlSelect2(Catalogo, Value, Text, Validacion, Validacionfield);
        }
        [WebMethod]
        public string RegistraCliente(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Catalogos.Clientes>(datos);
                ServiceSQL data = new ServiceSQL("SpiU_CatClientes", true);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@NUMERO", parametros.NUMERO);
                data.SetParameters("@Nom", parametros.Nom);
                data.SetParameters("@Dir", parametros.Dir);
                data.SetParameters("@Dir2", parametros.Dir2);
                data.SetParameters("@Cd", parametros.Cd);
                data.SetParameters("@Pais", parametros.Pais);
                data.SetParameters("@Edo", parametros.Edo);
                data.SetParameters("@CP", parametros.CP);
                data.SetParameters("@Tel", parametros.Tel);
                data.SetParameters("@Fax", parametros.Fax);
                data.SetParameters("@Grupo", parametros.Grupo);
                data.SetParameters("@Email", parametros.Email);
                data.SetParameters("@RFC", parametros.RFC);
                data.SetParameters("@CURP", parametros.CURP);
                data.SetParameters("@CONTACTO", parametros.CONTACTO);
                data.SetParameters("@CLAVE", parametros.CLAVE);
                data.SetParameters("@SUSPENDIDO", parametros.Activo);
                data.SetParameters("@TerminoPago", parametros.TerminoPago);
                data.SetParameters("@DiasLibres", parametros.DiasLibres);
                data.SetParameters("@CostoCarton", parametros.CostoXCarton);
                data.SetParameters("@Delete", parametros.Delete);
                data.SetParameters("@UserID", parametros.StrUsuario);
                data.SetParameters("@NotArribo", parametros.NotificaArribo);
                data.SetParameters("@NotSurtido", parametros.NotificaSurtido);
                data.SetParameters("@NotCarga", parametros.NotificaCarga);
                data.SetParameters("@ConsecutivePallet", parametros.strConsecutivePallet);
                data.SetParameters("@PrePicking", parametros.strPrePicking);

                data.GetExecuteNonQueryR();
                string mensaje = "INSERT";
                if (parametros.ID > 0)
                    mensaje = "UPDATE";

                resp.Success = true;
                resp.ErrorMessage = mensaje;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string RegistraLinea(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Catalogos.Lineas>(datos);
                ServiceSQL data = new ServiceSQL("SpiU_CatLineas", true);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@Nombre", parametros.Nombre);
                data.SetParameters("@Direccion", parametros.Direccion);
                data.SetParameters("@Cp", parametros.Cp);
                data.SetParameters("@Ciudad", parametros.Ciudad);
                data.SetParameters("@Contacto", parametros.Contacto);
                data.SetParameters("@Telefono", parametros.Telefono);
                data.SetParameters("@Email", parametros.Email);
                data.SetParameters("@Edo", parametros.Edo);
                data.SetParameters("@SCAC", parametros.SCAC);
                data.SetParameters("@Pais", parametros.Pais);
                data.SetParameters("@Activo", parametros.Activo);
                data.SetParameters("@Delete", parametros.Delete);
                data.SetParameters("@UserID", parametros.StrUsuario);
                data.GetExecuteNonQueryR();
                string mensaje = "INSERT";
                if (parametros.ID > 0)
                    mensaje = "UPDATE";

                resp.Success = true;
                resp.ErrorMessage = mensaje;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string RegistraParte(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Catalogos.Partes>(datos);
                ServiceSQL data = new ServiceSQL("SpiU_CatNoParte", true);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@numero_parte", parametros.numero_parte);
                data.SetParameters("@numero_parte_prov", parametros.numero_parte_prov);
                data.SetParameters("@fru_description", parametros.fru_description);
                data.SetParameters("@weightlbs", parametros.weightlbs);
                data.SetParameters("@Delete", parametros.Delete);
                data.SetParameters("@UserID", parametros.StrUsuario);
                data.SetParameters("@Activo", parametros.Activo);
                data.SetParameters("@ClienteID", parametros.clienteID);
                data.SetParameters("@PrecioUnitario", parametros.PrecioUnitario);
                data.SetParameters("@Unidad1", parametros.unidad1);
                data.SetParameters("@Unidad2", parametros.unidad2);
                data.SetParameters("@Cantidad1", parametros.cantidad1);
                data.SetParameters("@Cantidad2", parametros.cantidad2);
                data.SetParameters("@CustomerID", parametros.CustomerID);
                data.SetParameters("@Currency_Type", parametros.strCurrencyType);
                data.SetParameters("@Family", parametros.Family);
                data.GetExecuteNonQueryR();
                string mensaje = "INSERT";
                if (parametros.ID > 0)
                    mensaje = "UPDATE";

                resp.Success = true;
                resp.ErrorMessage = mensaje;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string RegistraCodigoRetencion(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Catalogos.CodigoRetencion>(datos);
                ServiceSQL data = new ServiceSQL("SpiU_CatCodigoRetencion", true);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@Codigo_Retencion", parametros.codigoRetencion);
                data.SetParameters("@Descripcion", parametros.descripcion);
                data.SetParameters("@Delete", parametros.Delete);
                data.SetParameters("@UserID", parametros.StrUsuario);
                data.SetParameters("@Activo", parametros.Activo);
                data.GetExecuteNonQueryR();
                string mensaje = "INSERT";
                if (parametros.ID > 0)
                    mensaje = "UPDATE";

                resp.Success = true;
                resp.ErrorMessage = mensaje;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string RegistraIncidencias(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Catalogos.Incidencias>(datos);
                ServiceSQL data = new ServiceSQL("SpiU_CatIncidencias", true);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@TypeIncident", parametros.TypeIncident);
                data.SetParameters("@Incident", parametros.Incident);
                data.SetParameters("@Delete", parametros.Delete);
                data.SetParameters("@UserID", parametros.StrUsuario);
                data.SetParameters("@Activo", parametros.Activo);
                data.GetExecuteNonQueryR();
                string mensaje = "INSERT";
                if (parametros.ID > 0)
                    mensaje = "UPDATE";

                resp.Success = true;
                resp.ErrorMessage = mensaje;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string RegistraSeccion(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Catalogos.Secciones>(datos);
                ServiceSQL data = new ServiceSQL("SpiU_CatSseccion", true);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@Descripcion", parametros.descripcion);
                data.SetParameters("@Rack", parametros.rack);
                data.SetParameters("@Family", parametros.family);
                data.SetParameters("@Delete", parametros.Delete);
                data.SetParameters("@UserID", parametros.StrUsuario);
                data.SetParameters("@Activo", parametros.Activo);
                data.GetExecuteNonQueryR();
                string mensaje = "INSERT";
                if (parametros.ID > 0)
                    mensaje = "UPDATE";

                resp.Success = true;
                resp.ErrorMessage = mensaje;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string EncryptDecrypt(string Cadena, string Opcion)
        {

            string referencia1 = SQLDBConn.DevolverValor("SELECT NO_CONTROL FROM DST_ENTRADA WHERE REFERENCIA='" + Cadena + "'");
            string referencia2 = SQLDBConn.DevolverValor("SELECT NO_CONTROL FROM DST_ENTRADA WHERE REFERENCIA_cliente='" + Cadena + "'");

            if (referencia1 == "")
            {
                if (referencia2 != "")
                {
                    Cadena = referencia2;
                }
            }
            else
            {
                Cadena = referencia1;
            }

            DataTable R = UtileriasJJ.TablaResponse();
            try
            {
                if (Opcion == "ENC")
                {
                    R.Rows.Add("1", UtileriasJJ.Encrypt(Cadena));
                }
                else
                {
                    R.Rows.Add("1", UtileriasJJ.Decrypt(Cadena));
                }
            }
            catch (Exception ex)
            {
                R.Rows.Add("0", "ERROR: " + ex.Message);
                throw;
            }
            return UtileriasJJ.tablaserializada(R);
        }
        [WebMethod]
        public string RegistraConsignatario(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Catalogos.Consignatario>(datos);
                ServiceSQL data = new ServiceSQL("SpiU_CatConsig", true);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@NUMERO", parametros.NUMERO);
                data.SetParameters("@Nom", parametros.Nom);
                data.SetParameters("@Dir", parametros.Dir);
                data.SetParameters("@Dir2", parametros.Dir2);
                data.SetParameters("@Cd", parametros.Cd);
                data.SetParameters("@Pais", parametros.Pais);
                data.SetParameters("@Edo", parametros.Edo);
                data.SetParameters("@CP", parametros.CP);
                data.SetParameters("@Tel", parametros.Tel);
                data.SetParameters("@Fax", parametros.Fax);
                data.SetParameters("@Email", parametros.Email);
                data.SetParameters("@RFC", parametros.RFC);
                data.SetParameters("@CURP", parametros.CURP);
                data.SetParameters("@CONTACTO", parametros.CONTACTO);
                data.SetParameters("@Activo", parametros.Activo);
                data.SetParameters("@Delete", parametros.Delete);
                data.SetParameters("@UserID", parametros.StrUsuario);
                data.SetParameters("@ClienteID", parametros.ClienteID);
                data.SetParameters("@CustomerID", parametros.CustomerID);
                data.GetExecuteNonQueryR();

                string mensaje = "INSERT";
                if (parametros.ID > 0)
                    mensaje = "UPDATE";

                resp.Success = true;
                resp.ErrorMessage = mensaje;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }


        [WebMethod]
        public string getSeccionById(string datos)
        {


            try
            {


                var parametros = JsonConvert.DeserializeObject<inventariovivo>(datos);
                SQLDBConn.Crearconexion("ConectJensa");
                DataTable consulta = SQLDBConn.DevolverTabla($"Select top 1 ID, DESCRIPCION from DST_CAT_SECCIONES where ID={parametros.seccion}");

                if (consulta.Rows.Count > 0)
                {


                    return UtileriasJJ.tablaserializada(consulta);

                }
                else
                {
                    return "";
                }

            }
            catch (Exception ex)
            {

                System.Diagnostics.Debug.WriteLine("ex: " + ex);
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }


        }

        [WebMethod]
        public string AsingaPallet(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<inventarioDesalida>(datos);
                ServiceSQL data = new ServiceSQL("spU_AsignaPallet", true);
                data.SetParameters("@noControl", parametros.no_controls);
                data.SetParameters("@NoParte", parametros.no_parte);
                data.SetParameters("@CantidaSalida", parametros.Cantidad_Salida);
                data.SetParameters("@BodegaId", parametros.Bodega);
                data.SetParameters("@Pallet", parametros.no_pallet);
                data.SetParameters("@noControle", parametros.no_controle);
                data.GetExecuteNonQueryR();
                string mensaje = "Pallet asigned sucessfully";
                resp.Success = true;
                resp.ErrorMessage = mensaje;

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }


        [WebMethod]
        public string AsingaOC(string datos)
        {
            DataTable TableRespuesta = UtileriasJJ.TablaResponse();
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);


                SQLDBConn.Crearconexion("ConectJensa");
                DataTable InfoEntrada = SQLDBConn.DevolverTabla("select * from OrdenesDeCarga where  (CANCELADA = 0 or Cancelada is null) and id in(" +
                        "select Orden_carga from Pallets where no_pallet in " +
                        "(select no_pallet from inventarioDesalida where no_controls = '" + parametros.control + "'))");

                if (InfoEntrada.Rows.Count > 0)
                {
                    TableRespuesta.Rows.Add("0", "Cannot add because already added to a load order");
                }
                else
                {
                    if (parametros.PckList.Length > 0)
                    {
                        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ConectJensa"].ConnectionString;
                        SqlConnection SqlConnection = new SqlConnection(connectionString);
                        foreach (string Pkl in parametros.PckList/*.Split(',')*/)
                        {
                            SqlCommand cmd = new SqlCommand("spUI_OrdenDeCarga", SqlConnection);
                            cmd.CommandType = System.Data.CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@Pallet", Pkl);
                            cmd.Parameters.AddWithValue("@ControlS", parametros.control);
                            cmd.Parameters.AddWithValue("@Carrier", parametros.linea);
                            cmd.Parameters.AddWithValue("@Caja", parametros.caja);
                            cmd.Parameters.AddWithValue("@Cliente", parametros.cliente);
                            cmd.Parameters.AddWithValue("@User", parametros.USER);
                            cmd.Parameters.AddWithValue("@Cierre", parametros.CAPTURAFINALIZADA);
                            cmd.Parameters.AddWithValue("@OCID", parametros.Select);
                            cmd.Parameters.AddWithValue("@bodega", parametros.bodegaId);
                            cmd.Parameters.Add("@Result", SqlDbType.Int);
                            cmd.Parameters.Add("@ResultMsj", SqlDbType.VarChar, 255);
                            cmd.Parameters["@Result"].Direction = System.Data.ParameterDirection.Output;
                            cmd.Parameters["@ResultMsj"].Direction = System.Data.ParameterDirection.Output;
                            cmd.CommandTimeout = 60;
                            SqlConnection.Open();
                            cmd.ExecuteNonQuery();
                            SqlConnection.Close();
                        }
                        TableRespuesta.Rows.Add("1", "Pallets/Bundles add to load order successfully");
                    }
                    else
                    {
                        TableRespuesta.Rows.Add("0", "Sin Informacion que Regresar!");
                    }
                }
            }
            catch (Exception ex)
            {
                TableRespuesta.Rows.Add("0", ex.Message);
            }
            return UtileriasJJ.tablaserializada(TableRespuesta);
        }
        [WebMethod]
        public string RegistraUsuario(string datos)
        {
            try
            {

                var parametros = JsonConvert.DeserializeObject<Catalogos.Usuario>(datos);
                ServiceSQL data = new ServiceSQL("SpiU_CatUser", true);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@Pwd", parametros.Pwd);
                data.SetParameters("@Name", parametros.Username);
                data.SetParameters("@Email", parametros.Email);
                data.SetParameters("@Delete", parametros.Delete);
                data.SetParameters("@UserID", parametros.StrUsuario);
                data.SetParameters("@Activo", parametros.Activo);
                data.SetParameters("@NotArribo", parametros.NotificaArribo);
                data.SetParameters("@NotSurtido", parametros.NotificaSurtido);
                data.SetParameters("@NotCarga", parametros.NotificaCarga);
                data.SetParameters("@Nivel", parametros.Nivel);
                data.SetParameters("@ClienteID", parametros.ClienteID);
                data.GetExecuteNonQueryR();
                string mensaje = "INSERT";
                if (parametros.ID > 0)
                    mensaje = "UPDATE";

                resp.Success = true;
                resp.ErrorMessage = mensaje;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string RegistraBodega(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Catalogos.Bodega>(datos);
                ServiceSQL data = new ServiceSQL("Dst_spUI_CatOficina", true);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@oficina", parametros.StrOficina);
                data.SetParameters("@direccion", parametros.StrDireccion);
                data.SetParameters("@direccion2", parametros.StrDireccion2);
                data.SetParameters("@ciudadEstado", parametros.StrCiudadEstado);
                data.SetParameters("@pais", parametros.StrPais);
                data.SetParameters("@cp", parametros.StrCp);
                data.SetParameters("@telefono", parametros.StrTelefono);
                data.SetParameters("@fax", parametros.StrFax);
                data.SetParameters("@paginaWeb", parametros.StrPaginaWeb);
                data.SetParameters("@prefijor", parametros.StrPrefijoR);
                data.SetParameters("@prefijod", parametros.StrPrefijoD);
                data.SetParameters("@prefijoc", parametros.StrPrefijoC);
                data.SetParameters("@usuario", parametros.StrUsuario);
                data.SetParameters("@ImprimeHeaderReporte", parametros.StrImHeaderReportes);
                data.SetParameters("@ImprimeHeaderEtq", parametros.StrImHeaderReportes);
                data.SetParameters("@Logo", parametros.StrLogoB64);
                if (parametros.StrLogoB64 == "")
                {
                    data.SetParameters("@ImprimeLogoReporte", 0);
                    data.SetParameters("@ImprimeLogoEtq", 0);
                }
                else
                {
                    data.SetParameters("@ImprimeLogoReporte", parametros.StrLogoHeaderReporte);
                    data.SetParameters("@ImprimeLogoEtq", parametros.StrLogoHeaderEtiq);
                }
                data.SetParameters("@Delete", parametros.Delete);
                data.SetParameters("@Activo", parametros.Activo);
                data.GetExecuteNonQueryR();

                string mensaje = "INSERT";
                if (parametros.ID > 0)
                    mensaje = "UPDATE";

                resp.Success = true;
                resp.ErrorMessage = mensaje;

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string RegistraEmpaque(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Catalogos.Empaques>(datos);
                ServiceSQL data = new ServiceSQL("SpiU_CatEmpaques", true);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@Descripcion", parametros.descripcion);
                data.SetParameters("@Delete", parametros.Delete);
                data.SetParameters("@UserID", parametros.StrUsuario);
                data.SetParameters("@Activo", parametros.Activo);
                data.GetExecuteNonQueryR();
                string mensaje = "INSERT";
                if (parametros.ID > 0)
                    mensaje = "UPDATE";

                resp.Success = true;
                resp.ErrorMessage = mensaje;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string RegistrarGasto(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Catalogos.Gastos>(datos);
                ServiceSQL data = new ServiceSQL("SpiU_CatGastos", true);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@Descripcion", parametros.descripcion);
                data.SetParameters("@Codigo", parametros.codigo);
                data.SetParameters("@Costo", parametros.costo);
                data.SetParameters("@Delete", parametros.Delete);
                data.SetParameters("@UserID", parametros.StrUsuario);
                data.SetParameters("@ClienteID", parametros.ClienteID);
                data.SetParameters("@Activo", parametros.Activo);
                data.GetExecuteNonQueryR();
                string mensaje = "INSERT";
                if (parametros.ID > 0)
                    mensaje = "UPDATE";

                resp.Success = true;
                resp.ErrorMessage = mensaje;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string RegistrarGrupo(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Catalogos.Grupos>(datos);
                ServiceSQL data = new ServiceSQL("SpiU_CatGrupos", true);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@GroupName", parametros.groupname);
                data.SetParameters("@Delete", parametros.Delete);
                data.GetExecuteNonQueryR();
                string mensaje = "INSERT";
                if (parametros.ID > 0)
                    mensaje = "UPDATE";

                resp.Success = true;
                resp.ErrorMessage = mensaje;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string RegistraTarifa(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Catalogos.Tarifa>(datos);
                ServiceSQL data = new ServiceSQL("SpiU_Tarifa_Almacen", true);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@Cliente", parametros.Cliente);
                data.SetParameters("@Unidad", parametros.Unidad);
                data.SetParameters("@Dias", parametros.Dias);
                data.SetParameters("@Costo", parametros.Costo);
                data.SetParameters("@Delete", parametros.Delete);
                data.SetParameters("@UserID", parametros.StrUsuario);
                data.GetExecuteNonQueryR();
                string mensaje = "INSERT";
                if (parametros.ID > 0)
                    mensaje = "UPDATE";

                resp.Success = true;
                resp.ErrorMessage = mensaje;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string GetTarifaCliente(string Clientes)
        {
            try
            {
                ServiceSQL data = new ServiceSQL("Dst_spS_Tarifa", true);
                data.SetParameters("@ClienteID", Clientes);
                resp.Response = data.GetDataTable();
                resp.Success = true;
                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string GetCargos(string Control)
        {
            try
            {
                ServiceSQL data = new ServiceSQL("Dst_spS_Cargos", true);
                data.SetParameters("@Control", Control);
                resp.Response = data.GetDataTable();
                resp.Success = true;
                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string RegistraCargos(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<Catalogos.Cargos>(datos);
                ServiceSQL data = new ServiceSQL("SpiU_Cargos", true);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@Control", parametros.Control);
                data.SetParameters("@Concepto", parametros.Concepto);
                data.SetParameters("@Cantidad", parametros.Cantidad);
                data.SetParameters("@Para", parametros.Para);
                data.SetParameters("@Responsable", parametros.Responsable);
                data.SetParameters("@Bodega", parametros.Bodega);
                data.SetParameters("@Mpg", parametros.Mpg);
                data.SetParameters("@Delete", parametros.Delete);
                data.SetParameters("@UserID", parametros.StrUsuario);
                data.SetParameters("@Referencia", parametros.Referencia);
                data.SetParameters("@ClienteID", parametros.ClienteID);
                data.GetExecuteNonQueryR();
                string mensaje = "INSERT";
                if (parametros.ID > 0)
                    mensaje = "UPDATE";

                resp.Success = true;
                resp.ErrorMessage = mensaje;
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }



        [WebMethod]
        public string GenerarReporteBLTransbordo(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                string nomarch = "BLS_" + parametros.control.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("Dst_spR_BLSalidaTransbordo", true);
                data.SetParameters("@noControl", parametros.control);
                data.SetParameters("@bodega", parametros.bodegaId);
                DataTable dt = data.GetDataTable();
                if (dt.Rows.Count > 0)
                {
                    string document = PDF_BLTransbordo.GenerarReporte(nomarch, parametros, dt);
                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string Subdivide(string datos)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                var parametros = JsonConvert.DeserializeObject<SubdivisionsBodega>(datos);
                ServiceSQL data = new ServiceSQL("SP_UI_Inventariovivo_subdivide", true);
                data.SetParameters("@cantidadsubidivision", parametros.Cantidad);
                data.SetParameters("@ID", parametros.ID);
                data.SetParameters("@bodega", parametros.BodegaID);
                data.SetParameters("@usuario", parametros.User_ADD);
                Resp = data.GetDataTable();
                return JsonConvert.SerializeObject(Resp, Formatting.None);
            }
            catch (Exception ex)
            {
                Resp.Rows.Add("0", ex.Message);
                return JsonConvert.SerializeObject(Resp, Formatting.None);
            }
        }

        [WebMethod]
        public string GenerarEtiquetaCaratulaTransbordo(string StrNoControl, string
 TipoImpresion, string EntradaID, string BodegaID, string TotalBultos)
        {
            try
            {
                string nomarch = "LBLC_" + TipoImpresion + "_" + StrNoControl.Replace("/", "-") + ".pdf";
                ServiceSQL data = new ServiceSQL("Dst_spr_etiquetaBultoTransbordo", true);
                data.SetParameters("@noControl", StrNoControl);
                DataTable dt = data.GetDataTable();

                if (dt.Rows.Count > 0)
                {
                    string document = PDF_EtCaratula.GenerarReporte(nomarch, dt, "", "", TotalBultos, BodegaID);
                    resp.Response = document;
                    resp.Success = true;
                }
                else
                {
                    resp.Response = nomarch;
                    resp.Success = false;
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);

            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string RegistraTransload(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                ServiceSQL data = new ServiceSQL("Dst_spUI_Transload", true);
                data.SetParameters("@transaccion", parametros.IniD);
                data.SetParameters("@NoControl", parametros.control);
                data.SetParameters("@Bodega", parametros.bodegaId);
                data.SetParameters("@Cliente", parametros.cliente);
                data.SetParameters("@FechaLlegada", parametros.fecha_llegada);
                data.SetParameters("@HoraLlegada", parametros.hora_llegada);
                data.SetParameters("@Pedimento", parametros.entrada);
                data.SetParameters("@BL", parametros.bl);
                data.SetParameters("@Linea", parametros.linea);
                data.SetParameters("@Caja", parametros.caja);
                data.SetParameters("@Sellos", parametros.sellos);
                data.SetParameters("@TotalTarimas", parametros.total_tarimas);
                data.SetParameters("@Comentarios", parametros.comentarios);
                data.SetParameters("@usuario", parametros.USER);
                data.SetParameters("@Unidad", parametros.UnidadG);
                data.SetParameters("@Status", parametros.Status);
                data.SetParameters("@Descripcion", "");
                data.SetParameters("@Notificacion", parametros.po);
                data.SetParameters("@Referencia", parametros.referencia_cliente);

                DataTable dt = data.GetDataTable();

                resp.Response = dt;

                string mensaje = "INSERT";
                if (int.Parse(parametros.IniD) > 0)
                    mensaje = "UPDATE";


                if (mensaje == "INSERT")
                {
                    EnviaNotificacionEntradaTransbordo(parametros, dt.Rows[0]["Control"].ToString(), dt.Rows[0]["Bodega"].ToString());
                }
                resp.Success = true;
                resp.ErrorMessage = mensaje;

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string ObtieneDatosMonitorTransload(string datos)
        {
            try
            {
                var parametros = JsonConvert.DeserializeObject<List<Parametros>>(datos);
                ServiceSQL data = new ServiceSQL("Dst_spS_TransloadMonitor", true);
                data.SetParameters("@fechaInicio", parametros[0].StrFechaInicio);
                data.SetParameters("@fechaFinal", parametros[0].StrFechaFinal);
                data.SetParameters("@ClienteID", parametros[0].ClienteID);
                data.SetParameters("@Bodega", parametros[0].StrBodega);
                DataTable dt = data.GetDataTable();

                return UtileriasJJ.tablaserializada(dt);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public string ObtieneDatosTransload(string control, string bodega)
        {
            try
            {
                ServiceSQL data = new ServiceSQL("Dst_spS_Transload", true);
                data.SetParameters("@control", control);
                data.SetParameters("@bodega", bodega);
                DataTable dt = data.GetDataTable();

                resp.Response = dt;
                resp.Success = false;

                if (dt.Rows.Count > 0)
                    resp.Success = true;

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        public string EnviaNotificacionEntradaTransbordo(EntradaBodega parametros, string ncontrol, string bodega)
        {
            try
            {
                string ListaEmail = UtileriasJJ.ListaMailsInternosNotificacion("NotificaSurtido");
                string cc = "";
                if (parametros.Directo == true)
                {
                    cc = System.Configuration.ConfigurationManager.AppSettings["DistribucionCliente"];

                    string emailcliente = SQLDBConn.DevolverValor("SELECT EMAIL FROM CLIENTES WHERE Cliente_id=(select top 1 cliente from dst_transload where no_control='" + ncontrol + "') and NotificaArribo=1");

                    ListaEmail += ";" + emailcliente;


                    ServiceSQL data = new ServiceSQL("Dst_spS_Transload", true);
                    data.SetParameters("@control", ncontrol);
                    data.SetParameters("@bodega", bodega);
                    DataTable dt = data.GetDataTable();

                    if (dt.Rows.Count > 0)
                    {
                        List<Archivo> ListaArchivos = new List<Archivo>();
                        string DataGeneral = "<table style='width:65%;align-content:center;'>" +
                "<tr><td colspan='3'>You are notified that the transload has arrived.</td></tr>" +
                "<tr><td colspan='3'>Control No: &nbsp; " + ncontrol + "</td></tr>" +
                "<tr><td colspan='3'>Arrival Date: &nbsp; " + dt.Rows[0]["FechaLlegada"].ToString() + "&nbsp;Hour: &nbsp;" + dt.Rows[0]["HoraLLegada"].ToString() + "</td></tr>" +
                "<tr><td colspan='3'>Customer: &nbsp;" + dt.Rows[0]["Cliente"].ToString() + "</td></tr>" +
                "<tr><td colspan='3'>Carrier: &nbsp;" + dt.Rows[0]["LineaEntrada"].ToString() + "</td></tr>" +
                "<tr><td>Trailer: &nbsp; " + dt.Rows[0]["Caja"].ToString() + "</td><td>Seals: &nbsp; " + dt.Rows[0]["Sellos"].ToString() + "</td><td>BL: &nbsp; " + dt.Rows[0]["BL"].ToString() + "</td></tr>" +
                "<tr><td>Reference/Pedimento: &nbsp; " + dt.Rows[0]["ReferenciaCliente"].ToString() + "</td><td>Total Pallets/Bundles: &nbsp; " + dt.Rows[0]["TotalTarimas"].ToString() + "</td></tr>" +
                "<tr><td>Description Load: &nbsp; " + dt.Rows[0]["Descripcion"].ToString() + "</table>";
                        string Detalle = "<table style='width:85%;align-content:center;'><thead><tr><tbody></tbody></table>";
                        //var docBL = JsonConvert.DeserializeObject<StandardResponse>(GenerarReporte(datos));
                        EnviosMail.SendMail("",
                        "Arrival Transload Notice || " + ncontrol,
                         "",
                         ListaEmail,
                         false,
                        "",
                         false, ListaArchivos,
                         "Notificacion_Generica.html",
                         "Arrival Notice",
                         "",
                         "Arrival Notice");


                        resp.ErrorMessage = "Mail send succesfully!";
                        resp.Success = true;
                    }
                    else
                    {
                        resp.Success = true;
                        resp.ErrorMessage = "Cant send mail!";
                    }
                }
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }

        [WebMethod]
        public int candadoClientevisor(string control, int clienteid)
        {

            StandardResponse resp = new StandardResponse();

            try
            {
                SQLDBConn.Crearconexion("ConectJensa");

                string validacliente1 = SQLDBConn.DevolverValor("SELECT COUNT(CLIENTE) FROM dst_ENTRADA WHERE no_control='" + control + "' AND CLIENTE='" + clienteid + "'");
                string validacliente2 = SQLDBConn.DevolverValor("SELECT COUNT(CLIENTE) FROM salidas WHERE no_control='" + control + "' AND CLIENTE='" + clienteid + "'");
                string validacliente3 = SQLDBConn.DevolverValor("SELECT COUNT(CLIENTE) FROM OrdenesDeCarga WHERE folio='" + control + "' AND CLIENTE='" + clienteid + "'");

                int total = int.Parse(validacliente1) + int.Parse(validacliente2) + int.Parse(validacliente3);

                if (total > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }

            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        [WebMethod]
        public int validaNivel(string datos)
        {

            StandardResponse resp = new StandardResponse();

            try
            {
                SQLDBConn.Crearconexion("ConectJensa");
                var parametros = JsonConvert.DeserializeObject<Usuario>(datos);
                string usunivel = SQLDBConn.DevolverValor("SELECT usunivel FROM TBLUSUA WHERE usunombre='" + parametros.StrTUserAdd + "'");
                int nivel = int.Parse(usunivel);
                return nivel;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        [WebMethod]
        public string EnviaNotificacionSalidaTransbordo(EntradaBodega parametros, string ncontrolS, string bodega)
        {
            try
            {
                string ListaEmail = UtileriasJJ.ListaMailsInternosNotificacion("NotificaArribo");

                string cc = "";
                if (parametros.Directo == true)
                {
                    string emailcliente = SQLDBConn.DevolverValor("SELECT EMAIL FROM CLIENTES WHERE Cliente_id=(select top 1 cliente from dst_transload where no_controls='" + ncontrolS + "') and NotificaArribo=1");

                    ListaEmail += ";" + emailcliente;

                    ServiceSQL data = new ServiceSQL("Dst_spS_TransloadSalida", true);
                    data.SetParameters("@controlS", ncontrolS);
                    data.SetParameters("@bodega", bodega);
                    DataTable dt = data.GetDataTable();

                    if (dt.Rows.Count > 0)
                    {

                        string ControlE = SQLDBConn.DevolverValor("SELECT NO_CONTROL FROM DST_TRANSLOAD WHERE NO_CONTROLS='" + ncontrolS + "'");

                        string linkcorreo = "";

                        List<Archivo> ListaArchivos = new List<Archivo>();
                        string DataGeneral = "<table style='width:65%;align-content:center;'>" +
                "<tr><td colspan='3'>You are notified that the transload has departure.</td></tr>" +
                "<tr><td colspan='3'>Control No: &nbsp; " + ncontrolS + "</td></tr>" +
                "<tr><td colspan='3'>Departure Date: &nbsp; " + dt.Rows[0]["FechaSalida"].ToString() + "&nbsp;Hour: &nbsp;" + dt.Rows[0]["HoraSalida"].ToString() + "</td></tr>" +
                "<tr><td colspan='3'>Customer: &nbsp;" + dt.Rows[0]["Cliente"].ToString() + "</td></tr>" +
                "<tr><td colspan='3'>Departure Carrier: &nbsp;" + dt.Rows[0]["LineaSalida"].ToString() + "</td></tr>" +
                "<tr><td>Departure Trailer: &nbsp; " + dt.Rows[0]["CajaSalida"].ToString() + "</td><td>Seals: &nbsp; " + dt.Rows[0]["SellosSalida"].ToString() + "</td><td>BL: &nbsp; " + dt.Rows[0]["BL"].ToString() + "</td></tr>" +
                "<tr><td>Reference/Pedimento: &nbsp; " + dt.Rows[0]["ReferenciaCliente"].ToString() + "</td><td>Total Pallets/Bundles: &nbsp; " + dt.Rows[0]["TotalTarimas"].ToString() + "</td></tr>" +
                "<tr><td>Link Digital: <a href=" + linkcorreo + ">" + ncontrolS + "</a></td></tr>" +
                "</table>";

                        string Detalle = "<table style='width:85%;align-content:center;'><thead><tr><tbody></tbody></table>";
                        EnviosMail.SendMail("",
                        "Departure Transload Notice || " + ncontrolS,
                         "",
                         ListaEmail,
                         false,
                        "",
                         false,
                         ListaArchivos,
                         "Notificacion_Generica.html",
                         "Departure Notice",
                         "",
                         "Departure Notice"
                         );


                        resp.ErrorMessage = "Mail send succesfully!";
                        resp.Success = true;
                    }
                    else
                    {
                        resp.Success = true;
                        resp.ErrorMessage = "Cant send mail!";
                    }
                }
                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
        }
        [WebMethod]
        public string ObtieneDatosIncidencia(string strValor)
        {
            try
            {
                string Query = "Select Incidencia from dst_cat_incidencias where Tipo_Incidencia='" + strValor + "' and Activo=1 ";
                SQLDBConn.Crearconexion("ConectJensa");
                DataTable dt = SQLDBConn.DevolverTabla(Query);

                resp.Response = dt;
                resp.Success = false;

                if (dt.Rows.Count > 0)
                    resp.Success = true;

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }
            catch (Exception ex)
            {
                StandardResponse resp = new StandardResponse
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };

                return JsonConvert.SerializeObject(resp, Formatting.None);
            }

        }
        [WebMethod]
        public string TraerSCAC(int idLinea)
        {
            SQLDBConn.Crearconexion("ConectJensa");
            string scac = "";
            try
            {
                scac = SQLDBConn.DevolverValor("Select ISNULL(SCAC,'0') " +
                            " from transfer where id =" + idLinea);
            }
            catch (Exception ex)
            {
                scac = "0";

            }

            return scac;
        }

    }
}


