using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CCL.BusinessEntities;
using CCL.BusinessLogic;
using System.Globalization;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Drawing;

//Entrega el Notificador
namespace SistemaCCL.PDF
{
    public class pdfCitatorioInterposita_2
    {
        private static string ObtieneNombreMes(int NumeroMes)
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

        private static string ObtieneAnioATexto(int Anio)
        {
            try
            {
                switch (Anio)
                {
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
                }

                return " - ";
            }
            catch
            {
                return " na ";
            }
        }

        private static string ObtieneDiaDeLaSemana(int numdia)
        {
            string nombre = "";

            switch (numdia)
            {
                case 0:
                    nombre = "Domingo";
                    break;
                case 1:
                    nombre = "Lunes";
                    break;
                case 2:
                    nombre = "Martes";
                    break;
                case 3:
                    nombre = "Miércoles";
                    break;
                case 4:
                    nombre = "Jueves";
                    break;
                case 5:
                    nombre = "Viernes";
                    break;
                case 6:
                    nombre = "Sábado";
                    break;
            }

            return nombre;
        }

        private static string ObtieneFraccion(int sedeid)
        {
            string fraccion = "";

            switch (sedeid)
            {
                case 1:
                    fraccion = "IV";
                    break;
                case 2:
                    fraccion = "II";
                    break;
                case 3:
                    fraccion = "III";
                    break;
                case 4:
                    fraccion = "I";
                    break;
                default:
                    fraccion = "(I, II, III o IV  dependiendo de la circunscripción territorial)";
                    break;
            }

            return fraccion;
        }

        private static string ObtieneDomicilioContra(Contraparte C, bool PrimerAviso)
        {
            string domiciliocontra = string.Empty;

            if (C.Domicilio != null && PrimerAviso)
            {
                domiciliocontra = (C.Domicilio.Calle != null ? C.Domicilio.Calle + " " : "") +
                                  (C.Domicilio.NumeroExterior != null ? C.Domicilio.NumeroExterior + " " : "") +
                                  (!string.IsNullOrEmpty(C.Domicilio.NumeroInterior) && C.Domicilio.NumeroInterior.Trim() != string.Empty ? "No. Int. " + C.Domicilio.NumeroInterior + " " : "") +
                                  (C.Domicilio.Colonia != null ? C.Domicilio.Colonia + " " : "") +
                                  (C.Domicilio.CP != null ? C.Domicilio.CP + " " : "") +
                                  (C.Domicilio.Municipio != null && C.Domicilio.Municipio.Nombre != null ? C.Domicilio.Municipio.Nombre : "");
            }

            return domiciliocontra;

        }

        private static string ObtieneNombreConciliador(Sala Sa)
        {
            string Nombre = string.Empty;

            if (Sa != null && Sa.Conciliador != null)
            {
                Nombre = (Sa.Conciliador.Nombre != null ? Sa.Conciliador.Nombre + " " : "") +
                                  (Sa.Conciliador.PrimerApellido != null ? Sa.Conciliador.PrimerApellido + " " : "") +
                                  (Sa.Conciliador.SegundoApellido != null ? Sa.Conciliador.SegundoApellido : "");
            }

            return Nombre;

        }



        private static string ObtieneNombreConciliadorXCon(CCL.Core.BusinessEntities.Conciliador Con)
        {
            string Nombre = string.Empty;

            if (Con != null && Con.Nombre != null)
            {
                Nombre = Con.Nombre + " " +
                                  (Con.PrimerApellido != null ? Con.PrimerApellido + " " : "") +
                                  (Con.SegundoApellido != null ? Con.SegundoApellido : "");
            }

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
                    break;
                }

            }

