using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CCL.BusinessEntities;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Globalization;

namespace SistemaCCL.PDF
{
    public class pdfAcuseNoConciliacion
    {
        private static string GetContraparte(Solicitud Sol)
        {
            string Nombre = "";

            foreach (Contraparte con in Sol.Contrapartes)
            {
                Nombre = Nombre + con.Nombre + ", ";
            }

            Nombre = Nombre.Substring(Nombre.Length - 1, 1);
            return Nombre;
        }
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

        public static void PageTable(Document pdf, Solicitud Sol, PdfWriter writer)
        {
            // MemoryStream ms = new MemoryStream();
            ///PdfWriter writer = PdfWriter.GetInstance(pdf, ms);
            pdf.SetPageSize(PageSize.Letter);//Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Convenio de No Conciliación");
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

            Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo_sg.png"}");
            logo.ScaleToFit(150f, 150f);

            var tbl = new PdfPTable(new float[] { 10f, 50f, 40f }) { WidthPercentage = 100 };
            tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tbl.AddCell(new PdfPCell(new Phrase(" ", subtitulo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 2 });
            tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Número de Identificación Único:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Buzón Electrónico", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Buzón Electrónico", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });

            tbl.AddCell(new PdfPCell(new Phrase("Fecha y hora:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase(Sol.FechaHoraSolicitud.Day.ToString() + " de " +
                                GetNombreMes(Sol.FechaHoraSolicitud.Month) + " de " +
                                Sol.FechaHoraSolicitud.Year.ToString() + " " + Sol.FechaHoraSolicitud.Hour.ToString() + ":" +
                                Sol.FechaHoraSolicitud.Minute.ToString() + " horas.", parrafo))
            { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Folio de la solicitud:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase(Sol.FolioSolicitud, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Número de expediente:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase(Sol.NumeroExpediente, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            //tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
            pdf.Add(tbl);
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Persona física o moral", subtitulo) { Alignment = Element.ALIGN_LEFT });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("En atención a su solicitud de conciliación laboral con " +
                     GetContraparte(Sol) + "  se informa que es de INCOMPETENCIA para este Centro de Conciliación Laboral con:", parrafo)
            { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Incompetencia por rama", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("base en el artículo xxx de la Ley xxxxxx donde señala que por su giro queda fuera de la jurisdicción para su atención.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Incompetencia por excepciones", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("base en el artículo Artículo 685 Ter.- Quedan exceptuados de agotar la instancia conciliatoria, cuando se trate de conflictos inherentes a: I. Discriminación en el empleo y ocupación por embarazo, así como por razones de sexo, orientación sexual, raza, religión, origen étnico, condición social o acoso u hostigamiento sexual; II. Designación de beneficiarios por muerte; III. Prestaciones de seguridad social por riesgos de trabajo, maternidad, enfermedades, invalidez, vida, guarderías y prestaciones en especie y accidentes de trabajo; IV. La tutela de derechos fundamentales y libertades públicas, ambos de carácter laboral, entendidos en estos rubros los relacionados con: a) La libertad de asociación, libertad sindical y el reconocimiento efectivo de la negociación colectiva; b) Trata laboral, así como trabajo forzoso y obligatorio, y c) Trabajo infantil. Para la actualización de estas excepciones se debe acreditar la existencia de indicios que generen al tribunal la razonable sospecha, apariencia o presunción de que se están vulnerando alguno de estos derechos; V. La disputa de la titularidad de contratos colectivos o contratos ley, y VI. La impugnación de los estatutos de los sindicatos o su modificación.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Centro de Conciliación Laboral sede (Celaya, León, Guanajuato, Irapuato), Guanajuato.", parrafo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Chunk("\n"));
            //writer.Close();
            //pdf.Close();
        }
    }
}
