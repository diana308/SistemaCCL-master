using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CCL.Core.BusinessEntities;

namespace ApiCCL.Core.Services.Data
{
    public class CCLContext : DbContext
    {
        public CCLContext (DbContextOptions<CCLContext> options)
            : base(options)
        {
        }
        public DbSet<CCL.Core.BusinessEntities.ActaNotificacion> ActaNotificacion { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Asesoria> Asesoria { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Audiencia> Audiencia { get; set; }

        public DbSet<CCL.Core.BusinessEntities.ApoyoConciliatorio> ApoyoConciliatorio { get; set; }

        public DbSet<CCL.Core.BusinessEntities.BitacoraAudiencia> BitacoraAudiencia { get; set; }

        public DbSet<CCL.Core.BusinessEntities.BitacoraEncabezado> BitacoraEncabezado { get; set; }
        public DbSet<CCL.Core.BusinessEntities.BitacoraPJ> BitacoraPJ { get; set; }

        public DbSet<CCL.Core.BusinessEntities.BitacoraPJDet> BitacoraPJDet { get; set; }

        public DbSet<CCL.Core.BusinessEntities.BitacoraPJPrueba> BitacoraPJPrueba { get; set; }
        
        public DbSet<CCL.Core.BusinessEntities.BitacoraPJPruebaDet> BitacoraPJPruebaDet { get; set; }
        public DbSet<CCL.Core.BusinessEntities.BitacoraRatificacion> BitacoraRatificacion { get; set; }
        public DbSet<CCL.Core.BusinessEntities.Buzon> Buzon { get; set; }
        public DbSet<CCL.Core.BusinessEntities.Cita> Cita { get; set; }
        public DbSet<CCL.Core.BusinessEntities.Contraparte> Contraparte { get; set; }
        public DbSet<CCL.Core.BusinessEntities.Convenio> Convenio { get; set; }        
        public DbSet<CCL.Core.BusinessEntities.CP> CP { get; set; }


        public DbSet<CCL.Core.BusinessEntities.DetalleValidado> DetalleValidado { get; set; }

        public DbSet<CCL.Core.BusinessEntities.DetBitacoraAudiencia> DetBitacoraAudiencia { get; set; }

        public DbSet<CCL.Core.BusinessEntities.DetBitacoraDigitalizar> DetBitacoraDigitalizar { get; set; }

        public DbSet<CCL.Core.BusinessEntities.DetBitacoraSolicitud> DetBitacoraSolicitud { get; set; }


        public DbSet<CCL.Core.BusinessEntities.DiaInhabil> DiaInhabil { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Digitalizacion> Digitalizacion { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Domicilio> Domicilio { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Equipo> Equipo { get; set; }

        public DbSet<CCL.Core.BusinessEntities.EstatusAudiencia> EstatusAudiencia { get; set; }
        public DbSet<CCL.Core.BusinessEntities.EstatusCita> EstatusCita { get; set; }


        public DbSet<CCL.Core.BusinessEntities.Escolaridad> Escolaridad { get; set; }

        public DbSet<CCL.Core.BusinessEntities.EstadoCivil> EstadoCivil { get; set; }
        public DbSet<CCL.Core.BusinessEntities.Excepcion> Excepcion { get; set; }

        public DbSet<CCL.Core.BusinessEntities.TipoCitado> TipoCitado { get; set; }
        public DbSet<CCL.Core.BusinessEntities.TipoIdentificacion> TipoIdentificacion { get; set; }
        public DbSet<CCL.Core.BusinessEntities.TipoIdentificacionEnLinea> TipoIdentificacionEnLinea { get; set; }
        public DbSet<CCL.Core.BusinessEntities.TipoAcceso> TipoAcceso { get; set; }
        public DbSet<CCL.Core.BusinessEntities.Nacionalidad> Nacionalidad { get; set; }
        public DbSet<CCL.Core.BusinessEntities.NoLabora> NoLabora { get; set; }

        public DbSet<CCL.Core.BusinessEntities.GiroEmpresa> GiroEmpresa { get; set; }

        public DbSet<CCL.Core.BusinessEntities.GrupoVulnerable> GrupoVulnerable { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Ocupacion> Ocupacion { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Conciliador> Conciliador { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Empresa> Empresa { get; set; }

        public DbSet<CCL.Core.BusinessEntities.EmpresaDomicilio> EmpresaDomicilio { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Eficiencia> Eficacia { get; set; }
        public DbSet<CCL.Core.BusinessEntities.Entidad> Entidad { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Municipio> Municipio { get; set; }

        public DbSet<CCL.Core.BusinessEntities.EstatusSolicitud> EstatusSolicitud { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Incompetencia> Incompetencia { get; set; }

        public DbSet<CCL.Core.BusinessEntities.IncompetenciaEnviada> IncompetenciaEnviada { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Localidad> Localidad { get; set; }

        
        public DbSet<CCL.Core.BusinessEntities.Domicilios> Domicilios { get; set; }

        
        public DbSet<CCL.Core.BusinessEntities.MotivoAbstencion> MotivoAbstencion { get; set; }

        public DbSet<CCL.Core.BusinessEntities.MotivoAsesoria> MotivoAsesoria { get; set; }

        public DbSet<CCL.Core.BusinessEntities.MotivoNoConciliacion> MotivoNoConciliacion { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Notificador> Notificador { get; set; }

        //public DbSet<CCL.Core.BusinessEntities.PersonaDomicilio> PersonaDomicilio { get; set; }
        public DbSet<CCL.Core.BusinessEntities.Pago> Pago { get; set; }
        public DbSet<CCL.Core.BusinessEntities.Pagos> Pagos { get; set; }
        public DbSet<CCL.Core.BusinessEntities.Patron> Patron { get; set; }
        public DbSet<CCL.Core.BusinessEntities.ParametroCita> ParametroCita { get; set; }
        public DbSet<CCL.Core.BusinessEntities.Persona> Persona { get; set; }
        public DbSet<CCL.Core.BusinessEntities.Personas> Personas { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PersonaDomicilio> PersonaDomicilio { get; set; }
        public DbSet<CCL.Core.BusinessEntities.Personalidad> Personalidad { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaContrapartes> PrecapturaContrapartes { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaDomicilios> PrecapturaDomicilios { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaEmpresas> PrecapturaEmpresas { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaSolicitantes> PrecapturaSolicitantes { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaSolicitudes> PrecapturaSolicitudes { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaPersonas> PrecapturaPersonas { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaContraparte> PrecapturaContraparte { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaDomicilio> PrecapturaDomicilio { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaEmpresa> PrecapturaEmpresa { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaSolicitante> PrecapturaSolicitante { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaSolicitud> PrecapturaSolicitud { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaPersona> PrecapturaPersona { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaEmpresaDomicilio> PrecapturaEmpresaDomicilio { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaPersonaDomicilio> PrecapturaPersonaDomicilio { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaRepresentante> PrecapturaRepresentante { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaRepresentantes> PrecapturaRepresentantes { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaRepresentanteEmpresa> PrecapturaRepresentanteEmpresa { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaRepresentanteAcredita> PrecapturaRepresentanteAcredita { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaPagoDiferido> PrecapturaPagoDiferido { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaPatron> PrecapturaPatron { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaRatificacion> PrecapturaRatificacion { get; set; }
        public DbSet<CCL.Core.BusinessEntities.PrecapturaPago> PrecapturaPago { get; set; }
        public DbSet<CCL.Core.BusinessEntities.RepresentanteEmpresa> RepresentanteEmpresa { get; set; }
        public DbSet<CCL.Core.BusinessEntities.RepresentanteSolicitud> RepresentanteSolicitud { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Sala> Sala { get; set; }
                
        public DbSet<CCL.Core.BusinessEntities.RamaEmpresa> RamaEmpresa { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Ratificacion> Ratificacion { get; set; }
        public DbSet<CCL.Core.BusinessEntities.RatificacionEnLinea> RatificacionEnLinea { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Representante> Representante { get; set; }
        public DbSet<CCL.Core.BusinessEntities.RepresentanteAcredita> RepresentanteAcredita { get; set; }
        public DbSet<CCL.Core.BusinessEntities.Rol> Rol { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Sede> Sede { get; set; }
        public DbSet<CCL.Core.BusinessEntities.SedeMunicipio> SedeMunicipio { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Solicitante> Solicitante { get; set; }

        public DbSet<CCL.Core.BusinessEntities.Solicitud> Solicitud { get; set; }

        public DbSet<CCL.Core.BusinessEntities.SolicitudDuplicada> SolicitudDuplicada { get; set; }
        public DbSet<CCL.Core.BusinessEntities.SolicitudEnLinea> SolicitudEnLinea { get; set; }

        public DbSet<CCL.Core.BusinessEntities.SolicitudValidada> SolicitudValidada { get; set; }
        public DbSet<CCL.Core.BusinessEntities.TipoAsesoria> TipoAsesoria { get; set; }
        public DbSet<CCL.Core.BusinessEntities.TipoConflicto> TipoConflicto { get; set; }

        public DbSet<CCL.Core.BusinessEntities.TipoConvenio> TipoConvenio { get; set; }
        public DbSet<CCL.Core.BusinessEntities.TipoVialidad> TipoVialidad { get; set; }
        public DbSet<CCL.Core.BusinessEntities.UsuarioSala> UsuarioSala { get; set; }
        public DbSet<CCL.Core.BusinessEntities.Usuario> Usuario { get; set; }
        public DbSet<CCL.Core.BusinessEntities.TipoDocumento> TipoDocumento { get; set; }

        public DbSet<CCL.Core.BusinessEntities.TipoPago> TipoPago { get; set; }
        public DbSet<CCL.Core.BusinessEntities.TipoSujeto> TipoSujeto { get; set; }
          
       
        public DbSet<CCL.Core.BusinessEntities.RegimenJuridico> RegimenJuridico { get; set; }
        public DbSet<CCL.Core.BusinessEntities.Ventanilla> Ventanilla { get; set; }
    }
}
