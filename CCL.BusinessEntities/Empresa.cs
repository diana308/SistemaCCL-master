using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;


namespace CCL.BusinessEntities
{
    public class Empresa
    {

        public Empresa()
        {
        }

        public Guid EmpresaID { get; set; }

        [RegularExpression(@"^([A-ZÑ|a-zñ\x26]{3,4}([0-9]{2})(0[1-9]|1[0-2])(0[1-9]|1[0-9]|2[0-9]|3[0-1]))([A-Z|a-z\d]{3})?$", ErrorMessage = "El RFC debe tener un formato valido")]
        [StringLength(13, MinimumLength = 12,
        ErrorMessage = "El RFC debe tener 13 carácteres y un mínimo de 12. ")]
        [DataType(DataType.Text)]
        [Required(ErrorMessage = "Se requiere una RFC.")]
        public string RFC { get; set; }

        [Required(ErrorMessage = "Se requiere una Razon Social.")]
        public string RazonSocial { get; set; }

        [NotMapped]
        public RegimenJuridico RegimenJuridico { get; set; }

        public string NombreComercial { get; set; }

        //public int SectorID { get; set; }

        //public Int64 DomiclioID { get; set; }

        [NotMapped]
        public Domicilio Domicilio { get; set; }

        public Int64 UsuarioID { get; set; }

        [NotMapped]
        [Required(ErrorMessage = "Se requiere una Rama.")]
        public RamaEmpresa RamaEmpresa { get; set; }

        [NotMapped]
        [Required(ErrorMessage = "Se requiere un Giro.")]
        public GiroEmpresa  GiroEmpresa { get; set; }

        [EmailAddress(ErrorMessage = "El formato del correo no es valido.")]
        [Required(ErrorMessage = "Se requiere un correo.")]
        public string Correo { get; set; }

        [Phone(ErrorMessage = "El formato del número de teléfono no es valido.")]
        [Required(ErrorMessage = "Se requiere un número de teléfono.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "El télefono debe tener 10 dígitos. ")]
        [DataType(DataType.PhoneNumber)]
        public string Telefono { get; set; }

        public String UsuarioCaptura { get; set; }

        public DateTime FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }

        public Int16 Activo { get; set; }

        [NotMapped]
        public Buzon Buzon { get; set; }

        [NotMapped]
        public Digitalizacion Digitalizacion { get; set; }

        [NotMapped]
        public Representante Representante { get; set; }
        public bool GuardaContraparte { get; set; }
        public Representante[] LstRepresentante { get; set; }
    }

}