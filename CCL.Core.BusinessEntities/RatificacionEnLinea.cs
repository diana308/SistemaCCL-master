using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CCL.Core.BusinessEntities
{
    public class RatificacionEnLinea
    {
        public RatificacionEnLinea()
        {

        }
        [Key]
        public Int64 RatificacionEnLineaID { get; set; }
        public Guid? PrecapturaRatificacionID { get; set; }
        public Guid? RatificacionID { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
        public Int16? Activo { get; set; }

        [NotMapped]
        public Ratificacion Ratificacion { get; set; }

    }

}