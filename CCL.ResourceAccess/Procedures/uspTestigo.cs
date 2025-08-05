using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspTestigo : spBase
    {
        public uspTestigo()
        {
            base.Name = "uspTestigo";
        }

        //Get
        public void Prepare(object Accion, object TestigoID, object RatificacionID)
        {
            Parameters.Clear();
            object TestID = 0;
            Parameters.Add("TestID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TestID", DbType.Int64, TestID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(TestigoID))
            {
                Parameters.Add("TestigoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TestigoID", DbType.Int64, TestigoID));
            }
            if (F.Text.Input.IsNotNull(RatificacionID))
            {
                Parameters.Add("RatificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatificacionID", DbType.Guid, RatificacionID));
            }
        }

        //Insert
        public void Prepare(object Accion, object TestigoID, object RatificacionID, object DigitalizacionID, object Nombre, object PrimerApellido,
            object SegundoApellido, object Activo, object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico)
        {
            Parameters.Clear();
            object TestID = 0;
            Parameters.Add("TestID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TestID", DbType.Int64, TestID, ParameterDirection.InputOutput));
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(TestigoID))
            {
                Parameters.Add("TestigoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TestigoID", DbType.Int64, TestigoID));
            }
            if (F.Text.Input.IsNotNull(RatificacionID))
            {
                Parameters.Add("RatificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatificacionID", DbType.Guid, RatificacionID));
            }
            if (F.Text.Input.IsNotNull(DigitalizacionID))
            {
                Parameters.Add("DigitalizacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DigitalizacionID", DbType.Int64, DigitalizacionID));
            }
            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
            }
            if (F.Text.Input.IsNotNull(PrimerApellido))
            {
                Parameters.Add("PrimerApellido", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PrimerApellido", DbType.String, PrimerApellido));
            }
            if (F.Text.Input.IsNotNull(SegundoApellido))
            {
                Parameters.Add("SegundoApellido", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SegundoApellido", DbType.String, SegundoApellido));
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

        //Update
        public void Prepare(object Accion, object TestigoID, object RatificacionID, object DigitalizacionID, object Nombre, object PrimerApellido,
            object SegundoApellido, object UsuarioModifico, object FechaModifico)
        {
            Parameters.Clear();
            object TestID = 0;
            Parameters.Add("TestID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TestID", DbType.Int64, TestID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(TestigoID))
            {
                Parameters.Add("TestigoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TestigoID", DbType.Int64, TestigoID));
            }
            if (F.Text.Input.IsNotNull(RatificacionID))
            {
                Parameters.Add("RatificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatificacionID", DbType.Guid, RatificacionID));
            }
            if (F.Text.Input.IsNotNull(DigitalizacionID))
            {
                Parameters.Add("DigitalizacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DigitalizacionID", DbType.Int64, DigitalizacionID));
            }
            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
            }
            if (F.Text.Input.IsNotNull(PrimerApellido))
            {
                Parameters.Add("PrimerApellido", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PrimerApellido", DbType.String, PrimerApellido));
            }
            if (F.Text.Input.IsNotNull(SegundoApellido))
            {
                Parameters.Add("SegundoApellido", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SegundoApellido", DbType.String, SegundoApellido));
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
        public void Prepare(object Accion, object TestigoID, object UsuarioModifico, object FechaModifico)
        {
            Parameters.Clear();
            object TestID = 0;
            Parameters.Add("TestID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TestID", DbType.Int64, TestID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(TestigoID))
            {
                Parameters.Add("TestigoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TestigoID", DbType.Int64, TestigoID));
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
