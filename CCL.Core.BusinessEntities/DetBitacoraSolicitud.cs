using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
    public class DetBitacoraSolicitud
    {
        public Int64 DetBitacoraSolicitudID { get; set; }
        public Int64 BitacoraEncabezadoID { get; set; }
        [MaxLength(20)] 
        public string SolicitanteClave { get; set; }
        [MaxLength(20)]
        public string SolicitanteNombre { get; set; }
        [MaxLength(100)]
        public string SolicitantePApe { get; set; }
        [MaxLength(100)]
        public string SolicitanteSApe { get; set; }
        [MaxLength(20)] 
        public string ContraparteClave { get; set; }
        [MaxLength(100)]
        public string ContraparteNombre { get; set; }
        [MaxLength(100)] 
        public string ContrapartePApe { get; set; }
        [MaxLength(100)]
        public string ContraparteSApe { get; set; }
        [MaxLength(25)]
        public string NumeroExpediente { get; set; }

        public bool? Editar { get; set; }

        public DateTime? FechaCaptura { get; set; }
        public Int16? Activo { get; set; }

    }
}
