using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
    public class Patron
    {

        public Guid RatificacionID { get; set; }

        public Guid PatronID { get; set; }

        public Int16? TipoPersonaID { get; set; }

        public Int16? RamaEmpresaID { get; set; }

        public Int32? GiroEmpresaID { get; set; }

        public String GiroObservaciones { get; set; }   

        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }
        public Int64? RepresentanteID { get; set; }
        public Int64? RepresentanteAcreditaID { get; set; }
        public Int16? TipoRepresentante{ get; set; }
        public Int64? DomicilioID { get; set; }
    }

    public class Patrones
    {
        public Guid RatificacionID { get; set; }

        public Guid PatronID { get; set; }

        public Int16? TipoPersonaID { get; set; }

        public RamaEmpresa RamaEmpresaID { get; set; }

        public GiroEmpresa GiroEmpresaID { get; set; }

        public String GiroObservaciones { get; set; }

        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }
        public Representante Representante { get; set; }
        public RepresentanteAcreditas RepresentanteAcredita { get; set; }
        public Pago Pago { get; set; }
        public Int16? TipoRepresentante { get; set; }
        public TipoSujeto TipoSujeto { get; set; }
        public string Clave { get; set; }
        public string Nombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }
        public string RazonSocial { get; set; }
        public TipoIdentificacion TipoIdentificacion { get; set; }
        public string NumeroIdentificacion { get; set; }
        public Domicilio Domicilio { get; set; }
    }
}
