using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
namespace CCL.Core.BusinessEntities
{
    public class DetBitacoraAudiencia
    {
        public Int64 DetBitacoraAudienciaID { get; set; }
        public Int64 BitacoraEncabezadoID { get; set; }
        public Int16? SalaID { get; set; }

        public DateTime? FechaAudiencia { get; set; }

        public string NumeroExpediente { get; set; }

        public Int16? ConciliadorID { get; set; }

        public Int16? Activo { get; set; }

        public bool? LePertenece { get; set; }

        public DateTime? FechaCaptura { get; set; }
    }
}
