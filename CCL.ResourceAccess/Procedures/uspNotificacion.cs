using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspNotificacion : spBase
    {
        public uspNotificacion()
        {
            base.Name = "uspNotificacion";
        }
        //SELECT
        public void Prepare(object Accion, object NotificacionID)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(NotificacionID))
            {
                Parameters.Add("NotificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NotificacionID", DbType.Guid, NotificacionID));
            }
        }

        /// <summary>
        /// Actualizar o Asignar Notificador y Estatus de la notificación
        /// </summary>
        /// <param name="Accion"></param>
        /// <param name="NotificacionID"></param>
        /// <param name="NotificadorID"></param>
        /// <param name="EstatusNotificacionID"></param>
        /// <param name="UsuarioModifico"></param>
        /// <param name="FechaModifico"></param>
        public void Prepare(object Accion, object NotificacionID, object NotificadorID,
            object EstatusNotificacionID, object FechaAsignacion, object UsuarioModifico, object FechaModifico)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(NotificacionID))
            {
                Parameters.Add("NotificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NotificacionID", DbType.Guid, NotificacionID));
            }
            if (F.Text.Input.IsNotNull(NotificadorID))
            {
                Parameters.Add("NotificadorID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NotificadorID", DbType.Int64, NotificadorID));
            }

            if (F.Text.Input.IsNotNull(EstatusNotificacionID))
            {
                Parameters.Add("EstatusNotificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusNotificacionID", DbType.Int16, EstatusNotificacionID));
            }
            if (F.Text.Input.IsNotNull(FechaAsignacion))
            {
                Parameters.Add("FechaAsignacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaAsignacion", DbType.DateTime, FechaAsignacion));
            }
            if (F.Text.Input.IsNotNull(UsuarioModifico))
            {
                Parameters.Add("UsuarioModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioModifico", DbType.String, UsuarioModifico));
            }
            if (F.Text.Input.IsNotNull(FechaModifico))
            {
                Parameters.Add("FechaModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaModifico", DbType.DateTime, FechaModifico));
            }
        }


        public void Prepare(object Accion, object FechaInicio, object FechaFin,
         object SedeID, object Activo, object TipoNotificacion, object Tipo, object UsuarioModifico)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(FechaInicio))
            {
                Parameters.Add("FechaInicio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaInicio", DbType.DateTime, FechaInicio));
            }
            if (F.Text.Input.IsNotNull(FechaFin))
            {
                Parameters.Add("FechaFin", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaFin", DbType.DateTime, FechaFin));
            }
            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
            if (F.Text.Input.IsNotNull(TipoNotificacion))
            {
                Parameters.Add("TipoNotificacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoNotificacion", DbType.Int16, TipoNotificacion));
            }
            if (F.Text.Input.IsNotNull(Tipo))
            {
                Parameters.Add("Tipo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Tipo", DbType.Int16, Tipo));
            }
            if (F.Text.Input.IsNotNull(UsuarioModifico))
            {
                Parameters.Add("UsuarioModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioModifico", DbType.DateTime, UsuarioModifico));
            }
        }


        public void Prepare(object Accion, object SedeID, object EstatusNotificacionID, Int16 Activo, Int16 TipoNotificacion)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }
            if (F.Text.Input.IsNotNull(EstatusNotificacionID))
            {
                Parameters.Add("EstatusNotificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusNotificacionID", DbType.Int16, EstatusNotificacionID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

            if (F.Text.Input.IsNotNull(TipoNotificacion))
            {
                Parameters.Add("TipoNotificacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoNotificacion", DbType.Int16, TipoNotificacion));
            }

        }



        public void Prepare(object Accion, object AudienciaID, object DestinatarioID, object Clave, object Nombre, object Activo)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(AudienciaID))
            {
                Parameters.Add("AudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaID", DbType.Guid, AudienciaID));
            }
            if (F.Text.Input.IsNotNull(DestinatarioID))
            {
                Parameters.Add("DestinatarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DestinatarioID", DbType.Guid, DestinatarioID));
            }
            if (F.Text.Input.IsNotNull(Clave))
            {
                Parameters.Add("Clave", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Clave", DbType.String, Clave));
            }
            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }



        public void Prepare(object Accion, object AudienciaID, object DestinatarioID, object Clave)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(AudienciaID))
            {
                Parameters.Add("AudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaID", DbType.Guid, AudienciaID));
            }
            if (F.Text.Input.IsNotNull(DestinatarioID))
            {
                Parameters.Add("DestinatarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DestinatarioID", DbType.Guid, DestinatarioID));
            }
            if (F.Text.Input.IsNotNull(Clave))
            {
                Parameters.Add("Clave", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Clave", DbType.String, Clave));
            }
        }



        public void Prepare(object Accion, object AudienciaID, object DestinatarioID)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(AudienciaID))
            {
                Parameters.Add("AudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaID", DbType.Guid, AudienciaID));
            }
            if (F.Text.Input.IsNotNull(DestinatarioID))
            {
                Parameters.Add("DestinatarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DestinatarioID", DbType.Guid, DestinatarioID));
            }

        }


        public void Prepare(object Accion, object SedeID, object EstatusNotificacionID, Int16 Activo)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }
            if (F.Text.Input.IsNotNull(EstatusNotificacionID))
            {
                Parameters.Add("EstatusNotificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusNotificacionID", DbType.Int16, EstatusNotificacionID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }

        //BUSCAR POR PROPIETARIO
        public void Prepare(object Accion, object DestinatarioID, Int16 Activo)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(DestinatarioID))
            {
                Parameters.Add("DestinatarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DestinatarioID", DbType.Guid, DestinatarioID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }

        //BUSCAR POR NOTIFICADOR
        public void Prepare_1(object Accion, object NotificadorID, Int16 Activo)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(NotificadorID))
            {
                Parameters.Add("NotificadorID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NotificadorID", DbType.Int32, NotificadorID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }
        //Add
        public void Prepare(
                        object Accion,
                        object NotificacionID,
                        object AudienciaID,
                        object DestinatarioID,
                        object ContraparteID,
                        object Clave,
                        object Nombre,
                        object SolicitudID,
                        object DomicilioID,
                        object Consecutivo,
                        object FechaNotificacion,
                        object Observacion,
                        object NotificadorID,
                        object EstatusNotificacionID,
                        object TipoNotificacion,
                        object BuzonID,
                        object TipoDestinatarioID,
                        object DigitalizacionID,
                        object Citatorio,
                        object Acta,
                        object ObservacionActa,
                        object Activo,
                        object UsuarioCaptura,
                        object FechaCaptura,
                        object UsuarioModifico,
                        object FechaModifico
                        )
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(NotificacionID))
            {
                Parameters.Add("NotificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NotificacionID", DbType.Guid, NotificacionID));
            }
            if (F.Text.Input.IsNotNull(AudienciaID))
            {
                Parameters.Add("AudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaID", DbType.Guid, AudienciaID));
            }
            if (F.Text.Input.IsNotNull(Clave))
            {
                Parameters.Add("Clave", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Clave", DbType.String, Clave));
            }
            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
            }
            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }
            if (F.Text.Input.IsNotNull(DomicilioID))
            {
                Parameters.Add("DomicilioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DomicilioID", DbType.Int64, DomicilioID));
            }
            if (F.Text.Input.IsNotNull(Consecutivo))
            {
                Parameters.Add("Consecutivo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Consecutivo", DbType.Int32, Consecutivo));
            }
            if (F.Text.Input.IsNotNull(FechaNotificacion))
            {
                Parameters.Add("FechaNotificacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaNotificacion", DbType.DateTime, FechaNotificacion));
            }

            if (F.Text.Input.IsNotNull(Observacion))
            {
                Parameters.Add("Observacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Observacion", DbType.String, Observacion));
            }
            if (F.Text.Input.IsNotNull(NotificadorID))
            {
                Parameters.Add("NotificadorID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NotificadorID", DbType.Int32, NotificadorID));
            }
            if (F.Text.Input.IsNotNull(EstatusNotificacionID))
            {
                Parameters.Add("EstatusNotificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusNotificacionID", DbType.Int32, EstatusNotificacionID));
            }
            if (F.Text.Input.IsNotNull(TipoNotificacion))
            {
                Parameters.Add("TipoNotificacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoNotificacion", DbType.Int16, TipoNotificacion));
            }

            if (F.Text.Input.IsNotNull(BuzonID))
            {
                Parameters.Add("BuzonID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BuzonID", DbType.Guid, BuzonID));
            }
            if (F.Text.Input.IsNotNull(DestinatarioID))
            {
                Parameters.Add("DestinatarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DestinatarioID", DbType.Guid, DestinatarioID));
            }
            if (F.Text.Input.IsNotNull(ContraparteID))
            {
                Parameters.Add("ContraparteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ContraparteID", DbType.Int64, ContraparteID));
            }
            if (F.Text.Input.IsNotNull(TipoDestinatarioID))
            {
                Parameters.Add("TipoDestinatarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoDestinatarioID", DbType.Int16, TipoDestinatarioID));
            }
            if (F.Text.Input.IsNotNull(DigitalizacionID))
            {
                Parameters.Add("DigitalizacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DigitalizacionID", DbType.Int64, DigitalizacionID));
            }
            if (F.Text.Input.IsNotNull(Citatorio))
            {
                Parameters.Add("Citatorio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Citatorio", DbType.String, Citatorio));
            }
            if (F.Text.Input.IsNotNull(Acta))
            {
                Parameters.Add("Acta", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Acta", DbType.String, Acta));
            }
            if (F.Text.Input.IsNotNull(ObservacionActa))
            {
                Parameters.Add("ObservacionActa", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ObservacionActa", DbType.String, ObservacionActa));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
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

        }


        //Update
        public void Prepare(
                       object Accion,
                       //object NotificacionID,
                       object DestinatarioID,
                       object SolicitudID,
                       object Consecutivo,
                       object FechaNotificacion,
                       object Observacion,
                       object NotificadorID,
                       object EstatusNotificacionID,
                       object TipoNotifiaccion,
                       object BuzonID,
                       object TipoDestinatario,
                       object Citatorio,
                       object Acta,
                       object ObservacionActa,
                       object Activo,
                       //object UsuarioCaptura,
                       //object FechaCaptura
                       object UsuarioModifico,
                       object FechaModifico
                       )
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            //if (F.Text.Input.IsNotNull(NotificacionID))
            //{
            //    Parameters.Add("NotificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NotificacionID", DbType.Guid, NotificacionID));
            //}
            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Int64, SolicitudID));
            }
            if (F.Text.Input.IsNotNull(Consecutivo))
            {
                Parameters.Add("Consecutivo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Consecutivo", DbType.Int64, Consecutivo));
            }
            if (F.Text.Input.IsNotNull(FechaNotificacion))
            {
                Parameters.Add("FechaNotificacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaNotificacion", DbType.DateTime, FechaNotificacion));
            }

            if (F.Text.Input.IsNotNull(Observacion))
            {
                Parameters.Add("Observacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Observacion", DbType.String, Observacion));
            }
            if (F.Text.Input.IsNotNull(NotificadorID))
            {
                Parameters.Add("NotificadorID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NotificadorID", DbType.Int64, NotificadorID));
            }
            if (F.Text.Input.IsNotNull(EstatusNotificacionID))
            {
                Parameters.Add("EstatusNotificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusNotificacionID", DbType.Int64, EstatusNotificacionID));
            }
            if (F.Text.Input.IsNotNull(TipoNotifiaccion))
            {
                Parameters.Add("TipoNotifiaccion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoNotifiaccion", DbType.Int16, TipoNotifiaccion));
            }

            if (F.Text.Input.IsNotNull(BuzonID))
            {
                Parameters.Add("BuzonID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BuzonID", DbType.Guid, BuzonID));
            }
            if (F.Text.Input.IsNotNull(DestinatarioID))
            {
                Parameters.Add("DestinatarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DestinatarioID", DbType.Int64, DestinatarioID));
            }
            if (F.Text.Input.IsNotNull(TipoDestinatario))
            {
                Parameters.Add("TipoDestinatario", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoDestinatario", DbType.String, TipoDestinatario));
            }
            if (F.Text.Input.IsNotNull(Citatorio))
            {
                Parameters.Add("Citatorio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Citatorio", DbType.String, Citatorio));
            }
            if (F.Text.Input.IsNotNull(Acta))
            {
                Parameters.Add("Acta", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Acta", DbType.String, Acta));
            }
            if (F.Text.Input.IsNotNull(ObservacionActa))
            {
                Parameters.Add("ObservacionActa", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ObservacionActa", DbType.String, ObservacionActa));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
            //if (F.Text.Input.IsNotNull(UsuarioCaptura))
            //{
            //    Parameters.Add("UsuarioCaptura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioCaptura", DbType.String, UsuarioCaptura));
            //}
            //if (F.Text.Input.IsNotNull(FechaCaptura))
            //{
            //    Parameters.Add("FechaCaptura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaCaptura", DbType.DateTime, FechaCaptura));
            //}
            if (F.Text.Input.IsNotNull(UsuarioModifico))
            {
                Parameters.Add("UsuarioModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioModifico", DbType.String, UsuarioModifico));
            }
            if (F.Text.Input.IsNotNull(FechaModifico))
            {
                Parameters.Add("FechaModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaModifico", DbType.DateTime, FechaModifico));
            }

        }
        //Delete
        public void Prepare(object Accion, object NotificacionID, object Activo, object UsuarioModifico, object FechaModifico)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(NotificacionID))
            {
                Parameters.Add("NotificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NotificacionID", DbType.Int64, NotificacionID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
            if (F.Text.Input.IsNotNull(UsuarioModifico))
            {
                Parameters.Add("UsuarioModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioModifico", DbType.String, UsuarioModifico));
            }
            if (F.Text.Input.IsNotNull(FechaModifico))
            {
                Parameters.Add("FechaModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaModifico", DbType.DateTime, FechaModifico));
            }

        }

    }

}