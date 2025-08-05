using CCL.Core.BusinessEntities;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Web.PDF
{
    public class PrecapturaSolicitudAcuse
    {
        public string sMensaje { get; set; }
        public string sRutaPDF { get; set; }
        public static void acuse(Document pdf, PrecapturaPersonas p, PrecapturaEmpresas e, PrecapturaSolicitudes s, PrecapturaContrapartes[] ArrayC, RamaEmpresa r, GiroEmpresa g,
            PrecapturaContrapartes c, Sede sede, string NombreUsuario)
        {
            try
            {
                CultureInfo.CreateSpecificCulture("es-ES");
                DateTime FechaConflicto = (DateTime)(s != null && s.FechaConflicto != DateTime.MinValue ? s.FechaConflicto : DateTime.MinValue);
                DateTime FechaPrecaptura = (DateTime)(s != null && s.FechaHoraSolicitud != DateTime.MinValue ? s.FechaHoraSolicitud : DateTime.MinValue);
                string domicilioSede = "";
                string contraparte = "";    

                if (sede != null && sede.Domicilio != null)
                {
                    domicilioSede = sede.Domicilio.Calle + " " + sede.Domicilio.NumeroExterior + ", " + sede.Domicilio.Colonia + ", " + sede.Nombre + ", " + "Guanajuato, C.P." + sede.Domicilio.CP;
                }
                foreach (PrecapturaContrapartes con in ArrayC)
                {
                    contraparte = contraparte + con.Nombre + " " + con.PrimerApellido + " " + con.SegundoApellido + " " + con.RazonSocial + " | ";
                }          
                //Quitar | de la contraparte
                contraparte = contraparte.Remove(contraparte.Length - 2);
                string nacionalidad = p != null && p.Nacionalidad != null && p.Nacionalidad.NacionalidadID != 10 ? p.Nacionalidad.Nombre : p.NombreNacionalidad;

                string QrCodeRuta = @"C:\CCLArchivos\IMG\";
                if (!System.IO.Directory.Exists(QrCodeRuta))
                {
                    System.IO.Directory.CreateDirectory(QrCodeRuta);
                }

                byte[] bQrCode = null;
                QrCodeRuta = CCL.BusinessLogic.UtileriasBL.GenerarQRCodeEnLinea(s.NumeroExpediente, s.PrecapturaSolicitudID.ToString(), s.SedeCompetencia.Nombre, QrCodeRuta, out bQrCode, 100, 100);

                // Le colocamos el título y el autor
                // **Nota: Esto no será visible en el documento
                pdf.SetPageSize(PageSize.Letter);//Tamaño de página
                pdf.AddAuthor("Centro de Conciliación Laboral");
                pdf.AddTitle("CONSTANCIA DE CAPTURA");
                pdf.SetMargins(40f, 40f, 40f, 40f);
                pdf.Open();
                pdf.Add(new Chunk("\n"));
                pdf.Add(new Chunk("\n"));
                pdf.Add(new Chunk("\n"));

                // Creamos el tipo de Font que vamos utilizar
                BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, true);
                iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 16f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

                BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
                iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 12f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

                BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
                iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 10f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

                BaseFont _parrafoBold = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
                iTextSharp.text.Font parrafoBold = new iTextSharp.text.Font(_parrafoBold, 9f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

                BaseFont _detalle = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
                iTextSharp.text.Font detalle = new iTextSharp.text.Font(_detalle, 10f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

                BaseFont _parrafoSubrayado = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
                iTextSharp.text.Font parrafoSubrayado = new iTextSharp.text.Font(_parrafoSubrayado, 10f, iTextSharp.text.Font.ITALIC, new BaseColor(0, 0, 0));

                BaseFont _parrafoItalic = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
                iTextSharp.text.Font parrafoItalic = new iTextSharp.text.Font(_parrafoItalic, 10f, iTextSharp.text.Font.ITALIC, new BaseColor(0, 0, 0));

                Image logo;
                //logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\LOGO-CCL-ESFERA-B.jpg"}");
                //logo.ScaleToFit(100f, 100f);

                logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo\ccl_oficial.png"}");
                logo.ScaleToFit(110f, 110f);


                Image qr = Image.GetInstance(QrCodeRuta);
                qr.ScaleToFit(70f, 70f);
                var tbl = new PdfPTable(new float[] { 1, 3, 1 }) { WidthPercentage = 100 };
                tbl.AddCell(new PdfPCell(logo) { Border = 0, Rowspan = 4, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl.AddCell(new PdfPCell(new Phrase("DATOS DE QUIEN COMPARECE", detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
                tbl.AddCell(new PdfPCell(qr) { Border = 0, Rowspan = 4, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_RIGHT });
                tbl.AddCell(new PdfPCell(new Phrase("CAPTURA: " + s.NumeroExpediente, detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
                tbl.AddCell(new PdfPCell(new Phrase("SOLICITANTE: " + s.Solicitante, detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
                tbl.AddCell(new PdfPCell(new Phrase("CITADO(S): " + contraparte, detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });

                pdf.Add(tbl);
                pdf.Add(new Chunk(""));


                var phrase = new Phrase();
                Paragraph parag = new Paragraph(phrase);

                if (!(NombreUsuario != null && NombreUsuario != string.Empty && NombreUsuario != ""))
                {
                    phrase = new Phrase();
                    phrase.Add(new Chunk("Delegación Regional " + sede.Nombre + " del Centro de Conciliación Laboral del Estado de Guanajuato:", parrafoBold));
                    phrase.Add(new Chunk("\n"));
                    phrase.Add(new Chunk("Presente:", parrafoBold));
                    parag = new Paragraph(phrase);
                    parag.SetAlignment("LEFT"); 
                    pdf.Add(parag);
                    pdf.Add(new Chunk(""));
                    pdf.Add(new Chunk(""));

                    phrase = new Phrase();
                    phrase.Add(new Chunk(s.Solicitante, parrafoBold));
                    phrase.Add(new Chunk(", con fundamento en los artículos 684-A, 684-B y 684-C de la Ley Federal del Trabajo, realizo la siguiente precaptura de mis datos con el objeto de iniciar el procedimiento de conciliación prejudicial establecido dentro del ", parrafo));
                    phrase.Add(new Chunk("Título Trece Bis, Capítulo I del Procedimiento de Conciliación Prejudicial de la Ley Federal del Trabajo vigente, ", parrafoSubrayado));
                    phrase.Add(new Chunk("proporcionado la siguiente información:", parrafo));
                    parag = new Paragraph(phrase);
                    parag.SetAlignment("JUSTIFY"); //{ Alignment = Element.ALIGN_JUSTIFIED }
                    pdf.Add(parag);
                    pdf.Add(new Chunk(""));
                    pdf.Add(new Chunk(""));
                }


                var tbl3 = new PdfPTable(new float[] { 15f, 35f }) { WidthPercentage = 70 };
                tbl3.AddCell(new PdfPCell(new Phrase("Fecha del conflicto:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase(FechaConflicto.ToString("D", CultureInfo.CreateSpecificCulture("es-MX")), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase("Tipo conflicto:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase(s.TipoConflicto.Nombre, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase("Fecha de precaptura:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase(FechaPrecaptura.ToString("D", CultureInfo.CreateSpecificCulture("es-MX")), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                pdf.Add(tbl3);

                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));


                phrase = new Phrase();
                phrase.Add(new Chunk("Cuentas con 3 tres días para presentarte con tu identificación oficial a la delegación regional correspondiente a confirmar tu solicitud, lo anterior de conformidad con el artículo 735 de la Ley Federal del Trabajo, de no hacerlo así se tendrá por no presentada tú solicitud de conciliación conforme al artículo 684-C.", parrafo));
                parag = new Paragraph(phrase);
                parag.SetAlignment("JUSTIFY");
                pdf.Add(parag);


                phrase = new Phrase();
                phrase.Add(new Chunk("Con fundamento en lo establecido en el 684-E, Fracción I de la Ley Federal del Trabajo se hace de su conocimiento que el presente documento es una precaptura de sus datos y no constituye la presentación formal de la solicitud de conciliación ante la autoridad conciliadora, por lo que deberá de acudir presencialmente ante las instalaciones de la ", parrafo));
                phrase.Add(new Chunk("Delegación Regional " + sede.Nombre + " del Centro de Conciliación Laboral del Estado de Guanajuato, con domicilio en " + domicilioSede, parrafoBold));
                phrase.Add(new Chunk(", a fin de iniciar el ", parrafo));
                phrase.Add(new Chunk("Procedimiento de Conciliación Prejudicial", parrafoSubrayado));
                phrase.Add(new Chunk(", con la presentación en forma física de este documento conjuntamente con su identificación oficial en original, ", parrafo));
                phrase.Add(new Chunk("de lo contrario no se interrumpirá la prescripción en términos del articulo 521, Fracción III de la Ley Federal del Trabajo.", parrafoItalic));
                parag = new Paragraph(phrase);
                parag.SetAlignment("JUSTIFY");
                pdf.Add(parag);


            }
            catch (Exception ex)
            {
                //return ex.Message;
            }
            try
            {
                Image foto = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\tramitegratuito.png"}"); //marca de agua "TRÁMITE GRATUITO"
                foto.ScaleToFit(550, 550);
                foto.SetAbsolutePosition(60f, 100f);
                foto.Alignment = iTextSharp.text.Image.ALIGN_CENTER; // (Chunk.ALIGN_MIDDLE);

                pdf.Add(foto);
            }
            catch (Exception ex)
            {
                string msg = ex.Message; //  .printStackTrace();
            }
        }
    }
}