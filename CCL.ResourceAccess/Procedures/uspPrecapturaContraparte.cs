using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;


namespace CCL.ResourceAccess.Procedures
{
    public class uspPrecapturaContraparte : spBase
    {
        public uspPrecapturaContraparte()
        {
            base.Name = "uspPrecapturaContraparte";
        }

        public void Prepare(object Accion, object ContraparteID, object SolicitudID, object TipoPersonaID,
           object Clave, object Nombre, object RazonSocial, object PrimerApellido, object SegundoApellido,
           object EsFuente, object RamaEmpresaID, object GiroEmpresaID, object GiroObservaciones, object EsEmpleado, object DomicilioID,
            object EntidadID, object MunicipioID, object LocalidadID, object Calle, object TipoVialidadID,
          object CP, object Colonia, object NumeroExterior, object NumeroInterior, object ReferenciaCalles,
          object Latitud, object Longitud,
           object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = "0";
            if (F.Text.Input.IsNotNull(ResultID))
            {
                Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
            }
            if (F.Text.Input.IsNotNull(ContraparteID))
            {
                Parameters.Add("ContraparteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ContraparteID", DbType.Int64, ContraparteID));
            }
            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }
            if (F.Text.Input.IsNotNull(TipoPersonaID))
            {
                Parameters.Add("TipoPersonaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoPersonaID", DbType.Int32, TipoPersonaID));
            }
            if (F.Text.Input.IsNotNull(Clave))
            {
                Parameters.Add("Clave", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Clave", DbType.String, Clave));
            }
            if (F.Text.Input.IsNotNull(Nombre))
            {
                Parameters.Add("Nombre", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nombre", DbType.String, Nombre));
            }
            if (F.Text.Input.IsNotNull(RazonSocial))
            {
                Parameters.Add("RazonSocial", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RazonSocial", DbType.String, RazonSocial));
            }
            if (F.Text.Input.IsNotNull(PrimerApellido))
            {
                Parameters.Add("PrimerApellido", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PrimerApellido", DbType.String, PrimerApellido));
            }
            if (F.Text.Input.IsNotNull(SegundoApellido))
            {
                Parameters.Add("SegundoApellido", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SegundoApellido", DbType.String, SegundoApellido));
            }

            if (F.Text.Input.IsNotNull(EsFuente))
            {
                Parameters.Add("EsFuente", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EsFuente", DbType.Boolean, EsFuente));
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
            if (F.Text.Input.IsNotNull(EsEmpleado))
            {
                Parameters.Add("EsEmpleado", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EsEmpleado", DbType.Int16, EsEmpleado));
            }
            if (F.Text.Input.IsNotNull(DomicilioID))
            {
                Parameters.Add("DomicilioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DomicilioID", DbType.Int64, DomicilioID));
            }
            if (F.Text.Input.IsNotNull(EntidadID))
            {
                Parameters.Add("EntidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EntidadID", DbType.String, EntidadID));
            }
            if (F.Text.Input.IsNotNull(MunicipioID))
            {
                Parameters.Add("MunicipioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MunicipioID", DbType.String, MunicipioID));
            }
            if (F.Text.Input.IsNotNull(LocalidadID))
            {
                Parameters.Add("LocalidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@LocalidadID", DbType.Int64, LocalidadID));
            }
            if (F.Text.Input.IsNotNull(Calle))
            {
                Parameters.Add("Calle", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Calle", DbType.String, Calle));
            }
            if (F.Text.Input.IsNotNull(TipoVialidadID))
            {
                Parameters.Add("TipoVialidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoVialidadID", DbType.Int64, TipoVialidadID));
            }
            if (F.Text.Input.IsNotNull(CP))
            {
                Parameters.Add("CP", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CP", DbType.String, CP));
            }
            if (F.Text.Input.IsNotNull(Colonia))
            {
                Parameters.Add("Colonia", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Colonia", DbType.String, Colonia));
            }

            if (F.Text.Input.IsNotNull(NumeroExterior))
            {
                Parameters.Add("NumeroExterior", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroExterior", DbType.String, NumeroExterior));
            }
            if (F.Text.Input.IsNotNull(NumeroInterior))
            {
                Parameters.Add("NumeroInterior", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroInterior", DbType.String, NumeroInterior));
            }
            if (F.Text.Input.IsNotNull(ReferenciaCalles))
            {
                Parameters.Add("ReferenciaCalles", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ReferenciaCalles", DbType.String, ReferenciaCalles));
            }

            if (F.Text.Input.IsNotNull(Latitud))
            {
                Parameters.Add("Latitud", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Latitud", DbType.String, Latitud));
            }
            if (F.Text.Input.IsNotNull(Longitud))
            {
                Parameters.Add("Longitud", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Longitud", DbType.String, Longitud));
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


        public void Prepare(object Accion, object ContraparteID, object SolicitudID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = "0";
            if (F.Text.Input.IsNotNull(ResultID))
            {
                Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
            }
            if (F.Text.Input.IsNotNull(ContraparteID))
            {
                Parameters.Add("PrecapturaContraparteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PrecapturaContraparteID", DbType.Int64, ContraparteID));
            }
            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("PrecapturaSolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PrecapturaSolicitudID", DbType.Guid, SolicitudID));
            }
        }
        public void Prepare(object Accion, object ContraparteID, object ContraparteValidadoID, object DomicilioValidadoID, object TipoPersonaID, object UsuarioModifico, object FechaModifico, object Activo)
        {
            Parameters.Clear();
            object ResultID = "0";
            if (F.Text.Input.IsNotNull(ResultID))
            {
                Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
            }
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(ContraparteValidadoID))
            {
                Parameters.Add("ContraparteValidadoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ContraparteValidadoID", DbType.Guid, ContraparteValidadoID));
            }
            if (F.Text.Input.IsNotNull(DomicilioValidadoID))
            {
                Parameters.Add("DomicilioValidadoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DomicilioValidadoID", DbType.Int64, DomicilioValidadoID));
            }
            if (F.Text.Input.IsNotNull(ContraparteID))
            {
                Parameters.Add("ContraparteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ContraparteID", DbType.Int64, ContraparteID));
            }
            if (F.Text.Input.IsNotNull(TipoPersonaID))
            {
                Parameters.Add("TipoPersonaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoPersonaID", DbType.Int16, TipoPersonaID));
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
