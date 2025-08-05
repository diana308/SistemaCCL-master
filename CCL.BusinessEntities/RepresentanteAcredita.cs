using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class RepresentanteAcredita
    {
        public Int64 RepresentanteAcreditaID { get; set; }
        public Int64 RepresentanteID { get; set; }
        public Personalidad Personalidad { get; set; }
        public string Numero { get; set; }
        public DateTime FechaCartaPoder { get; set; }
        public string Notario { get; set; }
        public Int16 NumNotaria { get; set; }
        public Municipio Municipio { get; set; }
        public Entidad Entidad { get; set; }
        public string Otorgante { get; set; }
        public string Puesto { get; set; }
        public string UsuarioCaptura { get; set; }
        public DateTime FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime FechaModifico { get; set; }
        public Int16 Activo { get; set; }
        public DateTime FechaEscritura { get; set; }
        public Guid EmpresaID { get; set; }
        public string Observacion { get; set; }

    }
}
