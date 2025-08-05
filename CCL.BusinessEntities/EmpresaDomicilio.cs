using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class EmpresaDomicilio
    {
        public EmpresaDomicilio()
        {

        }
        public Guid EmpresaID { get; set; }

        public Int64 DomicilioID { get; set; }


        public String UsuarioCaptura { get; set; }

        public DateTime FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }

        public Int16 Activo { get; set; }


    }
}
