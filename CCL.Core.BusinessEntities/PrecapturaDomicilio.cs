using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
        public class PrecapturaDomicilio
    {
        public PrecapturaDomicilio()
        {
        }
        [Key]
        public Int64 PrecapturaDomicilioID { get; set; }
        public string EntidadID { get; set; }
        public string MunicipioID { get; set; }
        public Int64? LocalidadID { get; set; }
        [MaxLength(7)]
        public string CP { get; set; }
        [MaxLength(200)]
        public string Colonia { get; set; }
        [MaxLength(200)]
        public string Calle { get; set; }
        public Int64? TipoVialidadID { get; set; }
        [MaxLength(1000)]
        public string ReferenciaCalles { get; set; }
        public bool? EsNuevaColonia { get; set; }
        [MaxLength(100)]
        public string NumeroExterior { get; set; }
        [MaxLength(100)]
        public string NumeroInterior { get; set; }
        [MaxLength(500)]
        public string Observaciones { get; set; }
        public string Latitud { get; set; }
        public string Longitud { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
        public Int16? Activo { get; set; }
    }

    public class PrecapturaDomicilios
    {
        public PrecapturaDomicilios()
        {
        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Asegura que el ID se genere automáticamente

        public Int64 PrecapturaDomicilioID { get; set; }
        [NotMapped]
        public Entidad Entidad { get; set; }
        [NotMapped]
        public Municipio Municipio { get; set; }
        [NotMapped]
        public Localidad Localidad { get; set; }
        [NotMapped]
        public CP CPVal { get; set; }

        [StringLength(5, MinimumLength = 5,
        ErrorMessage = "El CP debe tener 5 car�cteres. ")]
        [DataType(DataType.PostalCode)]
        [Required(ErrorMessage = "Se requiere una CP.")]
        public string CP { get; set; }

        [Required(ErrorMessage = "Se requiere una Colonia.")]
        public string Colonia { get; set; }

        [Required(ErrorMessage = "Se requiere una Calle.")]
        public string Calle { get; set; }
        [NotMapped]
        public TipoVialidad TipoVialidad { get; set; }

        public string ReferenciaCalles { get; set; }

        //Para tomar valida coloniacapturada
        public bool? EsNuevaColonia { get; set; }
        public string ColoniaCapturada { get; set; }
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

        public bool? EsValidoCPSede { get; set; }

    }
}