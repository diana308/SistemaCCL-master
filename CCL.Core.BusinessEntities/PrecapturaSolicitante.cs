using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
    public class PrecapturaSolicitante
    {
        public PrecapturaSolicitante()
        {
        }
        public Guid? PrecapturaSolicitudID { get; set; }
        public Guid PrecapturaSolicitanteID { get; set; }
        public Int16? TipoPersonaID { get; set; }
        public Int16? EsEmpleado { get; set; }
        public bool? EsRepProcurador { get; set; }
        public bool? EsPorRepresentante { get; set; }
        public Int64? PrecapturaDomicilioID { get; set; }
        public string EntidadID { get; set; }
        public string MunicipioID { get; set; }
        public Int64? LocalidadID { get; set; }
        public string Calle { get; set; }
        public int? TipoVialidadID { get; set; }
        public string CP { get; set; }
        public string Colonia { get; set; }
        public Boolean? EsNuevaColonia { get; set; }
        public string NumeroExterior { get; set; }
        public string NumeroInterior { get; set; }
        public string ReferenciaCalles { get; set; }
        public string Latitud { get; set; }
        public string Longitud { get; set; }
        public Int16? Activo { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
    }

    public class PrecapturaSolicitantes
    {
        public PrecapturaSolicitantes()
        {
        }
        [Key]
        public Guid? PrecapturaSolicitudID { get; set; }
        public Guid PrecapturaSolicitanteID { get; set; }
        public Int16? TipoPersonaID { get; set; }

        public Int16? EsEmpleado { get; set; }

        public bool? EsRepProcurador { get; set; }
        public bool? EsPorRepresentante { get; set; }
        [NotMapped]
        public PrecapturaPersonas PrecapturaPersona { get; set; }
        [NotMapped]
        public PrecapturaEmpresas PrecapturaEmpresa { get; set; }
        [NotMapped]
        public PrecapturaDomicilios PrecapturaDomicilio { get; set; }

        public string Calle { get; set; }

        public string Colonia { get; set; }

        public string CP { get; set; }
        [NotMapped]
        public Entidad Entidad { get; set; }

        //public string NombreEntidad { get; set; }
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
        public Int16? Activo { get; set; }

        public String UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

    }
}