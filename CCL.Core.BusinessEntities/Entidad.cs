using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Entidad
    {

        public Entidad()
        {
        }

        public Entidad(string EntID, string Nombre)
        {
            this.EntidadID = EntID;
            this.Nombre = Nombre;
        }

        public string EntidadID { get; set; }

        public string Nombre { get; set; }

        public string Abreviatura { get; set; }

        [NotMapped]
        public string CapID { get; set; }

        [NotMapped]
        public string Capital { get; set; }

        [NotMapped]
        public string CveCURP { get; set; }

        [NotMapped]
        public int? PobTot { get; set; }

        [NotMapped]
        public int? PobMas { get; set; }

        [NotMapped]
        public int? PobFem { get; set; }

        
        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        [NotMapped]
        public int? VersionRegistro { get; set; }

        [NotMapped]
        public bool? EstatusRegistro { get; set; }
    }
}
