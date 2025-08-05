using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspPagoDiferido : spBase
    {
        public uspPagoDiferido()
        {
            base.Name = "uspPagoDiferido";
        }

        //Get
        public void Prepare(object Accion, object PagoDiferidoID, object RatificacionID)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(PagoDiferidoID))
            {
                Parameters.Add("PagoDiferidoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PagoDiferidoID", DbType.Int64, PagoDiferidoID));
            }
            if (F.Text.Input.IsNotNull(RatificacionID))
            {
                Parameters.Add("RatificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatificacionID", DbType.Guid, RatificacionID));
            }
        }

        //Insert
        public void Prepare(object Accion, object PagoDiferidoID, object RatificacionID, object Numero, object FechaPago,
            object Monto, object Activo, object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Detalle)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(PagoDiferidoID))
            {
                Parameters.Add("PagoDiferidoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PagoDiferidoID", DbType.Int64, PagoDiferidoID));
            }
            if (F.Text.Input.IsNotNull(RatificacionID))
            {
                Parameters.Add("RatificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatificacionID", DbType.Guid, RatificacionID));
            }
            if (F.Text.Input.IsNotNull(Numero))
            {
                Parameters.Add("Numero", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Numero", DbType.Int16, Numero));
            }
            if (F.Text.Input.IsNotNull(FechaPago))
            {
                Parameters.Add("FechaPago", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaPago", DbType.DateTime, FechaPago));
            }
            if (F.Text.Input.IsNotNull(Monto))
            {
                Parameters.Add("Monto", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Monto", DbType.Double, Monto));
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
            if (F.Text.Input.IsNotNull(Detalle))
            {
                Parameters.Add("Detalle", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Detalle", DbType.String, Detalle));
            }
        }

        //Update
        public void Prepare(object Accion, object RatificacionID, object Numero, object FechaPago,
            object Monto, object UsuarioModifico, object FechaModifico)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(RatificacionID))
            {
                Parameters.Add("RatificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatificacionID", DbType.Guid, RatificacionID));
            }
            if (F.Text.Input.IsNotNull(Numero))
            {
                Parameters.Add("Numero", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Numero", DbType.Int16, Numero));
            }
            if (F.Text.Input.IsNotNull(FechaPago))
            {
                Parameters.Add("FechaPago", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaPago", DbType.DateTime, FechaPago));
            }
            if (F.Text.Input.IsNotNull(Monto))
            {
                Parameters.Add("Monto", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Monto", DbType.Double, Monto));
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

        //Delete
        public void Prepare(object Accion, object PagoDiferidoID, object UsuarioModifico, object FechaModifico)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(PagoDiferidoID))
            {
                Parameters.Add("PagoDiferidoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PagoDiferidoID", DbType.Int64, PagoDiferidoID));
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
