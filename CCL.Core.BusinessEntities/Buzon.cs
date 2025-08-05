using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
    public class Buzon
    {

        public Buzon()
        {
        }

        public Guid BuzonID { get; set; }
        public Guid? PropietarioID { get; set; }
        public Int64? TipoPersonaID { get; set; }

        public string Usuario { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(16, MinimumLength = 8, ErrorMessage = "Debe tener entre 8 y 16 carácteres")]
        [DataType(DataType.Text)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)[A-Za-zñÑ\d$@$!%*?&-_]{8,16}$", ErrorMessage = "Debe tener por menos una mayúscula, una mínuscula, un número y sin espacios")]
        public string Contrasena { get; set; }

        public string Psw { get; set; }
        public Int64? UsuarioID { get; set; }

        public string Observaciones { get; set; }

        public DateTime? FechaCreacion { get; set; }
        public Int16 Activo { get; set; }
        public bool? ActivoBool { get; set; }

        public String UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }
        [NotMapped]
        public Persona Persona { get; set; }
        [NotMapped]
        public Empresa Empresa { get; set; }
        [NotMapped]
        public RegimenJuridico RegimenJuridico { get; set; }

        public String Token { get; set; }

        public DateTime? FechaVigencia { get; set; }

        [Required(ErrorMessage = "Se requiere una contraseña de confirmación.")]
        [Compare("Contrasena", ErrorMessage = "Las contraseñas no coinciden")]
        public string ConfirmPsw { get; set; }
        public Int64? DigitalizacionID { get; set; }
        [NotMapped]
        public TipoSujeto TipoSujeto { get; set; }
        public string Propietario { get; set; }
        public bool? CambioContrasena { get; set; }
    }
}
