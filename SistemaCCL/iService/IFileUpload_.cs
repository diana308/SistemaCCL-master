using BlazorInputFile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaCCL.iService
{
    public interface IFileUpload_
    {
        Task Upload(IFileListEntry file);
    }
}
