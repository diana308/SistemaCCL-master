using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CCL.BusinessEntities
{
    public class Ratificacion
    {
        public Ratificacion()
        {
            lstPD = new List<PagoDiferido>();
            lstT = new List<Testigo>();
            LstPatron = new Patron[] { };
        }
        public Guid RatificacionID { get; set; }
        public string FolioRatificacion { get; set; }
        public string NumeroExpediente { get; set; }
        public Guid EmpleadoID { get; set; }
        public Guid PatronID { get; set; }
        public DateTime FechaPago { get; set; }
        [Range(1, 999999999999, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public Double Monto { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public Int16 TipoPagoID { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string Cheque { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string Cuenta { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string Banco { get; set; }
        public Int16 SedeCompetenciaID { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string Objeto { get; set; }
        public Int16 Activo { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime FechaModifico { get; set; }
        public TipoPago TipoPago { get; set; }
        public Persona Persona { get; set; }
        public Empresa Empresa { get; set; }
        public Int16 TipoPersonaEmpleado { get; set; }
        public Int16 TipoPersonaPatron { get; set; }
        public List<PagoDiferido> lstPD { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        [Range(1, 999999999999, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public Persona PersonaEmpleado { get; set; }
        public Persona PersonaPatron { get; set; }
        public Empresa EmpresaEmpleado { get; set; }
        public Empresa EmpresaPatron { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public String Especifique { get; set; }
        public String UsuarioCapturo { get; set; }
        public List<Testigo> lstT { get; set; }
        public Boolean Procuraduria { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public Int16 Hombre { get; set; }
        public Int16 Mujer { get; set; }
        public Int16 Otro { get; set; }
        public Sede Sede { get; set; }
        public string UsrCaptura { get; set; }
        public string UsrModifico { get; set; }
        public RamaEmpresa RamaEmpresa { get; set; }
        public Int16 RamaEmpresaID { get; set; }
        public GiroEmpresa GiroEmpresa { get; set; }
        public Int32 GiroEmpresaID { get; set; }
        public string GiroObservaciones { get; set; }
        public Conciliador Conciliador { get; set; }
        public Int64 RepresentanteEmpleadoID { get; set; }
        public Patron[] LstPatron { get; set; }
        public Int16 iNumero { get; set; }
        public Int64 EmpleadoDomicilioID { get; set; }
        public Int64 PatronDomicilioID { get; set; }
        public Boolean Pagado { get; set; }
        public Boolean EnLinea { get; set; }
        public Int16 ConciliadorID { get; set; }
        public Usuario UCaptura { get; set; }
    }
}