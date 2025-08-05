using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Domicilio
    {

        public Domicilio()
        {
        }

        public Int64? DomicilioID { get; set; }

        public string EntidadID { get; set; }

        public string MunicipioID { get; set; }

        public Int64 LocalidadID { get; set; }

        [StringLength(5, MinimumLength = 5,
        ErrorMessage = "El CP debe tener 5 caracteres. ")]
        [DataType(DataType.PostalCode)]
        [Required(ErrorMessage = "Se requiere una CP.")]
        public string CP { get; set; }

        [NotMapped]
        public Entidad Entidad { get; set; }

        [NotMapped]
        public Municipio Municipio { get; set; }

        [NotMapped]
        public Localidad Localidad { get; set; }

        [NotMapped]
        public CP CPVal { get; set; }


        //public string Codigo { get; set; }

        [Required(ErrorMessage = "Se requiere una Colonia.")]
        public string Colonia { get; set; }

        [Required(ErrorMessage = "Se requiere una Calle.")]
        public string Calle { get; set; }

 
        public Int16 TipoVialidadID { get; set; }

        [NotMapped]
        public TipoVialidad TipoVialidad { get; set; }

        public string ReferenciaCalles { get; set; }

        //Para tomar valida coloniacapturada
        [NotMapped]
        public bool? EsNuevaColonia { get; set; }

        [NotMapped]
        public string ColoniaCapturada { get; set; }

        [NotMapped]
        public string ColoniaCap { get; set; }

        [Required(ErrorMessage = "Se requiere un N�mero Exterior.")]
        public string NumeroExterior { get; set; }

        public string NumeroInterior { get; set; }

        public string Observaciones { get; set; }

        [Required(ErrorMessage = "Se requiere una Latitud.")]
        public string Latitud { get; set; }

        [Required(ErrorMessage = "Se requiere una Longitud.")]
        public string Longitud { get; set; }


        public String UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }

        [NotMapped]
        public bool? EsValidoCPSede { get; set; }

    }
    public class Domicilios
    {

        public Domicilios()
        {
        }

        [Key]
        public Int64? DomicilioID { get; set; }

        [ForeignKey("Entidad")]
        public string EntidadID { get; set; }

        public string MunicipioID { get; set; }

        public Int64 LocalidadID { get; set; }

        [StringLength(5, MinimumLength = 5,
        ErrorMessage = "El CP debe tener 5 caracteres. ")]
        [DataType(DataType.PostalCode)]
        [Required(ErrorMessage = "Se requiere una CP.")]
        public string CP { get; set; }

        
        public Entidad Entidad { get; set; }

        [NotMapped]
        public Municipio Municipio { get; set; }

        [NotMapped]
        public Localidad Localidad { get; set; }

        [NotMapped]
        public CP CPVal { get; set; }

        
        //public string Codigo { get; set; }

        [Required(ErrorMessage = "Se requiere una Colonia.")]
        public string Colonia { get; set; }

        [Required(ErrorMessage = "Se requiere una Calle.")]
        public string Calle { get; set; }

        [NotMapped]
        public TipoVialidad TipoVialidad { get; set; }

        public string ReferenciaCalles { get; set; }

        //Para tomar valida coloniacapturada
        [NotMapped]
        public bool? EsNuevaColonia { get; set; }

        [NotMapped]
        public string ColoniaCapturada { get; set; }

        [NotMapped]
        public string ColoniaCap { get; set; }

        [Required(ErrorMessage = "Se requiere un N�mero Exterior.")]
        public string NumeroExterior { get; set; }

        public string NumeroInterior { get; set; }

        public string Observaciones { get; set; }

        [Required(ErrorMessage = "Se requiere una Latitud.")]
        public string Latitud { get; set; }

        [Required(ErrorMessage = "Se requiere una Longitud.")]
        public string Longitud { get; set; }


        public String UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }

        [NotMapped]
        public bool? EsValidoCPSede { get; set; }

    }
}
