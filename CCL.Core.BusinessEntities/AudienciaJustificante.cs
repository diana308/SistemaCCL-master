using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class AudienciaJustificante
    {
        public Int64 AudienciaJustificanteID { get; set; }
        public Guid? AudienciaID { get; set; }
        public string Justificante { get; set; }
        public bool? EsSolicitante { get; set; }
    }
}
