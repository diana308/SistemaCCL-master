using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace CCL.Core.BusinessEntities
{
    public class PrecapturaContraparte
    {
        [Key]
        public Int64 PrecapturaContraparteID { get; set; }
        public Guid? PrecapturaSolicitudID { get; set; }
        public Int16? TipoPersonaID { get; set; }
        [MaxLength(20)] 
        public string Clave { get; set; }
        [MaxLength(200)]
        public string Nombre { get; set; }
        [MaxLength(200)]
        public string RazonSocial { get; set; }          //Persona Moral
        [MaxLength(100)]
        public string PrimerApellido { get; set; }       //Personas fisicas
        [MaxLength(100)]
        public string SegundoApellido { get; set; }      //Personas fisicas
        public bool? EsFuente { get; set; }
        public Int16? RamaEmpresaID { get; set; }
        public Int32? GiroEmpresaid { get; set; }
        public string GiroObservaciones { get; set; }
        public Int16? EsEmpleado { get; set; }
        public Int64? PrecapturaDomicilioID { get; set; }
        public string EntidadID { get; set; }
        public string MunicipioID { get; set; }
        public Int64? LocalidadID { get; set; }
        [MaxLength(200)]
        public string Calle { get; set; }
        public Int16? TipoVialidadID { get; set; }
        [MaxLength(7)]
        public string CP { get; set; }
        [MaxLength(200)]
        public string Colonia { get; set; }
        public Boolean? EsNuevaColonia { get; set; }
        [MaxLength(100)]
        public string NumeroExterior { get; set; }
        [MaxLength(100)]
        public string NumeroInterior { get; set; }
        [MaxLength(1000)]
        public string ReferenciaCalles { get; set; }
        public string Latitud { get; set; }
        public string Longitud { get; set; }
        public Guid? ContraparteValidadoID { get; set; }
        public Int64? DomicilioValidadoID { get; set; }
        public Int16? Activo { get; set; }       
        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }   
       
    }

    public class PrecapturaContrapartes
    {    
        [Key]
        public Int64 PrecapturaContraparteID { get; set; }
        public Guid? PrecapturaSolicitudID { get; set; }
        //Es la fuente de empleo
        public bool? EsFuente { get; set; }
        //Si se presenta en Audiencia y acepta convenio
        [NotMapped]
        public bool? AceptaConvenio { get; set; }
        [NotMapped]
        public TipoSujeto TipoPersona { get; set; }
        //

        [DataType(DataType.Text)]
        [RegularExpression(@"/^[0-9a-zA-Z]*$/", ErrorMessage = "La Clave debe tener un formato valido")]
        public string Clave { get; set; }
        public string Nombre { get; set; }
        public string PrimerApellido { get; set; }       //Personas fisicas
        public string SegundoApellido { get; set; }      //Personas fisicas
        [NotMapped]
        public string NombreCompleto { get; set; }
        [NotMapped]
        public RamaEmpresa RamaEmpresa { get; set; }
        [NotMapped]
        public GiroEmpresa GiroEmpresa { get; set; }
        public string GiroObservaciones { get; set; }
        public Int16? EsEmpleado { get; set; }
        [NotMapped]
        public PrecapturaDomicilios PrecapturaDomicilio { get; set; }
        public string RazonSocial { get; set; }          //Persona Moral
        public Guid? ContraparteValidadoID { get; set; }  //Contraparte Dado de alta en primer audiencia
        public Int64? DomicilioValidadoID { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
        public Int16? Activo { get; set; }
        [NotMapped]
        public PrecapturaPersona PrecapturaPersona { get; set; }
        [NotMapped]
        public PrecapturaEmpresa PrecapturaEmpresa { get; set; }
        [NotMapped]
        public Buzon Buzon { get; set; }
        [NotMapped]
        public Digitalizacion Digitalizacion { get; set; }
        [NotMapped]
        public PrecapturaSolicitud PrecapturaSolicitud { get; set; }
    }
}
