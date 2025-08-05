using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CCL.BusinessEntities;
using System.Globalization;

namespace SistemaCCL.PDF
{
    public class pdfConstaNOConciliacion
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

            if( Sol != null && Sol.Solicitantes != null && Sol.Solicitantes.Count > 0)
            {
                nombreBuzon = Sol.Solicitantes[0].TipoPersonaID == 1 ? Sol.Solicitantes[0].Persona.CURP :
                              Sol.Solicitantes[0].Empresa.RFC;
            }

            return nombreBuzon;
        }

        private readonly static string _lopsem = "";

        public static void PageConstanciaNo(Document pdf, Solicitud Sol, Sede Se, Sala Sa, PdfWriter writer)
        {
            string NombreBuzon = GetNombreBuzon(Sol);
            string QrCodeRuta = @"C:\CCLArchivos\IMG\";

            if (!System.IO.Directory.Exists(QrCodeRuta))
            {
                System.IO.Directory.CreateDirectory(QrCodeRuta);
            }

            //byte[] bQrCode = null;

            //QrCodeRuta = CCL.BusinessLogic.UtileriasBL.GenerarQRCodeConciliacion(Sol.NumeroExpediente, Sol.SolicitudID.ToString(), Sol.SedeCompetencia.Nombre, QrCodeRuta, out bQrCode, 100,100);

            // MemoryStream ms = new MemoryStream();
            ///PdfWriter writer = PdfWriter.GetInstance(pdf, ms);
            pdf.SetPageSize(PageSize.Letter);//Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Convenio de No Conciliación");
            //pdf.Open();

            BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1250, true);
            iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 16f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
            iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 12f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

            BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
            iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 10f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

            BaseFont _detalle = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1250, true);
            iTextSharp.text.Font detalle = new iTextSharp.text.Font(_detalle, 12f, iTextSharp.text.Font.NORMAL, new BaseColor(255, 255, 255));

            //iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(Path.Combine("img", "logo_sg.png"));

            //Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\LOGO-CCL-ESFERA-B.png"}");
            //logo.ScaleToFit(100f, 100f);

            //Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\veda2024\veda_gto.jpg"}");
            //logo.ScaleToFit(110f, 110f);

            //var tbl = new PdfPTable(new float[] { 30, 10 }) { WidthPercentage = 100 }; 
            //tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT });
            //tbl.AddCell(new PdfPCell(new Phrase(" ", subtitulo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 2 });
            ////tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            //pdf.Add(tbl);
            var tbl1 = new PdfPTable(new float[] { 3, 4 }) { WidthPercentage = 40 };
            tbl1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tbl1.AddCell(new PdfPCell(new Phrase("Número de Identificación Único: ", parrafo)) { Border = 1,  HorizontalAlignment = Element.ALIGN_CENTER });
            tbl1.AddCell(new PdfPCell(new Phrase(Sol.NumeroExpediente, parrafo)) { Border = 1,  HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl1.AddCell(new PdfPCell(new Phrase("Buzón Electrónico ", parrafo)) { Border = 1,  HorizontalAlignment = Element.ALIGN_CENTER });
            tbl1.AddCell(new PdfPCell(new Phrase(NombreBuzon, parrafo)) { Border = 1,  HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl1.AddCell(new PdfPCell(new Phrase("Centro de Conciliación Laboral del Estado de Guanajuato ", parrafo)) { Border = 1,  HorizontalAlignment = Element.ALIGN_CENTER });
            tbl1.AddCell(new PdfPCell(new Phrase(Se.Nombre, parrafo)) { Border = 1,  HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl1.AddCell(new PdfPCell(new Phrase("Sala de Conciliación ", parrafo)) { Border = 1,  HorizontalAlignment = Element.ALIGN_CENTER });
            tbl1.AddCell(new PdfPCell(new Phrase(Sa.Nombre, parrafo)) { Border = 1,  HorizontalAlignment = Element.ALIGN_RIGHT });
            
            pdf.Add(tbl1);
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("CONSTANCIA DE NO CONCILIACIÓN", subtitulo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Chunk("\n"));
            var tbl2 = new PdfPTable(new float[] { 20f, 30f }) { WidthPercentage = 100 };
            //7 de enero se agrego fecha y hora como fecha de la constancia 
            tbl2.AddCell(new PdfPCell(new Phrase("Fecha y hora:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl2.AddCell(new PdfPCell(new Phrase(DateTime.Now.Day.ToString() + " de " +
                                GetNombreMes(DateTime.Now.Month) + " de " +
                                DateTime.Now.Year.ToString() + " " + DateTime.Now.Hour.ToString() + ":" +
                                DateTime.Now.ToString("00") + " horas.", parrafo))
                                { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            //tbl2.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl2.AddCell(new PdfPCell(new Phrase("Conciliador(a) responsable:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl2.AddCell(new PdfPCell(new Phrase((Sa != null && Sa.Conciliador != null ? Sa.Conciliador.Nombre + " " + Sa.Conciliador.PrimerApellido + " " + Sa.Conciliador.SegundoApellido : ""), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT }); 
            tbl2.AddCell(new PdfPCell(new Phrase("Folio de la solicitud:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl2.AddCell(new PdfPCell(new Phrase(Sol.FolioSolicitud, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            //tbl2.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl2.AddCell(new PdfPCell(new Phrase("Número de expediente:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl2.AddCell(new PdfPCell(new Phrase(Sol.NumeroExpediente, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            //7 de enero se bajo fecha de solicitud
            tbl2.AddCell(new PdfPCell(new Phrase("Fecha de solicitud:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl2.AddCell(new PdfPCell(new Phrase(Sol.FechaHoraSolicitud.Day.ToString() + " de " +
                                GetNombreMes(Sol.FechaHoraSolicitud.Month) + " de " +
                                Sol.FechaHoraSolicitud.Year.ToString() + " " + Sol.FechaHoraSolicitud.Hour.ToString() + ":" +
                                Sol.FechaHoraSolicitud.Minute.ToString("00") + " horas.", parrafo))
            { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            //7 de enero se solicita se agregue comparecencia de los solicitantes, ambos, acude solo el solicitante, ninguno
            //tbl2.AddCell(new PdfPCell(new Phrase("Comparecencia de los solicitantes:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            //tbl2.AddCell(new PdfPCell(new Phrase("", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            //tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
            pdf.Add(tbl2);
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Fundamento: Artículos 684-E Fracción VIII tercer párrafo y 684-F fracción VIII de la Ley Federal del Trabajo y artículos 2 Segundo Párrafo y 8 fracción I y VI de la Ley Orgánica del Centro de Conciliación Laboral del Estadio de Guanajuato.", parrafo)
            { Alignment = Element.ALIGN_JUSTIFIED });
            
            pdf.Add(new Paragraph("Motivación: Falta de acuerdo entre los interesados para negociar las prestaciones que derivan de la recisión del contrato del trabajo.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Se deja a salvo los derechos de las partes para solicitar una nueva fecha de audiencia en Términos del Artículo 684-E Fracción VIII último párrafo de la Ley Federal del Trabajo.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("De conformidad con los principios constitucionales de Legalidad, Imparcialidad, Confiabilidad, Eficacia, Objetividad, Profesionalismo, Transparencia y Publicidad, se expide la CONSTANCIA DE NO CONCILIACIÓN.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            
            pdf.Add(new Paragraph("Finalmente se dejan a salvo los derechos de los interesados para ejercer las acciones respectivas ante el Tribunal Laboral competente, en términos de los Artículos  123, apartado A, fracción XX de la Constitución Política de los Estados Unidos Mexicanos, 521 Fracción III, 670 Bis de la Ley Federal del Trabajo. Doy Fe. - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph((Sa != null && Sa.Conciliador != null && Sa.Conciliador.Nombre!= null ? Sa.Conciliador.Nombre + " " + Sa.Conciliador.PrimerApellido + " " + Sa.Conciliador.SegundoApellido : ""), parrafo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Paragraph("Conciliador.", parrafo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Chunk("\n"));

            Image qr = Image.GetInstance(QrCodeRuta);
            qr.ScaleToFit(100f, 100f);
            
            var tblQr = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            tblQr.AddCell(new PdfPCell(qr) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            pdf.Add(tblQr);

            //writer.Close();
            //pdf.Close();
        }

        //public static byte[] PageConstaNoConciliacion(Document pdf, Solicitud sol)
        //{
        //    string NombresContraparte = "";
        //    string RutaLogos = @"C:\CCLArchivos\IMG\";
            
        //    if (!System.IO.Directory.Exists(RutaLogos))
        //    {
        //        System.IO.Directory.CreateDirectory(RutaLogos);
        //    }

        //    byte[] bQrCode = null;

            
        //    if (sol.Contrapartes != null)
        //    {
        //        foreach (Contraparte con in sol.Contrapartes)
        //        {
        //            NombresContraparte = NombresContraparte + con.Nombre + ", ";
        //        }

        //    }


        //    var memoryStream = new MemoryStream();
        //    PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
        //    pdf.AddAuthor("Centro de Conciliación Laboral");
        //    pdf.AddTitle("Constancia No Conciliacion");
        //    pdf.Open();
        //    var fontStyle = FontFactory.GetFont("Arial", 12);

        //    BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1250, true);
        //    iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 35f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

        //    BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
        //    iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 12f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

        //    BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
        //    iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 10f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

        //    BaseFont _detalle = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1250, true);
        //    iTextSharp.text.Font detale = new iTextSharp.text.Font(_detalle, 12f, iTextSharp.text.Font.BOLD, new BaseColor(255, 255, 255));

        //    Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo_sg.png"}");
        //    logo.ScaleToFit(150f, 150f);

        //    var tbl = new PdfPTable(new float[] { 40f, 60f }) { WidthPercentage = 100 };
        //    tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
        //    tbl.AddCell(new PdfPCell(new Phrase("Centro de Conciliación Laboral Sede " + sol.SedeCompetencia.Nombre + ", Guanajuato", subtitulo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
        //    tbl.AddCell(new PdfPCell(new Phrase(sol.FechaHoraSolicitud.Day.ToString() + " de " + sol.FechaHoraSolicitud.Month.ToString() + " de " + sol.FechaHoraSolicitud.Year.ToString(), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
        //    //tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
        //    pdf.Add(tbl);


        //    //Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo_sg.png"}");
        //    logo.ScaleToFit(150f, 150f);
            

        //    // Create and add a Paragraph
        //    var p = new Paragraph("Expediente número:", new Font(Font.HELVETICA, 14));
        //    p.SpacingAfter = 10f;
        //    p.SetAlignment("RIGHT");
        //    pdf.Add(p);
        //    var p1 = new Paragraph(sol.NumeroExpediente, new Font(Font.HELVETICA, 14, Font.BOLD));  //"00001/2021/LN/SCL"
        //    p1.SpacingAfter = 15f;
        //    p1.SetAlignment("RIGHT");
        //    pdf.Add(p1);
            

        //    PdfPTable table1 = new PdfPTable(2);
        //    PdfPCell cell1 = new PdfPCell(new Phrase("Apertura"));
        //    cell1.Colspan = 2;

        //    cell1.HorizontalAlignment = 1; //0=Left, 1=Centre, 2=Right
        //    table1.TotalWidth = 400f;
        //    table1.LockedWidth = true;


        //    float[] anchoDeColumnas = new float[] { 100f, 300f };
        //    table1.SetWidths(anchoDeColumnas);
        //    //float[] widths = new float[] { 100f, 400f };
        //    cell1.Border = PdfPCell.NO_BORDER;
        //    table1.AddCell(cell1);

        //    table1.AddCell("Fecha");
        //    table1.AddCell(sol.FechaHoraSolicitud.Day.ToString() + " de " +
        //                    GetNombreMes(sol.FechaHoraSolicitud.Month) + " de " +
        //                    sol.FechaHoraSolicitud.Year.ToString());
        //          //"08 de marzo de 2021");
        //    table1.AddCell("Hora");
        //    table1.AddCell(sol.FechaHoraSolicitud.TimeOfDay.ToString() );  //"13:30 horas"
        //    table1.AddCell("Lugar");
        //    table1.AddCell("Centro de Conciliación Laboral sede " +
        //                    sol.SedeCompetencia.Nombre + " Guanajuato");
        //    table1.AddCell("Contenido");
        //    table1.AddCell((sol.Solicitantes != null && sol.Solicitantes.Count > 0 ? sol.Solicitantes[0].Persona.Nombre : "") +

        //                   " VS " + NombresContraparte);

        //    table1.SpacingAfter = 50f;
        //    table1.DefaultCell.Border = Rectangle.NO_BORDER;
        //    pdf.Add(table1);
        //    pdf.Close();
        //    return memoryStream.ToArray();
        //}
       
    }
}