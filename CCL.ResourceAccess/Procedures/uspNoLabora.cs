using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspNoLabora : spBase
    {
        public uspNoLabora()
        {
            base.Name = "uspNoLabora";
        }

        public void Prepare(object Accion, object NoLaboraID, object ConciliadorID, object Fecha, object Motivo, 
            object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo, object Agenda, object Reagenda)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(NoLaboraID))
            {
                Parameters.Add("NoLaboraID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NoLaboraID", DbType.Int64, NoLaboraID));
            }
            if (F.Text.Input.IsNotNull(ConciliadorID))
            {
                Parameters.Add("ConciliadorID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConciliadorID", DbType.Int16, ConciliadorID));
            }
            if (F.Text.Input.IsNotNull(Fecha))
            {
                Parameters.Add("Fecha", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Fecha", DbType.DateTime, Fecha));
            }
            if (F.Text.Input.IsNotNull(Motivo))
            {
                Parameters.Add("Motivo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Motivo", DbType.String, Motivo));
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
            if (F.Text.Input.IsNotNull(Agenda))
            {
                Parameters.Add("Agenda", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Agenda", DbType.Boolean, Agenda));
            }
            if (F.Text.Input.IsNotNull(Reagenda))
            {
                Parameters.Add("Reagenda", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Reagenda", DbType.Boolean, Reagenda));
            }
        }

        public void Prepare(object Accion, object ConciliadorID, object Fecha, object Motivo,
         object UsuarioModifico, object FechaModifico)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(ConciliadorID))
            {
                Parameters.Add("ConciliadorID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConciliadorID", DbType.Int16, ConciliadorID));
            }
            if (F.Text.Input.IsNotNull(Fecha))
            {
                Parameters.Add("Fecha", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Fecha", DbType.DateTime, Fecha));
            }
            if (F.Text.Input.IsNotNull(Motivo))
            {
                Parameters.Add("Motivo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Motivo", DbType.String, Motivo));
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


        public void Prepare(object Accion, object ConciliadorID, object Fecha, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(ConciliadorID))
            {
                Parameters.Add("ConciliadorID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConciliadorID", DbType.Int16, ConciliadorID));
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


        public void Prepare(object Accion, object NoLaboraID, object ConciliadorID)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(NoLaboraID))
            {
                Parameters.Add("NoLaboraID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NoLaboraID", DbType.Int64, NoLaboraID));
            }
            if (F.Text.Input.IsNotNull(ConciliadorID))
            {
                Parameters.Add("ConciliadorID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConciliadorID", DbType.Int16, ConciliadorID));
            }
        }
    }
}