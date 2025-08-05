using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspAudiencia : spBase
    {
        public uspAudiencia()
        {
            base.Name = "uspAudiencia";
        }

        public void Prepare(object Accion, object AudienciaID, object SolicitudID, object AudienciaInicio, object AudienciaTermino, 
            object SalaID, object SedeID, object EstatusAudienciaID, object AsistioSolicitante, object AsistioContraparte, 
            object MotivoNoConciliacionID, object Acuerdo, object ActaID,
            object DigitalizacionID, object DigitalizacionIDAcuse, object Observaciones,object FechaAudManual, object SalaAudManual,
            object SalaAudID, object UsuarioCaptura, object FechaCaptura, 
            object UsuarioModifico, object FechaModifico, object Activo, object ConciliadorID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(AudienciaID))
            {
                Parameters.Add("AudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaID", DbType.Guid, AudienciaID));
            }

            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }


            if (F.Text.Input.IsNotNull(AudienciaInicio))
            {
                Parameters.Add("AudienciaInicio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaInicio", DbType.DateTime, AudienciaInicio));
            }
            if (F.Text.Input.IsNotNull(AudienciaTermino))
            {
                Parameters.Add("AudienciaTermino", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaTermino", DbType.DateTime, AudienciaTermino));
            }
            if (F.Text.Input.IsNotNull(SalaID))
            {
                Parameters.Add("SalaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SalaID", DbType.Int16, SalaID));
            }
            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }
            if (F.Text.Input.IsNotNull(EstatusAudienciaID))
            {
                Parameters.Add("EstatusAudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusAudienciaID", DbType.Int16, EstatusAudienciaID));
            }
            if (F.Text.Input.IsNotNull(AsistioSolicitante))
            {
                Parameters.Add("AsistioSolicitante", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AsistioSolicitante", DbType.Boolean, AsistioSolicitante));
            }
            if (F.Text.Input.IsNotNull(AsistioContraparte))
            {
                Parameters.Add("AsistioContraparte", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AsistioContraparte", DbType.Boolean, AsistioContraparte));
            }
            if (F.Text.Input.IsNotNull(MotivoNoConciliacionID))
            {
                Parameters.Add("MotivoNoConciliacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MotivoNoConciliacionID", DbType.Int16, MotivoNoConciliacionID));
            }
            if (F.Text.Input.IsNotNull(Acuerdo))
            {
                Parameters.Add("Acuerdo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Acuerdo", DbType.String, Acuerdo));
            }
            if (F.Text.Input.IsNotNull(ActaID))
            {
                Parameters.Add("ActaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ActaID", DbType.Int64, ActaID));
            }
            if (F.Text.Input.IsNotNull(DigitalizacionID))
            {
                Parameters.Add("DigitalizacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DigitalizacionID", DbType.Int64, DigitalizacionID));
            }
            if (F.Text.Input.IsNotNull(DigitalizacionIDAcuse))
            {
                Parameters.Add("DigitalizacionIDAcuse", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DigitalizacionIDAcuse", DbType.Int64, DigitalizacionIDAcuse));
            }
            if (F.Text.Input.IsNotNull(Observaciones))
            {
                Parameters.Add("Observaciones", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Observaciones", DbType.String, Observaciones));
            }

            if (F.Text.Input.IsNotNull(FechaAudManual))
            {
                Parameters.Add("FechaAudManual", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaAudManual", DbType.DateTime, FechaAudManual));
            }

            if (F.Text.Input.IsNotNull(SalaAudManual))
            {
                Parameters.Add("SalaAudManual", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SalaAudManual", DbType.String, SalaAudManual));
            }


            if (F.Text.Input.IsNotNull(SalaAudID))
            {
                Parameters.Add("SalaAudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SalaAudID", DbType.Int16, SalaAudID));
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

            if (F.Text.Input.IsNotNull(ConciliadorID))
            {
                Parameters.Add("ConciliadorID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConciliadorID", DbType.Int16, ConciliadorID));
            }


        }

        //object DigitalizacionID,
        /// <summary>
        /// if (F.Text.Input.IsNotNull(DigitalizacionID))
        ///    {
        ///        Parameters.Add("DigitalizacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DigitalizacionID", DbType.Int64, DigitalizacionID));
        ///}        
        public void Prepare(object Accion, object AudienciaID, object SolicitudID, object AudienciaInicio, object AudienciaTermino,
            object SalaID, object SedeID, object EstatusAudienciaID, object AsistioSolicitante, object AsistioContraparte,
            object MotivoNoConciliacionID, object Acuerdo,
             object Observaciones, object FechaAudManual, object SalaAudManual,
            object SalaAudID, object FechaReagendo,  object UsuarioModifico, object FechaModifico, object Activo, object ConciliadorID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(AudienciaID))
            {
                Parameters.Add("AudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaID", DbType.Guid, AudienciaID));
            }

            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }


            if (F.Text.Input.IsNotNull(AudienciaInicio))
            {
                Parameters.Add("AudienciaInicio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaInicio", DbType.DateTime, AudienciaInicio));
            }
            if (F.Text.Input.IsNotNull(AudienciaTermino))
            {
                Parameters.Add("AudienciaTermino", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaTermino", DbType.DateTime, AudienciaTermino));
            }
            if (F.Text.Input.IsNotNull(SalaID))
            {
                Parameters.Add("SalaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SalaID", DbType.Int16, SalaID));
            }
            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }
            if (F.Text.Input.IsNotNull(EstatusAudienciaID))
            {
                Parameters.Add("EstatusAudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusAudienciaID", DbType.Int16, EstatusAudienciaID));
            }
            if (F.Text.Input.IsNotNull(AsistioSolicitante))
            {
                Parameters.Add("AsistioSolicitante", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AsistioSolicitante", DbType.Boolean, AsistioSolicitante));
            }
            if (F.Text.Input.IsNotNull(AsistioContraparte))
            {
                Parameters.Add("AsistioContraparte", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AsistioContraparte", DbType.Boolean, AsistioContraparte));
            }
            if (F.Text.Input.IsNotNull(MotivoNoConciliacionID))
            {
                Parameters.Add("MotivoNoConciliacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MotivoNoConciliacionID", DbType.Int16, MotivoNoConciliacionID));
            }
            if (F.Text.Input.IsNotNull(Acuerdo))
            {
                Parameters.Add("Acuerdo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Acuerdo", DbType.String, Acuerdo));
            }
            
           
            if (F.Text.Input.IsNotNull(Observaciones))
            {
                Parameters.Add("Observaciones", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Observaciones", DbType.String, Observaciones));
            }

            if (F.Text.Input.IsNotNull(FechaAudManual))
            {
                Parameters.Add("FechaAudManual", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaAudManual", DbType.DateTime, FechaAudManual));
            }

            if (F.Text.Input.IsNotNull(SalaAudManual))
            {
                Parameters.Add("SalaAudManual", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SalaAudManual", DbType.String, SalaAudManual));
            }


            if (F.Text.Input.IsNotNull(SalaAudID))
            {
                Parameters.Add("SalaAudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SalaAudID", DbType.Int16, SalaAudID));
            }

            if (F.Text.Input.IsNotNull(FechaReagendo))
            {
                Parameters.Add("FechaReagendo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaReagendo", DbType.DateTime, FechaReagendo));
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

            if (F.Text.Input.IsNotNull(ConciliadorID))
            {
                Parameters.Add("ConciliadorID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConciliadorID", DbType.Int16, ConciliadorID));
            }


        }

        //object fechareagendo,
        public void Prepare(object Accion, object AudienciaInicio, object FechaAudManual, object SolicitudID, object EstatusAudienciaID, object SalaID,
            object SalaAudID, object fechareagendo, object SedeID, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(AudienciaInicio))
            {
                Parameters.Add("AudienciaInicio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaInicio", DbType.DateTime, AudienciaInicio));
            }

            if (F.Text.Input.IsNotNull(FechaAudManual))
            {
                Parameters.Add("FechaAudManual", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaAudManual", DbType.DateTime, FechaAudManual));
            }


            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }

            if (F.Text.Input.IsNotNull(EstatusAudienciaID))
            {
                Parameters.Add("EstatusAudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusAudienciaID", DbType.Int16, EstatusAudienciaID));
            }

            if (F.Text.Input.IsNotNull(SalaID))
            {
                Parameters.Add("SalaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SalaID", DbType.Int16, SalaID));
            }

            if (F.Text.Input.IsNotNull(SalaAudID))
            {
                Parameters.Add("SalaAudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SalaAudID", DbType.Int16, SalaAudID));
            }

            if (F.Text.Input.IsNotNull(SalaID))
            {
                Parameters.Add("SalaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SalaID", DbType.Int16, SalaID));
            }

            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }



        /// <summary>
        /// Actualizar DigitalizacionID, DigitalizacionIDAcuse
        /// </summary>
        /// <param name="Accion"></param>
        /// <param name="AudienciaID"></param>
        /// <param name="SolicitudID"></param>
        /// <param name="EstatusAudienciaID"></param>
        /// <param name="Acuerdo"></param>
        /// <param name="DigitalizacionID"></param>
        /// <param name="DigitalizacionIDAcuse"></param>
        /// <param name="Activo"></param>
        /// <param name="UsuarioModifico"></param>
        /// <param name="FechaModifico"></param>
        public void Prepare(object Accion, object AudienciaID, object SolicitudID, object EstatusAudienciaID,
            object Acuerdo, object DigitalizacionIDAcuse, object Activo, object UsuarioModifico, object FechaModifico)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(AudienciaID))
            {
                Parameters.Add("AudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaID", DbType.Guid, AudienciaID));
            }
            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }

            if (F.Text.Input.IsNotNull(EstatusAudienciaID))
            {
                Parameters.Add("EstatusAudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusAudienciaID", DbType.Int16, EstatusAudienciaID));
            }
            
            if (F.Text.Input.IsNotNull(DigitalizacionIDAcuse))
            {
                Parameters.Add("DigitalizacionIDAcuse", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DigitalizacionIDAcuse", DbType.Int64, DigitalizacionIDAcuse));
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
        /// buscar por solicitudid y por estatusaudienciaid
        /// </summary>
        /// <param name="Accion"></param>
        /// <param name="AudienciaID"></param>
        /// <param name="SolicitudID"></param>
        /// <param name="EstatusAudienciaID"></param>
        /// <param name="Acuerdo"></param>
        /// <param name="Activo"></param>
        /// <param name="UsuarioModifico"></param>
        /// <param name="FechaModifico"></param>
        public void Prepare(object Accion, object AudienciaID, object SolicitudID, object EstatusAudienciaID, 
            object Acuerdo, object Activo, object UsuarioModifico, object FechaModifico)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(AudienciaID))
            {
                Parameters.Add("AudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaID", DbType.Guid, AudienciaID));
            }
            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }

            if (F.Text.Input.IsNotNull(EstatusAudienciaID))
            {
                Parameters.Add("EstatusAudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusAudienciaID", DbType.Int16, EstatusAudienciaID));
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


        // buscar cita agendada para la fecha, sala y sede
        public void Prepare(object Accion, object AudienciaInicio, object SolicitudID, object EstatusAudienciaID, object SalaID, object SedeID, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(AudienciaInicio))
            {
                Parameters.Add("AudienciaInicio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaInicio", DbType.DateTime, AudienciaInicio));
            }

            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }

            if (F.Text.Input.IsNotNull(EstatusAudienciaID))
            {
                Parameters.Add("EstatusAudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusAudienciaID", DbType.Int16, EstatusAudienciaID));
            }

            if (F.Text.Input.IsNotNull(SalaID))
            {
                Parameters.Add("SalaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SalaID", DbType.Int16, SalaID));
            }

            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }

        // buscar cita agendada para la fecha, sala y sede
        public void PrepareXConciliador(object Accion, object AudienciaInicio, object SolicitudID, object EstatusAudienciaID, object SalaID, object SedeID, object Activo, object ConciliadorID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(AudienciaInicio))
            {
                Parameters.Add("AudienciaInicio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaInicio", DbType.DateTime, AudienciaInicio));
            }

            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }

            if (F.Text.Input.IsNotNull(EstatusAudienciaID))
            {
                Parameters.Add("EstatusAudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusAudienciaID", DbType.Int16, EstatusAudienciaID));
            }

            if (F.Text.Input.IsNotNull(SalaID))
            {
                Parameters.Add("SalaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SalaID", DbType.Int16, SalaID));
            }

            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }

            if (F.Text.Input.IsNotNull(ConciliadorID))
            {
                Parameters.Add("ConciliadorID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConciliadorID", DbType.Int16, ConciliadorID));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }


        public void Prepare_buscar(object Accion, object FechaInicio, object FechaFin, object EstatusAudienciaID, object SedeID, object SalaAudID, object Tipo, object ConciliadorID)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));
            if (F.Text.Input.IsNotNull(FechaInicio))
            {
                Parameters.Add("FechaInicio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaInicio", DbType.DateTime, FechaInicio));
            }
            if (F.Text.Input.IsNotNull(FechaFin))
            {
                Parameters.Add("FechaFin", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaFin", DbType.DateTime, FechaFin));
            }
            if (F.Text.Input.IsNotNull(EstatusAudienciaID))
            {
                Parameters.Add("EstatusAudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstatusAudienciaID", DbType.Int16, EstatusAudienciaID));
            }
            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }
            if (F.Text.Input.IsNotNull(SalaAudID))
            {
                Parameters.Add("SalaAudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SalaAudID", DbType.Int16, SalaAudID));
            }
            if (F.Text.Input.IsNotNull(Tipo))
            {
                Parameters.Add("Tipo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Tipo", DbType.Int16, Tipo));
            }
            if (F.Text.Input.IsNotNull(ConciliadorID))
            {
                Parameters.Add("ConciliadorID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConciliadorID", DbType.Int16, ConciliadorID));
            }
        }

        public void Prepare(object Accion, object AudienciaID, object SolicitudID, object Activo, object UsuarioModifico, object FechaModifico)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(AudienciaID))
            {
                Parameters.Add("AudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaID", DbType.Guid, AudienciaID));
            }
            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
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


        public void Prepare(object Accion, object AudienciaID, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(AudienciaID))
            {
                Parameters.Add("AudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaID", DbType.Guid, AudienciaID));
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



        public void Prepare(object Accion, object AudienciaID, object UsuarioModifico, object FechaModifico)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(AudienciaID))
            {
                Parameters.Add("AudienciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AudienciaID", DbType.Guid, AudienciaID));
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

        public void Prepare(object Accion, object SolicitudID, object Consecutivo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }

            if (F.Text.Input.IsNotNull(Consecutivo))
            {
                Parameters.Add("Consecutivo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Consecutivo", DbType.Int16, Consecutivo));
            }           

        }

        public void Prepare(object Accion, object NumeroExpediente)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));
            if (F.Text.Input.IsNotNull(NumeroExpediente))
            {
                Parameters.Add("NumeroExpediente", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroExpediente", DbType.String, NumeroExpediente));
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
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

        }

    }
}