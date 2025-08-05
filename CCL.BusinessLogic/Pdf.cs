using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.IO;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class CrearPdf
    {
        //[Inject]
        //public NavigationManager MyNavigationManager { get; set; }

        public string sMensaje { get; set; }
        public string sRutaPDF { get; set; }


        public string creaAcuseBuzon(Persona persona, Empresa empresa, string contrasena, string ruta, string numeroExpediente, string abreviaturaDoc)
        {
            try
            {
                string exp = numeroExpediente.Replace("/", "_");
                string ruta1 = ruta + exp;
                // Creamos el documento con el tamaño de página
                Document pdf = new Document(PageSize.Letter);

                //creamos la ruta en donde guardar el archivo
                string complemento = "";
                if (empresa != null && empresa.RFC != ""){ complemento = empresa.RFC;}
                if (persona != null && persona.CURP != "") { complemento = persona.CURP; }
                string sRutaArchivo = Path.GetFullPath(ruta1), sNombreArchivo = abreviaturaDoc + "_" + complemento + ".pdf";
                this.sRutaPDF = "" + sNombreArchivo;
                if (!Directory.Exists(sRutaArchivo))
                {
                    Directory.CreateDirectory(sRutaArchivo);
                }
                var memoryStream = new MemoryStream();
                PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
                // Indicamos donde vamos a guardar el documento
                //PdfWriter writer = PdfWriter.GetInstance(pdf, new FileStream(sRutaArchivo + "/" + sNombreArchivo, FileMode.Create));

                // Le colocamos el título y el autor
                // **Nota: Esto no será visible en el documento
                pdf.AddAuthor("Centro de Conciliación Laboral");
                pdf.AddTitle("Acuse de buzón electrónico");
                pdf.AddCreator("Centro de Conciliación Laboral");

                // Abrimos el archivo
                pdf.Open();

                // Creamos el tipo de Font que vamos utilizar
                var fontStyle = FontFactory.GetFont("Arial", 12);

                BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1250, true);
                iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 35f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

                BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
                iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 12f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

                BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
                iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 12f, iTextSharp.text.Font.BOLD, new BaseColor(255, 255, 255));

                Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo_sg.png"}");
                logo.ScaleToFit(150f, 150f);

                // Escribimos el encabezamiento en el documento
                var tbl = new PdfPTable(new float[] { 40f, 60f }) { WidthPercentage = 100 };
                tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
                tbl.AddCell(new PdfPCell(new Phrase("Centro de Conciliación Laboral", subtitulo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
                tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString(), fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
                pdf.Add(tbl);
                pdf.Add(new Chunk("\n"));
                pdf.Add(new Paragraph("Acuse de buzón electrónico.", subtitulo) { Alignment = Element.ALIGN_CENTER });
                pdf.Add(new Paragraph("Con fundamento en el Artículo 390 de la Ley Federal de Trabajo vigente, se ha dado  de alta el buzón electrónico que será medio para de mecanismo de comunicación en lo que hace al procedimiento de conciliación prejudicial.") { Alignment = Element.ALIGN_JUSTIFIED });
                pdf.Add(new Paragraph("El proceso de alta de buzón electrónico se realiza con la siguiente información:", subtitulo) { Alignment = Element.ALIGN_LEFT, });
                pdf.Add(new Chunk("\n"));
                var tbl_content = new PdfPTable(new float[] { 40f, 40f }) { WidthPercentage = 80 };
                tbl_content.AddCell(new PdfPCell(new Phrase("Datos de identificación del solicitante", subtitulo)) { Colspan = 2 });
                if (empresa != null && empresa.RFC != "")
                {
                    //tbl_content.AddCell(new PdfPCell(new Phrase("Expediente", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    //tbl_content.AddCell(new PdfPCell(new Phrase("00001/2021/LN", fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase("Usuario", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase(empresa.RFC, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase("Contraseña", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase(contrasena, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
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

                }
                if(persona != null && persona.CURP != "")
                {
                    //tbl_content.AddCell(new PdfPCell(new Phrase("Expediente", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    //tbl_content.AddCell(new PdfPCell(new Phrase("00001/2021/LN", fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase("Usuario", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase(persona.CURP, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase("Contraseña", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase(contrasena, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    // tbl_content.AddCell(new PdfPCell(new Phrase("CURP", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    // tbl_content.AddCell(new PdfPCell(new Phrase("MOMD931207MBCLRN01", fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase("Nombre, denominación o razón social", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase(persona.Nombre+" "+ persona.PrimerApellido+" "+ persona.SegundoApellido, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase("Datos de contacto", fontStyle)) { Colspan = 2, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase("Correo electrónico:", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase(persona.Correo, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase("Teléfono:", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase(persona.TelefonoCel, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    pdf.Add(tbl_content);
                }

                pdf.Add(new Chunk("\n"));
                pdf.Add(new Paragraph("El contribuyente se encuentra obligado a guardar absoluta y estricta confidencialidad de la información que conozco con motivo del uso del Buzón, así como de las responsabilidades civiles y penales a las que me haré acreedor al quebrantar la citada reserva, así como al modificar, copiar, utilizar o sustraer información que vaya en perjuicio de la autoridad.") { Alignment = Element.ALIGN_JUSTIFIED });
                pdf.Add(new Chunk("\n"));
                pdf.Add(new Chunk("\n"));
                pdf.Add(new Paragraph("Sus datos personales son incorporados y protegidos en los sistemas del CCL, los cuales constituyen información reservada y confidencial en los términos del Código Fiscal de la Federación vigente y las leyes sobre transparencia y acceso a la información pública, así como de protección de datos personales.Podrá consultar su buzón desde: https://ccl/buzon ", parrafo) { Alignment = Element.ALIGN_JUSTIFIED, });
                pdf.Add(new Paragraph("León, Guanajuato" + DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo) { Alignment = Element.ALIGN_CENTER });
                pdf.Close();
                writer.Close();
                System.IO.File.WriteAllBytes(sRutaArchivo + "/" +sNombreArchivo, memoryStream.ToArray());
            }
            catch (Exception ex)
            {
                return  ex.Message;
            }
            return sRutaPDF;
        }

    }
}