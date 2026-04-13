using iTextSharp.text.pdf.events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TrazabilidadJansa.clases
{
    public class Wms
    {
    }
    public class Config_Bodegas
    {
        public int ID { get; set; }
        public string Nombre { get; set; }
        public string PREFIJO { get; set; }
        public int Del { get; set; }
        public int Select { get; set; }
    }
    public class Logs
    {
        public int ID { get; set; }
        public string REFERENCIA { get; set; }
        public string OPCION { get; set; }
        public string TIPOMOD { get; set; }
        public int USUARIO { get; set; }
        public string FECHA { get; set; }
        public string NOTA { get; set; }
        public int Del { get; set; }
        public int Select { get; set; }
    }
    public class Transfer
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int traClave { get; set; }
        public string tranombre { get; set; }
        public string tradireccion { get; set; }
        public string traciudad { get; set; }
        public string traEstado { get; set; }
        public string traCP { get; set; }
        public string tratelefono { get; set; }
        public string trafax { get; set; }
        public string tracontacto { get; set; }
        public string traemail { get; set; }
        public string OBS { get; set; }
        public string RFC { get; set; }
        public string CURP { get; set; }
        public string CLAVE_PAIS { get; set; }
        public string IDENTIFICADOR { get; set; }
        public string ULTIMA_MOD { get; set; }
        public int USUARIO_ID { get; set; }
        public string CAAT { get; set; }
        public string SCAC { get; set; }
        public bool FLEREMAUT { get; set; }
        public string SCAC_CODE { get; set; }
        public string TRANUM { get; set; }
        public bool ACTIVO { get; set; }
        public bool CTPAT { get; set; }
        public string Date_ADD { get; set; }
        public int User_ADD { get; set; }
        public string CTPATCODE { get; set; }
        public int EXPRESS { get; set; }
    }
    public class CargosBodega
    {
        public int ID { get; set; }
        public string REFERENCIA { get; set; }
        public int ConceptoID { get; set; }
        public decimal Cantidad { get; set; }
        public string Para { get; set; }
        public int Responsable { get; set; }
        public string Date_Add { get; set; }
        public int User_Add { get; set; }
        public string Date_Update { get; set; }
        public int User_Update { get; set; }
        public int Bodega { get; set; }
        public bool ACTIVO { get; set; }
        public int Del { get; set; }
        public int Select { get; set; }
        public int  FacturaID { get; set; }
        public int ClienteId { get; set; }

    }
    public class Factura
    {
        public int ID { get; set; }
        public string Folio { get; set; }
        public int Cliente { get; set; }
        public double Total { get; set; }
        public string Date_add { get; set; }
        public int User_add { get; set; }
        public string Date_update { get; set; }
        public int user_update { get; set; }
        public bool Pagada { get; set; }
        public string Fecha_Pago { get; set; }
        public bool Cancelada { get; set; }
        public string Fecha_Cancela { get; set; }
        public string MotivoCancelada { get; set; }
        public int UserCancela { get; set; }
        public Catalogos.Cargos[] Detalle;
        public int Del { get; set; }
        public int Select { get; set; }

        public string TipoUser { get; set; } = "0";

    }
        public class SubdivisionsBodega
    {
        public int ID { get; set; }
        public float Cantidad { get; set; }
        public int User_ADD { get; set; }
        public int BodegaID { get; set; }
    }
    
    public class ConsignatariosBodega
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int ID { get; set; }
        public int Cliente_ID { get; set; }
        public string Clave { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string SectorCol { get; set; }
        public string Cd { get; set; }
        public string Edo { get; set; }
        public string Pais { get; set; }
        public string CP { get; set; }
        public string Tel { get; set; }
        public string Email { get; set; }
        public string RFC { get; set; }
        public string CURP { get; set; }
        public string CONTACTONombre { get; set; }
        public bool Activo { get; set; }
        public int USER_ADD { get; set; }
        public string DATE_ADD { get; set; }
        public int USER_UPDATE { get; set; }
        public string DATE_UPDATE { get; set; }
        public string SUPPLIERCODI { get; set; }
    }
    public class LineasBodega
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Cp { get; set; }
        public string Ciudad { get; set; }
        public string Contacto { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Fecha_reg { get; set; }
        public int UserInsert { get; set; }
        public string Fecha_Up { get; set; }
        public int UserUP { get; set; }
        public string Edo { get; set; }
        public string Pais { get; set; }
        public bool Activo { get; set; }
        public string SCAC { get; set; }
    }

    public class Sucursales
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int ID { get; set; }
        public string sucursal { get; set; }
        public string direccion { get; set; }
        public string Sector { get; set; }
        public string ciudad { get; set; }
        public string Estado { get; set; }
        public string pais { get; set; }
        public string cp { get; set; }
        public string telefono { get; set; }
        public string fax { get; set; }
        public string prefijor { get; set; }
        public string sufijor { get; set; }
        public int despachos { get; set; }
        public string prefijod { get; set; }
        public string sufijod { get; set; }
        public int USER_ADD { get; set; }
        public string DATE_ADD { get; set; }
        public int USER_UPDATE { get; set; }
        public string DATE_UPDATE { get; set; }
        public string prefijoC { get; set; }
        public int OCs { get; set; }
        public string Lo_Susursal { get; set; }
        public bool ACTIVO { get; set; }
    }
    public class NumPartes
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int ID { get; set; }
        public string description { get; set; }
        public string numparte { get; set; }
        public string numeroparteprov { get; set; }
        public int USER_ADD { get; set; }
        public string DATE_ADD { get; set; }
        public int USER_UPDATE { get; set; }
        public string DATE_UPDATE { get; set; }
        public decimal weightlbs { get; set; }
        public bool Activo { get; set; }
        public int Cliente_ID { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int Unidad1 { get; set; }
        public int Cantidad1 { get; set; }
        public int Unidad2 { get; set; }
        public int Cantidad2 { get; set; }
        public string CUSTOMERID { get; set; }
        public string CURRENCY_TYPE { get; set; }
        public string Cate_ria { get; set; }
        public string HTSMX { get; set; }
        public string HTSUSA { get; set; }
    }
    public class SeccionesBodega
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int ID { get; set; }
        public string descripcion { get; set; }
        public int USER_ADD { get; set; }
        public string DATE_ADD { get; set; }
        public int USER_UPDATE { get; set; }
        public string DATE_UPDATE { get; set; }
        public bool Activo { get; set; }
        public int BodegaID { get; set; }
    }
    public class Racks
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int ID { get; set; }
        public string descripcion { get; set; }
        public int USER_ADD { get; set; }
        public string DATE_ADD { get; set; }
        public int USER_UPDATE { get; set; }
        public string DATE_UPDATE { get; set; }
        public bool Activo { get; set; }
        public int SeccionID { get; set; }
    }
    public class ConceptosCargos
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int Id { get; set; }
        public string Descrpcion { get; set; }
        public string Codi { get; set; }
        public int User_ADD { get; set; }
        public string Date_ADD { get; set; }
        public int User_Update { get; set; }
        public string Date_Update { get; set; }
        public decimal Costo { get; set; }
    }
    public class ClavesPNC
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int ID { get; set; }
        public string Codi { get; set; }
        public string Descripcion { get; set; }
    }
    public class EntradaBodega
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int ID { get; set; }
        public string control { get; set; }
        public int bodegaId { get; set; }
        public string fecha_llegada { get; set; }
        public string hora_llegada { get; set; }
        public int cliente { get; set; }
        public string bl { get; set; }
        public string factura { get; set; }
        public string referencia_cliente { get; set; }
        public string entrada { get; set; }
        public int linea { get; set; }
        public string caja { get; set; }
        public string sellos { get; set; }
        public string comentarios { get; set; }

        public string gatepass { get; set; }
        public int total_tarimas { get; set; }
        public int USER { get; set; }
        public string numero_orden { get; set; }
        public string po { get; set; }
        public bool danada { get; set; }
        public bool pl { get; set; }
        public int UnidadG { get; set; }
        public int Status { get; set; }
        public bool Directo { get; set; }
        public int Total_Tarimas2 { get; set; }
        public string Fecha_Descar { get; set; }
        public string IniD { get; set; }
        public string FinD { get; set; }
        public bool CAPTURAFINALIZADA { get; set; }
        public bool Transbordo { get; set; }

        public bool Subdividida { get; set; } = false;
        public bool Ltl { get; set; }
        public inventariovivo[] Detalle;
        public string[] PckList { get; set; }
    }
    public class OrdenesDeCarga
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int Id { get; set; }
        public string Folio { get; set; }
        public int Carrier { get; set; }
        public string Caja { get; set; }
        public int UserAdd { get; set; }
        public string DateADD { get; set; }
        public bool Activa { get; set; }
        public string Fecha_Update { get; set; }
        public string Fecha_Cierre { get; set; }
        public int Cliente { get; set; }
        public int UserUpdate { get; set; }
        public int UserCierra { get; set; }
        public int Bodega { get; set; }
        public bool Cancelada { get; set; }
        public int User_Cancela { get; set; }
        public string Fecha_Cancela { get; set; }
        public string Fecha_salida_real { get; set; }
        public string Hora_Salida_real { get; set; }
    }
    public class inventarioDesalida
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int ID { get; set; }
        public int ID_INV { get; set; }
        public string no_controls { get; set; }
        public string no_parte { get; set; }
        public string descripcion { get; set; }
        public int unidad { get; set; }
        public double Cantidad_Salida { get; set; }
        public string no_pallet { get; set; }
        public string DateAdd { get; set; }
        public int UserAdd { get; set; }
        public int Bodega { get; set; }
        public double Peso { get; set; }
        public string Serie { get; set; }
        public int Seccion { get; set; }

        public int rack { get; set; }
        public string numero_referencia { get; set; }
        public string no_controle { get; set; }
        public double cantidad_bulto { get; set; }
        public int unidad_bulto { get; set; }
        public string LOTE_TARIMA { get; set; }
        public string LOTE_CLIENTE { get; set; }
        public string LOTE { get; set; }
        public int TARIMA { get; set; }
        public string PACKLIST { get; set; }
        public bool DirectaOC { get; set; } = false;

        public string ConsecutivoOC { get; set; } = "0";
    }
    public class Pallets
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int ID { get; set; }
        public string no_pallet { get; set; }
        public string fecha_cierre { get; set; }
        public int USER_ADD { get; set; }
        public string DATE_ADD { get; set; }
        public int USER_UPDATE { get; set; }
        public string DATE_UPDATE { get; set; }
        public string dispatched_date { get; set; }
        public int dispatched_user { get; set; }
        public string departure_date { get; set; }
        public int departure_user { get; set; }
        public int Orden_carga { get; set; }
        public int TipoBulto { get; set; }
        public string No_ControlS { get; set; }
        public int Secuencia { get; set; }
        public bool Escaneado { get; set; }

        public string D3 { get; set; }
    }
    public class Salidas
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int ID { get; set; }
        public string no_control { get; set; }
        public int bodega { get; set; }
        public string fecha_salida { get; set; }
        public string hora_salida { get; set; }
        public int cliente { get; set; }
        public int linea { get; set; }
        public string caja { get; set; }
        public string placas { get; set; }
        public string sellos { get; set; }
        public int USER_ADD { get; set; }
        public string DATE_ADD { get; set; }
        public int USER_UPDATE { get; set; }
        public string DATE_UPDATE { get; set; }
        public bool cancelado { get; set; }
        public string date_start_validateSNP { get; set; }
        public string date_end_validateSNP { get; set; }
        public int user_validateSNP { get; set; }
        public string date_start_validateSNI { get; set; }
        public string date_end_validateSNI { get; set; }
        public int user_validateSNI { get; set; }
        public string trackingBOL { get; set; }
        public string gps { get; set; }
        public string departure_date { get; set; }
        public int user_cancel { get; set; }
        public int user_departure { get; set; }
        public string especial_instructions { get; set; }
        public string shipto { get; set; }
        public string packing { get; set; }
        public string print_pick_list_date { get; set; }
        public string print_packing_slip_date { get; set; }
        public int Consignatario { get; set; }
        public bool Finalizada { get; set; }
        public string Fecha_fin { get; set; }
        public int TipoF { get; set; }
        public string OC { get; set; }
        public bool GenBodega { get; set; }
        public bool Directo { get; set; }
        public int Cantidad_Salida_Tarimas { get; set; }
        public bool Notificado { get; set; }
        public string PO { get; set; }
        public string ORDERNUMBER { get; set; }
        public bool CAPTURA_FINALIZADA { get; set; }
        public string DRIVER { get; set; }
        public string REFERENCIAS { get; set; }
        public inventarioDesalida[] Detalle;
        public bool Directa { get; set; }

        public bool Edirecta { get; set; } = false;
    }
    public class Tarifas
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int Id { get; set; }
        public int Cliente { get; set; }
        public int Unidad { get; set; }
        public int Dias { get; set; }
        public decimal Costo { get; set; }
        public int User_ADD { get; set; }
        public string Date_add { get; set; }
        public int User_Update { get; set; }
        public string Date_Update { get; set; }
        public int TipoTarifa_as { get; set; }
    }
    public class TipoTarifas
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Clave { get; set; }
        public int User_ADD { get; set; }
        public string Date_add { get; set; }
        public int User_Update { get; set; }
        public string Date_Update { get; set; }
    }
    public class Comentario
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int Id { get; set; }
        public int GetId { get; set; }
        public int OutId { get; set; }
        public string Coment { get; set; }
        public int User_ADD { get; set; }
        public string Typo { get; set; }
    }
    public class FotoOC
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int Id { get; set; }
        public int OcId { get; set; }
        public string Foto { get; set; }

        public string Comentario { get; set; }
        public int User_ADD { get; set; }
    }
    public class Fleteras
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int fleClave { get; set; }
        public string fleNombre { get; set; }
        public string flePais { get; set; }
        public string fleDireccion { get; set; }
        public string fleCiudad { get; set; }
        public string fleEstado { get; set; }
        public string fleCPostal { get; set; }
        public string fleTelefono { get; set; }
        public string fleFax { get; set; }
        public string fleContacto { get; set; }
        public string fleemail { get; set; }
        public string OBS { get; set; }
        public string CLAVE_PAIS { get; set; }
        public string IDENTIFICADOR { get; set; }
        public string ISR { get; set; }
        public bool PARA_ARTEVA { get; set; }
        public string CLAVE_ARTEVA { get; set; }
        public string ULTIMA_MOD { get; set; }
        public string PROVEEDOR8 { get; set; }
        public int USUARIO_ID { get; set; }
        public string FLE_DOW { get; set; }
        public string SCAC { get; set; }
        public string scac_code { get; set; }
        public bool ISPAQUETERIA { get; set; }
        public string MASCORREOS { get; set; }
        public string FLENUM { get; set; }
        public bool CANCELADO { get; set; }
    }

    public class inventariovivo
    {
        public int Del { get; set; }
        public int Select { get; set; }
        public int ID { get; set; }
        public string no_control { get; set; }
        public int bodega { get; set; }
        public string serie { get; set; }
        public string no_parte { get; set; }
        public string descripcion { get; set; }
        public string numero_referencia { get; set; }
        public double cantidad { get; set; }
        public double cantidad_disponible { get; set; }
        public int unidad { get; set; }
        public double peso { get; set; }
        public int seccion { get; set; }
        public int rack { get; set; }
        public string no_controlS { get; set; }
        public double cantidad_salida { get; set; }
        public int USER { get; set; }

        public string no_pallet { get; set; }
        public string no_parte_c { get; set; }
        public string rma { get; set; }
        public string Packlist { get; set; }
        public int Cliente { get; set; }
        public double cantidad_bulto { get; set; }
        public int unidad_bulto { get; set; }
        public bool Damage { get; set; }
        public bool HAZMAT { get; set; }
        public string STATUS { get; set; }
        public string EXPIRATIONDATE { get; set; }
        public int cantidad_retencion { get; set; }
        public string codigo_retencion { get; set; }
        public string lote_tarima { get; set; }
        public string temperature { get; set; }
        public string lote_cliente { get; set; }
        public int CANTIDAD_RENTENCION { get; set; }
        public string LOTE { get; set; }
        public string HAZMAT_CODE { get; set; }

        public int Row { get; set; }
        public int ParteID { get; set; }

        public int Consecutivo { get; set; }
    }
}