            return SolicitanteEsTrabajador;
        }

        private static BaseFont ConvertFont2BaseFont(System.Drawing.Font _font)
        {
            var fontFolderPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);

            if (!FontFactory.IsRegistered(_font.Name)) FontFactory.RegisterDirectory(fontFolderPath);
            BaseFont baseFont = FontFactory.GetFont(_font.Name, _font.Size, ConvertFontStyle(_font.Style)).BaseFont;
            return baseFont;
        }

        private static int ConvertFontStyle(FontStyle _fontStyle)
        {
            int style = -1;

            if ((_fontStyle & FontStyle.Regular) != 0)
            {
                style |= iTextSharp.text.Font.NORMAL;
            }
            if ((_fontStyle & FontStyle.Bold) != 0)
            {
                style |= iTextSharp.text.Font.BOLD;
            }
            if ((_fontStyle & FontStyle.Italic) != 0)
            {
                style |= iTextSharp.text.Font.ITALIC;
            }
            if ((_fontStyle & FontStyle.Underline) != 0)
            {
                style |= iTextSharp.text.Font.UNDERLINE;
            }
            if ((_fontStyle & FontStyle.Strikeout) != 0)
            {
                style |= iTextSharp.text.Font.STRIKETHRU;
            }
            return style;
        }


        public static void PageFonts(Document pdf, PdfWriter writer, Audiencia A, Notificacion N, Solicitud S, Sede Se, Sala Sa, string NombreRepresentante, CCL.Core.BusinessEntities.Conciliador Concilia, Usuario UsuCaptura)
        {
            // MemoryStream ms = new MemoryStream();
            ///PdfWriter writer = PdfWriter.GetInstance(pdf, ms);

            string AnioActualTexto = UtileriasBL.ObtieneAnioATexto(DateTime.Now.Year).ToLower();
            string DíaActualTexto = UtileriasBL.ObtieneDiaATexto(DateTime.Now.Day);
            string NombreSolicitante = "";
            string NombreContraparte = "";
            string DomicilioContra = "";
            string DomicilioSede = "";
            string NombreConciliador = "";
            bool SolEsTrabajador = GetSolicitanteEsTrabajador((S != null && S.Solicitantes != null ? S.Solicitantes : new List<Solicitante>()));
            string iniciales = UsuCaptura != null ? UsuCaptura.Iniciales : string.Empty;
            //string NombreUsuario = string.Empty;

            //NombreUsuario = S!=null && S.Usuario != null ? S.Usuario.NombreCompleto : "";

            pdf.SetPageSize(PageSize.Letter); //Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Citatorio");
            //pdf.Open();

            string SegundoApellido = (N.Persona != null && N.Persona.SegundoApellido != null ? N.Persona.SegundoApellido : "");
            string NombreCitado = (N.TipoDestinatario.TipoSujetoID == (int)DBTipoPersona.FISICA ?
                                (N.Persona != null && N.Persona.Nombre != null) ? N.Persona.Nombre + " " + N.Persona.PrimerApellido + " " : "" + SegundoApellido :
                                (N.Empresa != null && N.Empresa.RazonSocial != null) ? N.Empresa.RazonSocial : "");
            //string IDCitado = (N.DestinatarioID.ToString());

            //Nombre relacionado es el nombre de la segunda parte en la conciliación, ya sea solicitante o contraparte
            string NombreRelacionado = "";

            if (Concilia != null)
            {
                NombreConciliador = ObtieneNombreConciliadorXCon(Concilia);
            }
            else
            {
                NombreConciliador = ObtieneNombreConciliador(Sa);
            }


            DomicilioSede = UtileriasBL.ObtieneDomicilioSede(Se);

            if (S.Solicitantes != null && S.Contrapartes != null)
            {
                bool Existe = false;

                foreach (Solicitante soli in S.Solicitantes) //A.Solicitud.Solicitantes
                {
                    string SegApellido = (soli.Persona.SegundoApellido != null ? soli.Persona.SegundoApellido : "");
                    string PriApellido = (soli.Persona.PrimerApellido != null ? soli.Persona.PrimerApellido : "");
                    string nom = (soli.Persona != null ? soli.Persona.Nombre : "");
                    string nombre = (soli.TipoPersonaID == (int)DBTipoPersona.FISICA ?
                                nom + " " + PriApellido + " " + SegApellido :
                                soli.Empresa != null ? soli.Empresa.RazonSocial : "");

                    NombreRelacionado = NombreRelacionado + nombre.Trim() + ", ";

                    //Si el ID del Citado es igual al ID del Solicitante, para obtener su VS (contra)
                    if (NombreCitado == nombre.Trim())
                        Existe = true;

                }


                NombreSolicitante = (NombreRelacionado.Length > 2 ? NombreRelacionado.Substring(0, NombreRelacionado.Length - 2) : NombreRelacionado);

                NombreRelacionado = "  ";
                //Nombre Contraparte
                foreach (Contraparte contra in S.Contrapartes) //A.Solicitud.Solicitantes
                {
                    string nombre = (contra.TipoPersona.TipoSujetoID == (int)DBTipoPersona.FISICA ?
                                contra.Nombre != null ? contra.Nombre + " " + (contra.PrimerApellido != null ? contra.PrimerApellido + " " : "") +
                                (contra.SegundoApellido != null ? contra.SegundoApellido : "") : "" :
                                contra.RazonSocial != null ? contra.RazonSocial : "");

                    if (nombre != null && nombre == string.Empty)
                    {
                        nombre = (contra != null && contra.Nombre != null ? contra.Nombre + " " : string.Empty) +
                                 (contra != null && contra.PrimerApellido != null ? contra.PrimerApellido + " " : string.Empty) +
                                 (contra != null && contra.SegundoApellido != null ? contra.SegundoApellido : string.Empty);

                    }
                    //string IDContra = (contra.TipoPersona.TipoSujetoID == (int)DBTipoPersona.PERSONA_FISICA ?
                    //            contra.Persona != null ? contra.Persona.PersonaID.ToString() : "" :
                    //            contra.Empresa != null ? contra.Empresa.EmpresaID.ToString() : "");

                    DomicilioContra = ObtieneDomicilioContra(contra, true);

                    if (nombre != null)
                    {
                        NombreRelacionado = NombreRelacionado + nombre.Trim() + ", ";
                        if (NombreCitado == nombre.Trim())
                            Existe = true;
                    }
                }

                NombreContraparte = (NombreRelacionado.Length > 2 ? NombreRelacionado.Substring(0, NombreRelacionado.Length - 2) : NombreRelacionado);

                if (Existe)  //si existe el id en solicitante se borra  y se busca el nombre relacionado en contraparte
                {
                    NombreRelacionado = NombreContraparte;

                }
                if (NombreRelacionado.Length > 2)
                {
                    NombreRelacionado = NombreRelacionado.Substring(0, NombreRelacionado.Length - 2);
                }

            }

            //Iniciales del usuario
            //try
            //{
            //    if (NombreUsuario != null && NombreUsuario != string.Empty && NombreUsuario != "")
            //    {
            //        iniciales = string.Empty;
            //        var datos = (from inic in NombreUsuario.Split(' ') where Char.IsUpper(Convert.ToChar(inic.Substring(0, 1))) select inic.Substring(0, 1));
            //        foreach (string inic in datos)
            //        {
            //            iniciales += inic != string.Empty && inic != null && inic != "" ? inic : "";
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //}

            System.DateTime FechaNoti = (N != null && N.FechaNotificacion.Year > 2020 ? N.FechaNotificacion : System.DateTime.Now);
            string NumExpediente = (S != null && S.NumeroExpediente != null ? S.NumeroExpediente : "-");
            string Sede = (S != null && S.SedeCompetencia != null && S.SedeCompetencia.Nombre != null ? S.SedeCompetencia.Nombre : " - ");
            System.DateTime FechaAudiencia = (A != null ? A.AudienciaInicio : System.DateTime.Now);

            System.DateTime FechaAudManual = (A != null ? A.FechaAudManual : System.DateTime.Now);

            BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, false);
            iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 16f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
            iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 14f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
            iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 9f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

            BaseFont _detalle = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
            iTextSharp.text.Font detalle = new iTextSharp.text.Font(_detalle, 10f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            ////iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(Path.Combine("img", "logo_sg.png"));

            //iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\LOGO-CCL-ESFERA-B.png"}");
            //logo.ScaleToFit(100f, 100f);

            //iTextSharp.text.Image logoCCL = iTextSharp.text.Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\LOGOTIPO-CCL-OFICIAL.png"}");
            //logoCCL.ScaleToFit(110f, 110f);

            //var tbl = new PdfPTable(new float[] { 10f, 50f, 40f }) { WidthPercentage = 100 };
            //tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            //tbl.AddCell(new PdfPCell(new Phrase(" ", subtitulo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            //tbl.AddCell(new PdfPCell(logoCCL) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });

            ////var tbl = new PdfPTable(new float[] { 50f, 50f }) { WidthPercentage = 100 };
            ////tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT });
            ////tbl.AddCell(new PdfPCell(new Phrase(" ")) { Border = 0 });
            ////tbl.AddCell(new PdfPCell(new Phrase("", subtitulo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 2, BorderWidthBottom = 1f });
            //pdf.Add(tbl);

            pdf.Add(new Paragraph("DELEGACIÓN REGIONAL " + Sede, detalle) { Alignment = Element.ALIGN_RIGHT });
            pdf.Add(new Paragraph("NÚMERO DE IDENTIFICACIÓN ÚNICO: " + NumExpediente, detalle) { Alignment = Element.ALIGN_RIGHT });
            pdf.Add(new Paragraph("SOLICITANTE: " + NombreSolicitante, detalle) { Alignment = Element.ALIGN_RIGHT });
            pdf.Add(new Paragraph("CITADO: " + NombreContraparte, detalle) { Alignment = Element.ALIGN_RIGHT });
            //pdf.Add(new Chunk("\n"));

            pdf.Add(new Paragraph(Sede + ", Guanajuato a " + FechaNoti.Day.ToString() + " días del mes de " + ObtieneNombreMes(FechaNoti.Month) + " del año " +
                FechaNoti.Year.ToString(), parrafo)
            { Alignment = Element.ALIGN_LEFT });
            pdf.Add(new Chunk("\n"));

            //
            //    ". «2024, 200 años de Grandeza Guanajuato como Entidad Federativa, Libre y Soberana»"


            var phrase = new Phrase();
            phrase.Add(new Chunk("VISTA.- ", detalle));
            //phrase.Add(new Chunk("La solicitud realizada por"  + (SolEsTrabajador ? " el(la) C. " : " la persona Física/Moral ") + NombreSolicitante + ", mediante la cual solicita la Audiencia de Conciliación Prejudicial con" + (SolEsTrabajador ?  " la persona Física/Moral " : " el(la) C. " ) +  NombreContraparte.Trim() + ", la autoridad conciliadora C. " + NombreConciliador + " con adscripción a la Delegación Regional León del Centro de Conciliación Laboral del Estado de Guanajuato, quien se encuentra legalmente en funciones determina: ", parrafo));
            phrase.Add(new Chunk("La solicitud realizada por" + (SolEsTrabajador ? " el(la) C. " : " la persona física/moral "), parrafo));
            phrase.Add(new Chunk(NombreSolicitante, detalle));
            phrase.Add(new Chunk(", mediante la cual solicita la Audiencia de Conciliación Prejudicial con" + (SolEsTrabajador ? " la persona física/moral denominada " : " el(la) C. "), parrafo));
            phrase.Add(new Chunk(NombreContraparte.Trim(), detalle));
            phrase.Add(new Chunk(", la autoridad conciliadora Lic. " + NombreConciliador + " con adscripción a la Delegación Regional " + (Se != null && Se.Nombre != null ? Se.Nombre : "") + " del Centro de Conciliación Laboral del Estado de Guanajuato, en pleno ejercicio de sus atribuciones de conformidad a los artículos 123, apartado A, fracción XX párrafos segundo y tercero " +
                "de la Constitución Política de los Estados Unidos Mexicanos, 590-F, 684-B, 684-D y 684-E de la Ley Federal del Trabajo en correlación a los artículos 2 segundo párrafo, 4, 6, 8; 9 fracción IV y V, 25, 26, 28,29 y 30 de la Ley Orgánica del Centro de Conciliación Laboral del Estado de Guanajuato y los artículos 1, 2, 22 fracción IV, 33, 34 fracción " + ObtieneFraccion(S.SedeCompetencia.SedeID) +", 38 y 41 del Reglamento Interior del Centro de Conciliación Laboral del Estado de Guanajuato, determina: ", parrafo));
            Paragraph parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
            parag.SetLeading(13f, 0f);
          parag.SpacingAfter = 8f;
            pdf.Add(parag);


            // + Sede + " del Centro de Conciliación Laboral del Estado de Guanajuato, quien se encuentra legalmente en funciones determina:"
            //pdf.Add(new Chunk("\n"));

            phrase = new Phrase();
            phrase.Add(new Chunk("PRIMERO.- ", detalle));
            phrase.Add(new Chunk("Con fundamento en el artículo 684-E, fracción I, de la Ley Federal del Trabajo, se tiene por recibida la solicitud de cuenta, asignándole el número de identificación único ", parrafo));
            phrase.Add(new Chunk(NumExpediente, detalle));
            phrase.Add(new Chunk(" mediante el cual ha quedado registrado. ", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            parag.SetLeading(13f, 0f);
          parag.SpacingAfter = 8f;
            pdf.Add(parag);
            //pdf.Add(new Chunk("\n"));

            phrase = new Phrase();
            phrase.Add(new Chunk("SEGUNDO.- ", detalle));
            phrase.Add(new Chunk("De conformidad con lo dispuesto por el artículo 684-E, fracción IV de la Ley Federal del Trabajo vigente,  ", parrafo));
            phrase.Add(new Chunk("SE SEÑALA COMO FECHA PARA CELEBRAR LA AUDIENCIA DE CONCILIACIÓN PREJUDICIAL EL DIA " + FechaAudManual.Day.ToString() + " DEL MES DE " + ObtieneNombreMes(FechaAudManual.Month).ToUpper() + " DEL AÑO " + FechaAudManual.Year.ToString() + " " + ObtieneAnioATexto(FechaAudManual.Year).ToUpper() +
                ", A LAS " + FechaAudManual.Hour.ToString() + " HORAS CON " + FechaAudManual.Minute.ToString("00") +
                      " MINUTOS, dentro de la " + (A.SalaAudManual != null ? A.SalaAudManual : "__________________") +
                      " de esta Delegación Regional, " + "ubicada en " + DomicilioSede + ", de esta Ciudad.", detalle));
            //+ Sede 

            ////phrase.Add(new Chunk("SE SEÑALA COMO FECHA DE AUDIENCIA DE CONCILIACIÓN  PREJUDICIAL EL DIA " + FechaAudiencia.Day.ToString() + " DEL MES DE " + ObtieneNombreMes(FechaAudiencia.Month).ToUpper() + " DEL AÑO " + FechaAudiencia.Year.ToString() + " " + ObtieneAnioATexto(FechaAudiencia.Year).ToUpper() + " A LAS " + FechaAudiencia.Hour.ToString() + " HORAS CON " + FechaAudiencia.Minute.ToString("00") +
            ////          " MINUTOS. Ante esta Delegación Regional " + Sede + ", ubicada en " + DomicilioSede + ".", detalle));


            parag = new Paragraph(phrase);

            parag.SetAlignment("Justify");
            parag.SetLeading(13f, 0f);
          parag.SpacingAfter = 8f;
            pdf.Add(parag);
            //pdf.Add(new Chunk("\n"));


            phrase = new Phrase();
            phrase.Add(new Chunk("TERCERO.- ", detalle));
            phrase.Add(new Chunk(" Se hace del conocimiento a la persona solicitante  " + NombreSolicitante + " que de no comparecer a la audiencia de conciliación, la solicitud será archivada por falta de interés, tal y como lo señala la fracción X del artículo 684-E, sin necesidad de acuerdo posterior, dejando a salvo los derechos de la persona solicitante para que pueda presentar una nueva solicitud, sin perjuicio de que continúen los plazos de prescripción previstos en la Ley Federal del Trabajo. ", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            parag.SetLeading(13f, 0f);
          parag.SpacingAfter = 8f;
            pdf.Add(parag);
            //pdf.Add(new Chunk("\n"));
            //COMPARECER ANTE ESTA H. PROCURADURÍA DE LA DEFENSA DEL TRABAJO UBICADA EN CARRETERA GUANAJUATO JUVENTINO ROSAS KM. 6.5 COLONIA BURÓCRATAS DE ESTA CIUDAD DE GUANAJUATO, EL DÍA 16 DE FEBRERO DE 2021 A LAS 10:00 HRS.CON EL OBJETO DE TRATAR UN ASUNTO DE CARACTER LABORAL RELACIONADO CON EL C. " + NombreRelacionado + ", PARA EFECTO DE SOLUCIONARLO EN LA VÍA DE LA CONCILIACIÓN.


            phrase = new Phrase();
            phrase.Add(new Chunk("CUARTO.- ", detalle));
            phrase.Add(new Chunk("Para el caso de que la presente notificación se realice a través de funcionario notificador con  adscripción a esta Delegación Regional para que cite de manera personal a la persona física/moral ", parrafo));
            phrase.Add(new Chunk(NombreContraparte.Trim(), detalle));
            phrase.Add(new Chunk(", cuando menos con cinco días de anticipación a la audiencia, apercibiéndole que de no comparecer por sí o por conducto de su representante legal, o bien por medio de apoderado con facultades suficientes, sin causa justificada, se le impondrá una multa entre 50 y 100 veces la Unidad de Medida y Actualización, y se le tendrá por inconforme con todo arreglo conciliatorio, conforme lo dispuesto en el artículo 684-E fracción IV de la Ley Federal del Trabajo.", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            parag.SetLeading(13f, 0f);
          parag.SpacingAfter = 8f;
            pdf.Add(parag);
            //pdf.Add(new Chunk("\n"));

            phrase = new Phrase();
            phrase.Add(new Chunk("QUINTO.- ", detalle));
            phrase.Add(new Chunk("Si a la audiencia de conciliación sólo comparece la persona solicitante " + NombreSolicitante + " se señalará nueva fecha y hora para la audiencia de conciliación dentro de los siguientes quince días hábiles ajustándose a las reglas del procedimiento previstas en las fracciones IV, VI y XIV del artículo 684-E de la Ley Federal del Trabajo. Si sólo comparece la persona citada " + NombreContraparte + " En ambos supuestos se reanudarán los plazos de prescripción dejando a salvo los derechos de la persona solicitante para requerir nuevamente la conciliación, lo anterior con fundamento en el artículo 684-E, fracciones X y XIV segundo párrafo de la Ley Federal del Trabajo, siempre y cuando no medie justificación de las partes inasistentes en el término de tres días de conformidad con el artículo 684-E fracción IX, en relación con el artículo 735 de la Ley Federal del Trabajo.", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            parag.SetLeading(13f, 0f);
          parag.SpacingAfter = 8f;
            pdf.Add(parag);
            //pdf.Add(new Chunk("\n"));

            phrase = new Phrase();
            phrase.Add(new Chunk("SEXTO.- ", detalle));
            phrase.Add(new Chunk("Una vez que comparezca la parte citada " + NombreContraparte + ", se le asignará un buzón electrónico para recibir notificaciones en el procedimiento de conciliación prejudicial, lo anterior de conformidad a lo establecido en el artículo 684-E fracción V de la Ley Federal del Trabajo. ", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            parag.SetLeading(13f, 0f);
          parag.SpacingAfter = 8f;
            pdf.Add(parag);
            //pdf.Add(new Chunk("\n"));

            phrase = new Phrase();
            phrase.Add(new Chunk("SÉPTIMA.- ", detalle));
            phrase.Add(new Chunk("En el caso de que ambas partes comparezcan a la audiencia de conciliación prejudicial, debidamente identificadas, las partes comparecientes formularán una propuesta de contenido y alcances de un arreglo conciliatorio, planteando opciones de solución justas y equitativas que a su juicio sean adecuadas para dar por terminada la controversia; de estar de acuerdo las partes, celebrarán convenio por escrito, que deberá ratificarse en ese acto, entregándose copia autógrafa o certificada de éste.", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            parag.SetLeading(13f, 0f);
          parag.SpacingAfter = 8f;
            pdf.Add(parag);
            //pdf.Add(new Chunk("\n"));

            phrase = new Phrase();
            phrase.Add(new Chunk("OCTAVA.- ", detalle));
            phrase.Add(new Chunk("De no llegar a un acuerdo, la autoridad conciliadora emitirá la constancia de haber agotado la etapa de conciliación prejudicial obligatoria. No obstante, las partes de común acuerdo, podrán solicitar se fije nueva audiencia de conciliación, que deberá celebrarse dentro de los 5 cinco días hábiles siguientes, siempre y cuando no se exceda del término de 45 días naturales previsto en el artículo 684-D de la Ley Federal del Trabajo.", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            parag.SetLeading(13f, 0f);
          parag.SpacingAfter = 8f;
            pdf.Add(parag);
            //pdf.Add(new Chunk("\n"));

            phrase = new Phrase();
            phrase.Add(new Chunk("NOTIFIQUESE PERSONALMENTE.- ", detalle));
            phrase.Add(new Chunk("A la persona solicitante ", parrafo));
            phrase.Add(new Chunk(NombreSolicitante.Trim(), detalle));
            phrase.Add(new Chunk(" por conducto de la persona de nombre ", parrafo));
            phrase.Add(new Chunk(NombreRepresentante.Trim(), detalle));
            phrase.Add(new Chunk(" por quien hizo llegar su solicitud a este Centro y quien se compromete a entregar el presente citatorio, firmando de conformidad, no obstante, la notificación mediante buzón electrónico. A la persona citada", parrafo));

            if (S.Contrapartes != null && S.Contrapartes.Count > 0)
            {
                foreach (Contraparte c in S.Contrapartes)
                {
                    NombreContraparte = string.Empty;
                    DomicilioContra = string.Empty;

                    NombreContraparte = (c.TipoPersona.TipoSujetoID == (int)DBTipoPersona.FISICA ?
c.Nombre != null ? c.Nombre + " " + (c.PrimerApellido != null ? c.PrimerApellido + " " : "") +
(c.SegundoApellido != null ? c.SegundoApellido : "") : "" :
c.RazonSocial != null ? c.RazonSocial : "");

                    DomicilioContra = (c.Domicilio.Calle != null ? c.Domicilio.Calle + " " : "") +
              (c.Domicilio.NumeroExterior != null ? c.Domicilio.NumeroExterior + " " : "") +
              (!string.IsNullOrEmpty(c.Domicilio.NumeroInterior) && c.Domicilio.NumeroInterior.Trim() != string.Empty ? "No. Int. " + c.Domicilio.NumeroInterior + " " : "") +
              (c.Domicilio.Colonia != null ? c.Domicilio.Colonia + " " : "") +
              (c.Domicilio.CP != null ? c.Domicilio.CP + " " : "") +
              (c.Domicilio.Municipio != null && c.Domicilio.Municipio.Nombre != null ? c.Domicilio.Municipio.Nombre : "")+
                  (c.Domicilio.Entidad != null && c.Domicilio.Entidad.Nombre != null ? ", " + c.Domicilio.Entidad.Nombre + "," : ""); 

                    phrase.Add(new Chunk(" " + NombreContraparte.Trim(), detalle));
                    phrase.Add(new Chunk(" en el domicilio ubicado en ", parrafo));
                    phrase.Add(new Chunk(DomicilioContra.Trim(), detalle));

                }

            }
          
            
            //phrase.Add(new Chunk(NombreContraparte.Trim(), detalle));
            //phrase.Add(new Chunk(" en el domicilio ubicado en ", parrafo));
            //phrase.Add(new Chunk(DomicilioContra.Trim(), detalle));
            phrase.Add(new Chunk(" de conformidad con los artículos, 684-E fracción IV, 739 Ter, 742, 743, 744, 751 y demás aplicables conforme a la Ley Federal del Trabajo mediante funcionario notificador, el cual podrá hacerse acompañar de la persona solicitante en términos del artículo 684- E fracción XIV segundo párrafo del ordenamiento referido CÚMPLASE. ", parrafo));

            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            parag.SetLeading(13f, 0f);
          parag.SpacingAfter = 8f;
            pdf.Add(parag);
            //pdf.Add(new Chunk("\n"));

            phrase = new Phrase();
            phrase.Add(new Chunk("Así lo determina la autoridad conciliadora con adscripción a la Delegación Regional " + (Se != null && Se.Nombre != null ? Se.Nombre : "") + ", del Centro de Conciliación Laboral del Estado de Guanajuato, quien actúa de forma legal, lo anterior con fundamento en el Artículo 684-A, 684-B, 684-C, 684-D, 684-E, 684-F, 684-G, 684-H, 684-I de la Ley Federal del Trabajo. DOY FE.", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            parag.SetLeading(13f, 0f);
            pdf.Add(parag);
            pdf.Add(new Chunk("\n"));

            //pdf.Add(new Paragraph("«2024, 200 años de Grandeza, Guanajuato como Entidad Federativa, Libre y Soberana»", detalle) { Alignment = Element.ALIGN_CENTER });

            //pdf.Add(new Chunk("\n"));
            //pdf.Add(new Paragraph("_______________________________" + NombreConciliador, parrafo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Paragraph("Lic. " + NombreConciliador, parrafo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Paragraph("Autoridad Conciliadora", parrafo) { Alignment = Element.ALIGN_CENTER });

           // pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Recibí", parrafo) { Alignment = Element.ALIGN_LEFT });
            pdf.Add(new Paragraph("____________________________", parrafo) { Alignment = Element.ALIGN_LEFT });
            pdf.Add(new Paragraph("Nombre y firma de la persona que recibe el citatorio para su entrega al trabajador", parrafo) { Alignment = Element.ALIGN_LEFT });

            //pdf.Add(new Chunk("\n"));
            //pdf.Add(new Paragraph("Elaboró: " + iniciales, parrafo) { Alignment = Element.ALIGN_LEFT });
            ////pdf.Add(new Chunk("\n"));
            //pdf.Add(new Paragraph("F/DJ-02.V3", parrafo) { Alignment = Element.ALIGN_RIGHT });
            var tblp = new PdfPTable(new float[] { 100f }) { WidthPercentage = 100 };
            tblp.AddCell(new PdfPCell(new Phrase("Elaboró: " + iniciales, parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT });
            //tblp.AddCell(new PdfPCell(new Phrase("F/DJ-03.V3", parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_RIGHT });
            pdf.Add(tblp);



            //writer.Close();
            //pdf.Close();
        }

    }
}
