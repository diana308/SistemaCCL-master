using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspContraparteNoConcilia : spBase
    {
        public uspContraparteNoConcilia()
        {
            base.Name = "uspContraparteNoConcilia";
        }

       

        public void Prepare(object Accion, object ContraparteNoConciliaID, object NoConciliacionID, object ContraparteID, object AceptaNoConcilia,
            object Asiste, object AsisteRepresentante, object NombreRep, object PrimerApeRep, object SegundoApeRep, object PersonalidadID,
            object UsuarioCaptura, object FechaCaptura,
            object UsuarioModifico, object FechaModifico, object Activo, object Notificado)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(ContraparteNoConciliaID))
            {
                Parameters.Add("ContraparteNoConciliaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ContraparteNoConciliaID", DbType.Int64, ContraparteNoConciliaID));
            }

            if (F.Text.Input.IsNotNull(NoConciliacionID))
            {
                Parameters.Add("NoConciliacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NoConciliacionID", DbType.Int64, NoConciliacionID));

            }
            if (F.Text.Input.IsNotNull(ContraparteID))
            {
                Parameters.Add("ContraparteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ContraparteID", DbType.Int64, ContraparteID));
            }

            if (F.Text.Input.IsNotNull(AceptaNoConcilia))
            {
                Parameters.Add("AceptaNoConcilia", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AceptaNoConcilia", DbType.Boolean, AceptaNoConcilia));
            }

            if (F.Text.Input.IsNotNull(Asiste))
            {
                Parameters.Add("Asiste", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Asiste", DbType.Boolean, Asiste));
            }

            if (F.Text.Input.IsNotNull(AsisteRepresentante))
            {
                Parameters.Add("AsisteRepresentante", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@AsisteRepresentante", DbType.Boolean, AsisteRepresentante));
            }

            if (F.Text.Input.IsNotNull(NombreRep))
            {
                Parameters.Add("NombreRep", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NombreRep", DbType.String, NombreRep));
            }
            if (F.Text.Input.IsNotNull(PrimerApeRep))
            {
                Parameters.Add("PrimerApeRep", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PrimerApeRep", DbType.String, PrimerApeRep));
            }
            if (F.Text.Input.IsNotNull(SegundoApeRep))
            {
                Parameters.Add("SegundoApeRep", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SegundoApeRep", DbType.String, SegundoApeRep));
            }

            if (F.Text.Input.IsNotNull(PersonalidadID))
            {
                Parameters.Add("PersonalidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PersonalidadID", DbType.Int16, PersonalidadID));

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
            if (F.Text.Input.IsNotNull(Notificado))
            {
                Parameters.Add("Notificado", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Notificado", DbType.Boolean, Notificado));
            }

        }



        public void Prepare(object Accion, object ContraparteNoConciliaID, object NoConciliacionID, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(ContraparteNoConciliaID))
            {
                Parameters.Add("ContraparteNoConciliaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ContraparteNoConciliaID", DbType.Int64, ContraparteNoConciliaID));
            }

            if (F.Text.Input.IsNotNull(NoConciliacionID))
            {
                Parameters.Add("NoConciliacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NoConciliacionID", DbType.Int64, NoConciliacionID));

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


        public void Prepare(object Accion, object NoConciliacionID, object ContraparteID, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(NoConciliacionID))
            {
                Parameters.Add("NoConciliacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NoConciliacionID", DbType.Int64, NoConciliacionID));

            }

            if (F.Text.Input.IsNotNull(ContraparteID))
            {
                Parameters.Add("ContraparteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ContraparteID", DbType.Int64, ContraparteID));
            }
           
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }


        public void Prepare(object Accion,   object Activo)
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


    }
}
