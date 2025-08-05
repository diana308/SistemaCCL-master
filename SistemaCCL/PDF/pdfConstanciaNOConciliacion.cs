using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CCL.BusinessEntities;
using CCL.BusinessLogic;
using System.Globalization;


namespace SistemaCCL.PDF
{
    public class pdfConstanciaNOConciliacion
    {
        private static string GetNombreMes(int NumeroMes)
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

        private static string GetNombreBuzon(Solicitud Sol)
        {
            string nombreBuzon = "-";

            if (Sol != null && Sol.Solicitantes != null && Sol.Solicitantes.Count > 0)
            {
                nombreBuzon = Sol.Solicitantes[0].TipoPersonaID == 1 ? Sol.Solicitantes[0].Persona.CURP :
                              Sol.Solicitantes[0].Empresa.RFC;
            }

            return nombreBuzon;
        }

        private static string GetNombreBuzonContra(List<Contraparte> Contra)
        {
            string nombreBuzon = "-";

            if (Contra != null)
            {
                foreach (Contraparte c in Contra)
                {
                    if (c.EsFuente)
                    {
                        nombreBuzon = c.TipoPersona != null && c.TipoPersona.TipoSujetoID == 1 ?
                               (c.Persona != null && c.Persona.CURP != null ? c.Persona.CURP : string.Empty) :
                               (c.Empresa != null && c.Empresa.RFC != null ? c.Empresa.RFC : string.Empty);
                    }
                }

            }

            return nombreBuzon;
        }

        private static string GetNombreBuzonEmpleador(List<EmpleadorRepresentante> lstEmp)
        {
            string nombreBuzon = "";

            if (lstEmp != null)
            {
                nombreBuzon = "";
                foreach (EmpleadorRepresentante e in lstEmp)
                {
                    if (e.NoConcilia)
                    {
                        nombreBuzon = nombreBuzon + (!string.IsNullOrEmpty(e.UsuarioBuzon) ? e.UsuarioBuzon + ", " : "");
                    }
                }
                nombreBuzon = nombreBuzon.Substring(0, (nombreBuzon.Length > 2 ? nombreBuzon.Length - 2 : 0));

            }

            return nombreBuzon;
        }


        private readonly static string _lopsem = "";

