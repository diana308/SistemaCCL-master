using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CCL.BusinessEntities;
using CCL.BusinessLogic;
using System.Globalization;
using System.Collections.Generic;
using System;

namespace SistemaCCL.PDF
{
    public class pdfIncompetenciaSolicitud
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

        private static string ObtieneDomicilioContra(Contraparte C, bool PrimerAviso)
        {
            string domiciliocontra = string.Empty;

            if (C.Domicilio != null && PrimerAviso)
            {
                domiciliocontra = (C.Domicilio.Calle != null ? C.Domicilio.Calle + " " : "") +
                                  (C.Domicilio.NumeroExterior != null ? C.Domicilio.NumeroExterior + " " : "") +
                                  (C.Domicilio.NumeroInterior != null ? "No. Int. " + C.Domicilio.NumeroInterior : "") +
                                  (C.Domicilio.Colonia != null ? C.Domicilio.Colonia + " " : "") +
                                  (C.Domicilio.CP != null ? C.Domicilio.CP + " " : "") +
                                  (C.Domicilio.Municipio != null && C.Domicilio.Municipio.Nombre != null ? C.Domicilio.Municipio.Nombre + " " : "");
            }

            return domiciliocontra;

        }


        /// <summary>
        /// Verifica si solicitante es el trabajador
        /// o de lo contrario es el patron
        /// </summary>
        /// <param name="Soli"></param>
        /// <returns></returns>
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


        public static void GeneraFormato(Document pdf, PdfWriter writer, Audiencia A, Notificacion No, Solicitud S, Sede Se, CCL.Core.BusinessEntities.Conciliador Concil)
        {
            // MemoryStream ms = new MemoryStream();
            ///PdfWriter writer = PdfWriter.GetInstance(pdf, ms);
            string AnioActualTexto = UtileriasBL.ObtieneAnioATexto(DateTime.Now.Year).ToLower();
            string DíaActualTexto = UtileriasBL.ObtieneDiaATexto(DateTime.Now.Day);
            string GiroContraparte = UtileriasBL.GetGiroActividad(S.Solicitantes, S.Contrapartes);
            string NombreSolicitante = UtileriasBL.GetNombreSolicitante(S.Solicitantes );
            string NombreContraparte = UtileriasBL.GetNombreContraparte(S.Contrapartes); 
            string DomicilioContra = UtileriasBL.GetDireccionContraparte(S.Contrapartes);
            string DomicilioSolicitante = UtileriasBL.GetDireccionSolicitante(S.Solicitantes);
            string DomicilioSede = "";
            string NombreConciliador = "";
            string Inciales = (S != null && S.Usuario != null ? S.Usuario.Iniciales : "");
            bool SolEsTrabajador = GetSolicitanteEsTrabajador((S != null && S.Solicitantes != null ? S.Solicitantes : new List<Solicitante>()));

            pdf.SetPageSize(PageSize.Letter); //Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Incompetencia");
            //pdf.Open();


            //string SegundoApellido = (N.Persona != null && N.Persona.SegundoApellido != null ? N.Persona.SegundoApellido : "");
            
            //string IDCitado = (N.DestinatarioID.ToString()); 

            //Nombre relacionado es el nombre de la segunda parte en la conciliación, ya sea solicitante o contraparte
            string NombreRelacionado = "";

            //NombreConciliador = ObtieneNombreConciliador(Sa);
            NombreConciliador =  (Concil.Nombre != null ? Concil.Nombre + " " : "") +
                                  (Concil.PrimerApellido != null ? Concil.PrimerApellido + " " : "") +
                                  (Concil.SegundoApellido != null ? Concil.SegundoApellido : "");


            DomicilioSede = UtileriasBL.ObtieneDomicilioSede(Se);
            

            System.DateTime FechaActual = System.DateTime.Now;

            string NumExpediente = (S != null && S.NumeroExpediente != null ? S.NumeroExpediente : "-");
            string Sede = (S != null && S.SedeCompetencia != null && S.SedeCompetencia.Nombre != null ? S.SedeCompetencia.Nombre : " - ");
            System.DateTime FechaAudiencia = (A != null ? A.AudienciaInicio : System.DateTime.Now);

            System.DateTime FechaAudManual = (A != null ? A.FechaAudManual : System.DateTime.Now);


            BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, false);
            iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 16f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
            iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 14f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _parrafo = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
            iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 9f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

