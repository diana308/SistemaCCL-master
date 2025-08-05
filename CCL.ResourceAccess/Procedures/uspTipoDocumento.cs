using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspTipoDocumento : spBase
    {
        public uspTipoDocumento()
        {
            base.Name = "uspTipoDocumento";
        }

        public void Prepare(object Accion, object TipoDocumentoID, object Nombre, 
            object Abreviatura, object Observacion, object GeneradoSistema, object SCL,
            object CompartirPJ, object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(TipoDocumentoID))
            {
                Parameters.Add("TipoDocumentoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoDocumentoID", DbType.Int16, TipoDocumentoID));
            }
            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
            }
            if (F.Text.Input.IsNotNull(Abreviatura))
            {
                Parameters.Add("Abreviatura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Abreviatura", DbType.String, Abreviatura));
            }
            if (F.Text.Input.IsNotNull(Observacion))
            {
                Parameters.Add("Observacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Observacion", DbType.String, Observacion));
            }
            if (F.Text.Input.IsNotNull(GeneradoSistema))
            {
                Parameters.Add("GeneradoSistema", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GeneradoSistema", DbType.Int16, GeneradoSistema));
            }
            if (F.Text.Input.IsNotNull(SCL))
            {
                Parameters.Add("SCL", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SCL", DbType.Int16, SCL));
            }
            if (F.Text.Input.IsNotNull(CompartirPJ))
            {
                Parameters.Add("CompartirPJ", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CompartirPJ", DbType.Int16, CompartirPJ));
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

        public void Prepare(object Accion, object TipoDocumentoID, object INC, object UsuarioModifico,
            object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(TipoDocumentoID))
            {
                Parameters.Add("TipoDocumentoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoDocumentoID", DbType.Int16, TipoDocumentoID));
            }

            if (F.Text.Input.IsNotNull(INC))
            {
                Parameters.Add("INC", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@INC", DbType.Boolean, INC));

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


        public void Prepare(object Accion, object TipoDocumentoID, object UsuarioModifico, 
            object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(TipoDocumentoID))
            {
                Parameters.Add("TipoDocumentoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoDocumentoID", DbType.Int16, TipoDocumentoID));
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

        public void Prepare(object Accion, object TipoDocumentoID, object Abreviatura)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(TipoDocumentoID))
            {
                Parameters.Add("TipoDocumentoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoDocumentoID", DbType.Int16, TipoDocumentoID));
            }

            if (F.Text.Input.IsNotNull(Abreviatura))
            {
                Parameters.Add("Abreviatura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Abreviatura", DbType.String, Abreviatura));
            }
        }

        public void Prepare(object Accion, object TipoDocumentoID, object SCL, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(TipoDocumentoID))
            {
                Parameters.Add("TipoDocumentoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoDocumentoID", DbType.Int16, TipoDocumentoID));
            }

            if (F.Text.Input.IsNotNull(SCL))
            {
                Parameters.Add("SCL", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SCL", DbType.Int16, SCL));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }


        public void Prepare(object Accion, object TipoDocumentoID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(TipoDocumentoID))
            {
                Parameters.Add("TipoDocumentoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoDocumentoID", DbType.Int16, TipoDocumentoID));
            }
        }


    }
}
