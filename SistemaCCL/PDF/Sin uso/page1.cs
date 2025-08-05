using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CCL.BusinessEntities;
using System.Globalization;

namespace SistemaCCL.PDF
{
    public class page1
    {
        private static string GetNombreMes(int NumeroMes)
        {
            try
            {
                DateTimeFormatInfo formatoFecha = CultureInfo.CurrentCulture.DateTimeFormat;
                string nombreMes = formatoFecha.GetMonthName(NumeroMes);
                return nombreMes;
            }
            catch
            {
                return "Desconocido";
            }
        }

        private readonly static string _lopsem = "";


        public static byte[] PageText(Document pdf, Solicitud sol)
        {
            string NombresContraparte = "";
            string QrCodeRuta = @"C:\CCLArchivos\IMG\";
            
            if (!System.IO.Directory.Exists(QrCodeRuta))
            {
                System.IO.Directory.CreateDirectory(QrCodeRuta);
            }

            byte[] bQrCode = null;

            QrCodeRuta = CCL.BusinessLogic.UtileriasBL.GenerarQRCode(sol.NumeroExpediente, sol.SedeCompetencia.Nombre, QrCodeRuta, out bQrCode, 150, 150);

            if (sol.Contrapartes != null)
            {
                foreach (Contraparte con in sol.Contrapartes)
                {
                    NombresContraparte = NombresContraparte + con.Nombre + ", ";
                }

            }


            var memoryStream = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Carátula");
            pdf.Open();
            var fontStyle = FontFactory.GetFont("Arial", 12);

            BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1250, true);
            iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 35f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
            iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 12f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
            iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 10f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

