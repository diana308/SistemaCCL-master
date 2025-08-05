using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspEstatusAudiencia : spBase
    {
        public uspEstatusAudiencia()
        {
            base.Name = "uspEstatusAudiencia";
        }

        public void Prepare(object Accion, object EstatusAudienciaID, object Nombre, object Listar, object Activo,
            object UsuarioCaptura, object FechaCaptura,
            object UsuarioModifico, object FechaModifico)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(EstatusAudienciaID))
            {
                Parameters.Add("EstatusAudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusAudienciaID", DbType.Int64, EstatusAudienciaID));
            }
            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
            }
            if (F.Text.Input.IsNotNull(Listar))
            {
                Parameters.Add("Listar", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Listar", DbType.Boolean, Listar));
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

        public void Prepare(object Accion, object EstatusAudienciaID, object Listar)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(EstatusAudienciaID))
            {
                Parameters.Add("EstatusAudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusAudienciaID", DbType.Int64, EstatusAudienciaID));
            }

            if (F.Text.Input.IsNotNull(Listar))
            {
                Parameters.Add("Listar", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Listar", DbType.Boolean, Listar));
            }
        }


        public void Prepare(object Accion, object EstatusAudienciaID)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(EstatusAudienciaID))
            {
                Parameters.Add("EstatusAudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusAudienciaID", DbType.Int64, EstatusAudienciaID));
            }
        }


    }
}
