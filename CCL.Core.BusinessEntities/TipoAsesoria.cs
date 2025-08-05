using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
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
        public Int16? TipoAsesoriaID { get; set; }
        public String Nombre { get; set; }
        public Int16? Activo { get; set; }
        public string UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
    }
}
