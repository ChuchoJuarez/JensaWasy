using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TrazabilidadJansa.clases
{
    public class Utilerias
    {
    }
    public class Usuario
    {
        public int StrID { get; set; }
        public string StrNombreUsuario { get; set; }
        public string StrUsuarioName { get; set; }
        public string StrPassword { get; set; }
        public int StrTipoLog { get; set; }
        public int StrNivel { get; set; }
        public int StrInterno { get; set; }
        public int StrArea { get; set; }
        public int StrOficina { get; set; }
        public string StrEmailUsuario { get; set; }
        public string StrCelUsuario { get; set; }
        public int StrActivo { get; set; }
        public int StrTUserAdd { get; set; }
        public int StrDelete { get; set; }
        public string StrCompanycode { get; set; } = "";
    }
    public class FileCliente
    {
        public int StrID { get; set; }
        public string FechaVigencia { get; set; }
        public string Base64 { get; set; }
        public int Tipo { get; set; }
        public int StrDelete { get; set; }
        public int StrTUserAdd { get; set; }
        public string StrCompanycode { get; set; } = "";
        public int StrInterno { get; set; }

        public string StrFname { get; set; } = "";
    }

    public class FiltrosReporte
    {
        public int ReporteID { get; set; }
        public string FechaInicio { get; set; } = "";
        public string FechaFin { get; set; } = "";
        public int? BodegaId { get; set; }
        public int? SeccionId { get; set; }
        public int? ClienteId { get; set; }
        public int? PatioId { get; set; }
        public int? RackId { get; set; }
        public int? Pagada { get; set; }
        public int? Top { get; set; }
        public bool GenerarExcel { get; set; } = false;
    }
    public class ReportResponse
    {
        public string SerializedData { get; set; } // Para DataTable
        public string ExcelBase64 { get; set; }    // Para Excel en Base64
        public bool GenerarExcel { get; set; }      // Flag para indicar qué devolver
    }
    public class ResultadoProcesadoHTML
    {
        public string Texto { get; set; }
        public bool TieneIcono { get; set; }
        public string TipoIcono { get; set; } // danger, success, warning, info
    }



    public class Transbordo
    {
        public int ID { get; set; }
        public int EntradaID { get; set; }
        public int Linea { get; set; }
        public string Caja { get; set; }
        public string Sellos { get; set; }
        public string Comentarios { get; set; }
        public string Placas { get; set; } = "";
        public string Especial_instrucciones { get; set; }
        public int UserID { get; set; } = 0;
        public int Delete { get; set; } = 0;
        public int EndTransbordo { get; set; } = 0;
        public int CancelTransbordo { get; set; } = 0;
    }
    public class Parametros
    {
        public string StrFechaInicio { get; set; }
        public string StrFechaFinal { get; set; }
        public string StrReferencia { get; set; }
        public string StrPREF { get; set; }
        public string StrBodega { get; set; }
        public int StrReporte { get; set; }
        public string StrTipo { get; set; }
        public string StrTipoArribo { get; set; }
        public string StrRegimen { get; set; }
        public string ClienteID { get; set; }

        public int PedEmb { get; set; }
        public string TipoOpcion { get; set; }
    }
    public class Entrada
    {
        public Int32 StrTransaccion { get; set; }
        public string StrID { get; set; }
        public string StrNoControl { get; set; }
        public string StrBodega { get; set; }
        public string StrCliente { get; set; }
        public string StrVendedor { get; set; }
        public string StrFechaLlegada { get; set; }
        public string StrHoraLlegada { get; set; }
        public string StrFactura { get; set; }
        public string StrReferenciaCliente { get; set; }
        public string StrBL { get; set; }
        public string StrEntrada { get; set; }
        public string StrLinea { get; set; }
        public string StrCaja { get; set; }
        public string StrPlacas { get; set; }
        public string StrSellos { get; set; }
        public string StrTotalTarimas { get; set; }
        public string StrEnTransito { get; set; }
        public string StrComentarios { get; set; }
        public string StrNumeroOrden { get; set; }
        public string StrGPS { get; set; }
        public string StrPackingList { get; set; }
        public string StrPO { get; set; }
        public string StrTipo { get; set; }
        public string StrDocumento { get; set; }
        public string StrTrackingBOL { get; set; }
        public string StrOpcion { get; set; }
        public string StrPallet { get; set; }
        public string StrItems { get; set; }
        public Int32 StrUsuario { get; set; }
        public string[] PckList { get; set; }
        public string StrUnidadG { get; set; }
        public string StrConsig { get; set; }
        public string StrShipto { get; set; }
        public string StrStatus { get; set; }
    }
    public class Cliente
    {
        public int StrID { get; set; }
        public string StrTNumCliente { get; set; }
        public string StrTNombre1 { get; set; }
        public string StrTNombre2 { get; set; }
        public string StrTApellidos { get; set; }
        public string StrTDireccion { get; set; }
        public int StrTCd { get; set; }
        public int StrTEdo { get; set; }
        public int StrTPais { get; set; }
        public int StrTSexo { get; set; }
        public int StrTRaza { get; set; }
        public int StrTOjos { get; set; }
        public int StrTPelo { get; set; }
        public string StrTcp { get; set; }
        public float StrTEstatura { get; set; }
        public float StrTPeso { get; set; }

        public string StrIdenID { get; set; }
        public string StrTEmail { get; set; }
        public string StrTFTel { get; set; }
        public string StrTB4Foto { get; set; }
        public string StrTB64Firma { get; set; }
        public string StrTB64Huella { get; set; }
        public string StrTFechaNac { get; set; }
        public string StrTFechaEmi { get; set; }
        public string StrTFechaExp { get; set; }
        public string StrTFechaCan { get; set; }
        public int StrTUserAdd { get; set; }
        public int StrDelete { get; set; }
        public int StrActivo { get; set; }

        public string Placas { get; set; }
    }
    public class DetalleTicket
    {
        public int id { get; set; }
        public int producto { get; set; }
        public decimal cantidad { get; set; }
        public decimal precio { get; set; }
        public int ticket_Id { get; set; }
        public string foto_producto { get; set; }
        public string evidencia { get; set; }
        public int user_add { get; set; }
        public int StrDelete { get; set; }
        public string Folioticket { get; set; }
        public int Pos { get; set; }
        public string productoName { get; set; }
        public string foliop { get; set; }
        public string Tipo { get; set; }

        public decimal Bruto { get; set; }
        public decimal Neto { get; set; }
        public string UnidadTxt { get; set; }
        public int UnidadId { get; set; }
        public decimal Tara { get; set; }
    }
    public class Ticket
    {
        public int id { get; set; }
        public int cliente { get; set; }
        public decimal productos { get; set; }
        public decimal total { get; set; }
        public string folio { get; set; }
        public int estatus { get; set; }
        public string estatustxt { get; set; }
        public int user_add { get; set; }
        public string notas { get; set; }
        public int StrDelete { get; set; }

        public ExpedienteTicket Expediente { get; set; }
        public DetalleTicket[] Detalle { get; set; }
    }
    public class ExpedienteTicket
    {
        public string Folioticket { get; set; }
        public int id { get; set; }
        public int ticket_id { get; set; }
        public string evidencia { get; set; }
        public string foto_cara { get; set; }
        public string identificacion { get; set; }
        public string huella { get; set; }
        public string idbarcode { get; set; }
        public string vehiculo { get; set; }
        public string firma { get; set; }
        public int user_add { get; set; }
        public int StrDelete { get; set; }
    }
    public class Productos
    {
        public int id { get; set; }
        public int Tipo_producto_id { get; set; }
        public string tipo { get; set; }
        public int StrDelete { get; set; }
        public int user_add { get; set; }
        public int Activo { get; set; }
        public int EsMetal { get; set; }
        public int Tipo_Metal { get; set; }
        public string marca { get; set; }
        public string modelo { get; set; }
        public string serie { get; set; }
        public decimal precio_venta { get; set; }
        public decimal precio_compra { get; set; }
        public decimal PesoBruto { get; set; }
        public decimal PesoNeto { get; set; }
        public decimal Tare { get; set; }
        public int Unidad { get; set; }
        public string descripcion { get; set; }
        public string notas { get; set; }
        public string nombre { get; set; }
        public string folio { get; set; }
        public string anio { get; set; }
    }

}