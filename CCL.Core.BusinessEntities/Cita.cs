using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Cita
    {
        public Int64 CitaID { get; set; }
        public Guid? PrecapturaRatificacionID { get; set; }
        public DateTime? CitaInicio { get; set; }
        public DateTime? CitaTermino { get; set; }
        public Int16? SedeID { get; set; }
        public string Trabajador { get; set; }
        public string Patron { get; set; }
        public Int16? EstatusCitaID { get; set; }
        public Int16? Activo { get; set; }
        public string UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
        public Int16? VentanillaID { get; set; }
    }

    public class Citas
    {
        public Int64 CitaID { get; set; }
        public Guid? PrecapturaRatificacionID { get; set; }
        public DateTime? CitaInicio { get; set; }
        public DateTime? CitaTermino { get; set; }
        public Int16? SedeID { get; set; }
        public Int16? VentanillaID { get; set; }
        public string Trabajador { get; set; }
        public string Patron { get; set; }
        public Int16? EstatusCitaID { get; set; }
        public EstatusCita EstatusCita { get; set; }
        public Int16? Activo { get; set; }
        public string UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
        public Int16? Contador { get; set; }
        public string Vacio { get; set; }
        public Ventanilla Ventanilla { get; set; }
        public Sede Sede { get; set; }
        public PrecapturaRatificaciones PrecapturaRatificacion { get; set; }
        public List<Digitalizacion> LstD { get; set; }
        public Usuario Usuario { get; set; }
    }
}