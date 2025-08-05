using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspRepresentanteSolicitud : spBase
    {
        public uspRepresentanteSolicitud()
        {
            base.Name = "uspRepresentanteSolicitud";
        }

        public void Prepare(object Accion, object RepresentanteSolicitudID, object RepresentanteID, object SolicitudID, 
            object EmpresaID, object TipoPersonaID, object EsSolicitante, object Activo, object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(RepresentanteSolicitudID))
            {
                Parameters.Add("RepresentanteSolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RepresentanteSolicitudID", DbType.Int64, RepresentanteSolicitudID));
            }

            if (F.Text.Input.IsNotNull(RepresentanteID))
            {
                Parameters.Add("RepresentanteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RepresentanteID", DbType.Int64, RepresentanteID));
            }

            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }
            if (F.Text.Input.IsNotNull(EmpresaID))
            {
                Parameters.Add("EmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EmpresaID", DbType.Guid, EmpresaID));
            }
            if (F.Text.Input.IsNotNull(TipoPersonaID))
            {
                Parameters.Add("TipoPersonaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoPersonaID", DbType.Int16, TipoPersonaID));
            }

            if (F.Text.Input.IsNotNull(EsSolicitante))
            {
                Parameters.Add("EsSolicitante", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EsSolicitante", DbType.Boolean, EsSolicitante));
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



        //Delete logico
        public void Prepare(object Accion, object RepresentanteSolicitudID, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(RepresentanteSolicitudID))
            {
                Parameters.Add("RepresentanteSolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RepresentanteSolicitudID", DbType.Int64, RepresentanteSolicitudID));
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

        public void Prepare(object Accion, object SolicitudID, object EmpresaID, object Activo)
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
            if (F.Text.Input.IsNotNull(EmpresaID))
            {
                Parameters.Add("EmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EmpresaID", DbType.Guid, EmpresaID));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

        }


        //Consulta Catalogo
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

    }
}
