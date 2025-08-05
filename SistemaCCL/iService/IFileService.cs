using SistemaCCL.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaCCL.iService
{
    public interface IFileService
    {
        List<FileClass> GetAllPDFs();
    }
}
