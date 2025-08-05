using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class Convenio
    {
        public Int64 ConvenioID { get; set; }
        public TipoConvenio TipoConvenio { get; set; }
        public Decimal SalarioDiario  { get; set; }
        public Decimal CantidadAPagar { get; set; }
        public double Antiguedad  { get; set; }

        public Int16 AntiguedadMeses { get; set; }
        public Int16 AntiguedadDias { get; set; }
        public DateTime FechaConvenio   { get; set; }
        public Guid AudienciaID   { get; set; }
        public Guid SolicitudID { get; set; }
        public ConvenioCheque ConvenioCheque { get; set; }
        public ConvenioDiferido ConvenioDiferido { get; set; }

        public ConvenioEspecie ConvenioEspecie { get; set; }

        public TipoIdentificacion TipoIdentificacion { get; set; }

        public string NumeroIdentificacion { get; set; }
        public List<ContraparteConvenio> LstContraparteConvenio { get; set; }
        public Int16 Activo { get; set; }
        public string UsuarioCaptura { get; set; }
        public DateTime FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime FechaModifico { get; set; }
}
}
