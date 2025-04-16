using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;

namespace TrazabilidadJansa.clases
{
    public class SQLDBConn
    {

        String m_connString;
        SqlConnection m_Conn; 

        public SQLDBConn(String mConnS)
        {
            m_connString = mConnS;
            m_Conn = new SqlConnection(m_connString);
        }

        public void CloseConn()
        {
            m_Conn.Close();
            m_Conn.Dispose();
        }

        public void qInsert(String sQuery)
        {
            SqlDataAdapter da = new SqlDataAdapter();

            da.InsertCommand = new SqlCommand(sQuery, m_Conn);
            da.InsertCommand.Connection.Open();
            try
            {
                da.InsertCommand.ExecuteNonQuery();
            } catch (SqlException e)
            {
                // Show friendly error message.
                String cad = e.Message.ToString();
            }
            da.InsertCommand.Connection.Close();
        }

        public void qUpdate(String sQuery)
        {
           SqlDataAdapter da = new SqlDataAdapter();

            da.UpdateCommand = new SqlCommand(sQuery, m_Conn);
            da.UpdateCommand.Connection.Open();

            try
            {
                da.UpdateCommand.ExecuteNonQuery();
            } catch (SqlException e)
            {
                // Show friendly error message.
                String cad = e.Message.ToString();
            }
            da.UpdateCommand.Connection.Close();
        }

        public void qDelete(String sQuery)
        {
            SqlDataAdapter da = new SqlDataAdapter();

            da.DeleteCommand = new SqlCommand(sQuery, m_Conn);
            da.DeleteCommand.Connection.Open();
            try
            {
                da.DeleteCommand.ExecuteNonQuery();
            } catch (SqlException e)
            {
                // Show friendly error message.
                String cad = e.Message.ToString();
            }
            da.DeleteCommand.Connection.Close();
        }

        public SqlDataAdapter qSelect(String sQuery)
        {
            SqlDataAdapter da = new SqlDataAdapter();
            
            da.SelectCommand = new SqlCommand(sQuery, m_Conn);
            da.SelectCommand.Connection.Open();
            try
            {
                da.SelectCommand.ExecuteNonQuery();
            } catch (SqlException e)
            {
                // Show friendly error message.
                String cad = e.Message.ToString();
            }
            da.SelectCommand.Connection.Close();
            return da;

         }

         //Realiza la consulta a la tabla indicada y devuelve un dataset
         public DataSet qGetDataTable(String tblName, String tblFields, String tblCond)
         {
            DataSet ds  = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            String strCmd = String.Empty ;

            strCmd = "SELECT " + tblFields + " FROM " + tblName;
            if (tblCond != "") {
                strCmd = strCmd + " WHERE " + tblCond;
            }
            da = qSelect(strCmd);
            da.Fill(ds);
            return ds;
          }

        //Realiza la consulta a la tabla indicada y devuelve un dataset
        public DataTable qGetDataTable1(String tblName, String tblFields, String tblCond)
        {
            DataTable ds = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter();
            String strCmd = String.Empty;

            strCmd = "SELECT " + tblFields + " FROM " + tblName;
            if (tblCond != "")
            {
                strCmd = strCmd + " WHERE " + tblCond;
            }
            da = qSelect(strCmd);
            da.Fill(ds);
            return ds;
        }



        //'Valida que exista el valor indicado en la tabla y campo indicada
        //'Retorna falso o verdadero
        public Boolean qExistValue(String tblName, String tblFields, String tblCond)
        {
            try
            {
                DataSet ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                String strCmd = String.Empty;

                strCmd = "SELECT " + tblFields + " FROM " + tblName;
                if (tblCond != "")
                {
                    strCmd = strCmd + " WHERE " + tblCond;
                }

                //writeLog("SCMD : " + strCmd);

                da = qSelect(strCmd);
                da.Fill(ds, "table1");
                if (ds.Tables[0].Rows.Count > 0)
                {
                    return true;
                }
                return false;
            }  catch (SqlException e) {
                // Show friendly error message.
                String cad = e.Message.ToString();
                
                //writeLog("exception SCMD: " + cad);

                return false;
            }
          }

        //'Valida que exista el valor indicado en la tabla y campo indicada
        //'Retorna falso o verdadero
        public Boolean qExistValue1(String tblName, String tblUsu, String tblFields, String tblCond)
        {
            string pass = tblCond;
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter();
            String strCmd = String.Empty;

            strCmd = "SELECT " + tblFields + "," + tblUsu + " FROM " + tblName;
            if (tblCond != "")
            {
                strCmd = strCmd + " WHERE " + tblCond;
            }
            da = qSelect(strCmd);
            da.Fill(ds, "table1");


            if (ds.Tables[0].Rows.Count > 0)
            {
                return true;
            }
            return false;
        }

