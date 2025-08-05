using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspPersonaDomicilio : spBase
    {


        public uspPersonaDomicilio()
        {
            base.Name = "uspPersonaDomicilio";
        }

        public void Prepare(object Accion, object PersonaID, object DomicilioID, object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            //if (F.Text.Input.IsNotNull(ResultID))
            //{
            //    Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
            //}
            if (F.Text.Input.IsNotNull(PersonaID))
            {
                Parameters.Add("PersonaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PersonaID", DbType.Guid, PersonaID));
            }
            if (F.Text.Input.IsNotNull(DomicilioID))
            {
                Parameters.Add("DomicilioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DomicilioID", DbType.Int64, DomicilioID));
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


        public void Prepare(object Accion, object PersonaID, object DomicilioID, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            //if (F.Text.Input.IsNotNull(ResultID))
            //{
            //    Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
            //}
            if (F.Text.Input.IsNotNull(PersonaID))
            {
                Parameters.Add("PersonaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PersonaID", DbType.Guid, PersonaID));
            }
            if (F.Text.Input.IsNotNull(DomicilioID))
            {
                Parameters.Add("DomicilioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DomicilioID", DbType.Int64, DomicilioID));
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



        public void Prepare(object Accion, object PersonaID, object DomicilioID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(PersonaID))
            {
                Parameters.Add("PersonaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PersonaID", DbType.Guid, PersonaID));
            }
            if (F.Text.Input.IsNotNull(DomicilioID))
            {
                Parameters.Add("DomicilioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DomicilioID", DbType.Int64, DomicilioID));
            }

        }




    }
}
