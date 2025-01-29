using System;
using System.IO;
using System.Web;
using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Utils;
using MailKit.Security;
using System.Collections;
using System.Net.Configuration;
using System.Web.Configuration;
using System.Text.RegularExpressions;

namespace TrazabilidadJansa.clases
{
    public class GenMailMK
    {
        string body;
        string firma;
        string firma2;
        string titulo;
        string recipient;
        string control;
        string cliente;

        public GenMailMK(string scontrol, string sclienteid)
        {
            firma = "";
            firma2 = "";
        }

        public void EnviarMail(ArrayList recipient, ArrayList CC, ArrayList CCO, ArrayList Adjuntos, String titulo, String body, String pathRep, String pathLogo, String firma)
        {
            try
            {
                System.Configuration.Configuration Configuracion;
                Configuracion = WebConfigurationManager.OpenWebConfiguration(HttpContext.Current.Request.ApplicationPath);

                MailSettingsSectionGroup ConfiguracionMail;
                ConfiguracionMail = (MailSettingsSectionGroup)Configuracion.GetSectionGroup("system.net/mailSettings");

                BodyBuilder builder = new BodyBuilder();
                MimeMessage mail;
                mail = new MimeMessage();
                mail.From.Add(new MailboxAddress(System.Configuration.ConfigurationManager.AppSettings["MailFrom"].ToString(), ConfiguracionMail.Smtp.From));
                mail.From.Add(new MailboxAddress(System.Configuration.ConfigurationManager.AppSettings["MailFrom"].ToString(), ConfiguracionMail.Smtp.From));

                mail.Subject = titulo;
                builder.HtmlBody = body;
                if (File.Exists(pathRep))
                {
                    builder.Attachments.Add(pathRep);
                }
                if (pathLogo != "")
                {
                    var image = builder.LinkedResources.Add(pathLogo);
                    image.ContentId = MimeUtils.GenerateMessageId();

                    builder.HtmlBody += string.Format(@"<p></p><img width='220' height='100' src=""cid:{0}"">", image.ContentId);
                    builder.HtmlBody += firma;                    
                }
                mail.Body = builder.ToMessageBody();
                //Recipients
                foreach (String address in recipient)
                {
                    if (emailIsValid(address) == true)
                    {
                        mail.To.Add(new MailboxAddress("", address.TrimStart().TrimEnd()));
                    }
                }
                //CC
                foreach (String address in CC)
                {
                    if (emailIsValid(address) == true)
                    {
                        mail.Cc.Add(new MailboxAddress("", address.TrimStart().TrimEnd()));
                    }
                }
                //BCC
                foreach (String address in CCO)
                {
                    if (emailIsValid(address) == true)
                    {
                        mail.Bcc.Add(new MailboxAddress("", address.TrimStart().TrimEnd()));
                    }
                }

                 using (var cclient = new SmtpClient())
                 {
                     //writeLog("..1..");
                     cclient.CheckCertificateRevocation = false;
                    cclient.ServerCertificateValidationCallback = (s, c, h, e) => true;
                    cclient.Connect(ConfiguracionMail.Smtp.Network.Host, ConfiguracionMail.Smtp.Network.Port, SecureSocketOptions.Auto);
                     //writeLog("..2..");
                     cclient.AuthenticationMechanisms.Remove("XOAUTH2");  // Do not use OAUTH2
                                                                          //writeLog("..3.."); 
                     cclient.Authenticate(ConfiguracionMail.Smtp.Network.UserName, ConfiguracionMail.Smtp.Network.Password);
                     // writeLog("..4..");
                     cclient.Send(mail);
                     // writeLog("..5..");
                     cclient.Disconnect(true);
                     // writeLog("..6..");
                 }
               
            }
            catch (Exception ex)
            {
                //writeLog(ex.Message.ToString());
                throw;
            }
        }

        public bool emailIsValid(string email)
        {
            //string expresion;
            string pattern = @" ^ (([^<;>; ()[\]\\.,;:\s@\""](\.[^<;>;()[\]\\.,;:\s@\""]+)*)| (\"".+\""))@((\[[0 - 9]{ 1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)[a-zA-Z]{2,}))$";
            string pattern2 = @"^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$";
            if (Regex.IsMatch(email, pattern2))
            {
                if (Regex.Replace(email, pattern2, string.Empty).Length == 0)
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

       
    }

}