using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class MotivoAsesoria
    {

        public MotivoAsesoria()
        {
        }

        public MotivoAsesoria(Int16 MotivoAsesoriaID, string Nombre)
        {
            this.MotivoAsesoriaID = MotivoAsesoriaID;
            this.Nombre = Nombre;
        }
        public Int16 MotivoAsesoriaID { get; set; }
        public String Nombre { get; set; }
        public Int16? Activo { get; set; }
        public string UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
    }
}
