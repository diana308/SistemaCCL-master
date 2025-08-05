using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class GiroEmpresa
    {

        public GiroEmpresa()
        {
        }
        public Int32 GiroEmpresaID { get; set; }
        public Int16? RamaEmpresaID { get; set; }
        public String Nombre { get; set; }
        public Int16? Activo { get; set; }

        //[NotMapped]
        public bool? EsCompetenciaLocal { get; set; }
        public String UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        [NotMapped]
        public String RamaNombre { get; set; }

    }
}
