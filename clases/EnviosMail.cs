using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.IO;
using System.Web.Configuration;
using System.Net.Configuration;

namespace TrazabilidadJansa.clases { 
    public class EnviosMail
    {
        static string imagen = "<img height='120' width='190' src=\"cid:logomail\" />";
        public static execpcion SendMail(string mensaje, string subject, string cc, string to,
            bool adjuntosmultiplie, string adjuntos, bool AdjuntosBytes, List<Archivo> AdjuntosM,
            string template, string TituloHeader, string bcc, string EmailEnvioMask)
        {
            execpcion exito = new execpcion();
            try
            {
                string body = "";
                if (template != "")
                {
                    body = createEmailBody(mensaje, template, TituloHeader).Replace("\r\n", "");
                }
                else
                {
                    body = "<html></html>";
                }                
                AlternateView avHtml = AlternateView.CreateAlternateViewFromString
                (body, null, MediaTypeNames.Text.Html);
                string ruta = HttpContext.Current.Server.MapPath("~/assets/img/");
                LinkedResource logomail = new LinkedResource(Path.Combine(ruta, "logo_empresa.png"),
                    MediaTypeNames.Image.Jpeg);               
                logomail.ContentId = "logomail";
                avHtml.LinkedResources.Add(logomail);
                MailMessage Mail = new MailMessage();
                Mail.AlternateViews.Add(avHtml);
                Mail.From = GetFrom(EmailEnvioMask);
                Mail.To.Add(to);
                if (cc != "") { Mail.CC.Add(cc); }
                Mail.Subject = subject;
                if (bcc != "") { Mail.Bcc.Add(bcc); }
                Mail.Body = String.Format(body +
                 @"<img src=""cid:{0}"" />", logomail.ContentId);
                Mail.Body = body;
                Mail.IsBodyHtml = true;
                if (AdjuntosBytes) {
                    if (AdjuntosM.Count > 0)
                    {
                        foreach (Archivo Archivo in AdjuntosM)
                        {
                            byte[] bytes = Convert.FromBase64String(Archivo.Base64);                           
                            Mail.Attachments.Add(new Attachment(new MemoryStream(bytes),Archivo.FileName,Archivo.ContenType));
                        }
                    }
                }
                else
                {
                    if (adjuntos != "")
                    {
                        if (adjuntosmultiplie)
                        {
                            DirectoryInfo dir = new DirectoryInfo(adjuntos);
                            foreach (var f in dir.GetFiles())
                            {
                                Mail.Attachments.Add(new Attachment(f.FullName));
                            }
                        }
                        else
                        {
                            Mail.Attachments.Add(new Attachment(adjuntos));
                        }
                    }
                }               
                SmtpClient Cliente = CrearClienteSMTP();
                Cliente.Send(Mail);
                Mail.Dispose();
                Mail = null;
                exito.Result = true;
                exito.Desc = "Se ha enviado la notificacion exitosamente";
            }
            catch (Exception es)
            {
                exito.Result = false;
                exito.Desc = es.Message;
            }
            return exito;
        }
        private static string createEmailBody(string message, string template, string Titulo)
        {

            string body = string.Empty;
            string ruta = HttpContext.Current.Server.MapPath("~/HtmlNotificaciones/");
            using (StreamReader reader = new StreamReader(Path.Combine(ruta, template)))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{imagenmail}", imagen);
            body = body.Replace("{saludo}", GenerarSaludoDespedida(true));
            body = body.Replace("{message}", message);
            body = body.Replace("{title}", Titulo);
            body = body.Replace("{despedida}", GenerarSaludoDespedida(false));
            body = body.Replace("{Url}", "");
            return body;

        }

        private static SmtpClient CrearClienteSMTP()
        {
            System.Configuration.Configuration Configuracion;
            Configuracion = WebConfigurationManager.OpenWebConfiguration(HttpContext.Current.Request.ApplicationPath);
            MailSettingsSectionGroup ConfiguracionMail;
            ConfiguracionMail = (MailSettingsSectionGroup)Configuracion.GetSectionGroup("system.net/mailSettings");

            string SMTP = ConfiguracionMail.Smtp.Network.Host;
            int PUERTO = ConfiguracionMail.Smtp.Network.Port;   
            
            SmtpClient Cliente = new SmtpClient(SMTP, PUERTO);            
            Cliente.EnableSsl = ConfiguracionMail.Smtp.Network.EnableSsl;
            Cliente.DeliveryMethod = SmtpDeliveryMethod.Network;
            Cliente.UseDefaultCredentials = true;
            Cliente.Credentials = new NetworkCredential(ConfiguracionMail.Smtp.Network.UserName, ConfiguracionMail.Smtp.Network.Password);
            return Cliente;
        }       
        private static MailAddress GetFrom(string MASK)
        {
            System.Configuration.Configuration Configuracion;
            Configuracion = WebConfigurationManager.OpenWebConfiguration(HttpContext.Current.Request.ApplicationPath);
            MailSettingsSectionGroup ConfiguracionMail;
            ConfiguracionMail = (MailSettingsSectionGroup)Configuracion.GetSectionGroup("system.net/mailSettings");
            return new MailAddress(ConfiguracionMail.Smtp.Network.UserName, MASK);
        }
        private static string GenerarSaludoDespedida(bool saludo)
        {
            string str = "";
            DateTime nw = DateTime.Now;
            string hora = nw.ToString("HH");
            if (int.Parse(hora) > 0 && int.Parse(hora) < 12)
            {
                if (saludo) { str = "<p  style='font-family: Verdana;font-size: 12pt; color:#267AB2;'>Buenos Dias, </p>"; }
                else { str = "<p  style='font-family: Verdana;font-size: 10pt; color:#267AB2;'>Que tenga excelente dia! </p>"; }
            }
            else if (int.Parse(hora) >= 12 && int.Parse(hora) < 20)
            {
                if (saludo) { str = "<p  style='font-family: Verdana;font-size: 12pt; color:#267AB2;'>Buenas Tardes, </p>"; }
                else { str = "<p  style='font-family: Verdana;font-size: 10pt; color:#267AB2;'>Que tenga excelente tarde! </p>"; }
            }
            else
            {
                if (saludo) { str = "<p  style='font-family: Verdana;font-size: 12pt; color:#267AB2;'>Buenas Noches, </p> "; }
                else { str = "<p  style='font-family: Verdana;font-size: 10pt; color:#267AB2;'>Que tenga excelente noche! </p> "; }
            }
            return str;
        }      
    }
}