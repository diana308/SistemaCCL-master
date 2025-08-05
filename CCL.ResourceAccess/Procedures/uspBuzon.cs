using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspBuzon : spBase
    {
        public uspBuzon()
        {
            base.Name = "uspBuzon";
        }

        public void Prepare(object Accion, object BuzonID, object PropietarioID, object TipoPersonaID, object Usuario, object Contrasena, object UsuarioID,
            object Observaciones, object FechaCreacion, object Activo, object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico)
        {
            object ResultID = null;

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(BuzonID))
            {
                Parameters.Add("BuzonID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BuzonID", DbType.Guid, BuzonID));
            }
            if (F.Text.Input.IsNotNull(PropietarioID))
            {
                Parameters.Add("PropietarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PropietarioID", DbType.Guid, PropietarioID));
            }
            if (F.Text.Input.IsNotNull(TipoPersonaID))
            {
                Parameters.Add("TipoPersonaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoPersonaID", DbType.Int64, TipoPersonaID));
            }
            if (F.Text.Input.IsNotNull(Usuario))
            {
                Parameters.Add("Usuario", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Usuario", DbType.String, Usuario));
            }
            if (F.Text.Input.IsNotNull(Contrasena))
            {
                Parameters.Add("Contrasena", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Contrasena", DbType.String, Contrasena));
            }
            if (F.Text.Input.IsNotNull(UsuarioID))
            {
                Parameters.Add("UsuarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioID", DbType.Int64, UsuarioID));
            }
            if (F.Text.Input.IsNotNull(Observaciones))
            {
                Parameters.Add("Observaciones", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Observaciones", DbType.String, Observaciones));
            }
            if (F.Text.Input.IsNotNull(FechaCreacion))
            {
                Parameters.Add("FechaCreacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaCreacion", DbType.DateTime, FechaCreacion));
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

        public void Prepare(int Accion, object UsuarioID)
        {
            object ResultID = null;
            Parameters.Clear();
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(UsuarioID))
            {
                Parameters.Add("UsuarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioID", DbType.Guid, UsuarioID));
            }

        }

        public void Prepare(object Accion, object BuzonID, object Usuario, object Contrasena, object UsuarioID, object Observaciones, object Activo, object UsuarioModifico, object FechaModifico, object DigitalizacionID)
        {
            object ResultID = null;
            Parameters.Clear();
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(BuzonID))
            {
                Parameters.Add("BuzonID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BuzonID", DbType.Guid, BuzonID));
            }
            if (F.Text.Input.IsNotNull(Usuario))
            {
                Parameters.Add("Usuario", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Usuario", DbType.String, Usuario));
            }
            if (F.Text.Input.IsNotNull(Contrasena))
            {
                Parameters.Add("Contrasena", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Contrasena", DbType.String, Contrasena));
            }
            if (F.Text.Input.IsNotNull(UsuarioID))
            {
                Parameters.Add("UsuarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioID", DbType.Int64, UsuarioID));
            }
            if (F.Text.Input.IsNotNull(Observaciones))
            {
                Parameters.Add("Observaciones", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Observaciones", DbType.String, Observaciones));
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
            if (F.Text.Input.IsNotNull(DigitalizacionID))
            {
                Parameters.Add("DigitalizacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DigitalizacionID", DbType.Int64, DigitalizacionID));
            }

        }


        public void Prepare(object Accion, object BuzonID, object UsuarioModifico, object FechaModifico)
        {
            object ResultID = null;
            Parameters.Clear();
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(BuzonID))
            {
                Parameters.Add("BuzonID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BuzonID", DbType.Guid, BuzonID));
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

        public void Prepare(int Accion, object PropietarioID, object TipoPersonaID, string Usuario, string Contrasena, object UsuarioID)
        {
            object ResultID = null;
            Parameters.Clear();
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(PropietarioID))
            {
                Parameters.Add("PropietarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PropietarioID", DbType.Guid, PropietarioID));
            }
            if (F.Text.Input.IsNotNull(TipoPersonaID))
            {
                Parameters.Add("TipoPersonaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoPersonaID", DbType.Int64, TipoPersonaID));
            }
            if (F.Text.Input.IsNotNull(Usuario))
            {
                Parameters.Add("Usuario", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Usuario", DbType.String, Usuario));
            }
            if (F.Text.Input.IsNotNull(Contrasena))
            {
                Parameters.Add("Contrasena", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Contrasena", DbType.String, Contrasena));
            }
            if (F.Text.Input.IsNotNull(UsuarioID))
            {
                Parameters.Add("UsuarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioID", DbType.Int64, UsuarioID));
            }
        }

        public void Prepare(object Accion, object PropietarioID, object Usuario)
        {
            object ResultID = null;
            Parameters.Clear();
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(PropietarioID))
            {
                Parameters.Add("PropietarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PropietarioID", DbType.Guid, PropietarioID));
            }
            if (F.Text.Input.IsNotNull(Usuario))
            {
                Parameters.Add("Usuario", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Usuario", DbType.String, Usuario));
            }


        }

        public void Prepare(object Accion, object BuzonID, object Usuario, object Token, object FechaVigencia)
        {
            object ResultID = null;
            Parameters.Clear();
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(BuzonID))
            {
                Parameters.Add("BuzonID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BuzonID", DbType.Guid, BuzonID));
            }
            if (F.Text.Input.IsNotNull(Usuario))
            {
                Parameters.Add("Usuario", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Usuario", DbType.String, Usuario));
            }
            if (F.Text.Input.IsNotNull(Token))
            {
                Parameters.Add("Token", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Token", DbType.String, Token));
            }

            if (F.Text.Input.IsNotNull(FechaVigencia))
            {
                Parameters.Add("FechaVigencia", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaVigencia", DbType.DateTime, FechaVigencia));
            }
        }

        public void Prepare(object Accion, object BuzonID, object Token, object FechaVigencia, object UsuarioModifico, object FechaModifico)
        {
            object ResultID = null;
            Parameters.Clear();
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(BuzonID))
            {
                Parameters.Add("BuzonID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BuzonID", DbType.Guid, BuzonID));
            }
            if (F.Text.Input.IsNotNull(Token))
            {
                Parameters.Add("Token", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Token", DbType.String, Token));
            }

            if (F.Text.Input.IsNotNull(FechaVigencia))
            {
                Parameters.Add("FechaVigencia", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaVigencia", DbType.DateTime, FechaVigencia));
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

        //UpdateContrasena
        public void Prepare(object Accion, object BuzonID, object Usuario, object Contrasena, object UsuarioModifico, object FechaModifico, object Token, object FechaVigencia, object CambioContrasena )
        {
            object ResultID = null;
            Parameters.Clear();
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(BuzonID))
            {
                Parameters.Add("BuzonID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BuzonID", DbType.Guid, BuzonID));
            }
            if (F.Text.Input.IsNotNull(Usuario))
            {
                Parameters.Add("Usuario", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Usuario", DbType.String, Usuario));
            }
            if (F.Text.Input.IsNotNull(Contrasena))
            {
                Parameters.Add("Contrasena", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Contrasena", DbType.String, Contrasena));
            }
            if (F.Text.Input.IsNotNull(UsuarioModifico))
            {
                Parameters.Add("UsuarioModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioModifico", DbType.String, UsuarioModifico));
            }
            if (F.Text.Input.IsNotNull(FechaModifico))
            {
                Parameters.Add("FechaModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaModifico", DbType.DateTime, FechaModifico));
            }
            if (F.Text.Input.IsNotNull(Token))
            {
                Parameters.Add("Token", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Token", DbType.String, Token));
            }
            if (F.Text.Input.IsNotNull(FechaVigencia))
            {
                Parameters.Add("FechaVigencia", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaVigencia", DbType.DateTime, FechaVigencia));
            }
            if (F.Text.Input.IsNotNull(CambioContrasena))
            {
                Parameters.Add("CambioContrasena", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CambioContrasena", DbType.Boolean, CambioContrasena));
            }


        }

    }

}