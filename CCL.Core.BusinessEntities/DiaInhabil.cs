using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CCL.Core.BusinessEntities
{
    [Keyless]
    public class DiaInhabil
    {
        [NotMapped]
        public Sede Sede { get; set; }

        public Int16? SedeID { get; set; }

        public DateTime? Fecha { get; set; }

        public String Observaciones { get; set; }

        public bool EsParcialXConciliador { get; set; }
        public String UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }
    }
}