        public static void PageConstanciaNoConciliacion(Document pdf, Solicitud Sol, Sede Se, Sala Sa, List<Contraparte> lstContra, Int16 NumCitados, DateTime FechaConflicto,
            string Asistencia, DateTime FechaHora, DateTime FechaHoraAudiencia, string Objeto, string Motivacion, Int16 TipoMotivacion, List<EmpleadorRepresentante> lstEmp, PdfWriter writer)
        {
            #region Declaracion de variables
            string NombreBuzon = GetNombreBuzon(Sol);
            string NombreBuzonContra = GetNombreBuzonContra(lstContra);
            //string QrCodeRuta = @"C:\CCLArchivos\IMG\";
            string NombreSolicitante = UtileriasBL.GetNombreSolicitanteNoConcilia(Sol.Solicitantes);     //Sol.Contrapartes
            string NombreCitado = UtileriasBL.GetNombreCitadoNoConcilia(lstContra);    // Sol.Contrapartes

            string NombreComparece = UtileriasBL.GetComparecenciaNoConcilia(lstEmp);

            string NombreNotificado = UtileriasBL.GetNotificadoNoConcilia(lstEmp);

            string DireccionNoNotificado = UtileriasBL.GetDirecccionNoConcilia(lstEmp);


            string NombreEmpleador = UtileriasBL.GetNombreEmpleador(lstEmp, lstContra);
            string NombreRepresentantes = UtileriasBL.GetNombreRepresentantes(lstEmp, lstContra);
            string NombreBuzonesEmp = GetNombreBuzonEmpleador(lstEmp);

            bool SolicitanteEsTrabajador = UtileriasBL.GetSolicitanteEsTrabajador(Sol.Solicitantes);

            string Secuencia = "1 de 1";
            //string DireccionesNoConciliacion = "";
            string OcupacionTrabajador = UtileriasBL.GetOcupacionTrabajador(Sol.Solicitantes, Sol.Contrapartes);
            string AnioActualTexto = UtileriasBL.ObtieneAnioATexto(DateTime.Now.Year).ToLower();
            string DíaActualTexto = UtileriasBL.ObtieneDiaATexto(DateTime.Now.Day);
            string CiudadSolicitante = UtileriasBL.GetCiudadSolicitante(Sol.Solicitantes);
            string EntidadSolicitante = UtileriasBL.GetEntidadSolicitante(Sol.Solicitantes);
            string DireccionSolicitante = UtileriasBL.GetDireccionSolicitante_NoConciliacion(Sol.Solicitantes);
            
            string ColoniaSolicitante = UtileriasBL.GetColoniaSolicitante(Sol.Solicitantes);
            string DireccionCitado = UtileriasBL.GetDireccionCitado_NoConciliacion(Sol.Contrapartes);
            string CiudadCitado = UtileriasBL.GetCiudadCitado(Sol.Contrapartes);
            string EntidadCitado = UtileriasBL.GetEntidadCitado(Sol.Contrapartes);
            string ColoniaCitado = UtileriasBL.GetColoniaCitado(Sol.Contrapartes);
            string Fundamentacion = UtileriasBL.GetFundamentacion_NoConciliacion(TipoMotivacion);  // recibe 1 o 2

            //string AnioActualTexto = UtileriasBL.ObtieneAnioATexto(DateTime.Now.Year).ToUpper();
            string ObjetoConciliacion = "";

            #endregion

            NumCitados = (short)((lstEmp.Count == 0) ? lstEmp.Count : lstContra.Count);

            if (lstEmp != null && lstEmp.Count > 2 && NombreRepresentantes != null && NombreRepresentantes.Length > 210)
            {
                Secuencia = "1 de 2";
            }
            //ya que el lstEmpleadores se saca de la lista de contrapartes 
            NombreCitado = NombreEmpleador;
            //NombreSolicitante = SolicitanteEsTrabajador ? NombreSolicitante : NombreEmpleador;
            NombreBuzonContra = NombreBuzonesEmp;

            /*if (!System.IO.Directory.Exists(QrCodeRuta))
            {
                System.IO.Directory.CreateDirectory(QrCodeRuta);
            }
            */
            //byte[] bQrCode = null;

            //QrCodeRuta = CCL.BusinessLogic.UtileriasBL.GenerarQRCodeConciliacion(Sol.NumeroExpediente, Sol.SolicitudID.ToString(), Sol.SedeCompetencia.Nombre, QrCodeRuta, out bQrCode, 100, 100);

            // MemoryStream ms = new MemoryStream();
            ///PdfWriter writer = PdfWriter.GetInstance(pdf, ms);
            pdf.SetPageSize(PageSize.Letter);//Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Constancia de No Conciliación");
            //pdf.Open();

            BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, true);
            iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 16f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
            iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 10f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
            iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 10f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

            BaseFont _parrafoBold = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
            iTextSharp.text.Font parrafoBold = new iTextSharp.text.Font(_parrafoBold, 9f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _detalle = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, true);
            iTextSharp.text.Font detalle = new iTextSharp.text.Font(_detalle, 12f, iTextSharp.text.Font.NORMAL, new BaseColor(255, 255, 255));

            //iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(Path.Combine("img", "logo_sg.png"));

            //Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\LOGO-CCL-ESFERA-B.png"}");
            //logo.ScaleToFit(130f, 130f);

            //Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\veda2024\veda_gto.jpg"}");
            //logo.ScaleToFit(110f, 110f);



