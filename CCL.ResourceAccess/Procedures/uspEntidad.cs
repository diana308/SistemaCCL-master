using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspEntidad : spBase
    {
        public uspEntidad()
        {
            base.Name = "uspEntidad";
        }

        public void Prepare(object Accion, object EntidadID, object Nombre)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(EntidadID))
            {
                Parameters.Add("EntidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EntidadID", DbType.String, EntidadID));
            }
            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
            }
        }


        public void Prepare(object Accion, object EntidadID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(EntidadID))
            {
                Parameters.Add("EntidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EntidadID", DbType.String, EntidadID));
            }
        }


        public void Prepare(object Accion, object EntidadID, object Nombre, object Abreviatura, object CabID, object Capital, 
            object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico,
           object Activo, object VersionRegistro, object EstatusRegistro)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }            
            if (F.Text.Input.IsNotNull(EntidadID))
            {
                Parameters.Add("EntidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EntidadID", DbType.String, EntidadID));
            }
            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
            }
            if (F.Text.Input.IsNotNull(Abreviatura))
            {
                Parameters.Add("Abreviatura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Abreviatura", DbType.String, Abreviatura));
            }
            if (F.Text.Input.IsNotNull(CabID))
            {
                Parameters.Add("CabID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CabID", DbType.String, CabID));
            }
            if (F.Text.Input.IsNotNull(Capital))
            {
                Parameters.Add("Capital", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Capital", DbType.String, Capital));
            }
         
            if (F.Text.Input.IsNotNull(VersionRegistro))
            {
                Parameters.Add("VersionRegistro", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@VersionRegistro", DbType.Int16, VersionRegistro));
            }
            if (F.Text.Input.IsNotNull(EstatusRegistro))
            {
                Parameters.Add("EstatusRegistro", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusRegistro", DbType.Boolean, EstatusRegistro));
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




    }
}