        //'Valida que exista el valor indicado en la tabla y campo indicada
        //'Retorna falso o verdadero
        public Boolean qExistValue2(String tblName, String tblUsu, String tblFields, String tblCond1, String tblCond)
        {
            string pass = tblCond;
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter();
            String strCmd = String.Empty;

            strCmd = "SELECT " + tblFields + "," + tblUsu + " FROM " + tblName;
            if (tblCond != "")
            {
                strCmd = strCmd + " WHERE " + tblCond + " AND " + tblCond1 ;
            }
            da = qSelect(strCmd);
            da.Fill(ds, "table1");

            // writeLog("---" + strCmd );

            if (ds.Tables[0].Rows.Count > 0)
            {
                return true;
            }
            return false;
        }


         //'Consulta la tabla indicada con los campos indicados y devuelve el valor de un campo indicado por tblField
        public String qGetDataTableValue(String tblName, String tblField, String tblCond) 
        {
            DataSet ds  = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            String strCmd = String.Empty ;

            strCmd = "SELECT " + tblField + " FROM " + tblName;
            if (tblCond != "") {
                strCmd = strCmd + " WHERE " + tblCond;
            }
            da = qSelect(strCmd);
            da.Fill(ds);
             if (ds.Tables[0].Rows.Count > 0) {
                // DataRow dr = ds.Tables[0].Rows[0];
				//return dr[tblField].ToString();
                return ds.Tables[0].Rows[0][0].ToString(); 
            }  else {
                 return "0";
            }
        }

        //'Consulta la tabla indicada con los campos indicados y devuelve el valor de un campo indicado por tblField
        public String qGetDataTableValue1(String tblName, String tblField, String tblCond1, String tblCond)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            String strCmd = String.Empty;

            strCmd = "SELECT " + tblField + " FROM " + tblName;
            if (tblCond != "")
            {
                strCmd = strCmd + " WHERE " + tblCond + " AND " + tblCond1;
            }
            da = qSelect(strCmd);
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                // DataRow dr = ds.Tables[0].Rows[0];
                //return dr[tblField].ToString();
                return ds.Tables[0].Rows[0][tblField].ToString();
            }
            else
            {
                return "0";
            }
        }

    
        #region METODOS JESUS JUAREZ
        public static SqlConnection Conec;
        public static void Crearconexion(string conexion)
        {
            Conec = new SqlConnection(ConfigurationManager.ConnectionStrings[conexion].ConnectionString);
        }
        public static DataTable DevolverTabla(string strsql)
        {
            DataTable Tabla = new DataTable();
            try
            {
                Conec.Open();
                SqlDataAdapter Adaptador = new SqlDataAdapter();
                Adaptador.SelectCommand = new SqlCommand(strsql, Conec);
                Adaptador.Fill(Tabla);
                Conec.Close();
            }
            catch (Exception ex)
            {
                string ea = ex.Message;                
                string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                using (StreamWriter outputFile = new StreamWriter(Path.Combine(HttpContext.Current.Server.MapPath("~/app/"), "errorsave.txt"), true))
                {
                    outputFile.WriteLine(ex.Message + "     " + ex.Message.ToString());
                }
                Conec.Close();
            }
            finally
            {
                Conec.Close();
            }

            return Tabla;
        }
        public static bool Ejecutar(string strsql)
        {
            try
            {
                Conec.Open();
                SqlCommand Comando = new SqlCommand(strsql, Conec);
                Comando.ExecuteNonQuery();
                Conec.Close();
                return true;
            }
            catch (Exception ex)
            {
                string exs = ex.Message;
                Conec.Close();
                return false;
            }
            finally
            {
                Conec.Close();
            }

        }
       /* public static string DevolverValor(string strsql)
        {
            string Dato = "";

            try
            {
                Conec.Open();
                SqlCommand Comando = new SqlCommand(strsql, Conec);
                Dato = (string)Comando.ExecuteScalar().ToString();
                Conec.Close();
            }
            catch (Exception ex)
            {
                string d = ex.Message;
                Conec.Close();
            }
            finally
            {
                Conec.Close();
            }
            return Dato;
        }*/
        public static string DevolverValor(string strsql)
        {
            string Dato = "";

            // Asegúrate de que "Conec" está inicializado y es una instancia válida de SqlConnection.
            using (SqlConnection Conect = new SqlConnection(Conec.ConnectionString))
            {
                try
                {
                    Conect.Open();
                    SqlCommand Comando = new SqlCommand(strsql, Conect);

                    // Ejecutar y verificar si el resultado es null o DBNull
                    object result = Comando.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        Dato = result.ToString(); // Convertir a string de forma segura
                    }

                    Conec.Close();
                }
                catch (Exception ex)
                {
                    // Registra el error (no lo ignores)
                    Console.WriteLine($"Error: {ex.Message}");
                    Dato = ""; // Opcional: Retornar un valor por defecto
                }
                finally
                {
                    // Cierra la conexión si aún está abierta
                    if (Conec.State != ConnectionState.Closed)
                    {
                        Conec.Close();
                    }
                }
            }

            return Dato;
        }
        public static DataSet DevolverDataSet(string strsql)
        {
            Conec.Open();
            SqlDataAdapter Adaptador = new SqlDataAdapter();
            Adaptador.SelectCommand = new SqlCommand(strsql, Conec);
            DataSet respuesta = new DataSet();
            Adaptador.Fill(respuesta);
            Conec.Close();
            return respuesta;
        }
        #endregion
    }
}