using CCL.Core.BusinessEntities;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Web.PDF
{
    public class PrecapturaSolicitudProcuraduriaAcuse
    {
        public string sMensaje { get; set; }
        public string sRutaPDF { get; set; }
        public static void acuse(Document pdf, PrecapturaPersonas p, PrecapturaEmpresas e, PrecapturaSolicitudes s, PrecapturaContrapartes[] ArrayC, RamaEmpresa r, GiroEmpresa g,
            PrecapturaContrapartes c, Sede sede, string NombreUsuario)
        {
            try
            {
                CultureInfo.CreateSpecificCulture("es-ES");
                DateTime FechaConflicto = (DateTime)(s != null && s.FechaConflicto != DateTime.MinValue ? s.FechaConflicto : DateTime.MinValue);

                string domicilioSede = "";
                string iniciales = "";
                string contraparte = "";
                string telefono = p != null ? p.TelefonoCel : e != null ? e.Telefono : "";
                string correo = p != null ? p.Correo : e != null ? e.Correo : "";
                string citado = "";
                string contEsTrabajador = "";


                if (NombreUsuario != null && NombreUsuario != string.Empty && NombreUsuario != "")
                {
                    contEsTrabajador = s.EsTrabajador == true ? "EL SOLICITANTE" : "LA CONTRAPARTE";
                    citado = "CONTRAPARTE";
                }
                else
                {
                    contEsTrabajador = s.EsTrabajador == true ? "EL SOLICITANTE" : "EL CITADO";
                    citado = "CITADO";
                }



                if (sede != null && sede.Domicilio != null)
                {
                    domicilioSede = sede.Domicilio.Calle + " " + sede.Domicilio.NumeroExterior + ", " + sede.Domicilio.Colonia + ", " + sede.Nombre + ", " + "Guanajuato, C.P." + sede.Domicilio.CP;
                }
                foreach (PrecapturaContrapartes con in ArrayC)
                {
                    contraparte = contraparte + con.Nombre + " " + con.PrimerApellido + " " + con.SegundoApellido + " " + con.RazonSocial + " | ";
                }
                //Iniciales del usuario
                try
                {
                    if (NombreUsuario != null && NombreUsuario != string.Empty && NombreUsuario != "")
                    {
                        iniciales = string.Empty;
                        var datos = (from inic in NombreUsuario.Split(' ') where Char.IsUpper(Convert.ToChar(inic.Substring(0, 1))) select inic.Substring(0, 1));
                        foreach (string inic in datos)
                        {
                            iniciales += inic != string.Empty && inic != null && inic != "" ? inic : "";
                        }
                    }
                }
                catch (Exception ex)
                {
                }
                //Quitar | de la contraparte
                contraparte = contraparte.Remove(contraparte.Length - 2);
                string nacionalidad = p != null && p.Nacionalidad != null && p.Nacionalidad.NacionalidadID != 10 ? p.Nacionalidad.Nombre : p.NombreNacionalidad;

                string QrCodeRuta = @"C:\CCLArchivos\IMG\";
                if (!System.IO.Directory.Exists(QrCodeRuta))
                {
                    System.IO.Directory.CreateDirectory(QrCodeRuta);
                }

                byte[] bQrCode = null;
                QrCodeRuta = CCL.BusinessLogic.UtileriasBL.GenerarQRCodeEnLinea(s.NumeroExpediente, s.PrecapturaSolicitudID.ToString(), s.SedeCompetencia.Nombre, QrCodeRuta, out bQrCode, 100, 100);

                // Le colocamos el título y el autor
                // **Nota: Esto no será visible en el documento
                pdf.SetPageSize(PageSize.Letter);//Tamaño de página
                pdf.AddAuthor("Centro de Conciliación Laboral");
                pdf.AddTitle("CONSTANCIA DE CAPTURA");
                pdf.SetMargins(40f, 40f, 40f, 40f);
                pdf.Open();
                pdf.Add(new Chunk("\n"));
                pdf.Add(new Chunk("\n"));
                pdf.Add(new Chunk("\n"));

                // Creamos el tipo de Font que vamos utilizar
                BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, true);
                iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 16f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

                BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
                iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 12f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

                BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
                iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 10f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

                BaseFont _parrafoBold = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
                iTextSharp.text.Font parrafoBold = new iTextSharp.text.Font(_parrafoBold, 9f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

                BaseFont _detalle = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
                iTextSharp.text.Font detalle = new iTextSharp.text.Font(_detalle, 10f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

                BaseFont _parrafoSubrayado = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
                iTextSharp.text.Font parrafoSubrayado = new iTextSharp.text.Font(_parrafoSubrayado, 10f, iTextSharp.text.Font.ITALIC, new BaseColor(0, 0, 0));

                BaseFont _parrafoItalic = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
                iTextSharp.text.Font parrafoItalic = new iTextSharp.text.Font(_parrafoItalic, 10f, iTextSharp.text.Font.ITALIC, new BaseColor(0, 0, 0));

                Image logo;
                if (NombreUsuario != null && NombreUsuario != string.Empty && NombreUsuario != "")
                {
                    //logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\stps.jpeg"}");
                    //logo.ScaleToFit(120f, 120f);
                     logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo\stps.png"}");
                    logo.ScaleToFit(120f, 120f);
                }
                else
                {
                    //logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\LOGO-CCL-ESFERA-B.jpg"}");
                    //logo.ScaleToFit(100f, 100f);
                    logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo\ccl_oficial.png"}");
                    logo.ScaleToFit(110f, 110f);
                }

                Image qr = Image.GetInstance(QrCodeRuta);
                qr.ScaleToFit(70f, 70f);
                var tbl = new PdfPTable(new float[] { 1, 3, 1 }) { WidthPercentage = 100 };
                tbl.AddCell(new PdfPCell(logo) { Border = 0, Rowspan = 4, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT });
                if (NombreUsuario != null && NombreUsuario != string.Empty && NombreUsuario != "")
                {
                    tbl.AddCell(new PdfPCell(new Phrase("DATOS DEL CIUDADANO(A) QUE COMPARECE ANTE LA PROCURADURÍA DE LA DEFENSA DEL TRABAJO SEDE " + s.SedeCompetencia.Nombre.ToUpper(), detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
                }
                else
                {
                    tbl.AddCell(new PdfPCell(new Phrase("DATOS DE QUIEN COMPARECE SEDE " + s.SedeCompetencia.Nombre.ToUpper(), detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });

                }

                tbl.AddCell(new PdfPCell(qr) { Border = 0, Rowspan = 4, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_RIGHT });
                tbl.AddCell(new PdfPCell(new Phrase("CAPTURA: " + s.NumeroExpediente, detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
                tbl.AddCell(new PdfPCell(new Phrase("SOLICITANTE: " + s.Solicitante, detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
                tbl.AddCell(new PdfPCell(new Phrase(@citado + "(S): " + contraparte, detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });

                pdf.Add(tbl);
                pdf.Add(new Chunk(""));


                var phrase = new Phrase();
                Paragraph parag = new Paragraph(phrase);

                if (!(NombreUsuario != null && NombreUsuario != string.Empty && NombreUsuario != ""))
                {
                    phrase = new Phrase();
                    phrase.Add(new Chunk("Delegación Regional " + sede.Nombre + " del Centro de Conciliación Laboral del Estado de Guanajuato:", parrafoBold));
                    phrase.Add(new Chunk("\n"));
                    phrase.Add(new Chunk("Presente:", parrafoBold));
                    parag = new Paragraph(phrase);
                    parag.SetAlignment("LEFT"); //{ Alignment = Element.ALIGN_JUSTIFIED }
                    pdf.Add(parag);
                    pdf.Add(new Chunk(""));
                    pdf.Add(new Chunk(""));

                    phrase = new Phrase();
                    phrase.Add(new Chunk("Quien que suscribe ", parrafo));
                    phrase.Add(new Chunk(s.Solicitante, parrafoBold));
                    phrase.Add(new Chunk(", con fundamento en los artículos 684-A, 684-B y 684-C de la Ley Federal del Trabajo, realizo la siguiente precaptura de mis datos con el objeto de iniciar el procedimiento de conciliación prejudicial establecido dentro del ", parrafo));
                    phrase.Add(new Chunk("Título Trece Bis, Capítulo I del Procedimiento de Conciliación Prejudicial de la Ley Federal del Trabajo vigente, ", parrafoSubrayado));
                    phrase.Add(new Chunk("proporcionado la siguiente información:", parrafo));
                    parag = new Paragraph(phrase);
                    parag.SetAlignment("JUSTIFY"); //{ Alignment = Element.ALIGN_JUSTIFIED }
                    pdf.Add(parag);
                    pdf.Add(new Chunk(""));
                    pdf.Add(new Chunk(""));
                }

                var tbl2 = new PdfPTable(new float[] { 15f, 35f }) { WidthPercentage = 100 };
                if (p != null && p.Nombre != string.Empty && p.Nombre != "" && p.Nombre != null)
                {
                    tbl2.AddCell(new PdfPCell(new Phrase("SOLICITANTE", subtitulo)) { Border = 0, Colspan = 2 });
                    tbl2.AddCell(new PdfPCell(new Phrase("CURP:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(p.CURP, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Nombre:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(s.Solicitante, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Género:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(p.Genero.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Telefóno:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(p.TelefonoCel, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Correo:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(p.Correo, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    if (NombreUsuario != null && NombreUsuario != string.Empty && NombreUsuario != "")
                    {
                        tbl2.AddCell(new PdfPCell(new Phrase("Escolaridad:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                        tbl2.AddCell(new PdfPCell(new Phrase(p.Escolaridad.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    }
                    tbl2.AddCell(new PdfPCell(new Phrase("Nacionalidad:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(nacionalidad, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    if (NombreUsuario != null && NombreUsuario != string.Empty && NombreUsuario != "")
                    {
                        tbl2.AddCell(new PdfPCell(new Phrase("Estado civil:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                        tbl2.AddCell(new PdfPCell(new Phrase(p.EstadoCivil.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    }
                    tbl2.AddCell(new PdfPCell(new Phrase("Grupo vulnerable:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(p != null && p.GrupoVulnerable != null && p.GrupoVulnerable.GrupoVulnerableID > 0 ? p.GrupoVulnerable.Nombre : "No aplica", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Cargo que ocupaba:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(p.NombreOcupacion, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Tipo de documento con el que se identificará:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(p.TipoIdentificacion.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Número de identificación:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(p.NumeroIdentificacion, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Domicilio:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(p.PrecapturaDomicilio.Calle + " " + p.PrecapturaDomicilio.NumeroExterior + (p.PrecapturaDomicilio.NumeroInterior != null && p.PrecapturaDomicilio.NumeroInterior != string.Empty && p.PrecapturaDomicilio.NumeroInterior != "" ? ", Interior " + p.PrecapturaDomicilio.NumeroInterior.ToString() : "") + ", " + p.PrecapturaDomicilio.ColoniaCapturada + ", " + p.PrecapturaDomicilio.Municipio.Nombre + ", " + p.PrecapturaDomicilio.Entidad.Nombre + ", CP " + p.PrecapturaDomicilio.CP + (p.PrecapturaDomicilio.ReferenciaCalles != string.Empty ? ", " + p.PrecapturaDomicilio.ReferenciaCalles : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });

                }
                if (e != null && e.NombreComercial != string.Empty && e.NombreComercial != "" && e.NombreComercial != null)
                {
                    tbl2.AddCell(new PdfPCell(new Phrase("SOLICITANTE", subtitulo)) { Border = 0, Colspan = 2 });
                    tbl2.AddCell(new PdfPCell(new Phrase("RFC:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(e.RFC, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Nombre comercial:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(e.NombreComercial, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Razón social:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(e.RazonSocial, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Telefóno:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(e.Telefono, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Correo:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(e.Correo, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Regimen jurídico:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(e.RegimenJuridico.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Rama:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(e.RamaEmpresa.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Giro:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(e.GiroEmpresa.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Domicilio:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(e.PrecapturaDomicilio.Calle + " " + e.PrecapturaDomicilio.NumeroExterior + (e.PrecapturaDomicilio.NumeroInterior != null && e.PrecapturaDomicilio.NumeroInterior != string.Empty && e.PrecapturaDomicilio.NumeroInterior != "" ? ", Interior " + e.PrecapturaDomicilio.NumeroInterior.ToString() : "") + ", " + e.PrecapturaDomicilio.ColoniaCapturada + ", " + e.PrecapturaDomicilio.Municipio.Nombre + ", " + e.PrecapturaDomicilio.Entidad.Nombre + ", CP " + e.PrecapturaDomicilio.CP + (e.PrecapturaDomicilio.ReferenciaCalles != string.Empty ? ", " + e.PrecapturaDomicilio.ReferenciaCalles : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });
                    if (e.PrecapturaRepresentante != null)
                    {
                        tbl2.AddCell(new PdfPCell(new Phrase("Representante:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                        tbl2.AddCell(new PdfPCell(new Phrase(e.PrecapturaRepresentante.Nombre + " " + e.PrecapturaRepresentante.PrimerApellido + " " + e.PrecapturaRepresentante.SegundoApellido, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });
                        if (e.PrecapturaRepresentante.Personalidad != null && e.PrecapturaRepresentante.Personalidad.PersonalidadID > 0)
                        {
                            tbl2.AddCell(new PdfPCell(new Phrase("Acredita personalidad con:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                            tbl2.AddCell(new PdfPCell(new Phrase(e.PrecapturaRepresentante.Personalidad.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });
                        }
                    }
                }
                tbl2.AddCell(new PdfPCell(new Phrase("La parte trabajadora es: ", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl2.AddCell(new PdfPCell(new Phrase(contEsTrabajador, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });
                pdf.Add(tbl2);
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));

                var tbl3 = new PdfPTable(new float[] { 15f, 35f }) { WidthPercentage = 100 };
                tbl3.AddCell(new PdfPCell(new Phrase("DATOS DEL CONFLICTO", subtitulo)) { Border = 0, Colspan = 2 });
                if (NombreUsuario != null && NombreUsuario != string.Empty && NombreUsuario != "")
                {
                    tbl3.AddCell(new PdfPCell(new Phrase("Breve narrativa:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl3.AddCell(new PdfPCell(new Phrase(s.ModoConflicto, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });
                }
                tbl3.AddCell(new PdfPCell(new Phrase("Fecha del conflicto:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase(FechaConflicto.ToString("D", CultureInfo.CreateSpecificCulture("es-MX")), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase("Tipo conflicto:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase(s.TipoConflicto.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                if (s != null && s.Excepcion != null && s.Excepcion.ExcepcionID > 0)
                {
                    tbl3.AddCell(new PdfPCell(new Phrase("Excepción", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl3.AddCell(new PdfPCell(new Phrase((s.Excepcion != null && s.Excepcion.Nombre != string.Empty ? s.Excepcion.Nombre : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    if (s != null && s.MotivoNoCompetencia != null && s.MotivoNoCompetencia != string.Empty && s.MotivoNoCompetencia != "")
                    {
                        tbl3.AddCell(new PdfPCell(new Phrase("Especifique la excepción:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                        tbl3.AddCell(new PdfPCell(new Phrase((s.MotivoNoCompetencia != string.Empty ? s.MotivoNoCompetencia : "No aplica"), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });

                    }
                }
                tbl3.AddCell(new PdfPCell(new Phrase("Rama de la fuente de trabajo:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase(r.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase("Giro de la fuente de trabajo:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase(g.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase("Describe brevemente las actividades de la empresa:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase(c.GiroObservaciones, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                pdf.Add(tbl3);
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));

                var tbl4 = new PdfPTable(new float[] { 15f, 35f }) { WidthPercentage = 100 };
                tbl4.AddCell(new PdfPCell(new Phrase(@citado + "(S):", subtitulo)) { Border = 0, Colspan = 2 });
                foreach (PrecapturaContrapartes cnt in ArrayC)
                {
                    tbl4.AddCell(new PdfPCell(new Phrase("Nombre:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    if (cnt.TipoPersona != null && cnt.TipoPersona.TipoSujetoID > 0)
                    {
                        if (cnt.TipoPersona.TipoSujetoID == 1)
                        {
                            tbl4.AddCell(new PdfPCell(new Phrase(cnt.Nombre + " " + cnt.PrimerApellido + " " + cnt.SegundoApellido, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                        }
                        else
                        {
                            tbl4.AddCell(new PdfPCell(new Phrase("Nombre comercial: " + cnt.Nombre + ", Razón social: " + cnt.RazonSocial, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                        }
                    }
                }
                tbl4.AddCell(new PdfPCell(new Phrase("Domicilio:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl4.AddCell(new PdfPCell(new Phrase(c.PrecapturaDomicilio.Calle + " " + c.PrecapturaDomicilio.NumeroExterior + (c.PrecapturaDomicilio.NumeroInterior != null && c.PrecapturaDomicilio.NumeroInterior != string.Empty && c.PrecapturaDomicilio.NumeroInterior != "" ? ", Interior " + c.PrecapturaDomicilio.NumeroInterior.ToString() : "") + ", " + c.PrecapturaDomicilio.ColoniaCapturada + ", " + c.PrecapturaDomicilio.Municipio.Nombre + ", " + c.PrecapturaDomicilio.Entidad.Nombre + ", CP " + c.PrecapturaDomicilio.CP + (c.PrecapturaDomicilio.ReferenciaCalles != string.Empty ? ", " + c.PrecapturaDomicilio.ReferenciaCalles : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });
                pdf.Add(tbl4);
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));

                if (NombreUsuario != null && NombreUsuario != string.Empty && NombreUsuario != "")
                {
                    phrase = new Phrase();
                    phrase.Add(new Chunk("Capturó: " + iniciales, parrafo));
                    parag = new Paragraph(phrase);
                    parag.SetAlignment("Left");
                    pdf.Add(parag);
                }
                else
                {
                    phrase = new Phrase();
                    phrase.Add(new Chunk("Con fundamento en lo establecido en el 684-E, Fracción I de la Ley Federal del Trabajo se hace de su conocimiento que el presente documento es una precaptura de sus datos y no constituye la presentación formal de la solicitud de conciliación ante la autoridad conciliadora, por lo que deberá de acudir presencialmente ante las instalaciones de la ", parrafo));
                    phrase.Add(new Chunk("Delegación Regional " + sede.Nombre + " del Centro de Conciliación Laboral del Estado de Guanajuato, con domicilio en " + domicilioSede, parrafoBold));
                    phrase.Add(new Chunk(", a fin de iniciar el ", parrafo));
                    phrase.Add(new Chunk("Procedimiento de Conciliación Prejudicial", parrafoSubrayado));
                    phrase.Add(new Chunk(", con la presentación en forma física de este documento conjuntamente con su identificación oficial en original, ", parrafo));
                    phrase.Add(new Chunk("de lo contrario no se interrumpirá la prescripción en términos del articulo 521, Fracción III de la Ley Federal del Trabajo.", parrafoItalic));
                    parag = new Paragraph(phrase);
                    parag.SetAlignment("JUSTIFY");
                    pdf.Add(parag);
                }
            }
            catch (Exception ex)
            {
                //return ex.Message;
            }
            if (NombreUsuario == null || NombreUsuario == string.Empty || NombreUsuario == "")
            {
                try
                {
                    Image foto = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\tramitegratuito.png"}"); //marca de agua "TRÁMITE GRATUITO"
                    foto.ScaleToFit(550, 550);
                    foto.SetAbsolutePosition(60f, 100f);
                    foto.Alignment = iTextSharp.text.Image.ALIGN_CENTER; // (Chunk.ALIGN_MIDDLE);

                    pdf.Add(foto);
                }
                catch (Exception ex)
                {
                    string msg = ex.Message; //  .printStackTrace();
                }
            }

            //return sRutaPDF;
        }
    }
}