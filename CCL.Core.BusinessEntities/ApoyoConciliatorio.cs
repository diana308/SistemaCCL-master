using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
    public class ApoyoConciliatorio
    {

        public Int64 ApoyoConciliatorioID { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string OrganismoSolicitante { get; set; }

        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string Lugar { get; set; }
        [NotMapped]
        public Sede Sede { get; set; }
        public string Conciliador { get; set; }
        public bool? HuboAcuerdo { get; set; }
        public string Acuerdo { get; set; }

        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }
    }
}
