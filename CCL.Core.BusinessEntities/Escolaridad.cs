using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Escolaridad
    {
        public Escolaridad()
        {
        }

        public Escolaridad(Int16 EscolaridadID, string Nombre)
        {
            this.EscolaridadID = EscolaridadID;
            this.Nombre = Nombre;
        }

        [Required(ErrorMessage = "Se requiere seleccione la Escolaridad.")]
        public Int16 EscolaridadID { get; set; }

        [Required(ErrorMessage = "Se requiere la Escolaridad.")]
        public String Nombre { get; set; }
        public Int16? Activo { get; set; }
        public string UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
    }
}
