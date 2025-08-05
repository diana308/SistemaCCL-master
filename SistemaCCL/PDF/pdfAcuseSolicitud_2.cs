using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CCL.BusinessEntities;
using CCL.BusinessLogic;
using System.Globalization;
using System;

namespace SistemaCCL.PDF
{
    public class PdfAcuseSolicitud_2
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

        private static string ObtieneDiaDeLaSemana(int numdia)
        {
            string nombre = "";

            switch (numdia)
            {
                case 0:
                    nombre = "Domingo";
                    break;
                case 1:
                    nombre = "Lunes";
                    break;
                case 2:
                    nombre = "Martes";
                    break;
                case 3:
                    nombre = "Miércoles";
                    break;
                case 4:
                    nombre = "Jueves";
                    break;
                case 5:
                    nombre = "Viernes";
                    break;
                case 6:
                    nombre = "Sábado";
                    break;
            }

            return nombre;
        }


        public static void PageTable(Document pdf, Solicitud Sol, Audiencia A, Sede Se, PdfWriter writer)
        {

            string DomicilioSede = "";

            DomicilioSede = UtileriasBL.ObtieneDomicilioSede(Se);

            // MemoryStream ms = new MemoryStream();
            ///PdfWriter writer = PdfWriter.GetInstance(pdf, ms);
            pdf.SetPageSize(PageSize.Letter);//Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Acuse de solicitud de conciliación laboral");
            //pdf.Open();

            BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1250, true);
            iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 16f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
            iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 14f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, true);
            iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 12f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

            BaseFont _detalle = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1250, true);
            iTextSharp.text.Font detalle = new iTextSharp.text.Font(_detalle, 12f, iTextSharp.text.Font.BOLD, new BaseColor(255, 255, 255));

            //iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(Path.Combine("img", "logo_sg.png"));

            //Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo_sg.png"}");
            //logo.ScaleToFit(150f, 150f);

            var tbl = new PdfPTable(new float[] { 10f, 50f, 40f }) { WidthPercentage = 100 };
            tbl.AddCell(new PdfPCell() { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER });
            tbl.AddCell(new PdfPCell(new Phrase(" ", subtitulo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 2 });
            tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Asunto:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Acuse de solicitud de conciliación laboral", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Fecha y hora:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase(Sol.FechaHoraSolicitud.Day.ToString() + " de " +
                                GetNombreMes(Sol.FechaHoraSolicitud.Month) + " de " +
                                Sol.FechaHoraSolicitud.Year.ToString() + " " + Sol.FechaHoraSolicitud.Hour.ToString() + ":" +
                                    Sol.FechaHoraSolicitud.Minute.ToString("00") + " horas.", parrafo))
            { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });
            tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Folio de la solicitud:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase(Sol.FolioSolicitud, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });  //"1/2021/LN"
            tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase("Número de expediente:", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
            tbl.AddCell(new PdfPCell(new Phrase(Sol.NumeroExpediente, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_LEFT });   //"00001/2021/LN/SCL"
            //tbl.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyy hh:mm:ss"), parrafo)) { Border = 1, HorizontalAlignment = Element.ALIGN_RIGHT });
            pdf.Add(tbl);
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("Persona física o moral", subtitulo) { Alignment = Element.ALIGN_LEFT });
            pdf.Add(new Chunk("\n"));
            pdf.Add(new Paragraph("En atención a su solicitud de conciliación laboral con " + UtileriasBL.ObtieneNombresContraparte(Sol) + " se informa que su Audiencia " +
                "para desahogar el proceso será el " +
                                                        ObtieneDiaDeLaSemana((int)A.FechaAudManual.DayOfWeek) + " " +
                                                       A.FechaAudManual.Day.ToString() + " de " +
                                                       GetNombreMes(A.FechaAudManual.Month) + " de " +
                                                       A.FechaAudManual.Year.ToString() +
                                                        " " +
                                                       ", en la sala " + "\"" +
                                                       //"__________________________________" +
                                                       (A.SalaAudManual != null ? A.SalaAudManual : "____________________") + "\"" +
                                                       //" salaid"+ A.SalaAudID +
                                                       " del Centro de Conciliación Laboral " + " sede " +
                (Sol != null && Sol.SedeCompetencia != null && Sol.SedeCompetencia.Nombre != null ? Sol.SedeCompetencia.Nombre : string.Empty) +
                ", ubicada en " + DomicilioSede + ", Guanajuato.", parrafo)
            { Alignment = Element.ALIGN_JUSTIFIED });
            pdf.Add(new Chunk("\n"));
            //pdf.Add(new Paragraph("Cabe mencionar que el solicitante proporciono los siguientes documentos como parte" +
            //    "de su solicitud, siendo los que se mencionan a continuación: recibo de nómina, INE ", parrafo)
            //{ Alignment = Element.ALIGN_JUSTIFIED });

            //pdf.Add(new Chunk("\n"));
            //if (DateTime.Now.Year == 2022)
            //{
            //    pdf.Add(new Paragraph("Centro de Conciliación Laboral sede " +
            //                       (Sol != null && Sol.SedeCompetencia != null && Sol.SedeCompetencia.Nombre != null ?
            //                        Sol.SedeCompetencia.Nombre : "___________________") +
            //                         ", Guanajuato. «2022: Año del Festival Internacional Cervantino. 50 años de diálogo cultural entre Guanajuato y el mundo»", parrafo)
            //    { Alignment = Element.ALIGN_JUSTIFIED });
            //    pdf.Add(new Chunk("\n"));
            //}
            //else
            //{
            //    pdf.Add(new Paragraph("Centro de Conciliación Laboral sede " +
            //                       (Sol != null && Sol.SedeCompetencia != null && Sol.SedeCompetencia.Nombre != null ?
            //                        Sol.SedeCompetencia.Nombre : "___________________") +
            //                         ", Guanajuato. «2024, 200 años de Grandeza: Guanajuato como Entidad Federativa, Libre y Soberana»", parrafo)
            //    { Alignment = Element.ALIGN_CENTER });  //(Celaya, León, Guanajuato, Irapuato)
            //    pdf.Add(new Chunk("\n"));
            //}
            //writer.Close();
            //pdf.Close();
        }
    }
}
