using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.BusinessEntities
{
    public class Patron
    {
        public Patron()
        {
            LstPD = new List<PagoDiferido>();
            LstTipoPa = new TipoPago[] { };
            LstRepresentante = new Representante[] { };
        }
        public Guid RatificacionID { get; set; }

        public Guid PatronID { get; set; }

        public Int16 TipoPersonaID { get; set; }


        public Int32 GiroEmpresaID { get; set; }

        public Int16 RamaEmpresaID { get; set; }
        public String GiroObervaciones { get; set; }

        public Int16 Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }

        public string Clave { get; set; }
        public string Nombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }
        public string RazonSocial { get; set; }
        public TipoIdentificacion TipoIdentificacion { get; set; }
        public string NumeroIdentificacion { get; set; }
        public TipoSujeto TipoPersona { get; set; }
        public Representante Representante { get; set; }
        public TipoSujeto TipoSujeto { get; set; }
        public List<PagoDiferido> LstPD { get; set; }
        public TipoPago TipoPago { get; set; }
        public Pago Pago { get; set; }
        public TipoPago[] LstTipoPa { get; set; }
        public Int16 iNumero { get; set; }
        public Representante[] LstRepresentante { get; set; }
        public string TipoPagoMsj { get; set; }
        public string RepresentanteAcreditaMsj { get; set; }
        public bool existeRepresentante { get; set; }
        public bool existeRepresentanteAcredita { get; set; }
        public Int16 RepreValidado { get; set; }
        public Int16 RepreAcreditaValidado { get; set; }
        public Int16 TipoRepresentante { get; set; }
        public String TipoRepresentanteMsj { get; set; }
        public RepresentanteAcredita RepresentanteAcredita { get; set; }
        public Domicilio Domicilio { get; set; }
        public Persona Persona { get; set; }
        public Empresa Empresa { get; set; }
 

    }
}
