using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspDiaInhabil : spBase
    {

        public uspDiaInhabil()
        {
            base.Name = "uspDiaInhabil";
        }


        public void Prepare(object Accion, object SedeID, object Fecha, object Observaciones, object Activo,
            object UsuarioCaptura, object FechaCaptura,
            object UsuarioModifico, object FechaModifico, object EsParcialXConciliador)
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
            if (F.Text.Input.IsNotNull(Fecha))
            {
                Parameters.Add("Fecha", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Fecha", DbType.DateTime, Fecha));
            }
            if (F.Text.Input.IsNotNull(Observaciones))
            {
                Parameters.Add("Observaciones", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Observaciones", DbType.String, Observaciones));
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
            if (F.Text.Input.IsNotNull(EsParcialXConciliador))
            {
                Parameters.Add("EsParcialXConciliador", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EsParcialXConciliador", DbType.Boolean, EsParcialXConciliador));
            }
        }

        public void Prepare(object Accion, object SedeID, object Fecha, object UsuarioModifico, object FechaModifico)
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
            if (F.Text.Input.IsNotNull(Fecha))
            {
                Parameters.Add("Fecha", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Fecha", DbType.DateTime, Fecha));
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

        public void Prepare(object Accion, object SedeID, object Fecha, object Activo)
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
            if (F.Text.Input.IsNotNull(Fecha))
            {
                Parameters.Add("Fecha", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Fecha", DbType.DateTime, Fecha));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

        }


        public void Prepare(object Accion, object SedeID, object Anio)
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
            if (F.Text.Input.IsNotNull(Anio))
            {
                Parameters.Add("Anio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Anio", DbType.Int32, Anio));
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