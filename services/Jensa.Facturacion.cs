using System;
using System.Web.Services;
using TrazabilidadJansa.clases;
using Newtonsoft.Json;
using System.Data;
using System.Collections.Generic;
using System.Configuration;
using TrazabilidadJansa.app;

namespace TrazabilidadJansa.services
{
	public partial class Jensa
	{
		[WebMethod]
		public string CargosSinFacturar(string datos)
		{
			DataTable Resp = UtileriasJJ.TablaResponse();
			try
			{
				var parametros = JsonConvert.DeserializeObject<Parametros>(datos);
				ServiceSQL data = new ServiceSQL("spS_facturacion", true);
				data.SetParameters("@fechaInicio", parametros.StrFechaInicio+" 00:00:00");
				data.SetParameters("@fechaFinal", parametros.StrFechaFinal+" 23:59:59");
				data.SetParameters("@ClienteID", parametros.ClienteID);
				data.SetParameters("@Bodega", parametros.StrBodega);
				data.SetParameters("@OP", parametros.TipoOpcion);
				data.SetParameters("@Control", parametros.StrReferencia);
				Resp = data.GetDataTable();
			}
			catch (Exception ex)
			{
				Resp.Rows.Add("0", ex.Message);
			}
			return UtileriasJJ.tablaserializada(Resp);
		}

		[WebMethod]
		public string ABM_Factura(string datos)
		{
			DataTable Resp = UtileriasJJ.TablaResponse();
			try
			{
				var parametros = JsonConvert.DeserializeObject<Factura>(datos);
				string Prefijo = "INV" + DateTime.Now.ToString("yyMMdd");
				parametros.Folio = Prefijo + MetodosDB.GetLastOperationNum(Prefijo,"INV");

				ServiceSQL data = new ServiceSQL("SP_UI_Factura", true);
				data.SetParameters("@Id", parametros.ID);
				data.SetParameters("@Folio", parametros.Folio);
				data.SetParameters("@Total", parametros.Total);
				data.SetParameters("@Fecha_Pago", parametros.Fecha_Pago);
				data.SetParameters("@Pagada", parametros.Pagada);
				data.SetParameters("@Cancelada", parametros.Cancelada);
				data.SetParameters("@Fecha_Cancela", parametros.Fecha_Cancela);
				data.SetParameters("@MotivoCancelada", parametros.MotivoCancelada);
				data.SetParameters("@User", parametros.User_add);
				data.SetParameters("@Del", parametros.Del);
				data.SetParameters("@Sel", parametros.Select);
				Resp = data.GetDataTable();
				if (Resp.Rows.Count > 0)
				{
					if (Resp.Rows[0]["Exito"].ToString() == "1")
					{
						string FacturaID = Resp.Rows[0]["Descripcion"].ToString().Split('-')[0];

						foreach (Catalogos.Cargos Cargo in parametros.Detalle)
						{
							/*Metodo para actualizar solo la factura los cargos que vengan en el detalle*/
							ServiceSQL datag = new ServiceSQL("SpiU_Cargos", true);
							datag.SetParameters("@ID", Cargo.ID);
							datag.SetParameters("@ClienteID", Cargo.FacturaId);
							DataTable AuxCargo = datag.GetDataTable();
						}
					}
				}


			}	
			catch (Exception ex)
			{
				Resp.Rows.Add("0", ex.Message);
			}
			return UtileriasJJ.tablaserializada(Resp);
		}

	}
}