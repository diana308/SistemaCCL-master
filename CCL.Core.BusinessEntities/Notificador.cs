using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
    public class Notificador
    {
        public Int16 NotificadorID { get; set; }
        public string Nombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }

        [NotMapped]
        public string NombreCompleto { get; set; }

        public Int16? SedeID { get; set; }
        public string UsuarioCaptura { get; set; }
        public DateTime FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime FechaModifico { get; set; }
        public Int16? Activo { get; set; }

        [NotMapped]
        public Sede Sede { get; set; }
               
                
    }
}
