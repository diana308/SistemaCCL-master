using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class TipoAsesoria
    {
        public TipoAsesoria()
        {
        }

        public TipoAsesoria(Int16 TipoAsesoriaID, string Nombre)
        {
            this.TipoAsesoriaID = TipoAsesoriaID;
            this.Nombre = Nombre;
        }
        public Int16 TipoAsesoriaID { get; set; }
        public String Nombre { get; set; }
        public Int16 Activo { get; set; }
        public string UsuarioCaptura { get; set; }
        public DateTime FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime FechaModifico { get; set; }
    }
}
