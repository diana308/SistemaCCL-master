using System;
using System.Collections.Generic;
//using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;
using System.Drawing;
using System.Threading.Tasks;
using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;
using System.Globalization;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public static class UtileriasBL
    {
        public static string UUID = "7752B025-AE66-42B3-B5CD-FEE679615AA2";
        public static DateTime GetDateValue(string Value)
        {
            var result = new DateTime();
            var min = new DateTime();
            min = new DateTime(1900, 1, 1);
            if (!(DateTime.TryParse(Value, out result)) || (DateTime.Parse(Value) < min))
            {
                result = DateTime.MinValue; //new DateTime(1900, 1, 1);
            }
            return result;
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                // Normalize the domain
                email = Regex.Replace(email, @"(@)(.+)$", DomainMapper,
                                      RegexOptions.None, TimeSpan.FromMilliseconds(200));

                // Examines the domain part of the email and normalizes it.
                string DomainMapper(Match match)
                {
                    // Use IdnMapping class to convert Unicode domain names.
                    var idn = new IdnMapping();

                    // Pull out and process domain name (throws ArgumentException on invalid)
                    string domainName = idn.GetAscii(match.Groups[2].Value);

                    return match.Groups[1].Value + domainName;
                }
            }
            catch (RegexMatchTimeoutException e)
            {
                return false;
            }
            catch (ArgumentException e)
            {
                return false;
            }

            try
            {
                return Regex.IsMatch(email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        //150 SizeX
        public static string GenerarQRCode(string NumeroExpediente, string Sede, string RutaIMG, out byte[] imgUUID, int SizeX, int SizeY)
        {
            string qrCode = string.Empty;
            string rutaImg = string.Empty;
            QrEncoder qrencoder = new QrEncoder(ErrorCorrectionLevel.H);
            QrCode qrcode = new QrCode();
            imgUUID = null;
            // Ejemplo de cadena QRCode cfdi 33"  https://verificacfdi.facturaelectronica.sat.gob.mx/default.aspx?&id=A129F342-5027-4FB1-9921-718951BF84DF&re=GEG850101FQ2&rr=CEPR800425KU6&tt=1.00&fe=t3PAzg==

            //qrCode = "https://verificacfdi.facturaelectronica.sat.gob.mx/default.aspx&?id=" + uuid + "&re=" + rfcEmi + "&rr=" + rfcRec + "&tt=" + tt + "&fe=";
            qrCode = NumeroExpediente;

            try
            {
                qrencoder.TryEncode(qrCode, out qrcode);  //System.Web.HttpUtility.UrlEncode(qrCode)
                GraphicsRenderer renderer = new GraphicsRenderer(new FixedCodeSize(150, QuietZoneModules.Zero), Brushes.Black, Brushes.White);

                MemoryStream ms = new MemoryStream();
                renderer.WriteToStream(qrcode.Matrix, System.Drawing.Imaging.ImageFormat.Png, ms);

                var ImageTemporal = new Bitmap(ms);
                var Image = new Bitmap(ImageTemporal, new Size(new System.Drawing.Point(SizeX, SizeY)));

                imgUUID = ImageToByte2(Image);
                rutaImg = RutaIMG + "img" + NumeroExpediente.Replace('/', '_') + ".jpg";
                System.Drawing.Image.FromStream(ms).Save(rutaImg);  //System.Configuration.ConfigurationManager.AppSettings["RutaLogos"]
            }
            catch (Exception ex)
            {

            }

            return rutaImg;
        }


        public static string ObtieneDomicilioSede(Sede S)
        {
            string domicilio = string.Empty;

            if (S.Domicilio != null)
            {
                domicilio = (S.Domicilio.Calle != null ? S.Domicilio.Calle + " " : "") +
                                  (S.Domicilio.NumeroExterior != null ? S.Domicilio.NumeroExterior + " " : "") +
                                  (S.Domicilio.NumeroInterior != null ? "No. Int. " + S.Domicilio.NumeroInterior : "") +
                                  (S.Domicilio.Colonia != null ? S.Domicilio.Colonia + " " : "") +
                                  (S.Domicilio.CP != null ? S.Domicilio.CP + " " : "") +
                                  (S.Domicilio.Municipio != null && S.Domicilio.Municipio.Nombre != null ? S.Domicilio.Municipio.Nombre : "");
            }

            return domicilio;

        }

        public static string GenerarQRCodeCaratula(string NumeroExpediente, string SolicitudID, string Sede, string RutaIMG, out byte[] imgUUID, int SizeX, int SizeY)
        {
            string qrCode = string.Empty;
            string rutaImg = string.Empty;
            QrEncoder qrencoder = new QrEncoder(ErrorCorrectionLevel.H);
            QrCode qrcode = new QrCode();
            imgUUID = null;


            qrCode = NumeroExpediente;  //.Replace('/', '_');

            try
            {
                qrencoder.TryEncode(qrCode, out qrcode);  //System.Web.HttpUtility.UrlEncode(qrCode)
                GraphicsRenderer renderer = new GraphicsRenderer(new FixedCodeSize(150, QuietZoneModules.Zero), Brushes.Black, Brushes.White);

                MemoryStream ms = new MemoryStream();
                renderer.WriteToStream(qrcode.Matrix, System.Drawing.Imaging.ImageFormat.Png, ms);

                var ImageTemporal = new Bitmap(ms);
                var Image = new Bitmap(ImageTemporal, new Size(new System.Drawing.Point(SizeX, SizeY)));

                imgUUID = ImageToByte2(Image);
                rutaImg = RutaIMG + "img" + NumeroExpediente.Replace('/', '_') + ".jpg";
                System.Drawing.Image.FromStream(ms).Save(rutaImg);  //System.Configuration.ConfigurationManager.AppSettings["RutaLogos"]
            }
            catch (Exception ex)
            {

            }

            return rutaImg;
        }


        public static string GenerarQRCodeConciliacion(string NumeroExpediente, string SolicitudID, string Sede, string RutaIMG, out byte[] imgUUID, int SizeX, int SizeY)
        {
            string qrCode = string.Empty;
            string rutaImg = string.Empty;
            QrEncoder qrencoder = new QrEncoder(ErrorCorrectionLevel.H);
            QrCode qrcode = new QrCode();
            imgUUID = null;
            // Ejemplo de cadena QRCode "  http://10.254.119.135:90/verificaconciliacion/" + SolicitudID + "/" + NumeroExpediente

            qrCode = "https://ccl.guanajuato.gob.mx/verificaconciliacion/" + SolicitudID + "/" + NumeroExpediente.Replace('/', '_');

            try
            {
                qrencoder.TryEncode(qrCode, out qrcode);  //System.Web.HttpUtility.UrlEncode(qrCode)
                GraphicsRenderer renderer = new GraphicsRenderer(new FixedCodeSize(150, QuietZoneModules.Zero), Brushes.Black, Brushes.White);

                MemoryStream ms = new MemoryStream();
                renderer.WriteToStream(qrcode.Matrix, System.Drawing.Imaging.ImageFormat.Png, ms);

                var ImageTemporal = new Bitmap(ms);
                var Image = new Bitmap(ImageTemporal, new Size(new System.Drawing.Point(SizeX, SizeY)));

                imgUUID = ImageToByte2(Image);
                rutaImg = RutaIMG + "img" + NumeroExpediente.Replace('/', '_') + ".jpg";
                System.Drawing.Image.FromStream(ms).Save(rutaImg);  //System.Configuration.ConfigurationManager.AppSettings["RutaLogos"]
            }
            catch (Exception ex)
            {

            }

            return rutaImg;
        }


        public static string GenerarQRCodeEnLinea(string NumeroExpediente, string SolicitudID, string Sede, string RutaIMG, out byte[] imgUUID, int SizeX, int SizeY)
        {
            string qrCode = string.Empty;
            string rutaImg = string.Empty;
            QrEncoder qrencoder = new QrEncoder(ErrorCorrectionLevel.H);
            QrCode qrcode = new QrCode();
            imgUUID = null;
            // Ejemplo de cadena QRCode "  http://10.254.119.135:90/verificaconciliacion/" + SolicitudID + "/" + NumeroExpediente

            qrCode = SolicitudID;

            try
            {
                qrencoder.TryEncode(qrCode, out qrcode);  //System.Web.HttpUtility.UrlEncode(qrCode)
                GraphicsRenderer renderer = new GraphicsRenderer(new FixedCodeSize(150, QuietZoneModules.Zero), Brushes.Black, Brushes.White);

                MemoryStream ms = new MemoryStream();
                renderer.WriteToStream(qrcode.Matrix, System.Drawing.Imaging.ImageFormat.Png, ms);

                var ImageTemporal = new Bitmap(ms);
                var Image = new Bitmap(ImageTemporal, new Size(new System.Drawing.Point(SizeX, SizeY)));

                imgUUID = ImageToByte2(Image);
                rutaImg = RutaIMG + "img" + NumeroExpediente.Replace('/', '_') + ".jpg";
                System.Drawing.Image.FromStream(ms).Save(rutaImg);  //System.Configuration.ConfigurationManager.AppSettings["RutaLogos"]
            }
            catch (Exception ex)
            {

            }

            return rutaImg;
        }

        public static string GenerarQRSolicitudID(string NumeroExpediente, string SolicitudID, string Sede, string RutaIMG, out byte[] imgUUID, int SizeX, int SizeY)
        {
            string qrCode = string.Empty;
            string rutaImg = string.Empty;
            QrEncoder qrencoder = new QrEncoder(ErrorCorrectionLevel.H);
            QrCode qrcode = new QrCode();
            imgUUID = null;
            // Ejemplo de cadena QRCode "  http://10.254.119.135:90/verificaconciliacion/" + SolicitudID + "/" + NumeroExpediente

            qrCode = SolicitudID;

            try
            {
                qrencoder.TryEncode(qrCode, out qrcode);  //System.Web.HttpUtility.UrlEncode(qrCode)
                GraphicsRenderer renderer = new GraphicsRenderer(new FixedCodeSize(150, QuietZoneModules.Zero), Brushes.Black, Brushes.White);

                MemoryStream ms = new MemoryStream();
                renderer.WriteToStream(qrcode.Matrix, System.Drawing.Imaging.ImageFormat.Png, ms);

                var ImageTemporal = new Bitmap(ms);
                var Image = new Bitmap(ImageTemporal, new Size(new System.Drawing.Point(SizeX, SizeY)));

                imgUUID = ImageToByte2(Image);
                rutaImg = RutaIMG + "img" + NumeroExpediente.Replace('/', '_') + ".jpg";
                System.Drawing.Image.FromStream(ms).Save(rutaImg);  //System.Configuration.ConfigurationManager.AppSettings["RutaLogos"]
            }
            catch (Exception ex)
            {

            }

            return rutaImg;
        }

        public static byte[] ImageToByte2(Image img)
        {
            using (var stream = new MemoryStream())
            {
                img.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                return stream.ToArray();
            }
        }
        public static string ObtieneNumeroOrdinal(int numero)
        {
            try
            {
                switch (numero)
                {
                    case 1: return "Primer";
                    case 2: return "Segundo";
                    case 3: return "Tercero";
                    case 4: return "Cuarto";
                    case 5: return "Quinto";
                    case 6: return "Sexto";
                    case 7: return "Séptimo";
                    case 8: return "Octavo";
                    case 9: return "Noveno";
                    case 10: return "Décimo";
                    case 11: return "Décimo primero";
                    case 12: return "Décimo segundo";
                    case 13: return "Décimo tercero";
                    case 14: return "Décimo cuarto";
                    case 15: return "Décimo quinto";
                    case 16: return "Décimo sexto";
                    case 17: return "Décimo séptimo";
                    case 18: return "Décimo octavo";
                    case 19: return "Décimo noveno";
                    case 20: return "Vigésimo";
                    case 21: return "Vigésimo primero";
                    case 22: return "Vigésimo segundo";
                    case 23: return "Vigésimo tercero";
                    case 24: return "Vigésimo cuarto";
                    case 25: return "Vigésimo quinto";
                    case 26: return "Vigésimo sexto";
                    case 27: return "Vigésimo séptimo";
                    case 28: return "Vigésimo octavo";
                    case 29: return "Vigésimo noveno";
                    case 30: return "Trigésimo";
                    case 31: return "Trigésimo primero";
                    case 32: return "Trigésimo segundo";
                    case 33: return "Trigésimo tercero";
                    case 34: return "Trigésimo cuarto";
                    case 35: return "Trigésimo quinto";
                    case 36: return "Trigésimo sexto";
                    case 37: return "Trigésimo séptimo";
                    case 38: return "Trigésimo octavo";
                    case 39: return "Trigésimo noveno";
                    case 40: return "Cuadragésimo";
                    case 41: return "Cuadragésimo primero";
                    case 42: return "Cuadragésimo segundo";
                    case 43: return "Cuadragésimo tercero";
                    case 44: return "Cuadragésimo cuarto";
                    case 45: return "Cuadragésimo quinto";
                    case 46: return "Cuadragésimo sexto";
                    case 47: return "Cuadragésimo séptimo";
                    case 48: return "Cuadragésimo octavo";
                    case 49: return "Cuadragésimo noveno";
                    case 50: return "Quincuagésimo";
                }

                return " - ";
            }
            catch
            {
                return " na ";
            }
        }
        public static string ObtieneAnioATexto(int Anio)
        {
            try
            {
                switch (Anio)
                {
                    case 1970: return "Mil novecientos setenta";
                    case 1971: return "Mil novecientos setenta y uno";
                    case 1972: return "Mil novecientos setenta y dos";
                    case 1973: return "Mil novecientos setenta y tres";
                    case 1974: return "Mil novecientos setenta y cuatro";
                    case 1975: return "Mil novecientos setenta y cinco";
                    case 1976: return "Mil novecientos setenta y seis";
                    case 1977: return "Mil novecientos setenta y siete";
                    case 1978: return "Mil novecientos setenta y ocho";
                    case 1979: return "Mil novecientos setenta y nueve";

                    case 1980: return "Mil novecientos ochenta";
                    case 1981: return "Mil novecientos ochenta y uno";
                    case 1982: return "Mil novecientos ochenta y dos";
                    case 1983: return "Mil novecientos ochenta y tres";
                    case 1984: return "Mil novecientos ochenta y cuatro";
                    case 1985: return "Mil novecientos ochenta y cinco";
                    case 1986: return "Mil novecientos ochenta y seis";
                    case 1987: return "Mil novecientos ochenta y siete";
                    case 1988: return "Mil novecientos ochenta y ocho";
                    case 1989: return "Mil novecientos ochenta y nueve";

                    case 1990: return "Mil novecientos noventa";
                    case 1991: return "Mil novecientos noventa y uno";
                    case 1992: return "Mil novecientos noventa y dos";
                    case 1993: return "Mil novecientos noventa y tres";
                    case 1994: return "Mil novecientos noventa y cuatro";
                    case 1995: return "Mil novecientos noventa y cinco";
                    case 1996: return "Mil novecientos noventa y seis";
                    case 1997: return "Mil novecientos noventa y siete";
                    case 1998: return "Mil novecientos noventa y ocho";
                    case 1999: return "Mil novecientos noventa y nueve";

                    case 2000: return "Dos mil";
                    case 2001: return "Dos mil uno";
                    case 2002: return "Dos mil dos";
                    case 2003: return "Dos mil tres";
                    case 2004: return "Dos mil cuatro";
                    case 2005: return "Dos mil cinco";
                    case 2006: return "Dos mil seis";
                    case 2007: return "Dos mil siete";
                    case 2008: return "Dos mil ocho";
                    case 2009: return "Dos mil nueve";
                    case 2010: return "Dos mil diez";
                    case 2011: return "Dos mil once";
                    case 2012: return "Dos mil dose";
                    case 2013: return "Dos mil trece";
                    case 2014: return "Dos mil catorce";
                    case 2015: return "Dos mil quince";
                    case 2016: return "Dos mil dieciseis";
                    case 2017: return "Dos mil diecisiete";
                    case 2018: return "Dos mil dieciocho";
                    case 2019: return "Dos mil diecinueve";

                    case 2020: return "Dos mil veinte";
                    case 2021: return "Dos mil veintiuno";
                    case 2022: return "Dos mil veintidos";
                    case 2023: return "Dos mil veintitres";
                    case 2024: return "Dos mil veinticuatro";
                    case 2025: return "Dos mil veinticinco";
                    case 2026: return "Dos mil veintiseis";
                    case 2027: return "Dos mil veintisiete";
                    case 2028: return "Dos mil veintiocho";
                    case 2029: return "Dos mil veintinueve";
                    case 2030: return "Dos mil treinta";
                    case 2031: return "Dos mil treinta y uno";
                    case 2032: return "Dos mil treinta y dos";
                    case 2033: return "Dos mil treinta y tres";
                    case 2034: return "Dos mil treinta y cuatro";
                    case 2035: return "Dos mil treinta y cinco";
                    case 2036: return "Dos mil treinta y seis";
                    case 2037: return "Dos mil treinta y siete";
                    case 2038: return "Dos mil treinta y ocho";
                    case 2039: return "Dos mil treinta y nueve";
                    case 2040: return "Dos mil cuarenta";
                    case 2041: return "Dos mil cuarenta y uno";
                    case 2042: return "Dos mil cuarenta y dos";
                    case 2043: return "Dos mil cuarenta y tres";
                    case 2044: return "Dos mil cuarenta y cuatro";
                    case 2045: return "Dos mil cuarenta y cinco";
                    case 2046: return "Dos mil cuarenta y seis";
                    case 2047: return "Dos mil cuarenta y siete";
                    case 2048: return "Dos mil cuarenta y ocho";
                    case 2049: return "Dos mil cuarenta y nueve";
                    case 2050: return "Dos mil cincuenta";
                    case 2051: return "Dos mil cincuenta y uno";
                    case 2052: return "Dos mil cincuenta y dos";
                    case 2053: return "Dos mil cincuenta y tres";
                    case 2054: return "Dos mil cincuenta y cuatro";
                    case 2055: return "Dos mil cincuenta y cinco";
                    case 2056: return "Dos mil cincuenta y seis";
                    case 2057: return "Dos mil cincuenta y siete";
                    case 2058: return "Dos mil cincuenta y ocho";
                    case 2059: return "Dos mil cincuenta y nueve";
                    case 2060: return "Dos mil sesenta";
                    case 2061: return "Dos mil sesenta y uno";
                }

                return " - ";
            }
            catch
            {
                return " na ";
            }
        }

        public static string GetNombreMes(int NumeroMes)
        {
            try
            {
                DateTimeFormatInfo formatoFecha = CultureInfo.CurrentCulture.DateTimeFormat;
                string nombreMes = formatoFecha.GetMonthName(NumeroMes);
                return nombreMes;
            }
            catch
            {
                return "Desconocido";
            }
        }

        public static string ObtieneDiaATexto(int Dia)
        {
            try
            {

                switch (Dia)
                {
                    case 1: return "uno";
                    case 2: return "dos";
                    case 3: return "tres";
                    case 4: return "cuatro";
                    case 5: return "cinco";
                    case 6: return "seis";
                    case 7: return "siete";
                    case 8: return "ocho";
                    case 9: return "nueve";
                    case 10: return "diez";
                    case 11: return "once";
                    case 12: return "doce";
                    case 13: return "trece";
                    case 14: return "catorce";
                    case 15: return "quince";
                    case 16: return "dieciséis";
                    case 17: return "diecisiete";
                    case 18: return "dieciocho";
                    case 19: return "diecinueve";
                    case 20: return "veinte";
                    case 21: return "veintiuno";
                    case 22: return "veintidos";
                    case 23: return "veintitres";
                    case 24: return "veinticuatro";
                    case 25: return "veinticinco";
                    case 26: return "veintiséis";
                    case 27: return "veintisiete";
                    case 28: return "veintiocho";
                    case 29: return "veintinueve";
                    case 30: return "treinta";
                    case 31: return "treinta y uno";

                }

                return " - ";
            }
            catch
            {
                return " na ";
            }
        }

        public static string GetNombreBuzon(Solicitud Sol)
        {
            string nombreBuzon = "-";

            if (Sol != null && Sol.Solicitantes != null && Sol.Solicitantes.Count > 0)
            {
                nombreBuzon = Sol.Solicitantes[0].TipoPersonaID == 1 ? Sol.Solicitantes[0].Persona.CURP :
                              Sol.Solicitantes[0].Empresa.RFC;
            }

            return nombreBuzon;
        }

        public static string ObtieneNombresContraparte(Solicitud S)
        {
            string Nombre = "";
            foreach (Contraparte c in S.Contrapartes)
            {
                if (c.TipoPersona != null && c.TipoPersona.TipoSujetoID == 1)
                {
                    Nombre = Nombre +
                             (c.Nombre != null ? c.Nombre + " " : "") +
                             (c.PrimerApellido != null ? c.PrimerApellido + " " : "") +
                             (c.SegundoApellido != null ? c.SegundoApellido : "") + ", ";
                }
                else
                {
                    Nombre = Nombre + c.Nombre + ", ";
                }

            }

            if (Nombre.Length >= 2)
            {
                Nombre = Nombre.Substring(0, Nombre.Length - 2);
            }

            return Nombre;

        }

        public static string GetNombreSolicitante(List<Solicitante> Soli)
        {
            string NombreSolicitante = "";            
            
            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {

                    NombreSolicitante = NombreSolicitante + (s.TipoPersonaID == 1 ? (s.Persona != null && s.Persona.Nombre != null && s.Persona.PrimerApellido != null ? s.Persona.Nombre + " " + s.Persona.PrimerApellido + " " + (s.Persona.SegundoApellido != null ? s.Persona.SegundoApellido : "") : "") :
                        (s.Empresa != null && s.Empresa.RazonSocial != null ? s.Empresa.RazonSocial : "")) + ", ";
                                        
                }
                NombreSolicitante = NombreSolicitante.Substring(0, (NombreSolicitante.Length > 2 ? NombreSolicitante.Length - 2 : 0));
            }                  

            return NombreSolicitante;
        }

        /// <summary>
        /// Nombre guardado en contraparte sin validar oficialmente
        /// </summary>
        /// <param name="Contra"></param>
        /// <returns></returns>
        public static string GetNombreContraparte(List<Contraparte> Contra)
        {
            string NombreContraparte = "";
                                    
            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {
                    if (c.AceptaConvenio)
                    {
                        NombreContraparte = NombreContraparte + (c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.Nombre != null && c.Persona.PrimerApellido != null ? c.Nombre + " " + c.Persona.PrimerApellido + " " + (c.Persona.SegundoApellido != null ? c.Persona.SegundoApellido : "") : "") :
                        (c.Empresa != null && c.Empresa.RazonSocial != null ? c.Empresa.RazonSocial : "")) + ", ";
                    }

                    if (string.IsNullOrEmpty(NombreContraparte) ) 
                    {
                        NombreContraparte = NombreContraparte + (c.Nombre != null ? c.Nombre + " " : "") + (c.PrimerApellido != null ? c.PrimerApellido + " " : "") + (c.SegundoApellido != null ? c.SegundoApellido : "") + ", ";

                    }

                }
                NombreContraparte = NombreContraparte.Substring(0, (NombreContraparte.Length > 2 ? NombreContraparte.Length - 2 : 0));
            }

            

            return NombreContraparte;
        }



        public static string GetNombreTrabajador(List<Solicitante> Soli, List<Contraparte> Contra)
        {
            string NombreSolicitante = "";
            string NombreContraparte = "";
            bool SolicitanteEsTrabajador = false;

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {

                    NombreSolicitante = NombreSolicitante + (s.TipoPersonaID == 1 ? (s.Persona != null && s.Persona.Nombre != null && s.Persona.PrimerApellido != null ? s.Persona.Nombre + " " + s.Persona.PrimerApellido + " " + (s.Persona.SegundoApellido != null ? s.Persona.SegundoApellido : "") : "") :
                        (s.Empresa != null && s.Empresa.RazonSocial != null ? s.Empresa.RazonSocial : "")) + ", ";
                    SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                }
                NombreSolicitante = NombreSolicitante.Substring(0, (NombreSolicitante.Length > 2 ? NombreSolicitante.Length - 2 : 0));
            }

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {
                    if (c.AceptaConvenio)
                    {
                        NombreContraparte = NombreContraparte + (c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.Nombre != null && c.Persona.PrimerApellido != null ? c.Nombre + " " + c.Persona.PrimerApellido + " " + (c.Persona.SegundoApellido != null ? c.Persona.SegundoApellido : "") : "") :
                        (c.Empresa != null && c.Empresa.RazonSocial != null ? c.Empresa.RazonSocial : "")) + ", ";
                    }

                }
                NombreContraparte = NombreContraparte.Substring(0, (NombreContraparte.Length > 2 ? NombreContraparte.Length - 2 : 0));
            }

            string Nombre = SolicitanteEsTrabajador ? NombreSolicitante : NombreContraparte;

            return Nombre;
        }

        public static string GetOcupacionTrabajador(List<Solicitante> Soli, List<Contraparte> Contra)
        {
            string OcupacionSolicitante = "";
            string OcupacionContraparte = "";
            bool SolicitanteEsTrabajador = false;

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {

                    OcupacionSolicitante = OcupacionSolicitante + (s.TipoPersonaID == 1 ? (s.Persona != null && s.Persona.NombreOcupacion != null ? s.Persona.NombreOcupacion : "") : "") + ", ";
                    SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                }
                OcupacionSolicitante = OcupacionSolicitante.Substring(0, (OcupacionSolicitante.Length > 2 ? OcupacionSolicitante.Length - 2 : 0));
            }

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {
                    if (c.AceptaConvenio)
                    {
                        OcupacionContraparte = OcupacionContraparte + (c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.NombreOcupacion != null ? c.Persona.NombreOcupacion : "") : "") + ", ";
                    }

                }
                OcupacionContraparte = OcupacionContraparte.Substring(0, (OcupacionContraparte.Length > 2 ? OcupacionContraparte.Length - 2 : 0));
            }

            string Ocupacion = SolicitanteEsTrabajador ? OcupacionSolicitante : OcupacionContraparte;

            return Ocupacion;
        }

        public static int GetAniosEdad(List<Solicitante> Soli, List<Contraparte> Contra, bool DevolverTrabajador)
        {
            DateTime FechaNacSolicitante = DateTime.Now;
            DateTime FechaNacContraparte = DateTime.Now;
            bool SolicitanteEsTrabajador = false;
            int EdadSolicitante = 0;// TimeSpan EdadSolicitante = new TimeSpan(0,0,0,0);
            int EdadContraparte = 0; //TimeSpan EdadContraparte = new TimeSpan(0, 0, 0, 0);
            int Edad = 0;//TimeSpan Edad = new TimeSpan(0, 0, 0, 0);

            try
            {
                if (Soli != null && Soli.Count > 0)
                {
                    foreach (Solicitante s in Soli)
                    {
                        FechaNacSolicitante = (DateTime)(s.TipoPersonaID == 1 && s.Persona != null && s.Persona.FechaNacimiento != null ? s.Persona.FechaNacimiento : DateTime.Now);
                        SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                    }

                    EdadSolicitante = 0;
                    if (FechaNacSolicitante.Year != DateTime.Today.Year)
                    {
                        EdadSolicitante = DateTime.Today.AddTicks(-FechaNacSolicitante.Ticks).Year - 1;
                    }

                    //CiudadSolicitante = CiudadSolicitante.Substring(0, NombreSolicitante.Length - 2);
                }

                //Si el solicitante es la empresa
                if (Contra != null && Contra.Count > 0)
                {
                    foreach (Contraparte c in Contra)
                    {
                        FechaNacContraparte = (DateTime)(c.TipoPersona.TipoSujetoID == 1 && c.Persona != null && c.Persona.FechaNacimiento != null ? c.Persona.FechaNacimiento : DateTime.Now);
                    }
                    EdadContraparte = 0;

                    if (FechaNacContraparte.Year != DateTime.Today.Year)
                    {
                        EdadContraparte = DateTime.Today.AddTicks(-FechaNacContraparte.Ticks).Year - 1;
                    }
                    //EdadContraparte = DateTime.Now.Subtract(FechaNacContraparte);
                }

                //calcular Edad

                if (DevolverTrabajador)
                {
                    Edad = SolicitanteEsTrabajador ? EdadSolicitante : EdadContraparte;
                }
                else
                {
                    Edad = SolicitanteEsTrabajador ? EdadContraparte : EdadSolicitante;
                }

            }
            catch (Exception ex) { }

            return Edad;
        }

        /// <summary>
        ///  De la lista de Contrapartes solo toma los nombres de los indicados por EsFuente
        ///  los cuales se eligen para mostrarse en convenio en Agendar Audiencia, ya que no toda la lista 
        ///  se puede presentar en las audiencias.
        /// </summary>
        /// <param name="Soli"></param>
        /// <param name="Contra"></param>
        /// <returns></returns>
        public static string GetNombrePatron(List<Solicitante> Soli, List<Contraparte> Contra)
        {
            string NombreSolicitante = "";
            string NombreContraparte = "";
            bool SolicitanteEsTrabajador = false;

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {

                    NombreSolicitante = NombreSolicitante + (s.TipoPersonaID == 1 ? (s.Persona != null && s.Persona.Nombre != null && s.Persona.PrimerApellido != null ? s.Persona.Nombre + " " + s.Persona.PrimerApellido + " " + (s.Persona.SegundoApellido != null ? s.Persona.SegundoApellido : "") : "") :
                        (s.Empresa != null && s.Empresa.RazonSocial != null ? s.Empresa.RazonSocial : "")) + ", ";
                    SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                }
                NombreSolicitante = NombreSolicitante.Substring(0, (NombreSolicitante.Length > 2 ? NombreSolicitante.Length - 2 : 0));
            }

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {
                    if (c.AceptaConvenio)
                    {
                        NombreContraparte = NombreContraparte + (c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.Nombre != null && c.Persona.PrimerApellido != null ? c.Persona.Nombre + " " + c.Persona.PrimerApellido + " " + (c.Persona.SegundoApellido != null ? c.Persona.SegundoApellido : "") : "") :
                        (c.Empresa != null && c.Empresa.RazonSocial != null ? c.Empresa.RazonSocial : "")) + ", ";
                    }
                }
                NombreContraparte = NombreContraparte.Substring(0, (NombreContraparte.Length > 2 ? NombreContraparte.Length - 2 : 0));
            }

            string Nombre = SolicitanteEsTrabajador ? NombreContraparte : NombreSolicitante;

            return Nombre;
        }

        /// <summary>
        /// 10 de marzo de 2022 
        /// Nombre(s) de los empleadores para constancia
        /// </summary>
        /// <param name="lstEmp"></param>
        /// <returns></returns>
        public static string GetNombreEmpleador(List<EmpleadorRepresentante> lstEmp, List<Contraparte> lstContra)
        {
            //string NombreEmpleadores = "";
            string NombreCitados = "";
            if (lstEmp != null && lstEmp.Count > 0 && ! string.IsNullOrEmpty( lstEmp[0].NombreCompleto) )
            {
                foreach (EmpleadorRepresentante e in lstEmp)
                {
                    if (e.NoConcilia)
                    {
                        NombreCitados = NombreCitados + (e.NombreCompleto != null ? e.NombreCompleto : "") + ", ";

                    }
                }

            }
            else
            {
                if (lstContra != null && lstContra.Count > 0)
                {
                    foreach (Contraparte c in lstContra)
                    {

                        NombreCitados = NombreCitados + (c.TipoPersona.TipoSujetoID == 1 ? (c.Nombre != null && c.Persona.Nombre != null && c.PrimerApellido != null ? c.Nombre + " " + c.PrimerApellido + " " + (c.SegundoApellido != null ? c.SegundoApellido : "") : "") :
                        (c != null && c.RazonSocial != null ? c.RazonSocial : "")) + ", ";


                    }
                    
                }

            }

            if (NombreCitados != null && NombreCitados.Length > 2)
            {
                NombreCitados = NombreCitados.Substring(0, (NombreCitados.Length > 2 ? NombreCitados.Length - 2 : 0));               
            }

            return NombreCitados;
        }

        public static string GetNombreRepresentantes(List<EmpleadorRepresentante> lstEmp, List<Contraparte> lstContra)
        {
            string Leyenda = "";
            if (lstEmp != null && lstEmp.Count > 0)
            {
                short i = 0;
                if (lstEmp != null && lstEmp.Count > 0)
                {
                    foreach (EmpleadorRepresentante e in lstEmp)
                    {
                        i += 1;
                        if (e.NoConcilia)  //NO ACEPTO CONCILIAR, SE CONSIDERA AGREGAR A LA CONSTANCIA
                        {
                            string Rep = (e.RepresentanteNombre != null ? e.RepresentanteNombre + " " : "") + (e.RepresentantePrimerAp != null ? e.RepresentantePrimerAp + " " : "") +
                                      (e.RepresentanteSegundoAp != null ? e.RepresentanteSegundoAp : "");

                            if (e.Asiste)
                            {
                                string RepAsiste = e.AsisteRepresentante && Rep.Trim() != "" ? Rep.Trim() : "";
                                Leyenda = Leyenda + e.NombreCompleto +
                                    (RepAsiste.Trim() != "" ? " quien se hace acompañar de " : "") +
                                    (RepAsiste.Trim() != "" ? RepAsiste.Trim() : " compareció por sí mismo") + ", ";
                            }
                            else
                            {
                                string RepAsiste = e.AsisteRepresentante && Rep.Trim() != "" ? Rep.Trim() : "";
                                Leyenda = Leyenda + (i == 1 ? "Por " : "por ") + e.NombreCompleto +
                                           (RepAsiste.Trim() != "" ? " comparece " + RepAsiste.Trim() : " ni por sí ni por conducto de representante") + ", ";
                            }


                        }
                    }
                }
                else
                {

                }
                Leyenda = Leyenda.Substring(0, (Leyenda.Length > 2 ? Leyenda.Length - 2 : 0));
                Leyenda = Leyenda + ".";
            }

            return Leyenda;
        }


        public static string GetNombreRepresentanteXcontraparteID(List<EmpleadorRepresentante> lstEmp, List<Contraparte> lstContra, long contraparteID)
        {
            string Leyenda = "";
            if (lstEmp != null && lstEmp.Count > 0)
            {
                short i = 0;
                if (lstEmp != null && lstEmp.Count > 0)
                {
                    foreach (EmpleadorRepresentante e in lstEmp)
                    {
                        i += 1;
                        if (e.ContraparteID != contraparteID) continue;
                        
                        if (e.NoConcilia)  //NO ACEPTO CONCILIAR, SE CONSIDERA AGREGAR A LA CONSTANCIA
                        {
                            string Rep = (e.RepresentanteNombre != null ? e.RepresentanteNombre + " " : "") + (e.RepresentantePrimerAp != null ? e.RepresentantePrimerAp + " " : "") +
                                      (e.RepresentanteSegundoAp != null ? e.RepresentanteSegundoAp : "");

                            if (e.Asiste)
                            {
                                string RepAsiste = e.AsisteRepresentante && Rep.Trim() != "" ? Rep.Trim() : "";
                                Leyenda = Leyenda + e.NombreCompleto +
                                    (RepAsiste.Trim() != "" ? " quien se hace acompañar de " : "") +
                                    (RepAsiste.Trim() != "" ? RepAsiste.Trim() : " compareció por sí mismo") + ", ";
                            }
                            else
                            {
                                string RepAsiste = e.AsisteRepresentante && Rep.Trim() != "" ? Rep.Trim() : "";
                                Leyenda = Leyenda + (i == 1 ? "Por " : "por ") + e.NombreCompleto +
                                           (RepAsiste.Trim() != "" ? " comparece " + RepAsiste.Trim() : " ni por sí ni por conducto de representante") + ", ";
                            }


                        }
                    }
                }
                else
                {

                }
                Leyenda = Leyenda.Substring(0, (Leyenda.Length > 2 ? Leyenda.Length - 2 : 0));
                Leyenda = Leyenda + ".";
            }

            return Leyenda;
        }


        public static string GetNombreTrabajadorNoConcilia(List<Solicitante> Soli, List<Contraparte> Contra)
        {
            string NombreSolicitante = "";
            string NombreContraparte = "";
            bool SolicitanteEsTrabajador = false;

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {

                    NombreSolicitante = NombreSolicitante + (s.TipoPersonaID == 1 ? (s.Persona != null && s.Persona.Nombre != null && s.Persona.PrimerApellido != null ? s.Persona.Nombre + " " + s.Persona.PrimerApellido + " " + (s.Persona.SegundoApellido != null ? s.Persona.SegundoApellido : "") : "") :
                        (s.Empresa != null && s.Empresa.RazonSocial != null ? s.Empresa.RazonSocial : "")) + ", ";
                    SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                }
                NombreSolicitante = NombreSolicitante.Substring(0, (NombreSolicitante.Length > 2 ? NombreSolicitante.Length - 2 : 0));
            }

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {

                    NombreContraparte = NombreContraparte + (c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.Nombre != null && c.Persona.PrimerApellido != null ? c.Nombre + " " + c.Persona.PrimerApellido + " " + (c.Persona.SegundoApellido != null ? c.Persona.SegundoApellido : "") : "") :
                    (c.Empresa != null && c.Empresa.RazonSocial != null ? c.Empresa.RazonSocial : "")) + ", ";


                }
                NombreContraparte = NombreContraparte.Substring(0, (NombreContraparte.Length > 2 ? NombreContraparte.Length - 2 : 0));
            }

            string Nombre = SolicitanteEsTrabajador ? NombreSolicitante : NombreContraparte;

            return Nombre;
        }

        public static string GetNombreSolicitanteNoConcilia(List<Solicitante> Soli)
        {
            string NombreSolicitante = "";


            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {

                    NombreSolicitante = NombreSolicitante + (s.TipoPersonaID == 1 ? (s.Persona != null && s.Persona.Nombre != null && s.Persona.PrimerApellido != null ? s.Persona.Nombre + " " + s.Persona.PrimerApellido + " " + (s.Persona.SegundoApellido != null ? s.Persona.SegundoApellido : "") : "") :
                        (s.Empresa != null && s.Empresa.RazonSocial != null ? s.Empresa.RazonSocial : "")) + ", ";

                }
                NombreSolicitante = NombreSolicitante.Substring(0, (NombreSolicitante.Length > 2 ? NombreSolicitante.Length - 2 : 0));
            }


            return NombreSolicitante;
        }

        public static string Base64Decode(string data)
        {
            try
            {
                System.Text.UTF8Encoding encoder = new System.Text.UTF8Encoding();
                System.Text.Decoder utf8Decode = encoder.GetDecoder();

                byte[] todecode_byte = Convert.FromBase64String(data);
                int charCount = utf8Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
                char[] decoded_char = new char[charCount];
                utf8Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
                string result = new String(decoded_char);
                return result;
            }
            catch (Exception e)
            {
                throw new Exception("Error en base64Decode" + e.Message);
            }
        }

        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }


        public static string GetNombrePatronNoConcilia(List<Solicitante> Soli, List<Contraparte> Contra)
        {
            string NombreSolicitante = "";
            string NombreContraparte = "";
            bool SolicitanteEsTrabajador = false;

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {

                    NombreSolicitante = NombreSolicitante + (s.TipoPersonaID == 1 ? (s.Persona != null && s.Persona.Nombre != null && s.Persona.PrimerApellido != null ? s.Persona.Nombre + " " + s.Persona.PrimerApellido + " " + (s.Persona.SegundoApellido != null ? s.Persona.SegundoApellido : "") : "") :
                        (s.Empresa != null && s.Empresa.RazonSocial != null ? s.Empresa.RazonSocial : "")) + ", ";
                    SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                }
                NombreSolicitante = NombreSolicitante.Substring(0, (NombreSolicitante.Length > 2 ? NombreSolicitante.Length - 2 : 0));
            }

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {

                    string nombre = (c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.Nombre != null && c.Persona.Nombre != string.Empty && c.Persona.PrimerApellido != null && c.Persona.PrimerApellido != string.Empty ? c.Persona.Nombre + " " + c.Persona.PrimerApellido + " " + (c.Persona.SegundoApellido != null ? c.Persona.SegundoApellido : "") : "") :
                    (c.Empresa != null && c.Empresa.RazonSocial != null ? c.Empresa.RazonSocial : ""));
                    NombreContraparte = NombreContraparte + (nombre != null && nombre != string.Empty ? nombre + ", " : "");

                    if (nombre == string.Empty)
                    {
                        nombre = (c.TipoPersona.TipoSujetoID == 1 ? (c.Nombre != null && c.PrimerApellido != null ? c.Nombre + " " + c.PrimerApellido + " " + (c.SegundoApellido != null ? c.SegundoApellido : "") : "") :
                    (c.RazonSocial != null ? c.RazonSocial : ""));
                        NombreContraparte = NombreContraparte + nombre + ", ";
                    }

                }
                if (NombreContraparte != null && NombreContraparte.Length > 2)
                {
                    NombreContraparte = NombreContraparte.Substring(0, (NombreContraparte.Length > 2 ? NombreContraparte.Length - 2 : 0));
                }

            }

            string Nombre = SolicitanteEsTrabajador ? NombreContraparte : NombreSolicitante;

            return Nombre;
        }

        public static string GetNombreCitadoNoConcilia(List<Contraparte> Contra)
        {

            string NombreContraparte = "";


            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {

                    string nombre = (c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.Nombre != null && c.Persona.Nombre != string.Empty && c.Persona.PrimerApellido != null && c.Persona.PrimerApellido != string.Empty ? c.Persona.Nombre + " " + c.Persona.PrimerApellido + " " + (c.Persona.SegundoApellido != null ? c.Persona.SegundoApellido : "") : "") :
                    (c.Empresa != null && c.Empresa.RazonSocial != null ? c.Empresa.RazonSocial : ""));
                    NombreContraparte = NombreContraparte + (nombre != null && nombre != string.Empty ? nombre + ", " : "");

                    if (nombre == string.Empty)
                    {
                        nombre = (c.TipoPersona.TipoSujetoID == 1 ? (c.Nombre != null && c.PrimerApellido != null ? c.Nombre + " " + c.PrimerApellido + " " + (c.SegundoApellido != null ? c.SegundoApellido : "") : "") :
                    (c.RazonSocial != null ? c.RazonSocial : ""));
                        NombreContraparte = NombreContraparte + nombre + ", ";
                    }

                }
                if (NombreContraparte != null && NombreContraparte.Length > 2)
                {
                    NombreContraparte = NombreContraparte.Substring(0, (NombreContraparte.Length > 2 ? NombreContraparte.Length - 2 : 0));
                }

            }



            return NombreContraparte;
        }


        public static string GetComparecenciaNoConcilia(List<EmpleadorRepresentante> lstEmp)
        {

            StringBuilder NombreComparece = new StringBuilder();

            // Verificar si la lista de contrapartes no es nula y tiene elementos
            if (lstEmp != null && lstEmp.Count > 0)
            {
                foreach (EmpleadorRepresentante e in lstEmp)
                {
                    
                    // Agregar el nombre y la información de asistencia
                    if (!string.IsNullOrEmpty(e.NombreCompleto))
                    {
                        string asistencia = e.Asiste ? "SI" : "NO";
                        NombreComparece.Append(asistencia).Append(" - ").Append(e.NombreCompleto).AppendLine();
                    }
                }

                // Eliminar la última coma y espacio si existe
                if (NombreComparece.Length > 0)
                {
                    NombreComparece.Length -= 2; // Eliminar el último salto de línea y espacio
                }
            }

            return NombreComparece.ToString();
        }

        public static string GetNotificadoNoConcilia(List<EmpleadorRepresentante> lstEmp)
        {

            StringBuilder NombreComparece = new StringBuilder();

            // Verificar si la lista de contrapartes no es nula y tiene elementos
            if (lstEmp != null && lstEmp.Count > 0)
            {
                foreach (EmpleadorRepresentante e in lstEmp)
                {

                    // Agregar el nombre y la información de asistencia
                    if (!string.IsNullOrEmpty(e.NombreCompleto))
                    {
                        string asistencia =(bool)e.Notificado?"Si":"No";
                        NombreComparece.Append(asistencia).Append(" - ").Append(e.NombreCompleto).AppendLine();
                    }
                }

                // Eliminar la última coma y espacio si existe
                if (NombreComparece.Length > 0)
                {
                    NombreComparece.Length -= 2; // Eliminar el último salto de línea y espacio
                }
            }

            return NombreComparece.ToString();
        }


        public static string GetDirecccionNoConcilia(List<EmpleadorRepresentante> lstEmp)
        {
            StringBuilder DireccionNoConcilia = new StringBuilder();

            // Verificar si la lista de contrapartes no es nula y tiene elementos
            if (lstEmp != null && lstEmp.Count > 0)
            {
                foreach (EmpleadorRepresentante e in lstEmp)
                {

                    // Agregar el nombre y la información de asistencia
                    //            if (!string.IsNullOrEmpty(e.NombreCompleto))
                    //            {
                    //                string asistencia = (bool)e.Notificado ? "Si" : "No";
                    //                DireccionNoConcilia.Append(asistencia).Append(" - ").Append(e.NombreCompleto).AppendLine();
                    //            }
                    //        }

                    //        // Eliminar la última coma y espacio si existe
                    //        if (DireccionNoConcilia.Length > 0)
                    //        {
                    //            DireccionNoConcilia.Length -= 2; // Eliminar el último salto de línea y espacio
                }
            }

                return DireccionNoConcilia.ToString();

        }



        public static string GetCiudad(List<Solicitante> Soli, List<Contraparte> Contra, bool DevolverTrabajador)
        {
            string CiudadSolicitante = "";
            string CiudadContraparte = "";
            bool SolicitanteEsTrabajador = false;

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {

                    CiudadSolicitante = s.Municipio != null && s.Municipio.Nombre != null ? s.Municipio.Nombre : "";
                    SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                }
                //CiudadSolicitante = CiudadSolicitante.Substring(0, NombreSolicitante.Length - 2);
            }

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {
                    if (c.EsFuente)
                    {
                        CiudadContraparte = c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.Domicilio != null && c.Persona.Domicilio.Municipio != null && c.Persona.Domicilio.Municipio.Nombre != null ? c.Persona.Domicilio.Municipio.Nombre : "") :
                                        (c.Empresa != null && c.Empresa.Domicilio != null && c.Empresa.Domicilio.Municipio != null && c.Empresa.Domicilio.Municipio.Nombre != null ? c.Empresa.Domicilio.Municipio.Nombre : "");
                    }

                }
                if (CiudadContraparte == "" && Contra != null && Contra.Count > 0)
                {
                    Contraparte c = Contra.First();
                    CiudadContraparte = c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.Domicilio != null && c.Persona.Domicilio.Municipio != null && c.Persona.Domicilio.Municipio.Nombre != null ? c.Persona.Domicilio.Municipio.Nombre : "") :
                                        (c.Empresa != null && c.Empresa.Domicilio != null && c.Empresa.Domicilio.Municipio != null && c.Empresa.Domicilio.Municipio.Nombre != null ? c.Empresa.Domicilio.Municipio.Nombre : "");
                }

            }

            string Nombre = "";
            if (DevolverTrabajador)
            {
                Nombre = SolicitanteEsTrabajador ? CiudadSolicitante : CiudadContraparte;
            }
            else
            {
                Nombre = SolicitanteEsTrabajador ? CiudadContraparte : CiudadSolicitante;
            }

            return Nombre;
        }

        public static string GetCiudadSolicitante(List<Solicitante> Soli)
        {
            string CiudadSolicitante = "";

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {

                    CiudadSolicitante = s.Municipio != null && s.Municipio.Nombre != null ? s.Municipio.Nombre : "";

                }
                //CiudadSolicitante = CiudadSolicitante.Substring(0, NombreSolicitante.Length - 2);
            }

            return CiudadSolicitante;
        }

        public static string GetEntidadSolicitante(List<Solicitante> Soli)
        {
            string EntidadSolicitante = "";

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {

                    EntidadSolicitante = s.Entidad != null && s.Entidad.Nombre != null ? s.Entidad.Nombre : "";

                }
                //CiudadSolicitante = CiudadSolicitante.Substring(0, NombreSolicitante.Length - 2);
            }

            return EntidadSolicitante;
        }

        public static string GetCiudad_Patron(List<Solicitante> Soli, List<Contraparte> Contra)
        {
            string CiudadSolicitante = "";
            string CiudadContraparte = "";
            bool SolicitanteEsTrabajador = false;

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {

                    CiudadSolicitante = s.Municipio != null && s.Municipio.Nombre != null ? s.Municipio.Nombre : "";
                    SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                }
                //CiudadSolicitante = CiudadSolicitante.Substring(0, NombreSolicitante.Length - 2);
            }

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {
                    if (c.EsFuente)
                    {
                        CiudadContraparte = c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.Domicilio != null && c.Persona.Domicilio.Municipio != null && c.Persona.Domicilio.Municipio.Nombre != null ? c.Persona.Domicilio.Municipio.Nombre : "") :
                                        (c.Empresa != null && c.Empresa.Domicilio != null && c.Empresa.Domicilio.Municipio != null && c.Empresa.Domicilio.Municipio.Nombre != null ? c.Empresa.Domicilio.Municipio.Nombre : "");
                    }

                }
                if (CiudadContraparte == "" && Contra != null && Contra.Count > 0)
                {
                    Contraparte c = Contra.First();
                    CiudadContraparte = (c != null && c.Domicilio != null && c.Domicilio.Municipio != null && c.Domicilio.Municipio.Nombre != null ? c.Domicilio.Municipio.Nombre : "");
                }

            }

            string Nombre = "";


            Nombre = SolicitanteEsTrabajador ? CiudadContraparte : CiudadSolicitante;


            return Nombre;
        }

        public static string GetCiudadCitado(List<Contraparte> Contra)
        {
            string CiudadContraparte = "";

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {
                    if (c.EsFuente)
                    {
                        CiudadContraparte = c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.Domicilio != null && c.Persona.Domicilio.Municipio != null && c.Persona.Domicilio.Municipio.Nombre != null ? c.Persona.Domicilio.Municipio.Nombre : "") :
                                        (c.Empresa != null && c.Empresa.Domicilio != null && c.Empresa.Domicilio.Municipio != null && c.Empresa.Domicilio.Municipio.Nombre != null ? c.Empresa.Domicilio.Municipio.Nombre : "");
                    }

                }
                if (CiudadContraparte == "" && Contra != null && Contra.Count > 0)
                {
                    Contraparte c = Contra.First();
                    CiudadContraparte = (c != null && c.Domicilio != null && c.Domicilio.Municipio != null && c.Domicilio.Municipio.Nombre != null ? c.Domicilio.Municipio.Nombre : "");
                }

            }

            return CiudadContraparte;
        }

        public static string GetEntidadCitado(List<Contraparte> Contra)
        {
            string EntidadContraparte = "";

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {
                    if (c.EsFuente)
                    {
                        EntidadContraparte = c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.Domicilio != null && c.Persona.Domicilio.Entidad != null && c.Persona.Domicilio.Entidad.Nombre != null ? c.Persona.Domicilio.Entidad.Nombre : "") :
                                        (c.Empresa != null && c.Empresa.Domicilio != null && c.Empresa.Domicilio.Entidad != null && c.Empresa.Domicilio.Entidad.Nombre != null ? c.Empresa.Domicilio.Entidad.Nombre : "");
                    }

                }
                if (EntidadContraparte == "" && Contra != null && Contra.Count > 0)
                {
                    Contraparte c = Contra.First();
                    EntidadContraparte = (c != null && c.Domicilio != null && c.Domicilio.Entidad != null && c.Domicilio.Entidad.Nombre != null ? c.Domicilio.Entidad.Nombre : "");
                }

            }

            return EntidadContraparte;
        }


    public static string GetDireccionContraparte(List<Contraparte> Contra)
    {
        StringBuilder Direcciones = new StringBuilder();

        if (Contra != null && Contra.Count > 0)
        {
            foreach (Contraparte c in Contra)
            {
                if (c?.Domicilio != null)
                {
                    string direccion = $"{c.NombreCompleto} Dom. {c.Domicilio.Calle ?? ""} {c.Domicilio.NumeroExterior ?? ""} " +
                                        $"{(c.Domicilio.Colonia != null ? "Col. " + c.Domicilio.Colonia + ", " : "")}" +
                                        $"{(c.Domicilio.Municipio?.Nombre != null ? c.Domicilio.Municipio.Nombre + ", " : "")}" +
                                        $"{c.Domicilio.Entidad?.Nombre ?? ""}";

                        //Direcciones.AppendLine(direccion.Trim());
                        Direcciones.Append(direccion.Trim()).Append("; ");
                    }
            }
        }

        return Direcciones.ToString();
    }
    

    public static string GetDireccionSolicitante(List<Solicitante> Soli)
        {
            string DireccionSolicitante = "";           
           
            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {
                    DireccionSolicitante = s.Calle != null && s.Calle != null && s.NumeroExterior != null ? s.Calle + " " + s.NumeroExterior + " " : "";
                    DireccionSolicitante = DireccionSolicitante + (s != null && s.Domicilio != null && s.Colonia != null ? "Col. " + s.Domicilio.Colonia + ", " : "");
                    DireccionSolicitante = DireccionSolicitante + (s != null && s.Domicilio != null && s.Domicilio.Municipio != null && s.Domicilio.Municipio.Nombre != null ? s.Domicilio.Municipio.Nombre + ", " : "");
                    DireccionSolicitante = DireccionSolicitante + (s != null && s.Domicilio != null && s.Domicilio.Entidad != null && s.Domicilio.Entidad.Nombre != null ? s.Domicilio.Entidad.Nombre : "");
                }
                //CiudadSolicitante = CiudadSolicitante.Substring(0, NombreSolicitante.Length - 2);
            }            

            return DireccionSolicitante;
        }


        public static string GetDireccion(List<Solicitante> Soli, List<Contraparte> Contra, bool DevolverTrabajador)
        {
            string DireccionSolicitante = "";
            string DireccionContraparte = "";
            bool SolicitanteEsTrabajador = false;

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {
                    DireccionSolicitante = s.Calle != null && s.Calle != null && s.NumeroExterior != null ? s.Calle + " " + s.NumeroExterior : "";
                    SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                }
                //CiudadSolicitante = CiudadSolicitante.Substring(0, NombreSolicitante.Length - 2);
            }

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {

                    DireccionContraparte = c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.Domicilio != null && c.Persona.Domicilio.Calle != null && c.Persona.Domicilio.NumeroExterior != null ? c.Persona.Domicilio.Calle + " " + c.Persona.Domicilio.NumeroExterior : "") :
                                        (c.Empresa != null && c.Empresa.Domicilio != null && c.Empresa.Domicilio.Calle != null && c.Empresa.Domicilio.NumeroExterior != null ? c.Empresa.Domicilio.Calle + " " + c.Empresa.Domicilio.NumeroExterior : "");
                }

            }

            string Nombre = "";
            if (DevolverTrabajador)
            {
                Nombre = SolicitanteEsTrabajador ? DireccionSolicitante : DireccionContraparte;
            }
            else
            {
                Nombre = SolicitanteEsTrabajador ? DireccionContraparte : DireccionSolicitante;
            }

            return Nombre;
        }

        public static string GetDireccion_NoConciliacion(List<Solicitante> Soli, List<Contraparte> Contra, bool DevolverTrabajador)
        {
            string DireccionSolicitante = "";
            string DireccionContraparte = "";
            bool SolicitanteEsTrabajador = false;

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {
                    DireccionSolicitante = s.Calle != null && s.Calle != null && s.NumeroExterior != null ? s.Calle + " " + s.NumeroExterior : "";
                    SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                }
                //CiudadSolicitante = CiudadSolicitante.Substring(0, NombreSolicitante.Length - 2);
            }

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {
                    if (c.EsFuente)
                    {
                        string direccion = (c.Persona != null && c.Persona.Domicilio != null && c.Persona.Domicilio.Calle != null && c.Persona.Domicilio.NumeroExterior != null ? c.Persona.Domicilio.Calle + " " + c.Persona.Domicilio.NumeroExterior : "");

                        DireccionContraparte = c.TipoPersona.TipoSujetoID == 1 ? direccion : "";

                    }
                }

                if (DireccionContraparte == string.Empty && Contra != null && Contra.Count > 0)
                {
                    Contraparte c = Contra.First();
                    DireccionContraparte = (c.Domicilio != null && c.Domicilio.Calle != null && c.Domicilio.NumeroExterior != null ? c.Domicilio.Calle + " " + c.Domicilio.NumeroExterior + " " + (c.Domicilio.NumeroInterior != null && c.Domicilio.NumeroInterior != string.Empty ? " No. Int. " + c.Domicilio.NumeroInterior : "") : "");

                }
            }

            string direc = "";
            if (DevolverTrabajador)
            {
                direc = SolicitanteEsTrabajador ? DireccionSolicitante : DireccionContraparte;
            }
            else
            {
                direc = SolicitanteEsTrabajador ? DireccionContraparte : DireccionSolicitante;
            }

            return direc;
        }

        public static string GetDireccionSolicitante_NoConciliacion(List<Solicitante> Soli)
        {
            string DireccionSolicitante = "";


            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {
                    DireccionSolicitante = s.Calle != null && s.Calle != null && s.NumeroExterior != null ? s.Calle + " " + s.NumeroExterior : "";

                }
                //CiudadSolicitante = CiudadSolicitante.Substring(0, NombreSolicitante.Length - 2);
            }


            return DireccionSolicitante;
        }

        public static string GetDireccionCitado_NoConciliacion(List<Contraparte> Contra)
        {
            string DireccionContraparte = "";

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {
                    if (c.EsFuente)
                    {
                        string direccion1 = (c.Persona != null && c.Persona.Domicilio != null && c.Persona.Domicilio.Calle != null && c.Persona.Domicilio.NumeroExterior != null ? c.Persona.Domicilio.Calle + " " + c.Persona.Domicilio.NumeroExterior + (string.IsNullOrEmpty(c.Persona.Domicilio.NumeroInterior) ? "" : " Int. " + c.Persona.Domicilio.NumeroInterior) : "");
                        string direccion2 = (c.Empresa != null && c.Empresa.Domicilio != null && c.Empresa.Domicilio.Calle != null && c.Empresa.Domicilio.NumeroExterior != null ? c.Empresa.Domicilio.Calle + " " + c.Empresa.Domicilio.NumeroExterior + (string.IsNullOrEmpty(c.Empresa.Domicilio.NumeroInterior) ? "" : " Int. " + c.Empresa.Domicilio.NumeroInterior) : "");

                        DireccionContraparte = c.TipoPersona.TipoSujetoID == 1 ? direccion1 : direccion2;

                        if (string.IsNullOrEmpty(DireccionContraparte.Trim()))
                        {
                            DireccionContraparte = (c.Domicilio != null && c.Domicilio.Calle != null && c.Domicilio.NumeroExterior != null ? c.Domicilio.Calle + " " + c.Domicilio.NumeroExterior + " " + (c.Domicilio.NumeroInterior != null && c.Domicilio.NumeroInterior != string.Empty ? " No. Int. " + c.Domicilio.NumeroInterior : "") : "");
                        }
                    }
                }

                if (DireccionContraparte == "" && Contra != null && Contra.Count > 0)
                {
                    Contraparte c = Contra.First();
                    DireccionContraparte = (c.Domicilio != null && c.Domicilio.Calle != null && c.Domicilio.NumeroExterior != null ? c.Domicilio.Calle + " " + c.Domicilio.NumeroExterior + " " + (c.Domicilio.NumeroInterior != null && c.Domicilio.NumeroInterior != string.Empty ? " No. Int. " + c.Domicilio.NumeroInterior : "") : "");
                }

                //if (DireccionContraparte == string.Empty && Contra != null && Contra.Count > 0)
                //{
                //    Contraparte c = Contra.First(); // todas las contrapartes van al mismo domicilio
                //    DireccionContraparte = (c.Domicilio != null && c.Domicilio.Calle != null && c.Domicilio.NumeroExterior != null ? c.Domicilio.Calle + " " + c.Domicilio.NumeroExterior + " " + (c.Domicilio.NumeroInterior != null && c.Domicilio.NumeroInterior != string.Empty ? " No. Int. " + c.Domicilio.NumeroInterior : "") : "");

                //}
            }


            return DireccionContraparte;
        }


        //NO CONCILIACION
        public static string GetFundamentacion_NoConciliacion(Int16 TipoMotivacion)
        {
            string Fundamentacion = "";

            //POR FALTA DE ACUERDO ENTRE LOS INTERESADOS
            //if (TipoMotivacion == 1)
            //{
            //    Fundamentacion = "Artículos 684-E, fracción VIII, tercer párrafo y 684-F, fracción VIII, de la Ley Federal del Trabajo y artículos 2 y 8, fracción I y VI de la Ley Orgánica del Centro de Conciliación Laboral del Estado de Guanajuato.";

            //    Fundamentacion = Fundamentacion + "\n\n" + "Se dejan a salvo los derechos de las partes para solicitar una nueva fecha de audiencia en términos del artículo 684-E, fracción VIII, último párrafo.";
            //}
            ////POR INCOMPARECENCIA DEL EMPLEADOR "A PESAR DE HABER SIDO LEGALMENTE CITADO"
            //if (TipoMotivacion == 2)
            //{
            //    Fundamentacion = "Artículos 684-E, fracción X y 684-F, fracción VIII, de la Ley Federal del Trabajo y artículos 2 y 8, fracción I y VI de la Ley Orgánica del Centro de Conciliación Laboral del Estado de Guanajuato.";

            //    Fundamentacion = Fundamentacion + "\n\n"; // + "Se dejan a salvo los derechos de las partes para solicitar una nueva fecha de audiencia en términos del artículo 684-E, fracción VIII, último párrafo.";
            //}
            ////POR INCOMPARECENCIA DEL EMPLEADOR "EN VIRTUD DE IMPOSIBILIDAD DE LA NOTIFICACIÓN"
            //if (TipoMotivacion == 3)
            //{
            //    Fundamentacion = "Artículos 684-E, fracción XI y 684-F, fracción VIII, de la Ley Federal del Trabajo y artículos 2 y 8, fracción I y VI de la Ley Orgánica del Centro de Conciliación Laboral del Estado de Guanajuato.";

            //    Fundamentacion = Fundamentacion + "\n\n"; // + "Se dejan a salvo los derechos de las partes para solicitar una nueva fecha de audiencia en términos del artículo 684-E, fracción VIII, último párrafo.";
            //}


            //Cambio por una fundamentación estandar en lugar de los 3.

            Fundamentacion = "Artículo 123, apartado A, fracción XX primer párrafo, de la Constitución Política de los Estados Unidos Mexicanos; artículos 521 fracción III, 590 - E, 684 - E, 684 - F fracción VIII y 870 Bis, de la Ley Federal del Trabajo; y, artículos 2 y 8, fracción I y VI de la Ley Orgánica del Centro de Conciliación Laboral del Estado de Guanajuato.";
            Fundamentacion = Fundamentacion + "\n";
            Fundamentacion = Fundamentacion + "Se dejan a salvo los derechos de las partes para solicitar una nueva fecha de audiencia en términos del artículo 684-E, fracción VIII, último párrafo.";
            Fundamentacion = Fundamentacion + "\n\n";


            return Fundamentacion;
        }

        public static string GetColonia(List<Solicitante> Soli, List<Contraparte> Contra, bool DevolverTrabajador)
        {
            string ColoniaSolicitante = "";
            string ColoniaContraparte = "";
            bool SolicitanteEsTrabajador = false;

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {
                    ColoniaSolicitante = s.Colonia != null ? s.Colonia : "";
                    SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                }
                //CiudadSolicitante = CiudadSolicitante.Substring(0, NombreSolicitante.Length - 2);
            }

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {

                    ColoniaContraparte = c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.Domicilio != null && c.Persona.Domicilio.Colonia != null ? c.Persona.Domicilio.Colonia : "") :
                                        (c.Empresa != null && c.Empresa.Domicilio != null && c.Empresa.Domicilio.Colonia != null ? c.Empresa.Domicilio.Colonia : "");
                }



            }

            string Nombre = "";
            if (DevolverTrabajador)
            {
                Nombre = SolicitanteEsTrabajador ? ColoniaSolicitante : ColoniaContraparte;
            }
            else
            {
                Nombre = SolicitanteEsTrabajador ? ColoniaContraparte : ColoniaSolicitante;
            }


            return Nombre;
        }

        public static string GetColoniaSolicitante(List<Solicitante> Soli)
        {
            string ColoniaSolicitante = "";
            string ColoniaContraparte = "";
            bool SolicitanteEsTrabajador = false;

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {
                    ColoniaSolicitante = s.Colonia != null ? s.Colonia : "";
                    SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                }
                //CiudadSolicitante = CiudadSolicitante.Substring(0, NombreSolicitante.Length - 2);
            }


            return ColoniaSolicitante;
        }

        public static string GetColoniaCitado(List<Contraparte> Contra)
        {
            string ColoniaContraparte = "";

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {
                    if (c.EsFuente)
                    {
                        ColoniaContraparte = c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.Domicilio != null && c.Persona.Domicilio.Colonia != null ? c.Persona.Domicilio.Colonia : "") :
                                        (c.Empresa != null && c.Empresa.Domicilio != null && !string.IsNullOrEmpty(c.Empresa.Domicilio.Colonia) ? c.Empresa.Domicilio.Colonia : (c.Domicilio != null && !string.IsNullOrEmpty(c.Domicilio.Colonia) ? c.Domicilio.Colonia : ""));
                    }


                }
                if (ColoniaContraparte == "" && Contra != null && Contra.Count > 0)
                {
                    Contraparte c = Contra.First();
                    ColoniaContraparte = (c != null && c.Domicilio != null && c.Domicilio.Colonia != null ? c.Domicilio.Colonia : "");
                }




            }
            return ColoniaContraparte;
        }



        public static string GetColonia_Patron(List<Solicitante> Soli, List<Contraparte> Contra)
        {
            string ColoniaSolicitante = "";
            string ColoniaContraparte = "";
            bool SolicitanteEsTrabajador = false;

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {
                    ColoniaSolicitante = s.Colonia != null ? s.Colonia : "";
                    SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                }
                //CiudadSolicitante = CiudadSolicitante.Substring(0, NombreSolicitante.Length - 2);
            }

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {
                    if (c.EsFuente)
                    {
                        ColoniaContraparte = c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.Domicilio != null && c.Persona.Domicilio.Colonia != null ? c.Persona.Domicilio.Colonia : "") :
                                        (c.Empresa != null && c.Empresa.Domicilio != null && c.Empresa.Domicilio.Colonia != null ? c.Empresa.Domicilio.Colonia : "");
                    }

                }
                if (ColoniaContraparte == "")
                {
                    Contraparte c = Contra.First();
                    ColoniaContraparte = c != null && c.Domicilio != null && c.Domicilio.Colonia != null ? c.Domicilio.Colonia : "";

                }



            }

            string Nombre = "";

            Nombre = SolicitanteEsTrabajador ? ColoniaContraparte : ColoniaSolicitante;



            return Nombre;
        }

        /// <summary>
        /// Cuando el Solicitante es persona se pide número de identificación mismo que es opcional
        /// Lo mejor es pedir el número para hacer el convenio.
        /// </summary>
        /// <param name="Soli"></param>
        /// <param name="Contra"></param>
        /// <param name="DevolverTrabajador"></param>
        /// <param name="NumIdentificacion"></param>
        /// <returns></returns>
        public static string GetNumeroIden(List<Solicitante> Soli, List<Contraparte> Contra, bool DevolverTrabajador, string NumIdentificacion)
        {
            string Numero = "";

            //TRABAJADOR PUEDE SER SOLICITANTE O CONTRAPARTE(EN CIERTOS CASOS)
            foreach (Solicitante s in Soli)
            {
                Numero = s != null && s.TipoPersonaID == 1 ? (s.Persona != null && s.Persona.NumeroIdentificacion != null ? s.Persona.NumeroIdentificacion : "") : "";

            }

            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {

                    Numero = c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.NumeroIdentificacion != null ? c.Persona.NumeroIdentificacion : "") : "";

                }

            }

            Numero = Numero != null && Numero == "" ? (NumIdentificacion != null ? NumIdentificacion : "") : (Numero == null ? "" : Numero);

            return Numero;
        }

        public static string GetEstadoCivil(List<Solicitante> Soli, List<Contraparte> Contra, bool DevolverTrabajador)
        {
            string EstadoCivilSolicitante = "";
            string EstadoCivilContraparte = "";
            bool SolicitanteEsTrabajador = false;

            //TRABAJADOR PUEDE SER SOLICITANTE O CONTRAPARTE(EN CIERTOS CASOS)
            foreach (Solicitante s in Soli)
            {
                EstadoCivilSolicitante = s != null && s.TipoPersonaID == 1 ? (s.Persona != null && s.Persona.EstadoCivil != null && s.Persona.EstadoCivil.Nombre != null ? s.Persona.EstadoCivil.Nombre : "") : "";
                SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
            }

            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {
                    EstadoCivilContraparte = c.TipoPersona.TipoSujetoID == 1 ? (c.Persona != null && c.Persona.EstadoCivil != null && c.Persona.EstadoCivil.Nombre != null ? c.Persona.EstadoCivil.Nombre : "") : "";
                }
            }

            string EstadoCivil = "";
            if (DevolverTrabajador)
            {
                EstadoCivil = SolicitanteEsTrabajador ? EstadoCivilSolicitante : EstadoCivilContraparte;
            }
            else
            {
                EstadoCivil = SolicitanteEsTrabajador ? EstadoCivilContraparte : EstadoCivilSolicitante;
            }

            return EstadoCivil;
        }


        /// <summary>
        /// Modificado el 9 de marzo del 2022 se agrego regreso del representante
        /// para tipo de persona 1. Persona Física
        /// </summary>
        /// <param name="Soli"></param>
        /// <param name="Contra"></param>
        /// <param name="DevolverTrabajador"></param>
        /// <returns></returns>
        public static string GetRepresentante(List<Solicitante> Soli, List<Contraparte> Contra, bool DevolverTrabajador)
        {
            string RepresentanteSolicitante = "";
            string RepresentanteContraparte = "";
            bool SolicitanteEsTrabajador = false;

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {
                    RepresentanteSolicitante = s.TipoPersonaID == 1 ?
                        (s.Persona != null && s.Persona.Representante != null && s.Persona.Representante.Nombre != null &&
                        s.Persona.Representante.PrimerApellido != null ? s.Persona.Representante.Nombre + " " + s.Persona.Representante.PrimerApellido + " " + (s.Persona.Representante.SegundoApellido != null ? s.Persona.Representante.SegundoApellido : "") : "") :
                        (s.Empresa != null && s.Empresa.Representante != null && s.Empresa.Representante.Nombre != null &&
                        s.Empresa.Representante.PrimerApellido != null ? s.Empresa.Representante.Nombre + " " + s.Empresa.Representante.PrimerApellido + " " + (s.Empresa.Representante.SegundoApellido != null ? s.Empresa.Representante.SegundoApellido : "") : "");
                    SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                }
                //CiudadSolicitante = CiudadSolicitante.Substring(0, NombreSolicitante.Length - 2);
            }

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {
                    if (c.AceptaConvenio)
                    {
                        RepresentanteContraparte = c.TipoPersona.TipoSujetoID == 1 ?
                        (c.Persona != null && c.Persona.Representante != null && c.Persona.Representante.Nombre != null ? c.Persona.Representante.Nombre + " " + c.Persona.Representante.PrimerApellido + " " + (c.Persona.Representante.SegundoApellido != null ? c.Persona.Representante.SegundoApellido : "") : "") :
                        (c.Empresa != null && c.Empresa.Representante != null && c.Empresa.Representante.Nombre != null ? c.Empresa.Representante.Nombre + " " + c.Empresa.Representante.PrimerApellido + " " + (c.Empresa.Representante.SegundoApellido != null ? c.Empresa.Representante.SegundoApellido : "") : "");
                    }
                }

            }

            string Nombre = "";
            if (DevolverTrabajador)
            {
                Nombre = SolicitanteEsTrabajador ? RepresentanteSolicitante : RepresentanteContraparte;
            }
            else
            {
                Nombre = SolicitanteEsTrabajador ? RepresentanteContraparte : RepresentanteSolicitante;
            }


            return Nombre;
        }

        public static string GetRepresentanteEmpleador(List<Solicitante> Soli, List<Contraparte> Contra, out string NombreRep, out string PrimerApRep, out string SegundoApRep)
        {
            string RepresentanteSolicitante = "";
            string RepresentanteContraparte = "";
            bool SolicitanteEsTrabajador = false;
            NombreRep = "";
            PrimerApRep = "";
            SegundoApRep = "";

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {
                    RepresentanteSolicitante = s.TipoPersonaID == 1 ?
                        (s.Persona != null && s.Persona.Representante != null && s.Persona.Representante.Nombre != null &&
                        s.Persona.Representante.PrimerApellido != null ? s.Persona.Representante.Nombre + " " + s.Persona.Representante.PrimerApellido + " " + (s.Persona.Representante.SegundoApellido != null ? s.Persona.Representante.SegundoApellido : "") : "") :
                        (s.Empresa != null && s.Empresa.Representante != null && s.Empresa.Representante.Nombre != null &&
                        s.Empresa.Representante.PrimerApellido != null ? s.Empresa.Representante.Nombre + " " + s.Empresa.Representante.PrimerApellido + " " + (s.Empresa.Representante.SegundoApellido != null ? s.Empresa.Representante.SegundoApellido : "") : "");

                    NombreRep = s.TipoPersonaID == 1 ?
                        (s.Persona != null && s.Persona.Representante != null && s.Persona.Representante.Nombre != null ? s.Persona.Representante.Nombre : "") :
                        (s.Empresa != null && s.Empresa.Representante != null && s.Empresa.Representante.Nombre != null ? s.Empresa.Representante.Nombre : "");

                    PrimerApRep = s.TipoPersonaID == 1 ?
                        (s.Persona != null && s.Persona.Representante != null && s.Persona.Representante.PrimerApellido != null ? s.Persona.Representante.PrimerApellido : "") :
                        (s.Empresa != null && s.Empresa.Representante != null && s.Empresa.Representante.PrimerApellido != null ? s.Empresa.Representante.PrimerApellido : "");

                    SegundoApRep = s.TipoPersonaID == 1 ?
                        (s.Persona != null && s.Persona.Representante != null && s.Persona.Representante.SegundoApellido != null ? s.Persona.Representante.SegundoApellido : "") :
                        (s.Empresa != null && s.Empresa.Representante != null && s.Empresa.Representante.SegundoApellido != null ? s.Empresa.Representante.SegundoApellido : "");

                    SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                }
                //CiudadSolicitante = CiudadSolicitante.Substring(0, NombreSolicitante.Length - 2);
            }

            //Si el solicitante es la empresa
            if (Contra != null && Contra.Count > 0)
            {
                foreach (Contraparte c in Contra)
                {
                    if (c.EsFuente)
                    {
                        RepresentanteContraparte = c.TipoPersona.TipoSujetoID == 1 ?
                        (c.Persona != null && c.Persona.Representante != null && c.Persona.Representante.Nombre != null ? c.Persona.Representante.Nombre + " " + c.Persona.Representante.PrimerApellido + " " + (c.Persona.Representante.SegundoApellido != null ? c.Persona.Representante.SegundoApellido : "") : "") :
                        (c.Empresa != null && c.Empresa.Representante != null && c.Empresa.Representante.Nombre != null ? c.Empresa.Representante.Nombre + " " + c.Empresa.Representante.PrimerApellido + " " + (c.Empresa.Representante.SegundoApellido != null ? c.Empresa.Representante.SegundoApellido : "") : "");

                        NombreRep = c.TipoPersona.TipoSujetoID == 1 ?
                        (c.Persona != null && c.Persona.Representante != null && c.Persona.Representante.Nombre != null ? c.Persona.Representante.Nombre : "") :
                        (c.Empresa != null && c.Empresa.Representante != null && c.Empresa.Representante.Nombre != null ? c.Empresa.Representante.Nombre : "");

                        PrimerApRep = c.TipoPersona.TipoSujetoID == 1 ?
                            (c.Persona != null && c.Persona.Representante != null && c.Persona.Representante.PrimerApellido != null ? c.Persona.Representante.PrimerApellido : "") :
                            (c.Empresa != null && c.Empresa.Representante != null && c.Empresa.Representante.PrimerApellido != null ? c.Empresa.Representante.PrimerApellido : "");

                        SegundoApRep = c.TipoPersona.TipoSujetoID == 1 ?
                            (c.Persona != null && c.Persona.Representante != null && c.Persona.Representante.SegundoApellido != null ? c.Persona.Representante.SegundoApellido : "") :
                            (c.Empresa != null && c.Empresa.Representante != null && c.Empresa.Representante.SegundoApellido != null ? c.Empresa.Representante.SegundoApellido : "");

                    }

                }

            }

            string Nombre = "";
            Nombre = SolicitanteEsTrabajador ? RepresentanteContraparte : RepresentanteSolicitante;

            return Nombre;

        }

        public static bool GetSolicitanteEsTrabajador(List<Solicitante> Soli)
        {
            bool SolicitanteEsTrabajador = false;

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {
                    SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                }
            }

            return SolicitanteEsTrabajador;
        }


        public static List<EmpleadorRepresentante> GetEmpleadores(List<Solicitante> Soli, List<Contraparte> Contra)
        {
            List<EmpleadorRepresentante> lstEmpleador = new List<EmpleadorRepresentante>();
            EmpleadorRepresentante Empleador = new EmpleadorRepresentante();
            //string RepresentanteSolicitante = "";
            //string RepresentanteContraparte = "";
            bool SolicitanteEsTrabajador = GetSolicitanteEsTrabajador(Soli);


            if (SolicitanteEsTrabajador)
            {
                if (Contra != null && Contra.Count > 0)
                {
                    foreach (Contraparte c in Contra)
                    {
                        Empleador = new EmpleadorRepresentante();


                        Empleador.TipoPersonaID = c.TipoPersona.TipoSujetoID;

                        if (c.ContraparteValidadoID.ToString() != "00000000-0000-0000-0000-000000000000")
                        {
                            Empleador.ContraparteID = c.ContraparteID;
                            Empleador.UsuarioBuzon = c.TipoPersona.TipoSujetoID == 1 ?
                           (c.Persona != null && c.Persona.CURP != null ? c.Persona.CURP : "") :
                           (c.Empresa != null && c.Empresa.RFC != null ? c.Empresa.RFC : "");

                            Empleador.PersonalidadID = c.TipoPersona.TipoSujetoID == 1 ?
                                (c.Persona != null && c.Persona.Representante != null && c.Persona.Representante.Personalidad != null ? c.Persona.Representante.Personalidad.PersonalidadID : Int16.Parse("0")) :
                                (c.Empresa != null && c.Empresa.Representante != null && c.Empresa.Representante.Personalidad != null ? c.Empresa.Representante.Personalidad.PersonalidadID : Int16.Parse("0"));

                            Empleador.EmpleadorID = c.TipoPersona.TipoSujetoID == 1 ?
                                (c.Persona != null && c.Persona.PersonaID != null && c.Persona.PersonaID.ToString() != string.Empty ? c.Persona.PersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000")) :
                                (c.Empresa != null && c.Empresa.EmpresaID != null && c.Empresa.EmpresaID.ToString() != string.Empty ? c.Empresa.EmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"));

                            Empleador.NombreCompleto = c.TipoPersona.TipoSujetoID == 1 ?
                                (c.Persona != null && c.Persona.Nombre != null && c.Persona.PrimerApellido != null ? c.Persona.Nombre + " " + c.Persona.PrimerApellido + " " + (c.Persona.SegundoApellido != null ? c.Persona.SegundoApellido : "") : "") :
                                (c.Empresa != null && c.Empresa.RazonSocial != null ? c.Empresa.RazonSocial : "");


                            Empleador.RepresentanteID = c.TipoPersona.TipoSujetoID == 1 ?
                                (c.Persona != null && c.Persona.Representante != null ? c.Persona.Representante.RepresentanteID : 0) :
                                (c.Empresa != null && c.Empresa.Representante != null ? c.Empresa.Representante.RepresentanteID : 0);


                            Empleador.RepresentanteNombre = c.TipoPersona.TipoSujetoID == 1 ?
                                (c.Persona != null && c.Persona.Representante != null && c.Persona.Representante.Nombre != null ? c.Persona.Representante.Nombre : "") :
                                (c.Empresa != null && c.Empresa.Representante != null && c.Empresa.Representante.Nombre != null ? c.Empresa.Representante.Nombre : "");

                            Empleador.RepresentantePrimerAp = c.TipoPersona.TipoSujetoID == 1 ?
                                    (c.Persona != null && c.Persona.Representante != null && c.Persona.Representante.PrimerApellido != null ? c.Persona.Representante.PrimerApellido : "") :
                                    (c.Empresa != null && c.Empresa.Representante != null && c.Empresa.Representante.PrimerApellido != null ? c.Empresa.Representante.PrimerApellido : "");

                            Empleador.RepresentanteSegundoAp = c.TipoPersona.TipoSujetoID == 1 ?
                                    (c.Persona != null && c.Persona.Representante != null && c.Persona.Representante.SegundoApellido != null ? c.Persona.Representante.SegundoApellido : "") :
                                    (c.Empresa != null && c.Empresa.Representante != null && c.Empresa.Representante.SegundoApellido != null ? c.Empresa.Representante.SegundoApellido : "");

                        }
                        else
                        {
                            Empleador.UsuarioBuzon = "";
                            Empleador.PersonalidadID = 0;
                            Empleador.EmpleadorID = Guid.Parse( "00000000-0000-0000-0000-000000000000");
                            Empleador.ContraparteID = c.ContraparteID;
                            Empleador.NombreCompleto = c.TipoPersona.TipoSujetoID == 1 ?
                                (c != null && c.Nombre != null && c.PrimerApellido != null ? c.Nombre + " " + c.PrimerApellido + " " + (c.SegundoApellido != null ? c.SegundoApellido : "") : "") :
                                (c != null && c.RazonSocial != null ? c.RazonSocial : "");
                            Empleador.RepresentanteID = 0;
                            Empleador.RepresentanteNombre = "";
                            Empleador.RepresentantePrimerAp = "";
                            Empleador.RepresentanteSegundoAp = "";
                        }

                        lstEmpleador.Add(Empleador);

                    }

                }

            }
            else
            {
                if (Soli != null && Soli.Count > 0)
                {
                    foreach (Solicitante s in Soli)
                    {
                        Empleador = new EmpleadorRepresentante();

                        Empleador.NombreCompleto = s.TipoPersonaID == 1 ?
                            (s.Persona != null && s.Persona.Nombre != null && s.Persona.PrimerApellido != null ? s.Persona.Nombre + " " + s.Persona.PrimerApellido + " " + (s.Persona.SegundoApellido != null ? s.Persona.SegundoApellido : "") : "") :
                            (s.Empresa != null && s.Empresa.RazonSocial != null ? s.Empresa.RazonSocial : "");

                        Empleador.TipoPersonaID = s.TipoPersonaID;

                        Empleador.PersonalidadID = s.TipoPersonaID == 1 ?
                            (s.Persona != null && s.Persona.Representante != null && s.Persona.Representante.Personalidad != null ? s.Persona.Representante.Personalidad.PersonalidadID : Int16.Parse("0")) :
                            (s.Empresa != null && s.Empresa.Representante != null && s.Empresa.Representante.Personalidad != null ? s.Empresa.Representante.Personalidad.PersonalidadID : Int16.Parse("0"));


                        Empleador.RepresentanteNombre = s.TipoPersonaID == 1 ?
                            (s.Persona != null && s.Persona.Representante != null && s.Persona.Representante.Nombre != null ? s.Persona.Representante.Nombre : "") :
                            (s.Empresa != null && s.Empresa.Representante != null && s.Empresa.Representante.Nombre != null ? s.Empresa.Representante.Nombre : "");

                        Empleador.RepresentantePrimerAp = s.TipoPersonaID == 1 ?
                            (s.Persona != null && s.Persona.Representante != null && s.Persona.Representante.PrimerApellido != null ? s.Persona.Representante.PrimerApellido : "") :
                            (s.Empresa != null && s.Empresa.Representante != null && s.Empresa.Representante.PrimerApellido != null ? s.Empresa.Representante.PrimerApellido : "");

                        Empleador.RepresentanteSegundoAp = s.TipoPersonaID == 1 ?
                            (s.Persona != null && s.Persona.Representante != null && s.Persona.Representante.SegundoApellido != null ? s.Persona.Representante.SegundoApellido : "") :
                            (s.Empresa != null && s.Empresa.Representante != null && s.Empresa.Representante.SegundoApellido != null ? s.Empresa.Representante.SegundoApellido : "");

                        lstEmpleador.Add(Empleador);


                    }
                    //CiudadSolicitante = CiudadSolicitante.Substring(0, NombreSolicitante.Length - 2);
                }

            }


            return lstEmpleador;

        }


        //public static string ObtieneAnioATexto(int Anio)
        //{
        //    try
        //    {
        //        switch (Anio)
        //        {
        //            case 2021: return "Dos mil veintiuno";
        //            case 2022: return "Dos mil veintidos";
        //            case 2023: return "Dos mil veintitres";
        //            case 2024: return "Dos mil veinticuatro";
        //            case 2025: return "Dos mil veinticinco";
        //            case 2026: return "Dos mil veintiseis";
        //            case 2027: return "Dos mil veintisiete";
        //            case 2028: return "Dos mil veintiocho";
        //            case 2029: return "Dos mil veintinueve";
        //            case 2030: return "Dos mil treinta";
        //            case 2031: return "Dos mil treinta y uno";
        //            case 2032: return "Dos mil treinta y dos";
        //            case 2033: return "Dos mil treinta y tres";
        //            case 2034: return "Dos mil treinta y cuatro";
        //            case 2035: return "Dos mil treinta y cinco";
        //            case 2036: return "Dos mil treinta y seis";
        //            case 2037: return "Dos mil treinta y siete";
        //            case 2038: return "Dos mil treinta y ocho";
        //            case 2039: return "Dos mil treinta y nueve";
        //            case 2040: return "Dos mil cuarenta";
        //            case 2041: return "Dos mil cuarenta y uno";
        //            case 2042: return "Dos mil cuarenta y dos";
        //            case 2043: return "Dos mil cuarenta y tres";
        //            case 2044: return "Dos mil cuarenta y cuatro";
        //            case 2045: return "Dos mil cuarenta y cinco";
        //            case 2046: return "Dos mil cuarenta y seis";
        //            case 2047: return "Dos mil cuarenta y siete";
        //            case 2048: return "Dos mil cuarenta y ocho";
        //            case 2049: return "Dos mil cuarenta y nueve";
        //            case 2050: return "Dos mil cincuenta";
        //            case 2051: return "Dos mil cincuenta y uno";
        //        }

        //        return " - ";
        //    }
        //    catch
        //    {
        //        return " na ";
        //    }
        //}

        /// <summary>
        /// Genera el texto de la cantidad enviada
        /// asigna el texto "Pesos" a la cantidad y la parte decimal con "/100 M.N."
        /// </summary>
        /// <param name="total">cantidad decimal a cambiar a texto</param>
        /// <returns></returns>
        public static string GenerarCantidadALetra(double total)
        {
            string totalLetra = string.Empty;
            try
            {
                CCL.BusinessLogic.NumerosALetraBL Letra = new CCL.BusinessLogic.NumerosALetraBL();  //BigInteger big = new BigInteger("5297995123998777664");
                System.Numerics.BigInteger cantidadNum = new System.Numerics.BigInteger(total);
                totalLetra = Letra.cambiar(cantidadNum);

                // ***************************asignar parte decimal***************************
                double partDeci = total - Int64.Parse(cantidadNum.ToString());

                string dec = string.Empty;
                double pDecimal = total - Int64.Parse(cantidadNum.ToString());
                string cadDecimal = (pDecimal * 100).ToString("00");

                //si totalLetra contiene como palabra final MILLON o MILLONES o BILLON O BILLONES o TRILLON o TRILLONES 
                //se debe concatenar "DE PESOS" de lo contrario solo  "PESOS"
                //Split con los espacios,  UN MILLÓN,  MILLONES, UN BILLÓN, BILLONES, UN TRILLÓN, TRILLONES
                string[] ListLetra = totalLetra.Split(' ');
                Int32 indice = ListLetra.Length - 1;

                if ((ListLetra[indice].ToString() == "MILLÓN") || (ListLetra[indice].ToString() == "MILLONES") ||
                    (ListLetra[indice].ToString() == "BILLÓN") || (ListLetra[indice].ToString() == "BILLONES") ||
                    (ListLetra[indice].ToString() == "TRILLÓN") || (ListLetra[indice].ToString() == "TRILLONES"))
                {
                    totalLetra = totalLetra + " DE PESOS " + cadDecimal + "/100 M.N.";
                }
                else
                {
                    totalLetra = totalLetra + " PESOS " + cadDecimal + "/100 M.N.";
                }
                //*****************************fin de asignar parte decimal********************
            }
            catch (Exception ex)
            {
                string msgerror = ex.Message;
                totalLetra = "No se pudo convertir";
            }
            return totalLetra;
        }


        public static string GetGiroActividad(List<Solicitante> Soli, List<Contraparte> Contra)
        {
            string GiroActividad = "";
            string GiroSolicitante = "";
            string GiroContraparte = "";
            bool SolicitanteEsTrabajador = false;

            if (Soli != null && Soli.Count > 0)
            {
                foreach (Solicitante s in Soli)
                {

                    GiroSolicitante = GiroSolicitante + (s.TipoPersonaID == 2 && s.Empresa != null && s.Empresa.GiroEmpresa != null && s.Empresa.GiroEmpresa.Nombre != null ?
                        s.Empresa.GiroEmpresa.Nombre : "") + ", ";
                    SolicitanteEsTrabajador = s.EsEmpleado == 1 ? true : false;
                }
                if (GiroSolicitante != null && GiroSolicitante != string.Empty)
                {
                    GiroSolicitante = GiroSolicitante.Substring(0, (GiroSolicitante.Length > 2 ? GiroSolicitante.Length - 2 : 0));
                }

            }

            if (Contra != null && Contra.Count > 0)
            {
                GiroContraparte = Contra[0].GiroEmpresa != null && Contra[0].GiroEmpresa.Nombre != null ? Contra[0].GiroEmpresa.Nombre : "";
            }

            GiroActividad = SolicitanteEsTrabajador ? GiroContraparte : GiroSolicitante;

            return GiroActividad;
        }

        


        public static string IdentificacionExpedidaPor(Int32 TipoIdentificacion)
        {
            string ExpedidaPor = string.Empty;

            switch (TipoIdentificacion)
            {
                case (Int16)DBTipoIdentificacion.INE:
                    ExpedidaPor = "expedida por el INE";
                    break;
                case (Int16)DBTipoIdentificacion.Pasaporte:
                    ExpedidaPor = "expedido por la SRE";
                    break;
                case (Int16)DBTipoIdentificacion.Cedula_Profesional:
                    ExpedidaPor = "expedida por la Dirección General de Profesiones de la SEP";
                    break;
                case (Int16)DBTipoIdentificacion.Licencia:
                    ExpedidaPor = "expedida por la Secretaría de Gobierno";
                    break;
                case (Int16)DBTipoIdentificacion.IFE:
                    ExpedidaPor = "expedida por el IFE";
                    break;
                case (Int16)DBTipoIdentificacion.Cartilla_militar:
                    ExpedidaPor = "expedida por la Secretaría de la Defensa Nacional";
                    break;

                case (Int16)DBTipoIdentificacion.Permiso_Laboral:
                    ExpedidaPor = "expedida por la Junta de Conciliación y Arbitraje";
                    break;
                case (Int16)DBTipoIdentificacion.Certificado_escolar:
                    ExpedidaPor = "expedida por la SEP";
                    break;
                default:
                    ExpedidaPor = " __________________________________ ";
                    break;

            }
            return ExpedidaPor;
        }

        public static string GetNombreIdentificacion(Int32 TipoIdentificacion)
        {
            string Nombre = string.Empty;
            
            switch (TipoIdentificacion)
            {
                case (Int16)DBTipoIdentificacion.INE:
                    Nombre = "credencial para votar con fotografía";
                    break;
                case (Int16)DBTipoIdentificacion.Pasaporte:
                    Nombre = "Pasaporte";
                    break;
                case (Int16)DBTipoIdentificacion.Cedula_Profesional:
                    Nombre = "Cédula Profesional";
                    break;
                case (Int16)DBTipoIdentificacion.Licencia:
                    Nombre = "Licencia de conducir";
                    break;
                case (Int16)DBTipoIdentificacion.IFE:
                    Nombre = "credencial para votar con fotografía";
                    break;
                case (Int16)DBTipoIdentificacion.Cartilla_militar:
                    Nombre = "Cartilla Militar";
                    break;

                case (Int16)DBTipoIdentificacion.Permiso_Laboral:
                    Nombre = "Permiso Laboral";
                    break;
                case (Int16)DBTipoIdentificacion.Certificado_escolar:
                    Nombre = "Certificado Escolar";
                    break;
                default:
                    Nombre = " __________________________________ ";
                    break;

            }
            return Nombre;
        }

        public static string GetHoraTexto(Int32 Hora)
        {
            try
            {
                switch (Hora)
                {
                    case 0: return "cero";
                    case 1: return "una";
                    case 2: return "dos";
                    case 3: return "tres";
                    case 4: return "cuatro";
                    case 5: return "cinco";
                    case 6: return "seis";
                    case 7: return "siete";
                    case 8: return "ocho";
                    case 9: return "nueve";
                    case 10: return "diez";
                    case 11: return "once";
                    case 12: return "doce";
                    case 13: return "trece";
                    case 14: return "catorce";
                    case 15: return "quince";
                    case 16: return "dieciséis";
                    case 17: return "diecisiete";
                    case 18: return "dieciocho";
                    case 19: return "diecinueve";
                    case 20: return "veinte";
                    case 21: return "veintiuno";
                    case 22: return "veintidos";
                    case 23: return "veintitres";                  

                }

                return " - ";
            }
            catch
            {
                return " na ";
            }
        }

        public static string GetMinutoTexto(Int32 Minuto)
        {
            try
            {
                switch (Minuto)
                {
                    case 0: return "cero";
                    case 1: return "un0";
                    case 2: return "dos";
                    case 3: return "tres";
                    case 4: return "cuatro";
                    case 5: return "cinco";
                    case 6: return "seis";
                    case 7: return "siete";
                    case 8: return "ocho";
                    case 9: return "nueve";
                    case 10: return "diez";
                    case 11: return "once";
                    case 12: return "doce";
                    case 13: return "trece";
                    case 14: return "catorce";
                    case 15: return "quince";
                    case 16: return "dieciséis";
                    case 17: return "diecisiete";
                    case 18: return "dieciocho";
                    case 19: return "diecinueve";
                    case 20: return "veinte";
                    case 21: return "veintiuno";
                    case 22: return "veintidos";
                    case 23: return "veintitres";
                    case 24: return "veinticuatro";
                    case 25: return "veinticinco";
                    case 26: return "veintiséis";
                    case 27: return "veintisiete";
                    case 28: return "veintiocho";
                    case 29: return "veintinueve";
                    case 30: return "treinta";
                    case 31: return "treinta y uno";
                    case 32: return "treinta y dos";
                    case 33: return "treinta y tres";
                    case 34: return "treinta y cuatro";
                    case 35: return "treinta y cinco";
                    case 36: return "treinta y seis";
                    case 37: return "treinta y siete";
                    case 38: return "treinta y ocho";
                    case 39: return "treinta y nueve";
                    case 40: return "cuarenta";
                    case 41: return "cuarenta y uno";
                    case 42: return "cuarenta y dos";
                    case 43: return "cuarenta y tres";
                    case 44: return "cuarenta y cuatro";
                    case 45: return "cuarenta y cinco";
                    case 46: return "cuarenta y seis";
                    case 47: return "cuarenta y siete";
                    case 48: return "cuarenta y ocho";
                    case 49: return "cuarenta y nueve";
                    case 50: return "cincuenta";
                    case 51: return "cincuenta y uno";
                    case 52: return "cincuenta y dos";
                    case 53: return "cincuenta y tres";
                    case 54: return "cincuenta y cuatro";
                    case 55: return "cincuenta y cinco";
                    case 56: return "cincuenta y seis";
                    case 57: return "cincuenta y siete";
                    case 58: return "cincuenta y ocho";
                    case 59: return "cincuenta y nueve";
                }

                return " - ";
            }
            catch
            {
                return " na ";
            }
        }
    }
}
