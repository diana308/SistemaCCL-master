using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CCL.BusinessEntities;
using CCL.BusinessLogic;

namespace SistemaCCL.PDF
{
    public class PdfAcuseBuzon
    {
        private static string ObtieneMesTitulo(int nummes)
        {
            string nombre = "";

            switch (nummes)
            {
                case 1:
                    nombre = "Enero";
                    break;
                case 2:
                    nombre = "Febrero";
                    break;
                case 3:
                    nombre = "Marzo";
                    break;
                case 4:
                    nombre = "Abril";
                    break;
                case 5:
                    nombre = "Mayo";
                    break;
                case 6:
                    nombre = "Junio";
                    break;
                case 7:
                    nombre = "Julio";
                    break;
                case 8:
                    nombre = "Agosto";
                    break;
                case 9:
                    nombre = "Septiembre";
                    break;
                case 10:
                    nombre = "Octubre";
                    break;
                case 11:
                    nombre = "Noviembre";
                    break;
                case 12:
                    nombre = "Diciembre";
                    break;
            }

            return nombre;
        }

        public static void PageBookmark(Document pdf, Solicitud Sol)
        {

            string DiaActualTexto = UtileriasBL.ObtieneDiaATexto(DateTime.Now.Day);
            string AnioActualTexto = UtileriasBL.ObtieneAnioATexto(DateTime.Now.Year).ToLower();
            string AnioActual = DateTime.Now.Year.ToString();
            string MesActualTitulo = ObtieneMesTitulo(DateTime.Now.Month);
            string MesActual = UtileriasBL.GetNombreMes(DateTime.Now.Month);
            string CURP = "";
            string RFC = "";
            string Usuario = "";
            string Nombre = "";
            string PrimerApellido = "";
            string SegundoApellido = "";
            string NombreCompleto = "";
            string Telefono = "";
            string Correo = "";
            String Psw = "";

            if ( Sol != null && Sol.Solicitantes != null && Sol.Solicitantes.Count > 0)
            {
                if (Sol.Solicitantes[0].TipoPersonaID == 1 && Sol.Solicitantes[0].Persona != null)
                {                    
                    CURP =  Sol.Solicitantes[0].Persona.CURP != null ? Sol.Solicitantes[0].Persona.CURP : "";
                    Usuario = CURP;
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
                    Usuario = RFC;
                    NombreCompleto = Sol.Solicitantes[0].Empresa != null ? Sol.Solicitantes[0].Empresa.RazonSocial : "";
                    Telefono = Sol.Solicitantes[0].Empresa != null && Sol.Solicitantes[0].Empresa.Telefono != null ? Sol.Solicitantes[0].Empresa.Telefono : "";
                    Correo = Sol.Solicitantes[0].Empresa != null && Sol.Solicitantes[0].Empresa.Correo != null ? Sol.Solicitantes[0].Empresa.Correo : "";
                    Psw = Sol.Solicitantes[0].Empresa != null && Sol.Solicitantes[0].Empresa.Buzon != null && Sol.Solicitantes[0].Empresa.Buzon.Psw != null ? Sol.Solicitantes[0].Empresa.Buzon.Psw : "";
                }

            }


            //Document pdf = new Document();
            // MemoryStream ms = new MemoryStream();
            ///PdfWriter writer = PdfWriter.GetInstance(pdf, ms);
            pdf.SetPageSize(PageSize.Letter);//Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Acuse de buzón electrónico");
            //pdf.Open();
            var fontStyleTema = FontFactory.GetFont("Arial", 11, iTextSharp.text.Font.BOLD);
            var fontStyle = FontFactory.GetFont("Arial", 12);
            var fontStyleCursiva = FontFactory.GetFont("Arial", 11, iTextSharp.text.Font.ITALIC);
            var fontStyleSub = FontFactory.GetFont("Arial", 14, iTextSharp.text.Font.BOLD);

            BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, true);
            iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 35f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
            iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 11f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
            iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 10f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

            BaseFont _parrafo_resaltado = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
            iTextSharp.text.Font parrafo_resaltado = new iTextSharp.text.Font(_parrafo_resaltado, 9.5f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));


            //Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo_sg.png"}");
            //logo.ScaleToFit(150f, 150f);

