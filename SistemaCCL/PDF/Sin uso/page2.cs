using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CCL.BusinessEntities;
namespace SistemaCCL.PDF
{
    public class page2
    {
        private readonly static string _lopsem = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Maecenas dictum felis ut turpis viverra, a ultrices nisi tempor. Aliquam suscipit dui sit amet facilisis aliquam. In scelerisque sem ut elit molestie tempor. In finibus sagittis nulla, vitae vestibulum ante tristique sit amet. Phasellus facilisis rhoncus nunc id scelerisque. Praesent cursus erat nec turpis interdum condimentum. Aenean ut facilisis eros. Nam semper tincidunt libero in porttitor. Praesent nec dui vitae leo vulputate varius ut non risus. Quisque imperdiet euismod ipsum facilisis finibus. Duis ac felis eget leo malesuada gravida id at felis. Cras posuere, tortor sit amet bibendum tincidunt, augue lectus pulvinar nisl, ac blandit velit arcu sed nulla. Mauris id venenatis turpis, ut fringilla nunc. Aenean commodo fermentum nulla, non porta sapien viverra sed. Sed sed risus interdum, maximus sapien ac, bibendum diam.";

        public static void PageBookmark(Document pdf, Empresa empresa)
        {
            //Document pdf = new Document();
            // MemoryStream ms = new MemoryStream();
            ///PdfWriter writer = PdfWriter.GetInstance(pdf, ms);
            pdf.SetPageSize(PageSize.Letter.Rotate());//Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Acuse de buzón electrónico");
            //pdf.Open();
            var fontStyle = FontFactory.GetFont("Arial", 12);

            BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1250, true);
            iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 35f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
            iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 12f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
            iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 12f, iTextSharp.text.Font.BOLD, new BaseColor(255, 255, 255));


            Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo_sg.png"}");
            logo.ScaleToFit(150f, 150f);

            var tbl = new PdfPTable(new float[] { 40f, 60f }) { WidthPercentage = 100 };
            tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tbl.AddCell(new PdfPCell(new Phrase("Centro de Conciliación Laboral Sede  León, Guanajuato", subtitulo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tbl.AddCell(new PdfPCell(new Phrase("08 de marzo de 2021", fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
            //tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
            pdf.Add(tbl);
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Acuse de buzón electrónico.", subtitulo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Paragraph("Con fundamento en el Artículo 390 de la Ley Federal de Trabajo vigente, se ha dado  de alta el buzón electrónico que será medio para de mecanismo de comunicación en lo que hace al procedimiento de conciliación prejudicial.") { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Paragraph("El proceso de alta de buzón electrónico se realiza con la siguiente información:", subtitulo) { Alignment = Element.ALIGN_LEFT, });
            pdf.Add(new Chunk("\n"));

            var tbl_content = new PdfPTable(new float[] { 40f, 40f }) { WidthPercentage = 80 };
            tbl_content.AddCell(new PdfPCell(new Phrase("Datos de identificación del solicitante", subtitulo)) { Colspan = 2 });
            tbl_content.AddCell(new PdfPCell(new Phrase("Expediente", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase("00001/2021/LN", fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase("Usuario", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase(empresa.RFC, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
           // tbl_content.AddCell(new PdfPCell(new Phrase("CURP", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
           // tbl_content.AddCell(new PdfPCell(new Phrase("MOMD931207MBCLRN01", fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase("Nombre, denominación o razón social", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase(empresa.RazonSocial, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase("Datos de contacto", fontStyle)) { Colspan = 2, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase("Correo electrónico:", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase(empresa.Correo, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase("Teléfono:", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase(empresa.Telefono, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            pdf.Add(tbl_content);
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("El contribuyente se encuentra obligado a guardar absoluta y estricta confidencialidad de la información que conozco con motivo del uso del Buzón, así como de las responsabilidades civiles y penales a las que me haré acreedor al quebrantar la citada reserva, así como al modificar, copiar, utilizar o sustraer información que vaya en perjuicio de la autoridad.") { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Sus datos personales son incorporados y protegidos en los sistemas del CCL, los cuales constituyen información reservada y confidencial en los términos del Código Fiscal de la Federación vigente y las leyes sobre transparencia y acceso a la información pública, así como de protección de datos personales.Podrá consultar su buzón desde: https://ccl/buzon ", parrafo) { Alignment = Element.ALIGN_JUSTIFIED, });
            pdf.Add(new Paragraph("León, Guanajuato" + DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo) { Alignment = Element.ALIGN_CENTER });
            //writer.Close();
            //pdf.Close();
        }

    }
}

