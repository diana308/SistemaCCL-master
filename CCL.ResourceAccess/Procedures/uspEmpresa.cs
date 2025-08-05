using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspEmpresa : spBase
    {
        //uspEmpresa
        public uspEmpresa()
        {
            base.Name = "uspEmpresa";
        }

        public void Prepare(object Accion, object EmpresaID, object RFC, object RazonSocial, object NombreComercial, object RegimenJuridicoID, object UsuarioID,
            object RamaID, object GiroID, object Correo, object Telefono,
           object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo)
        {


            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(EmpresaID))
            {
                Parameters.Add("EmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EmpresaID", DbType.Guid, EmpresaID));
            }

            if (F.Text.Input.IsNotNull(RFC))
            {
                Parameters.Add("RFC", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RFC", DbType.String, RFC));
            }
            if (F.Text.Input.IsNotNull(RazonSocial))
            {
                Parameters.Add("RazonSocial", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RazonSocial", DbType.String, RazonSocial));
            }
            if (F.Text.Input.IsNotNull(NombreComercial))
            {
                Parameters.Add("NombreComercial", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NombreComercial", DbType.String, NombreComercial));
            }
            if (F.Text.Input.IsNotNull(RegimenJuridicoID))
            {
                Parameters.Add("RegimenJuridicoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RegimenJuridicoID", DbType.Int16, RegimenJuridicoID));
            }
            if (F.Text.Input.IsNotNull(UsuarioID))
            {
                Parameters.Add("UsuarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioID", DbType.Int64, UsuarioID));
            }
            if (F.Text.Input.IsNotNull(RamaID))
            {
                Parameters.Add("RamaID ", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RamaID ", DbType.Int16, RamaID));
            }
            if (F.Text.Input.IsNotNull(GiroID))
            {
                Parameters.Add("GiroID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GiroID", DbType.Int32, GiroID));
            }

            if (F.Text.Input.IsNotNull(Correo))
            {
                Parameters.Add("Correo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Correo", DbType.String, Correo));
            }

            if (F.Text.Input.IsNotNull(Telefono))
            {
                Parameters.Add("Telefono", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Telefono", DbType.String, Telefono));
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



        public void Prepare(object Accion, object RFC, object RazonSocial, object NombreComercial)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(RFC))
            {
                Parameters.Add("RFC", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RFC", DbType.String, RFC));
            }

            if (F.Text.Input.IsNotNull(RazonSocial))
            {
                Parameters.Add("RazonSocial", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RazonSocial", DbType.String, RazonSocial));
            }
            if (F.Text.Input.IsNotNull(NombreComercial))
            {
                Parameters.Add("NombreComercial", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NombreComercial", DbType.String, NombreComercial));
            }

        }


        public void Prepare(object Accion, object EmpresaID, object RFC)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(EmpresaID))
            {
                Parameters.Add("EmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EmpresaID", DbType.Guid, EmpresaID));
            }
            if (F.Text.Input.IsNotNull(RFC))
            {
                Parameters.Add("RFC", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RFC", DbType.String, RFC));
            }
        }


        public void Prepare(object Accion, object EmpresaID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(EmpresaID))
            {
                Parameters.Add("EmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EmpresaID", DbType.Guid, EmpresaID));
            }
        }



    }
}
