using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;


namespace CCL.ResourceAccess.Procedures
{
    //uspSolicitud
    public class uspSolicitud : spBase
    {
        public uspSolicitud()
        {
            base.Name = "uspSolicitud";
        }


        public void Prepare(object Accion, object SolicitudID, object FolioSolicitud, object NumeroExpediente,
           object FechaConflicto, object ModoConflicto, object LugarConflicto, object Ocupacion, object TipoConflictoID, object EsCompetenciaCentro,
           object SePresentaronAmbos, object SolicitanteEntregaCitatorio, object EsCasoExcepcion, object MotivoNoCompetencia, object ExcepcionID, object EstatusSolicitudID, object FechaHoraSolicitud, object SedeOrigenID,
           object SedeCompetenciaID, object Servicio, object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo, object Pagado)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }
            if (F.Text.Input.IsNotNull(FolioSolicitud))
            {
                Parameters.Add("FolioSolicitud", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FolioSolicitud", DbType.String, FolioSolicitud));
            }
            if (F.Text.Input.IsNotNull(NumeroExpediente))
            {
                Parameters.Add("NumeroExpediente", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroExpediente", DbType.String, NumeroExpediente));
            }
            if (F.Text.Input.IsNotNull(FechaConflicto))
            {
                Parameters.Add("FechaConflicto", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaConflicto", DbType.DateTime, FechaConflicto));
            }
            if (F.Text.Input.IsNotNull(ModoConflicto))
            {
                Parameters.Add("ModoConflicto", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ModoConflicto", DbType.String, ModoConflicto));
            }
            if (F.Text.Input.IsNotNull(LugarConflicto))
            {
                Parameters.Add("LugarConflicto", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@LugarConflicto", DbType.String, LugarConflicto));
            }
            if (F.Text.Input.IsNotNull(Ocupacion))
            {
                Parameters.Add("Ocupacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Ocupacion", DbType.String, Ocupacion));
            }
            if (F.Text.Input.IsNotNull(TipoConflictoID))
            {
                Parameters.Add("TipoConflictoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoConflictoID", DbType.Int16, TipoConflictoID));
            }
            if (F.Text.Input.IsNotNull(EsCompetenciaCentro))
            {
                Parameters.Add("EsCompetenciaCentro", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EsCompetenciaCentro", DbType.Int16, EsCompetenciaCentro));
            }
            if (F.Text.Input.IsNotNull(SePresentaronAmbos))
            {
                Parameters.Add("SePresentaronAmbos", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SePresentaronAmbos", DbType.Boolean, SePresentaronAmbos));
            }
            if (F.Text.Input.IsNotNull(SolicitanteEntregaCitatorio))
            {
                Parameters.Add("SolicitanteEntregaCitatorio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitanteEntregaCitatorio", DbType.Boolean, SolicitanteEntregaCitatorio));
            }
            if (F.Text.Input.IsNotNull(EsCasoExcepcion))
            {
                Parameters.Add("EsCasoExcepcion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EsCasoExcepcion", DbType.Boolean, EsCasoExcepcion));
            }
            if (F.Text.Input.IsNotNull(MotivoNoCompetencia))
            {
                Parameters.Add("MotivoNoCompetencia", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MotivoNoCompetencia", DbType.String, MotivoNoCompetencia));
            }
            if (F.Text.Input.IsNotNull(ExcepcionID))
            {
                Parameters.Add("ExcepcionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ExcepcionID", DbType.Int16, ExcepcionID));
            }
            if (F.Text.Input.IsNotNull(EstatusSolicitudID))
            {
                Parameters.Add("EstatusSolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusSolicitudID", DbType.Int16, EstatusSolicitudID));
            }
            if (F.Text.Input.IsNotNull(FechaHoraSolicitud))
            {
                Parameters.Add("FechaHoraSolicitud", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaHoraSolicitud", DbType.DateTime, FechaHoraSolicitud));
            }
            if (F.Text.Input.IsNotNull(SedeOrigenID))
            {
                Parameters.Add("SedeOrigenID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeOrigenID", DbType.Int16, SedeOrigenID));
            }
            if (F.Text.Input.IsNotNull(SedeCompetenciaID))
            {
                Parameters.Add("SedeCompetenciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeCompetenciaID", DbType.Int16, SedeCompetenciaID));
            }

            if (F.Text.Input.IsNotNull(Servicio))
            {
                Parameters.Add("Servicio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Servicio", DbType.String, Servicio));
            }

