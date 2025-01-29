using System;
using System.Web;
using System.Net.Mail;
using System.IO;
using System.Text;
using System.Web.Configuration;
using System.Net.Configuration;
using System.Collections;
using System.Text.RegularExpressions;
using System.ComponentModel;

namespace TrazabilidadJansa.clases
{
    public class GenMail
    {
        static String mailmsg = String.Empty;

        public String EnviarMail(ArrayList Destinatarios, ArrayList CC, ArrayList CCO, ArrayList Adjuntos, String Asunto, String Cuerpo)
        {
            //'Leyendo las configuraciones del mail en webconfig
            System.Configuration.Configuration Configuracion;
            Configuracion = WebConfigurationManager.OpenWebConfiguration(HttpContext.Current.Request.ApplicationPath);

            MailSettingsSectionGroup ConfiguracionMail;
            ConfiguracionMail = (MailSettingsSectionGroup)Configuracion.GetSectionGroup("system.net/mailSettings");

            var smtp = new SmtpClient
            {
                Host = ConfiguracionMail.Smtp.Network.Host,
                Port = ConfiguracionMail.Smtp.Network.Port,
                //EnableSsl = false,
                EnableSsl = ConfiguracionMail.Smtp.Network.EnableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = true,
                Credentials = new System.Net.NetworkCredential(ConfiguracionMail.Smtp.Network.UserName, ConfiguracionMail.Smtp.Network.Password)
            };
            
            var fromAddress = new MailAddress(ConfiguracionMail.Smtp.From, System.Configuration.ConfigurationManager.AppSettings["MailFrom"].ToString());
            
            var message = new MailMessage()
            {
                From = fromAddress,
                DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure,
                Priority = MailPriority.High,
                SubjectEncoding = Encoding.Default,
                Subject = Asunto,
                IsBodyHtml = true,
                BodyEncoding = Encoding.Default,
                Body = Cuerpo
            };

            foreach (String Para in Destinatarios)
            {
                if (emailIsValid(Para) == true)
                {
                    message.To.Add(Para);
                }
            }

            foreach (String CopiaCarbon in CC)
            {
                if (emailIsValid(CopiaCarbon) == true)
                {
                    message.CC.Add(CopiaCarbon);
                }
            }
            foreach (String CopiaCarbonOculta in CCO)
            {
                if (emailIsValid(CopiaCarbonOculta) == true)
                {
                    message.Bcc.Add(CopiaCarbonOculta);
                }
            }

            smtp.SendCompleted += (s, e) => {
                SendCompletedCallback(s, e);
                smtp.Dispose();
                message.Dispose();
            };
            string userState = "Sent";
            //message.Attachments.Add(new Attachment(Dir));
            try
            {
                smtp.SendAsync(message, userState);
            }
            catch (Exception ex)
            {
                mailmsg = "Error: No se pudo conectar con servidor de correo. No se envio correo: " + ex.Message.ToString();
            }
            return mailmsg;
        }

        public bool emailIsValid(string email)
        {
            //string expresion;
            //expresion = "\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*";
            string pattern = @" ^ (([^<;>; ()[\]\\.,;:\s@\""](\.[^<;>;()[\]\\.,;:\s@\""]+)*)| (\"".+\""))@((\[[0 - 9]{ 1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)[a-zA-Z]{2,}))$";           
            if (Regex.IsMatch(email, pattern))
            {
                if (Regex.Replace(email, pattern, string.Empty).Length == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        private static void SendCompletedCallback(object sender, AsyncCompletedEventArgs e)
        {
            // Get the unique identifier for this asynchronous operation.
            String token = (string)e.UserState;

            if (e.Cancelled)
            {
                mailmsg = "Mensaje cancelado:" + token;
            }
            if (e.Error != null)
            {
                mailmsg = "Error: " + e.Error.ToString();
            }
            else
            {
                mailmsg = "Mensaje enviado.";
            }
        }

    }
}