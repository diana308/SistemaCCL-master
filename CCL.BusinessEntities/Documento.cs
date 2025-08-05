using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class Documento
    {
        public Documento()
        {
        }

        public int TipoDocumentoID { get; set; }

        public string RutaDocumento { get; set; }

        public string NombreDocumento { get; set; }

        public byte[] Doc { get; set; }
        public Int16 Valido { get; set; }

        public string Observaciones { get; set; }

    }
}
