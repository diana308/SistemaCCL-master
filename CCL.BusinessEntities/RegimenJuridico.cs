using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CCL.BusinessEntities
{
    public class RegimenJuridico
    {

        public RegimenJuridico()
        {
        }

        public Int64 RegimenJuridicoID { get; set; }

        public string Nombre { get; set; }

        public Int64 Activo { get; set; }

        public String UsuarioCaptura { get; set; }

        public DateTime FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }
    }
}