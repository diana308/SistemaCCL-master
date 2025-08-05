using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class PrecapturaRepresentante
    {
        [Key]
        public Int64 PrecapturaRepresentanteID { get; set; }
        public string Nombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }
        public Int16? PersonalidadID { get; set; }
        public Int16? SedeID { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
        public Int16? Activo { get; set; }
        public Int64? TipoIdentificacionID { get; set; }
        public String NumeroIdentificacion { get; set; }
        public String Observacion { get; set; } 
    }

    public class PrecapturaRepresentantes
    {
        [Key]
        public Int64 PrecapturaRepresentanteID { get; set; }
        public string Nombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }

        public string NombreCompleto { get; set; }
        [NotMapped]
        public PrecapturaEmpresa PrecapturaEmpresa { get; set; }

        //Catalogo de Personalidad Jurídica
        [NotMapped]
        public Personalidad Personalidad { get; set; }
        [NotMapped]
        public Sede Sede { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }
        [NotMapped]
        public TipoIdentificacion TipoIdentificacion { get; set; }

        public String NumeroIdentificacion { get; set; }

        public PrecapturaRepresentanteAcreditas PrecapturaRepresentanteAcredita { get; set; }
        public String Observacion { get; set; }

    }
}
