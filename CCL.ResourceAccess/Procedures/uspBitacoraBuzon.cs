using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspBitacoraBuzon : spBase
    {
        public uspBitacoraBuzon()
        {
            base.Name = "uspBitacoraBuzon";
        }

        public void Prepare(object Accion, object BuzonID, object BitacoraBuzonID, object FechaIngreso, 
            object PaginaVisitada, object NotificacionID, object Activo)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            
            if (F.Text.Input.IsNotNull(BuzonID))
            {
                Parameters.Add("BuzonID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BuzonID", DbType.Guid, BuzonID));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
            

            if (F.Text.Input.IsNotNull(BitacoraBuzonID))
            {
                Parameters.Add("@BitacoraBuzonID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BitacoraBuzonID", DbType.Int64, BitacoraBuzonID));
            }

            if (F.Text.Input.IsNotNull(FechaIngreso))
            {
                Parameters.Add("FechaIngreso", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaIngreso", DbType.DateTime, FechaIngreso));
            }

            if (F.Text.Input.IsNotNull(NotificacionID))
            {
                Parameters.Add("NotificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NotificacionID", DbType.Guid, NotificacionID));
            }

            if (F.Text.Input.IsNotNull(PaginaVisitada))
            {
                Parameters.Add("PaginaVisitada", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PaginaVisitada", DbType.String, PaginaVisitada));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Boolean, Activo));
            }


        }


        public void Prepare(object Accion, object BuzonID, object Usuario, object FechaIngreso,
            object NotificacionID, object Activo)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            if (F.Text.Input.IsNotNull(BuzonID))
            {
                Parameters.Add("BuzonID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BuzonID", DbType.Guid, BuzonID));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));



            if (F.Text.Input.IsNotNull(Usuario))
            {
                Parameters.Add("Usuario", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Usuario", DbType.String, Usuario));
            }


            if (F.Text.Input.IsNotNull(FechaIngreso))
            {
                Parameters.Add("FechaIngreso", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaIngreso", DbType.DateTime, FechaIngreso));
            }

            if (F.Text.Input.IsNotNull(NotificacionID))
            {
                Parameters.Add("NotificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NotificacionID", DbType.Guid, NotificacionID));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Boolean, Activo));
            }


        }

        public void Prepare(object Accion, object BuzonID, object Usuario, object NotificacionID, 
            object Activo)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            if (F.Text.Input.IsNotNull(BuzonID))
            {
                Parameters.Add("BuzonID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BuzonID", DbType.Guid, BuzonID));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));



            if (F.Text.Input.IsNotNull(Usuario))
            {
                Parameters.Add("Usuario", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Usuario", DbType.String, Usuario));
            }



            if (F.Text.Input.IsNotNull(NotificacionID))
            {
                Parameters.Add("NotificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NotificacionID", DbType.Guid, NotificacionID));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Boolean, Activo));
            }


        }


        public void Prepare(object Accion, object BitacoraBuzonID)
        {            

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            if (F.Text.Input.IsNotNull(BitacoraBuzonID))
            {
                Parameters.Add("BitacoraBuzonID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BitacoraBuzonID", DbType.Int64, BitacoraBuzonID));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));



        }

        //@Usuario VARCHAR(100) = NULL

    }
}
