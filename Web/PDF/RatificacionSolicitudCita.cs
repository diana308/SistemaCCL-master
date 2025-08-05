//using iTextSharp.text;
//using iTextSharp.text.pdf;
//using System;
//using System.IO;
//using CCL.Core.BusinessEntities;
//using Web.Pages;
//using System.Globalization;

//namespace Web.PDF
//{
//    public class RatificacionSolicitudCita
//    {
//        public string sMensaje { get; set; }
//        public string sRutaPDF { get; set; }
//        public static void acuse(Document pdf, PrecapturaSolicitudes s, Cita c)
//        {
//            try
//            {
//                CultureInfo.CreateSpecificCulture("es-ES");
//                DateTime FechaConflicto = (DateTime)(s != null && s.FechaConflicto != DateTime.MinValue ? s.FechaConflicto : DateTime.MinValue);
//                DateTime FechaCaptura = (DateTime)(s != null && s.FechaCaptura != DateTime.MinValue ? s.FechaCaptura : DateTime.MinValue);
//                DateTime CitaInicio = (DateTime)(c != null && c.CitaInicio != DateTime.MinValue ? c.CitaInicio : DateTime.MinValue);

//                string domicilioSede = "";
//                string contraparte = "";
//                //string telefono = p != null ? p.TelefonoCel : e != null ? e.Telefono : "";
//                //string correo = p != null ? p.Correo : e != null ? e.Correo : "";
//                // string contEsTrabajador = s.EsTrabajador == true ? "EL SOLICITANTE" : "LA CONTRAPARTE";

//                if (s.SedeCompetencia != null && s.SedeCompetencia.Domicilio != null)
//                {
//                    domicilioSede = s.SedeCompetencia.Domicilio.Calle + " " + s.SedeCompetencia.Domicilio.NumeroExterior + ", " + s.SedeCompetencia.Domicilio.Colonia + ", " + s.SedeCompetencia.Nombre + ", " + "Guanajuato, C.P." + s.SedeCompetencia.Domicilio.CP;
//                }
//                foreach (PrecapturaContrapartes con in s.PrecapturaContrapartes)
//                {
//                    contraparte = contraparte + con.Nombre + " " + con.PrimerApellido + " " + con.SegundoApellido + " " + con.RazonSocial + " | ";

//                }
//                //if (s != null && s.FechaConflicto != DateTime.MinValue)
//                //{

//                //}
//                contraparte = contraparte.Remove(contraparte.Length - 2);
//                //string nacionalidad = p != null && p.Nacionalidad != null && p.NacionalidadID != 10 ? p.Nacionalidad.Nombre : p.NombreNacionalidad;

//                string QrCodeRuta = @"C:\CCLArchivos\IMG\";
//                if (!System.IO.Directory.Exists(QrCodeRuta))
//                {
//                    System.IO.Directory.CreateDirectory(QrCodeRuta);
//                }

//                byte[] bQrCode = null;
//                QrCodeRuta = CCL.BusinessLogic.UtileriasBL.GenerarQRCodeEnLinea(s.NumeroExpediente, c.LinkAnfitrion, s.SedeCompetencia.Nombre, QrCodeRuta, out bQrCode, 100, 100);

//                // Le colocamos el título y el autor
//                // **Nota: Esto no será visible en el documento
//                pdf.SetPageSize(PageSize.Letter);//Tamaño de página
//                pdf.AddAuthor("Centro de Conciliación Laboral");
//                pdf.AddTitle("Acuse de solicitud en línea");
//                pdf.SetMargins(40f, 40f, 40f, 40f);
//                pdf.Open();
//                pdf.Add(new Chunk("\n"));
//                pdf.Add(new Chunk("\n"));
//                pdf.Add(new Chunk("\n"));

//                // Creamos el tipo de Font que vamos utilizar

//                BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, true);
//                iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 16f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

//                BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
//                iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 12f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

//                BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
//                iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 10f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

//                BaseFont _parrafoBold = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
//                iTextSharp.text.Font parrafoBold = new iTextSharp.text.Font(_parrafoBold, 9f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

//                BaseFont _detalle = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
//                iTextSharp.text.Font detalle = new iTextSharp.text.Font(_detalle, 10f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

