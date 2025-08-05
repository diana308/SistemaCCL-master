using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Ratificacion
    {
        public Guid RatificacionID { get; set; }
        public string FolioRatificacion { get; set; }
        public string NumeroExpediente { get; set; }
        public Guid? EmpleadoID { get; set; }
        public Guid? PatronID { get; set; }
        public DateTime? FechaPago { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public Decimal? Monto { get; set; }
        public Int16? TipoPagoID { get; set; }
        public string Cheque { get; set; }
        public string Cuenta { get; set; }
        public string Banco { get; set; }
        public Int16? SedeCompetenciaID { get; set; }
        public string Objeto { get; set; }
        public Int16? Activo { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
        public Int16? TipoPersonaPatron { get; set; }
        public Int16? TipoPersonaEmpleado { get; set; }
        public String Especifique { get; set; }
        public Boolean? Procuraduria { get; set; }
        public Int16? RamaEmpresaID { get; set; }
        public Int32? GiroEmpresaID { get; set; }
        public String GiroObservaciones { get; set; }
        public Int16? ConciliadorID { get; set; }
        public Int64? RepresentanteEmpleadoID { get; set; }
        public Int64? EmpleadoDomicilioID { get; set; }
        public Int64? PatronDomicilioID { get; set; }
        public Boolean? Pagado { get; set; }

    }
    public class Ratificaciones
    {
        public Ratificaciones()
        {
            lstPD = new List<PagoDiferido>();
            lstT = new List<Testigo>();
            LstPatron = new Patron[] { };
        }
        public Guid RatificacionID { get; set; }
        public string FolioRatificacion { get; set; }
        public string NumeroExpediente { get; set; }
        public Guid? EmpleadoID { get; set; }
        public Guid? PatronID { get; set; }
        public DateTime? FechaPago { get; set; }
        [Range(1, 999999999999, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public Decimal? Monto { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public Int16? TipoPagoID { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string Cheque { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string Cuenta { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string Banco { get; set; }
        public Int16? SedeCompetenciaID { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string Objeto { get; set; }
        public Int16? Activo { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
        [NotMapped]
        public TipoPago TipoPago { get; set; }
        [NotMapped]
        public Persona Persona { get; set; }
        [NotMapped]
        public Empresa Empresa { get; set; }
        public Int16? TipoPersonaEmpleado { get; set; }
        public Int16? TipoPersonaPatron { get; set; }
        [NotMapped]
        public List<PagoDiferido> lstPD { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        [Range(1, 999999999999, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public Int16? iNumero { get; set; }
        [NotMapped]
        public Persona PersonaEmpleado { get; set; }
        [NotMapped]
        public Persona PersonaPatron { get; set; }
        [NotMapped]
        public Empresa EmpresaEmpleado { get; set; }
        [NotMapped]
        public Empresa EmpresaPatron { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public String Especifique { get; set; }
        public String UsuarioCapturo { get; set; }
        [NotMapped]
        public List<Testigo> lstT { get; set; }
        public Boolean? Procuraduria { get; set; }
        public RamaEmpresa RamaEmpresa { get; set; }
        public GiroEmpresa GiroEmpresa { get; set; }
        public string GiroObservaciones { get; set; }
        public Conciliador Conciliador { get; set; }
        public Int64? RepresentanteEmpleadoID { get; set; }
        public Int16? TipoRepresentantePatronID { get; set; }  
        public Patron[] LstPatron { get; set; }
        public Sede Sede { get; set; }
        public Boolean? Pagado { get; set; }
        public Int16? RamaEmpresaID { get; set; }
        public Int32? GiroEmpresaID { get; set; }
        public Int16? ConciliadorID { get; set; }
        public Int64? EmpleadoDomicilioID { get; set; }
        public Int64? PatronDomicilioID { get; set; }
    }
}
