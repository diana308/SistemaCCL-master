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

        public string sMensaje { get; set; }
        public string sRutaPDF { get; set; }


        public string creaAcuseBuzon(Persona persona, Empresa empresa, string contrasena, string ruta, string numeroExpediente, string abreviaturaDoc, string NombreSede)
        {
            try
            {
                string exp = numeroExpediente.Replace("/", "_");
                string ruta1 = ruta + exp;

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

                if (persona != null && persona.CURP != "")
                {                    
                    CURP = persona.CURP != null ? persona.CURP : "";
                    Usuario = CURP;
                    RFC = "";
                    Nombre = persona != null && persona.Nombre != null ? persona.Nombre : "";
                    PrimerApellido = persona != null && persona.PrimerApellido != null ? persona.PrimerApellido : "";
                    SegundoApellido = persona != null && persona.SegundoApellido != null ? persona.SegundoApellido : "";
                    NombreCompleto = Nombre + " " + PrimerApellido + " " + SegundoApellido;
                    Telefono = persona != null && persona.TelefonoCel != null ? persona.TelefonoCel : "";
                    Correo = persona != null && persona.Correo != null ? persona.Correo : "";
                    Psw = contrasena != null ? contrasena : "";
                   
                }
                if (empresa != null && empresa.RFC != "")
                {
                    RFC = empresa.RFC != null ? empresa.RFC : "";
                    Usuario = RFC;
                    NombreCompleto = empresa != null && empresa.RazonSocial !=null ? empresa.RazonSocial : "";
                    Telefono = empresa != null && empresa.Telefono != null ? empresa.Telefono : "";
                    Correo = empresa != null && empresa.Correo != null ? empresa.Correo : "";
                    Psw = contrasena != null ? contrasena : "";
                }

                // Creamos el documento con el tamaño de página
                Document pdf = new Document(PageSize.Letter);

                //creamos la ruta en donde guardar el archivo
                string complemento = "";
                if (empresa != null && empresa.RFC != "") { complemento = empresa.RFC; }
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
                
                pdf.SetPageSize(PageSize.Letter);//Tamaño de página
                pdf.AddAuthor("Centro de Conciliación Laboral");
                pdf.AddTitle("Acuse de buzón electrónico");
                pdf.Open();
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


                Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo_sg.png"}");
                logo.ScaleToFit(150f, 150f);

                var tbl = new PdfPTable(new float[] { 57f, 43f }) { WidthPercentage = 100 };
                tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, Rowspan = 2, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl.AddCell(new PdfPCell(new Phrase("\nCentro de Conciliación Laboral, Delegación " + (NombreSede != null ? NombreSede : "___________") + ", Guanajuato", fontStyleTema)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_RIGHT });
                tbl.AddCell(new PdfPCell(new Phrase((NombreSede != null ? NombreSede : "___________") + ", Gto., a " + DateTime.Now.Day + " de " + MesActualTitulo + " del " +
                                                 AnioActual, fontStyleTema))
                { Border = 0, Colspan = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
                //tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
                pdf.Add(tbl);
                pdf.Add(new Chunk("\n"));
                pdf.Add(new Chunk("\n"));
                if (DateTime.Now.Year == 2022)
                {
                    pdf.Add(new Paragraph("\n«2022: Año del Festival Internacional Cervantino. 50 años de diálogo cultural entre Guanajuato y el mundo»", fontStyleCursiva)
                    { Alignment = Element.ALIGN_RIGHT });
                    pdf.Add(new Chunk("\n"));
                }

                pdf.Add(new Chunk("\n"));
                pdf.Add(new Paragraph("Acuse de buzón electrónico.", fontStyleSub) { Alignment = Element.ALIGN_LEFT });
                pdf.Add(new Chunk("\n"));
                pdf.Add(new Paragraph("Con fundamento en el Artículo 684-C fracción I de la Ley Federal de Trabajo vigente, se hace de su conocimiento que se ha dado de alta el buzón electrónico, siendo un medio de comunicación en lo que hace al procedimiento de conciliación prejudicial, asignándole el siguiente usuario: " + Usuario + ".", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
                pdf.Add(new Chunk("\n"));
                pdf.Add(new Paragraph("El personal del Centro de Conciliación Laboral del Estado de Guanajuato, se encuentra obligado a guardar absoluta y estricta reserva de la información que conoce con motivo de sus funciones y el uso del Buzón, no obstante lo anterior, es importante que Usted modifique la contraseña en el Buzón Electrónico para efectos de reserva del procedimiento de conciliación prejudicial.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
                pdf.Add(new Chunk("\n"));
                pdf.Add(new Chunk("\n"));

                var tblFir = new PdfPTable(new float[] { 40f, 20f, 40f }) { WidthPercentage = 100 };
                tblFir.AddCell(new PdfPCell(new Phrase("____________________________________", parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
                tblFir.AddCell(new PdfPCell(new Phrase("   ", parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
                tblFir.AddCell(new PdfPCell(new Phrase("_____________________________________", parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
                tblFir.AddCell(new PdfPCell(new Phrase("Nombre y firma del solicitante", parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
                tblFir.AddCell(new PdfPCell(new Phrase("   ", parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
                tblFir.AddCell(new PdfPCell(new Phrase("Nombre, firma y cargo de quien realiza la entrega del buzón", parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });


                //tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
                pdf.Add(tblFir);
                pdf.Add(new Chunk("\n"));

                var tblFir2 = new PdfPTable(new float[] { 100f }) { WidthPercentage = 100 };
                tblFir2.AddCell(new PdfPCell(new Phrase("_ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ __ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _", parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
                //tblFir2.AddCell(new PdfPCell(new Phrase("", parrafo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
                pdf.Add(tblFir2);


                pdf.Add(new Paragraph("Se informa del usuario y contraseña mediante los cuales podrá acceder al Buzón. Es importante que Usted modifique la contraseña en el Buzón Electrónico para efectos de reserva del procedimiento de conciliación prejudicial.", parrafo_resaltado) { Alignment = Element.ALIGN_JUSTIFIED });
                pdf.Add(new Chunk("\n"));

                var tbl_content = new PdfPTable(new float[] { 40f, 40f }) { WidthPercentage = 80 };
                tbl_content.AddCell(new PdfPCell(new Phrase("Datos de identificación del solicitante", subtitulo)) { Colspan = 2 });
                tbl_content.AddCell(new PdfPCell(new Phrase("Expediente", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
                tbl_content.AddCell(new PdfPCell(new Phrase(numeroExpediente, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });   //"00001/2021/LN"
                               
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
                pdf.Add(new Chunk("\n"));
                //pdf.Add(new Paragraph("Sus datos personales son incorporados y protegidos en los sistemas del CCL, los cuales constituyen información reservada y confidencial en los términos del Código Fiscal de la Federación vigente y las leyes sobre transparencia y acceso a la información pública, así como de protección de datos personales.Podrá consultar su buzón desde: https://ccl/buzon ", parrafo) { Alignment = Element.ALIGN_JUSTIFIED, });


                pdf.Add(new Chunk("\n"));
                //writer.Close();
                //pdf.Close();

                //pdf.Add(new Paragraph("Sus datos personales son incorporados y protegidos en los sistemas del CCL, los cuales constituyen información reservada y confidencial en los términos del Código Fiscal de la Federación vigente y las leyes sobre transparencia y acceso a la información pública, así como de protección de datos personales.Podrá consultar su buzón desde: https://ccl/buzon ", parrafo) { Alignment = Element.ALIGN_JUSTIFIED, });
                //pdf.Add(new Paragraph("León, Guanajuato" + DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo) { Alignment = Element.ALIGN_CENTER });
                pdf.Close();
                writer.Close();
                System.IO.File.WriteAllBytes(sRutaArchivo + "/" + sNombreArchivo, memoryStream.ToArray());
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return sRutaPDF;
        }

        //public string creaAcuseBuzon(Persona persona, Empresa empresa, string contrasena, string ruta, string numeroExpediente, string abreviaturaDoc, string NombreSede)
        //{
        //    try
        //    {
        //        string DíaActualTexto = UtileriasBL.ObtieneDiaATexto(DateTime.Now.Day);
        //        string AnioActualTexto = UtileriasBL.ObtieneAnioATexto(DateTime.Now.Year).ToLower();
        //        string MesActual = UtileriasBL.GetNombreMes(DateTime.Now.Month);
                
        //        string exp = numeroExpediente.Replace("/", "_");
        //        string ruta1 = ruta + exp;
        //        // Creamos el documento con el tamaño de página
        //        Document pdf = new Document(PageSize.Letter);

        //        //creamos la ruta en donde guardar el archivo
        //        string complemento = "";
        //        if (empresa != null && empresa.RFC != "") { complemento = empresa.RFC; }
        //        if (persona != null && persona.CURP != "") { complemento = persona.CURP; }
        //        string sRutaArchivo = Path.GetFullPath(ruta1), sNombreArchivo = abreviaturaDoc + "_" + complemento + ".pdf";
        //        this.sRutaPDF = "" + sNombreArchivo;
        //        if (!Directory.Exists(sRutaArchivo))
        //        {
        //            Directory.CreateDirectory(sRutaArchivo);
        //        }
        //        var memoryStream = new MemoryStream();
        //        PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
        //        // Indicamos donde vamos a guardar el documento
        //        //PdfWriter writer = PdfWriter.GetInstance(pdf, new FileStream(sRutaArchivo + "/" + sNombreArchivo, FileMode.Create));

        //        // Le colocamos el título y el autor
        //        // **Nota: Esto no será visible en el documento
        //        pdf.AddAuthor("Centro de Conciliación Laboral");
        //        pdf.AddTitle("Acuse de buzón electrónico");
        //        pdf.AddCreator("Centro de Conciliación Laboral");

        //        // Abrimos el archivo
        //        pdf.Open();

        //        // Creamos el tipo de Font que vamos utilizar
        //        var fontStyle = FontFactory.GetFont("Arial", 12);

        //        BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1250, true);
        //        iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 35f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

        //        BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
        //        iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 12f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

        //        BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
        //        iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 12f, iTextSharp.text.Font.BOLD, new BaseColor(255, 255, 255));

        //        Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo_sg.png"}");
        //        logo.ScaleToFit(150f, 150f);

        //        // Escribimos el encabezamiento en el documento
        //        var tbl = new PdfPTable(new float[] { 40f, 60f }) { WidthPercentage = 100 };
        //        tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
        //        tbl.AddCell(new PdfPCell(new Phrase("Centro de Conciliación Laboral", subtitulo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
        //        tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString(), fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
        //        pdf.Add(tbl);
        //        pdf.Add(new Chunk("\n"));
        //        pdf.Add(new Paragraph("Acuse de buzón electrónico.", subtitulo) { Alignment = Element.ALIGN_CENTER });
        //        pdf.Add(new Paragraph("Con fundamento en el Artículo 684-E fracción VIII de la Ley Federal de Trabajo vigente, se ha dado  de alta el buzón electrónico que será el medio de comunicación durante el procedimiento de conciliación prejudicial.") { Alignment = Element.ALIGN_JUSTIFIED });
        //        pdf.Add(new Paragraph("El proceso de alta de buzón electrónico se realiza con la siguiente información:", subtitulo) { Alignment = Element.ALIGN_LEFT, });
        //        pdf.Add(new Chunk("\n"));
        //        var tbl_content = new PdfPTable(new float[] { 40f, 40f }) { WidthPercentage = 80 };
        //        tbl_content.AddCell(new PdfPCell(new Phrase("Datos de identificación del solicitante", subtitulo)) { Colspan = 2 });
        //        if (empresa != null && empresa.RFC != "")
        //        {
        //            //tbl_content.AddCell(new PdfPCell(new Phrase("Expediente", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            //tbl_content.AddCell(new PdfPCell(new Phrase("00001/2021/LN", fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase("Usuario", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase(empresa.RFC, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase("Contraseña", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase(contrasena, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase("Sitio Web", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase("https://ccl.guanajuato.gob.mx/", fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            // tbl_content.AddCell(new PdfPCell(new Phrase("CURP", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            // tbl_content.AddCell(new PdfPCell(new Phrase("MOMD931207MBCLRN01", fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase("Nombre, denominación o razón social", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase(empresa.RazonSocial, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase("Datos de contacto", fontStyle)) { Colspan = 2, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase("Correo electrónico:", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase(empresa.Correo, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase("Teléfono:", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase(empresa.Telefono, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            pdf.Add(tbl_content);

        //        }
        //        if (persona != null && persona.CURP != "")
        //        {
        //            //tbl_content.AddCell(new PdfPCell(new Phrase("Expediente", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            //tbl_content.AddCell(new PdfPCell(new Phrase("00001/2021/LN", fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase("Usuario", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase(persona.CURP, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase("Contraseña", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase(contrasena, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase("Sitio Web", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase("https://ccl.guanajuato.gob.mx/", fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            // tbl_content.AddCell(new PdfPCell(new Phrase("CURP", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            // tbl_content.AddCell(new PdfPCell(new Phrase("MOMD931207MBCLRN01", fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase("Nombre, denominación o razón social", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase(persona.Nombre + " " + persona.PrimerApellido + " " + persona.SegundoApellido, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase("Datos de contacto", fontStyle)) { Colspan = 2, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase("Correo electrónico:", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase(persona.Correo, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase("Teléfono:", fontStyle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            tbl_content.AddCell(new PdfPCell(new Phrase(persona.TelefonoCel, fontStyle)) { Border = 1, HorizontalAlignment = Element.ALIGN_LEFT, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        //            pdf.Add(tbl_content);
        //        }

        //        pdf.Add(new Chunk("\n"));
        //        pdf.Add(new Paragraph("El propietario se encuentra obligado a guardar absoluta y estricta confidencialidad de la información que conozco con motivo del uso del Buzón, así como de las responsabilidades civiles y penales a las que me haré acreedor al quebrantar la citada reserva, así como al modificar, copiar, utilizar o sustraer información que vaya en perjuicio de la autoridad.") { Alignment = Element.ALIGN_JUSTIFIED });
        //        pdf.Add(new Chunk("\n"));
        //        pdf.Add(new Chunk("\n"));
        //        if (DateTime.Now.Year == 2022)
        //        {
        //            pdf.Add(new Paragraph("Centro de Conciliación Laboral sede " +
        //                               (NombreSede != null  ?
        //                                NombreSede : "___________________") +
        //                                 ", Guanajuato; a " + DíaActualTexto + " de " + MesActual + " de " + AnioActualTexto +
        //                                 " «2022: Año del Festival Internacional Cervantino. 50 años de diálogo cultural entre Guanajuato y el mundo»")
        //            { Alignment = Element.ALIGN_JUSTIFIED });
        //            pdf.Add(new Chunk("\n"));
        //        }
        //        else
        //        {
        //            pdf.Add(new Paragraph(NombreSede != null ? NombreSede : "" + ", Guanajuato" + DateTime.Now.ToString("dd/MM/yyy hh:mm:ss")) { Alignment = Element.ALIGN_CENTER });
        //        }
        //        pdf.Add(new Chunk("\n"));
        //        //pdf.Add(new Paragraph("Sus datos personales son incorporados y protegidos en los sistemas del CCL, los cuales constituyen información reservada y confidencial en los términos del Código Fiscal de la Federación vigente y las leyes sobre transparencia y acceso a la información pública, así como de protección de datos personales.Podrá consultar su buzón desde: https://ccl/buzon ", parrafo) { Alignment = Element.ALIGN_JUSTIFIED, });
        //        //pdf.Add(new Paragraph("León, Guanajuato" + DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo) { Alignment = Element.ALIGN_CENTER });
        //        pdf.Close();
        //        writer.Close();
        //        System.IO.File.WriteAllBytes(sRutaArchivo + "/" + sNombreArchivo, memoryStream.ToArray());
        //    }
        //    catch (Exception ex)
        //    {
        //        return ex.Message;
        //    }
        //    return sRutaPDF;
        //}

    }
}