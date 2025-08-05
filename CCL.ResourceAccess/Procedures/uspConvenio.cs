using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspConvenio : spBase
    {
        public uspConvenio()
        {
            base.Name = "uspConvenio";
        }

        public void Prepare(object Accion, object ConvenioID, object TipoConvenioID, object SalarioDiario, object CantidadAPagar,
           object Antiguedad, object AntiguedadMeses, object FechaConvenio, object AudienciaID, object SolicitudID, object TipoIdentificacionId,
           object NumeroIdentificacion, object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(ConvenioID))
            {
                Parameters.Add("ConvenioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConvenioID", DbType.Int64, ConvenioID));
            }

            if (F.Text.Input.IsNotNull(TipoConvenioID))
            {
                Parameters.Add("TipoConvenioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoConvenioID", DbType.Int16, TipoConvenioID));
            }

            if (F.Text.Input.IsNotNull(SalarioDiario))
            {
                Parameters.Add("SalarioDiario", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SalarioDiario", DbType.Decimal, SalarioDiario));
            }
            if (F.Text.Input.IsNotNull(CantidadAPagar))
            {
                Parameters.Add("CantidadAPagar", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CantidadAPagar", DbType.Decimal, CantidadAPagar));
            }
            if (F.Text.Input.IsNotNull(Antiguedad))
            {
                Parameters.Add("Antiguedad", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Antiguedad", DbType.Double, Antiguedad));
            }
            if (F.Text.Input.IsNotNull(AntiguedadMeses))
            {
                Parameters.Add("AntiguedadMeses", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AntiguedadMeses", DbType.Int16, AntiguedadMeses));
            }
            if (F.Text.Input.IsNotNull(FechaConvenio))
            {
                Parameters.Add("FechaConvenio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaConvenio", DbType.DateTime, FechaConvenio));
            }
            if (F.Text.Input.IsNotNull(AudienciaID))
            {
                Parameters.Add("AudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaID", DbType.Guid, AudienciaID));
            }
            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }

            if (F.Text.Input.IsNotNull(TipoIdentificacionId))
            {
                Parameters.Add("TipoIdentificacionId", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoIdentificacionId", DbType.Int16, TipoIdentificacionId));
            }
            if (F.Text.Input.IsNotNull(NumeroIdentificacion))
            {
                Parameters.Add("NumeroIdentificacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroIdentificacion", DbType.String, NumeroIdentificacion));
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

        public void Prepare(object Accion, object ConvenioID, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(ConvenioID))
            {
                Parameters.Add("ConvenioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConvenioID", DbType.Int64, ConvenioID));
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


        public void Prepare(object Accion, object SolicitudID, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

        }


        public void Prepare(object Accion, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

        }

        public void Prepare(object Accion)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));


        }
    }
}
