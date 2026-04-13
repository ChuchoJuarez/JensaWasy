using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.IO;
using Newtonsoft.Json;
using MySql.Data.MySqlClient;


namespace TrazabilidadJansa.clases
{
    public class MetodosDB
    {
        public static string Login(string datos)
        {
            DataTable TableRespuesta = UtileriasJJ.TablaResponse();
            try
            {
                var parametros = JsonConvert.DeserializeObject<Usuario>(datos);
                SQLDBConn.Crearconexion("ConectJensa");
                TableRespuesta = SQLDBConn.DevolverTabla("Exec Sp_Login" +
                    " '" + parametros.StrUsuarioName + "', '" + parametros.StrPassword + "'");
            }
            catch (Exception ex)
            {
                TableRespuesta.Rows.Add(0, ex.Message);
            }
            return UtileriasJJ.tablaserializada(TableRespuesta);
        }
        public static DataTable LoginForms(Usuario parametros, bool SesionAc)
        {
            DataTable TableRespuesta = UtileriasJJ.TablaResponse();
            DataTable dt = new DataTable();
            try
            {
                SQLDBConn.Crearconexion("ConectJensa");
                if (SesionAc)
                {
                    TableRespuesta = SQLDBConn.DevolverTabla("Exec Sp_LoginAcc" +
                                       " '" + parametros.StrUsuarioName + "', '" + parametros.StrPassword + "', '" + parametros.StrCompanycode + "'");
                }
                else
                {
                    TableRespuesta = SQLDBConn.DevolverTabla("Exec Sp_Login" +
                   " '" + parametros.StrUsuarioName + "', '" + parametros.StrPassword + "', '" + parametros.StrCompanycode + "'");
                }

            }
            catch (Exception ex)
            {
                TableRespuesta.Rows.Add("0", ex.Message);
                string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                using (StreamWriter outputFile = new StreamWriter(Path.Combine(HttpContext.Current.Server.MapPath("~/app/"), "errorsave.txt"), true))
                {
                    outputFile.WriteLine(ex.Message + "     " + ex.Message.ToString());
                }

            }
            return TableRespuesta;
        }

