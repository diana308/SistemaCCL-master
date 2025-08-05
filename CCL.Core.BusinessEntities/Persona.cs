using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Personas
    {

        public Personas()
        {
            Domicilio = new Domicilio();
            Escolaridad = Escolaridad != null ? Escolaridad : new Escolaridad();
            TipoIdentificacion = TipoIdentificacion != null ? TipoIdentificacion : new TipoIdentificacion();
            Ocupacion = Ocupacion != null ? Ocupacion : new Ocupacion();
            EstadoCivil =  EstadoCivil != null ? EstadoCivil : new EstadoCivil();
            Nacionalidad = Nacionalidad != null ? Nacionalidad : new Nacionalidad();

            // TipoIdentificacion.TipoIdentificacionID = TipoIdentificacionID;
            //Nacionalidad.NacionalidadID = Int16.Parse(!string.IsNullOrEmpty(this.NacionalidadID.ToString()) ? this.NacionalidadID.ToString() : "0");
            // Nacionalidad.Nombre = this.CatNacionalidad;
            Ocupacion.OcupacionID = Int16.Parse(!string.IsNullOrEmpty(this.OcupacionID.ToString()) ? this.OcupacionID.ToString() : "0");
        }

        [Key]
        public Guid PersonaID { get; set; }

        [Required(ErrorMessage = "Se requiere un nombre.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener más de 2 caracteres. ")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Se requiere un primer apellido.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El primer apellido debe tener más de 2 caracteres. ")]
        public string PrimerApellido { get; set; }

        public string SegundoApellido { get; set; }

        [NotMapped]
        public string NombreCompleto { get; set; }



        [StringLength(18, MinimumLength = 18, ErrorMessage = "La CURP debe tener 18 caracteres en mayúscula. ")]
        [DataType(DataType.Text)]
        [RegularExpression(@"^([A-Z|a-z][AEIOUX|aeioux][A-Z|a-z]{2}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[HM|hm](?:AS|B[CS]|C[CLMSH]|D[FG]|G[TR]|HG|JC|M[CNS]|N[ETL]|OC|PL|Q[TR]|S[PLR]|T[CSL]|VZ|YN|ZS|as|b[cs]|c[clmsh]|d[fg]|g[tr]|hg|jc|m[cns]|n[etl]|oc|pl|q[tr]|s[plr]|t[csl]|vz|yn|zs)[B-DF-HJ-NP-TV-Z|b-df-hj-np-tv-z]{3}[A-Z|a-z\d])(\d)$", ErrorMessage = "La CURP debe tener un formato valido")]
        public string CURP { get; set; }

        public DateTime? FechaNacimiento { get; set; }

        [EmailAddress(ErrorMessage = "El formato del correo no es valido.")]
        [Required(ErrorMessage = "Se requiere un correo.")]
        public string Correo { get; set; }

        [Phone(ErrorMessage = "El formato del número de teléfono no es valido.")]
        [Required(ErrorMessage = "Se requiere un número de teléfono.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "El teléfono debe tener 10 digitos. ")]
        [DataType(DataType.PhoneNumber)]
        public string TelefonoCel { get; set; }
        public Int64? UsuarioID { get; set; }

        public string RFC { get; set; }

        [Required(ErrorMessage = "Se requiere un número de identificación.")]
        [StringLength(15, MinimumLength = 5, ErrorMessage = "Debe tener al menos 5 caracteres. ")]
        public string NumeroIdentificacion { get; set; }

        public Int16? GeneroID { get; set; }

        public string NombreOcupacion { get; set; }


        //public string CatOcupacion
        //{
        //    get
        //    {
        //        return CatOcupacion;
        //    }
        //    set
        //    {
        //        if ((value != null))
        //        {
        //            try
        //            {
        //                CatOcupacion = value;
        //                Ocupacion = Ocupacion != null ? Ocupacion : new Ocupacion();
        //                Ocupacion.Nombre = value;
        //            }
        //            catch (Exception ex) { };

        //        }
        //    }
        //}
        public bool? EsRepProcurador { get; set; }
        public String UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }

        [NotMapped]
        public string NombreNacionalidad { get; set; }

        public string CatNacionalidad 
        {
            get
            {
                return NombreNacionalidad;
            }
            set
            {
                NombreNacionalidad = value;
                try
                {
                    if ((value != null))
                    {
                        
                        Nacionalidad = Nacionalidad != null ? Nacionalidad : new Nacionalidad();
                        Nacionalidad.Nombre = value;
                    }
                }
                catch (Exception ex) { }
                
            }
        }

        [NotMapped]
        [Required(ErrorMessage = "Se requiere un Domicilio valido.")]
        public Domicilio Domicilio { get; set; }
        [NotMapped]
        public TipoIdentificacion TipoIdentificacion { get; set; }

        [Required(ErrorMessage = "Se requiere seleccione la Nacionalidad.")]
        [NotMapped]
        public Nacionalidad Nacionalidad { get; set; }
        [NotMapped]

        [Required(ErrorMessage = "Se requiere seleccione la Escolaridad.")]
        public Escolaridad Escolaridad { get; set; }
        [NotMapped]
        public EstadoCivil EstadoCivil { get; set; }
        [NotMapped]
        public Ocupacion Ocupacion { get; set; }

        [NotMapped]

        [Required(ErrorMessage = "Se requiere seleccione el Grupo Vulnerable.")]
        public GrupoVulnerable GrupoVulnerable { get; set; }

        [NotMapped]
        public Buzon Buzon { get; set; }

        [NotMapped]
        public Representante Representante { get; set; }

        [NotMapped]
        public bool? GuardaContraparte { get; set; }

        private Int32? _TipoIdentificacionID;
        public Int32? TipoIdentificacionID
        {
            get { return _TipoIdentificacionID; }
            set
            {
                try
                {
                    
                    //TipoIdentificacion = TipoIdentificacion != null ? TipoIdentificacion : new TipoIdentificacion();
                    TipoIdentificacion.TipoIdentificacionID = value;
                    _TipoIdentificacionID = value;
                }
                catch (Exception) { }                
            }
        }


        private Int16? _NacionalidadID;
        public Int16? NacionalidadID 
        {
            get
            {
                return _NacionalidadID;
            }
            set
            {
                
                //Nacionalidad = Nacionalidad != null ? Nacionalidad : new Nacionalidad();
                //Nacionalidad.NacionalidadID = Int16.Parse(value.ToString());
                try {
                    if ((value > 0))
                    {
                        //Nacionalidad = Nacionalidad != null ? Nacionalidad : new Nacionalidad();
                        Nacionalidad.NacionalidadID = Int16.Parse(value.ToString());
                        _NacionalidadID = value;
                    }
                }
                catch (Exception e) { }
                
            }
        }

        //public string NombreNacionalidad { get; set; }

        //public string Escolaridad { get; set; }

        public Int16? EscolaridadID { get; set; }

        public Int16? EstadoCivilID { get; set; }

        public Int16? OcupacionID { get; set; }

        public Int64? DomicilioID { get; set; }
    }

    public class Persona
    {
        public Persona()
        {
        }

        public Guid PersonaID { get; set; }

        [Required(ErrorMessage = "Se requiere un nombre.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener más de 2 caracteres. ")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Se requiere un primer apellido.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El primer apellido debe tener más de 2 caracteres. ")]
        public string PrimerApellido { get; set; }

        public string SegundoApellido { get; set; }

        [NotMapped]
        public string NombreCompleto { get; set; }



        [StringLength(18, MinimumLength = 18, ErrorMessage = "La CURP debe tener 18 caracteres en mayúscula. ")]
        [DataType(DataType.Text)]
        [RegularExpression(@"^([A-Z|a-z][AEIOUX|aeioux][A-Z|a-z]{2}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[HM|hm](?:AS|B[CS]|C[CLMSH]|D[FG]|G[TR]|HG|JC|M[CNS]|N[ETL]|OC|PL|Q[TR]|S[PLR]|T[CSL]|VZ|YN|ZS|as|b[cs]|c[clmsh]|d[fg]|g[tr]|hg|jc|m[cns]|n[etl]|oc|pl|q[tr]|s[plr]|t[csl]|vz|yn|zs)[B-DF-HJ-NP-TV-Z|b-df-hj-np-tv-z]{3}[A-Z|a-z\d])(\d)$", ErrorMessage = "La CURP debe tener un formato valido")]
        public string CURP { get; set; }

        public DateTime? FechaNacimiento { get; set; }

        [EmailAddress(ErrorMessage = "El formato del correo no es valido.")]
        [Required(ErrorMessage = "Se requiere un correo.")]
        public string? Correo { get; set; }

        [Phone(ErrorMessage = "El formato del número de teléfono no es valido.")]
        [Required(ErrorMessage = "Se requiere un número de teléfono.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "El teléfono debe tener 10 digitos. ")]
        [DataType(DataType.PhoneNumber)]
        public string? TelefonoCel { get; set; }
        public Int64? UsuarioID { get; set; }

        public string RFC { get; set; }

        [Required(ErrorMessage = "Se requiere un número de identificación.")]
        [StringLength(15, MinimumLength = 5, ErrorMessage = "Debe tener al menos 5 caracteres. ")]
        public string NumeroIdentificacion { get; set; }

        public Int16? GeneroID { get; set; }

        public string NombreOcupacion { get; set; }


        public bool? EsRepProcurador { get; set; }
        public String UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }

        [NotMapped]
        public string NombreNacionalidad { get; set; }

        [NotMapped]
        public Int64? DomicilioID { get; set; }
        
        public Int32? TipoIdentificacionID { get; set; }

        [NotMapped]
        public TipoIdentificacion TipoIdentificacion { get; set; }


        public Int16? NacionalidadID { get; set; }
        [NotMapped]
        public Nacionalidad Nacionalidad { get; set; }

        public Int16? EscolaridadID { get; set; }
        [NotMapped]
        public Escolaridad Escolaridad { get; set; }


        public Int16? EstadoCivilID { get; set; }

        public Int16? OcupacionID { get; set; }


        public Int16? GrupoVulnerableID { get; set; }
        [NotMapped]
        public GrupoVulnerable GrupoVulnerable { get; set; }
        [NotMapped]
        public Representante Representante { get; set; }

        [NotMapped]
        public Domicilio Domicilio { get; set; }



    }


}
