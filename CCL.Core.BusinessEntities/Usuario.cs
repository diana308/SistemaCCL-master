using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Usuario
    {

        public Usuario()
        {
        }

        public Int64 UsuarioID { get; set; }

        [EmailAddress]
        [Required(ErrorMessage = "Se requiere un correo valido.")]
        public string Correo { get; set; }

        public string Usr { get; set; }

        public string Nombre { get; set; }

        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }
        [NotMapped]
        public string NombreCompleto { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Psw { get; set; }

        public Int32 RolID { get; set; }

        [NotMapped]

        [Required(ErrorMessage = "Se requiere un rol.")]
        public Rol Rol { get; set; }

        [Required(ErrorMessage = "Se requiere una sede.")]
        public int SedeID { get; set; }

        public string Token { get; set; }

        public DateTime? FechaVigencia { get; set; }

        public String UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }

        public Boolean? Delegado { get; set; }

        [Required(ErrorMessage = "Se requiere una contraseña de confirmación.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Psw), ErrorMessage = "Favor de verificar que coincida ")]
        [NotMapped]
        public string ConfirmPsw { get; set; }
        [NotMapped]
        public Sede Sede { get; set; }


    }
}
