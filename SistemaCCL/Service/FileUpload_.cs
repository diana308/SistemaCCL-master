//using BlazorInputFile;
//using Microsoft.AspNetCore.Hosting;
//using SistemaCCL.iService;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;

//namespace SistemaCCL.Service
//{
//    public class FileUpload : IFileUpload
//    {
//        IHostingEnvironment _hostingEnvironment = null;
//        public FileUpload(IHostingEnvironment hostingEnvironment)
//        {
//            _hostingEnvironment = hostingEnvironment;
//        }
//        public async Task Upload(IFileListEntry file)
//        {
//            var path = Path.Combine(_hostingEnvironment.WebRootPath, "files", file.Name);
//            var memoryStream = new MemoryStream();
//            await file.Data.CopyToAsync(memoryStream);
//            using (FileStream fileStream= new FileStream (path, FileMode.Create, FileAccess.Write))
//            {
//                memoryStream.WriteTo(fileStream);

//            }
//        }
//    }
//}
