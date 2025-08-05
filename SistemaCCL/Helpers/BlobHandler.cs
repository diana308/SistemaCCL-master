using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;



namespace SistemaCCL.Helpers
{

    public class BlobHandler
    {
        static string Con = "DefaultEndpointsProtocol=https;AccountName=cclexpedientestorage;AccountKey=rlG4+HHoKe6qkD70lBN7EUufEpEqvLFA8IRV89j37EregbXWmIGyutj40F6vDJimsT+MNzusXIX/leq8XgL/yw==;EndpointSuffix=core.windows.net";

        public static async void UploadFile(string FileName, System.IO.Stream content)
        {
            try
            {
                BlobServiceClient blobsrv = new BlobServiceClient(Con);

                var cte = blobsrv.GetBlobContainerClient("cclexpediente");

                var response = await cte.UploadBlobAsync(FileName, content);
            }
            catch (Exception e)
            {
                
            }
           
            //response.Value. 
        }

        public static byte[] DownloadFile(string FileName)
        {
            //BlobServiceClient blobsrv = new BlobServiceClient(Con);
            try
            {
                System.IO.MemoryStream m = new MemoryStream();
                BlobClient bcte = new BlobClient(Con, "cclexpediente", FileName);

                bcte.DownloadTo(m);
                byte[] file = m.ToArray();

                return file;
            }
            catch (Exception e) 
            {
                return null;
            }
          
            //response.Value. 
        }
    }
}
