using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CCL.BusinessEntities;
using CCL.BusinessLogic;
using System.Collections.Generic;

namespace SistemaCCL.PDF
{
    public class pdfSolicitudConciliacionAcuse
    {
        public string sMensaje { get; set; }
        public string sRutaPDF { get; set; }
        public static void acuse(Document pdf, Persona p, Empresa e, Solicitud s, List<Contraparte> ArrayC, RamaEmpresa r, GiroEmpresa g,
             Sede sede)
        {
            try
            {
                string domicilioSede = "";
                string contraparte = "";
                string telefono = p != null ? p.TelefonoCel : e != null ? e.Telefono : "";
                string correo = p != null ? p.Correo : e != null ? e.Correo : "";
                string contEsTrabajador = s != null && s.Solicitantes != null && s.Solicitantes.Count > 0 && s.Solicitantes[0] != null && s.Solicitantes[0].EsEmpleado == 0 ? "LA CONTRAPARTE" : "EL SOLICITANTE"; // s.EsTrabajador == true ? "EL SOLICITANTE" : "LA CONTRAPARTE";

                if (sede != null && sede.Domicilio != null)
                {
                    domicilioSede = sede.Domicilio.Calle + " " + sede.Domicilio.NumeroExterior + ", " + sede.Domicilio.Colonia + ", " + sede.Nombre + ", " + "Guanajuato, C.P." + sede.Domicilio.CP;
                }
                foreach (Contraparte con in ArrayC)
                {
                    contraparte = contraparte + (con.TipoPersona.TipoSujetoID == 1 ? con.Nombre + " " + con.PrimerApellido + " " +
                                                          (con.SegundoApellido != null ? con.SegundoApellido : "") :
                                                           con.RazonSocial) + " | ";

                }
                contraparte = contraparte.Remove(contraparte.Length - 2);
                string nacionalidad = p != null && p.Nacionalidad != null && p.Nacionalidad.NacionalidadID != 10 ? p.Nacionalidad.Nombre : p.NombreNacionalidad;

                string QrCodeRuta = @"C:\CCLArchivos\IMG\";
                if (!System.IO.Directory.Exists(QrCodeRuta))
                {
                    System.IO.Directory.CreateDirectory(QrCodeRuta);
                }

                byte[] bQrCode = null;
                QrCodeRuta = CCL.BusinessLogic.UtileriasBL.GenerarQRCodeEnLinea(s.NumeroExpediente, s.SolicitudID.ToString(), s.SedeCompetencia.Nombre, QrCodeRuta, out bQrCode, 100, 100);

                // Le colocamos el título y el autor
                // **Nota: Esto no será visible en el documento
                pdf.SetPageSize(PageSize.Letter);//Tamaño de página
                pdf.AddAuthor("Centro de Conciliación Laboral");
                pdf.AddTitle("Acuse de solicitud");
                //pdf.SetMargins(40f, 40f, 40f, 40f);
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

                //iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(Path.Combine("img", "logo_sg.png"));

                //Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\LOGO-CCL-ESFERA-B.png"}");
                //logo.ScaleToFit(100f, 100f);

                //Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\veda2024\veda_gto.jpg"}");
                //logo.ScaleToFit(110f, 110f);
                //Image qr = Image.GetInstance(QrCodeRuta);
                //qr.ScaleToFit(70f, 70f);

                //var tbl = new PdfPTable(new float[] { 1, 3, 1 }) { WidthPercentage = 100 };
                //tbl.AddCell(new PdfPCell(logo) { Border = 0, Rowspan = 4, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT });
                //tbl.AddCell(new PdfPCell(new Phrase("SOLICITUD DE CONCILIACIÓN LABORAL", detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
                //tbl.AddCell(new PdfPCell(qr) { Border = 0, Rowspan = 4, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_RIGHT });
                //tbl.AddCell(new PdfPCell(new Phrase(s.NumeroExpediente, detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
                //tbl.AddCell(new PdfPCell(new Phrase("SOLICITANTE: " + s.Solicitante, detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
                //tbl.AddCell(new PdfPCell(new Phrase("CONTRAPARTES: " + contraparte, detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
                var phrase = new Phrase();
                Paragraph parag = new Paragraph(phrase);

                //pdf.Add(tbl);

                pdf.Add(new Chunk("\n"));
                //pdf.Add(new Chunk("\n"));
                phrase = new Phrase();
                phrase.Add(new Chunk("", parrafo));
                parag = new Paragraph(phrase);
                pdf.Add(parag);

                pdf.Add(new Chunk("\n"));
                phrase = new Phrase();
                phrase.Add(new Chunk("Delegación Regional " + sede.Nombre + " del Centro de Conciliación Laboral del Estado de Guanajuato:", parrafo));
                parag = new Paragraph(phrase);
                pdf.Add(parag);
                //pdf.Add(new Chunk("\n"));
                phrase = new Phrase();
                phrase.Add(new Chunk("Presente: ", detalle));
                parag = new Paragraph(phrase);
                pdf.Add(parag);
                pdf.Add(new Chunk("\n"));

                phrase = new Phrase();
                phrase.Add(new Chunk("El que suscribe " + s.Solicitante + ", con fundamento en los artículos 684 - A, 684 - B y 684 - C de la Ley Federal del Trabajo, " +
                       " realizo de manera formal la presente solicitud con el objeto de iniciar el procedimiento de conciliación prejudicial establecido dentro del Título Trece Bis," +
                       " Capítulo I Del Procedimiento de Conciliación Prejudicial, de la Ley Federal del Trabajo vigente, proporcionado como datos del suscrito solicitante," +
                       " así como del conflicto y de la persona que deseo sea citada los siguientes:", parrafo));
                parag = new Paragraph(phrase);
                parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
                pdf.Add(parag);
                pdf.Add(new Chunk("\n"));

                //   


                var tbl2 = new PdfPTable(new float[] { 20f, 30f }) { WidthPercentage = 100 };
                if (p != null && p.Nombre != string.Empty && p.Nombre != "" && p.Nombre != null)
                {
                    tbl2.AddCell(new PdfPCell(new Phrase("SOLICITANTE", subtitulo)) { Border = 0, Colspan = 2 });
                    tbl2.AddCell(new PdfPCell(new Phrase("CURP:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(p.CURP, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Nombre:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase((s.Solicitante != null ? s.Solicitante : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    //tbl2.AddCell(new PdfPCell(new Phrase("Sexo:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    //tbl2.AddCell(new PdfPCell(new Phrase("", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });  //(p.Genero != null && p.Genero.Nombre ? p.Genero.Nombre : "")
                    tbl2.AddCell(new PdfPCell(new Phrase("Telefóno:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase((p.TelefonoCel != null ? p.TelefonoCel : string.Empty), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Correo:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase((p.Correo != null ? p.Correo : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Escolaridad:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase((p.Escolaridad != null && p.Escolaridad.Nombre != null ? p.Escolaridad.Nombre : String.Empty), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Nacionalidad:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(nacionalidad, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Estado civil:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(p.EstadoCivil != null && p.EstadoCivil.Nombre != null ? p.EstadoCivil.Nombre : String.Empty, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Grupo vulnerable:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(p != null && p.GrupoVulnerable != null && p.GrupoVulnerable.GrupoVulnerableID > 0 ? p.GrupoVulnerable.Nombre : "No aplica", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Cargo que ocupaba:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase((p.NombreOcupacion != null ? p.NombreOcupacion : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Tipo de documento con el que se identificará:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase((p.TipoIdentificacion != null && p.TipoIdentificacion.Nombre != null ? p.TipoIdentificacion.Nombre : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Número de identificación:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase((p.NumeroIdentificacion != null ? p.NumeroIdentificacion : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Domicilio:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });

                    string dom = "";
                    try
                    {
                        dom = (s.Solicitantes[0].Domicilio != null && s.Solicitantes[0].Domicilio.Calle != null ? s.Solicitantes[0].Domicilio.Calle : "" + " ") +
                              (s.Solicitantes[0].Domicilio != null && s.Solicitantes[0].Domicilio.NumeroExterior != null ? s.Solicitantes[0].Domicilio.NumeroExterior : "") +
                              (s.Solicitantes[0].Domicilio != null && !string.IsNullOrEmpty(s.Solicitantes[0].Domicilio.NumeroInterior) ? ", Interior " + s.Solicitantes[0].Domicilio.NumeroInterior.ToString() : "") + ", " +
                              (s.Solicitantes[0].Domicilio != null && s.Solicitantes[0].Domicilio.ColoniaCapturada != null ? s.Solicitantes[0].Domicilio.ColoniaCapturada + ", " : "") +
                        (s.Solicitantes[0].Domicilio != null && s.Solicitantes[0].Domicilio.Municipio != null && s.Solicitantes[0].Domicilio.Municipio.Nombre != null ? s.Solicitantes[0].Domicilio.Municipio.Nombre + ", " : "") +
                        (s.Solicitantes[0].Domicilio != null && s.Solicitantes[0].Domicilio.Entidad != null && s.Solicitantes[0].Domicilio.Entidad.Nombre != null ? s.Solicitantes[0].Domicilio.Entidad.Nombre : "") + ", CP " +
                        (s.Solicitantes[0].Domicilio != null && s.Solicitantes[0].Domicilio.CP != null ? s.Solicitantes[0].Domicilio.CP : "") +
                        (s.Solicitantes[0].Domicilio != null && !string.IsNullOrEmpty(s.Solicitantes[0].Domicilio.ReferenciaCalles) ? ", " + s.Solicitantes[0].Domicilio.ReferenciaCalles : "");
                    }
                    catch { }

                    tbl2.AddCell(new PdfPCell(new Phrase(dom, parrafo))
                    { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });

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
                    tbl2.AddCell(new PdfPCell(new Phrase(e.RegimenJuridico != null && e.RegimenJuridico.Nombre != null ? e.RegimenJuridico.Nombre : "", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Rama:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(e.RamaEmpresa != null && e.RamaEmpresa.Nombre != null ? e.RamaEmpresa.Nombre : "", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Giro:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase(e.GiroEmpresa != null && e.GiroEmpresa.Nombre != null ? e.GiroEmpresa.Nombre : "", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl2.AddCell(new PdfPCell(new Phrase("Domicilio:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    e.Domicilio = s.Solicitantes[0].Domicilio;

                    tbl2.AddCell(new PdfPCell(new Phrase(
                        (e.Domicilio != null && e.Domicilio.Calle != null ? e.Domicilio.Calle : "") + " " +
                        (e.Domicilio != null && !string.IsNullOrEmpty(e.Domicilio.NumeroExterior) ? e.Domicilio.NumeroExterior : "") +
                        (e.Domicilio != null && !string.IsNullOrEmpty(e.Domicilio.NumeroInterior) ? ", Interior " + e.Domicilio.NumeroInterior.ToString() : "") + ", " +
                        (e.Domicilio != null && !string.IsNullOrEmpty(e.Domicilio.ColoniaCapturada) ? e.Domicilio.ColoniaCapturada : "") + ", " +
                        (e.Domicilio != null && e.Domicilio.Municipio != null && !string.IsNullOrEmpty(e.Domicilio.Municipio.Nombre) ? e.Domicilio.Municipio.Nombre : "") + ", " +
                        (e.Domicilio != null && e.Domicilio.Entidad != null && !string.IsNullOrEmpty(e.Domicilio.Entidad.Nombre) ? e.Domicilio.Entidad.Nombre : "") + ", CP " +
                        (e.Domicilio != null && e.Domicilio.CP != null ? e.Domicilio.CP : "") +
                        (e.Domicilio != null && !string.IsNullOrEmpty(e.Domicilio.ReferenciaCalles) ? ", " + e.Domicilio.ReferenciaCalles : "")
                        , parrafo))
                    { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });
                    if (e.Representante != null)
                    {
                        tbl2.AddCell(new PdfPCell(new Phrase("Representante:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                        tbl2.AddCell(new PdfPCell(new Phrase(e.Representante.Nombre + " " + e.Representante.PrimerApellido + " " + e.Representante.SegundoApellido, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });
                        if (e.Representante.Personalidad != null && e.Representante.Personalidad.PersonalidadID > 0)
                        {
                            tbl2.AddCell(new PdfPCell(new Phrase("Acredita personalidad con:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                            tbl2.AddCell(new PdfPCell(new Phrase(e.Representante.Personalidad != null && e.Representante.Personalidad.Nombre != null ? e.Representante.Personalidad.Nombre : "", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });
                        }
                    }
                }

                tbl2.AddCell(new PdfPCell(new Phrase("La parte trabajadora es: ", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl2.AddCell(new PdfPCell(new Phrase(contEsTrabajador, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });


                pdf.Add(tbl2);
                pdf.Add(new Chunk("\n"));
                //pdf.Add(new Chunk("\n"));
                phrase = new Phrase();
                phrase.Add(new Chunk("", parrafo));
                parag = new Paragraph(phrase);
                pdf.Add(parag);

                var tbl3 = new PdfPTable(new float[] { 20f, 30f }) { WidthPercentage = 100 };
                tbl3.AddCell(new PdfPCell(new Phrase("DATOS DEL CONFLICTO", subtitulo)) { Border = 0, Colspan = 2 });
                tbl3.AddCell(new PdfPCell(new Phrase("Breve narrativa:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase((s.ModoConflicto != null ? s.ModoConflicto : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });
                tbl3.AddCell(new PdfPCell(new Phrase("Fecha del conflicto:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase(s.FechaConflicto.ToString(), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase("Tipo conflicto:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase(s.TipoConflicto != null && s.TipoConflicto.Nombre != null ? s.TipoConflicto.Nombre : String.Empty, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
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
                tbl3.AddCell(new PdfPCell(new Phrase((r != null && r.Nombre != null ? r.Nombre : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase("Giro de la fuente de trabajo:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase((g != null && g.Nombre != null ? g.Nombre : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                //tbl3.AddCell(new PdfPCell(new Phrase("Describe brevemente las actividades de la empresa:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                //tbl3.AddCell(new PdfPCell(new Phrase(r. GiroObservaciones, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });

                pdf.Add(tbl3);
                pdf.Add(new Chunk("\n"));
                //pdf.Add(new Chunk("\n"));
                phrase = new Phrase();
                phrase.Add(new Chunk("", parrafo));
                parag = new Paragraph(phrase);
                pdf.Add(parag);

                var tbl4 = new PdfPTable(new float[] { 20f, 30f }) { WidthPercentage = 100 };
                tbl4.AddCell(new PdfPCell(new Phrase("CONTRAPARTE", subtitulo)) { Border = 0, Colspan = 2 });
                foreach (Contraparte cnt in ArrayC)
                {
                    string citado = "";
                    if (cnt.TipoPersona.TipoSujetoID == 1)
                    {
                        citado = (cnt.Nombre != null ? cnt.Nombre + " " : "") + (cnt.PrimerApellido != null ? cnt.PrimerApellido + " " : "") + (cnt.SegundoApellido != null ? cnt.SegundoApellido : "");
                    }
                    else
                    {
                        citado = (cnt.RazonSocial != null ? cnt.RazonSocial : "");
                    }

                    tbl4.AddCell(new PdfPCell(new Phrase("Nombre:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                    tbl4.AddCell(new PdfPCell(new Phrase(citado, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });

                    try
                    {
                        tbl4.AddCell(new PdfPCell(new Phrase("Domicilio:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                        tbl4.AddCell(new PdfPCell(new Phrase(cnt.Domicilio.Calle + " " + cnt.Domicilio.NumeroExterior + (cnt.Domicilio.NumeroInterior != null &&
                            cnt.Domicilio.NumeroInterior != string.Empty && cnt.Domicilio.NumeroInterior != "" ? ", Interior " + cnt.Domicilio.NumeroInterior.ToString() : "") + ", " +
                            cnt.Domicilio.ColoniaCapturada + ", " + cnt.Domicilio.Municipio.Nombre + ", " + cnt.Domicilio.Entidad.Nombre + ", CP " +
                            cnt.Domicilio.CP + (cnt.Domicilio.ReferenciaCalles != string.Empty ? ", " + cnt.Domicilio.ReferenciaCalles : ""), parrafo))
                        { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });

                    }
                    catch (Exception ex) { }

                }
                //try
                //{
                //    tbl4.AddCell(new PdfPCell(new Phrase("Domicilio:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                //    tbl4.AddCell(new PdfPCell(new Phrase(ArrayC[0].Domicilio.Calle + " " + ArrayC[0].Domicilio.NumeroExterior + (ArrayC[0].Domicilio.NumeroInterior != null &&
                //        ArrayC[0].Domicilio.NumeroInterior != string.Empty && ArrayC[0].Domicilio.NumeroInterior != "" ? ", Interior " + ArrayC[0].Domicilio.NumeroInterior.ToString() : "") + ", " +
                //        ArrayC[0].Domicilio.ColoniaCapturada + ", " + ArrayC[0].Domicilio.Municipio.Nombre + ", " + ArrayC[0].Domicilio.Entidad.Nombre + ", CP " +
                //        ArrayC[0].Domicilio.CP + (ArrayC[0].Domicilio.ReferenciaCalles != string.Empty ? ", " + ArrayC[0].Domicilio.ReferenciaCalles : ""), parrafo))
                //    { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });

                //}
                //catch (Exception ex) { }

                pdf.Add(tbl4);
                //pdf.Add(new Chunk("\n"));
                //pdf.Add(new Chunk("\n"));
                //phrase = new Phrase();
                //phrase.Add(new Chunk("", parrafo));
                //parag = new Paragraph(phrase);
                //pdf.Add(parag);

                //phrase = new Phrase();
                //phrase.Add(new Chunk("Para dar seguimiento a su trámite debe presentarse al Centro de Conciliación Laboral Sede " + sede.Nombre + ", ubicado en " + domicilioSede, parrafoBold));

                //parag = new Paragraph(phrase);
                //parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
                //pdf.Add(parag);
                //pdf.Add(new Chunk("\n"));

                //phrase = new Phrase();
                //phrase.Add(new Chunk("Conforme al artículo 735 de la Ley Federal del Trabajo tiene tres (3) días hábiles a partir de este momento para ratificar la solicitud, deberá presentar su identificación oficial.", parrafoBold));

                //parag = new Paragraph(phrase);
                //parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
                //pdf.Add(parag);
                //pdf.Add(new Chunk("\n"));

                //phrase = new Phrase();
                //phrase.Add(new Chunk("ESTA NO ES UNA SOLICITUD DE CONCILIACIÓN LABORAL", parrafoBold));
                //parag = new Paragraph(phrase);
                //parag.SetAlignment("Center");
                //pdf.Add(parag);
                //pdf.Add(new Chunk("\n"));


                pdf.Add(new Chunk("\n"));
                pdf.Add(new Paragraph("______________________________", parrafo) { Alignment = Element.ALIGN_CENTER });
                pdf.Add(new Paragraph(s.Solicitante, parrafo) { Alignment = Element.ALIGN_CENTER });
            }
            catch (Exception ex)
            {
                //return ex.Message;
            }
            //return sRutaPDF;
        }

    }
}

