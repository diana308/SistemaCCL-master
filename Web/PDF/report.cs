using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.JSInterop;
using CCL.BusinessEntities;

namespace Web.PDF
{
    public class Report
    {

        private int _pagenumber;
        //public byte[] RatificacionPrecapturaSolictudCita(CCL.Core.BusinessEntities.PrecapturaSolicitudes s, CCL.Core.BusinessEntities.Cita c)
        //{
        //    var memoryStream = new MemoryStream();
        //    Document pdf = new Document();
        //    PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
        //    pdf.SetPageSize(PageSize.Letter); //Tamaño de página
        //    pdf.Open();
        //    RatificacionSolicitudCita.acuse(pdf, s, c);
        //    pdf.Close();
        //    return memoryStream.ToArray();
        //}
        public void OpenToIframe(IJSRuntime js, int pagenumber, string idiFrame, byte[] Archivo)
        {
            _pagenumber = pagenumber;

            js.InvokeVoidAsync("jsOpenToIframe",
                                idiFrame,
                                Convert.ToBase64String(Archivo),  //ReportPDF(sol)
                                "500px",
                                "400px"
                                );
        }

        public byte[] PrecapturaSolicitudPdf(CCL.Core.BusinessEntities.PrecapturaPersonas p, CCL.Core.BusinessEntities.PrecapturaEmpresas e, CCL.Core.BusinessEntities.PrecapturaSolicitudes s, CCL.Core.BusinessEntities.PrecapturaContrapartes[] ArrayC,
                                    CCL.Core.BusinessEntities.RamaEmpresa r, CCL.Core.BusinessEntities.GiroEmpresa g, CCL.Core.BusinessEntities.PrecapturaContrapartes c, CCL.Core.BusinessEntities.Sede sede, string NombreUsuario)
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página
            pdf.Open();
            PrecapturaSolicitudAcuse.acuse(pdf, p, e, s, ArrayC, r, g, c, sede, NombreUsuario);

            pdf.Close();
            return memoryStream.ToArray();
        }
        public byte[] PrecapturaSolicitudProcuraduriaPdf(CCL.Core.BusinessEntities.PrecapturaPersonas p, CCL.Core.BusinessEntities.PrecapturaEmpresas e, CCL.Core.BusinessEntities.PrecapturaSolicitudes s, CCL.Core.BusinessEntities.PrecapturaContrapartes[] ArrayC,
                                 CCL.Core.BusinessEntities.RamaEmpresa r, CCL.Core.BusinessEntities.GiroEmpresa g, CCL.Core.BusinessEntities.PrecapturaContrapartes c, CCL.Core.BusinessEntities.Sede sede, string NombreUsuario)
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página
            pdf.Open();
            PrecapturaSolicitudProcuraduriaAcuse.acuse(pdf, p, e, s, ArrayC, r, g, c, sede, NombreUsuario);
            pdf.Close();
            return memoryStream.ToArray();
        }

        public byte[] PrecapturaRatificacionPdf(CCL.Core.BusinessEntities.PrecapturaPersonas pp, CCL.Core.BusinessEntities.PrecapturaEmpresas ep, CCL.Core.BusinessEntities.PrecapturaDomicilios dp, CCL.Core.BusinessEntities.PrecapturaPersonas pt, CCL.Core.BusinessEntities.PrecapturaDomicilios dt, CCL.Core.BusinessEntities.PrecapturaRatificaciones r)
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página
            pdf.Open();
            PrecapturaRatificacionAcuse.acuse(pdf, pp, ep, dp, pt, dt, r);

            pdf.Close();
            return memoryStream.ToArray();
        }
    }
}