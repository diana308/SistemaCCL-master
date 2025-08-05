using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
    public class Solicitante
    {
        public Solicitante()
        {
        }

        public Guid SolicitudID { get; set; }
        public Guid SolicitanteID { get; set; }

        public Int16 TipoPersonaID { get; set; }

        public Int16 EsEmpleado { get; set; }

        public bool? EsRepProcurador { get; set; }


        [NotMapped]
        public bool? EsPorRepresentante { get; set; }

        [NotMapped]
        public Personas Persona { get; set; }

        [NotMapped]
        public Empresa Empresa { get; set; }

        public Int64 DomicilioID { get; set; }

        [NotMapped]
        public Domicilio Domicilio { get; set; }

        public string Calle { get; set; }

        public string Colonia { get; set; }

        public bool? EsNuevaColonia { get; set; }
        public string CP { get; set; }

        [NotMapped]
        public Entidad Entidad { get; set; }

        //public string NombreEntidad { get; set; }

        public string MunicipioID { get; set; }

        [NotMapped]
        public Municipio Municipio { get; set; }

        [NotMapped]
        public Localidad Localidad { get; set; }

        [NotMapped]
        public TipoVialidad TipoVialidad { get; set; }

        public string NumeroExterior { get; set; }

        public string NumeroInterior { get; set; }

        public string ReferenciaCalles { get; set; }

        public string Latitud { get; set; }

        public string Longitud { get; set; }
        public Int16 Activo { get; set; }

        public String UsuarioCaptura { get; set; }

        public DateTime FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }



        [NotMapped]
        public Buzon Buzon { get; set; }

    }
}