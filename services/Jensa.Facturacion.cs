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
				data.SetParameters("@fechaInicio", parametros.StrFechaInicio + " 00:00:00");
				data.SetParameters("@fechaFinal", parametros.StrFechaFinal + " 23:59:59");
				data.SetParameters("@ClienteID", parametros.ClienteID);
				data.SetParameters("@Bodega", parametros.StrBodega);
				data.SetParameters("@OP", parametros.TipoOpcion);
				data.SetParameters("@Control", parametros.StrReferencia);
				data.SetParameters("@FacturaID", int.Parse(parametros.StrTipo));
				Resp = data.GetDataTable();
			}
			catch (Exception ex)
			{
				Resp.Rows.Add("0", ex.Message);
			}
			return UtileriasJJ.tablaserializada(Resp);
		}

		[WebMethod]
		public string MonitorFacturacion(string datos)
		{
			DataTable Resp = UtileriasJJ.TablaResponse();
			try
			{
				var parametros = JsonConvert.DeserializeObject<Parametros>(datos);
				ServiceSQL data = new ServiceSQL("spS_MonitorFacturacion", true);
				data.SetParameters("@fechaInicio", parametros.StrFechaInicio + " 00:00:00");
				data.SetParameters("@fechaFinal", parametros.StrFechaFinal + " 23:59:59");
				data.SetParameters("@ClienteID", parametros.ClienteID);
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
				parametros.Folio = Prefijo + MetodosDB.GetLastOperationNum(Prefijo, "INV");

				ServiceSQL data = new ServiceSQL("SP_UI_Factura", true);
				data.SetParameters("@Id", parametros.ID);
				data.SetParameters("@Folio", parametros.Folio);
				data.SetParameters("@Cliente", parametros.Cliente);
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
							ServiceSQL datag = new ServiceSQL("SpiU_ChargesWms", true);
							datag.SetParameters("@ID", Cargo.ID);
							datag.SetParameters("@Control", "");
							datag.SetParameters("@Concepto", 0);
							datag.SetParameters("@Cantidad", 0);
							datag.SetParameters("@Para", "CUSTOMER");
							datag.SetParameters("@Responsable", 0);
							datag.SetParameters("@Bodega", 0);
							datag.SetParameters("@Mpg", "");
							datag.SetParameters("@Delete", 0);
							datag.SetParameters("@UserID", parametros.User_add);
							datag.SetParameters("@Referencia", "");
							datag.SetParameters("@ClienteID", "");
							datag.SetParameters("@FacturaID", FacturaID);
							DataTable AuxCargo = datag.GetDataTable();
						}

						ServiceSQL dataf = new ServiceSQL("spS_facturacion", true);
						dataf.SetParameters("@fechaInicio", " 00:00:00");
						dataf.SetParameters("@fechaFinal", " 23:59:59");
						dataf.SetParameters("@ClienteID", parametros.Cliente);
						dataf.SetParameters("@Bodega", 1);
						dataf.SetParameters("@OP", 2);
						dataf.SetParameters("@Control", "");
						dataf.SetParameters("@FacturaID", int.Parse(FacturaID));
						DataTable Df = dataf.GetDataTable();
						string nomarch = "INVOICE_" + parametros.Folio.Replace("/", "-") + "_" + FacturaID + ".pdf";

						if (Df.Rows.Count > 0)
						{
							string document = PDF_FacturaModerno.GenerarFactura(nomarch,
								"1", Df, parametros.TipoUser.ToString());
							resp.Response = document;
							resp.Success = true;
						}
						else
						{
							resp.Response = nomarch;
							resp.Success = false;
						}
						;
						return JsonConvert.SerializeObject(resp, Formatting.None);

					}
				}


			}
			catch (Exception ex)
			{
				Resp.Rows.Add("0", ex.Message);
			}
			return UtileriasJJ.tablaserializada(Resp);
		}
		[WebMethod]
		public string ImprimeFactura(string FacturaID, string TipoUser)
		{
			try
			{
				ServiceSQL dataf = new ServiceSQL("spS_facturacion", true);
				dataf.SetParameters("@fechaInicio", " 00:00:00");
				dataf.SetParameters("@fechaFinal", " 23:59:59");
				dataf.SetParameters("@ClienteID", 0);
				dataf.SetParameters("@Bodega", 1);
				dataf.SetParameters("@OP", 2);
				dataf.SetParameters("@Control", "");
				dataf.SetParameters("@FacturaID", int.Parse(FacturaID));
				DataTable Df = dataf.GetDataTable();
				string nomarch = "INVOICE_" + FacturaID + ".pdf";

				if (Df.Rows.Count > 0)
				{
					string document = PDF_FacturaModerno.GenerarFactura(nomarch,
						"1", Df, TipoUser);
					resp.Response = document;
					resp.Success = true;
				}
				else
				{
					resp.Response = nomarch;
					resp.Success = false;
				}
						;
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

		[WebMethod]
		public string ModsFactura(string datos)
		{
			DataTable Resp = UtileriasJJ.TablaResponse();
			try
			{
				var parametros = JsonConvert.DeserializeObject<Factura>(datos);
				ServiceSQL data = new ServiceSQL("SP_UI_Factura", true);
				data.SetParameters("@Id", parametros.ID);
				data.SetParameters("@Folio", parametros.Folio);
				data.SetParameters("@Cliente", parametros.Cliente);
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
			}
			catch (Exception ex)
			{
				Resp.Rows.Add("0", ex.Message);
			}
			return UtileriasJJ.tablaserializada(Resp);
		}


	}
}