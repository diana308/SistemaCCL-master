using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspUsuario : spBase
    {
        public uspUsuario()
        {
            base.Name = "uspUsuario";
        }

        public void Prepare(object Accion, object UsuarioID, object Correo, object Usr, object Nombre, object PrimerApellido, object SegundoApellido, object Psw, object RolID, object SedeID,
            object Token, object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(UsuarioID))
            {
                Parameters.Add("UsuarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioID", DbType.Int32, UsuarioID));
            }
            if (F.Text.Input.IsNotNull(Correo))
            {
                Parameters.Add("Correo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Correo", DbType.String, Correo));
            }
            if (F.Text.Input.IsNotNull(Usr))
            {
                Parameters.Add("Usr", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Usr", DbType.String, Usr));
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
            if (F.Text.Input.IsNotNull(Psw))
            {
                Parameters.Add("Psw", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Psw", DbType.String, Psw));
            }
            if (F.Text.Input.IsNotNull(RolID))
            {
                Parameters.Add("RolID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RolID", DbType.Int32, RolID));
            }
            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int32, SedeID));
            }

            if (F.Text.Input.IsNotNull(Token))
            {
                Parameters.Add("Token", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Token", DbType.String, Token));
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

        public void Prepare(object Accion, object UsuarioID, object Correo, object Usr, object Nombre, object PrimerApellido, object SegundoApellido, object Psw, object RolID, object SedeID,
             object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(UsuarioID))
            {
                Parameters.Add("UsuarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioID", DbType.Int32, UsuarioID));
            }
            if (F.Text.Input.IsNotNull(Correo))
            {
                Parameters.Add("Correo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Correo", DbType.String, Correo));
            }
            if (F.Text.Input.IsNotNull(Usr))
            {
                Parameters.Add("Usr", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Usr", DbType.String, Usr));
            }
            if (F.Text.Input.IsNotNull(Usr))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
            }
            if (F.Text.Input.IsNotNull(PrimerApellido))
            {
                Parameters.Add("PrimerApellido", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PrimerApellido", DbType.String, PrimerApellido));
            }
            if (F.Text.Input.IsNotNull(Usr))
            {
                Parameters.Add("SegundoApellido", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SegundoApellido", DbType.String, SegundoApellido));
            }
            if (F.Text.Input.IsNotNull(Psw))
            {
                Parameters.Add("Psw", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Psw", DbType.String, Psw));
            }
            if (F.Text.Input.IsNotNull(RolID))
            {
                Parameters.Add("RolID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RolID", DbType.Int32, RolID));
            }
            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int32, SedeID));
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



        public void Prepare(object Accion, object UsuarioID, object Correo, object Usr, object Psw, object SedeID, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
           if (F.Text.Input.IsNotNull(UsuarioID))
            {
                Parameters.Add("UsuarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioID", DbType.Int32, UsuarioID));
            }
            if (F.Text.Input.IsNotNull(Correo))
            {
                Parameters.Add("Correo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Correo", DbType.String, Correo));
            }
            if (F.Text.Input.IsNotNull(Usr))
            {
                Parameters.Add("Usr", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Usr", DbType.String, Usr));
            }
            if (F.Text.Input.IsNotNull(Psw))
            {
                Parameters.Add("Psw", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Psw", DbType.String, Psw));
            }
            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int32, SedeID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

        }


        public void Prepare(object Accion, object UsuarioID, object Correo, object Token, object FechaVigencia)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(UsuarioID))
            {
                Parameters.Add("UsuarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioID", DbType.Int32, UsuarioID));
            }
            if (F.Text.Input.IsNotNull(Correo))
            {
                Parameters.Add("Correo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Correo", DbType.String, Correo));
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


        public void Prepare(object Accion, object SedeID, object RolID, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int32, SedeID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

            if (F.Text.Input.IsNotNull(RolID))
            {
                Parameters.Add("RolID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RolID", DbType.Int32, RolID));
            }

        }

        public void Prepare(object Accion, object UsuarioID, object Correo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(UsuarioID))
            {
                Parameters.Add("UsuarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioID", DbType.Int32, UsuarioID));
            }
            if (F.Text.Input.IsNotNull(Correo))
            {
                Parameters.Add("Correo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Correo", DbType.String, Correo));
            }


        }



        public void Prepare(object Accion, object UsuarioID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
           if (F.Text.Input.IsNotNull(UsuarioID))
            {
                Parameters.Add("UsuarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioID", DbType.Int64, UsuarioID));
            }
        }

    }





}
