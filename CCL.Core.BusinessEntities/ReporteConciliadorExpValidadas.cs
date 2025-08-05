using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class ReporteConciliadorExpValidadas
    {
        public ReporteConciliadorExpValidadas()
        {
        }
        public Solicitud Solicitud { get; set; }

        public SolicitudValidada SolicitudValidada { get; set; }

        public Digitalizacion DigAcuerdo { get; set; }

        public Digitalizacion DigActaAud { get; set; }

        public List<Digitalizacion> DigBuzones { get; set; }

    }
}
