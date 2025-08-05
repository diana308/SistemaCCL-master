using ResourceAccess.SQL;
using System;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspGiroEmpresa : spBase
    {
        public uspGiroEmpresa()
        {
            base.Name = "uspGiroEmpresa";
        }

        public void Prepare(object Accion, object GiroEmpresaID, object RamaEmpresaID, object Nombre, object EsCompetenciaLocal, object Activo, 
            object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(GiroEmpresaID))
            {
                Parameters.Add("GiroEmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GiroEmpresaID", DbType.Int32, GiroEmpresaID));
            }
            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
            }
            if (F.Text.Input.IsNotNull(EsCompetenciaLocal))
            {
                Parameters.Add("EsCompetenciaLocal", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EsCompetenciaLocal", DbType.Boolean, EsCompetenciaLocal));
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
            if (F.Text.Input.IsNotNull(RamaEmpresaID))
            {
                Parameters.Add("RamaEmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RamaEmpresaID", DbType.Int16, RamaEmpresaID));
            }
        }

        public void Prepare(object Accion, object GiroEmpresaID, object RamaEmpresaID, object Activo, object Nombre, 
            object EsCompetenciaLocal, object UsuarioModifico, object FechaModifico )
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(GiroEmpresaID))
            {
                Parameters.Add("GiroEmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GiroEmpresaID", DbType.Int32, GiroEmpresaID));
            }
            if (F.Text.Input.IsNotNull(RamaEmpresaID))
            {
                Parameters.Add("RamaEmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RamaEmpresaID", DbType.Int16, RamaEmpresaID));
            }
            if (F.Text.Input.IsNotNull(EsCompetenciaLocal))
            {
                Parameters.Add("EsCompetenciaLocal", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EsCompetenciaLocal", DbType.Boolean, EsCompetenciaLocal));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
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
        
        public void Prepare(object Accion, object GiroEmpresaID, object UsuarioModifico, object FechaModifico)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(GiroEmpresaID))
            {
                Parameters.Add("GiroEmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GiroEmpresaID", DbType.Int64, GiroEmpresaID));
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

        public void Prepare(object Accion, object GiroEmpresaID, object RamaEmpresaID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(GiroEmpresaID))
            {
                Parameters.Add("GiroEmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GiroEmpresaID", DbType.Int32, GiroEmpresaID));
            }
            if (F.Text.Input.IsNotNull(RamaEmpresaID))
            {
                Parameters.Add("RamaEmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RamaEmpresaID", DbType.Int16, RamaEmpresaID));
            }

        }

        public void Prepare(object Accion, object GiroEmpresaID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(GiroEmpresaID))
            {
                Parameters.Add("GiroEmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GiroEmpresaID", DbType.Int64, GiroEmpresaID));
            }
        }

    }
}
