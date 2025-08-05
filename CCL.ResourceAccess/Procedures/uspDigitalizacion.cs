using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspDigitalizacion : spBase
    {
         public uspDigitalizacion()
        {
            base.Name = "uspDigitalizacion";
        }



        //Add Regresa ResultID
        public void Prepare(object Accion, object DigitalizacionID, object TipoDocumentoID, object SolicitudID,
                            object NumeroExpediente, object Nombre, object Activo, object UsuarioCaptura,
                            object FechaCaptura, object UsuarioModifico, object FechaModifico)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(DigitalizacionID))
            {
                Parameters.Add("DigitalizacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DigitalizacionID", DbType.Int64, DigitalizacionID));
            }
            if (F.Text.Input.IsNotNull(TipoDocumentoID))
            {
                Parameters.Add("TipoDocumentoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoDocumentoID", DbType.Int16, TipoDocumentoID));
            }
            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }
            if (F.Text.Input.IsNotNull(NumeroExpediente))
            {
                Parameters.Add("NumeroExpediente", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroExpediente", DbType.String, NumeroExpediente));
            }
            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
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
        public void Prepare(object Accion, object DigitalizacionID, object Orden, object TipoDocumentoID, object SolicitudID,
            object NumeroExpediente, object Nombre, object UsuarioModifico, object FechaModifico)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(DigitalizacionID))
            {
                Parameters.Add("DigitalizacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DigitalizacionID", DbType.Int64, DigitalizacionID));
            }
            if (F.Text.Input.IsNotNull(Orden))
            {
                Parameters.Add("Orden", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Orden", DbType.Int16, Orden));
            }
            if (F.Text.Input.IsNotNull(TipoDocumentoID))
            {
                Parameters.Add("TipoDocumentoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoDocumentoID", DbType.Int16, TipoDocumentoID));
            }
            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }
            if (F.Text.Input.IsNotNull(NumeroExpediente))
            {
                Parameters.Add("NumeroExpediente", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroExpediente", DbType.String, NumeroExpediente));
            }
            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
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


        //Buscar por solicitud id y compartir pj
        public void Prepare(object Accion, object SolicitudID,  object TipoDocumentoID,
            object CompartirPJ, object Nombre, object UsuarioModifico, object Activo)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(CompartirPJ))
            {
                Parameters.Add("CompartirPJ", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CompartirPJ", DbType.Int16, CompartirPJ));
            }
            
            if (F.Text.Input.IsNotNull(TipoDocumentoID))
            {
                Parameters.Add("TipoDocumentoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoDocumentoID", DbType.Int16, TipoDocumentoID));
            }
            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }
            
            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
            }
            if (F.Text.Input.IsNotNull(UsuarioModifico))
            {
                Parameters.Add("UsuarioModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioModifico", DbType.String, UsuarioModifico));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }

        //Buscar nombre, tipodoc, solicitudid, activo
        public void Prepare(int Accion, object SolicitudID, object TipoDocumentoID, object Nombre, object Activo, object UsuarioCaptura)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }

            if (F.Text.Input.IsNotNull(TipoDocumentoID))
            {
                Parameters.Add("TipoDocumentoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoDocumentoID", DbType.Int16, TipoDocumentoID));
            }

            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
            }
            if (F.Text.Input.IsNotNull(UsuarioCaptura))
            {
                Parameters.Add("UsuarioCaptura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioCaptura", DbType.String, UsuarioCaptura));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }


        //Delete
        public void PrepareD(object Accion, object DigitalizacionID, object Activo, object UsuarioModifico, object FechaModifico)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(DigitalizacionID))
            {
                Parameters.Add("DigitalizacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DigitalizacionID", DbType.Int64, DigitalizacionID));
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

        //Select digitalización de un expediente, actas de notificacion para una audiencia 
        public void Prepare(int Accion, object SolicitudID, object TipoDocumentoID, object FechaAudManual, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }

            if (F.Text.Input.IsNotNull(TipoDocumentoID))
            {
                Parameters.Add("TipoDocumentoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoDocumentoID", DbType.Int16, TipoDocumentoID));
            }
            if (F.Text.Input.IsNotNull(FechaAudManual))
            {
                Parameters.Add("FechaAudManual", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaAudManual", DbType.DateTime, FechaAudManual));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }


        //Select digitalización de un expediente
        public void Prepare(int Accion, object SolicitudID, object TipoDocumentoID, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }

            if (F.Text.Input.IsNotNull(TipoDocumentoID))
            {
                Parameters.Add("TipoDocumentoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoDocumentoID", DbType.Int16, TipoDocumentoID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }


        //Get By Ratificacion
        public void Prepare(int Accion, object SolicitudID, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }

        //Select
        public void Prepare(int Accion, object DigitalizacionID)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(DigitalizacionID))
            {
                Parameters.Add("DigitalizacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DigitalizacionID", DbType.Int64, DigitalizacionID));
            }
        }


    }
}
