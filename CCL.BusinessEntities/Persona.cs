
using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.BusinessEntities
{
    public class Persona
    {

        public Persona()
        {
        }

        public Guid PersonaID { get; set; }

        [Required(ErrorMessage = "Se requiere un nombre.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener más de 2 caracteres. ")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Se requiere un primer apellido.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El primer apellido debe tener más de 2 caracteres. ")]
        
        public string PrimerApellido { get; set; }

        
        public string SegundoApellido { get; set; }

        [NotMapped]
        public string NombreCompleto { get { return Nombre + " " + PrimerApellido + " " + (string.IsNullOrEmpty(SegundoApellido) ? "" : SegundoApellido); }  }

        [Required(ErrorMessage = "Se requiere un Domicilio valido.")]
        
        [NotMapped]
        public Domicilio Domicilio { get; set; }

        public Representante Representante { get; set; }  //16 feb 2022

        [StringLength(18, MinimumLength = 18, ErrorMessage = "La CURP debe tener 18 caracteres en mayúscula. ")]
        [DataType(DataType.Text)]
        [RegularExpression(@"^([A-Z|a-z][AEIOUX|aeioux][A-Z|a-z]{2}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[HMX|hmx](?:AS|B[CS]|C[CLMSH]|D[FG]|G[TR]|HG|JC|M[CNS]|N[ETL]|OC|PL|Q[TR]|S[PLR]|T[CSL]|VZ|YN|ZS|as|b[cs]|c[clmsh]|d[fg]|g[tr]|hg|jc|m[cns]|n[etl]|oc|pl|q[tr]|s[plr]|t[csl]|vz|yn|zs)[B-DF-HJ-NP-TV-Z|b-df-hj-np-tv-z]{3}[A-Z|a-z\d])(\d)$", ErrorMessage = "La CURP debe tener un formato valido")]
        
        public string CURP { get; set; }
        
        public DateTime FechaNacimiento { get; set; }

        [EmailAddress(ErrorMessage = "El formato del correo no es valido.")]
        [Required(ErrorMessage = "Se requiere un correo.")]

      
        public string Correo { get; set; }

        [Phone(ErrorMessage = "El formato del número de teléfono no es valido.")]
        [Required(ErrorMessage = "Se requiere un número de teléfono.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "El teléfono debe tener 10 digitos. ")]
        [DataType(DataType.PhoneNumber)]

      
        public string TelefonoCel { get; set; }
        
        [NotMapped]
        public Int64 UsuarioID { get; set; }

        [NotMapped]
        public string RFC { get; set; }

        [Required(ErrorMessage = "Se requiere un número de identificación.")]
        [StringLength(15, MinimumLength = 5, ErrorMessage = "Debe tener al menos 5 caracteres. ")]

        [NotMapped]
        public string NumeroIdentificacion { get; set; }
        
        [NotMapped]
        public TipoIdentificacion TipoIdentificacion { get; set; }

        [NotMapped]
        public Int16 GeneroID { get; set; }

        public Genero Genero { get; set; }

    [Required(ErrorMessage = "Se requiere seleccione la Nacionalidad.")]
        [NotMapped]
        public Nacionalidad Nacionalidad { get; set; }

        public string NombreNacionalidad { get; set; }

        [Required(ErrorMessage = "Se requiere seleccione la Escolaridad.")]
        
        [NotMapped]
        public Escolaridad Escolaridad { get; set; }

        [NotMapped]
        public EstadoCivil EstadoCivil { get; set; }
        
        [NotMapped]
        public Ocupacion Ocupacion { get; set; }
        
        [NotMapped]
        public string NombreOcupacion { get; set; }

        [Required(ErrorMessage = "Se requiere seleccione el Grupo Vulnerable.")]
        [NotMapped]
        public GrupoVulnerable GrupoVulnerable { get; set; }

        public bool EsRepProcurador { get; set; }
        public String UsuarioCaptura { get; set; }

        public DateTime FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }

        public Int16 Activo { get; set; }

        [NotMapped]
        public Buzon Buzon {get; set;}

        [NotMapped]
        public bool  GuardaContraparte { get; set; }
        public Representante[] LstRepresentante { get; set; }

    }
}