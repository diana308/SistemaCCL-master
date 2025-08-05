using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspNoConciliacion : spBase
    {
        public uspNoConciliacion()
        {
            base.Name = "uspNoConciliacion";
        }

        public void Prepare(object Accion)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = "0";
            if (F.Text.Input.IsNotNull(ResultID))
            {
                Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
            }

        }

        public void Prepare(object Accion, object AudienciaID)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = "0";
            if (F.Text.Input.IsNotNull(ResultID))
            {
                Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
            }
            if (F.Text.Input.IsNotNull(AudienciaID))
            {
                Parameters.Add("AudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaID", DbType.Guid, AudienciaID));
            }

        }


        public void Prepare(object Accion,object AudienciaID, object NoConciliacionID, object NumeroCitados,
            object FechaHora, object FechaConflicto, object MotivoNoConciliacionID,
            object AsistenciaID, object ObjetoConciliacionID, object PrescripcionID, object TipoMotivacionID,
            object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo)
        {
            Parameters.Clear();
           
            object ResultID = "0";
            if (F.Text.Input.IsNotNull(ResultID))
            {
                Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
            }
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(AudienciaID))
            {
                Parameters.Add("AudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaID", DbType.Guid, AudienciaID));
            }
            if (F.Text.Input.IsNotNull(NoConciliacionID))
            {
                Parameters.Add("NoConciliacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NoConciliacionID", DbType.Int64, NoConciliacionID));
            }
            if (F.Text.Input.IsNotNull(NumeroCitados))
            {
                Parameters.Add("NumeroCitados", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroCitados", DbType.Int16, NumeroCitados));
            }
            if (F.Text.Input.IsNotNull(FechaHora))
            {
                Parameters.Add("FechaHora", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaHora", DbType.DateTime, FechaHora));
            }
            
            if (F.Text.Input.IsNotNull(FechaConflicto))
            {
                Parameters.Add("FechaConflicto", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaConflicto", DbType.DateTime, FechaConflicto));
            }
            
            if (F.Text.Input.IsNotNull(MotivoNoConciliacionID))
            {
                Parameters.Add("MotivoNoConciliacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MotivoNoConciliacionID", DbType.Int16, MotivoNoConciliacionID));
            }
            
                
            if (F.Text.Input.IsNotNull(AsistenciaID))
            {
                Parameters.Add("AsistenciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AsistenciaID", DbType.Int16, AsistenciaID));
            }
            if (F.Text.Input.IsNotNull(ObjetoConciliacionID))
            {
                Parameters.Add("ObjetoConciliacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ObjetoConciliacionID", DbType.Int16, ObjetoConciliacionID));
            }
            if (F.Text.Input.IsNotNull(PrescripcionID))
            {
                Parameters.Add("PrescripcionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PrescripcionID", DbType.Int16, PrescripcionID));
            }
            
            if (F.Text.Input.IsNotNull(TipoMotivacionID))
            {
                Parameters.Add("TipoMotivacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoMotivacionID", DbType.Int16, TipoMotivacionID));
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


    }
}
