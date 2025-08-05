using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
    public class PrecapturaPatron
    {
        [Key]
        public Guid PrecapturaRatificacionID { get; set; }
   
        public Guid? PatronID { get; set; }

        public Int16? TipoPersonaID { get; set; }

        public Int16? RamaEmpresaID { get; set; }

        public Int32? GiroEmpresaID { get; set; }

        public String GiroObservaciones { get; set; }

        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }
        public Int64? PrecapturaRepresentanteID { get; set; }
        public Int64? PrecapturaRepresentanteAcreditaID { get; set; }
        public Int16? TipoRepresentante { get; set; }
        public Int64? DomicilioID { get; set; }
    }

    public class PrecapturaPatrones
    {
        public PrecapturaPatrones()
        {
            LstPD = new List<PrecapturaPagoDiferidos>();
            LstTipoPa = new TipoPago[] { };
            LstRepresentante = new PrecapturaRepresentante[] { };
        }
        public Guid PrecapturaRatificacionID { get; set; }

        public Guid? PatronID { get; set; }

        public Int16? TipoPersonaID { get; set; }


        public Int32? GiroEmpresaID { get; set; }

        public Int16? RamaEmpresaID { get; set; }
        public String GiroObervaciones { get; set; }

        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public string Clave { get; set; }
        public string Nombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }
        public string RazonSocial { get; set; }
        [NotMapped]
        public TipoIdentificacion TipoIdentificacion { get; set; }
        public string NumeroIdentificacion { get; set; }
        [NotMapped]
        public TipoSujeto TipoPersona { get; set; }
        [NotMapped]
        public PrecapturaRepresentantes PrecapturaRepresentante { get; set; }
        [NotMapped]
        public TipoSujeto TipoSujeto { get; set; }
        [NotMapped]
        public List<PrecapturaPagoDiferidos> LstPD { get; set; }
        [NotMapped]
        public TipoPago TipoPago { get; set; }
        [NotMapped]
        public PrecapturaPago PrecapturaPago { get; set; }
        [NotMapped]
        public TipoPago[] LstTipoPa { get; set; }
        public Int16? iNumero { get; set; }
        [NotMapped]
        public PrecapturaRepresentante[] LstRepresentante { get; set; }
        public string TipoPagoMsj { get; set; }
        public string RepresentanteAcreditaMsj { get; set; }
        public bool? existeRepresentante { get; set; }
        public bool? existeRepresentanteAcredita { get; set; }
        public Int16? RepreValidado { get; set; }
        public Int16? RepreAcreditaValidado { get; set; }
        public Int16? TipoRepresentante { get; set; }
        public string TipoRepresentanteMsj { get; set; }
        [NotMapped]
        public PrecapturaRepresentanteAcreditas PrecapturaRepresentanteAcredita { get; set; }
    }
}
