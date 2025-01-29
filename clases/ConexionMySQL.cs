using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MySql.Data;
using MySql.Data.MySqlClient;
using System.Configuration;
using System.Data.SqlClient;

namespace TrazabilidadJansa.clases
{
    public class ConexionMySQL
    {
        //string connectionStr = ConfigurationManager.ConnectionStrings["M3"].ConnectionString;
        //public static MySqlConnection Conec = new MySqlConnection(ConfigurationManager.ConnectionStrings["ConMYSQL"].ConnectionString);
        public static MySqlConnection Conec;
        public static void Crearconexion(string conexion)
        {
            Conec = new MySqlConnection(ConfigurationManager.ConnectionStrings[conexion].ConnectionString);
        }
        public static DataTable DevolverTabla(string strsql)
        {
            DataTable Tabla = new DataTable();

            try
            {
                Conec.Open();
                MySqlDataAdapter Adaptador = new MySqlDataAdapter();
                Adaptador.SelectCommand = new MySqlCommand(strsql, Conec);
                Adaptador.Fill(Tabla);
                Conec.Close();

            }
            catch (Exception ex)
            {
                string ea = ex.Message;
                Conec.Close();
            }

            return Tabla;

        }

        public static bool Ejecutar(string strsql)
        {
            try
            {
                Conec.Open();
                MySqlCommand Comando = new MySqlCommand(strsql, Conec);
                Comando.CommandTimeout = 60;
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

        }
        public static DataSet DevolverDataSet(string strsql)
        {
            Conec.Open();
            MySqlDataAdapter Adaptador = new MySqlDataAdapter();
            Adaptador.SelectCommand = new MySqlCommand(strsql, Conec);
            DataSet respuesta = new DataSet();
            Adaptador.Fill(respuesta);
            Conec.Close();
            return respuesta;
        }
        public static string DevolverValor(string strsql)
        {
            string Dato = "";

            try
            {
                Conec.Open();
                MySqlCommand Comando = new MySqlCommand(strsql, Conec);
                var Resul = Comando.ExecuteScalar();
                if (Resul != null)
                {
                    Dato = (string)Resul.ToString();
                }
             
                Conec.Close();
            }
            catch (Exception ex)
            {
                string d = ex.Message;
                Conec.Close();
            }

            return Dato;

        }
    }
}