            //BaseFont _detalle = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, false);
            //iTextSharp.text.Font detalle = new iTextSharp.text.Font(_detalle, 9f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _detalle = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
            iTextSharp.text.Font detalle = new iTextSharp.text.Font(_detalle, 9f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));


            //iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(Path.Combine("img", "logo_sg.png"));

            Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo\ccl_oficial.png"}");
            logo.ScaleToFit(100f, 100f);

            //Image logoccl = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo.png"}");
            //logoccl.ScaleToFit(200f, 100f);

            var tbl = new PdfPTable(new float[] { 50f, 50f }) { WidthPercentage = 100 };
            tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl.AddCell(new PdfPCell(new Phrase(" ")) { Border = 0 });
            //tbl.AddCell(new PdfPCell(new Phrase("", subtitulo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 2}); pdf.Add(tbl);
            //tbl.AddCell(new PdfPCell(logoccl) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_RIGHT });


            pdf.Add(tbl);

            pdf.Add(new Paragraph(Sede + ", Guanajuato a " + FechaActual.Day.ToString() + " del mes de " + ObtieneNombreMes(FechaActual.Month) + " del año " + 
                FechaActual.Year.ToString() + " " + ObtieneAnioATexto(FechaActual.Year).ToUpper(), parrafo) { Alignment = Element.ALIGN_RIGHT });
            pdf.Add(new Chunk("\n"));

            var phrase = new Phrase();
            phrase.Add(new Chunk("VISTO.-", detalle));
            phrase.Add(new Chunk("El escrito de solicitud presentado ante esta Delegación Regional  " + Sede + ", en fecha " + S.FechaHoraSolicitud.Day.ToString() + " del mes de " + ObtieneNombreMes(S.FechaHoraSolicitud.Month) + " del año " + S.FechaHoraSolicitud.Year.ToString() + ", por la parte interesada C. " + NombreSolicitante +
                " , mediante el cual solicita el inicio del procedimiento de conciliación prejudicial previsto dentro del TÍTULO TRECE BIS, CAPITULO I de la Ley Federal del Trabajo, a fin de que sea citada la persona física/moral C.  " + NombreContraparte +
                " en el domicilio ubicado en " + DomicilioContra + " la autoridad conciliadora Lic. " + NombreConciliador + ", acuerda lo siguiente: ", parrafo));
            Paragraph parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
            pdf.Add(parag);

            pdf.Add(new Chunk("\n"));

            phrase = new Phrase();
            phrase.Add(new Chunk("PRIMERO.-", detalle));
            phrase.Add(new Chunk("Con fundamento en el artículo 123 Apartado A, fracción XX, segundo párrafo de la Constitución Política de los Estados Unidos Mexicanos, artículo 684-E fracción V de la Ley Federal del Trabajo, artículo 80 cuarto párrafo de la Constitución Política" +
                " para el Estado de Guanajuato, artículo 2 de la Ley Orgánica del Centro de Conciliación Laboral del Estado de Guanajuato y artículo 2 del Reglamento Interior del Centro de Conciliación Laboral del Estado de Guanajuato, se tiene la solicitud de cuenta por recibida, debiéndose tramitar bajo el Número de Identificación Único " + (S.NumeroIncompetencia != null ? S.NumeroIncompetencia : "-"), parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            pdf.Add(parag);
            pdf.Add(new Chunk("\n"));

            phrase = new Phrase();
            phrase.Add(new Chunk("SEGUNDO.-", detalle));
            phrase.Add(new Chunk("Analizado los datos contenidos en la solicitud, se advierte que se pretende citar como parte patronal a persona física/moral " + NombreContraparte + ", de la que se indica, se dedica a " + GiroContraparte + 
                ". Por lo anterior y con fundamento en el artículo 123 apartado A, fracción XXXI incisos a), b) y c) de la Constitución Política de los Estados Unidos Mexicanos se desprende que la rama a que hace referencia en la solicitud es competencia exclusiva de la autoridad federal, en correlación a lo dispuesto en el artículo 527 de la Ley Federal del Trabajo" +
                " y el criterio jurisprudencial de la Novena Época Registro: 174899 ", parrafo));

            phrase.Add(new Chunk("HECHOS NOTORIOS. CONCEPTOS GENERAL Y JURÍDICO. ", detalle));

            phrase.Add(new Chunk("Conforme al artículo 88 del Código Federal de Procedimientos Civiles los tribunales pueden invocar hechos notorios, aunque no hayan sido alegados ni probados por las partes. Por hechos notorios deben entenderse, en general, aquellos que por" + 
                " el conocimiento humano se consideran ciertos e indiscutibles, ya sea que pertenezcan a la historia, a la ciencia, a la naturaleza, a las vicisitudes de la vida pública actual o a circunstancias comúnmente conocidas en un determinado lugar, de modo que toda persona de ese medio esté en condiciones de saberlo; y desde el punto de vista jurídico, hecho notorio" + 
                " es cualquier acontecimiento de dominio público conocido por todos o casi todos los miembros de un círculo social en el momento en que va a pronunciarse la decisión judicial, respecto del cual no hay duda ni discusión; de manera que al ser notorio la ley exime de su prueba, por ser del conocimiento público en el medio social donde ocurrió o donde se tramita el" + 
                " procedimiento. Controversia constitucional 24/2005. Cámara de Diputados del Congreso de la Unión. 9 de marzo de 2006. Once votos. Ponente: José Ramón Cossío Díaz. Secretarios: Raúl Manuel Mejía Garza y Laura Patricia Rojas Zamudio. El Tribunal Pleno, el dieciséis de mayo en curso, aprobó, con el número 74/2006, la tesis jurisprudencial que antecede. México," + 
                " Distrito Federal, a dieciséis de mayo de dos mil seis. Nota: Esta tesis fue objeto de la denuncia relativa a la contradicción de tesis 91/2014, desechada por notoriamente improcedente, mediante acuerdo de 24 de marzo de 2014.", parrafo));
            
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            pdf.Add(parag);
            pdf.Add(new Chunk("\n"));

            phrase = new Phrase();
            phrase.Add(new Chunk("TERCERO.-", detalle));
            phrase.Add(new Chunk(" Por lo considerado anteriormente expuesto, esta autoridad se declara " , parrafo));
            phrase.Add(new Chunk("INCOMPETENTE ", detalle));
            phrase.Add(new Chunk("para conocer del presente procedimiento de conciliación prejudicial conforme lo establecido en el párrafo anterior y se ordena remitir vía electrónica, dentro de las 24 veinticuatro horas siguientes de recibida la solicitud de cuenta conforme lo dispuesto en el 684-E fracción V segundo párrafo de la Ley Federal del Trabajo a la autoridad competente resultando ser el ", parrafo));
            phrase.Add(new Chunk("CENTRO FEDERAL DE CONCILIACIÓN Y REGISTRO LABORAL ", detalle));
            phrase.Add(new Chunk("con domicilio ubicado en ", parrafo));
            phrase.Add(new Chunk("BOULEVARD JUAN ALONSO DE TORRES NÚMERO 1315, COLONIA SAN JOSÉ DEL CONSUELO, DE LA CIUDAD DE LEÓN, GUANAJUATO, EN LOS LOCALES E-27 Y E-28 DEL CENTRO COMERCIAL PLAZA GALERÍAS LAS TORRES ", detalle));
            phrase.Add(new Chunk("dejando a salvo los derechos de la parte interesada para que los haga valer ante la autoridad competente. ", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            pdf.Add(parag);
            pdf.Add(new Chunk("\n"));

            //COMPARECER ANTE ESTA H. PROCURADURÍA DE LA DEFENSA DEL TRABAJO UBICADA EN CARRETERA GUANAJUATO JUVENTINO ROSAS KM. 6.5 COLONIA BURÓCRATAS DE ESTA CIUDAD DE GUANAJUATO, EL DÍA 16 DE FEBRERO DE 2021 A LAS 10:00 HRS.CON EL OBJETO DE TRATAR UN ASUNTO DE CARACTER LABORAL RELACIONADO CON EL C. " + NombreRelacionado + ", PARA EFECTO DE SOLUCIONARLO EN LA VÍA DE LA CONCILIACIÓN.

            phrase = new Phrase();
            phrase.Add(new Chunk("CUARTO.-", detalle));
            phrase.Add(new Chunk("Notifíquese de manera personal a la parte solicitante en el domicilio que indica la solicitud de conciliación ubicado en " + DomicilioSolicitante + " para el debido conocimiento y continuación del procedimiento.", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            pdf.Add(parag);

            pdf.Add(new Chunk("\n"));

            phrase = new Phrase();
            phrase.Add(new Chunk("QUINTO.-", detalle));
            phrase.Add(new Chunk("Se ordena formar el cuadernillo correspondiente del presente expediente, el que deberá ser dado de baja en la estadística mensual, por tratarse de un asunto totalmente concluido. ", parrafo));
            phrase.Add(new Chunk("CÚMPLASE. ", detalle));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            pdf.Add(parag);
            pdf.Add(new Chunk("\n"));

            phrase = new Phrase();
            phrase.Add(new Chunk("", detalle));
            phrase.Add(new Chunk("La anterior determinación, es emitida por el Centro de Conciliación Laboral del Estado de Guanajuato, a través de la persona Titular de la Delegación Regional en  " + Sede + 
                " con fundamento en el artículo 35 fracción VI del Reglamento Interior del Centro de Conciliación Laboral del Estado de Guanajuato, y por conducto de la autoridad conciliadora Lic. " + NombreConciliador +
                " , quien da fe de lo actuado de conformidad al Artículo 684-I fracción II de la Ley Federal del Trabajo. ", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            pdf.Add(parag);
            pdf.Add(new Chunk("\n"));

            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("AUTORIDAD CONCILIADORA", detalle) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Paragraph("LIC. " + NombreConciliador, detalle) { Alignment = Element.ALIGN_CENTER });

            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Elaboró: " + Inciales, parrafo) { Alignment = Element.ALIGN_LEFT });


            //writer.Close();
            //pdf.Close();
        }
    }
}
