using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TrazabilidadJansa.clases
{
    public class Catalogos
    {

            public class Lineas
            {
                public int ID { get; set; }
                public string Nombre { get; set; }
                public string Direccion { get; set; }
                public string Cp { get; set; }
                public string Ciudad { get; set; }
                public string Contacto { get; set; }
                public string Telefono { get; set; }
                public string Email { get; set; }
                public string Edo { get; set; }
                public string Pais { get; set; }
                public int Delete { get; set; }
                public int StrUsuario { get; set; }
                public int Activo { get; set; }
                public string SCAC { get; set; }
            }
            public class Clientes
            {
                public int ID { get; set; }
                public string NUMERO { get; set; }
                public string Nom { get; set; }
                public string Dir { get; set; }
                public string Dir2 { get; set; }
                public string Cd { get; set; }
                public string Pais { get; set; }
                public string Edo { get; set; }
                public string CP { get; set; }
                public string Tel { get; set; }
                public string Fax { get; set; }
                public string Email { get; set; }
                public string RFC { get; set; }
                public string CURP { get; set; }
                public string CONTACTO { get; set; }
                public string CLAVE { get; set; }
                public double TerminoPago { get; set; }
                public double DiasLibres { get; set; }
                public double CostoXCarton { get; set; }
                public int Delete { get; set; }
                public int StrUsuario { get; set; }
                public int Activo { get; set; }
                public int NotificaArribo { get; set; }
                public int NotificaSurtido { get; set; }
                public int NotificaCarga { get; set; }
                public int Grupo { get; set; }
                public bool strPrePicking { get; set; }
                public int strConsecutivePallet { get; set; }
            }
            public class Consignatario
            {
                public int ID { get; set; }
                public string NUMERO { get; set; }
                public string Nom { get; set; }
                public string Dir { get; set; }
                public string CustomerID { get; set; }
                public string Dir2 { get; set; }
                public string Cd { get; set; }
                public string Pais { get; set; }
                public string Edo { get; set; }
                public string CP { get; set; }
                public string Tel { get; set; }
                public string Fax { get; set; }
                public string Email { get; set; }
                public string RFC { get; set; }
                public string CURP { get; set; }
                public string CONTACTO { get; set; }
                public int Delete { get; set; }
                public int StrUsuario { get; set; }
                public int Activo { get; set; }
                public int ClienteID { get; set; }
            }
            public class Secciones
            {
                public int ID { get; set; }
                public string descripcion { get; set; }
                public string rack { get; set; }
                public string family { get; set; }
                public int Delete { get; set; }
                public int StrUsuario { get; set; }
                public int Activo { get; set; }
            }
            public class Incidencias
            {
                public int ID { get; set; }
                public string TypeIncident { get; set; }
                public string Incident { get; set; }
                public int Delete { get; set; }
                public int StrUsuario { get; set; }
                public int Activo { get; set; }
            }
            public class CodigoRetencion
            {
                public int ID { get; set; }
                public string codigoRetencion { get; set; }
                public string descripcion { get; set; }
                public int Delete { get; set; }
                public int StrUsuario { get; set; }
                public int Activo { get; set; }
            }

            public class Empaques
            {
                public int ID { get; set; }
                public string descripcion { get; set; }
                public int Delete { get; set; }
                public int StrUsuario { get; set; }
                public bool Activo { get; set; }
            }
            public class Gastos
            {
                public int ID { get; set; }
                public string descripcion { get; set; }
                public string codigo { get; set; }
                public float costo { get; set; }
                public int Delete { get; set; }
                public int StrUsuario { get; set; }
                public int ClienteID { get; set; }
                public bool Activo { get; set; }
            }

            public class Grupos
            {
                public int ID { get; set; }
                public string groupname { get; set; }
                public string clienteID { get; set; }
                public int Delete { get; set; }

            }
            public class Bodega
            {
                public int ID { get; set; }
                public string StrOficina { get; set; }
                public string StrDireccion { get; set; }
                public string StrDireccion2 { get; set; }
                public string StrCiudadEstado { get; set; }
                public string StrPais { get; set; }
                public string StrCp { get; set; }
                public string StrTelefono { get; set; }
                public string StrFax { get; set; }
                public string StrPaginaWeb { get; set; }
                public string StrPrefijoR { get; set; }
                public string StrPrefijoD { get; set; }
                public string StrPrefijoC { get; set; }
                public int StrUsuario { get; set; }
                public int StrImHeaderReportes { get; set; }
                public int StrImHeaderEtiq { get; set; }
                public int StrLogoHeaderReporte { get; set; }
                public int StrLogoHeaderEtiq { get; set; }
                public string StrLogoB64 { get; set; }
                public int Delete { get; set; }
                public int Activo { get; set; }
            }
            public class Partes
            {
                public int ID { get; set; }
                public string numero_parte { get; set; }
                public string CustomerID { get; set; }
                public string numero_parte_prov { get; set; }
                public string fru_description { get; set; }
                public double weightlbs { get; set; }
                public int clienteID { get; set; }
                public double PrecioUnitario { get; set; }
                public int Delete { get; set; }
                public int StrUsuario { get; set; }
                public int Activo { get; set; }
                public int unidad1 { get; set; }
                public int unidad2 { get; set; }
                public int cantidad1 { get; set; }
                public int cantidad2 { get; set; }
                public string Family { get; set; }
                public string strCurrencyType { get; set; }
            }
            public class Usuario
            {
                public int ID { get; set; }
                public string Username { get; set; }
                public string Pwd { get; set; }
                public string Email { get; set; }
                public string Ph { get; set; }
                public int Delete { get; set; }
                public int StrUsuario { get; set; }
                public int Activo { get; set; }
                public int NotificaArribo { get; set; }
                public int NotificaSurtido { get; set; }
                public int NotificaCarga { get; set; }
                public int Nivel { get; set; }
                public int ClienteID { get; set; }
            }
            public class Tarifa
            {
                public int ID { get; set; }
                public int Cliente { get; set; }
                public int Unidad { get; set; }
                public int Dias { get; set; }
                public float Costo { get; set; }
                public int Delete { get; set; }
                public int StrUsuario { get; set; }
            }
            public class Cargos
            {
                public int ID { get; set; }
                public string Control { get; set; }
                public int Concepto { get; set; }
                public int Cantidad { get; set; }
                public string Para { get; set; }
                public int Responsable { get; set; }
                public int Bodega { get; set; }
                public string Mpg { get; set; }
                public string Referencia { get; set; }
                public int Delete { get; set; }
                public int StrUsuario { get; set; }
                public string ClienteID { get; set; }
            }
        }
}