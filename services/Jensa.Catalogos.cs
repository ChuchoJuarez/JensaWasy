using System;
using System.Web.Services;
using TrazabilidadJansa.clases;
using Newtonsoft.Json;
using System.Data;
using System.Collections.Generic;
using System.Configuration;


namespace TrazabilidadJansa.services
{
	//VERIFICAR QUE EL METODO SEA EL CORRECTO AL FINAL QUE DEVUELVA
	//EL RESP DATATABLE Y NO EL STANDAR RESPONSE, TAMBIEN REVISAR EL SP QUE ESTE EN INGLES LA RESPUESTA
	//REVISAR EL METODO AbmTransfer Y DEJAR COMO EJEMPLO 
	public partial class Jensa
	{
		[WebMethod]
		public string AbmTransfer(string datos)
		{
			//StandardResponse resp = new StandardResponse();
			DataTable Resp = UtileriasJJ.TablaResponse();
			try
			{
				var parametros = JsonConvert.DeserializeObject<Transfer>(datos);
				ServiceSQL data = new ServiceSQL("sp_Transfer", true);
				string Accion = ValidaAccion(parametros.traClave, parametros.Del, parametros.Select);				
				data.SetParameters("@Accion", Accion);
				data.SetParameters("@traClave", parametros.traClave);
				data.SetParameters("@tranombre", parametros.tranombre);
				data.SetParameters("@tradireccion", parametros.tradireccion);
				data.SetParameters("@traciudad", parametros.traciudad);
				data.SetParameters("@traEstado", parametros.traEstado);
				data.SetParameters("@traCP", parametros.traCP);
				data.SetParameters("@tratelefono", parametros.tratelefono);
				data.SetParameters("@trafax", parametros.trafax);
				data.SetParameters("@tracontacto", parametros.tracontacto);
				data.SetParameters("@traemail", parametros.traemail);
				data.SetParameters("@OBS", parametros.OBS);
				data.SetParameters("@RFC", parametros.RFC);
				data.SetParameters("@CURP", parametros.CURP);
				data.SetParameters("@CLAVE_PAIS", parametros.CLAVE_PAIS);
				data.SetParameters("@IDENTIFICADOR", parametros.IDENTIFICADOR);
				data.SetParameters("@ULTIMA_MOD", parametros.ULTIMA_MOD);
				data.SetParameters("@USUARIO_ID", parametros.USUARIO_ID);
				data.SetParameters("@CAAT", parametros.CAAT);
				data.SetParameters("@SCAC", parametros.SCAC);
				data.SetParameters("@FLEREMAUT", parametros.FLEREMAUT);
				data.SetParameters("@SCAC_CODE", parametros.SCAC_CODE);
				data.SetParameters("@TRANUM", parametros.TRANUM);
				data.SetParameters("@ACTIVO", parametros.ACTIVO);
				data.SetParameters("@CTPAT", parametros.CTPAT);
				data.SetParameters("@Date_ADD", parametros.Date_ADD);
				data.SetParameters("@User_ADD", parametros.User_ADD);
				data.SetParameters("@CTPATCODE", parametros.CTPATCODE);

				//resp  = data.GetExecuteNonQueryR();
				Resp = data.GetDataTable();
				/*
				resp.Success = true;
				resp.ErrorMessage = parametros.traClave == 0 ? "INSERT" : "UPDATE";
				*/
				if (parametros.EXPRESS == 1)
				{
                    NotificarNuevaEntradaExpress("Carrier");

                }
				return JsonConvert.SerializeObject(Resp, Formatting.None);
			}
			catch (Exception ex)
			{
				Resp.Rows.Add("0", ex.Message);
				return JsonConvert.SerializeObject(Resp, Formatting.None);
			}
		}
		public void NotificarNuevaEntradaExpress(string Catalogo)
		{

			string TO = ConfigurationManager.AppSettings["TO"].ToString();
			List<Archivo> Arcs = new List<Archivo>();
			string Htmlbody = "A new "+ Catalogo + " has been registered expressly, for more information please access the following  <a href='https://jensa-group.com/app/catalogs.aspx'>link</a>";
			EnviosMail.SendMail(Htmlbody
				, "*****New "+ Catalogo + "****", "",
				TO, false, "", true, Arcs, "Notificacion_Robot.html", "", "", "*****New " + Catalogo + "****");
		}
	}
}