using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CCL.BusinessEntities;
using CCL.BusinessLogic;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CCL.BusinessEntities;
using System.Globalization;

namespace SistemaCCL.PDF
{
    public class PdfAvisoPrivacidad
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

        public static void PageTable(Document pdf, Solicitud Sol, Sede Se, PdfWriter writer)
        {
            string DomicilioSede = "";

            // MemoryStream ms = new MemoryStream();
            pdf.SetPageSize(PageSize.Letter);//Tamaño de página
            pdf.AddAuthor("Centro de Conciliación Laboral");
            pdf.AddTitle("Aviso de Privacidad");

            BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, true);
            iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 16f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
            iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 14f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
            iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 12f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

            BaseFont _italic = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
            iTextSharp.text.Font italic = new iTextSharp.text.Font(_italic, 10f, iTextSharp.text.Font.ITALIC, new BaseColor(0, 0, 0));

            BaseFont _detalle = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
            iTextSharp.text.Font detalle = new iTextSharp.text.Font(_detalle, 12f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

            iTextSharp.text.Font linkFont = new iTextSharp.text.Font(_parrafo, 12f, iTextSharp.text.Font.UNDERLINE, new BaseColor(0, 0, 255));


            Paragraph parag1 = new Paragraph { Alignment = Element.ALIGN_CENTER };
            parag1.Add(new Chunk("\n"));
            parag1.Add(new Chunk("\n"));
            //parag1.Add(new Chunk("\n"));
            parag1.Add(new Chunk("AVISO DE PRIVACIDAD SIMPLIFICADO", subtitulo));
            parag1.Add(new Chunk("\n"));
            parag1.Add(new Chunk("\n"));
            parag1.Add(new Chunk("\n"));
            pdf.Add(parag1);


            Paragraph parag2 = new Paragraph { Alignment = Element.ALIGN_JUSTIFIED };
            parag2.SpacingBefore = 10f; // espacio antes del párrafo, en puntos
            parag2.Add(new Chunk("El Centro de Conciliación Laboral del Estado de Guanajuato hace de su conocimiento que sus datos personales recabados serán tratados de forma estrictamente confidencial.", parrafo));
            pdf.Add(parag2);

            Paragraph parag3 = new Paragraph { Alignment = Element.ALIGN_JUSTIFIED };
            parag3.Add(new Chunk("Los datos personales que se recaben podrán ser transferidos con fundamento en el artículo 19, 97, 98 y 70 de la Ley de Protección de Datos Personales en Posesión de Sujetos Obligados para el Estado de Guanajuato.", parrafo));
            parag3.SpacingBefore = 10f; // espacio antes del párrafo, en puntos
            pdf.Add(parag3);

            Paragraph parag4 = new Paragraph { Alignment = Element.ALIGN_JUSTIFIED };
            parag4.SpacingBefore = 10f; // espacio antes del párrafo, en puntos
            parag4.Add(new Chunk("Usted puede manifestar su negativa para el tratamiento de sus datos personales para aquellas finalidades que no sean necesarias, mediante comparecencia en la Unidad de Transparencia y Archivos del Poder Ejecutivo del Estado de Guanajuato y el lugar en donde el interesado podrá ejercer sus derechos de acceso, rectificación, cancelación y oposición al tratamiento de datos personales (ARCO); se encuentran ubicadas en ", parrafo));
            parag4.Add(new Chunk("Blvd. Euquerio Guerrero No. 1, Piso 5, Esq. Calle Tres Marías, Fracc. Burócratas, C.P. 36250, Guanajuato, Guanajuato, ", detalle));
            parag4.Add(new Chunk("teléfono 4736890201, en un horario de lunes a viernes de 08:30 a 16:00 horas, o bien a través de la dirección electrónica ", parrafo));
            parag4.Add(new Chunk("unidadtransparencia@guanajuato.gob.mx", linkFont));
            pdf.Add(parag4);

            Paragraph parag5 = new Paragraph { Alignment = Element.ALIGN_JUSTIFIED };
            parag5.SpacingBefore = 10f; // espacio antes del párrafo, en puntos
            parag5.Add(new Chunk("La información personal será utilizada con fines de identificación para llevar a cabo el Procedimiento de Conciliación Prejudicial. Para más información sobre el uso de sus datos personales y de los derechos que puede hacer valer, puede consultar o acceder a nuestro aviso de privacidad en nuestra página ", parrafo));
            parag5.Add(new Chunk("https://ccl.guanajuato.gob.mx/", linkFont));            
            pdf.Add(parag5);


            Paragraph parag6 = new Paragraph { Alignment = Element.ALIGN_RIGHT };
            parag6.Add(new Chunk("F/DJ-07.V2", parrafo));
            pdf.Add(parag6);
        }
    }
}
