using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    //uspRepresentante
    public class uspRepresentante : spBase
    {
        public uspRepresentante()
        {
            base.Name = "uspRepresentante";
        }

        //Guardar un Representante
        public void Prepare(object Accion, object RepresentanteID, object Nombre, object PrimerApellido, object SegundoApellido,
            object PersonalidadID, object SedeID, object EmpresaID,
            object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo, object TipoIdentificacionID, object NumeroIdentificacion, object Observacion)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(RepresentanteID))
            {
                Parameters.Add("RepresentanteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RepresentanteID", DbType.Int64, RepresentanteID));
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

            if (F.Text.Input.IsNotNull(PersonalidadID))
            {
                Parameters.Add("PersonalidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PersonalidadID", DbType.Int16, PersonalidadID));
            }
            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }
            if (F.Text.Input.IsNotNull(EmpresaID))
            {
                Parameters.Add("EmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EmpresaID", DbType.Guid, EmpresaID));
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
            if (F.Text.Input.IsNotNull(TipoIdentificacionID))
            {
                Parameters.Add("TipoIdentificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoIdentificacionID", DbType.Int64, TipoIdentificacionID));
            }
            if (F.Text.Input.IsNotNull(NumeroIdentificacion))
            {
                Parameters.Add("NumeroIdentificacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroIdentificacion", DbType.String, NumeroIdentificacion));
            }
            if (F.Text.Input.IsNotNull(Observacion))
            {
                Parameters.Add("Observacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Observacion", DbType.String, Observacion));
            }

        }


        public void Prepare(object Accion, object SedeID, object EmpresaID, object Activo, object UsuarioModifico, object FechaModifico)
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
            if (F.Text.Input.IsNotNull(EmpresaID))
            {
                Parameters.Add("EmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EmpresaID", DbType.Guid, EmpresaID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
            if (F.Text.Input.IsNotNull(UsuarioModifico))
            {
                Parameters.Add("UsuarioModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioModifico", DbType.String, UsuarioModifico));
            }

            if (F.Text.Input.IsNotNull(FechaModifico))
            {
                Parameters.Add("FechaModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaVigencia", DbType.DateTime, FechaModifico));
            }
        }


        /// <summary>
        /// Desactivar un representante
        /// </summary>
        /// <param name="Accion"></param>
        /// <param name="RepresentanteID"></param>
        /// <param name="Activo"></param>
        /// <param name="UsuarioModifico"></param>
        /// <param name="FechaModifico"></param>
        public void Prepare(object Accion, object RepresentanteID, object Activo, object UsuarioModifico, object FechaModifico)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(RepresentanteID))
            {
                Parameters.Add("RepresentanteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RepresentanteID", DbType.Int64, RepresentanteID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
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

        /// <summary>
        /// Buscar Representante
        /// </summary>
        /// <param name="Accion"></param>
        /// <param name="RepresentanteID"></param>
        /// <param name="Activo"></param>
        public void Prepare(object Accion, object RepresentanteID, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(RepresentanteID))
            {
                Parameters.Add("RepresentanteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RepresentanteID", DbType.Int64, RepresentanteID));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

          
        }



    }
}
