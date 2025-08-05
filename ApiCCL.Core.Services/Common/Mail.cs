using Modelo= CCL.Core.BusinessEntities ;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net.Mail;
using System.Net.Mime;
using System.Reflection;
using System.Linq;

namespace ApiCCL.Core.Services.Common { 
    public class EmailAttachment
    {
        public FileStream File { get; set; }
        public string FileName{get;set;}
    }
    public class Mail
    {
        #region Private Members

        private String _Host = string.Empty;
        private String _User = string.Empty;
        private String _Password = string.Empty;
        private String _Domain = string.Empty;
        private String _From = string.Empty;
        private String _File = string.Empty;
        /// <summary>
        /// Con Copia Oculta Administrador
        /// </summary>
        private String _Bcc = string.Empty;

        private System.Net.Mail.MailMessage _Correo;
        private System.Net.Mail.SmtpClient _Smtp;
        private System.Net.NetworkCredential _Credetials;

        public  List<Modelo.ParametroMail> Parametros { get; set; }

        #endregion

        #region Properties

        public String Host { get { return _Host; } set { _Host = value; } }
        public String User { get { return _User; } set { _User = value; } }
        public String Password { get { return _Password; } set { _Password = value; } }
        public String Domain { get { return _Domain; } set { _Domain = value; } }
        public String From { get { return _From; } set { _From = value; } }
        public String File { get { return _File; } set { _File = value; } }
        public System.Net.Mail.MailMessage EmailMessage { get { return _Correo; } set { _Correo = value; } }
        public System.Net.Mail.SmtpClient Smtp { get { return _Smtp; } set { _Smtp = value; } }
        public System.Net.NetworkCredential Credetials { get { return _Credetials; } set { _Credetials = value; } }
        public String Bcc { get { return _Bcc; } set { _Bcc = value; } }
        public int Port { get; set; }

        public bool EnableSSL { get; set; }
        public bool UseDefaultCred { get; set; }

        #endregion

