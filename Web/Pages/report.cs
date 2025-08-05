using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.JSInterop;

namespace Blazor_PDF.PDF
{
    public class Report
    {

        private int _pagenumber;

        public void Generate(IJSRuntime js, int pagenumber, string filename = "report.pdf")
        {
            _pagenumber = pagenumber;

            js.InvokeVoidAsync("jsSaveAsFile",
                                filename,
                                Convert.ToBase64String(ReportPDF())
                                );
        }

        public void OpenToIframe(IJSRuntime js, int pagenumber, string idiFrame)
        {
            _pagenumber = pagenumber;

            js.InvokeVoidAsync("jsOpenToIframe",
                                idiFrame,
                                Convert.ToBase64String(ReportPDF())
                                );
        }
        public void OpenNewTab(IJSRuntime js, int pagenumber, string filename = "report.pdf")
        {
            _pagenumber = pagenumber;

            js.InvokeVoidAsync("jsOpenIntoNewTab",
                                filename,
                                Convert.ToBase64String(ReportPDF())
                                );
        }

        private byte[] ReportPDF()
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter);//Tamaño de página
            pdf.Open();
            //if (_pagenumber == 1)
            //    "image.pdf";
            //else if (_pagenumber == 2)
            //    Page2.PageBookmark(pdf);
            //else if (_pagenumber == 3)
            //    Page3.PageImage(pdf);
            //else if (_pagenumber == 4)
            //    Page4.PageTable(pdf, writer);
            //else if (_pagenumber == 5)
            //    Page5.PageFonts(pdf, writer);
            //else if (_pagenumber == 6)
            //    Page6.PageList(pdf);
            //else if (_pagenumber == 7)
            //    page7.PageShapes(pdf, writer);
            pdf.Close();
            return memoryStream.ToArray();
        }
    }
}