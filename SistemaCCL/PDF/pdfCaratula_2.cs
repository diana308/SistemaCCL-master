using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CCL.BusinessEntities;
using CCL.BusinessLogic;
using System.Globalization;
using System.Collections.Generic;

namespace SistemaCCL.PDF
{
    public class pdfCaratula_2
    {
        public static void PageCaratula(Document pdf, Solicitud Sol, Sede Se, Sala Sa, List<Contraparte> lstContra, PdfWriter writer)
        {

            string DomicilioSede = UtileriasBL.ObtieneDomicilioSede(Se);

            string NombreBuzon = UtileriasBL.GetNombreBuzon(Sol);
            string QrCodeRuta = @"C:\CCLArchivos\IMG\";
            string NombreTrabajador = UtileriasBL.GetNombreTrabajador(Sol.Solicitantes, lstContra);
            string NombrePatron = UtileriasBL.GetNombrePatron(Sol.Solicitantes, lstContra);
            string AnioActualTexto = UtileriasBL.ObtieneAnioATexto(DateTime.Now.Year).ToUpper();
            string OcupacionTrabajador = UtileriasBL.GetOcupacionTrabajador(Sol.Solicitantes, Sol.Contrapartes);
            string CiudadTrabajador = UtileriasBL.GetCiudad(Sol.Solicitantes, Sol.Contrapartes, true);
            string DireccionTrabajador = UtileriasBL.GetDireccion(Sol.Solicitantes, Sol.Contrapartes, true);
            string ColoniaTrabajador = UtileriasBL.GetColonia(Sol.Solicitantes, Sol.Contrapartes, true);
            string EstadoCivil = UtileriasBL.GetEstadoCivil(Sol.Solicitantes, Sol.Contrapartes, true);
            int AniosEdad = UtileriasBL.GetAniosEdad(Sol.Solicitantes, Sol.Contrapartes, true);

            string CiudadPatron = UtileriasBL.GetCiudad(Sol.Solicitantes, Sol.Contrapartes, false);
            string DireccionPatron = UtileriasBL.GetDireccion(Sol.Solicitantes, Sol.Contrapartes, false);
            string ColoniaPatron = UtileriasBL.GetColonia(Sol.Solicitantes, Sol.Contrapartes, false);
            string RepresentanteLegal = UtileriasBL.GetRepresentante(Sol.Solicitantes, Sol.Contrapartes, false);
            string MesActual = UtileriasBL.GetNombreMes(DateTime.Now.Month).ToUpper();

            if (!System.IO.Directory.Exists(QrCodeRuta))
            {
                System.IO.Directory.CreateDirectory(QrCodeRuta);
            }

            byte[] bQrCode = null;

            QrCodeRuta = CCL.BusinessLogic.UtileriasBL.GenerarQRCodeCaratula(Sol.NumeroExpediente, Sol.SolicitudID.ToString(), Sol.SedeCompetencia.Nombre, QrCodeRuta, out bQrCode, 100, 100);

            // MemoryStream ms = new MemoryStream();
            ///PdfWriter writer = PdfWriter.GetInstance(pdf, ms);
            pdf.SetPageSize(PageSize.Legal);//Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Convenio de Conciliación Efectivo 1F-1F");
            //pdf.Open();

            BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, false);
            iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 16f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
            iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 12f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
            iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 10f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

