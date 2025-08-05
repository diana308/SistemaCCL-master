using CCL.BusinessEntities;
using System;
using System.Threading.Tasks;

namespace SistemaCCL.Helpers
{
    public static class NotificacionHelper
    {
        public static async Task<Notificacion> AsignarEstatusNotificacion(Notificacion Noti, DateTime FechaMod, string UsuModifico, Int16 Estatus, Int16 Activo)
        {
            Noti.UsuarioModifico = UsuModifico;
            Noti.FechaModifico = FechaMod;
            Noti.Activo = Activo;
            Noti.EstatusNotificacion = Noti.EstatusNotificacion != null ? Noti.EstatusNotificacion : new EstatusNotificacion();
            Noti.EstatusNotificacion.EstatusNotificacionID = Estatus;
            Noti.EstatusNotificacionID = Estatus;

            return Noti;
        }

    }
}