//                //iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(Path.Combine("img", "logo_sg.png"));

//                //Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\LOGO-CCL-ESFERA-B.jpg"}");
//                //logo.ScaleToFit(100f, 100f);
//                Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\veda_gto.png"}");
//                logo.ScaleToFit(110f, 110f);
//                Image qr = Image.GetInstance(QrCodeRuta);
//                qr.ScaleToFit(100f, 100f);

//                var tbl = new PdfPTable(new float[] { 1, 3, 1 }) { WidthPercentage = 100 };
//                tbl.AddCell(new PdfPCell(logo) { Border = 0, Rowspan = 4, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT });
//                tbl.AddCell(new PdfPCell(new Phrase("", detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_BOTTOM, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
//                tbl.AddCell(new PdfPCell(qr) { Border = 0, Rowspan = 4, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_RIGHT });
//                tbl.AddCell(new PdfPCell(new Phrase(" ", detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
//                tbl.AddCell(new PdfPCell(new Phrase("", detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_BOTTOM, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
//                tbl.AddCell(new PdfPCell(new Phrase("ACUSE DE RATIFICACIÓN DE SOLICITUD DE CONCILIACIÓN", detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
//                var phrase = new Phrase();
//                Paragraph parag = new Paragraph(phrase);

//                pdf.Add(tbl);

//                pdf.Add(new Chunk("\n"));
//                //pdf.Add(new Chunk("\n"));
//                phrase = new Phrase();
//                phrase.Add(new Chunk("", parrafo));
//                parag = new Paragraph(phrase);
//                pdf.Add(parag);
//                pdf.Add(new Chunk("\n"));

//                var tbl2 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
//                //if (p != null && p.Nombre != string.Empty && p.Nombre != "" && p.Nombre != null)
//                //{
//                //tbl2.AddCell(new PdfPCell(new Phrase("SOLICITANTE", subtitulo)) { Border = 0, Colspan = 2 });
//                tbl2.AddCell(new PdfPCell(new Phrase("FECHA DE LA SOLICITUD: " + FechaCaptura.ToString("dddd, dd MMMM yyyy hh:mm:ss tt", CultureInfo.CreateSpecificCulture("es-MX")).ToUpper(), parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase(FechaCaptura.ToString("dddd, dd MMMM yyyy hh:mm:ss tt", CultureInfo.CreateSpecificCulture("es-MX")), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                tbl2.AddCell(new PdfPCell(new Phrase("SOLICITANTE: "+ s.Solicitante, parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase(s.Solicitante, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                tbl2.AddCell(new PdfPCell(new Phrase("CITADO(S): "+ contraparte, parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase(contraparte, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                tbl2.AddCell(new PdfPCell(new Phrase("FECHA DE CONFLICTO: " + FechaConflicto.ToString("dd MMMM yyyy", CultureInfo.CreateSpecificCulture("es-MX")).ToUpper(), parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase(FechaConflicto.ToString("dd MMMM yyyy", CultureInfo.CreateSpecificCulture("es-MX")), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                tbl2.AddCell(new PdfPCell(new Phrase("OBJETO DE LA CONCILIACIÓN: " + s.TipoConflicto.Nombre, parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase(s.TipoConflicto.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                tbl2.AddCell(new PdfPCell(new Phrase("OFICINA DEL CCLEG: " + s.SedeCompetencia.Nombre.ToUpper() , parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase(s.SedeCompetencia.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase("Nacionalidad:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase(nacionalidad, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase("Estado civil:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase(p.EstadoCivil.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase("Grupo vulnerable:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase(p != null && p.GrupoVulnerable != null && p.GrupoVulnerable.GrupoVulnerableID > 0 ? p.GrupoVulnerable.Nombre : "No aplica", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase("Cargo que ocupaba:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase(p.NombreOcupacion, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase("Tipo de documento con el que se identificará:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase(p.TipoIdentificacion.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase("Número de identificación:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase(p.NumeroIdentificacion, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase("Domicilio:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase(p.PrecapturaDomicilio.Calle + " " + p.PrecapturaDomicilio.NumeroExterior + (p.PrecapturaDomicilio.NumeroInterior != null && p.PrecapturaDomicilio.NumeroInterior != string.Empty && p.PrecapturaDomicilio.NumeroInterior != "" ? ", Interior " + p.PrecapturaDomicilio.NumeroInterior.ToString() : "") + ", " + p.PrecapturaDomicilio.ColoniaCapturada + ", " + p.PrecapturaDomicilio.Municipio.Nombre + ", " + p.PrecapturaDomicilio.Entidad.Nombre + ", CP " + p.PrecapturaDomicilio.CP + (p.PrecapturaDomicilio.ReferenciaCalles != string.Empty ? ", " + p.PrecapturaDomicilio.ReferenciaCalles : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });

