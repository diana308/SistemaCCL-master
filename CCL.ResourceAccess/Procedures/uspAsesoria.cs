using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspAsesoria : spBase
    {

        public uspAsesoria()
        {
            base.Name = "uspAsesoria";
        }

        public void Prepare(object Accion, object FechaInicio, object FechaFin, object SedeID, object TipoAsesoriaID,
            object MotivoAsesoriaID, object Tipo, object Activo)
        {
            try
            {
                Parameters.Clear();
                if (F.Text.Input.IsNotNull(Accion))
                {
                    Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
                }

                object ResultID = null;
                Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));


                if (F.Text.Input.IsNotNull(FechaInicio))
                {
                    Parameters.Add("FechaInicio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaInicio", DbType.DateTime, FechaInicio));
                }
                if (F.Text.Input.IsNotNull(FechaFin))
                {
                    Parameters.Add("FechaFin", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaFin", DbType.DateTime, FechaFin));
                }
                if (F.Text.Input.IsNotNull(SedeID))
                {
                    Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
                }
                if (F.Text.Input.IsNotNull(TipoAsesoriaID))
                {
                    Parameters.Add("TipoAsesoriaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoAsesoriaID", DbType.Int16, TipoAsesoriaID));
                }
                if (F.Text.Input.IsNotNull(MotivoAsesoriaID))
                {
                    Parameters.Add("MotivoAsesoriaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MotivoAsesoriaID", DbType.Int16, MotivoAsesoriaID));
                }
                if (F.Text.Input.IsNotNull(Tipo))
                {
                    Parameters.Add("Tipo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Tipo", DbType.Int16, Tipo));
                }
                if (F.Text.Input.IsNotNull(Activo))
                {
                    Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
                }

            }
            catch (Exception ex)
            {

            }
        }


        public void Prepare(object Accion, object AsesoriaID, object TipoAsesoriaID, object MotivoAsesoriaID, object SedeID,
             object Fecha, object RamaEmpresaID, object GiroEmpresaID, object ExcepcionID, object Nombre, object PrimerApellido,
             object SegundoApellido, object GeneroID, object Descripcion, object UsuarioCaptura, object FechaCaptura,
             object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(AsesoriaID))
            {
                Parameters.Add("AsesoriaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AsesoriaID", DbType.Int64, AsesoriaID));
            }

            if (F.Text.Input.IsNotNull(TipoAsesoriaID))
            {
                Parameters.Add("TipoAsesoriaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoAsesoriaID", DbType.Int16, TipoAsesoriaID));
            }

            if (F.Text.Input.IsNotNull(MotivoAsesoriaID))
            {
                Parameters.Add("MotivoAsesoriaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MotivoAsesoriaID", DbType.Int16, MotivoAsesoriaID));
            }
            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }
            if (F.Text.Input.IsNotNull(Fecha))
            {
                Parameters.Add("Fecha", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Fecha", DbType.DateTime, Fecha));
            }
            if (F.Text.Input.IsNotNull(RamaEmpresaID))
            {
                Parameters.Add("RamaEmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RamaEmpresaID", DbType.Int16, RamaEmpresaID));
            }
            if (F.Text.Input.IsNotNull(GiroEmpresaID))
            {
                Parameters.Add("GiroEmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GiroEmpresaID", DbType.Int32, GiroEmpresaID));
            }
            if (F.Text.Input.IsNotNull(ExcepcionID))
            {
                Parameters.Add("ExcepcionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ExcepcionID", DbType.Int16, ExcepcionID));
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

            if (F.Text.Input.IsNotNull(GeneroID))
            {
                Parameters.Add("GeneroID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GeneroID", DbType.Int16, GeneroID));
            }

            if (F.Text.Input.IsNotNull(Descripcion))
            {
                Parameters.Add("Descripcion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Descripcion", DbType.String, Descripcion));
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

        public void Prepare(object Accion, object AsesoriaID, object TipoAsesoriaID, object MotivoAsesoriaID, object SedeID, object Fecha, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(AsesoriaID))
            {
                Parameters.Add("AsesoriaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AsesoriaID", DbType.Int64, AsesoriaID));
            }

            if (F.Text.Input.IsNotNull(TipoAsesoriaID))
            {
                Parameters.Add("TipoAsesoriaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoAsesoriaID", DbType.Int16, TipoAsesoriaID));
            }

            if (F.Text.Input.IsNotNull(MotivoAsesoriaID))
            {
                Parameters.Add("MotivoAsesoriaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MotivoAsesoriaID", DbType.Int16, MotivoAsesoriaID));
            }
            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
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


        public void Prepare(object Accion, object AsesoriaID, object TipoAsesoriaID, object MotivoAsesoriaID, object Fecha, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(AsesoriaID))
            {
                Parameters.Add("AsesoriaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AsesoriaID", DbType.Int64, AsesoriaID));
            }

            if (F.Text.Input.IsNotNull(TipoAsesoriaID))
            {
                Parameters.Add("TipoAsesoriaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoAsesoriaID", DbType.Int16, TipoAsesoriaID));
            }

            if (F.Text.Input.IsNotNull(MotivoAsesoriaID))
            {
                Parameters.Add("MotivoAsesoriaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MotivoAsesoriaID", DbType.Int16, MotivoAsesoriaID));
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

        public void Prepare(object Accion, object AsesoriaID, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(AsesoriaID))
            {
                Parameters.Add("AsesoriaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AsesoriaID", DbType.Int64, AsesoriaID));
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

        public void Prepare(object Accion, object SedeID, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

        }


        public void Prepare(object Accion, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

        }

        public void Prepare(object Accion)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));


        }


    }
}
