using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CCL.BusinessEntities;


namespace SistemaCCL.PDF
{
    public class pdfCitatorio
    {

        public static void PageFonts(Document pdf, PdfWriter writer, Audiencia A, Notificacion N, Solicitud S)
        {
            // MemoryStream ms = new MemoryStream();
            ///PdfWriter writer = PdfWriter.GetInstance(pdf, ms);

            string NombreSolicitante = "";
            string NombreContraparte = "";

            pdf.SetPageSize(PageSize.Letter); //Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Citatorio");
            //pdf.Open();

            string NombreCitado = (N.TipoDestinatario.TipoSujetoID == (int)DBTipoPersona.FISICA ?
                                (N.Persona != null && N.Persona.Nombre != null) ? N.Persona.Nombre + " " + N.Persona.PrimerApellido : "" + (N.Persona.SegundoApellido != null ? N.Persona.SegundoApellido : "") :
                                (N.Empresa != null && N.Empresa.RazonSocial != null) ? N.Empresa.RazonSocial : "");
            //string IDCitado = (N.DestinatarioID.ToString());

            //Nombre relacionado es el nombre de la segunda parte en la conciliación, ya sea solicitante o contraparte
            string NombreRelacionado = "";
                        
            if (S.Solicitantes != null)
            {
                bool Existe = false;

                foreach(Solicitante soli in S.Solicitantes) //A.Solicitud.Solicitantes
                {
                    string nombre = (soli.TipoPersonaID == (int)DBTipoPersona.FISICA ?
                                soli.Persona != null ? soli.Persona.Nombre + " " + soli.Persona.PrimerApellido : "" + (soli.Persona.SegundoApellido != null ? soli.Persona.SegundoApellido : "") :
                                soli.Empresa != null ? soli.Empresa.RazonSocial : "");

                    //string IDSol = (soli.TipoPersonaID == (int)DBTipoPersona.PERSONA_FISICA ?
                    //            soli.Persona != null ? soli.Persona.PersonaID.ToString() : "" :
                    //            soli.Empresa != null ? soli.Empresa.EmpresaID.ToString() : "");

                    NombreRelacionado = NombreRelacionado + nombre.Trim() + ", ";
                    //Si el ID del Citado es igual al ID del Solicitante, para obtener su VS (contra)
                    if (NombreCitado == nombre.Trim()) 
                        Existe = true;
                    
                }

                NombreSolicitante = NombreRelacionado;
                if (Existe)  //si existe el id en solicitante se borra  y se busca el nombre relacionado en contraparte
                {

                    NombreRelacionado = " ";
                
                    foreach (Contraparte contra in S.Contrapartes) //A.Solicitud.Solicitantes
                    {
                        string nombre = (contra.TipoPersona.TipoSujetoID == (int)DBTipoPersona.FISICA ?
                                    contra.Persona != null ? contra.Persona.Nombre + " " + contra.Persona.PrimerApellido : "" :
                                    contra.Empresa != null ? contra.Empresa.RazonSocial : "");

                        if (nombre != null && nombre == string.Empty)
                        {
                            nombre = (contra != null && contra.Nombre != null ? contra.Nombre : string.Empty) + " " +
                                     (contra != null && contra.PrimerApellido != null ? contra.PrimerApellido : string.Empty) + " " +
                                     (contra != null && contra.SegundoApellido != null ? contra.SegundoApellido : string.Empty);

                        }
                        //string IDContra = (contra.TipoPersona.TipoSujetoID == (int)DBTipoPersona.PERSONA_FISICA ?
                        //            contra.Persona != null ? contra.Persona.PersonaID.ToString() : "" :
                        //            contra.Empresa != null ? contra.Empresa.EmpresaID.ToString() : "");

                        if (nombre != null)
                        {
                            NombreRelacionado = NombreRelacionado + nombre.Trim() + ", ";
                            if (NombreCitado == nombre.Trim())
                                Existe = true;
                        }                        
                    }

                    NombreContraparte = NombreRelacionado;

                }
                if (NombreRelacionado.Length > 2)
                {
                    NombreRelacionado = NombreRelacionado.Substring(0, NombreRelacionado.Length - 2);
                }
                
            }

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
            pdf.Add(new Paragraph(NombreCitado, parrafo) { Alignment = Element.ALIGN_LEFT });
            pdf.Add(new Paragraph("CALLE BUROCRATA SN", parrafo) { Alignment = Element.ALIGN_LEFT });
            pdf.Add(new Paragraph("COL. MARFIL", parrafo) { Alignment = Element.ALIGN_LEFT });
            pdf.Add(new Paragraph("GUANAJUATO", parrafo) { Alignment = Element.ALIGN_LEFT });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("SIRVASE COMPARECER ANTE ESTA H. PROCURADURÍA DE LA DEFENSA DEL TRABAJO UBICADA EN CARRETERA GUANAJUATO JUVENTINO ROSAS KM. 6.5 COLONIA BURÓCRATAS DE ESTA CIUDAD DE GUANAJUATO, EL DÍA 16 DE FEBRERO DE 2021 A LAS 10:00 HRS.CON EL OBJETO DE TRATAR UN ASUNTO DE CARACTER LABORAL RELACIONADO CON EL C. " + NombreRelacionado  + ", PARA EFECTO DE SOLUCIONARLO EN LA VÍA DE LA CONCILIACIÓN.", parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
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
            pdf.Add(new Paragraph("CONCILIADOR DEL CENTRO DE CONCILIACIÓN LABORAL", parrafo) { Alignment = Element.ALIGN_CENTER });
            pdf.Add(new Chunk("\n"));
            //writer.Close();
            //pdf.Close();
        }
    }
}
