using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CCL.BusinessEntities;
using CCL.BusinessLogic;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CCL.BusinessEntities;
using System.Globalization;

namespace SistemaCCL.PDF
{
    public class PdfAvisoPrivacidad_2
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

        public static void PageTable(Document pdf, Solicitud Sol, Sede Se, PdfWriter writer)
        {
            string DomicilioSede = "";
            DomicilioSede = UtileriasBL.ObtieneDomicilioSede(Se);

            // MemoryStream ms = new MemoryStream();
            ///PdfWriter writer = PdfWriter.GetInstance(pdf, ms);
            pdf.SetPageSize(PageSize.Letter);//Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Aviso de Privacidad");
            //pdf.Open();

            BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1250, true);
            iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 16f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
            iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 14f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
            iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 12f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

            BaseFont _detalle = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1250, true);
            iTextSharp.text.Font detalle = new iTextSharp.text.Font(_detalle, 12f, iTextSharp.text.Font.BOLD, new BaseColor(255, 255, 255));

            //iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(Path.Combine("img", "logo_sg.png"));

            //Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo_sg.png"}");
            //logo.ScaleToFit(150f, 150f);

            var tbl = new PdfPTable(new float[] { 10f, 50f, 40f }) { WidthPercentage = 100 };
            tbl.AddCell(new PdfPCell(new Phrase(" ")) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tbl.AddCell(new PdfPCell(new Phrase(" ", subtitulo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 2 });
            tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Asunto:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Aviso de privacidad", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Fecha y hora:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase(Sol.FechaHoraSolicitud.Day.ToString() + " de " +
                                GetNombreMes(Sol.FechaHoraSolicitud.Month) + " de " +
                                Sol.FechaHoraSolicitud.Year.ToString() + " " + Sol.FechaHoraSolicitud.Hour.ToString() + ":" +
                                    Sol.FechaHoraSolicitud.Minute.ToString() + " horas.", parrafo))
            { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            //tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
            pdf.Add(tbl);
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Con fundamento en lo dispuesto en los artículos 3 fracción I,34,35,36,37,39,40,42, así como" +
                "lo dispuesto en el Título Tercero, Capítulo Primero de la Ley de Protección de Datos Personales en Posesión de Sujetos Obligados para el" +
                "Estado de Guanajuato el 14 de Julio de 2017, se hace de su conocimiento lo siguiente:", parrafo)
            { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("El Centro de Conciliación Laboral del Gobierno del Estado de Guanajuato, a través de la subsecretaría " +
                "del Trabajo y Previsión Social. ", parrafo)
            { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph(DomicilioSede, parrafo)
            { Alignment = Element.ALIGN_JUSTIFIED });

            pdf.Add(new Chunk("\n"));
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Los datos solicitados mediante encuestas de opinión son utilizados únicamente para el mejoramiento" +
                "en la calidad del servicio. En el caso de las consultas por correo electrónico, vía telefónica o de manera personal, únicamente" +
                "se utilizan para proporcionar una retroalimentación en la respuesta, acorde a la consulta; y para generar reportes generalizados" +
                " de atención . En estos casos, no generan ningún tipo de relación jurídico.fiscal.", parrafo)
            { Alignment = Element.ALIGN_JUSTIFIED });

            pdf.Add(new Chunk("\n"));
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Centro de Conciliación Laboral sede " + Sol.SedeCompetencia.Nombre + ", Guanajuato.", parrafo) { Alignment = Element.ALIGN_CENTER });  //(Celaya, León, Guanajuato, Irapuato)
            pdf.Add(new Chunk("\n"));
            //writer.Close();
            //pdf.Close();
        }
    }
}
