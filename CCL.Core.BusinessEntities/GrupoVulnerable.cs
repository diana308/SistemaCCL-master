using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class GrupoVulnerable
    {
        public GrupoVulnerable(Int16 ID, string nombre)
        {
            GrupoVulnerableID = ID;
            Nombre = nombre;
        }

        public GrupoVulnerable()
        {

        }
        [Required(ErrorMessage = "Se requiere seleccione el Grupo Vulnerable.")]
        public Int16 GrupoVulnerableID { get; set; }

        [Required(ErrorMessage = "Se requiere el Nombre del Grupo Vulnerable.")]
        public String Nombre { get; set; }
        public String UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }
    }
}
