using System;
using System.IO;
using System.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;


namespace SistemaCCL.PDF
{
    public class Page5
    {
        public static void PageFonts(Document pdf, PdfWriter writer)
        {
            // MemoryStream ms = new MemoryStream();
            ///PdfWriter writer = PdfWriter.GetInstance(pdf, ms);
            pdf.SetPageSize(PageSize.Letter);//Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Acuse de solictud de conciliación laboral");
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

            var tbl = new PdfPTable(new float[] { 50f, 50f }) { WidthPercentage = 100 };
            tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tbl.AddCell(new PdfPCell(new Phrase(" ")) { Border = 0 });
            tbl.AddCell(new PdfPCell(new Phrase("Número citatorio: 0000001", subtitulo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT, Colspan = 2, BorderWidthBottom = 1f }); pdf.Add(tbl);

            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("COMISION DEL DEPORTE DEL ESTADO DE GUANAJUATO", parrafo) { Alignment = Element.ALIGN_LEFT });
            pdf.Add(new Paragraph("CALLE BUROCRTA SN", parrafo) { Alignment = Element.ALIGN_LEFT });
            pdf.Add(new Paragraph("COL. MARFIL", parrafo) { Alignment = Element.ALIGN_LEFT });
            pdf.Add(new Paragraph("GUANAJUATO", parrafo) { Alignment = Element.ALIGN_LEFT });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("SIRVASE COMPARECER ANTE ESTA H. PROCURADURÍA DE LA DEFENSA DEL TRABAJO UBICADA EN CARRETERA GUANAJUATO JUVENTINO ROSAS KM. 6.5 COLONIA BURÓCRATAS DE ESTA CIUDAD DE GUANAJUATO, EL DÍA 16 DE FEBRERO DE 2021 A LAS 10:00 HRS.CON EL OBJETO DE TRATAR UN ASUNTO DE CARACTER LABORAL RELACIONADO CON EL C.ALICIA SALINAS LEDEZMA, PARA EFECTO DE SOLUCIONARLO EN LA VÍA DE LA CONCILIACIÓN.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("POR LO ANTERIOR, Y CON FUNDAMENTO EN LOS ARTÍCULOS 992, 1002, 1008 Y 1010 DE LA LEY FEDERAL DEL TRABAJO, SE LE APERCIBE QUE DE NO COMPARECER SE HARÁ ACREEDOR A SANCIÓN DE 40 VECES EL SALARIO MINIMO GENERAL DIARIO VIGENTE A ESTA ZONA.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("ATENTAMENTE", parrafo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Paragraph("SUFRAGIO EFECTIVO NO REELECCIÓN", parrafo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Paragraph("GUANAJUATO A 8 DE FEBRERO DE 2021", parrafo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Paragraph("PROCURADURÍA DE LA DEFENSA DEL TRABAJO", parrafo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("MARIA GUADALUPE MORENO SANCHEZ", parrafo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Paragraph("PROCURADOR DE LA DEFENSA DEL TRABAJO", parrafo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Chunk("\n"));
            //writer.Close();
            //pdf.Close();
        }
    }
}