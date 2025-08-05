using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaCCL.PDF
{
    public class pdfAcuseBuzon2
    {
        public static void PageImage(Document pdf)
        {

            // MemoryStream ms = new MemoryStream();
            ///PdfWriter writer = PdfWriter.GetInstance(pdf, ms);
            pdf.SetPageSize(PageSize.Letter);//Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Acuse de buzón electrónico");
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
            tbl.AddCell(new PdfPCell(new Phrase("Asunto:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Acuse de solicitud de conciliación laboral", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Fecha y hora:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("08 de marzo de 2021 13:30 horas.", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Folio de la solicitud:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("1/2021/LN", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Número de expediente:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("00001/2021/LN/SCL", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            //tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
            pdf.Add(tbl);
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Persona física o moral", subtitulo) { Alignment = Element.ALIGN_LEFT });
            pdf.Add(new Paragraph("En atención a su solicitud de conciliación laboral con John Dao S.A. de C.V  se informa que su Audiencia para desahogar el proceso será el lunes 22 de marzo de 2021 las 10:00 horas, en la sala 1 del Centro de Conciliación Laboral sede León, ubicada en domicilio conocido, León, Guanajuato.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Paragraph("Cabe mencionar que el solicitante proporcionó los siguientes documentos como parte de su solicitud, siendo los que se mencionan a continuación: recibo de nómina, INE.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Centro de Conciliación Laboral sede (Celaya, León, Guanajuato, Irapuato), Guanajuato.", parrafo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Chunk("\n"));
            //writer.Close();
            //pdf.Close();
        }
    }
}
