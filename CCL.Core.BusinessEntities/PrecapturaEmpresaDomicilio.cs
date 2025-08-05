using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace CCL.Core.BusinessEntities
{
    public class PrecapturaEmpresaDomicilio
    {
        public PrecapturaEmpresaDomicilio()
        {

        }
        [Key]
        public Guid PrecapturaEmpresaID { get; set; }

        public Int64? PrecapturaDomicilioID { get; set; }

        public String UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }

    }
}
