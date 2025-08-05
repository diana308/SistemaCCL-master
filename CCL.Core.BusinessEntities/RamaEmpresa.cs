using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
    public class RamaEmpresa
    {

        public RamaEmpresa()
        {
        }


        public Int16 RamaEmpresaID { get; set; }

        [Required(ErrorMessage = "Se requiere una Rama.")]
        public String Nombre { get; set; }

        public bool? EsCompetenciaLocal { get; set; }
        public Int16? Activo { get; set; }
        public string UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
    }
}