            if (F.Text.Input.IsNotNull(UsuarioCaptura))
            {
                Parameters.Add("UsuarioCaptura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioCaptura", DbType.String, UsuarioCaptura));
            }
            if (F.Text.Input.IsNotNull(FechaCaptura))
            {
                Parameters.Add("FechaCaptura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaCaptura", DbType.DateTime, FechaCaptura));
            }
            if (F.Text.Input.IsNotNull(UsuarioModifico))
            {
                Parameters.Add("UsuarioModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioModifico", DbType.String, UsuarioModifico));
            }
            if (F.Text.Input.IsNotNull(FechaModifico))
            {
                Parameters.Add("FechaModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaModifico", DbType.DateTime, FechaModifico));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
            if (F.Text.Input.IsNotNull(Pagado))
            {
                Parameters.Add("Pagado", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Pagado", DbType.Boolean, Pagado));
            }

        }


        public void Prepare(object Accion, object SolicitudID,  object NumeroExpediente, object SedeCompetenciaID, object EstatusSolicitudID, object FechaHoraSolicitud, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }

            if (F.Text.Input.IsNotNull(NumeroExpediente))
            {
                Parameters.Add("NumeroExpediente", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroExpediente", DbType.String, NumeroExpediente));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
            if (F.Text.Input.IsNotNull(SedeCompetenciaID))
            {
                Parameters.Add("SedeCompetenciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeCompetenciaID", DbType.Int16, SedeCompetenciaID));
            }
            if (F.Text.Input.IsNotNull(EstatusSolicitudID))
            {
                Parameters.Add("EstatusSolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusSolicitudID", DbType.Int16, EstatusSolicitudID));
            }
            if (F.Text.Input.IsNotNull(FechaHoraSolicitud))
            {
                Parameters.Add("FechaHoraSolicitud", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaHoraSolicitud", DbType.DateTime, FechaHoraSolicitud));
            }
        }

        public void Prepare(object Accion, object FechaInicio, object FechaFin, object EstatusSolicitudID, object SedeCompetenciaID, object SalaAudID, object Tipo, object Nombre, object ConciliadorID, object Activo )
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(FechaInicio))
            {
                Parameters.Add("FechaInicio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaInicio", DbType.DateTime, FechaInicio));
            }

            if (F.Text.Input.IsNotNull(FechaFin))
            {
                Parameters.Add("FechaFin", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaFin", DbType.DateTime, FechaFin));
            }

            if (F.Text.Input.IsNotNull(EstatusSolicitudID))
            {
                Parameters.Add("EstatusSolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusSolicitudID", DbType.Int16, EstatusSolicitudID));
            }

            if (F.Text.Input.IsNotNull(SedeCompetenciaID))

            {
                Parameters.Add("SedeCompetenciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeCompetenciaID", DbType.Int16, SedeCompetenciaID));
            }

            if (F.Text.Input.IsNotNull(SalaAudID))
            {
                Parameters.Add("SalaAudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SalaAudID", DbType.Int16, SalaAudID));
            }

            if (F.Text.Input.IsNotNull(Tipo))
            {
                Parameters.Add("Tipo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Tipo", DbType.Int16, Tipo));
            }
            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
            }
            if (F.Text.Input.IsNotNull(ConciliadorID))
            {
                Parameters.Add("ConciliadorID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConciliadorID", DbType.Int16, ConciliadorID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }



        public void Prepare_estatus(object Accion, object SolicitudID, object EstatusSolicitudID,object UsuarioModifico, object FechaModifico, object Pagado)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }

            if (F.Text.Input.IsNotNull(EstatusSolicitudID))
            {
                Parameters.Add("EstatusSolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusSolicitudID", DbType.Int16, EstatusSolicitudID));
            }
            if (F.Text.Input.IsNotNull(UsuarioModifico))
            {
                Parameters.Add("UsuarioModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioModifico", DbType.String, UsuarioModifico));
            }
            if (F.Text.Input.IsNotNull(FechaModifico))
            {
                Parameters.Add("FechaModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaModifico", DbType.DateTime, FechaModifico));
            }
            if (F.Text.Input.IsNotNull(Pagado))
            {
                Parameters.Add("Pagado", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Pagado", DbType.Boolean, Pagado));
            }
        }


        public void Prepare(object Accion, object CurpRfc, object SedeCompetenciaID, object EstatusSolicitudID, object FechaHoraSolicitud, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(CurpRfc))
            {
                Parameters.Add("CurpRfc", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CurpRfc", DbType.String, CurpRfc));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
            if (F.Text.Input.IsNotNull(SedeCompetenciaID))
            {
                Parameters.Add("SedeCompetenciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeCompetenciaID", DbType.Int16, SedeCompetenciaID));
            }
            if (F.Text.Input.IsNotNull(EstatusSolicitudID))
            {
                Parameters.Add("EstatusSolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusSolicitudID", DbType.Int16, EstatusSolicitudID));
            }
            if (F.Text.Input.IsNotNull(FechaHoraSolicitud))
            {
                Parameters.Add("FechaHoraSolicitud", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaHoraSolicitud", DbType.DateTime, FechaHoraSolicitud));
            }
        }


        public void Prepare(object Accion, object CurpRfc, object SedeCompetenciaID, object EstatusSolicitudID, object FechaHoraSolicitud, object Nombre, object PrimerApellido, object SegundoApellido, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(CurpRfc))
            {
                Parameters.Add("CurpRfc", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CurpRfc", DbType.String, CurpRfc));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
            if (F.Text.Input.IsNotNull(SedeCompetenciaID))
            {
                Parameters.Add("SedeCompetenciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeCompetenciaID", DbType.Int16, SedeCompetenciaID));
            }
            if (F.Text.Input.IsNotNull(EstatusSolicitudID))
            {
                Parameters.Add("EstatusSolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusSolicitudID", DbType.Int16, EstatusSolicitudID));
            }
            if (F.Text.Input.IsNotNull(FechaHoraSolicitud))
            {
                Parameters.Add("FechaHoraSolicitud", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaHoraSolicitud", DbType.DateTime, FechaHoraSolicitud));
            }
            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
            }
            if (F.Text.Input.IsNotNull(PrimerApellido))
            {
                Parameters.Add("PrimerApellido", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PrimerApellido", DbType.String, PrimerApellido));
            }
            if (F.Text.Input.IsNotNull(SegundoApellido))
            {
                Parameters.Add("SegundoApellido", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SegundoApellido", DbType.String, SegundoApellido));
            }
        }


        /// <summary>
        /// get solicitud solicitudid, estatussolicitudid, sedecompetenciaid
        /// </summary>
        /// <param name="Accion"></param>
        /// <param name="SolicitudID"></param>
        /// <param name="EstatusSolicitudID"></param>
        /// <param name="SedeCompetenciaID"></param>
        public void Prepare(object Accion, object SolicitudID, object EstatusSolicitudID, object SedeCompetenciaID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }

            if (F.Text.Input.IsNotNull(SedeCompetenciaID))
            {
                Parameters.Add("SedeCompetenciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeCompetenciaID", DbType.Int16, SedeCompetenciaID));
            }

            if (F.Text.Input.IsNotNull(EstatusSolicitudID))
            {
                Parameters.Add("EstatusSolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusSolicitudID", DbType.Int16, EstatusSolicitudID));
            }

        }


        public void Prepare(object Accion, object CurpRfc, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(CurpRfc))
            {
                Parameters.Add("CurpRfc", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CurpRfc", DbType.String, CurpRfc));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }

        public void Prepare(object Accion, object SolicitudID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }
        }


    }
}
