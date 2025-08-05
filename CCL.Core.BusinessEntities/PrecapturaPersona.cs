using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CCL.Core.BusinessEntities
{
    public class PrecapturaPersona
    {
        public PrecapturaPersona()
        {
        }
        [Key]
        public Guid PrecapturaPersonaID { get; set; }
        [MaxLength(100)] 
        public string Nombre { get; set; }
        [MaxLength(100)]
        public string PrimerApellido { get; set; }
        [MaxLength(100)]
        public string SegundoApellido { get; set; }
        [MaxLength(20)]
        public string CURP { get; set; }
        [DataType(DataType.Date)]
        [Range(typeof(DateTime), "1753-01-01", "9999-12-31", ErrorMessage = "La fecha debe estar entre 1753-01-01 y 9999-12-31.")]
        public DateTime? FechaNacimiento { get; set; }
        [MaxLength(250)]
        public string Correo { get; set; }
        [MaxLength(10)]
        public string TelefonoCel { get; set; }
        public Int64? UsuarioID { get; set; }
        [MaxLength(30)]
        public string RFC { get; set; }
        [MaxLength(50)]
        public string NumeroIdentificacion { get; set; }
        public Int32? TipoIdentificacionID { get; set; }
        public Int16? GeneroID { get; set; }
        public Int32? NacionalidadID { get; set; }
        [MaxLength(100)]
        public string Nacionalidad { get; set; }
        public Int16? EscolaridadID { get; set; }
        public Int16? EstadoCivilID { get; set; }
        public Int16? OcupacionID { get; set; }
        [MaxLength(250)]
        public string NombreOcupacion { get; set; }  
        public Int16? GrupoVulnerableID { get; set; }
        public bool? EsRepProcurador { get; set; }
        public String UsuarioCaptura { get; set; }
        [DataType(DataType.Date)]
        [Range(typeof(DateTime), "1753-01-01", "9999-12-31", ErrorMessage = "La fecha debe estar entre 1753-01-01 y 9999-12-31.")]
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        [DataType(DataType.Date)]
        [Range(typeof(DateTime), "1753-01-01", "9999-12-31", ErrorMessage = "La fecha debe estar entre 1753-01-01 y 9999-12-31.")]
        public DateTime? FechaModifico { get; set; }
        public Int16? Activo { get; set; }
    }

    public class PrecapturaPersonas
    {

        public PrecapturaPersonas()
        {
        }
        [Key]
        public Guid PrecapturaPersonaID { get; set; }

        [Required(ErrorMessage = "Se requiere un nombre.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener más de 2 caracteres. ")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Se requiere un primer apellido.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El primer apellido debe tener más de 2 caracteres. ")]
        public string PrimerApellido { get; set; }

        public string SegundoApellido { get; set; }
        [NotMapped]
        public string NombreCompleto { get; set; }
        [NotMapped]
        [Required(ErrorMessage = "Se requiere un Domicilio valido.")]
        public PrecapturaDomicilios PrecapturaDomicilio { get; set; }


        [StringLength(18, MinimumLength = 18, ErrorMessage = "La CURP debe tener 18 caracteres en mayúscula. ")]
        [DataType(DataType.Text)]
        [RegularExpression(@"^([A-Z|a-z][AEIOUX|aeioux][A-Z|a-z]{2}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[HM|hm](?:AS|B[CS]|C[CLMSH]|D[FG]|G[TR]|HG|JC|M[CNS]|N[ETL]|OC|PL|Q[TR]|S[PLR]|T[CSL]|VZ|YN|ZS|as|b[cs]|c[clmsh]|d[fg]|g[tr]|hg|jc|m[cns]|n[etl]|oc|pl|q[tr]|s[plr]|t[csl]|vz|yn|zs)[B-DF-HJ-NP-TV-Z|b-df-hj-np-tv-z]{3}[A-Z|a-z\d])(\d)$", ErrorMessage = "La CURP debe tener un formato valido")]
        public string CURP { get; set; }
        //[NotMapped]
        //public PrecapturaRepresentante PrecapturaRepresentante { get; set; }  //16 feb 2022
        public DateTime? FechaNacimiento { get; set; }

        [EmailAddress(ErrorMessage = "El formato del correo no es valido.")]
        [Required(ErrorMessage = "Se requiere un correo.")]
        public string Correo { get; set; }

        [Phone(ErrorMessage = "El formato del número de teléfono no es valido.")]
        [Required(ErrorMessage = "Se requiere un número de teléfono.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "El teléfono debe tener 10 digitos. ")]
        [DataType(DataType.PhoneNumber)]
        public string TelefonoCel { get; set; }
        public Int64? UsuarioID { get; set; }

        public string RFC { get; set; }

        [Required(ErrorMessage = "Se requiere un número de identificación.")]
        [StringLength(15, MinimumLength = 5, ErrorMessage = "Debe tener al menos 5 caracteres. ")]
        public string NumeroIdentificacion { get; set; }
        [NotMapped]
        [Required(ErrorMessage = "Se requiere un tipo de identificación.")]
        public TipoIdentificacion TipoIdentificacion { get; set; }
        [NotMapped] 
        public TipoIdentificacionEnLinea TipoIdentificacionEnLinea { get; set; }

        public Int32? TipoIdentificacionID { get; set; }

        public Int16? GeneroID { get; set; }

        //[Required(ErrorMessage = "Se requiere seleccione la Nacionalidad.")]
        [NotMapped]
        [Required(ErrorMessage = "Se requiere una nacionalidad.")]
        public Nacionalidad Nacionalidad { get; set; }

        public Int32? NacionalidadID { get; set; }
        public string NombreNacionalidad { get; set; }
        [NotMapped]
        [Required(ErrorMessage = "Se requiere seleccione la escolaridad.")]
        public Escolaridad Escolaridad { get; set; }
        public Int16? EscolaridadID { get; set; }
        [NotMapped]
        [Required(ErrorMessage = "Se requiere seleccione la estado civil.")]
        public EstadoCivil EstadoCivil { get; set; }
        public Int16? EstadoCivilID { get; set; }
        [NotMapped]
        public Ocupacion Ocupacion { get; set; }

        public string NombreOcupacion { get; set; }
        [NotMapped]

        [Required(ErrorMessage = "Se requiere seleccione el grupo vulnerable.")]
        public GrupoVulnerable GrupoVulnerable { get; set; }
        public Int16? GrupoVulnerableID { get; set; }

        public bool? EsRepProcurador { get; set; }
        public String UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }
        [NotMapped]
        public Genero Genero { get; set; }

        //public bool? GuardaContraparte { get; set; }
        public PrecapturaRepresentantes PrecapturaRepresentante { get; set; }
    }
}