            BaseFont _detalle = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1250, true);
            iTextSharp.text.Font detale = new iTextSharp.text.Font(_detalle, 12f, iTextSharp.text.Font.BOLD, new BaseColor(255, 255, 255));

            Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo_sg.png"}");
            logo.ScaleToFit(150f, 150f);

            var tbl = new PdfPTable(new float[] { 40f, 60f }) { WidthPercentage = 100 };
            tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tbl.AddCell(new PdfPCell(new Phrase("Centro de Conciliación Laboral Sede " + sol.SedeCompetencia.Nombre + ", Guanajuato", subtitulo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tbl.AddCell(new PdfPCell(new Phrase(sol.FechaHoraSolicitud.Day.ToString() + " de " + sol.FechaHoraSolicitud.Month.ToString() + " de " + sol.FechaHoraSolicitud.Year.ToString(), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
            //tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
            pdf.Add(tbl);


            //Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo_sg.png"}");
            logo.ScaleToFit(150f, 150f);
            //PdfPTable table = new PdfPTable(2);
            //PdfPCell cell = new PdfPCell();
            //cell.Colspan = 2;
            //cell.HorizontalAlignment = 1; //0=Left, 1=Centre, 2=Right
            //cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            ////cell.Border = PdfPCell.RIGHT_BORDER;
            //cell.Border = PdfPCell.NO_BORDER;
            //table.TotalWidth = 500f;
            //table.LockedWidth = true;
            //float[] anchoDeColumnas1 = new float[] { 150f, 350f };
            //table.SetWidths(anchoDeColumnas1);
            ////float[] widths = new float[] { 100f, 400f };

            //table.AddCell(cell);

            //table.AddCell(logo);
            //table.AddCell("Centro de Conciliación Laboral Sede  León, Guanajuato.");

            //table.SpacingAfter = 50f;

            //table.AddCell("Col 3 Row 1");


            //table.DefaultCell.Border = Rectangle.NO_BORDER;

            //table.DefaultCell.Border = Rectangle.NO_BORDER;

            //pdf.Add(table);


            //Imagen



            // pdf.Add(logo);

            //float Resolution = logo.Width / logo.ScaledWidth * 72f;
            //var title = new Paragraph("Centro de Conciliación Laboral Sede  León, Guanajuato.", new Font(Font.NORMAL, 12, Font.BOLD));
            //title.SpacingAfter = 10f;
            //title.HasLeading();
            //title.SetAlignment("Left");
            //pdf.Add(title);

            // Create and add a Paragraph
            var p = new Paragraph("Expediente número:", new Font(Font.HELVETICA, 14));
            p.SpacingAfter = 10f;
            p.SetAlignment("CENTER");
            pdf.Add(p);
            var p1 = new Paragraph(sol.NumeroExpediente, new Font(Font.HELVETICA, 14, Font.BOLD));  //"00001/2021/LN/SCL"
            p1.SpacingAfter = 15f;
            p1.SetAlignment("CENTER");
            pdf.Add(p1);
            //"\wwwroot\img\qrCodeGas.png"

            //string codigoqr = $"{Directory.GetCurrentDirectory()}{@QrCodeRuta}";
            Image qr = Image.GetInstance(QrCodeRuta);
            qr.SetAbsolutePosition(
            (PageSize.Letter.Width - qr.ScaledWidth) / 2,
            (PageSize.Letter.Height - qr.ScaledHeight) / 2);
            qr.SpacingAfter = 50f;
            pdf.Add(qr);

            ////table2
            //PdfPTable tblPrueba1 = new PdfPTable(3);
            //tblPrueba1.WidthPercentage = 100;

            //example

            PdfPTable table1 = new PdfPTable(2);
            PdfPCell cell1 = new PdfPCell(new Phrase("Apertura"));
            cell1.Colspan = 2;

            cell1.HorizontalAlignment = 1; //0=Left, 1=Centre, 2=Right
            table1.TotalWidth = 400f;
            table1.LockedWidth = true;


            float[] anchoDeColumnas = new float[] { 100f, 300f };
            table1.SetWidths(anchoDeColumnas);
            //float[] widths = new float[] { 100f, 400f };
            cell1.Border = PdfPCell.NO_BORDER;
            table1.AddCell(cell1);

            table1.AddCell("Fecha");
            table1.AddCell(sol.FechaHoraSolicitud.Day.ToString() + " de " +
                            GetNombreMes(sol.FechaHoraSolicitud.Month) + " de " +
                            sol.FechaHoraSolicitud.Year.ToString());
                  //"08 de marzo de 2021");
            table1.AddCell("Hora");
            table1.AddCell(sol.FechaHoraSolicitud.TimeOfDay.ToString() );  //"13:30 horas"
            table1.AddCell("Lugar");
            table1.AddCell("Centro de Conciliación Laboral sede " +
                            sol.SedeCompetencia.Nombre + " Guanajuato");
            table1.AddCell("Contenido");
            table1.AddCell((sol.Solicitantes != null && sol.Solicitantes.Count > 0 ? sol.Solicitantes[0].Persona.Nombre : "") +

                           " VS " + NombresContraparte);

            table1.SpacingAfter = 50f;
            table1.DefaultCell.Border = Rectangle.NO_BORDER;
            pdf.Add(table1);
            pdf.Close();
            return memoryStream.ToArray();
        }
        public static byte[] PageText(Document pdf)
        {
            var memoryStream = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Carátula");
            pdf.Open();
            var fontStyle = FontFactory.GetFont("Arial", 12);

            BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1250, true);
            iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 35f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
            iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 12f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
            iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 10f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

            BaseFont _detalle = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1250, true);
            iTextSharp.text.Font detale = new iTextSharp.text.Font(_detalle, 12f, iTextSharp.text.Font.BOLD, new BaseColor(255, 255, 255));

            Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo_sg.png"}");
            logo.ScaleToFit(150f, 150f);

            var tbl = new PdfPTable(new float[] { 40f, 60f }) { WidthPercentage = 100 };
            tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tbl.AddCell(new PdfPCell(new Phrase("Centro de Conciliación Laboral Sede  León, Guanajuato", subtitulo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tbl.AddCell(new PdfPCell(new Phrase("08 de marzo de 2021", parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
            //tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
            pdf.Add(tbl);


            //Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo_sg.png"}");
            logo.ScaleToFit(150f, 150f);
            //PdfPTable table = new PdfPTable(2);
            //PdfPCell cell = new PdfPCell();
            //cell.Colspan = 2;
            //cell.HorizontalAlignment = 1; //0=Left, 1=Centre, 2=Right
            //cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            ////cell.Border = PdfPCell.RIGHT_BORDER;
            //cell.Border = PdfPCell.NO_BORDER;
            //table.TotalWidth = 500f;
            //table.LockedWidth = true;
            //float[] anchoDeColumnas1 = new float[] { 150f, 350f };
            //table.SetWidths(anchoDeColumnas1);
            ////float[] widths = new float[] { 100f, 400f };

            //table.AddCell(cell);

            //table.AddCell(logo);
            //table.AddCell("Centro de Conciliación Laboral Sede  León, Guanajuato.");

            //table.SpacingAfter = 50f;

            //table.AddCell("Col 3 Row 1");


            //table.DefaultCell.Border = Rectangle.NO_BORDER;

            //table.DefaultCell.Border = Rectangle.NO_BORDER;

            //pdf.Add(table);


            //Imagen



            // pdf.Add(logo);

            //float Resolution = logo.Width / logo.ScaledWidth * 72f;
            //var title = new Paragraph("Centro de Conciliación Laboral Sede  León, Guanajuato.", new Font(Font.NORMAL, 12, Font.BOLD));
            //title.SpacingAfter = 10f;
            //title.HasLeading();
            //title.SetAlignment("Left");
            //pdf.Add(title);

            // Create and add a Paragraph
            var p = new Paragraph("Expediente número:", new Font(Font.HELVETICA, 14));
            p.SpacingAfter = 10f;
            p.SetAlignment("CENTER");
            pdf.Add(p);
            var p1 = new Paragraph("00001/2021/LN/SCL", new Font(Font.HELVETICA, 14, Font.BOLD));
            p1.SpacingAfter = 15f;
            p1.SetAlignment("CENTER");
            pdf.Add(p1);

            string codigoqr = $"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\qr-12-usos-del-qr.png"}";
            Image qr = Image.GetInstance(codigoqr);
            qr.SetAbsolutePosition(
            (PageSize.Letter.Width - qr.ScaledWidth) / 2,
            (PageSize.Letter.Height - qr.ScaledHeight) / 2);
            qr.SpacingAfter = 50f;
            pdf.Add(qr);

            ////table2
            //PdfPTable tblPrueba1 = new PdfPTable(3);
            //tblPrueba1.WidthPercentage = 100;

            //example

            PdfPTable table1 = new PdfPTable(2);
            PdfPCell cell1 = new PdfPCell(new Phrase("Apertura"));
            cell1.Colspan = 2;

            cell1.HorizontalAlignment = 1; //0=Left, 1=Centre, 2=Right
            table1.TotalWidth = 400f;
            table1.LockedWidth = true;


            float[] anchoDeColumnas = new float[] { 100f, 300f };
            table1.SetWidths(anchoDeColumnas);
            //float[] widths = new float[] { 100f, 400f };
            cell1.Border = PdfPCell.NO_BORDER;
            table1.AddCell(cell1);

            table1.AddCell("Fecha");
            table1.AddCell("08 de marzo de 2021");
            table1.AddCell("Hora");
            table1.AddCell("13:30 horas");
            table1.AddCell("Lugar");
            table1.AddCell("Centro de Conciliación Laboral sede León Guanajuato");
            table1.AddCell("Contenido");
            table1.AddCell("John Doe VS Jane Doe S.A. de C.V.");
            table1.SpacingAfter = 50f;
            table1.DefaultCell.Border = Rectangle.NO_BORDER;
            pdf.Add(table1);
            pdf.Close();
            return memoryStream.ToArray();
        }
    }
}