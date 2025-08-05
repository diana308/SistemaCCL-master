using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CCL.Core.BusinessEntities
{
    public class Contraparte
    {
        public Int64 ContraparteID { get; set; }
        public Guid? SolicitudID { get; set; }
        //Es la fuente de empleo
        public bool? EsFuente { get; set; }
        //Si se presenta en Audiencia y acepta convenio
        public bool? AceptaConvenio { get; set; }

        [NotMapped]
        public TipoSujeto TipoPersona { get; set; }
        //
        public Int16? TipoPersonaID { get; set; }

        [DataType(DataType.Text)]
        [RegularExpression(@"/^[0-9a-zA-Z]*$/", ErrorMessage = "La Clave debe tener un formato valido")]
        public string Clave { get; set; }
        public string Nombre { get; set; }
        public string PrimerApellido { get; set; }       //Personas fisicas
        public string SegundoApellido { get; set; }      //Personas fisicas

        public string NombreCompleto { get; set; }
        [NotMapped]
        public RamaEmpresa RamaEmpresa { get; set; }

        public Int16 RamaEmpresaID { get; set; }


        [NotMapped]
        public GiroEmpresa GiroEmpresa { get; set; }


        public Int16 GiroEmpresaID { get; set; }

        public string GiroObservaciones { get; set; }
        public Int16? EsEmpleado { get; set; }


        public Int64? DomicilioID { get; set; }

        [NotMapped]
        public Domicilio Domicilio { get; set; }



        public string RazonSocial { get; set; }          //Persona Moral
        public Guid? ContraparteValidadoID { get; set; }  //Contraparte Dado de alta en primer audiencia
        public Int64? DomicilioValidadoID { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
        public Int16? Activo { get; set; }
        [NotMapped]
        public Persona Persona { get; set; }
        [NotMapped]
        public Empresa Empresa { get; set; }
        [NotMapped]
        public Buzon Buzon { get; set; }
        [NotMapped]
        public Digitalizacion Digitalizacion { get; set; }
        [NotMapped]
        public Solicitud Solicitud { get; set; }
    
        
        public string EntidadID { get; set; }
        public string MunicipioID { get; set; }
        public string Calle { get; set; }
        public string NumeroExterior { get; set; }
        public string NumeroInterior { get; set; }
        public string CP { get; set; }
        public string Colonia { get; set; }
    }
}