//                //}
//                //if (e != null && e.NombreComercial != string.Empty && e.NombreComercial != "" && e.NombreComercial != null)
//                //{
//                //    tbl2.AddCell(new PdfPCell(new Phrase("SOLICITANTE", subtitulo)) { Border = 0, Colspan = 2 });
//                //    tbl2.AddCell(new PdfPCell(new Phrase("RFC:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase(e.RFC, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase("Nombre comercial:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase(e.NombreComercial, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase("Razón social:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase(e.RazonSocial, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase("Telefóno:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase(e.Telefono, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase("Correo:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase(e.Correo, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase("Regimen jurídico:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase(e.RegimenJuridico.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase("Rama:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase(e.RamaEmpresa.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase("Giro:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase(e.GiroEmpresa.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase("Domicilio:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl2.AddCell(new PdfPCell(new Phrase(e.PrecapturaDomicilio.Calle + " " + e.PrecapturaDomicilio.NumeroExterior + (e.PrecapturaDomicilio.NumeroInterior != null && e.PrecapturaDomicilio.NumeroInterior != string.Empty && e.PrecapturaDomicilio.NumeroInterior != "" ? ", Interior " + e.PrecapturaDomicilio.NumeroInterior.ToString() : "") + ", " + e.PrecapturaDomicilio.ColoniaCapturada + ", " + e.PrecapturaDomicilio.Municipio.Nombre + ", " + e.PrecapturaDomicilio.Entidad.Nombre + ", CP " + e.PrecapturaDomicilio.CP + (e.PrecapturaDomicilio.ReferenciaCalles != string.Empty ? ", " + e.PrecapturaDomicilio.ReferenciaCalles : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });
//                //    if (e.PrecapturaRepresentante != null)
//                //    {
//                //        tbl2.AddCell(new PdfPCell(new Phrase("Representante:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //        tbl2.AddCell(new PdfPCell(new Phrase(e.PrecapturaRepresentante.Nombre + " " + e.PrecapturaRepresentante.PrimerApellido + " " + e.PrecapturaRepresentante.SegundoApellido, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });
//                //        if (e.PrecapturaRepresentante.Personalidad != null && e.PrecapturaRepresentante.Personalidad.PersonalidadID > 0)
//                //        {
//                //            tbl2.AddCell(new PdfPCell(new Phrase("Acredita personalidad con:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //            tbl2.AddCell(new PdfPCell(new Phrase(e.PrecapturaRepresentante.Personalidad.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });
//                //        }
//                //    }
//                //}

//                //tbl2.AddCell(new PdfPCell(new Phrase("La parte trabajadora es: ", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl2.AddCell(new PdfPCell(new Phrase(contEsTrabajador, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });


//                pdf.Add(tbl2);
//                pdf.Add(new Chunk("\n"));
//                //pdf.Add(new Chunk("\n"));
//                phrase = new Phrase();
//                phrase.Add(new Chunk("", parrafo));
//                parag = new Paragraph(phrase);
//                pdf.Add(parag);