        #region Constructor and Initializers
        /// <summary>
        /// 
        /// </summary>
        public Mail(List<Modelo.ParametroMail > _params)
        {
            Parametros = _params;
            Initialize();
            
        }
        private void setSMTPSettings(bool enableSSL, bool useDefaultCred)
        {
            if (!String.IsNullOrWhiteSpace(Host))
                Smtp = new System.Net.Mail.SmtpClient()
                {
                    Host = Host,
                    Port = Port,
                    UseDefaultCredentials = useDefaultCred,
                    EnableSsl = enableSSL,
                    DeliveryMethod = SmtpDeliveryMethod.Network
                };


            if (!useDefaultCred && !String.IsNullOrWhiteSpace(User) && !String.IsNullOrWhiteSpace(Password))
            {
                if (String.IsNullOrWhiteSpace(Domain))
                {
                    Credetials = new System.Net.NetworkCredential(User, Password);
                }
                else
                {
                    Credetials = new System.Net.NetworkCredential()
                    {
                        UserName = User,
                        Password = Password,
                        Domain = Domain
                    };
                }


                Smtp.Credentials = Credetials;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetParamValue(string key, int valor)
        {
            string output = string.Empty;
            if (Parametros != null && Parametros.Count > 0)
            {
                var P = Parametros.FirstOrDefault(p => p.CLAVE == key);
                if (P != null)
                {
                   
                    output = Convert.ToString(P.GetType().GetProperty("VALOR" + valor.ToString()).GetValue(P));
                }
            }

            return output;
        }
        /// <summary>
        /// 
        /// </summary>
        public void Initialize()
        {
            string _smtpsettings = GetParamValue("SMTPSETTINGS", 1);
            if (_smtpsettings != null)
            {
                var _mailsettings = Newtonsoft.Json.JsonConvert.DeserializeObject<Modelo.MailSettings>(_smtpsettings);
                if (_mailsettings != null)
                {
                    this.Host = _mailsettings.Host;
                    this.User = _mailsettings.User;
                    this.Password = _mailsettings.Password;
                    this.Port = _mailsettings.Port;
                    this.From = _mailsettings.From;
                    this.EnableSSL = _mailsettings.EnableSSL;
                    this.UseDefaultCred = false;
                    this.Domain = _mailsettings.Domain;

                    setSMTPSettings(this.EnableSSL, this.UseDefaultCred);
                }
            }
        }
       
        #endregion

        #region Send mail with attachments FileStream
        /// <summary>
        /// 
        /// </summary>
        /// <param name="From">Correo DE</param>
        /// <param name="To">Correo PAra</param>
        /// <param name="Cc">Con Copia</param>
        /// <param name="Subject">Asunto</param>
        /// <param name="Message">Si bHtml es verdadero, debe venir en formato Html</param>
        /// <param name="file">Archivo</param>
        /// <param name="bHtml">Bandera para deterinar si contenido es HTML</param>
        /// <param name="FileName">Nombre de archivo a Adjuntar</param>
        /// <returns>Verdadero si se envió correctamente, Falso si hubo error.</returns>
        public Boolean SendMail(String From, String To, String Cc, String Subject, String Message, Boolean bHtml, List<EmailAttachment> files)
        {
            System.Net.Mail.Attachment attachment;


            EmailMessage = new System.Net.Mail.MailMessage();

            EmailMessage.From = new System.Net.Mail.MailAddress(From.Trim());


            if (To != String.Empty)
            {
                String[] Adress = To.Split(';');
                foreach (String dir in Adress)
                {
                    if (dir.Trim().Length > 0)
                        EmailMessage.To.Add(dir.Trim());
                }
            }

            if (Cc != String.Empty)
            {
                String[] Adress = Cc.Split(';');
                foreach (String dir in Adress)
                {
                    if (dir.Trim().Length > 0)
                        EmailMessage.CC.Add(dir.Trim());
                }
            }


            //Subject
            EmailMessage.Subject = Subject.Trim();

            //Attachment

            if (files != null)
            {
                foreach (var file in files)
                {
                    if (file.FileName.ToLower().Contains("pdf"))
                    {
                        attachment = new System.Net.Mail.Attachment(file.File, file.FileName, MediaTypeNames.Application.Pdf);
                        EmailMessage.Attachments.Add(attachment);
                    }
                    else
                    {
                        attachment = new System.Net.Mail.Attachment(file.File, file.FileName, MediaTypeNames.Text.Plain);
                        EmailMessage.Attachments.Add(attachment);
                    }
                }
            }

            //Body
            EmailMessage.IsBodyHtml = bHtml;

            if (bHtml)
            {
                string body = "";
                body = Message;


                AlternateView htmlView = AlternateView.CreateAlternateViewFromString(body, null, "text/html");
                LinkedResource header = new LinkedResource("header.jpg", MediaTypeNames.Image.Jpeg);
                header.ContentId = "logo";

                htmlView.LinkedResources.Add(header);
                EmailMessage.AlternateViews.Add(htmlView);
            }
            else
            {
                EmailMessage.Body = Message.Trim();
            }

            EmailMessage.Priority = System.Net.Mail.MailPriority.High;

            //Send
            //Send
            if (Smtp == null)
            {
                Initialize();
            }


            Smtp.Send(EmailMessage);


            attachment = null;
            return true;



        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="From">Correo DE</param>
        /// <param name="To">Correo PAra</param>
        /// <param name="Cc">Con Copia</param>
        /// <param name="Subject">Asunto</param>
        /// <param name="Message">Si bHtml es verdadero, debe venir en formato Html</param>
        /// <param name="file">Archivo</param>
        /// <param name="bHtml">Bandera para deterinar si contenido es HTML</param>
        /// <param name="FileName">Nombre de archivo a Adjuntar</param>
        /// <returns>Verdadero si se envió correctamente, Falso si hubo error.</returns>
        public Boolean SendMail(String From, String To, String Cc, String Subject, String Message, FileStream file, Boolean bHtml, string FileName)
        {
            System.Net.Mail.Attachment attachment;


            EmailMessage = new System.Net.Mail.MailMessage();

            EmailMessage.From = new System.Net.Mail.MailAddress(From.Trim());


            if (To != String.Empty)
            {
                String[] Adress = To.Split(';');
                foreach (String dir in Adress)
                {
                    if (dir.Trim().Length > 0)
                        EmailMessage.To.Add(dir.Trim());
                }
            }

            if (Cc != String.Empty)
            {
                String[] Adress = Cc.Split(';');
                foreach (String dir in Adress)
                {
                    if (dir.Trim().Length > 0)
                        EmailMessage.CC.Add(dir.Trim());
                }
            }


            //Subject
            EmailMessage.Subject = Subject.Trim();

            //Attachment

            if (file != null)
            {
                attachment = new System.Net.Mail.Attachment(file, FileName, MediaTypeNames.Text.Plain);
                EmailMessage.Attachments.Add(attachment);
            }

            //Body
            EmailMessage.IsBodyHtml = bHtml;

            if (bHtml)
            {
                string body = "";
                body = Message;


                AlternateView htmlView = AlternateView.CreateAlternateViewFromString(body, null, "text/html");
                LinkedResource header = new LinkedResource("header.jpg", MediaTypeNames.Image.Jpeg);
                

                header.ContentId = "logo";

                htmlView.LinkedResources.Add(header);
                EmailMessage.AlternateViews.Add(htmlView);
            }
            else
            {
                EmailMessage.Body = Message.Trim();
            }

            EmailMessage.Priority = System.Net.Mail.MailPriority.High;

            //Send
            //Send
            if (Smtp == null)
            {
                Initialize();
            }
            
                
            Smtp.Send(EmailMessage);
            
            
            attachment = null;
            return true;


        }
        #endregion

        #region Send mail with attachments MemoryStream
        /// <summary>
        /// 
        /// </summary>
        /// <param name="From">Correo DE</param>
        /// <param name="To">Correo PAra</param>
        /// <param name="Cc">Con Copia</param>
        /// <param name="Subject">Asunto</param>
        /// <param name="Message">Si bHtml es verdadero, debe venir en formato Html</param>
        /// <param name="file">Archivo</param>
        /// <param name="bHtml">Bandera para deterinar si contenido es HTML</param>
        /// <param name="FileName">Nombre de archivo a Adjuntar</param>
        /// <returns>Verdadero si se envió correctamente, Falso si hubo error.</returns>
        public Boolean SendMail(String From, String To, String Cc, String Subject, String Message, MemoryStream file, Boolean bHtml, string FileName)
        {
            System.Net.Mail.Attachment attachment;

            try
            {
                EmailMessage = new System.Net.Mail.MailMessage();

                EmailMessage.From = new System.Net.Mail.MailAddress(From.Trim());


                if (To != String.Empty)
                {
                    String[] Adress = To.Split(';');
                    foreach (String dir in Adress)
                    {
                        if (dir.Trim().Length > 0)
                            EmailMessage.To.Add(dir.Trim());
                    }
                }

                if (Cc != String.Empty)
                {
                    String[] Adress = Cc.Split(';');
                    foreach (String dir in Adress)
                    {
                        if (dir.Trim().Length > 0)
                            EmailMessage.CC.Add(dir.Trim());
                    }
                }


                //Subject
                EmailMessage.Subject = Subject.Trim();

                //Attachment

                if (file != null)
                {
                    attachment = new System.Net.Mail.Attachment(file, FileName, MediaTypeNames.Text.Plain);
                    EmailMessage.Attachments.Add(attachment);
                }

                //Body
                EmailMessage.IsBodyHtml = bHtml;

                if (bHtml)
                {
                    string body = "";
                    body = Message;
                    //body = body.Replace("p_Mensaje", Message);
                    body = body.Replace("p_Proceso", "</br> PLA EXTERNO");
                    //mensaje = "<table border=\"3\" cellpadding=\"1\" cellspacing=\"1\"> <tr><td colspan=\"6\"  style=\"text-align:center;color:White; font-family:Arial, Helvetica, sans-serif;font-size:16px\">Estos folios estan pendientes:	</td></tr><tr><td style=\"text-align:center;color:White; font-family:Arial, Helvetica, sans-serif;font-size:14px\">FOLIO </td><td style=\"text-align:center;color:White; font-family:Arial, Helvetica, sans-serif;font-size:14px\">MATERIAL</td><td style=\"text-align:center;color:White; font-family:Arial, Helvetica, sans-serif;font-size:14px\">PROVEEDOR</td><td style=\"text-align:center;color:White; font-family:Arial, Helvetica, sans-serif;font-size:14px\">CANTIDADREQUERIDA </td><td style=\"text-align:center;color:White; font-family:Arial, Helvetica, sans-serif;font-size:14px\">CANTIDADRECIBIDA </td><td style=\"text-align:center;color:White; font-family:Arial, Helvetica, sans-serif;font-size:14px\">SALDO </td></tr>";

                    AlternateView htmlView = AlternateView.CreateAlternateViewFromString("<html>" + body + "</html>", null, "text/html");
                    EmailMessage.AlternateViews.Add(htmlView);
                }
                else
                {
                    EmailMessage.Body = Message.Trim();
                }

                EmailMessage.Priority = System.Net.Mail.MailPriority.High;

                //Send
                //Send
                if (Smtp == null)
                {
                    Initialize();
                }
                Smtp.Send(EmailMessage);
                attachment = null;
                return true;
            }
            catch (System.Net.Mail.SmtpException e)
            {
                //Correo.Body = "Ocurrio un error al ensamblar correo: " + e.Message + " : " + e.StackTrace;
                //Smtp.Send(Correo);
                throw e;
            }
            finally
            {

            }


        }
        #endregion

        #region Send Mail without attachments
        /// <summary>
        /// 
        /// </summary>
        /// <param name="From"></param>
        /// <param name="To"></param>
        /// <param name="Cc"></param>
        /// <param name="Subject"></param>
        /// <param name="Message"></param>
        /// <param name="bHtml"></param>
        /// <returns></returns>
        public Boolean SendMail(String From, String To, String Cc, String Subject, String Message, Boolean bHtml)
        {
            bool returnThis = false;

            try
            {
                EmailMessage = new System.Net.Mail.MailMessage();
                EmailMessage.From = new System.Net.Mail.MailAddress(From.Trim());

                if (!String.IsNullOrWhiteSpace(To))
                {
                    String[] Adress = To.Split(';');
                    foreach (String dir in Adress)
                    {
                        if (dir.Trim().Length > 0)
                            EmailMessage.To.Add(dir.Trim());
                    }


                    if (!String.IsNullOrWhiteSpace(Cc))
                    {
                        String[] Adress2 = Cc.Split(';');
                        foreach (String dir in Adress2)
                        {
                            if (dir.Trim().Length > 0)
                                EmailMessage.CC.Add(dir.Trim());
                        }
                    }

                    //Subject
                    EmailMessage.Subject = Subject.Trim();

                    //Body
                    EmailMessage.IsBodyHtml = bHtml;

                    if (bHtml)
                    {
                        string body = Message;
                        AlternateView htmlView = AlternateView.CreateAlternateViewFromString("<html>" + body + "</html>", null, "text/html");
                        LinkedResource header = new LinkedResource("header.jpg", MediaTypeNames.Image.Jpeg);


                        header.ContentId = "logo";

                        htmlView.LinkedResources.Add(header);
                        EmailMessage.AlternateViews.Add(htmlView);
                    }
                    else
                    {
                        EmailMessage.Body = Message.Trim();
                    }

                    EmailMessage.Priority = System.Net.Mail.MailPriority.High;

                    //Send
                    if (Smtp == null)
                    {
                        Initialize();
                    }
                    Smtp.Send(EmailMessage);
                    returnThis = true;
                }
            }
            catch (System.Net.Mail.SmtpException e)
            {
                returnThis = false;
               
            }


            return returnThis;
        }
        #endregion

    }
}
