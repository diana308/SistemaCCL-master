using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
    public class Asesoria
    {

        public Int64? AsesoriaID { get; set; }
        
        public TipoAsesoria TipoAsesoria { get; set; }

        [Required(ErrorMessage = "Debe capturar una Fecha.")]
        public DateTime? Fecha { get; set; }

        public Int16? ExcepcionID { get; set; }

        
        public Excepcion Excepcion { get; set; }

        public Int16? RamaEmpresaID { get; set; }
        public RamaEmpresa RamaEmpresa { get; set; }

        public Int32? GiroEmpresaID { get; set; }
        
        public GiroEmpresa GiroEmpresa { get; set; }

        
        public MotivoAsesoria MotivoAsesoria { get; set; }

        [NotMapped]
        public Sede Sede { get; set; }

        public Int16? GeneroID { get; set; }

        [Required(ErrorMessage = "Debe capturar un Nombre.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Debe capturar un Apellido.")]
        public string PrimerApellido { get; set; }


        public string SegundoApellido { get; set; }

        [Required(ErrorMessage = "Debe capturar una Descripción para la Asesoria.")]
        public string Descripcion { get; set; }

        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }
    }
}
