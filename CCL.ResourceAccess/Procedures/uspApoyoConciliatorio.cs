using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspApoyoConciliatorio : spBase
    {
        public uspApoyoConciliatorio()
        {
            base.Name = "uspApoyoConciliatorio";
        }
        public void Prepare(object Accion, object ApoyoConciliatorioID, object Activo, object UsuarioModifico, object FechaModifico)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
            if (F.Text.Input.IsNotNull(ApoyoConciliatorioID))
            {
                Parameters.Add("ApoyoConciliatorioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ApoyoConciliatorioID", DbType.Int64, ApoyoConciliatorioID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.String, Activo));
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
        public void Prepare(object Accion, object ApoyoConciliatorioID, object OrganismoSolicitante, object FechaInicio,
            object FechaFin, object Lugar, object SedeID,  object Conciliador, object HuboAcuerdo, object Acuerdo, object Activo, object UsuarioCaptura,
            object FechaCaptura, object UsuarioModifico, object FechaModifico)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
            if (F.Text.Input.IsNotNull(ApoyoConciliatorioID))
            {
                Parameters.Add("ApoyoConciliatorioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ApoyoConciliatorioID", DbType.Int64, ApoyoConciliatorioID));
            }
            if (F.Text.Input.IsNotNull(OrganismoSolicitante))
            {
                Parameters.Add("OrganismoSolicitante", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@OrganismoSolicitante", DbType.String, OrganismoSolicitante));
            }
            if (F.Text.Input.IsNotNull(FechaInicio))
            {
                Parameters.Add("FechaInicio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaInicio", DbType.DateTime, FechaInicio));
            }
            if (F.Text.Input.IsNotNull(FechaFin))
            {
                Parameters.Add("FechaFin", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaFin", DbType.DateTime, FechaFin));
            }
            if (F.Text.Input.IsNotNull(Lugar))
            {
                Parameters.Add("Lugar", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Lugar", DbType.String, Lugar));
            }
            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }
            if (F.Text.Input.IsNotNull(Conciliador))
            {
                Parameters.Add("Conciliador", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Conciliador", DbType.String, Conciliador));
            }
            if (F.Text.Input.IsNotNull(HuboAcuerdo))
            {
                Parameters.Add("HuboAcuerdo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@HuboAcuerdo", DbType.Boolean, HuboAcuerdo));
            }
            if (F.Text.Input.IsNotNull(Acuerdo))
            {
                Parameters.Add("Acuerdo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Acuerdo", DbType.String, Acuerdo));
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

    }
}