            //var tbl = new PdfPTable(new float[] { 30, 10 }) { WidthPercentage = 100 };
            //tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT });
            //tbl.AddCell(new PdfPCell(new Phrase(" ", subtitulo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 2 });
            ////tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            //pdf.Add(tbl);
            var tbl1 = new PdfPTable(new float[] { 3, 4 }) { WidthPercentage = 55 };
            tbl1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tbl1.AddCell(new PdfPCell(new Phrase("Número de Identificación Único: ", parrafo)) { Border = 1, VerticalAlignment = Element.ALIGN_CENTER, HorizontalAlignment = Element.ALIGN_CENTER, BorderWidthTop = 1, BorderWidthLeft = 1 });
            tbl1.AddCell(new PdfPCell(new Phrase(Sol.NumeroExpediente, parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });

            int rowspan = !string.IsNullOrEmpty(NombreBuzonContra) ? 2 : 1;
            tbl1.AddCell(new PdfPCell(new Phrase("Buzón Electrónico ", parrafo))
            {
                Border = 1,
                Rowspan = rowspan,
                HorizontalAlignment = Element.ALIGN_CENTER,
                BorderWidthTop = 1,
                BorderWidthLeft = 1
            });
            tbl1.AddCell(new PdfPCell(new Phrase(NombreBuzon, parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            if (!string.IsNullOrEmpty(NombreBuzonContra))
            {
                tbl1.AddCell(new PdfPCell(new Phrase(NombreBuzonContra, parrafo))
                {
                    Border = 1,
                    HorizontalAlignment = Element.ALIGN_RIGHT,
                    BorderWidthLeft = 1,
                    BorderWidthRight = 1
                });
            };

            tbl1.AddCell(new PdfPCell(new Phrase("Número de solicitantes ", parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_CENTER, BorderWidthTop = 1, BorderWidthLeft = 1 });
            tbl1.AddCell(new PdfPCell(new Phrase("1", parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl1.AddCell(new PdfPCell(new Phrase("Número de citados ", parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_CENTER, BorderWidthTop = 1, BorderWidthLeft = 1 });
            tbl1.AddCell(new PdfPCell(new Phrase(NumCitados.ToString(), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl1.AddCell(new PdfPCell(new Phrase("Secuencia de constancia ", parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_CENTER, BorderWidthTop = 1, BorderWidthLeft = 1 });
            tbl1.AddCell(new PdfPCell(new Phrase(Secuencia, parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });

            tbl1.AddCell(new PdfPCell(new Phrase("Delegación Regional", parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_CENTER, BorderWidthTop = 1, BorderWidthLeft = 1 });
            tbl1.AddCell(new PdfPCell(new Phrase(Se.Nombre, parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl1.AddCell(new PdfPCell(new Phrase("Fecha de Emisión", parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_CENTER, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1 });
            tbl1.AddCell(new PdfPCell(new Phrase(FechaHora.Day.ToString() + " de " +
                                GetNombreMes(FechaHora.Month) + " de " +
                                FechaHora.Year.ToString(), parrafo))
            { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });

            pdf.Add(tbl1);
            pdf.Add(new Chunk("\n"));
            //pdf.Add(new Chunk("\n"));

            pdf.Add(new Paragraph("CONSTANCIA DE NO CONCILIACIÓN", subtitulo) { Alignment = Element.ALIGN_CENTER });

            //if (lstEmp != null && lstEmp.Count <= 1 && NombreRepresentantes.Length < 210)
            //{
            //    pdf.Add(new Chunk("\n"));
            //}

            var tbl2 = new PdfPTable(new float[] { 20f, 30f }) { WidthPercentage = 98 };
            //7 de enero se agrego fecha y hora como fecha de la constancia 
            tbl2.AddCell(new PdfPCell(new Phrase("Solicitante:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl2.AddCell(new PdfPCell(new Phrase(NombreSolicitante, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });


            tbl2.AddCell(new PdfPCell(new Phrase("Fecha de la Solicitud:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl2.AddCell(new PdfPCell(new Phrase(Sol.FechaHoraSolicitud.Day.ToString() + " de " +
                                GetNombreMes(Sol.FechaHoraSolicitud.Month) + " de " +
                                Sol.FechaHoraSolicitud.Year.ToString(), parrafo))
            { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });


            tbl2.AddCell(new PdfPCell(new Phrase("Autoridad conciliadora responsable:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl2.AddCell(new PdfPCell(new Phrase((Sa != null && Sa.Conciliador != null ? Sa.Conciliador.Nombre + " " + Sa.Conciliador.PrimerApellido + " " + Sa.Conciliador.SegundoApellido : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl2.AddCell(new PdfPCell(new Phrase("Objeto de la conciliación:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl2.AddCell(new PdfPCell(new Phrase(Objeto, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });

            tbl2.AddCell(new PdfPCell(new Phrase("Fecha y hora de audiencia:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl2.AddCell(new PdfPCell(new Phrase(FechaHoraAudiencia.Day.ToString() + " de " +
                                GetNombreMes(FechaHoraAudiencia.Month) + " de " +
                                FechaHoraAudiencia.Year.ToString() + " " + FechaHoraAudiencia.Hour.ToString() + ":" +
                                FechaHoraAudiencia.Minute.ToString("00") + " horas.", parrafo))
            { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });


            tbl2.AddCell(new PdfPCell(new Phrase("Fecha probable del conflicto:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl2.AddCell(new PdfPCell(new Phrase(FechaConflicto.Day.ToString() + " de " +
                                GetNombreMes(FechaConflicto.Month) + " de " +
                                FechaConflicto.Year.ToString(), parrafo))
            { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });

            pdf.Add(new Chunk("\n"));



            //tbl2.AddCell(new PdfPCell(new Phrase("Domicilio:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            //tbl2.AddCell(new PdfPCell(new Phrase(DireccionSolicitante + ", Col. " + ColoniaSolicitante + ", " + CiudadSolicitante + ", " + EntidadSolicitante, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });

            //
            string NombreCitadoN = "";
            string NombreRepreN = "";

            
             if (lstEmp != null && lstEmp.Count > 0 && !string.IsNullOrEmpty(lstEmp[0].NombreCompleto))
            {
                    foreach (EmpleadorRepresentante e in lstEmp)
                    {
                        if (e.NoConcilia)
                        {
                            NombreCitadoN = e.NombreCompleto != null ? e.NombreCompleto:"";
                            tbl2.AddCell(new PdfPCell(new Phrase("Citado:", parrafoBold)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1 });
                            tbl2.AddCell(new PdfPCell(new Phrase(NombreCitadoN, parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });

                            tbl2.AddCell(new PdfPCell(new Phrase("Compareció:", parrafoBold)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1 });
                            tbl2.AddCell(new PdfPCell(new Phrase((e.Asiste?"Si ":"No "), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });

                            if( e.RepresentanteID != 0)
                            {
                                NombreRepreN = UtileriasBL.GetNombreRepresentanteXcontraparteID(lstEmp, lstContra, e.ContraparteID);
                                tbl2.AddCell(new PdfPCell(new Phrase("Representante o apoderado legal:", parrafoBold)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1 });
                                tbl2.AddCell(new PdfPCell(new Phrase( NombreRepreN, parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                                tbl2.AddCell(new PdfPCell(new Phrase("Fue Notificado:", parrafoBold)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1 });
                                tbl2.AddCell(new PdfPCell(new Phrase(e.Notificado ? "Si " : "No ", parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                            }
                        }
                        tbl2.AddCell(new PdfPCell(new Phrase("Domicilio de la parte citada:", parrafoBold)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthBottom = 1 });
                        // Convertir el Paragraph a un Phrase antes de agregarlo a la celda



                        Phrase direccionPhrase = new Phrase();

                        foreach (Contraparte p in lstContra)
                        {
                            if (p.ContraparteID != e.ContraparteID) continue;
                            if (p?.Domicilio != null)
                            {
                                // Nombre en negrita
                                //direccionPhrase.Add(new Chunk(p.NombreCompleto + " ", parrafoBold));

                                // Dirección en fuente normal
                                string direccion = $"Dom. {p.Domicilio.Calle ?? ""} {p.Domicilio.NumeroExterior ?? ""} " +
                                                   $"{(p.Domicilio.Colonia != null ? "Col. " + p.Domicilio.Colonia + ", " : "")}" +
                                                   $"{(p.Domicilio.Municipio?.Nombre != null ? p.Domicilio.Municipio.Nombre + ", " : "")}" +
                                                   $"{p.Domicilio.Entidad?.Nombre ?? ""}";

                            direccionPhrase.Add(new Chunk(direccion , parrafo)); // Agregar dirección con fuente normal
                        }
                        }

                        // Agregar la celda con el contenido formateado
                        tbl2.AddCell(new PdfPCell(direccionPhrase)
                        {
                            Border = 1,
                            HorizontalAlignment = Element.ALIGN_LEFT,
                            BorderWidthTop = 1,
                            BorderWidthLeft = 1,
                            BorderWidthRight = 1,
                            BorderWidthBottom = 1
                        });

                    // Crear una celda vacía para separación con altura mínima
                    PdfPCell espacioCell = new PdfPCell(new Phrase(""));
                    espacioCell.Border = 0; // Sin bordes
                    espacioCell.FixedHeight = 5f; // Altura muy pequeña (ajusta según necesites)
                    espacioCell.Colspan = tbl2.NumberOfColumns; // Que abarque todas las columnas
                    tbl2.AddCell(espacioCell);
                    }
            }
            else
            {
                foreach (Contraparte e in lstContra)
                {
                        NombreCitadoN = e.NombreCompleto != null ? e.NombreCompleto : "";
                        tbl2.AddCell(new PdfPCell(new Phrase("Citado:", parrafoBold)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1 });
                        tbl2.AddCell(new PdfPCell(new Phrase(NombreCitadoN, parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });

                    tbl2.AddCell(new PdfPCell(new Phrase("Compareció:", parrafoBold)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1 });
                    if (typeof(Contraparte).GetProperty("Asiste") == null)
                    {
                        tbl2.AddCell(new PdfPCell(new Phrase("No ", parrafo)));
                    }

                    if (typeof(Contraparte).GetProperty("RepresentanteID") == null)
                    {
                            //NombreRepreN = UtileriasBL.GetNombreRepresentanteXcontraparteID(lstEmp, lstContra, e.ContraparteID);
                            //tbl2.AddCell(new PdfPCell(new Phrase("Representante o apoderado legal:", parrafoBold)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1 });
                            //tbl2.AddCell(new PdfPCell(new Phrase(NombreRepreN, parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                            //tbl2.AddCell(new PdfPCell(new Phrase("Fue Notificado:", parrafoBold)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1 });
                            //tbl2.AddCell(new PdfPCell(new Phrase(e.Notificado ? "Si " : "No ", parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    }
                    tbl2.AddCell(new PdfPCell(new Phrase("Domicilio de la parte citada:", parrafoBold)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1 });
                    // Convertir el Paragraph a un Phrase antes de agregarlo a la celda



                    Phrase direccionPhrase = new Phrase();

                    foreach (Contraparte p in lstContra)
                    {
                        if (p.ContraparteID != e.ContraparteID) continue;
                        if (p?.Domicilio != null)
                        {
                            // Nombre en negrita
                            //direccionPhrase.Add(new Chunk(p.NombreCompleto + " ", parrafoBold));

                            // Dirección en fuente normal
                            string direccion = $"Dom. {p.Domicilio.Calle ?? ""} {p.Domicilio.NumeroExterior ?? ""} " +
                                               $"{(p.Domicilio.Colonia != null ? "Col. " + p.Domicilio.Colonia + ", " : "")}" +
                                               $"{(p.Domicilio.Municipio?.Nombre != null ? p.Domicilio.Municipio.Nombre + ", " : "")}" +
                                               $"{p.Domicilio.Entidad?.Nombre ?? ""}";

                            direccionPhrase.Add(new Chunk(direccion , parrafo)); // Agregar dirección con fuente normal
                        }
                    }

                    // Agregar la celda con el contenido formateado
                    tbl2.AddCell(new PdfPCell(direccionPhrase)
                    {
                        Border = 1,
                        HorizontalAlignment = Element.ALIGN_LEFT,
                        BorderWidthTop = 1,
                        BorderWidthLeft = 1,
                        BorderWidthRight = 1
                    });


                }


            }
            /*
             
            //Antigua forma.

            tbl2.AddCell(new PdfPCell(new Phrase("Citado:", parrafoBold)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1 });
            tbl2.AddCell(new PdfPCell(new Phrase(NombreCitado, parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1 , BorderWidthRight = 1});



            tbl2.AddCell(new PdfPCell(new Phrase("Representante o apoderado legal:", parrafoBold)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1 });
            tbl2.AddCell(new PdfPCell(new Phrase(NombreRepresentantes, parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });


            tbl2.AddCell(new PdfPCell(new Phrase("Fue Notificado:", parrafoBold)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1 });
            tbl2.AddCell(new PdfPCell(new Phrase(NombreNotificado , parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });


            tbl2.AddCell(new PdfPCell(new Phrase("Domicilio de la parte citada:", parrafoBold)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1 });
            // Convertir el Paragraph a un Phrase antes de agregarlo a la celda

           

            Phrase direccionPhrase = new Phrase();

            foreach (Contraparte c in lstContra)
            {
                if (c?.Domicilio != null)
                {
                    // Nombre en negrita
                    direccionPhrase.Add(new Chunk(c.NombreCompleto + " ", parrafoBold));

                    // Dirección en fuente normal
                    string direccion = $"Dom. {c.Domicilio.Calle ?? ""} {c.Domicilio.NumeroExterior ?? ""} " +
                                       $"{(c.Domicilio.Colonia != null ? "Col. " + c.Domicilio.Colonia + ", " : "")}" +
                                       $"{(c.Domicilio.Municipio?.Nombre != null ? c.Domicilio.Municipio.Nombre + ", " : "")}" +
                                       $"{c.Domicilio.Entidad?.Nombre ?? ""}";

                    direccionPhrase.Add(new Chunk(direccion + "; ", parrafo)); // Agregar dirección con fuente normal
                }
            }

            // Agregar la celda con el contenido formateado
            tbl2.AddCell(new PdfPCell(direccionPhrase)
            {
                Border = 1,
                HorizontalAlignment = Element.ALIGN_LEFT,
                BorderWidthTop = 1,
                BorderWidthLeft = 1,
                BorderWidthRight = 1
            });
            */

            //tbl2.AddCell(new PdfPCell(direccionesPhrase) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });

            //tbl2.AddCell(new PdfPCell(new Phrase(DireccionCitado + ", Col. " + ColoniaCitado + ", " + CiudadCitado + ", " + EntidadCitado, parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });


            //tbl2.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });

            //tbl2.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });

            //7 de enero se bajo fecha de solicitud


            //tbl2.AddCell(new PdfPCell(new Phrase("Asistencia de los interesados:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            //tbl2.AddCell(new PdfPCell(new Phrase(Asistencia, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });


            //tbl2.AddCell(new PdfPCell(new Phrase("Posible prescripción de derechos:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            //tbl2.AddCell(new PdfPCell(new Phrase(Prescripcion, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl2.AddCell(new PdfPCell(new Phrase("Motivación:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthBottom = 1 });

            tbl2.AddCell(new PdfPCell(new Phrase(Motivacion, parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1, BorderWidthBottom =1 });
            //tbl2.AddCell(new PdfPCell(new Phrase("Fundamentación para el caso:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            //tbl2.AddCell(new PdfPCell(new Phrase(Fundamentacion, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });

            //7 de enero se solicita se agregue comparecencia de los solicitantes, ambos, acude solo el solicitante, ninguno
            //tbl2.AddCell(new PdfPCell(new Phrase("Comparecencia de los solicitantes:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            //tbl2.AddCell(new PdfPCell(new Phrase("", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            //tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });

            tbl2.AddCell(new PdfPCell(new Phrase("Fundamentación:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1 , BorderWidthBottom=1});

            tbl2.AddCell(new PdfPCell(new Phrase(Fundamentacion, parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1, BorderWidthBottom = 1 });

            pdf.Add(tbl2);
            //pdf.Add(new Chunk("\n"));
            //pdf.Add(new Paragraph("Fundamentación: ", parrafoBold) { Alignment = Element.ALIGN_JUSTIFIED });
            //pdf.Add(new Paragraph(Fundamentacion, parrafo) { Alignment = Element.ALIGN_JUSTIFIED });

            //pdf.Add(new Paragraph("Motivación: Falta de acuerdo entre los interesados para negociar las prestaciones que derivan de la recisión del contrato del trabajo.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            //pdf.Add(new Chunk("\n"));
            //pdf.Add(new Paragraph("Se deja a salvo los derechos de las partes para solicitar una nueva fecha de audiencia en Términos del Artículo 684-E Fracción VIII último párrafo de la Ley Federal del Trabajo.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("De conformidad con los principios constitucionales de legalidad, imparcialidad, confiabilidad, eficacia, objetividad, profesionalismo, transparencia y publicidad, se expide la CONSTANCIA DE NO CONCILIACIÓN, dejando a salvo los derechos del interesado para ejercer las acciones respectivas ante el Tribunal laboral competente. Doy fe.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });

            //pdf.Add(new Paragraph("Finalmente, se dejan a salvo los derechos de los interesados para ejercer las acciones respectivas ante el Tribunal Laboral competente, en términos de los artículos 123, apartado A, fracción XX primer párrafo, de la Constitución Política de los Estados Unidos Mexicanos, 521, fracción III, 870 Bis, de la Ley Federal del Trabajo. Doy fe.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            if (FechaHora.Year == 2022)
            {
                pdf.Add(new Paragraph(Se.Nombre + ", Guanajuato; a " + DíaActualTexto + " de " +
                                GetNombreMes(FechaHora.Month) + " de " +
                                AnioActualTexto + ", \"2022, Año del Festival Internacional Cervantino 50 años de diálogo cultural.\"", parrafo)
                { Alignment = Element.ALIGN_JUSTIFIED });
            }
            if (DateTime.Now.Year == 2023 || DateTime.Now.Year == 2024)
            {
                pdf.Add(new Paragraph(Se.Nombre + ", Guanajuato; a " + DíaActualTexto.ToLower() + " de " +
                                UtileriasBL.GetNombreMes(DateTime.Now.Month).ToLower() + " de " +
                                AnioActualTexto.ToLower(), parrafo) //+ ", \"2024, 200 años de Grandeza: Guanajuato como Entidad Federativa, Libre y Soberana.\""
                { Alignment = Element.ALIGN_JUSTIFIED });
            }
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph((Sa != null && Sa.Conciliador != null && Sa.Conciliador.Nombre != null ? "LIC. " + Sa.Conciliador.Nombre + " " + Sa.Conciliador.PrimerApellido + " " + Sa.Conciliador.SegundoApellido : ""), parrafo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Paragraph("AUTORIDAD CONCILIADORA", parrafo) { Alignment = Element.ALIGN_CENTER });


            //Image qr = Image.GetInstance(QrCodeRuta);
            //qr.ScaleToFit(100f, 100f);

            //var tblQr = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            //tblQr.AddCell(new PdfPCell(qr) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            //pdf.Add(tblQr);

            //writer.Close();
            //pdf.Close();
        }

    }
}
