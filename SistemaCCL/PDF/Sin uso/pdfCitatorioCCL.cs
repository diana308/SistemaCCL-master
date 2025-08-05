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
    public class pdfCitatorioCCL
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
                domiciliocontra = (C.Domicilio.Calle != null ? C.Domicilio.Calle + " " : "")  + 
                                  (C.Domicilio.NumeroExterior != null ? C.Domicilio.NumeroExterior + " " : "" )  +
                                  (C.Domicilio.NumeroInterior != null ? "No. Int. " + C.Domicilio.NumeroInterior + " " : " ") +
                                  (C.Domicilio.Colonia != null ? C.Domicilio.Colonia + " " : "" )  +
                                  (C.Domicilio.CP != null ? C.Domicilio.CP + " " : "" )  +
                                  (C.Domicilio.Municipio != null && C.Domicilio.Municipio.Nombre != null ? C.Domicilio.Municipio.Nombre + " " : "");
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
                                  (Sa.Conciliador.SegundoApellido != null ? Sa.Conciliador.SegundoApellido  : "") ;
            }

            return Nombre;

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


            public static void PageFonts(Document pdf, PdfWriter writer, Audiencia A, Notificacion N, Solicitud S, Sede Se, Sala Sa)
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
            bool SolEsTrabajador = GetSolicitanteEsTrabajador((S != null && S.Solicitantes != null ? S.Solicitantes: new List<Solicitante>()));

            pdf.SetPageSize(PageSize.Letter); //Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Citatorio");
            //pdf.Open();


            string SegundoApellido = (N.Persona != null && N.Persona.SegundoApellido != null ? N.Persona.SegundoApellido : "");
            string NombreCitado = (N.TipoDestinatario.TipoSujetoID == (int)DBTipoPersona.FISICA ?
                                (N.Persona != null && N.Persona.Nombre != null) ? N.Persona.Nombre + " " + N.Persona.PrimerApellido : " " + SegundoApellido :
                                (N.Empresa != null && N.Empresa.RazonSocial != null) ? N.Empresa.RazonSocial : "");
            //string IDCitado = (N.DestinatarioID.ToString());

            //Nombre relacionado es el nombre de la segunda parte en la conciliación, ya sea solicitante o contraparte
            string NombreRelacionado = "";

            NombreConciliador = ObtieneNombreConciliador(Sa);
            

            DomicilioSede = UtileriasBL.ObtieneDomicilioSede(Se);

            if (S.Solicitantes != null && S.Contrapartes != null )
            {
                bool Existe = false;

                foreach(Solicitante soli in S.Solicitantes) //A.Solicitud.Solicitantes
                {
                    string SegApellido = (soli.Persona.SegundoApellido != null ? soli.Persona.SegundoApellido : "");
                    string PriApellido = (soli.Persona.PrimerApellido != null ? soli.Persona.PrimerApellido : "");
                    string nom = (soli.Persona != null ? soli.Persona.Nombre : "");
                    string nombre = (soli.TipoPersonaID == (int)DBTipoPersona.FISICA ?
                                nom+ " " + PriApellido +" "+ SegApellido :
                                soli.Empresa != null ? soli.Empresa.RazonSocial : "");                                       

                    NombreRelacionado = NombreRelacionado + nombre.Trim() + ", ";
                                        
                    //Si el ID del Citado es igual al ID del Solicitante, para obtener su VS (contra)
                    if (NombreCitado == nombre.Trim()) 
                        Existe = true;
                    
                }
                
                
                NombreSolicitante = (NombreRelacionado.Length >2 ? NombreRelacionado.Substring(0, NombreRelacionado.Length - 2) : NombreRelacionado  );

                NombreRelacionado = "  ";
                //Nombre Contraparte
                foreach (Contraparte contra in S.Contrapartes) //A.Solicitud.Solicitantes
                {
                    string nombre = (contra.TipoPersona.TipoSujetoID == (int)DBTipoPersona.FISICA ?
                                contra.Nombre != null  ? contra.Nombre + " " + 
                                (contra.PrimerApellido != null ? contra.PrimerApellido + " " : "" ) + " " +
                                (contra.SegundoApellido != null ? contra.SegundoApellido : "") : "" :
                                contra.RazonSocial != null ? contra.RazonSocial : "");

                    if (nombre != null && nombre == string.Empty)
                    {
                        nombre = (contra != null && contra.Nombre != null ? contra.Nombre + " " : string.Empty)  +
                                 (contra != null && contra.PrimerApellido != null ? contra.PrimerApellido + " " : string.Empty) + " " +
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
                    NombreRelacionado = NombreContraparte  ;                  

                }
                if (NombreRelacionado.Length > 2)
                {
                    NombreRelacionado = NombreRelacionado.Substring(0, NombreRelacionado.Length - 2);
                }
                
            }

            System.DateTime FechaNoti = (N != null && N.FechaNotificacion.Year > 2020 ? N.FechaNotificacion : System.DateTime.Now);
            string NumExpediente = (S != null && S.NumeroExpediente != null  ? S.NumeroExpediente : "-");
            string Sede = (S != null && S.SedeCompetencia != null && S.SedeCompetencia.Nombre != null ? S.SedeCompetencia.Nombre : " - ");
            System.DateTime FechaAudiencia = (A != null ? A.AudienciaInicio : System.DateTime.Now);

            System.DateTime FechaAudManual = (A != null ? A.FechaAudManual : System.DateTime.Now);


            BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, false);
            iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 16f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
            iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 14f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _parrafo = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
            iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 9f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

            BaseFont _detalle = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, false);
            iTextSharp.text.Font detalle = new iTextSharp.text.Font(_detalle, 9f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            //iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(Path.Combine("img", "logo_sg.png"));

            Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo_sg.png"}");
            logo.ScaleToFit( 100f, 100f);

            var tbl = new PdfPTable(new float[] { 50f, 50f }) { WidthPercentage = 100 };
            tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl.AddCell(new PdfPCell(new Phrase(" ")) { Border = 0 });
            tbl.AddCell(new PdfPCell(new Phrase( "", subtitulo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 2, BorderWidthBottom = 1f }); pdf.Add(tbl);
            pdf.Add(new Paragraph(Sede + ", Guanajuato a " + FechaNoti.Day.ToString() + " del mes de " + ObtieneNombreMes(FechaNoti.Month) + " del año " + FechaNoti.Year.ToString() + " " + ObtieneAnioATexto(FechaNoti.Year).ToUpper(), parrafo) { Alignment = Element.ALIGN_LEFT });
            pdf.Add(new Chunk("\n"));

            var phrase = new Phrase();
            phrase.Add(new Chunk("VISTA.-", detalle));
            phrase.Add(new Chunk("La solicitud realizada por el C. " + NombreSolicitante + ", en su carácter de " + (SolEsTrabajador ? "trabajador" : "patrón") + ", mediante la cual solicita la Audiencia de Conciliación Prejudicial con la persona Fisica/moral denominada " + NombreContraparte + 
                ", el Conciliador " + NombreConciliador + " adscrito a la Delegación Regional " + Sede + " del Centro de Conciliación Laboral del Estado de Guanajuato, quien se encuentra legalmente en funciones determina:", parrafo) );
            Paragraph parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
            pdf.Add(parag);

            pdf.Add(new Chunk("\n"));
            
            phrase = new Phrase();
            phrase.Add(new Chunk("PRIMERO.-", detalle));
            phrase.Add(new Chunk("Se tiene la solicitud de cuenta por recibida, tramitada bajo el número " + NumExpediente + " mediante el cual ha quedado registrada.------------------ - ", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            pdf.Add(parag);
            pdf.Add(new Chunk("\n"));
            
            phrase = new Phrase();
            phrase.Add(new Chunk("SEGUNDO.-", detalle));
            phrase.Add(new Chunk("Con fundamento en lo dispuesto por el artículo 684-E fracción IV de la Ley Federal del Trabajo vigente, ", parrafo));
            phrase.Add(new Chunk("SE SEÑALA COMO FECHA DE AUDIENCIA DE CONCILIACIÓN PREJUDICIAL EL DIA " + FechaAudManual.Day.ToString() + " DEL MES DE " + ObtieneNombreMes(FechaAudManual.Month).ToUpper() + " DEL AÑO " + FechaAudManual.Year.ToString() + " " + ObtieneAnioATexto(FechaAudManual.Year).ToUpper() + 
                " A LAS " + FechaAudManual.Hour.ToString() + " HORAS CON " + FechaAudManual.Minute.ToString("00") +
                      " MINUTOS, en la sala " + (A.SalaAudManual != null ? A.SalaAudManual : "__________________") + " Ante esta Delegación Regional " + Sede + ", ubicada en " + DomicilioSede + ".", detalle));

            //" . Ante esta Delegación Regional " + Sede + ", ubicada en " + DomicilioSede + ".", detalle));

            //"____________________________________________________________________________________________________________________"
            /*
             + FechaAudiencia.Day.ToString() + " DEL MES DE " + ObtieneNombreMes(FechaAudiencia.Month).ToUpper() + " DEL AÑO " + FechaAudiencia.Year.ToString() + " " + ObtieneAnioATexto(FechaAudiencia.Year).ToUpper() + " A LAS " + FechaAudiencia.Hour.ToString() + " HORAS CON " + FechaAudiencia.Minute.ToString("00") +
                      " MINUTOS. Ante esta Delegación Regional " + Sede + ", ubicada en " + DomicilioSede + ".", detalle));
             */
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            pdf.Add(parag);            
            pdf.Add(new Chunk("\n"));
                        
            phrase = new Phrase();
            phrase.Add(new Chunk("TERCERO.-", detalle));
            phrase.Add(new Chunk(" A la Audiencia de Conciliación Prejudicial, si sólo comparece el citado, y el Solicitante de no comparecer por causa injustificada, se archivará el expediente por falta de interés del mismo. En ambos casos se reanudarán los plazos de prescripción a partir del día siguiente a la fecha de la audiencia. ", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            pdf.Add(parag);
            pdf.Add(new Chunk("\n"));
            
            //COMPARECER ANTE ESTA H. PROCURADURÍA DE LA DEFENSA DEL TRABAJO UBICADA EN CARRETERA GUANAJUATO JUVENTINO ROSAS KM. 6.5 COLONIA BURÓCRATAS DE ESTA CIUDAD DE GUANAJUATO, EL DÍA 16 DE FEBRERO DE 2021 A LAS 10:00 HRS.CON EL OBJETO DE TRATAR UN ASUNTO DE CARACTER LABORAL RELACIONADO CON EL C. " + NombreRelacionado + ", PARA EFECTO DE SOLUCIONARLO EN LA VÍA DE LA CONCILIACIÓN.
            
            phrase = new Phrase();
            phrase.Add(new Chunk("CUARTO.-", detalle));
            phrase.Add(new Chunk("Se comisiona a uno de los Notificadores adscritos a esta Delegación Regional para que citen personalmente al patrón cuando menos con cinco días de anticipación a la audiencia, apercibiéndole que de no comparecer por causa injustificada, por sí o por conducto de su representante legal, o bien por medio de apoderado con facultades suficientes, se le impondrá una multa entre 50 y 100 veces la Unidad de Medida y Actualización, y se le tendrá por inconforme con todo arreglo conciliatorio.-----------------------------", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            pdf.Add(parag);
            
            pdf.Add(new Chunk("\n"));
            
            phrase = new Phrase();
            phrase.Add(new Chunk("QUINTO.-", detalle));
            phrase.Add(new Chunk("También se le asignará a la parte citada, un buzón electrónico para recibir notificaciones en el procedimiento de conciliación prejudicial; hecho lo anterior formulará una propuesta de contenido y alcances de un arreglo conciliatorio, planteando opciones de solución justas y equitativas que a su juicio sean adecuadas para dar por terminada la controversia; de estar de acuerdo las partes, celebrarán convenio por escrito, que deberá ratificarse en ese acto, entregándose copia autorizada de éste.", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            pdf.Add(parag);
            pdf.Add(new Chunk("\n"));
            
            phrase = new Phrase();
            phrase.Add(new Chunk("NOTIFIQUESE PERSONALMENTE.-", detalle));
            phrase.Add(new Chunk("Al " + (SolEsTrabajador ? "Patrón " : "Trabajador ")  + NombreContraparte + " en el domicilio ubicado en " + DomicilioContra + "., y al " + (SolEsTrabajador ? "Trabajador " : "Patrón ") + " por medio del buzón electrónico. CÚMPLASE.", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify");
            pdf.Add(parag);
            pdf.Add(new Chunk("\n"));
            
            pdf.Add(new Paragraph("Así lo determina el Conciliador adscrito a la Delegación Regional " + Sede + ", del Centro de Conciliación Laboral del Estado de Guanajuato, quien actúa de forma legal, lo anterior con fundamento en el Artículo 684-A, 684-B, 684-C, 684-D, 684-E, 684-F, 684-G, 684-H, 684-I. DOY FE.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            
            pdf.Add(new Chunk("\n"));
            if (DateTime.Now.Year == 2022)
            {
                pdf.Add(new Paragraph(Se.Nombre + ", Guanajuato; a " + DíaActualTexto + " de " +
                                UtileriasBL.GetNombreMes(DateTime.Now.Month) + " de " +
                                AnioActualTexto + ", \"2022, Año del Festival Internacional Cervantido 50 años de diálogo cultural.\"", parrafo)
                { Alignment = Element.ALIGN_JUSTIFIED });
            }
            if (DateTime.Now.Year == 2023 || DateTime.Now.Year == 2024)
            {
                pdf.Add(new Paragraph(Se.Nombre + ", Guanajuato; a " + DíaActualTexto.ToLower() + " de " +
                                UtileriasBL.GetNombreMes(DateTime.Now.Month).ToLower() + " de " +
                                AnioActualTexto.ToLower() + ", \"2024, 200 años de Grandeza: Guanajuato como Entidad Federativa, Libre y Soberana.\"", parrafo)
                { Alignment = Element.ALIGN_JUSTIFIED });
            }

            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Lic. " + NombreConciliador, parrafo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Paragraph("Conciliador", parrafo) { Alignment = Element.ALIGN_CENTER });
            
            //writer.Close();
            //pdf.Close();
        }
    }
}
