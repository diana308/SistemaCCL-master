using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CCL.Core.BusinessEntities
{
    public class Representante
    {
        public Int64 RepresentanteID { get; set; }
        public string Nombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }

        public string NombreCompleto { get; set; }
        [NotMapped]
        public Empresa Empresa { get; set; }

        //Catalogo de Personalidad Jurídica
        [NotMapped]
        public Personalidad Personalidad { get; set; }
        [NotMapped]
        public Sede Sede { get; set; }

        public Int16 SedeID { get; set; }

        public Int16 PersonalidadID { get; set; }


        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }

        public Int16 Activo { get; set; }
        public TipoIdentificacion TipoIdentificacion { get; set; }
        public string NumeroIdentificacion { get; set; }
        public string Observacion { get; set; }


    }
}
