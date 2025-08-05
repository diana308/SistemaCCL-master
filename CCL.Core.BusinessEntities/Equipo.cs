using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Equipo
    {
        public Equipo()
        {
        }
        public Int64 EquipoID { get; set; }
        public string Nombre { get; set; }
        public string IP { get; set; }
        public Int16? Activo { get; set; }
         public string UsuarioCaptura { get; set; }       
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }          
        public Int64?  UsuarioID { get; set; }
        public Int16? SedeID { get; set; }
    }
}