        public static execpcion RegistraCliente(string datos)
        {
            execpcion Resultado = new execpcion();
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ConectJensa"].ConnectionString;
            MySqlConnection MySqlConnection = new MySqlConnection(connectionString);
            try
            {
                var parametros = JsonConvert.DeserializeObject<Cliente>(datos);
                MySqlCommand cmd = new MySqlCommand("spabdc_clientes", MySqlConnection);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("Vid", parametros.StrID);
                cmd.Parameters.AddWithValue("Vnumero", parametros.StrTNumCliente);
                cmd.Parameters.AddWithValue("Vnombre1", parametros.StrTNombre1);
                cmd.Parameters.AddWithValue("Vnombre2", parametros.StrTNombre2);
                cmd.Parameters.AddWithValue("Vapellidos", parametros.StrTApellidos);
                cmd.Parameters.AddWithValue("Vdireccion", parametros.StrTDireccion);
                cmd.Parameters.AddWithValue("vcd", parametros.StrTCd);
                cmd.Parameters.AddWithValue("vedo", parametros.StrTEdo);
                cmd.Parameters.AddWithValue("vpais", parametros.StrTPais);
                cmd.Parameters.AddWithValue("vsexo", parametros.StrTSexo);
                cmd.Parameters.AddWithValue("vpelo", parametros.StrTPelo);
                cmd.Parameters.AddWithValue("vojos", parametros.StrTOjos);
                cmd.Parameters.AddWithValue("vrazon", parametros.StrTRaza);
                cmd.Parameters.AddWithValue("fechanac", parametros.StrTFechaNac);
                cmd.Parameters.AddWithValue("fechaemi", parametros.StrTFechaEmi);
                cmd.Parameters.AddWithValue("fechanexp", parametros.StrTFechaExp);
                cmd.Parameters.AddWithValue("fechancan", parametros.StrTFechaCan);
                cmd.Parameters.AddWithValue("vpeso", parametros.StrTPeso);
                cmd.Parameters.AddWithValue("valtura", parametros.StrTEstatura);
                cmd.Parameters.AddWithValue("foto", parametros.StrTB4Foto);
                cmd.Parameters.AddWithValue("huella", parametros.StrTB64Huella);
                cmd.Parameters.AddWithValue("firma", parametros.StrTB64Firma);
                cmd.Parameters.AddWithValue("Vemail", parametros.StrTEmail);
                cmd.Parameters.AddWithValue("vtel", parametros.StrTFTel);
                cmd.Parameters.AddWithValue("Vactivo", parametros.StrActivo);
                cmd.Parameters.AddWithValue("Vdelete", parametros.StrDelete);
                cmd.Parameters.AddWithValue("Vuserid", parametros.StrTUserAdd);
                cmd.Parameters.AddWithValue("vIdendId", parametros.StrIdenID);
                cmd.Parameters.AddWithValue("vcp", parametros.StrTcp);
                cmd.Parameters.AddWithValue("vplacas", parametros.Placas);
                cmd.Parameters.Add("RegID", MySqlDbType.Int32);
                cmd.Parameters["RegID"].Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters.Add("Msj", MySqlDbType.VarChar);
                cmd.Parameters["Msj"].Direction = System.Data.ParameterDirection.Output;
                cmd.CommandTimeout = 60;
                MySqlConnection.Open();
                cmd.ExecuteNonQuery();
                MySqlConnection.Close();

                Resultado.Desc = cmd.Parameters["RegID"].Value.ToString();
                Resultado.Result = true;

                if (Resultado.Desc == "0")
                {
                    Resultado.Result = false;
                    Resultado.Desc = cmd.Parameters["Msj"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                Resultado.Desc = ex.Message;
                Resultado.Result = false;
                MySqlConnection.Close();
            }
            finally
            {
                MySqlConnection.Dispose();
            }
            return Resultado;
        }
        public static string GetLastOperationNum(string Prefijo, string Opcion = "Llegada")
        {
            SQLDBConn.Crearconexion("ConectJensa");
            string Query = "";
            switch (Opcion)
            {
                case "Entrada":
                    Query = "select top 1 isnull(RIGHT(control,3),'') as Consecutivo from Entrada where control like '" + Prefijo + "%'  order by id desc";
                    break;
                case "Salida":
                    Query = "select top 1 isnull(RIGHT(no_control,3),'') as Consecutivo from Salidas where no_control like '" + Prefijo + "%'  order by id desc";
                    break;
                case "Picking":
                    Query = "select  top 1 isnull(RIGHT(no_control,3),'') as Consecutivo from Salidas where no_control like '" + Prefijo + "%'  order by id desc";
                    break;
                case "OC":                  
                    Query = "select top 1 isnull(RIGHT(Folio,3),'') as Consecutivo from OrdenesDeCarga where Folio like '" + Prefijo + "%'  order by id desc";
                    break;
                case "OT":
                    Query = "select top 1 isnull(RIGHT(PassOut,3),'') as Consecutivo from [Llegadas_registro_despacho] where PassOut like '" + Prefijo + "%'  order by id desc";
                    break;
                case "INV":
                    Query = "select top 1 isnull(RIGHT(Folio,3),'') as Consecutivo from [Invoice_ws] where Folio like '" + Prefijo + "%'  order by id desc";
                    break;
                default:
                    Query = "select top 1 isnull(RIGHT(NumOperacion,3),'') as Consecutivo from Llegadas_registro where NumOperacion like '" + Prefijo + "%'  order by id desc";
                    break;
            }

            string last = SQLDBConn.DevolverValor(Query);
            int Siguiente;
            string Consecutivo;
            if ((last == ""))
                Siguiente = 1;
            else
                Siguiente = System.Convert.ToInt32(last) + 1;

            if ((Siguiente < 10))
                Consecutivo = "00" + Siguiente.ToString();
            else if ((Siguiente < 100))
                Consecutivo = "0" + Siguiente.ToString();
            else
                Consecutivo = Siguiente.ToString();
            return Consecutivo;
        }


        public static DataTable DataReporte(string Opcion)
        {
            SQLDBConn.Crearconexion("ConectJensa");
            return SQLDBConn.DevolverTabla("Select * from Rpt_Cto_Reportes where id=" + Opcion);
        }
    }
}