            var tbl = new PdfPTable(new float[] { 57f, 43f }) { WidthPercentage = 100 };
            tbl.AddCell(new PdfPCell() { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, Rowspan=2, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl.AddCell(new PdfPCell(new Phrase("\nCentro de Conciliación Laboral, Delegación " + (Sol.SedeCompetencia.Nombre != null ? Sol.SedeCompetencia.Nombre : "___________") + ", Guanajuato", fontStyleTema)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_RIGHT });            
            tbl.AddCell(new PdfPCell(new Phrase((Sol.SedeCompetencia.Nombre != null ? Sol.SedeCompetencia.Nombre : "___________") + ", Gto., a " + DateTime.Now.Day + " de " + MesActualTitulo + " del " +
                                             AnioActual, fontStyleTema)) { Border = 0, Colspan=1, HorizontalAlignment = Element.ALIGN_RIGHT });
            //tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
            pdf.Add(tbl);
            //pdf.Add(new Chunk("\n"));
            //pdf.Add(new Chunk("\n"));
            //if (DateTime.Now.Year == 2022)
            //{
            //    pdf.Add(new Paragraph("\n«2022: Año del Festival Internacional Cervantino. 50 años de diálogo cultural entre Guanajuato y el mundo»", fontStyleCursiva)
            //    { Alignment = Element.ALIGN_RIGHT });
            //    pdf.Add(new Chunk("\n"));
            //}
            //if (DateTime.Now.Year == 2023 || DateTime.Now.Year == 2024)
            //{
            //    pdf.Add(new Paragraph("\n«2024, 200 años de Grandeza: Guanajuato como Entidad Federativa, Libre y Soberana»", fontStyleCursiva)
            //    { Alignment = Element.ALIGN_RIGHT });
            //    pdf.Add(new Chunk("\n"));
            //}
            //pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Acuse de buzón electrónico.", fontStyleSub) { Alignment = Element.ALIGN_LEFT});
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Con fundamento en el Artículo 684-C fracción I de la Ley Federal de Trabajo vigente, se hace de su conocimiento que se ha dado de alta el buzón electrónico, siendo un medio de comunicación en lo que hace al procedimiento de conciliación prejudicial, asignándole el siguiente usuario: " + Usuario + ".", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("El personal del Centro de Conciliación Laboral del Estado de Guanajuato, se encuentra obligado a guardar absoluta y estricta reserva de la información que conoce con motivo de sus funciones y el uso del Buzón, no obstante lo anterior, es importante que Usted modifique la contraseña en el Buzón Electrónico para efectos de reserva del procedimiento de conciliación prejudicial.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            //pdf.Add(new Chunk("\n"));

            var tblFir = new PdfPTable(new float[] { 40f, 20f, 40f }) { WidthPercentage = 100 };
            tblFir.AddCell(new PdfPCell(new Phrase("____________________________________" , parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tblFir.AddCell(new PdfPCell(new Phrase("   ", parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tblFir.AddCell(new PdfPCell(new Phrase("____________________________________", parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tblFir.AddCell(new PdfPCell(new Phrase("Nombre y firma del solicitante" , parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tblFir.AddCell(new PdfPCell(new Phrase("   ", parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tblFir.AddCell(new PdfPCell(new Phrase("Nombre, firma y cargo de quien realiza la entrega del buzón" , parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });


            //tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
            pdf.Add(tblFir);
            //pdf.Add(new Chunk("\n"));

            var tblFir2 = new PdfPTable(new float[] { 100f }) { WidthPercentage = 100 };
            tblFir2.AddCell(new PdfPCell(new Phrase("_ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _", parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            //tblFir2.AddCell(new PdfPCell(new Phrase("", parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            pdf.Add(tblFir2);
            
            
            pdf.Add(new Paragraph("Se informa del usuario y contraseña mediante los cuales podrá acceder al Buzón. Es importante que Usted modifique la contraseña en el Buzón Electrónico para efectos de reserva del procedimiento de conciliación prejudicial.", parrafo_resaltado) { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));

            var tbl_content = new PdfPTable(new float[] { 40f, 40f }) { WidthPercentage = 80 };
            tbl_content.AddCell(new PdfPCell(new Phrase("Datos de identificación del solicitante", subtitulo)) { Colspan = 2 });
            tbl_content.AddCell(new PdfPCell(new Phrase("Expediente", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase(Sol.NumeroExpediente , fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });   //"00001/2021/LN"
            
            tbl_content.AddCell(new PdfPCell(new Phrase("Usuario", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl_content.AddCell(new PdfPCell(new Phrase(Usuario, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });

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
            //pdf.Add(new Chunk("\n"));            
            //pdf.Add(new Paragraph("Sus datos personales son incorporados y protegidos en los sistemas del CCL, los cuales constituyen información reservada y confidencial en los términos del Código Fiscal de la Federación vigente y las leyes sobre transparencia y acceso a la información pública, así como de protección de datos personales.Podrá consultar su buzón desde: https://ccl/buzon ", parrafo) { Alignment = Element.ALIGN_JUSTIFIED, });
                       
            
            //pdf.Add(new Chunk("\n"));
            //writer.Close();
            //pdf.Close();

        }

    }
}
