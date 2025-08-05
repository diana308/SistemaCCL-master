using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspRatificacion : spBase
    {
        public uspRatificacion()
        {
            base.Name = "uspRatificacion";
        }
        //Get
        public void Prepare(int Accion, object RatificacionID)
        {
            Parameters.Clear();
            object RatID = null;
            Parameters.Add("RatID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatID", DbType.Guid, RatID));
            object Exp = null;
            Parameters.Add("Exp", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Exp", DbType.String, Exp));
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(RatificacionID))
            {
                Parameters.Add("RatificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatificacionID", DbType.Guid, RatificacionID));
            }
        }
        //Get by sede
        public void Prepare(int Accion, object SedeCompetenciaID, object Activo)
        {
            Parameters.Clear();
            object RatID = null;
            Parameters.Add("RatID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatID", DbType.Guid, RatID));
            object Exp = null;
            Parameters.Add("Exp", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Exp", DbType.String, Exp));
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(SedeCompetenciaID))
            {
                Parameters.Add("SedeCompetenciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeCompetenciaID", DbType.Int16, SedeCompetenciaID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }

        //Get by RatificacionID
        public void PrepareByID(int Accion, object RatificacionID, object Activo)
        {
            Parameters.Clear();
            object RatID = null;
            Parameters.Add("RatID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatID", DbType.Guid, RatID));
            object Exp = null;
            Parameters.Add("Exp", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Exp", DbType.String, Exp));
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(RatificacionID))
            {
                Parameters.Add("RatificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatificacionID", DbType.Guid, RatificacionID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }
        }

       public void Prepare(int Accion, object FechaInicio, object FechaFin, object SedeCompetenciaID, object Tipo)
        {
            Parameters.Clear();
            object RatID = null;
            Parameters.Add("RatID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatID", DbType.Guid, RatID));
            object Exp = null;
            Parameters.Add("Exp", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Exp", DbType.String, Exp));
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(FechaInicio))
            {
                Parameters.Add("FechaInicio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaInicio", DbType.DateTime, FechaInicio));
            }
            if (F.Text.Input.IsNotNull(FechaFin))
            {
                Parameters.Add("FechaFin", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaFin", DbType.DateTime, FechaFin));
            }
            if (F.Text.Input.IsNotNull(SedeCompetenciaID))
            {
                Parameters.Add("SedeCompetenciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeCompetenciaID", DbType.Int16, SedeCompetenciaID));
            }
            if (F.Text.Input.IsNotNull(Tipo))
            {
                Parameters.Add("Tipo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Tipo", DbType.Int16, Tipo));
            }
        }

        public void Prepare(int Accion, object SedeCompetenciaID, object FechaCaptura, object FechaInicio, object FechaFin, object CurpEmpleado, object NombreEmpleado, object PrimerApellidoEmpleado, object SegundoApellidoEmpleado, object RfcCurpPatron, object NombrePatron, object NumeroExpediente, object Tipo )
        {
            Parameters.Clear();
            object RatID = null;
            Parameters.Add("RatID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatID", DbType.Guid, RatID));
            object Exp = null;
            Parameters.Add("Exp", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Exp", DbType.String, Exp));
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(SedeCompetenciaID))
            {
                Parameters.Add("SedeCompetenciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeCompetenciaID", DbType.Int16, SedeCompetenciaID));
            }
            if (F.Text.Input.IsNotNull(FechaCaptura))
            {
                Parameters.Add("FechaCaptura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaCaptura", DbType.DateTime, FechaCaptura));
            }
            if (F.Text.Input.IsNotNull(FechaInicio))
            {
                Parameters.Add("FechaInicio", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaInicio", DbType.DateTime, FechaInicio));
            }
            if (F.Text.Input.IsNotNull(FechaFin))
            {
                Parameters.Add("FechaFin", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaFin", DbType.DateTime, FechaFin));
            }
            if (F.Text.Input.IsNotNull(CurpEmpleado))
            {
                Parameters.Add("CurpEmpleado", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CurpEmpleado", DbType.String, CurpEmpleado));
            }
            if (F.Text.Input.IsNotNull(NombreEmpleado))
            {
                Parameters.Add("NombreEmpleado", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NombreEmpleado", DbType.String, NombreEmpleado));
            }
            if (F.Text.Input.IsNotNull(PrimerApellidoEmpleado))
            {
                Parameters.Add("PrimerApellidoEmpleado", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PrimerApellidoEmpleado", DbType.String, PrimerApellidoEmpleado));
            }
            if (F.Text.Input.IsNotNull(SegundoApellidoEmpleado))
            {
                Parameters.Add("SegundoApellidoEmpleado", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SegundoApellidoEmpleado", DbType.String, SegundoApellidoEmpleado));
            }
            if (F.Text.Input.IsNotNull(RfcCurpPatron))
            {
                Parameters.Add("RfcCurpPatron", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RfcCurpPatron", DbType.String, RfcCurpPatron));
            }
            if (F.Text.Input.IsNotNull(NombrePatron))
            {
                Parameters.Add("NombrePatron", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NombrePatron", DbType.String, NombrePatron));
            }
            if (F.Text.Input.IsNotNull(NumeroExpediente))
            {
                Parameters.Add("NumeroExpediente", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroExpediente", DbType.String, NumeroExpediente));
            }
            if (F.Text.Input.IsNotNull(Tipo))
            {
                Parameters.Add("Tipo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Tipo", DbType.Int16, Tipo));
            }
        }
        //Insert
        public void Prepare(object Accion, object RatificacionID, object FolioRatificacion,
            object NumeroExpediente, object EmpleadoID, object PatronID, object FechaPago,
            object Monto, object TipoPagoID, object Cheque, object Cuenta, object Banco, object SedeCompetenciaID,
            object Objeto, object Activo, object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, 
            object FechaModifico, object TipoPersonaEmpleado, object TipoPersonaPatron, object Especifique, object Procuraduria,
            object RamaEmpresaID, object GiroEmpresaID, object GiroObservaciones, object ConciliadorID,
           object RepresentanteEmpleadoID,
           object EmpleadoDomicilioID, 
           object PatronDomicilioID,
           object Pagado)
        {

            Parameters.Clear();
            object RatID = Guid.Parse("00000000-0000-0000-0000-000000000000");
            Parameters.Add("RatID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatID", DbType.Guid, RatID, ParameterDirection.InputOutput));
            object Exp = "00000/0000/00/000";
            Parameters.Add("Exp", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Exp", DbType.String, Exp, ParameterDirection.InputOutput));
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(RatificacionID))
            {
                Parameters.Add("RatificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatificacionID", DbType.Guid, RatificacionID));
            }
            if (F.Text.Input.IsNotNull(FolioRatificacion))
            {
                Parameters.Add("FolioRatificacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FolioRatificacion", DbType.String, FolioRatificacion));
            }
            if (F.Text.Input.IsNotNull(NumeroExpediente))
            {
                Parameters.Add("NumeroExpediente", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroExpediente", DbType.String, NumeroExpediente));
            }
            if (F.Text.Input.IsNotNull(EmpleadoID))
            {
                Parameters.Add("EmpleadoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EmpleadoID", DbType.Guid, EmpleadoID));
            }
            if (F.Text.Input.IsNotNull(PatronID))
            {
                Parameters.Add("PatronID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PatronID", DbType.Guid, PatronID));
            }
            if (F.Text.Input.IsNotNull(FechaPago))
            {
                Parameters.Add("FechaPago", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaPago", DbType.DateTime, FechaPago));
            }
            if (F.Text.Input.IsNotNull(Monto))
            {
                Parameters.Add("Monto", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Monto", DbType.Decimal, Monto));
            }
            if (F.Text.Input.IsNotNull(TipoPagoID))
            {
                Parameters.Add("TipoPagoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoPagoID", DbType.Int16, TipoPagoID));
            }
            if (F.Text.Input.IsNotNull(Cheque))
            {
                Parameters.Add("Cheque", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Cheque", DbType.String, Cheque));
            }
            if (F.Text.Input.IsNotNull(Cuenta))
            {
                Parameters.Add("Cuenta", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Cuenta", DbType.String, Cuenta));
            }
            if (F.Text.Input.IsNotNull(Banco))
            {
                Parameters.Add("Banco", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Banco", DbType.String, Banco));
            }
            if (F.Text.Input.IsNotNull(SedeCompetenciaID))
            {
                Parameters.Add("SedeCompetenciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeCompetenciaID", DbType.Int16, SedeCompetenciaID));
            }
            if (F.Text.Input.IsNotNull(Objeto))
            {
                Parameters.Add("Objeto", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Objeto", DbType.String, Objeto));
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
            if (F.Text.Input.IsNotNull(TipoPersonaEmpleado))
            {
                Parameters.Add("TipoPersonaEmpleado", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoPersonaEmpleado", DbType.Int16, TipoPersonaEmpleado));
            }
            if (F.Text.Input.IsNotNull(TipoPersonaPatron))
            {
                Parameters.Add("TipoPersonaPatron", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoPersonaPatron", DbType.Int16, TipoPersonaPatron));
            }
            if (F.Text.Input.IsNotNull(Especifique))
            {
                Parameters.Add("Especifique", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Especifique", DbType.String, Especifique));
            }
            if (F.Text.Input.IsNotNull(Procuraduria))
            {
                Parameters.Add("Procuraduria", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Procuraduria", DbType.Boolean, Procuraduria));
            }
            if (F.Text.Input.IsNotNull(RamaEmpresaID))
            {
                Parameters.Add("RamaEmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RamaEmpresaID", DbType.Int16, RamaEmpresaID));
            }
            if (F.Text.Input.IsNotNull(GiroEmpresaID))
            {
                Parameters.Add("GiroEmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GiroEmpresaID", DbType.Int32, GiroEmpresaID));
            }
            if (F.Text.Input.IsNotNull(GiroObservaciones))
            {
                Parameters.Add("GiroObservaciones", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GiroObservaciones", DbType.String, GiroObservaciones));
            }
            if (F.Text.Input.IsNotNull(ConciliadorID))
            {
                Parameters.Add("ConciliadorID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConciliadorID", DbType.Int16, ConciliadorID));
            }
            if (F.Text.Input.IsNotNull(RepresentanteEmpleadoID))
            {
                Parameters.Add("RepresentanteEmpleadoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RepresentanteEmpleadoID", DbType.Int64, RepresentanteEmpleadoID));
            }
            if (F.Text.Input.IsNotNull(EmpleadoDomicilioID))
            {
                Parameters.Add("EmpleadoDomicilioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EmpleadoDomicilioID", DbType.Int64, EmpleadoDomicilioID));
            }
            if (F.Text.Input.IsNotNull(PatronDomicilioID))
            {
                Parameters.Add("PatronDomicilioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PatronDomicilioID", DbType.Int64, PatronDomicilioID));
            }
            if (F.Text.Input.IsNotNull(Pagado))
            {
                Parameters.Add("Pagado", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Pagado", DbType.Boolean, Pagado));
            }
        }
        //Update
        public void Prepare(object Accion, object RatificacionID, object FolioRatificacion,
            object NumeroExpediente, object EmpleadoID, object PatronID, //object FechaPago,
            object Monto, object TipoPagoID, object Cheque, object Cuenta, object Banco,
            object SedeCompetenciaID, object Objeto, object Activo, object UsuarioModifico,
            object FechaModifico, object TipoPersonaEmpleado, object TipoPersonaPatron, object Pagado)
        {

            Parameters.Clear();
            object RatID = null;
            Parameters.Add("RatID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatID", DbType.Guid, RatID));
            object Exp = null;
            Parameters.Add("Exp", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Exp", DbType.String, Exp));
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(RatificacionID))
            {
                Parameters.Add("RatificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatificacionID", DbType.Guid, RatificacionID));
            }
            if (F.Text.Input.IsNotNull(FolioRatificacion))
            {
                Parameters.Add("FolioRatificacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FolioRatificacion", DbType.String, FolioRatificacion));
            }
            if (F.Text.Input.IsNotNull(NumeroExpediente))
            {
                Parameters.Add("NumeroExpediente", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroExpediente", DbType.String, NumeroExpediente));
            }
            if (F.Text.Input.IsNotNull(EmpleadoID))
            {
                Parameters.Add("EmpleadoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EmpleadoID", DbType.Guid, EmpleadoID));
            }
            if (F.Text.Input.IsNotNull(PatronID))
            {
                Parameters.Add("PatronID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PatronID", DbType.Guid, PatronID));
            }
            //if (F.Text.Input.IsNotNull(FechaPago))
            //{
            //    Parameters.Add("FechaPago", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaPago", DbType.DateTime, FechaPago));
            //}
            if (F.Text.Input.IsNotNull(Monto))
            {
                Parameters.Add("Monto", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Monto", DbType.Decimal, Monto));
            }
            if (F.Text.Input.IsNotNull(TipoPagoID))
            {
                Parameters.Add("TipoPagoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoPagoID", DbType.Int16, TipoPagoID));
            }
            if (F.Text.Input.IsNotNull(Cheque))
            {
                Parameters.Add("Cheque", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Cheque", DbType.String, Cheque));
            }
            if (F.Text.Input.IsNotNull(Cuenta))
            {
                Parameters.Add("Cuenta", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Cuenta", DbType.String, Cuenta));
            }
            if (F.Text.Input.IsNotNull(Banco))
            {
                Parameters.Add("Banco", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Banco", DbType.String, Banco));
            }
            if (F.Text.Input.IsNotNull(SedeCompetenciaID))
            {
                Parameters.Add("SedeCompetenciaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeCompetenciaID", DbType.Int16, SedeCompetenciaID));
            }
            if (F.Text.Input.IsNotNull(Objeto))
            {
                Parameters.Add("Objeto", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Objeto", DbType.String, Objeto));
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
            if (F.Text.Input.IsNotNull(TipoPersonaEmpleado))
            {
                Parameters.Add("TipoPersonaEmpleado", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoPersonaEmpleado", DbType.Int16, TipoPersonaEmpleado));
            }
            if (F.Text.Input.IsNotNull(TipoPersonaPatron))
            {
                Parameters.Add("TipoPersonaPatron", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoPersonaPatron", DbType.Int16, TipoPersonaPatron));
            }
            if (F.Text.Input.IsNotNull(Pagado))
            {
                Parameters.Add("Pagado", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Pagado", DbType.Boolean, Pagado));
            }
        }
        //Delete
        public void Prepare(object Accion, object RatificacionID, object UsuarioModifico, object FechaModifico)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(RatificacionID))
            {
                Parameters.Add("RatificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RatificacionID", DbType.Guid, RatificacionID));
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
    }

}