//                var tbl3 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
//                //tbl3.AddCell(new PdfPCell(new Phrase("LIGA ÚNICA", subtitulo)) { Border = 0, Colspan = 2 });
//                tbl3.AddCell(new PdfPCell(new Phrase("LIGA ÚNICA DE ACCESO A SU AUDIENCIA: " + c.LinkSolicitante, parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl3.AddCell(new PdfPCell(new Phrase(c.LinkSolicitante, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });
//                tbl3.AddCell(new PdfPCell(new Phrase("FECHA DE RATIFICACIÓN: " + CitaInicio.ToString("dddd, dd MMMM yyyy hh:mm:ss tt", CultureInfo.CreateSpecificCulture("es-MX")).ToUpper(), parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl3.AddCell(new PdfPCell(new Phrase(CitaInicio.ToString("dddd, dd MMMM yyyy hh:mm:ss tt", CultureInfo.CreateSpecificCulture("es-MX")), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl3.AddCell(new PdfPCell(new Phrase("Tipo conflicto:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl3.AddCell(new PdfPCell(new Phrase(s.TipoConflicto.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //if (s != null && s.Excepcion != null && s.Excepcion.ExcepcionID > 0)
//                //{
//                //    tbl3.AddCell(new PdfPCell(new Phrase("Excepción", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl3.AddCell(new PdfPCell(new Phrase((s.Excepcion != null && s.Excepcion.Nombre != string.Empty ? s.Excepcion.Nombre : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    if (s != null && s.MotivoNoCompetencia != null && s.MotivoNoCompetencia != string.Empty && s.MotivoNoCompetencia != "")
//                //    {
//                //        tbl3.AddCell(new PdfPCell(new Phrase("Especifique la excepción:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //        tbl3.AddCell(new PdfPCell(new Phrase((s.MotivoNoCompetencia != string.Empty ? s.MotivoNoCompetencia : "No aplica"), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });

//                //    }
//                //}
//                //tbl3.AddCell(new PdfPCell(new Phrase("Rama de la fuente de trabajo:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl3.AddCell(new PdfPCell(new Phrase(r.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl3.AddCell(new PdfPCell(new Phrase("Giro de la fuente de trabajo:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl3.AddCell(new PdfPCell(new Phrase(g.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl3.AddCell(new PdfPCell(new Phrase("Describe brevemente las actividades de la empresa:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl3.AddCell(new PdfPCell(new Phrase(c.GiroObservaciones, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });

//                pdf.Add(tbl3);
//                pdf.Add(new Chunk("\n"));

//                pdf.Add(new Chunk("\n"));
//                phrase = new Phrase();
     
//                phrase.Add(new Chunk("Usted ha guardado exitosamente la cita para ratificar su solicitud de conciliación. La oficina del Centro de Conciliación Laboral del Estado de Guanajuato competente para conocer de su solicitud es la oficina en " + s.SedeCompetencia.Nombre + " con domicilio en " +domicilioSede+ ", misma que tiene un horario de atención de 08:30 a las 15:00 horas.", parrafo));
//                parag = new Paragraph(phrase);
//                parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
//                pdf.Add(parag);
//                pdf.Add(new Chunk("\n"));

//                pdf.Add(new Chunk("\n"));
//                phrase = new Phrase();
//                phrase.Add(new Chunk("Toda vez que usted ha selecionado llevar a cabo el procedimiento de ratificación de solicitud VÍA REMOTA, para continuar con el procedimiento debe seguir los siguientes pasos:", parrafo));
//                parag = new Paragraph(phrase); 
//                parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }      
//                pdf.Add(parag);
//                pdf.Add(new Chunk("\n"));
//                ///////////////////////////////////////////
//                List list = new List(List.ORDERED);
//                list.Add(new ListItem("Antes de realizar debe asegurarse de contar con acceso a una computadora o dipositivo móvil con pantalla y cámara para realizar la ratificación.", parrafo));
//                list.Add(new ListItem("Deberá ingresar a la fecha y hora que seleccionó para unirse a la videoconferencia a través de su navegador o de Zoom, no es necesario la descarga previa de la aplicación Zoom para acceder a la videoconferencia y tampoco tiene costo alguno el uso de la aplicación.", parrafo));
//                list.Add(new ListItem("El personal del Centro de Conciliación del Estado de Guanajuato, cotejará la información brindada para generarle su Solicitud de Conciliación Laboral misma que podrá identificar con el número de expediente que se le propocione. Asi mismo se le brindará un buzón electrónico para recibir notificaciones de su proceso de conciliación, se le brindarán los pormenores de su primer audiencia presencial (fecha, hora y lugar). ", parrafo));
//                //list.Add("");
//                //string text = "Lists";
//                //parag.Add(text);
//                //pdf.Add(parag);
//                pdf.Add(list);
//                ///////////////


