using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.JSInterop;
using CCL.BusinessEntities;
using System.Collections.Generic;
using iTextSharp.text.pdf.draw;

namespace SistemaCCL.PDF
{
    public class Report
    {
        class CustomPageEventHandler : PdfPageEventHelper
        {
            public CCL.Core.BusinessEntities.Sede sede { get; set; }
            public CCL.BusinessEntities.Solicitud sol { get; set; }
            public Boolean QR { get; set; }
            public Boolean Encabezado { get; set; }
            public Boolean Pie { get; set; }
            public String NombreDoc { get; set; }
            public String Codigo { get; set; }
            public String Version { get; set; }
            public Boolean Ultima { get; set; }


            public override void OnStartPage(PdfWriter writer, Document document)
            {
                try
                {
                    if (Encabezado)
                    {
                        base.OnStartPage(writer, document);

                        //string QrCodeRuta = @"C:\CCLArchivos\IMG\";
                        //if (!System.IO.Directory.Exists(QrCodeRuta))
                        //{
                        //    System.IO.Directory.CreateDirectory(QrCodeRuta);
                        //}
                        BaseFont _titulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, true);
                        iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 12f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

                        //Logos
                        Image logo1 = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\logo\ccl_oficial.png"}");
                        logo1.ScaleToFit(80f, 80f);
                        //logo1.ScaleToFit(110f, 110f);//veda
                        //Image logo2 = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\veda2024\veda_200.jpg"}");
                        ////logo2.ScaleToFit(140f, 100f);
                        //logo2.ScaleToFit(150f, 110f);//veda
                        //Image logo3 = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\veda2024\norma.png"}");
                        //logo3.ScaleToFit(70f, 70f);
                        //if (sol != null && sol.SolicitudID != Guid.Empty && QR)
                        //{
                        //    string Qr = @"C:\CCLArchivos\IMG\";
                        //    byte[] bQrCode = null;
                        //    Qr = CCL.BusinessLogic.UtileriasBL.GenerarQRSolicitudID(sol.NumeroExpediente, sol.SolicitudID.ToString(), sol.SedeCompetencia.Nombre, Qr, out bQrCode, 100, 100);

                        //    //logo3 = Image.GetInstance(Qr);
                        //    //logo3.ScaleToFit(70f, 70f);
                        //}

                        // Crear una tabla para el encabezado
                        PdfPTable header = new PdfPTable(4); // Cambiado a 3 para permitir tres celdas en la misma fila
                        header.WidthPercentage = 100;
                        header.DefaultCell.Border = Rectangle.NO_BORDER; // Configurar el borde de la tabla a 0

                        // Variable 1: CCL
                        PdfPCell cell1 = new PdfPCell(logo1) { Border = Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER };
                        cell1.FixedHeight = 2.5f * 28.35f; // Establecer altura de 3 cm (1 cm = 28.35 puntos)
                        cell1.Colspan = 1;
                        header.AddCell(cell1);

                        // Variable 2: Otra Celda
                        //PdfPCell cell2 = new PdfPCell(logo2) { Border = 1, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER };
                        //header.AddCell(cell2);
                        PdfPCell cell2 = new PdfPCell(new Phrase(NombreDoc, titulo)) { Border = Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER };
                        cell2.FixedHeight = 2.5f * 28.35f; // Establecer altura de 3 cm (1 cm = 28.35 puntos)
                        cell2.Colspan = 2;
                        header.AddCell(cell2);


                        // Variable 3: Otra Celda
                        PdfPCell cell3 = new PdfPCell(new Phrase("Código \n \n" + Codigo, titulo)) { Border = Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER };
                        cell3.FixedHeight = 2.5f * 28.35f; // Establecer altura de 3 cm (1 cm = 28.35 puntos)
                        cell3.Colspan = 1;
                        header.AddCell(cell3);

                        //Posicionamiento del encabezado de página en la parte superior
                        header.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;
                        header.WriteSelectedRows(0, -1, document.LeftMargin, document.BottomMargin + 700, writer.DirectContent);
                    }
                }
                catch (Exception ex)
                { }

            }

