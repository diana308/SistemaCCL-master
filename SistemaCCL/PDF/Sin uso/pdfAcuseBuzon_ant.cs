using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CCL.BusinessEntities;
using CCL.BusinessLogic;

namespace SistemaCCL.PDF
{
    public class PdfAcuseBuzon_ant
    {
        private readonly static string _lopsem = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Maecenas dictum felis ut turpis viverra, a ultrices nisi tempor. Aliquam suscipit dui sit amet facilisis aliquam. In scelerisque sem ut elit molestie tempor. In finibus sagittis nulla, vitae vestibulum ante tristique sit amet. Phasellus facilisis rhoncus nunc id scelerisque. Praesent cursus erat nec turpis interdum condimentum. Aenean ut facilisis eros. Nam semper tincidunt libero in porttitor. Praesent nec dui vitae leo vulputate varius ut non risus. Quisque imperdiet euismod ipsum facilisis finibus. Duis ac felis eget leo malesuada gravida id at felis. Cras posuere, tortor sit amet bibendum tincidunt, augue lectus pulvinar nisl, ac blandit velit arcu sed nulla. Mauris id venenatis turpis, ut fringilla nunc. Aenean commodo fermentum nulla, non porta sapien viverra sed. Sed sed risus interdum, maximus sapien ac, bibendum diam.";

