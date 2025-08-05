using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;
using System.Net;

namespace CCL.BusinessLogic
{
    public class CorreoBL
    {

        public MailMessage mail;
        public SmtpClient envio = new SmtpClient();

        #region Propiedades
        public string Cuerpo { get; set; }
        public string CorreoDestino { get; set; }
        public string CorreoRemitente { get; set; }
        public string NombreRemitente { get; set; }
        public bool EsHTML { get; set; }
        public string Asunto { get; set; }
        public string PwdRemitente { get; set; }
        public string CorreoRemitente2 { get; set; }
        public string PwdRemitente2 { get; set; }

        public string CorreoRemitente3 { get; set; }
        public string PwdRemitente3 { get; set; }

        public string Prioridad { get; set; }
        public string CopiaOculta { get; set; }

        public string RutaAdjuntoPDF { get; set; }
        public string RutaAdjuntoLOG { get; set; }

        #endregion


        public string EnviarCorreo()
        {

            MailMessage mail = new MailMessage();
            SmtpClient smtp = new SmtpClient("smtp.gmail.com");

            //CorreoRemitente = "CentroConciliacionLaboralGto@gmail.com";////pwd:s1st3m4cclguanajuato
            //PwdRemitente = "vsjhshkwtqvbpqto";//contraseña de aplicación

            //Dirección General
            CorreoRemitente = CorreoRemitente != null && CorreoRemitente != string.Empty && CorreoRemitente != "" ? CorreoRemitente : "centrodeconciliacionlaboral@guanajuato.gob.mx"; //pwd:CCLGTO2022
            PwdRemitente = PwdRemitente != null && PwdRemitente != string.Empty && PwdRemitente != "" ? PwdRemitente :"ipuaqnkwzjgqeqdu";//contraseña de aplicación        

            if (CorreoDestino != string.Empty)
            {
                mail.Body = Cuerpo;           //'aquí asigno el mensaje que voy a enviar        
                mail.IsBodyHtml = EsHTML;     //  'decimos que el correo se enviará en formato html correo.Priority = EnvCorreo.Prioridad
                mail.To.Add(CorreoDestino);   // 'aquí asignamos a quien le enviaremos el correo  

                mail.Bcc.Clear();
                //mail.Bcc.Add(CorreoDestino);  //  'aquí asignamos a quien le enviaremos el corre como copía oculta
                mail.From = new global::System.Net.Mail.MailAddress(CorreoRemitente, "CENTRO DE CONCILIACION LABORAL DEL ESTADO DE GUANAJUATO");  // 'EnvCorreo.NombreRemitente

                mail.Subject = Asunto;        // 'asigno el asunto del correo  
                mail.SubjectEncoding = System.Text.Encoding.UTF8; // System.Text.Encoding.UTF8;
                                                                  //'correos con copia oculta como cadena string
                                                                  //'correo.Bcc.Add()

                if (RutaAdjuntoPDF != null)
                {
                    if (System.IO.File.Exists(RutaAdjuntoPDF))
                    {
                        Attachment dataPDF = new Attachment(RutaAdjuntoPDF);
                        mail.Attachments.Add(dataPDF);
                    }
                }

                if (RutaAdjuntoLOG != null)
                {
                    if (System.IO.File.Exists(RutaAdjuntoLOG))
                    {
                        Attachment dataLOG = new Attachment(RutaAdjuntoLOG);
                        mail.Attachments.Add(dataLOG);
                    }
                }

                mail.IsBodyHtml = true;

                #region "Correo Google" 


                envio.Credentials = new NetworkCredential(CorreoRemitente, PwdRemitente); // ' con esto nos autentificamos en gmail, 
                envio.Host = "smtp.gmail.com";
                envio.Port = 587;
                envio.EnableSsl = true;

                #endregion


                try
                {
                    envio.Send(mail);
                    return "1";
                }
                catch (System.Exception ex)
                {
                    try
                    {
                        if (CorreoRemitente2 != string.Empty && PwdRemitente2 != string.Empty)
                        {
                            envio.Credentials = new NetworkCredential(CorreoRemitente2, PwdRemitente2);
                            envio.Send(mail);
                        }
                        return "1";
                    }
                    catch (Exception ex1)
                    {
                        return ex.Message;
                    }


                }

            }
            else
            {
                return "Error al enviar correo, no existe correo destino";
            }

        }

        //public static string EnviarCorreo(string asunto, string correoDestino, string Contenido,
        //    string correoRemi, string pswRemi, string correoRemi2, string pswRemi2)
        //{
        //    try
        //    {
        //        BusinessLogic.CorreoBL mail = new BusinessLogic.CorreoBL();
        //        mail.Asunto = asunto;

        //        mail.CorreoDestino = correoDestino;

        //        mail.Cuerpo = Contenido;
        //        mail.CorreoRemitente = correoRemi;
        //        mail.PwdRemitente = pswRemi;

        //        mail.CorreoRemitente2 = correoRemi2;
        //        mail.PwdRemitente2 = pswRemi2;

        //        mail.EsHTML = true;

        //        mail.EnviarCorreo();

        //        return "1";
        //    }
        //    catch (Exception ex)
        //    {
        //        return ex.Message;
        //    }

        //}


    }
}