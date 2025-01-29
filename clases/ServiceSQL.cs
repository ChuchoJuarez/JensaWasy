using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace TrazabilidadJansa.clases
{
    public class ServiceSQL
    {
        readonly string AduanaConnection = System.Web.Configuration.WebConfigurationManager.ConnectionStrings["ConectJensa"].ConnectionString;
        private Auxiliares AUX = new Auxiliares();
        private SqlCommand sCommand = new SqlCommand();

        public ServiceSQL(string name, bool type)
        {
            AUX.CMDT = type;
            AUX.CNN = AduanaConnection;
            AUX.CMD = name;
        }

        public DataTable GetDataTable()
        {
            var dt = new DataTable();
            try
            {
                using (var connection = new SqlConnection(AUX.CNN))
                {
                    try
                    {
                        connection.Open();
                        using (SqlCommand scmd = sCommand)
                        {
                            scmd.Connection = connection;
                            //scmd.CommandTimeout = 480; 
                            scmd.CommandText = AUX.CMD;
                            scmd.CommandType = AUX.GETCMDT();
                            using (var da = new SqlDataAdapter(scmd))
                            {
                                da.Fill(dt);
                            }
                        }
                    }
                    catch (Exception es)
                    {
                        throw;
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return dt;
        }

        public DataSet GetDataSet(string NAME = "NAME")
        {
            var ds = new DataSet();
            try
            {
                using (var connection = new SqlConnection(AUX.CNN))
                {
                    try
                    {
                        connection.Open();
                        using (SqlCommand scmd = sCommand)
                        {
                            scmd.Connection = connection;
                            scmd.CommandText = AUX.CMD;
                            scmd.CommandType = AUX.GETCMDT();
                            //scmd.CommandTimeout = 480; // 8 minutos || NOTA: Valor anterior - 4 minutos de espera maxima por defcto son 30 segundos 
                            using (var da = new SqlDataAdapter(scmd))
                            {
                                try
                                {
                                    da.Fill(ds, NAME);
                                }
                                catch (SqlException ex)
                                {
                                    throw ex;
                                }

                                return ds;
                            }
                        }
                    }
                    catch
                    {
                        throw;
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        public int GetExecuteNonQueryR()
        {
            ushort reintentos = 0;
            int rows = 0;
            while (reintentos < 3)
            {
                using (var connection = new SqlConnection(AUX.CNN))
                {
                    connection.Open();
                    using (SqlTransaction myTrans = connection.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        using (SqlCommand scmd = sCommand)
                        {
                            scmd.Transaction = myTrans;
                            scmd.Connection = connection;
                            scmd.CommandText = AUX.CMD;
                            scmd.CommandType = AUX.GETCMDT();
                            scmd.CommandTimeout = 480; // 8 minutos || NOTA: Valor anterior - 4 minutos de espera maxima por defcto son 30 segundos 
                            try
                            {
                                rows = scmd.ExecuteNonQuery();
                                myTrans.Commit();
                                reintentos = 3;
                            }
                            catch (SqlException ex)
                            {
                                if (ex.Number == 1205)
                                {
                                    reintentos = (ushort)(reintentos + 1);
                                }
                                else
                                {
                                    myTrans.Rollback();
                                    throw;
                                }
                            }
                        }

                        connection.Close();
                    }
                }
            }

            return rows;
        }

        public object GetExecuteEscalar(string type)
        {
            using (SqlConnection connection = new SqlConnection(AUX.CNN))
            {
                connection.Open();
                using (SqlCommand scmd = sCommand)
                {
                    scmd.Connection = connection;
                    scmd.CommandText = AUX.CMD;
                    scmd.CommandType = AUX.GETCMDT();
                    scmd.CommandTimeout = 480;//IIf(sCommand.CommandTimeout > 480, sCommand.CommandTimeout, 480);
                    // 8 minutos || NOTA: Valor anterior - 4 minutos de espera maxima por defcto son 30 segundos 
                    try
                    {
                        switch (type)
                        {
                            case "DEFAULT":
                                {
                                    return scmd.ExecuteScalar();
                                }

                            //case "INT":
                            //    {
                            //        return MNI(scmd.ExecuteScalar());
                            //    }

                            //case "DECIMAL":
                            //    {
                            //        return MNDec(scmd.ExecuteScalar());
                            //    }

                            //case "DOUBLE":
                            //    {
                            //        return MND(scmd.ExecuteScalar());
                            //    }

                            //case "BIT":
                            //    {
                            //        return MNBool(scmd.ExecuteScalar());
                            //    }

                            //case "STRING":
                            //    {
                            //        return MNS(scmd.ExecuteScalar());
                            //    }

                            //case "STRINGNOUPPER":
                            //    {
                            //        return MNS(scmd.ExecuteScalar(), false);
                            //    }

                            //case "DATE":
                            //    {
                            //        return MNDate(scmd.ExecuteScalar);
                            //    }

                            //case "HOUR":
                            //    {
                            //        return MNHour(scmd.ExecuteScalar);
                            //    }

                            //case "BYTE":
                            //    {
                            //        return scmd.ExecuteScalar as byte[];
                            //    }

                            case "XML":
                                {
                                    System.Xml.XmlDocument docXML = new System.Xml.XmlDocument();
                                    using (System.Xml.XmlReader Reader = scmd.ExecuteXmlReader())
                                    {
                                        docXML.Load(Reader);
                                    }
                                    return docXML;
                                }

                            //case "OTHER":
                            //    {
                            //        return MNSX(scmd.ExecuteScalar());
                            //    }

                            default:
                                {
                                    return scmd.ExecuteScalar();
                                }
                        }
                        //connection.Close();
                    }
                    catch (Exception ex)
                    {
                        connection.Close();
                        throw ex;
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }
        }

        public DataRowCollection GetExecuteReader()
        {
            using (SqlConnection connection = new SqlConnection(AUX.CNN))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand scmd = sCommand)
                    {
                        scmd.Connection = connection;
                        scmd.CommandText = AUX.CMD;
                        scmd.CommandType = AUX.GETCMDT();
                        //scmd.CommandTimeout = 480; // 8 minutos || NOTA: Valor anterior - 4 minutos de espera maxima por defcto son 30 segundos 
                        using (DataTable dt = new DataTable())
                        {
                            try
                            {
                                dt.Load(scmd.ExecuteReader());
                            }
                            catch (SqlException ex)
                            {
                                throw ex;
                            }
                            return dt.Rows;
                        }
                    }
                }
                catch
                {
                    throw;
                }
                finally
                {
                    connection.Close();
                }

            }
        }

        public void SetParameters(string name, object valor)
        {
            sCommand.Parameters.AddWithValue(name, valor);
        }

        private partial class Auxiliares
        {
            private string m_cmd;
            private string m_cnn;
            private bool m_cmdt;

            public string CMD
            {
                get
                {
                    return m_cmd;
                }

                set
                {
                    m_cmd = value;
                }
            }

            public string CNN
            {
                get
                {
                    return m_cnn;
                }

                set
                {
                    m_cnn = value;
                }
            }

            public bool CMDT
            {
                get
                {
                    return m_cmdt;
                }

                set
                {
                    m_cmdt = value;
                }
            }

            public CommandType GETCMDT()
            {
                if (m_cmdt)
                {
                    return CommandType.StoredProcedure;
                }
                else
                {
                    return CommandType.Text;
                }
            }
        }
    }
}