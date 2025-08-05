using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
    public class BitacoraEncabezado
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 BitacoraEncabezadoID { get; set; }

        public Int16? SedeID { get; set; }

        public DateTime? Fecha { get; set; }

        public string Usuario { get; set; }

        public Int16? TipoAccesoID { get; set; }

        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }
    }
}
