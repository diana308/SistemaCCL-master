using CCL.Core.BusinessEntities;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Web.PDF
{
    public class PrecapturaRatificacionAcuse
    {
        public string sMensaje { get; set; }
        public string sRutaPDF { get; set; }
        public static void acuse(Document pdf, PrecapturaPersonas pp, PrecapturaEmpresas ep, PrecapturaDomicilios dp, PrecapturaPersonas pt, PrecapturaDomicilios dt, PrecapturaRatificaciones r)
        {
            try
            {
                CultureInfo.CreateSpecificCulture("es-ES");
                DateTime FechaPrecaptura = (DateTime)(r != null && r.FechaCaptura != DateTime.MinValue ? r.FechaCaptura : DateTime.MinValue);
                string domicilioSede = "";
                string patron = "";
                string trabajador = "";

                if (r != null && r.Sede != null && r.Sede.Domicilio != null)
                {
                    domicilioSede = r.Sede.Domicilio.Calle + " " + r.Sede.Domicilio.NumeroExterior + ", " + r.Sede.Domicilio.Colonia + ", " + r.Sede.Nombre + ", " + "Guanajuato, C.P." + r.Sede.Domicilio.CP;
                }
                patron = pp != null && pp.PrecapturaPersonaID != Guid.Empty ?   pp.Nombre + " " + pp.PrimerApellido + " " + pp.SegundoApellido : ep.NombreComercial + ", " + ep.RazonSocial + " ";
                trabajador = pt != null && pt.PrecapturaPersonaID != Guid.Empty ? pt.Nombre + " " + pt.PrimerApellido + " " + pt.SegundoApellido : "";

                string QrCodeRuta = @"C:\CCLArchivos\IMG\";
                if (!System.IO.Directory.Exists(QrCodeRuta))
                {
                    System.IO.Directory.CreateDirectory(QrCodeRuta);
                }

                byte[] bQrCode = null;
                QrCodeRuta = CCL.BusinessLogic.UtileriasBL.GenerarQRCodeEnLinea(r.NumeroExpediente, r.PrecapturaRatificacionID.ToString(), r.Sede.Nombre, QrCodeRuta, out bQrCode, 100, 100);

                // Le colocamos el título y el autor
                // **Nota: Esto no será visible en el documento
                pdf.SetPageSize(PageSize.Letter);//Tamaño de página
                pdf.AddAuthor("Centro de Conciliación Laboral");
                pdf.AddTitle("CONSTANCIA DE CAPTURA DE RATIFICACIÓN DE CONVENIO");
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
                tbl.AddCell(new PdfPCell(new Phrase("", detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
                tbl.AddCell(new PdfPCell(qr) { Border = 0, Rowspan = 4, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_RIGHT });
                tbl.AddCell(new PdfPCell(new Phrase("CAPTURA: " + r.NumeroExpediente, detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
                tbl.AddCell(new PdfPCell(new Phrase("PARTE PATRONAL: " + patron.ToUpper(), detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
                tbl.AddCell(new PdfPCell(new Phrase("PARTE TRABAJADORA: " + trabajador.ToUpper(), detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });

                pdf.Add(tbl);
                pdf.Add(new Chunk(""));

                var phrase = new Phrase();
                Paragraph parag = new Paragraph(phrase);

                phrase = new Phrase();
                phrase.Add(new Chunk("Delegación Regional " + r.Sede.Nombre + " del Centro de Conciliación Laboral del Estado de Guanajuato", parrafoBold));
                phrase.Add(new Chunk("\n"));
                phrase.Add(new Chunk("Presente", parrafoBold));
                parag = new Paragraph(phrase);
                parag.SetAlignment("LEFT");
                pdf.Add(parag);
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));

                phrase = new Phrase();
                phrase.Add(new Chunk("Con fundamento en los artículos 987 de la Ley Federal del Trabajo, realizo la siguiente precaptura de mis datos con el objeto de iniciar el procedimiento de Ratificación de Convenio prejudicial, proporcionado la siguiente información: ", parrafo));
                parag = new Paragraph(phrase);
                parag.SetAlignment("JUSTIFY");
                pdf.Add(parag);
                pdf.Add(new Chunk(""));
                pdf.Add(new Chunk(""));

                var tbl3 = new PdfPTable(new float[] { 15f, 35f }) { WidthPercentage = 70 };
                tbl3.AddCell(new PdfPCell(new Phrase("Fecha de precaptura:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase(FechaPrecaptura.ToString("D", CultureInfo.CreateSpecificCulture("es-MX")), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase("Patrón:", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase(patron.ToUpper(), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase("Trabajador(a):", parrafoBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                tbl3.AddCell(new PdfPCell(new Phrase(trabajador.ToUpper(), parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
                pdf.Add(tbl3);

                pdf.Add(new Chunk("\n"));
   
                phrase = new Phrase();
                phrase.Add(new Chunk("Si ya cuenta con cita, le informamos que el tiempo máximo de tolerancia para comparecer las partes a su cita de ratificación es de 15 minutos, sin excepción.", parrafo));
                parag = new Paragraph(phrase);
                parag.SetAlignment("JUSTIFY");
                pdf.Add(parag);

                pdf.Add(new Chunk("\n"));

                phrase = new Phrase();
                phrase.Add(new Chunk("Respecto al convenio, debe presentarse en TRES TANTOS POR CADA TRABAJADOR Y LAS PARTES DEBEN ACREDITAR DEBIDAMENTE SU PERSONALIDAD, el formato debe atender los requisitos mínimos establecidos en el artículo 33 y 987 de la Ley Federal del Trabajo.", parrafo));
                parag = new Paragraph(phrase);
                parag.SetAlignment("JUSTIFY");
                pdf.Add(parag);
                pdf.Add(new Chunk("\n"));

                phrase = new Phrase(); 
                phrase.Add(new Chunk("Así mismo, le referimos que la competencia por materia del Centro de Conciliación Laboral del Estado de Guanajuato, Delegación León, será analizada en el momento de verificar su documentación en la fecha de la ratificación.", parrafo));
   
                parag = new Paragraph(phrase);
                parag.SetAlignment("JUSTIFY");
                pdf.Add(parag);
                pdf.Add(new Chunk("\n"));

                phrase = new Phrase(); 
                phrase.Add(new Chunk("NOTA: LOS DOCUMENTOS DEBEN PRESENTARSE EN ORIGINAL Y COPIAS SIMPLES LEGIBLES, ORDENADAS Y COMPLETAS PARA SU DEBIDO COTEJO EN TODOS LOS CASOS.", parrafo));
                parag = new Paragraph(phrase);
                parag.SetAlignment("JUSTIFY");
                pdf.Add(parag);
                pdf.Add(new Chunk("\n"));

                phrase = new Phrase(); 
                phrase.Add(new Chunk("Por último, le referimos que las instalaciones del Centro de Conciliación Laboral del Estado de Guanajuato, ", parrafo));
                phrase.Add(new Chunk("Delegación Regional " + r.Sede.Nombre + ", se encuentran ubicadas en " + domicilioSede, parrafoBold));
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
                foto.Alignment = iTextSharp.text.Image.ALIGN_CENTER;

                pdf.Add(foto);
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
            }
        }
    }
}