//                pdf.Add(new Chunk("\n"));



//                phrase = new Phrase();
//                phrase.Add(new Chunk("Usted deberá ingresar a la audiencia a través de la liga en la fecha y hora exacta de celebración de esta. Tendra una tolerancia de ___  pasado dicho tiempo se tendrá por no presentado.", parrafo));
//                parag = new Paragraph(phrase);
//                parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
//                pdf.Add(parag);

//                //< li > primer elemento
//                //< li > segundo elemento
//                //< ol type = "i" >
//                //< li > segundo elemento.dato 1.
//                //< li > segundo elemento.dato 2.
//                //< li > segundo elemento.dato 3.
//                //< li > segundo elemento.dato 4.
//                //</ ol ></ li >
//                //< li > tercer elemento
//                //< li > cuarto elemento
//                //</ ol >
//                // , parrafo));




//                //var tbl4 = new PdfPTable(new float[] { 20f, 30f }) { WidthPercentage = 100 };
//                //tbl4.AddCell(new PdfPCell(new Phrase("CONTRAPARTE", subtitulo)) { Border = 0, Colspan = 2 });
//                //foreach (PrecapturaContrapartes cnt in ArrayC)
//                //{
//                //    tbl4.AddCell(new PdfPCell(new Phrase("Nombre:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //    tbl4.AddCell(new PdfPCell(new Phrase(cnt.Nombre + " " + cnt.PrimerApellido + " " + cnt.SegundoApellido + " " + cnt.RazonSocial, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });

//                //}
//                //tbl4.AddCell(new PdfPCell(new Phrase("Domicilio:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
//                //tbl4.AddCell(new PdfPCell(new Phrase(c.PrecapturaDomicilio.Calle + " " + c.PrecapturaDomicilio.NumeroExterior + (c.PrecapturaDomicilio.NumeroInterior != null && c.PrecapturaDomicilio.NumeroInterior != string.Empty && c.PrecapturaDomicilio.NumeroInterior != "" ? ", Interior " + c.PrecapturaDomicilio.NumeroInterior.ToString() : "") + ", " + c.PrecapturaDomicilio.ColoniaCapturada + ", " + c.PrecapturaDomicilio.Municipio.Nombre + ", " + c.PrecapturaDomicilio.Entidad.Nombre + ", CP " + c.PrecapturaDomicilio.CP + (c.PrecapturaDomicilio.ReferenciaCalles != string.Empty ? ", " + c.PrecapturaDomicilio.ReferenciaCalles : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_JUSTIFIED });

//                //pdf.Add(tbl4);
//                //pdf.Add(new Chunk("\n"));
//                ////pdf.Add(new Chunk("\n"));
//                //phrase = new Phrase();
//                //phrase.Add(new Chunk("", parrafo));
//                //parag = new Paragraph(phrase);
//                //pdf.Add(parag);

//                //phrase = new Phrase();
//                //phrase.Add(new Chunk("Para dar seguimiento a su trámite debe presentarse al Centro de Conciliación Laboral Sede " + sede.Nombre + ", ubicado en " + domicilioSede, parrafoBold));

//                //parag = new Paragraph(phrase);
//                //parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
//                //pdf.Add(parag);
//                //pdf.Add(new Chunk("\n"));

//                //phrase = new Phrase();
//                //phrase.Add(new Chunk("Conforme al artículo 735 de la Ley Federal del Trabajo tiene tres (3) días hábiles a partir de este momento para ratificar la solicitud, deberá presentar su identificación oficial.", parrafoBold));

//                //parag = new Paragraph(phrase);
//                //parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
//                //pdf.Add(parag);
//                //pdf.Add(new Chunk("\n"));

//                //phrase = new Phrase();
//                //phrase.Add(new Chunk("ESTA NO ES UNA SOLICITUD DE CONCILIACIÓN LABORAL", parrafoBold));
//                //parag = new Paragraph(phrase);
//                //parag.SetAlignment("Center");
//                //pdf.Add(parag);
//                //pdf.Add(new Chunk("\n"));
//            }
//            catch (Exception ex)
//            {
//                //return ex.Message;
//            }
//            //return sRutaPDF;
//        }

//    }
//}