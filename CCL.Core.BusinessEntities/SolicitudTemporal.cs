using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class SolicitudTemporal
    {
        public Int64 SolicitudTemporalID { get; set; }
        //[StringLength(18, MinimumLength = 18, ErrorMessage = "La CURP debe tener 18 caracteres en mayúscula. ")]
        //[DataType(DataType.Text)]
        //[RegularExpression(@"^([A-Z|a-z][AEIOUX|aeioux][A-Z|a-z]{2}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[HM|hm](?:AS|B[CS]|C[CLMSH]|D[FG]|G[TR]|HG|JC|M[CNS]|N[ETL]|OC|PL|Q[TR]|S[PLR]|T[CSL]|VZ|YN|ZS|as|b[cs]|c[clmsh]|d[fg]|g[tr]|hg|jc|m[cns]|n[etl]|oc|pl|q[tr]|s[plr]|t[csl]|vz|yn|zs)[B-DF-HJ-NP-TV-Z|b-df-hj-np-tv-z]{3}[A-Z|a-z\d])(\d)$", ErrorMessage = "La CURP debe tener un formato valido")]
        [Required(ErrorMessage = "Campo requerido")]
        public string ClaveSolicitante { get; set; }
        public string RazonSocialSolicitante { get; set; }
        public string NombreComercialSolicitante { get; set; }
        public string NombreSolicitante { get; set; }
        public string PrimerApellidoSolicitante { get; set; }
        public string SegundoApellidoSolicitante { get; set; }
        public string Genero { get; set; }
        [Phone(ErrorMessage = "El formato del número de teléfono no es valido.")]
        [Required(ErrorMessage = "Se requiere un número de teléfono.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "El teléfono debe tener 10 digitos. ")]
        [DataType(DataType.PhoneNumber)]
        public string Telefono { get; set; }
        [EmailAddress(ErrorMessage = "El formato del correo no es valido.")]
        [Required(ErrorMessage = "Se requiere un correo.")]
        public string Correo { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public Int16? EscolaridadID { get; set; }
        [NotMapped]
        public Escolaridad Escolaridad { get; set; }
        public Int32? NacionalidadID { get; set; }
        [NotMapped]
        public Nacionalidad Nacionalidad { get; set; }
        public Int16? GrupoVulnerableID { get; set; }
        [NotMapped]
        public GrupoVulnerable GrupoVulnerable { get; set; }
        public Int16? OcupacionID { get; set; }
        [NotMapped]
        public Ocupacion Ocupacion { get; set; }
        public string EntidadSolicitanteID { get; set; }
        [NotMapped]
        public Entidad EntidadSolicitante { get; set; }
        public string MunicipioSolicitanteID { get; set; }
        [NotMapped]
        public Municipio MunicipioSolicitante { get; set; }
        public Int64? LocalidadSolicitanteID { get; set; }
        [NotMapped]
        public Localidad LocalidadSolicitante { get; set; }
        [NotMapped]
        public CP CPSolicitante { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string CPSol { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string ColoniaSolicitante { get; set; }
        public Int32? TipoVialidadSolicitanteID { get; set; }
        [NotMapped]
        public TipoVialidad TipoVialidadSolicitante { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string CalleSolicitante { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string NumeroExteriorSolicitante { get; set; }
        public string NumeroInteriorSolicitante { get; set; }
        public string ReferenciaSolicitante { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string ModoConflicto { get; set; }
        public DateTime FechaConflicto { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string LugarConflicto { get; set; }
        //[StringLength(18, MinimumLength = 18, ErrorMessage = "La CURP debe tener 18 caracteres en mayúscula. ")]
        //[DataType(DataType.Text)]
        //[RegularExpression(@"^([A-Z|a-z][AEIOUX|aeioux][A-Z|a-z]{2}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[HM|hm](?:AS|B[CS]|C[CLMSH]|D[FG]|G[TR]|HG|JC|M[CNS]|N[ETL]|OC|PL|Q[TR]|S[PLR]|T[CSL]|VZ|YN|ZS|as|b[cs]|c[clmsh]|d[fg]|g[tr]|hg|jc|m[cns]|n[etl]|oc|pl|q[tr]|s[plr]|t[csl]|vz|yn|zs)[B-DF-HJ-NP-TV-Z|b-df-hj-np-tv-z]{3}[A-Z|a-z\d])(\d)$", ErrorMessage = "La CURP debe tener un formato valido")]
        [Required(ErrorMessage = "Campo requerido")]
        public string ClaveContraparte { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string RazonSocialContraparte { get; set; }
        public string NombreComercialContraparte { get; set; }
        public string NombreContraparte { get; set; }
        public string PrimerApellidoContraparte { get; set; }
        public string SegundoApellidoContraparte { get; set; }
        public Int16? RamaEmpresaID { get; set; }
        [NotMapped]
        public RamaEmpresa RamaEmpresa { get; set; }
        public Int32? GiroEmpresaID { get; set; }
        [NotMapped]
        public GiroEmpresa GiroEmpresa { get; set; }
        public Int16? EntidadContraparteID { get; set; }
        [NotMapped]
        public Entidad EntidadContraparte { get; set; }
        public string MunicipioContraparteID { get; set; }
        [NotMapped]
        public Municipio MunicipioContraparte { get; set; }
        public Int64? LocalidadContraparteID { get; set; }
        [NotMapped]
        public Localidad LocalidadContraparte { get; set; }
        [NotMapped]
        public CP CPContraparte { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string CPContra { get; set; }
        public string ColoniaContraparte { get; set; }
        public Int32? TipoVialidadContraparteID { get; set; }
        [NotMapped]
        public TipoVialidad TipoVialidadContraparte { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string CalleContraparte { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string NumeroExteriorContraparte { get; set; }
        public string NumeroInteriorContraparte { get; set; }
        public string ReferenciaContraparte { get; set; }
        public Int16? Activo { get; set; }
        [NotMapped]
        public String UsuarioCaptura { get; set; }
        [NotMapped]
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
        [NotMapped]
        public RamaEmpresa Rama { get; set; }
        [NotMapped]
        public GiroEmpresa Giro { get; set; }
        [NotMapped]
        public Int16? SedeID { get; set; }

    }
}
