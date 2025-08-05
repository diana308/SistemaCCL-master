using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public  class NoLabora
    {
        public Int64 NoLaboraID { get; set; }
        public Int16? ConciliadorID { get; set; }

        
        public DateTime? Fecha { get; set; }

        public string Motivo { get; set; }

        public Boolean Agenda { get; set; }

        public Boolean Reagenda { get; set; }

        public string UsuarioCaptura { get; set; }


        public DateTime? FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }


        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }

    }
}