        public static void PageBookmark(Document pdf, Solicitud Sol)
        {
            string DíaActualTexto = UtileriasBL.ObtieneDiaATexto(DateTime.Now.Day);
            string AnioActualTexto = UtileriasBL.ObtieneAnioATexto(DateTime.Now.Year).ToLower();
            string MesActual = UtileriasBL.GetNombreMes(DateTime.Now.Month);
            string CURP = "";
            string RFC = "";
            string Nombre = "";
            string PrimerApellido = "";
            string SegundoApellido = "";
            string NombreCompleto = "";
            string Telefono = "";
            string Correo = "";
            String Psw = "";

            if (Sol != null && Sol.Solicitantes != null && Sol.Solicitantes.Count > 0)
            {
                if (Sol.Solicitantes[0].TipoPersonaID == 1 && Sol.Solicitantes[0].Persona != null)
                {
                    CURP = Sol.Solicitantes[0].Persona.CURP != null ? Sol.Solicitantes[0].Persona.CURP : "";
                    RFC = Sol.Solicitantes[0].Persona != null && Sol.Solicitantes[0].Persona.RFC != null ? Sol.Solicitantes[0].Persona.RFC : "";
                    Nombre = Sol.Solicitantes[0].Persona != null ? Sol.Solicitantes[0].Persona.Nombre : "";
                    PrimerApellido = Sol.Solicitantes[0].Persona != null ? Sol.Solicitantes[0].Persona.PrimerApellido : "";
                    SegundoApellido = Sol.Solicitantes[0].Persona != null ? Sol.Solicitantes[0].Persona.SegundoApellido : "";
                    NombreCompleto = Nombre + " " + PrimerApellido + " " + SegundoApellido;
                    Telefono = Sol.Solicitantes[0].Persona != null && Sol.Solicitantes[0].Persona.TelefonoCel != null ? Sol.Solicitantes[0].Persona.TelefonoCel : "";
                    Correo = Sol.Solicitantes[0].Persona != null && Sol.Solicitantes[0].Persona.Correo != null ? Sol.Solicitantes[0].Persona.Correo : "";
                    Psw = Sol.Solicitantes[0].Persona != null && Sol.Solicitantes[0].Persona.Buzon != null && Sol.Solicitantes[0].Persona.Buzon.Psw != null ? Sol.Solicitantes[0].Persona.Buzon.Psw : "";
                }
                if (Sol.Solicitantes[0].TipoPersonaID == 2 && Sol.Solicitantes[0].Empresa != null)
                {
                    RFC = Sol.Solicitantes[0].Empresa.RFC != null ? Sol.Solicitantes[0].Empresa.RFC : "";
                    NombreCompleto = Sol.Solicitantes[0].Empresa != null ? Sol.Solicitantes[0].Empresa.RazonSocial : "";
                    Telefono = Sol.Solicitantes[0].Empresa != null && Sol.Solicitantes[0].Empresa.Telefono != null ? Sol.Solicitantes[0].Empresa.Telefono : "";
                    Correo = Sol.Solicitantes[0].Empresa != null && Sol.Solicitantes[0].Empresa.Correo != null ? Sol.Solicitantes[0].Empresa.Correo : "";
                    Psw = Sol.Solicitantes[0].Empresa != null && Sol.Solicitantes[0].Empresa.Buzon != null && Sol.Solicitantes[0].Empresa.Buzon.Psw != null ? Sol.Solicitantes[0].Empresa.Buzon.Psw : "";
                }

            }


            //Document pdf = new Document();
            // MemoryStream ms = new MemoryStream();
            ///PdfWriter writer = PdfWriter.GetInstance(pdf, ms);
            pdf.SetPageSize(PageSize.Letter.Rotate());//Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Acuse de buzón electrónico");
            //pdf.Open();
            var fontStyle = FontFactory.GetFont("Arial", 12);

            BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, true);
            iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 35f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
            iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 12f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
            iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 12f, iTextSharp.text.Font.BOLD, new BaseColor(255, 255, 255));


            Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo_sg.png"}");
            logo.ScaleToFit(150f, 150f);

            var tbl = new PdfPTable(new float[] { 40f, 60f }) { WidthPercentage = 100 };
            tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tbl.AddCell(new PdfPCell(new Phrase("Centro de Conciliación Laboral Sede " + Sol.SedeCompetencia.Nombre + " , Guanajuato", subtitulo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tbl.AddCell(new PdfPCell(new Phrase(Sol.FechaHoraSolicitud.Day.ToString() + " de " + Sol.FechaHoraSolicitud.Month.ToString() + " del " +
                                             Sol.FechaHoraSolicitud.Year.ToString(), fontStyle))
            { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
            //tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
            pdf.Add(tbl);
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Acuse de buzón electrónico.", subtitulo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Paragraph("Con fundamento en el Artículo 684-E fracción VIII de la Ley Federal de Trabajo vigente, se ha dado  de alta el buzón electrónico que será el medio de comunicación durante el procedimiento de conciliación prejudicial.") { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Paragraph("El proceso de alta de buzón electrónico se realiza con la siguiente información:", subtitulo) { Alignment = Element.ALIGN_LEFT, });
            pdf.Add(new Chunk("\n"));

            var tbl_content = new PdfPTable(new float[] { 40f, 40f }) { WidthPercentage = 80 };
            tbl_content.AddCell(new PdfPCell(new Phrase("Datos de identificación del solicitante", subtitulo)) { Colspan = 2 });
            tbl_content.AddCell(new PdfPCell(new Phrase("Expediente", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase(Sol.NumeroExpediente, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });   //"00001/2021/LN"

            if (Sol != null && Sol.Solicitantes != null && Sol.Solicitantes.Count > 0)
            {
                if (Sol.Solicitantes[0].TipoPersonaID == 1 && Sol.Solicitantes[0].Persona != null)
                {
                    tbl_content.AddCell(new PdfPCell(new Phrase("Usuario", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase(CURP, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                }
                if (Sol.Solicitantes[0].TipoPersonaID == 2 && Sol.Solicitantes[0].Empresa != null)
                {
                    tbl_content.AddCell(new PdfPCell(new Phrase("Usuario", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                    tbl_content.AddCell(new PdfPCell(new Phrase(RFC, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });

                }

            }

            tbl_content.AddCell(new PdfPCell(new Phrase("Contraseña", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase(Psw, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase("Sitio Web", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase("https://ccl.guanajuato.gob.mx/", fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });

            tbl_content.AddCell(new PdfPCell(new Phrase("Nombre, denominación o razón social", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase(NombreCompleto, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase("Datos de contacto", fontStyle)) { Colspan = 2, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase("Correo electrónico:", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase(Correo, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase("Teléfono:", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase(Telefono, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            pdf.Add(tbl_content);
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("El propietario se encuentra obligado a guardar absoluta y estricta confidencialidad de la información que conozco con motivo del uso del Buzón, así como de las responsabilidades civiles y penales a las que me haré acreedor al quebrantar la citada reserva, así como al modificar, copiar, utilizar o sustraer información que vaya en perjuicio de la autoridad.") { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Chunk("\n"));
            //pdf.Add(new Paragraph("Sus datos personales son incorporados y protegidos en los sistemas del CCL, los cuales constituyen información reservada y confidencial en los términos del Código Fiscal de la Federación vigente y las leyes sobre transparencia y acceso a la información pública, así como de protección de datos personales.Podrá consultar su buzón desde: https://ccl/buzon ", parrafo) { Alignment = Element.ALIGN_JUSTIFIED, });

            if (DateTime.Now.Year == 2022)
            {
                pdf.Add(new Paragraph("Centro de Conciliación Laboral sede " +
                                   (Sol != null && Sol.SedeCompetencia != null && Sol.SedeCompetencia.Nombre != null ?
                                    Sol.SedeCompetencia.Nombre : "___________________") +
                                     ", Guanajuato; a " + DíaActualTexto + " de " + MesActual + " de " + AnioActualTexto +
                                     " «2022: Año del Festival Internacional Cervantino. 50 años de diálogo cultural entre Guanajuato y el mundo»")
                { Alignment = Element.ALIGN_JUSTIFIED });
                pdf.Add(new Chunk("\n"));
            }
            else
            {
                //pdf.Add(new Paragraph(Sol != null && Sol.SedeCompetencia != null ? Sol.SedeCompetencia.Nombre : "" + ", Guanajuato" + DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo) { Alignment = Element.ALIGN_CENTER });
                pdf.Add(new Paragraph("Centro de Conciliación Laboral sede " +
                                  (Sol != null && Sol.SedeCompetencia != null && Sol.SedeCompetencia.Nombre != null ?
                                   Sol.SedeCompetencia.Nombre : "___________________") +
                                    ", Guanajuato; a " + DíaActualTexto + " de " + MesActual + " de " + AnioActualTexto +
                                    " «2024, 200 años de Grandeza: Guanajuato como Entidad Federativa, Libre y Soberana»")
                { Alignment = Element.ALIGN_JUSTIFIED });
                pdf.Add(new Chunk("\n"));
            }

            pdf.Add(new Chunk("\n"));
            //writer.Close();
            //pdf.Close();
        }

    }
}
