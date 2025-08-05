using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CrystalDecisions.CrystalReports.Engine;

namespace F.IO.Printing
{
    /// <summary>
    /// Clase utilitaria para la impresión programatic de reportes de Crystal reports
    /// </summary>
    public sealed class ReportDocumentPrinting
    {
        public static void PrintReportDocument(byte[] reportData,string tempReportFilePath, string printerName, string tray) { 
            if (reportData !=null){
                int count = reportData.GetUpperBound (0);
                System.IO.FileStream fs = new FileStream(tempReportFilePath, FileMode.OpenOrCreate, FileAccess.Write);
                fs.Write(reportData, 0, count);
                fs.Close();

                if (System.IO.File.Exists(tempReportFilePath))
                {
                    PrintReportDocument(tempReportFilePath, printerName, tray);
                }

            }
        }
        
        /// <summary>
        /// Envia a impresión un objeto tipo CrystalDecisions.CrystalReports.Engine.ReportDocument, el cual es cargado desde el path que se especifica.
        /// </summary>
        /// <param name="pathToReportDocument">Path hacia el archivo que contiene la definición del reporte</param>
        /// <param name="printerName">Nombre de la impresora, o cola de impresión a utilizar</param>
        /// <param name="tray">Numero de la bandeja en donde se quiere imprimir</param>
        public static void PrintReportDocument(string pathToReportDocument, string printerName, string tray) {
            PrintReportDocument(pathToReportDocument, printerName, tray, 1, 0, 0);
        }
        /// <summary>
        /// Envia a impresión un objeto de tipo CrystalDecisions.CrystalReports.Engine.ReportDocument que ya esta instanciado y cargado
        /// </summary>
        /// <param name="printerName">Nombre de la impresora, o cola de impresión a utilizar</param>
        /// <param name="rpt">ReportDocument instanciado</param>
        /// <param name="tray">Numero de la bandeja en donde se quiere imprimir</param>
        public static void PrintReportDocument(ReportDocument rpt, string printerName, string tray) { 
            PrintReportDocument(rpt, printerName, tray,1,0,0);
        }

        /// <summary>
        /// Envia a impresión un objeto tipo CrystalDecisions.CrystalReports.Engine.ReportDocument, el cual es cargado desde el path que se especifica.
        /// </summary>
        /// <param name="pathToReportDocument">Path hacia el archivo que contiene la definición del reporte</param>
        /// <param name="printerName">Nombre de la impresora, o cola de impresión a utilizar</param>
        /// <param name="tray">Numero de la bandeja en donde se quiere imprimir</param>
        /// <param name="copies">Numero copias a imprimir</param>
        /// <param name="startPage">Página de inicio de impresión</param>
        /// <param name="endPage">Página de fin de impresión</param>
        public static void PrintReportDocument(string pathToReportDocument, string printerName, string tray, int copies, int startPage, int endPage)
        {
            ReportDocument rpt=new ReportDocument();
            
            rpt.Load(pathToReportDocument);
            PrintReportDocument(rpt, printerName, tray , copies , startPage,endPage );
        }
        /// <summary>
        /// Envia a impresión un objeto de tipo CrystalDecisions.CrystalReports.Engine.ReportDocument que ya esta instanciado y cargado
        /// </summary>
        /// <param name="printerName">Nombre de la impresora, o cola de impresión a utilizar</param>
        /// <param name="rpt">ReportDocument instanciado</param>
        /// <param name="tray">Numero de la bandeja en donde se quiere imprimir</param>
        /// <param name="copies">Numero copias a imprimir</param>
        /// <param name="startPage">Página de inicio de impresión</param>
        /// <param name="endPage">Página de fin de impresión</param>
        public static void PrintReportDocument(ReportDocument rpt, string printerName , string tray, int copies, int startPage, int endPage)
        {
            rpt.PrintOptions.PrinterName = printerName;
            if (tray != null) {
                if (tray.Trim ().Length>0 ) {
                    int Tray=1;
                    if (int.TryParse(tray,out Tray))
                    {
                        rpt.PrintOptions.PaperSource = (CrystalDecisions.Shared.PaperSource)Tray;
                    }
                } 
            }
            rpt.PrintToPrinter(copies , true, startPage , endPage );  
             
            
        }
    }
}
