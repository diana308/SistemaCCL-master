using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
    public class Ventanilla
    {
        public Int64? VentanillaID { get; set; }
        public string ApiSecret { get; set; }
        public string ApiKey { get; set; }
        public Int16? UsuarioID { get; set; }
        public Int16? SedeID { get; set; }
        public Int16? Ultima { get; set; }  
        public string Correo { get; set; }
        public Int16? Activo { get; set; }
        public string UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
        public String Nombre { get; set; }
    }
}
