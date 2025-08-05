using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlazorInputFile;
using Microsoft.AspNetCore.Hosting;
using System.IO;

namespace SistemaCCL.Service
{
    public class FileUpload : IFileUpload
    {
        private readonly IWebHostEnvironment _environment;
        public FileUpload(IWebHostEnvironment env)
        {
            _environment = env;
        }
        public async Task UploadAsync(IFileListEntry fileEntry, string ruta, string expediente, string nombre)
        {           
            //Crear carpeta
             string exp = expediente.Replace("/", "_");
             var path = Path.Combine(_environment.ContentRootPath, "C://CCLArchivos/", ruta, exp );
             var path1 = Path.Combine(_environment.ContentRootPath, "C://CCLArchivos/", ruta, exp, nombre);
            if (Directory.Exists(path))
            {
                var ms = new MemoryStream();
                await fileEntry.Data.CopyToAsync(ms);
                using (FileStream file = new FileStream(path1, FileMode.Create, FileAccess.Write))
                {
                    ms.WriteTo(file);
                }
            }
            else
            {
                Directory.CreateDirectory(path);
                var ms = new MemoryStream();
                await fileEntry.Data.CopyToAsync(ms);
                using (FileStream file = new FileStream(path1, FileMode.Create, FileAccess.Write))
                {
                    ms.WriteTo(file);
                }

            }
        }

        public async Task ReadAsync()
        {
            ////Crear carpeta
            ////string exp = expediente.Replace("/", "_");
            //string ruta = "C:/CCLArchivos/LN/SCL/2021/00011_2021_LN_SCL/AcuseBuzon_240621095419.pdf";
            ////var path = Path.Combine(_environment.ContentRootPath, exp);
            ////var path1 = Path.Combine(_environment.ContentRootPath, ruta);


            ////using (StreamReader sr = new StreamReader(ruta))
            ////{
            ////    string line;
            ////    // Read and display lines from the file until the end of
            ////    // the file is reached.
            ////    while ((line = sr.ReadLine()) != null)
            ////    {
            ////        Console.WriteLine(line);
            ////    }
            ////}
            ////var ms = new MemoryStream();
            //////await fileEntry.Data.CopyToAsync(ms);
            ////using (FileStream file = new FileStream(path1, FileMode.Create, FileAccess.Write))
            ////    await fileEntry.Data.CopyToAsync(ms);
            ////{
            ////    ms.Write(file);
            ////}
            //var pdf = new SistemaCCL.PDF.Report();
            ////byte[] AcuseSol = pdf.ReportPDF(2, sol);
            ////string RutaCompleta = Ruta + solicitud.NumeroExpediente.Replace('/', '_') + "\\" + nombre + "_" + solicitud.NumeroExpediente.Replace('/', '_') + ".pdf";

            //if (System.IO.File.Exists(ruta))
            //{
            //    byte[] Doc = System.IO.File.ReadAllBytes(ruta);

            //    pdf.OpenToIframe(js, 1, 1, Doc);

            //}
            //else
            //{
            //    //Show(MatToastType.Info, "El documento " + nombre + " no esta digitalizado");
            //}
        }
    }
}