            BaseFont _detalle = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
            iTextSharp.text.Font detalle = new iTextSharp.text.Font(_detalle, 10f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _pequenio = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
            iTextSharp.text.Font pequenio = new iTextSharp.text.Font(_detalle, 8f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            //iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(Path.Combine("img", "logo_sg.png"));

            Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\Logo_Poder.png"}");
            logo.ScaleToFit(100f, 100f);

            Image qr = Image.GetInstance(QrCodeRuta);
            qr.ScaleToFit(90f, 90f);
            //var tbl1 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            //tbl1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

            var tbl = new PdfPTable(new float[] { 1, 3, 1 }) { WidthPercentage = 100 };
            tbl.AddCell(new PdfPCell(logo) { Border = 0, Rowspan = 3, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl.AddCell(new PdfPCell(new Phrase("EXPEDIENTE: " + Sol.NumeroExpediente, detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
            tbl.AddCell(new PdfPCell(qr) { Border = 0, Rowspan = 3, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("CENTRO DE CONCILIACIÓN LABORAL DEL ESTADO DE GUANAJUATO ", detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
            tbl.AddCell(new PdfPCell(new Phrase(DomicilioSede, detalle)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1 });
           
            pdf.Add(tbl);

            var phrase = new Phrase();
            phrase.Add(new Chunk("\n"));
            Paragraph parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
            pdf.Add(parag);
                        
            var tbl1 = new PdfPTable(new float[] { 4, 1, 4 }) { WidthPercentage = 100 };
            //tbl1.DefaultCell.Border = iTextSharp.text.Rectangle.TOP_BORDER;
            tbl1.AddCell(new PdfPCell(new Phrase("")) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            
            pdf.Add(tbl1);

            phrase = new Phrase();
            phrase.Add(new Chunk("\n"));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
            pdf.Add(parag);

            var tbl2 = new PdfPTable(new float[] { 4, 1, 4 }) { WidthPercentage = 100 };
            //tbl2.DefaultCell.Border = iTextSharp.text.Rectangle.RECTANGLE;            
            tbl2.AddCell(new PdfPCell(new Phrase("Clave de Clasificación Archivística ", detalle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 } );
            tbl2.AddCell(new PdfPCell(new Phrase(" - ", detalle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl2.AddCell(new PdfPCell(new Phrase("Número consecutivo / año de apertura", detalle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            
            pdf.Add(tbl2);

            var tbl3 = new PdfPTable(new float[] { 4, 1, 4 }) { WidthPercentage = 100 };
            //tbl3.DefaultCell.Border = iTextSharp.text.Rectangle.RECTANGLE;
            tbl3.AddCell(new PdfPCell(new Phrase("\n", detalle)) { Border = 1, Rowspan=1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl3.AddCell(new PdfPCell(new Phrase(" - ", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl3.AddCell(new PdfPCell(new Phrase("\n", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });

            pdf.Add(tbl3);

            var tbl4 = new PdfPTable(new float[] { 2, 2}) { WidthPercentage = 100 };
            //tbl4.DefaultCell.Border = iTextSharp.text.Rectangle.TOP_BORDER;
            tbl4.AddCell(new PdfPCell(new Phrase("Leyenda de clasificación:", detalle)) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            tbl4.AddCell(new PdfPCell(new Phrase("  ", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
            
            pdf.Add(tbl4);
            
            //pdf.Add(new Chunk("\n"));            

            var tbl5 = new PdfPTable(new float[] { 2, 2 }) { WidthPercentage = 100 };
            //tbl5.DefaultCell.Border = iTextSharp.text.Rectangle.BOTTOM_BORDER;
            tbl5.AddCell(new PdfPCell(new Phrase("Fondo:", detalle)) { Border = 1, VerticalAlignment = Element.ALIGN_CENTER, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            tbl5.AddCell(new PdfPCell(new Phrase(" ", detalle)) { Border = 1, Rowspan=1, VerticalAlignment = Element.ALIGN_LEFT, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl5);

            
            tbl5 = new PdfPTable(new float[] { 2, 2 }) { WidthPercentage = 100 };
            //tbl5.DefaultCell.Border = iTextSharp.text.Rectangle.BOTTOM_BORDER;
            tbl5.AddCell(new PdfPCell(new Phrase("Subfondo:", detalle)) { Border = 1, VerticalAlignment = Element.ALIGN_CENTER, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            tbl5.AddCell(new PdfPCell(new Phrase(" ", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_LEFT, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl5);
                       

            tbl5 = new PdfPTable(new float[] { 2, 2 }) { WidthPercentage = 100 };
            //tbl5.DefaultCell.Border = iTextSharp.text.Rectangle.BOTTOM_BORDER;
            tbl5.AddCell(new PdfPCell(new Phrase("Sección:", detalle)) { Border = 1, VerticalAlignment = Element.ALIGN_CENTER, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            tbl5.AddCell(new PdfPCell(new Phrase(" ", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_LEFT, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl5);


            tbl5 = new PdfPTable(new float[] { 2, 2 }) { WidthPercentage = 100 };
            //tbl5.DefaultCell.Border = iTextSharp.text.Rectangle.BOTTOM_BORDER;
            tbl5.AddCell(new PdfPCell(new Phrase("Subsección:", detalle)) { Border = 1, VerticalAlignment = Element.ALIGN_CENTER, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            tbl5.AddCell(new PdfPCell(new Phrase(" ", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_LEFT, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl5);


            tbl5 = new PdfPTable(new float[] { 2, 2 }) { WidthPercentage = 100 };
            //tbl5.DefaultCell.Border = iTextSharp.text.Rectangle.BOTTOM_BORDER;
            tbl5.AddCell(new PdfPCell(new Phrase("Serie:", detalle)) { Border = 1, VerticalAlignment = Element.ALIGN_CENTER, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            tbl5.AddCell(new PdfPCell(new Phrase(" ", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_LEFT, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl5);


            tbl5 = new PdfPTable(new float[] { 2, 2 }) { WidthPercentage = 100 };
            //tbl5.DefaultCell.Border = iTextSharp.text.Rectangle.BOTTOM_BORDER;
            tbl5.AddCell(new PdfPCell(new Phrase("Subserie:", detalle)) { Border = 1, VerticalAlignment = Element.ALIGN_CENTER, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            tbl5.AddCell(new PdfPCell(new Phrase(" ", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_LEFT, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl5);


            tbl5 = new PdfPTable(new float[] { 2, 2 }) { WidthPercentage = 100 };
            //tbl5.DefaultCell.Border = iTextSharp.text.Rectangle.BOTTOM_BORDER;
            tbl5.AddCell(new PdfPCell(new Phrase("Área responsable:", detalle)) { Border = 1, VerticalAlignment = Element.ALIGN_CENTER, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            tbl5.AddCell(new PdfPCell(new Phrase(" ", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_LEFT, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl5);

            
            tbl5 = new PdfPTable(new float[] { 1, 3 }) { WidthPercentage = 100 };
            //tbl5.DefaultCell.Border = iTextSharp.text.Rectangle.BOTTOM_BORDER;
            tbl5.AddCell(new PdfPCell(new Phrase("Signatura de instalación:", detalle)) { Border = 1, VerticalAlignment = Element.ALIGN_CENTER, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            tbl5.AddCell(new PdfPCell(new Phrase("    ESTANTE (                  )                        CAJA (           /           )", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_LEFT, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl5);

            tbl5 = new PdfPTable(new float[] { 1, 3 }) { WidthPercentage = 100 };
            //tbl5.DefaultCell.Border = iTextSharp.text.Rectangle.BOTTOM_BORDER;
            tbl5.AddCell(new PdfPCell(new Phrase("Lugar:", detalle)) { Border = 1, VerticalAlignment = Element.ALIGN_CENTER, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            tbl5.AddCell(new PdfPCell(new Phrase(DomicilioSede, detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_LEFT, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl5);
                    
            tbl5 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            //tbl5.DefaultCell.Border = iTextSharp.text.Rectangle.BOTTOM_BORDER;
            tbl5.AddCell(new PdfPCell(new Phrase("Contenido:", detalle)) { Border = 1, VerticalAlignment = Element.ALIGN_CENTER, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });            
            pdf.Add(tbl5);

            tbl5 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            tbl5.AddCell(new PdfPCell(new Phrase("____________________________________________________________________________________________", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_LEFT, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl5);
            tbl5 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            tbl5.AddCell(new PdfPCell(new Phrase("____________________________________________________________________________________________", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_LEFT, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 1, BorderWidthBottom = 1, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl5);

            pdf.Add(new Chunk("\n"));

            var tbl6 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            tbl6.AddCell(new PdfPCell(new Phrase(" Apertura: ___/____ /_____    Cierre: ______/________/______        Fojas al acuerdo de archivo", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_JUSTIFIED, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 1, BorderWidthBottom = 0, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl6);
            
            tbl6 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            tbl6.AddCell(new PdfPCell(new Phrase("definitivo: ___________", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_JUSTIFIED, HorizontalAlignment = Element.ALIGN_RIGHT, Colspan = 1, BorderWidthBottom = 0, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl6);
            
            pdf.Add(new Chunk("\n"));

            tbl6 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            tbl6.AddCell(new PdfPCell(new Phrase("Valores Documentales:             Administrativo: _____  Legal: X  Fiscal: ____ Contable: _____", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_JUSTIFIED, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 1, BorderWidthBottom = 0, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl6);

            pdf.Add(new Chunk("\n"));

            tbl6 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            tbl6.AddCell(new PdfPCell(new Phrase("Vigencia Documental:             _____________________________________________________________", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_JUSTIFIED, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 1, BorderWidthBottom = 0, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl6);

            pdf.Add(new Chunk("\n"));

            tbl6 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            tbl6.AddCell(new PdfPCell(new Phrase("Plazo de conservación:        Archivo de Trámite:             Archivo de Concentración:       ", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_LEFT, HorizontalAlignment = Element.ALIGN_LEFT, Colspan = 1, BorderWidthBottom = 0, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl6);

            pdf.Add(new Chunk("\n"));

            tbl6 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            tbl6.AddCell(new PdfPCell(new Phrase("PRUEBAS DOCUMENTALES:   SI(   )	CANTIDAD DE SOBRES: (      )     DEVOLUCIÓN (    )      ", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_JUSTIFIED, HorizontalAlignment = Element.ALIGN_RIGHT, Colspan = 1, BorderWidthBottom = 0, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl6);

            tbl6 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            tbl6.AddCell(new PdfPCell(new Phrase("                              CANTIDAD DE CAJAS: (      )                              ", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_JUSTIFIED, HorizontalAlignment = Element.ALIGN_RIGHT, Colspan = 1, BorderWidthBottom = 0, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl6);

            tbl6 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            tbl6.AddCell(new PdfPCell(new Phrase("                              NO(      )                                                      ", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_JUSTIFIED, HorizontalAlignment = Element.ALIGN_RIGHT, Colspan = 1, BorderWidthBottom = 0, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl6);

            pdf.Add(new Chunk("\n"));

            phrase = new Phrase();
            phrase.Add(new Chunk("TIPO DE               ", detalle));
            phrase.Add(new Chunk("CADUCIDAD(   ) PRESCRIPCIÓN(   )      DESISTIMIENTO(   ) ", pequenio));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }

            tbl6 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            tbl6.AddCell(new PdfPCell(phrase) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_JUSTIFIED, HorizontalAlignment = Element.ALIGN_RIGHT, Colspan = 1, BorderWidthBottom = 0, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            //tbl6.AddCell(new PdfPCell(new Phrase("TIPO DE               CADUCIDAD( ) PRESCRIPCIÓN( )      DESISTIMIENTO( )", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_JUSTIFIED, HorizontalAlignment = Element.ALIGN_RIGHT, Colspan = 1, BorderWidthBottom = 0, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl6);

            phrase = new Phrase();
            phrase.Add(new Chunk("CONCLUSIÓN: ", detalle));
            phrase.Add(new Chunk("LAUDO CUMPLIMIENTADO(   )   CONVENIO(   )     INCOMPETENCIA(   ) ", pequenio));
            parag = new Paragraph(phrase);
            parag.SetAlignment("Justify"); //{ Alignment = Element.ALIGN_JUSTIFIED }
                           

            tbl6 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            tbl6.AddCell(new PdfPCell(phrase) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_JUSTIFIED, HorizontalAlignment = Element.ALIGN_RIGHT, Colspan = 1, BorderWidthBottom = 0, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            //tbl6.AddCell(new PdfPCell(new Phrase("CONCLUSIÓN: ", detalle)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_JUSTIFIED, HorizontalAlignment = Element.ALIGN_RIGHT, Colspan = 1, BorderWidthBottom = 0, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl6);

            tbl6 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 100 };
            tbl6.AddCell(new PdfPCell(new Phrase("      OTRO(  )___________________________________________________________________", pequenio)) { Border = 1, Rowspan = 1, VerticalAlignment = Element.ALIGN_JUSTIFIED, HorizontalAlignment = Element.ALIGN_RIGHT, Colspan = 1, BorderWidthBottom = 0, BorderWidthTop = 0, BorderWidthLeft = 0, BorderWidthRight = 0 });
            pdf.Add(tbl6);
            
            
        }

    }
}
