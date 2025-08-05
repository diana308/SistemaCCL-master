using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspParametro : spBase
    {
        public uspParametro()
        {
            base.Name = "uspParametro";
        }

        public void Prepare(object Accion, object CitaSePresentanAmbos, object CitaNormal, object Multa,
            object RangoCita, object HoraInicio, object HoraFin, object SedeID,
           object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            if (F.Text.Input.IsNotNull(CitaSePresentanAmbos))
            {
                Parameters.Add("CitaSePresentanAmbos", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CitaSePresentanAmbos", DbType.Int16, CitaSePresentanAmbos));
            }

            if (F.Text.Input.IsNotNull(CitaNormal))
            {
                Parameters.Add("CitaNormal", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CitaNormal", DbType.Int16, CitaNormal));
            }


            if (F.Text.Input.IsNotNull(Multa))
            {
                Parameters.Add("Multa", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Multa", DbType.Int16, Multa));
            }

            if (F.Text.Input.IsNotNull(RangoCita))
            {
                Parameters.Add("RangoCita", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RangoCita", DbType.Time, RangoCita));
            }

            if (F.Text.Input.IsNotNull(HoraInicio))
            {
                Parameters.Add("HoraInicio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@HoraInicio", DbType.Time, HoraInicio));
            }

            if (F.Text.Input.IsNotNull(HoraFin))
            {
                Parameters.Add("HoraFin", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@HoraFin", DbType.Time, HoraFin));
            }

            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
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

        }


        public void Prepare(object Accion, object SedeID)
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

        }

        public void Prepare(object Accion)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }


        }

    }
}
