using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CCL.BusinessEntities;
using CCL.BusinessLogic;
using System.Collections.Generic;

namespace SistemaCCL.PDF
{
    public class pdfConvenioDiferidoFisFis
    {
        public static void PageConvenioDiferidoFisFis(Document pdf, Solicitud Sol, Sede Se, Sala Sa, List<Contraparte> lstContra, Int32 TipoIdentificacionTrab, string NumeroIdentificacionTrabajador, double SalarioDiario, double TiempoAntiguedad, Int16 AntiguedadMeses, Int16 AntiguedadDias, ConvenioDiferido[] lstConvDiferido, PdfWriter writer)  //double CantidadAPagar,  DateTime FechaPago, double CantidadIncumplimiento
        {
            #region Consultar datos del Convenio
            string NombreBuzon = UtileriasBL.GetNombreBuzon(Sol);
            string QrCodeRuta = @"C:\CCLArchivos\IMG\";
            string NombreTrabajador = UtileriasBL.GetNombreTrabajador(Sol.Solicitantes, lstContra);     //Sol.Contrapartes
            string NombrePatron = UtileriasBL.GetNombrePatron(Sol.Solicitantes, lstContra);    // Sol.Contrapartes
            string OcupacionTrabajador = UtileriasBL.GetOcupacionTrabajador(Sol.Solicitantes, Sol.Contrapartes);
            string AnioActualTexto = UtileriasBL.ObtieneAnioATexto(DateTime.Now.Year).ToUpper();
            string DíaActualTexto = UtileriasBL.ObtieneDiaATexto(DateTime.Now.Day);
            string CiudadTrabajador = UtileriasBL.GetCiudad(Sol.Solicitantes, Sol.Contrapartes, true);
            string DireccionTrabajador = UtileriasBL.GetDireccion(Sol.Solicitantes, Sol.Contrapartes, true);
            string ColoniaTrabajador = UtileriasBL.GetColonia(Sol.Solicitantes, Sol.Contrapartes, true);
            string EstadoCivil = UtileriasBL.GetEstadoCivil(Sol.Solicitantes, Sol.Contrapartes, true);
            int AniosEdad = UtileriasBL.GetAniosEdad(Sol.Solicitantes, Sol.Contrapartes, true);

            string CiudadPatron = UtileriasBL.GetCiudad(Sol.Solicitantes, Sol.Contrapartes, false);
            string DireccionPatron = UtileriasBL.GetDireccion(Sol.Solicitantes, Sol.Contrapartes, false);
            string ColoniaPatron = UtileriasBL.GetColonia(Sol.Solicitantes, Sol.Contrapartes, false);
            string RepresentanteLegal = UtileriasBL.GetRepresentante(Sol.Solicitantes, lstContra, false);
            string MesActual = UtileriasBL.GetNombreMes(DateTime.Now.Month).ToUpper();
            string NumIdentificacion = UtileriasBL.GetNumeroIden(Sol.Solicitantes, Sol.Contrapartes, true, NumeroIdentificacionTrabajador);
            string GiroContraparte = UtileriasBL.GetGiroActividad(Sol.Solicitantes, Sol.Contrapartes);
            string ExpedidaPor = UtileriasBL.IdentificacionExpedidaPor(TipoIdentificacionTrab);
            string NombreIdentificacion = UtileriasBL.GetNombreIdentificacion(TipoIdentificacionTrab);

            #endregion

            //string CantidadAPagarLetra = UtileriasBL.GenerarCantidadALetra(CantidadAPagar);
            //string MesPago = UtileriasBL.GetNombreMes(FechaPago.Month);
            string CantidadIncumplimientoLetra = UtileriasBL.GenerarCantidadALetra(0.0);
            double CantidadIncumplimiento = 0.0;
            if (lstConvDiferido != null && lstConvDiferido.Length >0)
            {
                CantidadIncumplimiento = double.Parse(lstConvDiferido[0].CantidadXIncumplimiento.ToString());
                CantidadIncumplimientoLetra = UtileriasBL.GenerarCantidadALetra(CantidadIncumplimiento);
            }
            

            if (!System.IO.Directory.Exists(QrCodeRuta))
            {
                System.IO.Directory.CreateDirectory(QrCodeRuta);
            }

            byte[] bQrCode = null;

            QrCodeRuta = CCL.BusinessLogic.UtileriasBL.GenerarQRCodeConciliacion(Sol.NumeroExpediente, Sol.SolicitudID.ToString(), Sol.SedeCompetencia.Nombre, QrCodeRuta, out bQrCode, 100, 100);

            // MemoryStream ms = new MemoryStream();
            ///PdfWriter writer = PdfWriter.GetInstance(pdf, ms);
            pdf.SetPageSize(PageSize.Legal);//Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Convenio de Conciliación CHEQUE 1F-1M");
            //pdf.Open();

            BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, true);
            iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 16f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
            iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 12f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

            BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
            iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 10f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

            BaseFont _detalle = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
            iTextSharp.text.Font detalle = new iTextSharp.text.Font(_detalle, 10f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            //iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(Path.Combine("img", "logo_sg.png"));

            //Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\LOGO-CCL-ESFERA-B.png"}");
            //logo.ScaleToFit(100f, 100f);
            Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo\ccl_oficial.png"}");
            logo.ScaleToFit(110f, 110f);
            Image qr = Image.GetInstance(QrCodeRuta);
            qr.ScaleToFit(90f, 90f);

            //var tblQr = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            //tblQr.AddCell(new PdfPCell(qr) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            //pdf.Add(tblQr);

            var tbl = new PdfPTable(new float[] { 1, 3, 1 }) { WidthPercentage = 100 };
            tbl.AddCell(new PdfPCell(logo) { Border = 0, Rowspan = 4, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl.AddCell(new PdfPCell(new Phrase("AUDIENCIA: CONCILIACIÓN PREJUDICIAL", detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
            tbl.AddCell(new PdfPCell(qr) { Border = 0, Rowspan = 4, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("SOLICITUD: " + Sol.NumeroExpediente, detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
            tbl.AddCell(new PdfPCell(new Phrase("TRABAJADOR: " + NombreTrabajador, detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
            tbl.AddCell(new PdfPCell(new Phrase("PATRON: " + NombrePatron, detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });

            pdf.Add(tbl);
            pdf.Add(new Chunk("\n"));
            //var tbl1 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            //tbl1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

            pdf.Add(new Chunk("\n"));
            var phrase = new Phrase();
            phrase.Add(new Chunk("En la Ciudad de " + Se.Nombre + ", Estado de Guanajuato, ", parrafo));
            phrase.Add(new Chunk("SIENDO LAS " + DateTime.Now.Hour.ToString() + " HORAS CON " + DateTime.Now.Minute.ToString("00") +
                                    " MINUTOS DEL DÍA " + DateTime.Now.Day.ToString("00") + " DE " + MesActual + " DEL AÑO " + DateTime.Now.Year.ToString() + " " + AnioActualTexto, detalle));

            phrase.Add(new Chunk(", " +
                                   "bajo la Fe Pública del C. LIC. " + (Sa != null && Sa.Conciliador != null ? Sa.Conciliador.Nombre + " " + Sa.Conciliador.PrimerApellido + " " + Sa.Conciliador.SegundoApellido : "") +
                                   ", CONCILIADOR adscrito a la Delegación Regional " + Se.Nombre + ", del Centro de Conciliación Laboral del Estado de " +
                                   "Guanajuato, quien se encuentra legalmente en funciones; ", parrafo));



            phrase.Add(new Chunk(" comparece el trabajador C. " + NombreTrabajador + ",  quien se identifica con " + NombreIdentificacion +
                                   " " + ExpedidaPor + " con número de identificación " + (NumIdentificacion != string.Empty ? NumIdentificacion : "______________________") + 
                                   ", documento de que se da fe de tener a la vista en original, así mismo comparece el C. " + 
                                   (RepresentanteLegal != null && RepresentanteLegal != string.Empty ? RepresentanteLegal : "_____________________________________________") + ", " +
                                   "quien manifiesta ser la parte patronal " + (NombrePatron != string.Empty ? NombrePatron : "_______________________________________") + 
                                   " y que para acreditarlo exhibe original y copia de ACTA CONSTITUTIVA/PODER NOTARIAL/CARTA PODER, ", detalle));



            phrase.Add(new Chunk(" documentos de los que se deja copia en el presente expediente. EL CONCILIADOR CERTIFICA.- ", detalle));

            phrase.Add(new Chunk("De acuerdo a la documentación exhibida y con fundamento en lo dispuesto por el artículo  684-E Fracción VIII y 684-I Fracción Primera de la Ley Federal del Trabajo se reconoce " +
                                   "la personalidad con la que comparecen las partes a la suscripción del presente convenio, ordenándose agregar copia simple de los documentos descritos, previo cotejo con su original, " +
                                   "y devolviéndose los originales a los interesados.- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -", parrafo));


            Paragraph parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
            pdf.Add(parag);

            phrase = new Phrase();
            phrase.Add(new Chunk("Una vez agotada la ", parrafo));
            phrase.Add(new Chunk("AUDIENCIA DE CONCILIACIÓN PREJUDICIAL", detalle));

            phrase.Add(new Chunk(", los comparecientes manifiestan que es su interés la celebración de un ", parrafo));
            phrase.Add(new Chunk("CONVENIO", detalle));
            phrase.Add(new Chunk(" de terminación de la relación laboral, el cual sujetan al tenor de las siguientes declaraciones y clausulas:", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
            pdf.Add(parag);

            pdf.Add(new Paragraph("DECLARACIONES:", subtitulo)
            { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Chunk("\n"));

            phrase = new Phrase();
            phrase.Add(new Chunk("Manifiesta el trabajador, C. " + NombreTrabajador + ". ", detalle));
            phrase.Add(new Chunk("Que se identifica con " + NombreIdentificacion + ", manifiesta ser mexicano, de " + (AniosEdad > 0 && AniosEdad < 100 ? AniosEdad.ToString() : "________") + " años de edad, ", parrafo));
            phrase.Add(new Chunk("estado civil " + EstadoCivil + ", originario de " + CiudadTrabajador + " con domicilio en " + DireccionTrabajador + " Col. " + ColoniaTrabajador + "; de ocupación " + (OcupacionTrabajador != null && OcupacionTrabajador != string.Empty ? OcupacionTrabajador : "__________________;"), detalle));
            phrase.Add(new Chunk(" Que cuenta con una antigüedad de ", parrafo));
            phrase.Add(new Chunk(TiempoAntiguedad + " años " + (AntiguedadMeses.ToString() != null && AntiguedadMeses.ToString() != string.Empty ? AntiguedadMeses.ToString() + " meses " : "") + (AntiguedadDias.ToString() != null && AntiguedadDias.ToString() != string.Empty ? AntiguedadDias.ToString() + " días" : ""), detalle));
            phrase.Add(new Chunk(", percibiendo un", parrafo));
            phrase.Add(new Chunk(" salario diario", detalle));
            phrase.Add(new Chunk(" de $" + SalarioDiario.ToString() + "; - - - - - - - - - - - - - - - - - - - - - - - - -", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
            pdf.Add(parag);

            phrase = new Phrase();
            phrase.Add(new Chunk("Manifiesta la parte patronal por conducto del C. " + RepresentanteLegal, detalle));
            phrase.Add(new Chunk(", que señala como domicilio de la fuente de trabajo, el ubicado en " + CiudadPatron + ", " + DireccionPatron + " " + ColoniaPatron + ", así mismo declara que el giro de la empresa o fuente de trabajo es " + (GiroContraparte != null && GiroContraparte != string.Empty ? GiroContraparte : "____________________________________") +
                "- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -" +
                "Ambas partes están de acuerdo con las declaraciones realizadas por cada una de ellas. - - - - - ", parrafo));

            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
            pdf.Add(parag);
                       
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("CLAUSULAS:", subtitulo)
            { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Chunk("\n"));

            phrase = new Phrase();
            phrase.Add(new Chunk("PRIMERA", detalle));
            phrase.Add(new Chunk(".- Manifiestan ambas partes que con fecha " +
                                Sol.FechaHoraSolicitud.Day.ToString() + " de " +
                                UtileriasBL.GetNombreMes(Sol.FechaHoraSolicitud.Month) + " de " +
                                Sol.FechaHoraSolicitud.Year.ToString() + " " + Sol.FechaHoraSolicitud.Hour.ToString() + ":" +
                                Sol.FechaHoraSolicitud.Minute.ToString("00") + " horas." + " dan por terminada la relación laboral que les unía, con fundamento en lo dispuesto por el Artículo 53 Fracción I, de la Ley Federal del Trabajo en vigor. - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -", parrafo));


            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
            pdf.Add(parag);

            phrase = new Phrase();
            phrase.Add(new Chunk("SEGUNDA", detalle));
            string CadSegunda = ".- Expresan ambas partes que han llegado a un convenio que finiquita la relación laboral que les unió, por tal motivo la parte patronal hace entrega al trabajador ";

            string CadPagosDiferidos="";
            foreach (ConvenioDiferido Cdif in lstConvDiferido)
            {
                CadPagosDiferidos = CadPagosDiferidos + "la cantidad de $" + Cdif.CantidadPago.ToString() +
                                " (" + UtileriasBL.GenerarCantidadALetra(double.Parse(Cdif.CantidadPago.ToString())) + "), ";
                CadPagosDiferidos = CadPagosDiferidos + "misma que será pagadera de la siguiente manera, en FECHA " + Cdif.FechaPago.Day.ToString() +
                " DEL MES DE " + UtileriasBL.GetNombreMes(Cdif.FechaPago.Month).ToUpper() + " DEL AÑO " + Cdif.FechaPago.Year.ToString() + " EN (EFECTIVO, CHEQUE, TRANSFERENCIA). ";
            }

            CadSegunda = CadSegunda + CadPagosDiferidos + "Cantidad que cubre los conceptos que a continuación se detallan: INDEMNIZACIÓN, PARTES PROPORCIONALES DE: VACACIONES, PRIMA VACACIONAL, AGUINALDO, ANTIGÜEDAD, Y GRATIFICACION ESPECIAL POR LOS SERVICIOS PRESTADOS.- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -";

            phrase.Add(new Chunk(CadSegunda, parrafo));

            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
            pdf.Add(parag);

            phrase = new Phrase();
            phrase.Add(new Chunk("TERCERA", detalle));
            phrase.Add(new Chunk(".- Pactando como cláusula penal, para el caso del incumplimiento del convenio, el pago de la cantidad de $" + CantidadIncumplimiento.ToString() + " (" + CantidadIncumplimientoLetra + ") por cada día natural de mora que transcurra y hasta el cumplimiento total del convenio.- - - - - - - - - - - - - - - - - - - - - - - - - - - - ", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
            pdf.Add(parag);

            phrase = new Phrase();
            phrase.Add(new Chunk("CUARTA", detalle));
            phrase.Add(new Chunk(".- Manifiesta el C. " + NombreTrabajador + " en calidad de trabajador que está de acuerdo con el convenio y que acepta la cantidad que le es entregada, y que no tiene ni se reserva derecho o acción alguna sobre pago de alguna prestación laboral porque a la fecha, las mismas están cubiertas, y no queda acción alguna que ejercitar con posterioridad a esta fecha en contra de la parte patronal.- - - - - - - - - - - - - - - - - - - - - - - - - - - - ", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
            pdf.Add(parag);

            phrase = new Phrase();
            phrase.Add(new Chunk("QUINTA", detalle));
            phrase.Add(new Chunk(".- Así mismo manifiesta la parte patronal, que tampoco se reserva acción alguna en contra del ", parrafo));
            phrase.Add(new Chunk("TRABAJADOR", detalle));
            phrase.Add(new Chunk(" que hacer valer con posterioridad ya sea de carácter CIVIL, MERCANTIL, PENAL, ADMINISTRATIVO, LABORAL o  de cualquier otra índole, por lo que se otorga recibo total de finiquito tan amplio como el  derecho procede.- - - - - - - - - - - - - - - - - - - -  ", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
            pdf.Add(parag);

            phrase = new Phrase();
            phrase.Add(new Chunk("SEXTA", detalle));
            phrase.Add(new Chunk(".- Los comparecientes solicitan de este Centro de Conciliación Laboral del Estado de Guanajuato, la ratificación del presente convenio y su aprobación en términos de lo que disponen los artículos 33 y 987 de la Ley Federal del Trabajo. - - - - - - - - - - - - - - - - - - - - - - - - ", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
            pdf.Add(parag);

            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("CONCILIADOR", detalle) { Alignment = Element.ALIGN_CENTER });

            pdf.Add(new Chunk("\n"));
            var tbl2 = new PdfPTable(new float[] { 1, 1 }) { WidthPercentage = 100 };
            tbl2.AddCell(new PdfPCell(new Phrase("NOMBRE Y FIRMA DEL TRABAJADOR                            NOMBRE Y FIRMA DE LA PARTE PATRONAL", detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 2 });
            pdf.Add(tbl2);


            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("RATIFICACIÓN DE CONVENIO", subtitulo) { Alignment = Element.ALIGN_LEFT });

            pdf.Add(new Chunk("\n"));
            phrase = new Phrase();


            string CadenaRatificacionPagos = "En la Ciudad de " + Se.Nombre + ", Guanajuato, siendo las " + DateTime.Now.Hour.ToString() + " horas del día " + DateTime.Now.Day.ToString() + " del mes de " + UtileriasBL.GetNombreMes(DateTime.Now.Month).ToUpper() +
                                " de  " + DateTime.Now.Year.ToString() + " " + AnioActualTexto + " y bajo la Fe Pública del C. LIC. " + (Sa != null && Sa.Conciliador != null ? Sa.Conciliador.Nombre + " " + Sa.Conciliador.PrimerApellido + " " +
                                Sa.Conciliador.SegundoApellido : "") + ", CONCILIADOR adscrito a la Delegación Regional " + Se.Nombre + ", del Centro de Conciliación Laboral del Estado de Guanajuato, quien se encuentra legalmente en funciones, se hace constar que comparece el  C. " +
                                   NombreTrabajador + " en calidad de trabajador  quien se identifica con el  documento descrito en el proemio de la comparecencia de la audiencia de conciliación laboral que antecede; así mismo comparece por la parte patronal el C." +
                                   RepresentanteLegal + ", manifiestan los comparecientes que el motivo de la presente es ratificar " +
                                   "en todas y cada una de sus partes el convenio celebrado en forma individual ante este Centro de Conciliación Laboral del Estado de Guanajuato. EL CONCILIADOR CERTIFICA.- " +
                                   "Tener a los comparecientes por hechas sus manifestaciones y por ratificando el convenio celebrado ante este Centro de Conciliación  Laboral del Estado de Guanajuato, en todas y cada de sus partes. " +
                                   "Además se les tiene a ambas partes por " +
                                   "identificándose a satisfacción de este Centro de Conciliación Laboral del Estado de Guanajuato, agregándose al presente expediente copia de las identificaciones y documentos presentados. " +
                                   "Así mismo, EL CONCILIADOR aprueba en todas y cada una de sus partes el convenio que forma parte de la presente, por no ser contrario a derecho y encontrarse en apego de lo dispuesto por los artículos 33 y 987 de la Ley Federal del Trabajo, " +
                                   "elevándose a la categoría de cosa juzgada o sentencia ejecutoriada y obligándose a las partes a estar y pasar por él en todo tiempo. - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -";
                                  
            phrase.Add(new Chunk(CadenaRatificacionPagos + "\n", parrafo));

            phrase.Add(new Chunk("Se hace constar que la parte patronal se compromete a hacer entrega " + CadPagosDiferidos + " al trabajador, el C." + NombreTrabajador, parrafo));
           
            //CadenaRatificacionPagos = CantidadAPagar.ToString() + " (" + CantidadAPagarLetra + ") misma que será pagadera de la siguiente manera, en fecha " +
            //                       FechaPago.Day.ToString() + " DEL MES DE " + MesPago + " DEL AÑO " + FechaPago.Year.ToString() + " (EN EFECTIVO, CHEQUE, TRANSFERENCIA)  " +
            //                       NombreTrabajador, parrafo)) ;

            
            phrase.Add(new Chunk(", a su entera conformidad pactando como cláusula penal, para el caso del incumplimiento del convenio, el pago de la cantidad de $" + CantidadIncumplimiento.ToString() + 
                " (" + CantidadIncumplimientoLetra + ") por cada día de mora que transcurra y hasta el cumplimiento total del convenio."  , detalle));


            phrase.Add(new Chunk(" Firmando al margen y al calce para debida constancia." +
                                   "Concluido el convenio se ordena el archivo definitivo del presente expediente.- Con lo anterior se da por terminada la presente comparecencia levantándose para contancia el acta que firman en ella los que intervinieron y quisieron hacerlo. " +
                                   " Se ordena agregar las presentes constancias al expediente con número de solicitud " + Sol.NumeroExpediente + ".- DOY FE.- - - - - - -  ", parrafo));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
            pdf.Add(parag);
            pdf.Add(new Chunk("\n"));
            if (DateTime.Now.Year == 2022)
            {
                pdf.Add(new Paragraph(Se.Nombre + ", Guanajuato; a " + DíaActualTexto.ToLower() + " de " +
                                UtileriasBL.GetNombreMes(DateTime.Now.Month).ToLower() + " de " +
                                AnioActualTexto.ToLower() + ", \"2022, Año del Festival Internacional Cervantido 50 años de diálogo cultural.\"", parrafo)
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
            pdf.Add(new Paragraph("CONCILIADOR", detalle) { Alignment = Element.ALIGN_CENTER });

            pdf.Add(new Chunk("\n"));
            var tbl4 = new PdfPTable(new float[] { 1, 1 }) { WidthPercentage = 100 };
            tbl4.AddCell(new PdfPCell(new Phrase("NOMBRE Y FIRMA DEL TRABAJADOR                            NOMBRE Y FIRMA DE LA PARTE PATRONAL", detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 2 });
            pdf.Add(tbl4);

            pdf.Add(new Chunk("\n"));



            //writer.Close();
            //pdf.Close();
        }

    }
}
