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
    public class Jensa : System.Web.Services.WebService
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
        public string ReporteInicialDs(string datos)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                var parametros = JsonConvert.DeserializeObject<Parametros>(datos);
                ServiceSQL data = new ServiceSQL("SPS_MonitorEmbarques", true);
                data.SetParameters("@Tipo", parametros.TipoOpcion);
                data.SetParameters("@FechaF", parametros.StrFechaInicio);
                data.SetParameters("@FechaT", parametros.StrFechaFinal);
                data.SetParameters("@PedEmbID", parametros.PedEmb);
                data.SetParameters("@Embarque", parametros.StrReferencia);
                data.SetParameters("@Clave", parametros.StrPREF);
                Resp = data.GetDataTable();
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
                data.SetParameters("@NumVehiculo", parametros.NumVehiculo);
                data.SetParameters("@NumVehiculoTrk", parametros.NumVehiculoTrk);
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
                Resp = data.GetDataTable();
                if (Resp.Rows.Count > 0)
                {
                    if (Resp.Rows[0]["Exito"].ToString() == "1")
                    {
                        string Lledadai = Resp.Rows[0]["Descripcion"].ToString().Split('-')[0];
                        if (parametros.Guias.Length > 0)
                        {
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
        public string AMBC_Entrada(string datos)
        {
            DataTable Resp = UtileriasJJ.TablaResponse();
            try
            {
                var parametros = JsonConvert.DeserializeObject<EntradaBodega>(datos);
                string Prefijo = "IN" + DateTime.Now.ToString("yyMMdd");
                parametros.control = Prefijo + MetodosDB.GetLastOperationNum(Prefijo, "Entrada");
                ServiceSQL data = new ServiceSQL("SP_UI_Entrada", true);
                string Accion = ValidaAccion(parametros.ID, parametros.Del, parametros.Select);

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
                Resp = data.GetDataTable();
                if (Resp.Rows.Count > 0)
                {
                    if (Resp.Rows[0]["Exito"].ToString() == "1")
                    {
                        if (parametros.Detalle.Length > 0)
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
                                    DataTable AuxGuia = dataginv.GetDataTable();
                                }

                            }
                        }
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
        public string ImprimeCaratula(string IdCaratula)
        {
            try
            {
                string nomarch = "Caratula_" + IdCaratula.Replace("/", "-") + "_" + IdCaratula + ".pdf";
                ServiceSQL data = new ServiceSQL("SPS_InfoBasicallegada", true);
                data.SetParameters("@LlegadaID", IdCaratula);
                DataTable dt = data.GetDataTable();

                if (dt.Rows.Count > 0)
                {
                    string document = PDF_Caratula.GenerarReporte(nomarch, dt);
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


    }
}