            public override void OnEndPage(PdfWriter writer, Document document)
            {
                try
                {
                    if (Pie)
                    {
                        base.OnEndPage(writer, document);

                        // Contenido del pie de página con variables y múltiples líneas
                        PdfPTable footer = new PdfPTable(2);

                        string QrCodeRuta = @"C:\CCLArchivos\IMG\";
                        if (!System.IO.Directory.Exists(QrCodeRuta))
                        {
                            System.IO.Directory.CreateDirectory(QrCodeRuta);
                        }
                        if (sol != null && sol.SolicitudID != Guid.Empty && QR)
                        {
                            string Qr = @"C:\CCLArchivos\IMG\";
                            byte[] bQrCode = null;
                            Qr = CCL.BusinessLogic.UtileriasBL.GenerarQRSolicitudID(sol.NumeroExpediente, sol.SolicitudID.ToString(), sol.SedeCompetencia.Nombre, Qr, out bQrCode, 100, 100);

                            Image logo3 = Image.GetInstance(Qr);
                            logo3.ScaleToFit(70f, 70f);

                            // Verificar si es la última página
                            if (Ultima)
                            {
                                PdfPCell cell = new PdfPCell(logo3) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT };
                                cell.Colspan = 2;
                                footer.AddCell(cell);
                            }
                        }


                        PdfPCell lineCell = new PdfPCell(new Phrase(new Chunk(new LineSeparator(0.5f, 100f, BaseColor.Black, Element.ALIGN_CENTER, -1))));
                        lineCell.Border = 0;
                        lineCell.Colspan = 2;
                        footer.AddCell(lineCell);
                        //footer1.AddCell(lineCell);
                        //footer2.AddCell(lineCell);
                        // Variable 1: CCL
                        PdfPCell cell1 = new PdfPCell(new Phrase("Documento controlado por la Dirección Administrativa/Jefatura de Desarrollo Organizacional y PBR del CCL Versión " + Version + " Año 2024", new Font(Font.HELVETICA, 8, Font.NORMAL)));
                        cell1.Border = 0;
                        cell1.Colspan = 2;
                        cell1.HorizontalAlignment = Element.ALIGN_LEFT;
                        footer.AddCell(cell1);
                        //footer1.AddCell(cell1);
                        //footer2.AddCell(cell1);

                        // Variable 2: Dirección
                        //PdfPCell cell2 = new PdfPCell();
                        //switch (sede.SedeID)
                        //{

                        //    case 1://León
                        //        cell2 = new PdfPCell(new Phrase(sede.Domicilio.Calle + " " + sede.Domicilio.NumeroExterior + " " + sede.Domicilio.Colonia + " | León, Gto. México | C.P." + sede.Domicilio.CP + "Tel. (477) 689 1877"));
                        //        break;
                        //    case 2://Gto
                        //        cell2 = new PdfPCell(new Phrase(sede.Domicilio.Calle + " " + sede.Domicilio.NumeroExterior + " " + sede.Domicilio.Colonia + " | Guanajuato, Gto. México | C.P." + sede.Domicilio.CP + "Tel. (473) 689 0201"));
                        //        break;

                        //    case 3: //Irapuato
                        //        cell2 = new PdfPCell(new Phrase(sede.Domicilio.Calle + " " + sede.Domicilio.NumeroExterior + " " + sede.Domicilio.Colonia + " | León, Gto. México | C.P." + sede.Domicilio.CP + "Tel. (462) 689 2335"));
                        //        break;

                        //    case 4: //Celaya
                        //        cell2 = new PdfPCell(new Phrase(sede.Domicilio.Calle + " " + sede.Domicilio.NumeroExterior + " " + sede.Domicilio.Colonia + " | Celaya, Gto. México | C.P." + sede.Domicilio.CP + "Tel. (461) 689 1263"));
                        //        break;
                        //    case 5: //Prueba
                        //        cell2 = new PdfPCell(new Phrase(sede.Domicilio.Calle + " " + sede.Domicilio.NumeroExterior + " " + sede.Domicilio.Colonia + " | Prueba, Prueba. México | C.P." + sede.Domicilio.CP + "Tel. (461) 689 1263"));
                        //        break;
                        //}
                        //cell2.Border = 0;
                        //cell2.HorizontalAlignment = Element.ALIGN_LEFT;
                        //footer.AddCell(cell2);

                        //PdfPCell cell2 = new PdfPCell(new Phrase(Version != null && Version != String.Empty && Version != "" ? Version : "", new Font(Font.HELVETICA, 8, Font.BOLD)));
                        //cell2.Border = 0;
                        //cell2.Colspan = 1;
                        //cell2.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //footer.AddCell(cell2);

                        //// Variable 3: Correo
                        //PdfPCell cell3 = new PdfPCell(new Phrase("Email: centrodeconciliacionlaboral@guanajuato.gob.mx", new Font(Font.HELVETICA, 8, Font.NORMAL)));
                        //cell3.Border = 0;
                        //cell3.Colspan = 2;
                        //cell3.HorizontalAlignment = Element.ALIGN_LEFT;
                        //footer.AddCell(cell3);

                        if (Ultima)
                        {
                            // Posicionamiento del pie de página
                            footer.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;
                            footer.WriteSelectedRows(0, -1, document.LeftMargin, 125f, writer.DirectContent);
                        }
                        else
                        {
                            // Posicionamiento del pie de página
                            footer.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;
                            footer.WriteSelectedRows(0, -1, document.LeftMargin, document.BottomMargin, writer.DirectContent);
                        }
                        
                    }
                }
                catch (Exception ex)
                { }
            }
        }


        private int _pagenumber;

        //public void Generate(IJSRuntime js, Solicitud sol, Empresa empresa, Audiencia A,
        //          Notificacion N, int pagenumber, string filename )
        //{
        //    _pagenumber = pagenumber;
        //    js.InvokeVoidAsync("jsSaveAsFile",
        //                        filename,                                
        //                        Convert.ToBase64String(ReportPDF(pagenumber,sol,A,N)),
        //                        (ReportPDF(empresa))
        //                        );
        //    //js.InvokeVoidAsync("jsOpenToIframe",
        //    //                   filename,
        //    //                   Convert.ToBase64String(ReportPDF())
        //    //                   );
        //}
        public void OpenToIframeFormato(IJSRuntime js, int pagenumber, string idiFrame, byte[] Archivo)
        {
            _pagenumber = pagenumber;

            js.InvokeVoidAsync("jsOpenToIframe",
                                idiFrame,
                                Convert.ToBase64String(Archivo),  //ReportPDF(sol)
                                "800px",
                                "600px"
                                );
        }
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

        public void OpenToIframeValidar(IJSRuntime js, int pagenumber, string idiFrame, byte[] Archivo)
        {
            _pagenumber = pagenumber;

            js.InvokeVoidAsync("jsOpenToIframe",
                                idiFrame,
                                Convert.ToBase64String(Archivo),  //ReportPDF(sol)
                                "960PX",
                                "1200px"
                                );
        }

        public void OpenToIframeRuta(IJSRuntime js, int pagenumber, string idiFrame, string ruta)
        {
            _pagenumber = pagenumber;

            js.InvokeVoidAsync("jsOpenToIframeRuta",
                                idiFrame,
                                ruta,  //ReportPDF(sol)
                                "500px",
                                "400px"
                                );
        }


        //public void OpenNewTab(IJSRuntime js, Solicitud sol, int pagenumber, string filename = "report.pdf")
        //{
        //    _pagenumber = pagenumber;

        //    js.InvokeVoidAsync("jsOpenIntoNewTab",
        //                        filename,
        //                        Convert.ToBase64String(ReportPDF(pagenumber,sol))
        //                        );
        //}

        //public byte[] ReportCitatorioPDF(Audiencia A, Notificacion N, Solicitud S, Sede Se, Sala Sa)
        //{
        //    var memoryStream = new MemoryStream();
        //    Document pdf = new Document();
        //    PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
        //    pdf.SetPageSize(PageSize.Letter); //Tamaño de página
        //    pdf.Open();

        //    //pdfCitatorio.PageFonts(pdf, writer, A,N,S);
        //    pdfCitatorioCCL.PageFonts(pdf, writer, A, N, S, Se, Sa);

        //    pdf.Close();
        //    return memoryStream.ToArray();
        //}

        //21-03-2024
        public byte[] BuzonContrapartePDF(Persona p, Empresa e, string SedeNombre, string NumeroExpediente)
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página
            pdf.SetMargins(50f, 50f, 140f, 50f);
            CustomPageEventHandler eventHandler = new CustomPageEventHandler();
            eventHandler.NombreDoc = "Acuse de buzón electrónico";
            eventHandler.Codigo = "FABE-001";
            eventHandler.Version = "1";
            eventHandler.Encabezado = true;
            eventHandler.Pie = true;
            writer.PageEvent = eventHandler;
            pdf.Open();
            if (p != null && p.PersonaID != Guid.Empty)
            {
                PdfAcuseBuzonv2.GeneraBuzonContraparte(pdf, writer, p, null, SedeNombre, NumeroExpediente);
            }
            if (e != null && e.EmpresaID != Guid.Empty)
            {
                PdfAcuseBuzonv2.GeneraBuzonContraparte(pdf, writer, null, e, SedeNombre, NumeroExpediente);
            }
            pdf.Close();
            return memoryStream.ToArray();
        }
        //21-03-2024
        //13-01-2023
        public byte[] RatificacionPDF(Ratificacion r, RamaEmpresa rama, GiroEmpresa giro, CCL.Core.BusinessEntities.Sede Sede, string NombreUsuario)
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página
            pdf.SetMargins(50f, 50f, 140f, 50f);
            CustomPageEventHandler eventHandler = new CustomPageEventHandler();
            eventHandler.NombreDoc = "Ratificación de Convenio";
            eventHandler.Codigo = "FRC-001";
            eventHandler.Version = "1";
            eventHandler.Encabezado = true;
            eventHandler.Pie = true;
            writer.PageEvent = eventHandler;
            pdf.Open();
            if (r != null && r.LstPatron != null && r.LstPatron.Length > 0)
            {
                if (r.LstPatron.Length == 1 && r.LstPatron[0].TipoPersonaID == 1 && !(r.LstPatron[0].Representante != null && r.LstPatron[0].Representante.RepresentanteID > 0))
                {
                    pdfRatificacionFisFisReprePropia.RatificacionAsync(pdf, writer, r, rama, giro, Sede, NombreUsuario);
                }
                if (r.LstPatron.Length == 1 && r.LstPatron[0].TipoPersonaID == 1 && r.LstPatron[0].Representante != null && r.LstPatron[0].Representante.RepresentanteID > 0)
                {
                    pdfRatificacionFisFisRepresentante.RatificacionAsync(pdf, writer, r, rama, giro, Sede, NombreUsuario);
                }
                if (r.LstPatron.Length == 1 && r.LstPatron[0].TipoPersonaID == 2 && r.LstPatron[0].Representante != null && r.LstPatron[0].Representante.RepresentanteID > 0)
                {
                    pdfRatificacionFisMoral.Ratificacion(pdf, writer, r, rama, giro, Sede, NombreUsuario);
                }
                if (r.LstPatron.Length > 1)
                {
                    //pdfRatificacionMuchosPatrones.Ratificacion(pdf, writer, r, rama, giro, Sede, NombreUsuario);
                    //Varios patrones
                }
            }
            pdf.Close();
            return memoryStream.ToArray();
        }
        //13-01-2023
        public byte[] ReportCitatorioPDF(Audiencia A, Notificacion N, Solicitud S, Sede Se, Sala Sa, bool EsPorRepresentante, string NombreRepresentante)
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página

            //01-12-2023 Margen para agregar encabezado y pie de página
            pdf.SetMargins(50f, 50f, 140f, 50f);
            CustomPageEventHandler eventHandler = new CustomPageEventHandler();
            eventHandler.sol = S;
            eventHandler.QR = true;
            eventHandler.NombreDoc = "Citatorio Audiencia de Conciliación";
            eventHandler.Codigo = "FCAC-001";
            eventHandler.Version = "1";
            eventHandler.Encabezado = true;
            eventHandler.Pie = true;
            writer.PageEvent = eventHandler;
            //01-12-2023 Margen para agregar encabezado y pie de página

            pdf.Open();
            //pdfCitatorio.PageFonts(pdf, writer, A,N,S);
            if (EsPorRepresentante)
            {
                pdfCitatorioCCLRepresentante.PageFonts(pdf, writer, A, N, S, Se, Sa, NombreRepresentante, null);
            }
            else
            {
                pdfCitatorioCCLPersonal.PageFonts(pdf, writer, A, N, S, Se, Sa, null);
            }
            eventHandler.Ultima = true;
            pdf.Close();
            return memoryStream.ToArray();
        }

        public byte[] ReportNOConciliacionPDF(Audiencia A, Solicitud S, Sede Se, Sala Sa)
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página

            pdf.SetMargins(50f, 50f, 125f, 50f);
            CustomPageEventHandler eventHandler = new CustomPageEventHandler();
            eventHandler.sol = S;
            eventHandler.NombreDoc = "Constancia de No Conciliación";
            eventHandler.Codigo = "FCNC-001";
            eventHandler.Version = "1";
            eventHandler.Encabezado = true;
            eventHandler.Pie = true;
            writer.PageEvent = eventHandler;
            pdf.Open();
            pdfConstaNOConciliacion.PageConstanciaNo(pdf, S, Se, Sa, writer);
            pdf.Close();
            return memoryStream.ToArray();
        }

        public byte[] ReportConstaciaNOConciliacionPDF(Audiencia A, Solicitud S, Sede Se, Sala Sa, List<Contraparte> lstContra, Int16 NumCitados, DateTime FechaConflicto, string Asistencia,
            DateTime FechaHoraEmi, DateTime FechaHoraAudiencia,
            string Objeto, string Motivacion, Int16 TipoMotivacion, List<EmpleadorRepresentante> lstEmp)
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página

            ////01-12-2023 Margen para agregar encabezado y pie de página
            pdf.SetMargins(50f, 50f, 125f, 50f);
            CustomPageEventHandler eventHandler = new CustomPageEventHandler();
            eventHandler.sol = S;
            eventHandler.NombreDoc = "Constancia de No Conciliación";
            eventHandler.Codigo = "FCNC-002";
            eventHandler.Version = "1";
            eventHandler.Encabezado = true;
            eventHandler.Pie = true;
            writer.PageEvent = eventHandler;
            pdf.Open();
            //pdfCitatorio.PageFonts(pdf, writer, A,N,S);
            pdfConstanciaNOConciliacion.PageConstanciaNoConciliacion(pdf, S, Se, Sa, lstContra, NumCitados, FechaConflicto, Asistencia, FechaHoraEmi, FechaHoraAudiencia, Objeto, Motivacion,
                TipoMotivacion, lstEmp, writer);
            pdf.Close();
            return memoryStream.ToArray();
        }

        public byte[] ReportConciliacionEfectivoPDF(Audiencia A, Solicitud S, Sede Se, Sala Sa, List<Contraparte> lstContra, Int32 TipoIdentificacionSol, string NumeroIdentificacion, double SalarioDiario, double CantidadEfectivo, double TiempoAntiguedad, Int16 AntiguedadMeses, Int16 AntiguedadDias)
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página

            ////01-12-2023 Margen para agregar encabezado y pie de página
            //pdf.SetMargins(50f, 50f, 140f, 50f);
            //CustomPageEventHandler eventHandler = new CustomPageEventHandler();
            //eventHandler.sol = S;
            //eventHandler.Encabezado = true;
            //writer.PageEvent = eventHandler;
            ////01-12-2023 Margen para agregar encabezado y pie de página

            pdf.Open();

            //pdfCitatorio.PageFonts(pdf, writer, A,N,S);
            pdfConstConcEfecFisMoral.PageConstanciaEfectivo1F1M(pdf, S, Se, Sa, lstContra, TipoIdentificacionSol, NumeroIdentificacion, SalarioDiario, CantidadEfectivo, TiempoAntiguedad, AntiguedadMeses, AntiguedadDias,  writer);

            pdf.Close();
            return memoryStream.ToArray();
        }

        /// <summary>
        /// Convenio persona Fisica con Contraparte persona Física
        /// </summary>
        /// <param name="A"></param>
        /// <param name="S"></param>
        /// <param name="Se"></param>
        /// <param name="Sa"></param>
        /// <param name="NumeroIdentificacion"></param>
        /// <param name="SalarioDiario"></param>
        /// <param name="CantidadEfectivo"></param>
        /// <returns></returns>
        public byte[] ReportConciliacionEfectivoFisFisPDF(Audiencia A, Solicitud S, Sede Se, Sala Sa, List<Contraparte> lstContra, Int32 TipoIdentificacionTrab, string NumeroIdentificacion, double SalarioDiario, double CantidadEfectivo, double TiempoAntiguedad, Int16 AntiguedadMeses, Int16 AntiguedadDias)
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página

            ////01-12-2023 Margen para agregar encabezado y pie de página
            //pdf.SetMargins(50f, 50f, 140f, 50f);
            //CustomPageEventHandler eventHandler = new CustomPageEventHandler();
            //eventHandler.sol = S;
            //eventHandler.Encabezado = true;
            //writer.PageEvent = eventHandler;
            ////01-12-2023 Margen para agregar encabezado y pie de página

            pdf.Open();

            //pdfCitatorio.PageFonts(pdf, writer, A,N,S);
            pdfConstConcEfecFisFis.PageConstanciaEfectivo1F1F(pdf, S, Se, Sa, lstContra, TipoIdentificacionTrab, NumeroIdentificacion, SalarioDiario, CantidadEfectivo, TiempoAntiguedad, AntiguedadMeses, AntiguedadDias, writer);

            pdf.Close();
            return memoryStream.ToArray();
        }

        public byte[] ReportConciliacionCHEQUEFisMoral(Audiencia A, Solicitud S, Sede Se, Sala Sa, List<Contraparte> lstContra, Int32 TipoIdentificacionTrab, string NumeroIdentificacion, double SalarioDiario, double CantidadCheque, string NumeroCheque, string CuentaCheque, string BancoCheque, double TiempoAntiguedad, Int16 AntiguedadMeses, Int16 AntiguedadDias)
        {
            try
            {
                var memoryStream = new MemoryStream();
                Document pdf = new Document();
                PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
                pdf.SetPageSize(PageSize.Letter); //Tamaño de página
                ////01-12-2023 Margen para agregar encabezado y pie de página
                //pdf.SetMargins(50f, 50f, 140f, 50f);
                //CustomPageEventHandler eventHandler = new CustomPageEventHandler();
                //eventHandler.sol = S;
                //eventHandler.Encabezado = true;
                //writer.PageEvent = eventHandler;
                ////01-12-2023 Margen para agregar encabezado y pie de página

                pdf.Open();

                //pdfCitatorio.PageFonts(pdf, writer, A,N,S);
                pdfConvenioChequeFisMoral.PageConvenioChequeFisMor(pdf, S, Se, Sa, lstContra, TipoIdentificacionTrab, NumeroIdentificacion, SalarioDiario, CantidadCheque, NumeroCheque, CuentaCheque, BancoCheque, TiempoAntiguedad, AntiguedadMeses, AntiguedadDias, writer);

                pdf.Close();
                return memoryStream.ToArray();
            }
            catch (Exception ex) { return null; }

        }

        public byte[] ReportConciliacionCHEQUEFisFis(Audiencia A, Solicitud S, Sede Se, Sala Sa, List<Contraparte> lstContra, Int32 TipoIdentificacionTrab, string NumeroIdentificacion, double SalarioDiario, double CantidadCheque, string NumeroCheque, string CuentaCheque, string BancoCheque, double TiempoAntiguedad, Int16 AntiguedadMeses, Int16 AntiguedadDias)
        {
            try
            {
                var memoryStream = new MemoryStream();
                Document pdf = new Document();
                PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
                pdf.SetPageSize(PageSize.Letter); //Tamaño de página

                ////01-12-2023 Margen para agregar encabezado y pie de página
                //pdf.SetMargins(50f, 50f, 140f, 50f);
                //CustomPageEventHandler eventHandler = new CustomPageEventHandler();
                //eventHandler.sol = S;
                //eventHandler.Encabezado = true;
                //writer.PageEvent = eventHandler;
                ////01-12-2023 Margen para agregar encabezado y pie de página

                pdf.Open();

                //pdfCitatorio.PageFonts(pdf, writer, A,N,S);
                pdfConvenioChequeFisFis.PageConvenioChequeFisFis(pdf, S, Se, Sa, lstContra, TipoIdentificacionTrab, NumeroIdentificacion, SalarioDiario, CantidadCheque, NumeroCheque, CuentaCheque, BancoCheque, TiempoAntiguedad, AntiguedadMeses, AntiguedadDias, writer);

                pdf.Close();
                return memoryStream.ToArray();

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        //double CantidadAPagar, DateTime FechaPago, double CantidadIncumplimiento
        public byte[] ReportConciliacionDiferidoFisFis(Audiencia A, Solicitud S, Sede Se, Sala Sa, List<Contraparte> lstContra, Int32 TipoIdentificacionTrab, string NumeroIdentificacion, double SalarioDiario, ConvenioDiferido[] lstConvDiferido, double TiempoAntiguedad, Int16 AntiguedadMeses, Int16 AntiguedadDias)
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página

            ////01-12-2023 Margen para agregar encabezado y pie de página
            //pdf.SetMargins(50f, 50f, 140f, 50f);
            //CustomPageEventHandler eventHandler = new CustomPageEventHandler();
            //eventHandler.sol = S;
            //eventHandler.Encabezado = true;
            //writer.PageEvent = eventHandler;
            ////01-12-2023 Margen para agregar encabezado y pie de página

            pdf.Open();

            //pdfCitatorio.PageFonts(pdf, writer, A,N,S);
            pdfConvenioDiferidoFisFis.PageConvenioDiferidoFisFis(pdf, S, Se, Sa, lstContra, TipoIdentificacionTrab, NumeroIdentificacion, SalarioDiario, TiempoAntiguedad, AntiguedadMeses, AntiguedadDias, lstConvDiferido, writer);  //CantidadAPagar

            pdf.Close();
            return memoryStream.ToArray();
        }

        public byte[] ReportConciliacionDiferidoFisMoral(Audiencia A, Solicitud S, Sede Se, Sala Sa, List<Contraparte> lstContra, Int32 TipoIdentificacionTrab, string NumeroIdentificacion, double SalarioDiario, ConvenioDiferido[] lstConvDiferido, double TiempoAntiguedad, Int16 AntiguedadMeses, Int16 AntiguedadDias)
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página
            //                                  //01-12-2023 Margen para agregar encabezado y pie de página
            //pdf.SetMargins(50f, 50f, 140f, 50f);
            //CustomPageEventHandler eventHandler = new CustomPageEventHandler();
            //eventHandler.sol = S;
            //eventHandler.Encabezado = true;
            //writer.PageEvent = eventHandler;
            ////01-12-2023 Margen para agregar encabezado y pie de página

            pdf.Open();

            //pdfCitatorio.PageFonts(pdf, writer, A,N,S);
            pdfConvenioDiferidoFisMoral.PageConvenioDiferidoFisMoral(pdf, S, Se, Sa, lstContra, TipoIdentificacionTrab, NumeroIdentificacion, SalarioDiario, TiempoAntiguedad, AntiguedadMeses, AntiguedadDias, lstConvDiferido, writer);  //CantidadAPagar

            pdf.Close();
            return memoryStream.ToArray();
        }

        public byte[] ReportConciliacionEnEspecieFisFis(Audiencia A, Solicitud S, Sede Se, Sala Sa, List<Contraparte> lstContra, Int32 TipoIdentificacionTrab, string NumeroIdentificacion, double SalarioDiario, ConvenioEspecie[] lstConvEspecie, double TiempoAntiguedad, Int16 AntiguedadMeses, Int16 AntiguedadDias)
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página

            ////01-12-2023 Margen para agregar encabezado y pie de página
            //pdf.SetMargins(50f, 50f, 140f, 50f);
            //CustomPageEventHandler eventHandler = new CustomPageEventHandler();
            //eventHandler.sol = S;
            //eventHandler.Encabezado = true;
            //writer.PageEvent = eventHandler;
            ////01-12-2023 Margen para agregar encabezado y pie de página

            pdf.Open();

            //pdfCitatorio.PageFonts(pdf, writer, A,N,S);
            pdfConvenioEnEspecieFisFis.PageConvenioEnEspecieFisFis(pdf, S, Se, Sa, lstContra, TipoIdentificacionTrab, NumeroIdentificacion, SalarioDiario, TiempoAntiguedad, AntiguedadMeses, AntiguedadDias, lstConvEspecie, writer);  //CantidadAPagar

            pdf.Close();
            return memoryStream.ToArray();
        }


        //por trabajar convenios ------------------------------------
        public byte[] ReportConciliacionEnEspecieFisMoral(Audiencia A, Solicitud S, Sede Se, Sala Sa, List<Contraparte> lstContra, Int32 TipoIdentificacionTrab, string NumeroIdentificacion, double SalarioDiario, ConvenioEspecie[] lstConvEspecie, double TiempoAntiguedad, Int16 AntiguedadMeses, Int16 AntiguedadDias)
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página
            pdf.Open();

            //pdfCitatorio.PageFonts(pdf, writer, A,N,S);
            pdfConvenioEnEspecieFisMoral.PageConvenioEnEspecieFisMoral(pdf, S, Se, Sa, lstContra, TipoIdentificacionTrab, NumeroIdentificacion, SalarioDiario, TiempoAntiguedad, AntiguedadMeses, AntiguedadDias, lstConvEspecie, writer);  //CantidadAPagar

            pdf.Close();
            return memoryStream.ToArray();
        }

        public byte[] ReportConciliacionOtroFisFis(Audiencia A, Solicitud S, Sede Se, Sala Sa, List<Contraparte> lstContra, Int32 TipoIdentificacionTrab, string NumeroIdentificacion, double SalarioDiario, ConvenioOtro[] lstConvOtro, double TiempoAntiguedad, Int16 AntiguedadMeses, Int16 AntiguedadDias)
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página
            pdf.Open();

            //pdfCitatorio.PageFonts(pdf, writer, A,N,S);
            pdfConvenioOtroFisFis.PageConvenioOtroFisFis(pdf, S, Se, Sa, lstContra, TipoIdentificacionTrab, NumeroIdentificacion, SalarioDiario, TiempoAntiguedad, AntiguedadMeses, AntiguedadDias, lstConvOtro, writer);  //CantidadAPagar

            pdf.Close();
            return memoryStream.ToArray();
        }

        public byte[] ReportConciliacionOtroFisMoral(Audiencia A, Solicitud S, Sede Se, Sala Sa, List<Contraparte> lstContra, Int32 TipoIdentificacionTrab, string NumeroIdentificacion, double SalarioDiario, ConvenioOtro[] lstConvOtro, double TiempoAntiguedad, Int16 AntiguedadMeses, Int16 AntiguedadDias)
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página
            pdf.Open();

            //pdfCitatorio.PageFonts(pdf, writer, A,N,S);
            pdfConvenioOtroFisMoral.PageConvenioOtroFisMoral(pdf, S, Se, Sa, lstContra, TipoIdentificacionTrab, NumeroIdentificacion, SalarioDiario, TiempoAntiguedad, AntiguedadMeses, AntiguedadDias, lstConvOtro, writer);  //CantidadAPagar

            pdf.Close();
            return memoryStream.ToArray();
        }
        //por trabajar convenios ------------------------------------

        /// <summary>
        /// Genera los formatos iniciales de una solicitud, ya no genera el formato de incompetencia
        /// se genero un nuevo método que recibe dos parametros para incompetencia
        /// </summary>
        /// <param name="TipoDocumento"></param>
        /// <param name="sol"></param>
        /// <param name="A"></param>
        /// <param name="N"></param>
        /// <param name="Se"></param>
        /// <param name="Sa"></param>
        /// <param name="EntregaSolicitante"></param>
        /// <param name="EntregaRepresentante"></param>
        /// <param name="NombreRepresentante"></param>
        /// <param name="Concilia"></param>
        /// <returns></returns>
        public byte[] ReportPDF(Int16 TipoDocumento, Solicitud sol, Audiencia A, Notificacion N, Sede Se, Sala Sa, bool EntregaSolicitante, bool EntregaRepresentante, string NombreRepresentante,
            CCL.Core.BusinessEntities.Conciliador Concilia)  //bool EntregaPersonal
        {
            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página

            //01-12-2023 Margen para agregar encabezado y pie de página
           pdf.SetMargins(50f, 50f, 125f, 50f);
            CustomPageEventHandler eventHandler = new CustomPageEventHandler();
            eventHandler.sol = sol;
            eventHandler.QR = TipoDocumento > 0 && (TipoDocumento == 3) ? true : false;
            eventHandler.Encabezado = true;
            eventHandler.Pie = true;
            writer.PageEvent = eventHandler;
            if (TipoDocumento != null && TipoDocumento > 0)
            {
                switch (TipoDocumento)
                {
                    case 1: //Carátula
                        eventHandler.NombreDoc = "Constancia de No Conciliación";
                        eventHandler.Codigo = "FCNC-001";
                        eventHandler.Version = "1";

                        break;
                    case 2://Acuse de buzón
                        eventHandler.NombreDoc = "Acuse de buzón electrónico";
                        eventHandler.Codigo = "FABE-001";
                        eventHandler.Version = "1";
                        break;
                    case 3://Citatorio
                        eventHandler.NombreDoc = "Citatorio Audiencia de Conciliación";
                        eventHandler.Codigo = "FCAC-001";
                        eventHandler.Version = "1";
                        break;
                    case 4://Acuse de solicitud
                        eventHandler.NombreDoc = "Acuse de Solicitud de Conciliación";
                        eventHandler.Codigo = "FASC-001";
                        eventHandler.Version = "1";
                        break;
                    case 7://Aviso de privacidad
                        eventHandler.NombreDoc = "Aviso de Privacidad Simplificado ";
                        eventHandler.Codigo = "FAPS-001";
                        eventHandler.Version = "1";
                        break;
                    case 32://Solicitud de conciliación
                        eventHandler.NombreDoc = "Solicitud de Conciliación";
                        eventHandler.Codigo = "FSC-001";
                        eventHandler.Version = "1";
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
            //01-12-2023 Margen para agregar encabezado y pie de página
            pdf.Open();
            switch (TipoDocumento)
            {
                case (Int16)DBNombreDocumento.CARATULA:
                    try
                    {
                        PdfWriter writerc = PdfWriter.GetInstance(pdf, memoryStream);
                        pdf.SetPageSize(PageSize.Letter); //Tamaño de página
                        pdf.SetMargins(40f, 40f, 40f, 40f);
                        pdf.Open();
                        //writer.PageEvent = null;
                        pdfCaratula.PageCaratula(pdf, sol, Se, Sa, sol.Contrapartes, writerc);
                    }
                    catch (Exception ex1)
                    {
                        PdfWriter writerc = PdfWriter.GetInstance(pdf, memoryStream);
                        pdf.SetPageSize(PageSize.Letter); //Tamaño de página
                        pdf.SetMargins(40f, 40f, 40f, 40f);
                        pdf.Open();
                        //writer.PageEvent = null;
                        pdfCaratula_2.PageCaratula(pdf, sol, Se, Sa, sol.Contrapartes, writerc);
                    }
                    break;

                case (Int16)DBNombreDocumento.ACUSE_SOLICITUD:
                    try
                    {
                        PdfAcuseSolicitud.PageTable(pdf, sol, A, Se, writer);
                    }
                    catch (Exception ex1)
                    {
                        PdfAcuseSolicitud_2.PageTable(pdf, sol, A, Se, writer);
                    }
                    break;

                case (Int16)DBNombreDocumento.ACUSE_BUZON:
                    PdfAcuseBuzon.PageBookmark(pdf, sol);
                    break;

                case (Int16)DBNombreDocumento.CITATORIO:
                    if (EntregaRepresentante)  //EntregaPersonal
                    {
                        try
                        {
                            //pdfCitatorioCCLAmbos.PageFonts(pdf, writer, A, N, sol, Se, Sa);
                            pdfCitatorioCCLRepresentante.PageFonts(pdf, writer, A, N, sol, Se, Sa, NombreRepresentante, Concilia);
                        }
                        catch
                        {
                            try
                            {
                                pdfCitatorioCCLRepresentante_2.PageFonts(pdf, writer, A, N, sol, Se, Sa, NombreRepresentante, Concilia);
                            }
                            catch
                            {
                                pdfCitatorioCCLRepresentante_3.PageFonts(pdf, writer, A, N, sol, Se, Sa, NombreRepresentante, Concilia);
                            }
                        }
                    }
                    else
                    {
                        if (EntregaSolicitante)
                        {
                            try
                            {
                                //eventHandler.Version = "F/DJ-03.V3";
                                //pdfCitatorioCCLPersonal_Sol.PageFonts(pdf, writer, A, N, sol, Se, Sa, Concilia);
                                pdfCitatorioCCLEntSolicitante.PageFonts(pdf, writer, A, N, sol, Se, Sa, Concilia, sol.Usuario);
                            }
                            catch
                            { }
                        }
                        else
                        {
                            try
                            {
                                pdfCitatorioCCLPersonal.PageFonts(pdf, writer, A, N, sol, Se, Sa, Concilia);
                            }
                            catch
                            {
                                try
                                {
                                    pdfCitatorioCCLPersonal_2.PageFonts(pdf, writer, A, N, sol, Se, Sa, Concilia);
                                    //pdfCitatorioCCL_2.PageFonts(pdf, writer, A, N, sol, Se, Sa);
                                }
                                catch
                                {
                                    pdfCitatorioCCLPersonal_3.PageFonts(pdf, writer, A, N, sol, Se, Sa, Concilia);
                                }

                            }
                        }

                    }
                    break;
                //case (Int16)DBNombreDocumento.ACUSE_NOCOMPETE:
                //    //pdfAcuseSolicitudNoComp.PageTable(pdf, sol, writer);

                //    if (TipoIncompetencia == (Int16) DBTipoIncompetencia.EN_SOLICITUD) //Por Rama o Giro
                //    {
                //        pdfIncompetenciaSolicitud.GeneraFormato(pdf, writer, A, N, sol, Se, Concilia);
                //    }
                //    else
                //    {
                //        pdfIncompetenciaAudiencia.GeneraFormato(pdf, writer, A, N, sol, Se, Concilia, ArgumentosIncompetencia);
                //    }

                //    break;
                case (Int16)DBNombreDocumento.AVISO_PRIVACIDAD:
                    try
                    {
                        PdfAvisoPrivacidad.PageTable(pdf, sol, Se, writer);
                    }
                    catch (Exception ex)
                    {
                        PdfAvisoPrivacidad_2.PageTable(pdf, sol, Se, writer);
                    }

                    break;
                case (Int16)DBNombreDocumento.SOLICITUDCONCILIACION:
                    try
                    {
                        //eventHandler.Encabezado = false;
                        //sol.Contrapartes[0].Empresa
                        pdfSolicitudConciliacionAcuse.acuse(pdf, sol.Solicitantes[0].Persona, sol.Solicitantes[0].Empresa, sol, sol.Contrapartes,
                            sol.Contrapartes[0].RamaEmpresa, sol.Contrapartes[0].GiroEmpresa, Se);
                    }
                    catch (Exception ex)
                    {
                        //eventHandler.Encabezado = false;
                        PdfAvisoPrivacidad_2.PageTable(pdf, sol, Se, writer);
                    }

                    break;

                default:
                    break;
            }
            eventHandler.Ultima = TipoDocumento > 0 && (TipoDocumento == 3) ? true : false;
            pdf.Close();
            return memoryStream.ToArray();
        }

        public byte[] ReportPDF(Int16 TipoDocumento, Solicitud sol, Audiencia A, Notificacion N, Sede Se, Sala Sa, bool EntregaSolicitante, bool EntregaRepresentante, string NombreRepresentante,
         CCL.Core.BusinessEntities.Conciliador Concilia, Int16 TipoIncompetencia, string ArgumentosIncompetencia, Usuario UsuCaptura)  //bool EntregaPersonal
        {

            var memoryStream = new MemoryStream();
            Document pdf = new Document();
            PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
            pdf.SetPageSize(PageSize.Letter); //Tamaño de página

            //01-12-2023 Margen para agregar encabezado y pie de página
            pdf.SetMargins(50f, 50f, 125f, 50f);
            CustomPageEventHandler eventHandler = new CustomPageEventHandler();
            eventHandler.sol = sol;
            eventHandler.QR = TipoDocumento > 0 && (TipoDocumento == 3 ) ? true : false;
            eventHandler.Encabezado = true;
            eventHandler.Pie = true;
            writer.PageEvent = TipoDocumento > 0 && (TipoDocumento == 5) ? null : eventHandler;
            if (TipoDocumento != null && TipoDocumento > 0)
            {
                switch (TipoDocumento)
                {
                    case 1: //Carátula
                        eventHandler.NombreDoc = "Constancia de No Conciliación";
                        eventHandler.Codigo = "FCNC-001";
                        eventHandler.Version = "1";

                        break;
                    case 2://Acuse de buzón
                        eventHandler.NombreDoc = "Acuse de buzón electrónico";
                        eventHandler.Codigo = "FABE-001";
                        eventHandler.Version = "1";
                        break;
                    case 3://Citatorio
                        eventHandler.NombreDoc = "Citatorio Audiencia de Conciliación";
                        eventHandler.Codigo = "FCAC-001";
                        eventHandler.Version = "1";
                        break;
                    case 4://Acuse de solicitud
                        eventHandler.NombreDoc = "Acuse de Solicitud de Conciliación";
                        eventHandler.Codigo = "FASC-001";
                        eventHandler.Version = "1";
                        break;
                    case 7://Aviso de privacidad
                        eventHandler.NombreDoc = "Aviso de Privacidad Simplificado ";
                        eventHandler.Codigo = "FAPS-001";
                        eventHandler.Version = "1";
                        break;
                    case 32://Solicitud de conciliación
                        eventHandler.NombreDoc = "Solicitud de Conciliación";
                        eventHandler.Codigo = "FSC-001";
                        eventHandler.Version = "1";
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
            //01-12-2023 Margen para agregar encabezado y pie de página 

            pdf.Open();

            switch (TipoDocumento)
            {

                case (Int16)DBNombreDocumento.CARATULA:
                    try
                    {
                        PdfWriter writerc = PdfWriter.GetInstance(pdf, memoryStream);
                        pdf.SetPageSize(PageSize.Letter); //Tamaño de página
                        pdf.SetMargins(40f, 40f, 40f, 40f);
                        pdf.Open();
                        //writer.PageEvent = null;
                        pdfCaratula.PageCaratula(pdf, sol, Se, Sa, sol.Contrapartes, writerc);
                    }
                    catch (Exception ex1)
                    {
                        PdfWriter writerc = PdfWriter.GetInstance(pdf, memoryStream);
                        pdf.SetPageSize(PageSize.Letter); //Tamaño de página
                        pdf.SetMargins(40f, 40f, 40f, 40f);
                        pdf.Open();
                        //writer.PageEvent = null;
                        pdfCaratula_2.PageCaratula(pdf, sol, Se, Sa, sol.Contrapartes, writerc);
                    }
                    break;

                case (Int16)DBNombreDocumento.ACUSE_SOLICITUD:
                    try
                    {
                        PdfAcuseSolicitud.PageTable(pdf, sol, A, Se, writer);
                    }
                    catch (Exception ex1)
                    {
                        PdfAcuseSolicitud_2.PageTable(pdf, sol, A, Se, writer);
                    }
                    break;

                case (Int16)DBNombreDocumento.ACUSE_BUZON:
                    PdfAcuseBuzon.PageBookmark(pdf, sol);
                    break;

                case (Int16)DBNombreDocumento.CITATORIO:
                    if (EntregaRepresentante)  // citatorio interpósita persona
                    {
                        try
                        {
                            //eventHandler.Version = "F/DJ-02.V3";
                            //pdfCitatorioCCLAmbos.PageFonts(pdf, writer, A, N, sol, Se, Sa);
                            //pdfCitatorioCCLRepresentante.PageFonts(pdf, writer, A, N, sol, Se, Sa, NombreRepresentante, Concilia);  //palomita leyenda 2024
                            pdfCitatorioInterposita.PageFonts(pdf, writer, A, N, sol, Se, Sa, NombreRepresentante, Concilia, sol.Usuario);
                        }
                        catch
                        {
                            try
                            {
                                //eventHandler.Version = "F/DJ-03.V3";
                                //pdfCitatorioCCLRepresentante_2.PageFonts(pdf, writer, A, N, sol, Se, Sa, NombreRepresentante, Concilia);
                                pdfCitatorioInterposita_2.PageFonts(pdf, writer, A, N, sol, Se, Sa, NombreRepresentante, Concilia, sol.Usuario);
                            }
                            catch
                            {
                                //eventHandler.Version = "F/DJ-03.V3";
                                //pdfCitatorioCCLRepresentante_3.PageFonts(pdf, writer, A, N, sol, Se, Sa, NombreRepresentante, Concilia);
                                pdfCitatorioInterposita.PageFonts(pdf, writer, A, N, sol, Se, Sa, NombreRepresentante, Concilia, sol.Usuario);
                            }
                        }
                    }
                    else
                    {
                        if (EntregaSolicitante)
                        {
                            try
                            {
                                //pdfCitatorioCCLPersonal_Sol.PageFonts(pdf, writer, A, N, sol, Se, Sa, Concilia);  //pdfCitatorioCCLPersonal_Sol.PageFonts(pdf, writer, A, N, sol, Se, Sa, Concilia);

                                pdfCitatorioCCLEntSolicitante.PageFonts(pdf, writer, A, N, sol, Se, Sa, Concilia, sol.Usuario);
                            }
                            catch
                            { }
                        }
                        else
                        {
                            try
                            {
                                //eventHandler.Version = "F/DJ-03.V3";
                                pdfCitatorioXNotificador.PageFonts(pdf, writer, A, N, sol, Se, Sa, Concilia, UsuCaptura);  //pdfCitatorioCCLPersonal.PageFonts(pdf, writer, A, N, sol, Se, Sa, Concilia); 
                            }
                            catch
                            {
                                try
                                {
                                    //eventHandler.Version = "F/DJ-03.V3";
                                    pdfCitatorioXNotificador_2.PageFonts(pdf, writer, A, N, sol, Se, Sa, Concilia, UsuCaptura);
                                    //pdfCitatorioCCL_2.PageFonts(pdf, writer, A, N, sol, Se, Sa);
                                }
                                catch
                                {
                                    //eventHandler.Version = "F/DJ-03.V3";
                                    pdfCitatorioXNotificador.PageFonts(pdf, writer, A, N, sol, Se, Sa, Concilia, UsuCaptura);
                                }

                            }
                        }

                    }
                    break;
                case (Int16)DBNombreDocumento.ACUSE_NOCOMPETE:
                    //pdfAcuseSolicitudNoComp.PageTable(pdf, sol, writer);
                    //eventHandler.QR = true;
                    
                    if (TipoIncompetencia == (Int16)DBTipoIncompetencia.EN_SOLICITUD) //Por Rama o Giro
                    {
                        pdfIncompetenciaSolicitud.GeneraFormato(pdf, writer, A, N, sol, Se, Concilia);
                    }
                    else
                    {
                        pdfIncompetenciaAudiencia.GeneraFormato(pdf, writer, A, N, sol, Se, Concilia, ArgumentosIncompetencia);
                    }

                    break;
                case (Int16)DBNombreDocumento.AVISO_PRIVACIDAD:
                    try
                    {
                        PdfAvisoPrivacidad.PageTable(pdf, sol, Se, writer);
                    }
                    catch (Exception ex)
                    {
                        PdfAvisoPrivacidad_2.PageTable(pdf, sol, Se, writer);
                    }

                    break;
                case (Int16)DBNombreDocumento.SOLICITUDCONCILIACION:
                    try
                    {
                        //eventHandler.Encabezado = false;
                        //sol.Contrapartes[0].Empresa
                        pdfSolicitudConciliacionAcuse.acuse(pdf, sol.Solicitantes[0].Persona, sol.Solicitantes[0].Empresa, sol, sol.Contrapartes,
                            sol.Contrapartes[0].RamaEmpresa, sol.Contrapartes[0].GiroEmpresa, Se);
                    }
                    catch (Exception ex)
                    {
                        //eventHandler.Encabezado = false;
                        PdfAvisoPrivacidad_2.PageTable(pdf, sol, Se, writer);
                    }

                    break;

                default:
                    break;
            }
            eventHandler.Ultima = TipoDocumento > 0 && (TipoDocumento == 3 ) ? true : false;
            pdf.Close();
            return memoryStream.ToArray();
        }


        //private byte[] ReportPDF(Empresa empresa)
        //{
        //    //try
        //    //{
        //    var memoryStream = new MemoryStream();
        //    Document pdf = new Document();
        //    PdfWriter writer = PdfWriter.GetInstance(pdf, memoryStream);
        //    pdf.SetPageSize(PageSize.Letter);//Tamaño de página
        //    pdf.Open();
        //    if (_pagenumber == 1)
        //        Page1.PageText(pdf);
        //    else if (_pagenumber == 2)
        //        Page2.PageBookmark(pdf, empresa);
        //    else if (_pagenumber == 3)
        //        Page3.PageImage(pdf);
        //    else if (_pagenumber == 4)
        //        Page4.PageTable(pdf, writer);
        //    else if (_pagenumber == 5)
        //        Page5.PageFonts(pdf, writer);
        //    else if (_pagenumber == 6)
        //        Page6.PageList(pdf);
        //    else if (_pagenumber == 7)
        //        page7.PageShapes(pdf, writer);
        //    pdf.Close();


        //    return memoryStream.ToArray();
        //    //using (FileStream file = new FileStream("C://hola.pdf", FileMode.Open, FileAccess.Read))
        //    //{
        //    //    //file.CopyTo(memoryStream);
        //    //    return memoryStream.ToArray();
        //    //}
        //    //}
        //    //catch (Exception ex)
        //    //{
        //    // return new byte[];
        //    // }
        //}



    }
}