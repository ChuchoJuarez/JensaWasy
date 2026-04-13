using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.IO;
using System.Xml;
using System.Web.Script.Services;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace TrazabilidadJansa.clases
{
    public class UtileriasJJ
    {
        public static string tablaserializada(DataTable table)
        {
            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            serializer.MaxJsonLength = Int32.MaxValue;
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in table.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in table.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return serializer.Serialize(rows);
        }
        public static string ListaMailsInternosNotificacion(string Tipo)
        {
            string MailList = "";
            SQLDBConn.Crearconexion("ConectJensa");
            DataTable listaContactos = SQLDBConn.DevolverTabla("Select Email from Usuarios_General where " + Tipo + " = 1");
            if (listaContactos.Rows.Count > 0)
            {
                foreach (DataRow Dr in listaContactos.Rows)
                {
                    MailList += Dr["Email"].ToString() + ";";
                }
            }
            return MailList.Remove(MailList.Length - 1, 1);
        }
        public static DataTable TableResults(string query, string conectstring)
        {
            DataTable TablaResult = new DataTable();
            try
            {
                ConexionMySQL.Crearconexion(conectstring);
                TablaResult = ConexionMySQL.DevolverTabla(query);
            }
            catch (Exception ex)
            {
                string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                using (StreamWriter outputFile = new StreamWriter(Path.Combine(HttpContext.Current.Server.MapPath("~/app/"), "errorsave.txt"), true))
                {
                    outputFile.WriteLine(ex.Message + "     " + ex.Message.ToString());
                }
            }
            return TablaResult;
        }
        public static DataTable TableResultsmss(string query, string conectstring)
        {
            DataTable TablaResult = new DataTable();
            try
            {
                ConexionMySQL.Crearconexion(conectstring);
                TablaResult = ConexionMySQL.DevolverTabla(query);
            }
            catch (Exception ex)
            {
                string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                using (StreamWriter outputFile = new StreamWriter(Path.Combine(HttpContext.Current.Server.MapPath("~/app/"), "errorsave.txt"), true))
                {
                    outputFile.WriteLine(ex.Message + "     " + ex.Message.ToString());
                }
            }
            return TablaResult;
        }
        public static DataTable TablaResponse()
        {
            DataTable Results = new DataTable();
            Results.Columns.Add("Exito", System.Type.GetType("System.String"));
            Results.Columns.Add("Descripcion", System.Type.GetType("System.String"));
            return Results;
        }

        public static string RegresarCatalogoAgrupado(string tabla, string value, string text, string agrupado)
        {
            var CadenaConexion = "ConectJensa";
            SQLDBConn.Crearconexion(CadenaConexion);
            string Result = string.Empty;
            string Where = "where ";
            string Orden = "asc";
            if (tabla == "Rpt_Cto_Reportes")
            {
                Where += " Activo = 1 and ";
                Orden = "desc";
            }
            DataTable Secciones = SQLDBConn.DevolverTabla("select distinct " + agrupado + " from " + tabla+ " order by "+agrupado+ " "+Orden);
            if (Secciones.Rows.Count > 0)
            {
                Result = "";
                foreach (DataRow dr in Secciones.Rows)
                {
                    Result = Result + "<optgroup label = '" + dr[agrupado].ToString() + "' />";
                    DataTable table = SQLDBConn.DevolverTabla("select  " + value + " as id," + text + " as text  " +
                        " from " + tabla + " " + Where +
                        " " + agrupado + "='" + dr[agrupado].ToString() + "'");
                    if (table.Rows.Count > 0)
                    {
                        foreach (DataRow dr2 in table.Rows)
                        {
                            Result = Result + "<option value='" + dr2["id"].ToString() + "'>" + dr2["text"].ToString() + "</option>";
                        }
                    }
                }
            }
            return Result;
        }

        public static string GetVersion(string Modulo)
        {
            DataTable Resultado = TablaResponse();
            Resultado.Rows.Add("1", System.Configuration.ConfigurationManager.AppSettings[Modulo].ToString());
            return tablaserializada(Resultado);
        }
        public static string Encrypt(string clearText)
        {
            string EncryptionKey = "MAKV2SPBNI99212";
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return HttpUtility.UrlEncode(clearText);
        }




        public static string Decrypt(string cipherText)
        {

            string EncryptionKey = "MAKV2SPBNI99212";
            cipherText = HttpUtility.UrlDecode(cipherText);
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }
        public static string ComboBasico(string Tabla, string Value, string Text, 
            string Conexion, string Validacion, string ValidacionField, string andd="")
        {
            var CadenaConexion = Conexion;
            SQLDBConn.Crearconexion(CadenaConexion);
            string Result = string.Empty;
            string wht = "";
            string Ands = "";
             if (ValidacionField.Trim().Length>0)
             {
                 wht = " where "+ ValidacionField + " = '"+Validacion+"'";
             }
            if (andd.Trim().Length > 0)
            {
                Ands = andd;
            }
            DataTable table = SQLDBConn.DevolverTabla("select distinct " +
                Value + " AS ID," +
                Text + " as Nombre " +
                " from " + Tabla + " " + wht + Ands+" order by " + Value);

            if (table.Rows.Count > 0)
            {
                Result = "";

                foreach (DataRow dr in table.Rows)
                    Result = Result + "<option value='" + dr["ID"].ToString() + "'>" + dr["Nombre"].ToString() + "</option>";
            }
            return Result;
        }

        public static string ComboBasicoCajasVacias(string Tabla, string Value, string Text,
       string Conexion)
        {
            var CadenaConexion = Conexion;
            SQLDBConn.Crearconexion(CadenaConexion);
            string Result = string.Empty;
            string wht = "where Vacia = 1";
            string Ands = "";
           
            DataTable table = SQLDBConn.DevolverTabla("select distinct " +
                Value + " AS ID," +
                Text + " as Nombre " +
                " from " + Tabla + " " + wht + Ands + " order by " + Value);

            if (table.Rows.Count > 0)
            {
                Result = "";

                foreach (DataRow dr in table.Rows)
                    Result = Result + "<option value='" + dr["ID"].ToString() + "'>" + dr["Nombre"].ToString() + "</option>";
            }
            return Result;
        }
        public static string DllhtmlSelect2(string Catalogo, string Value, string Text, string Validacion, string Validacionfield)
        {
            var CadenaConexion = "ConectJensa";
            ConexionMySQL.Crearconexion(CadenaConexion);
            string Where = "";
            if ((Validacion != ""))
                Where = " where " + Validacion + " = " + Validacionfield + " ";
            string Result = string.Empty;
            DataTable table = ConexionMySQL.DevolverTabla("select " + Value + " AS ID," + Text + " as Nombre " + " from " + Catalogo + Where + " order by " + Text);
            if (table.Rows.Count > 0)
            {
                Result = "";
                foreach (DataRow dr in table.Rows)
                    Result = Result + "<option value="+ dr["ID"].ToString() + ">" + dr["Nombre"].ToString() + "</option>";
            }
            return Result;
        }
        public static string DepurarValor(string v, int Caracteres, bool EsNumerico, bool EsDecimal=false)
        {
            string Val = v;
            int Restentes = Caracteres - Val.Length;
            if (Restentes > 0)
            {
                string Relleno = " ";
                string CadenaN = string.Empty;
                if (EsNumerico)
                {
                    Relleno = "0";
                }
                for (int i = 0; i < Restentes; i++)
                {
                    CadenaN += Relleno;
                }
                if (EsNumerico)
                {
                    if (EsDecimal)
                    {
                        Val = Val + CadenaN;
                    }
                    else
                    {
                        Val = CadenaN + Val;
                    }
                  
                }
                else
                {
                    Val = Val + CadenaN;
                }
            }
            return Val;
        }


    }


    public class DottedBorderCellEvent : IPdfPCellEvent
    {
        public void CellLayout(PdfPCell cell, iTextSharp.text.Rectangle position, PdfContentByte[] canvases)
        {
            PdfContentByte canvas = canvases[PdfPTable.LINECANVAS];
            canvas.SetLineWidth(1);
            canvas.SetLineDash(1, 2, 0); // Patrón de puntos: 1f de longitud, 2f de espacio
            canvas.Rectangle(position.Left, position.Bottom, position.Width, position.Height);
            canvas.Stroke();
        }
    }

    public class StandardResponse
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public object Response { get; set; }
    }
}