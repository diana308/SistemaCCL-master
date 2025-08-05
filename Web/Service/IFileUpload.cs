using BlazorInputFile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Web.Service
{
    interface IFileUpload
    {
        Task UploadAsync(IFileListEntry file, string ruta, string expediente, string nombre);

    }
}
