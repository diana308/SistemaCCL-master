using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Convenio
    {
        public Int64 ConvenioID { get; set; }
        [NotMapped]
        public TipoConvenio TipoConvenio { get; set; }

        public Int16 TipoConvenioID { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public Decimal? SalarioDiario { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public Decimal? CantidadAPagar { get; set; }
        public double? Antiguedad { get; set; }

        public Int16? AntiguedadMeses { get; set; }

        public DateTime? FechaConvenio { get; set; }
        public Guid? AudienciaID { get; set; }
        public Guid? SolicitudID { get; set; }
        [NotMapped]
        public ConvenioCheque ConvenioCheque { get; set; }
        [NotMapped]
        public ConvenioDiferido ConvenioDiferido { get; set; }
        [NotMapped]
        public ConvenioEspecie ConvenioEspecie { get; set; }
        [NotMapped]
        public List<ContraparteConvenio> LstContraparteConvenio { get; set; }
        public Int16? Activo { get; set; }
        public string UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
    }
}
