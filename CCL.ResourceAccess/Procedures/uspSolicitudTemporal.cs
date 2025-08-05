using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspSolicitudTemporal : spBase
    {

        public uspSolicitudTemporal()
        {
            base.Name = "uspSolicitudTemporal";
        }

        public void Prepare(
            object Accion,
             object SolicitudTemporalID,
             object ClaveSolicitante,
             object NombreSolicitante,
             object PrimerApellidoSolicitante,
             object SegundoApellidoSolicitante,
             object RazonSocialSolicitante,
             object NombreComercialSolicitante,
             object Genero,
             object Telefono,
             object Correo,
             object EscolaridadID,
             object NacionalidadID,
             object GrupoVulnerableID,
             object OcupacionID,
             object EntidadSolicitanteID,
             object MunicipioSolicitanteID,
             object LocalidadSolicitanteID,
             object CPSol,
             object ColoniaSolicitante,
             object TipoVialidadSolicitanteID,
             object CalleSolicitante,
             object NumeroExteriorSolicitante,
             object NumeroInteriorSolicitante,
             object ReferenciaSolicitante,
             object ModoConflicto,
             object FechaConflicto,
             object LugarConflicto,
             object ClaveContraparte,
             object RazonSocialContraparte,
             object NombreComercialContraparte,
             object NombreContraparte,
             object PrimerApellidoContraparte,
             object SegundoApellidoContraparte,
             object RamaEmpresaID,
             object GiroEmpresaID,
             object EntidadContraparteID,
             object MunicipioContraparteID,
             object LocalidadContraparteID,
             object CPContra,
             object ColoniaContraparte,
             object TipoVialidadContraparteID,
             object CalleContraparte,
             object NumeroExteriorContraparte,
             object NumeroInteriorContraparte,
             object ReferenciaContraparte,
             object UsuarioCaptura,
             object FechaCaptura,
             object UsuarioModifico,
             object FechaModifico,
             object Activo,
             object SedeID
            )
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
            if (F.Text.Input.IsNotNull(SolicitudTemporalID))
            {
                Parameters.Add("SolicitudTemporalID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudTemporalID", DbType.Int64, SolicitudTemporalID));
            }
            if (F.Text.Input.IsNotNull(ClaveSolicitante))
            {
                Parameters.Add("ClaveSolicitante", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ClaveSolicitante", DbType.String, ClaveSolicitante));
            }
            if (F.Text.Input.IsNotNull(NombreSolicitante))
            {
                Parameters.Add("NombreSolicitante", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NombreSolicitante", DbType.String, NombreSolicitante));
            }
            if (F.Text.Input.IsNotNull(PrimerApellidoSolicitante))
            {
                Parameters.Add("PrimerApellidoSolicitante", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PrimerApellidoSolicitante", DbType.String, PrimerApellidoSolicitante));
            }
            if (F.Text.Input.IsNotNull(SegundoApellidoSolicitante))
            {
                Parameters.Add("SegundoApellidoSolicitante", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SegundoApellidoSolicitante", DbType.String, SegundoApellidoSolicitante));
            }
            if (F.Text.Input.IsNotNull(RazonSocialSolicitante))
            {
                Parameters.Add("RazonSocialSolicitante", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RazonSocialSolicitante", DbType.String, RazonSocialSolicitante));
            }
            if (F.Text.Input.IsNotNull(NombreComercialSolicitante))
            {
                Parameters.Add("NombreComercialSolicitante", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NombreComercialSolicitante", DbType.String, NombreComercialSolicitante));
            }
            if (F.Text.Input.IsNotNull(Genero))
            {
                Parameters.Add("Genero", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Genero", DbType.String, Genero));
            }
            if (F.Text.Input.IsNotNull(Telefono))
            {
                Parameters.Add("Telefono", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Telefono", DbType.String, Telefono));
            }
            if (F.Text.Input.IsNotNull(Correo))
            {
                Parameters.Add("Correo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Correo", DbType.String, Correo));
            }
            if (F.Text.Input.IsNotNull(EscolaridadID))
            {
                Parameters.Add("EscolaridadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EscolaridadID", DbType.Int16, EscolaridadID));
            }
            if (F.Text.Input.IsNotNull(NacionalidadID))
            {
                Parameters.Add("NacionalidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NacionalidadID", DbType.Int32, NacionalidadID));
            }
            if (F.Text.Input.IsNotNull(GrupoVulnerableID))
            {
                Parameters.Add("GrupoVulnerableID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GrupoVulnerableID", DbType.Int16, GrupoVulnerableID));
            }
            if (F.Text.Input.IsNotNull(OcupacionID))
            {
                Parameters.Add("OcupacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@OcupacionID", DbType.Int16, OcupacionID));
            }
            if (F.Text.Input.IsNotNull(EntidadSolicitanteID))
            {
                Parameters.Add("EntidadSolicitanteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EntidadSolicitanteID", DbType.Int16, EntidadSolicitanteID));
            }
            if (F.Text.Input.IsNotNull(MunicipioSolicitanteID))
            {
                Parameters.Add("MunicipioSolicitanteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MunicipioSolicitanteID", DbType.Int16, MunicipioSolicitanteID));
            }
            if (F.Text.Input.IsNotNull(LocalidadSolicitanteID))
            {
                Parameters.Add("LocalidadSolicitanteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@LocalidadSolicitanteID", DbType.Int64, LocalidadSolicitanteID));
            }
            if (F.Text.Input.IsNotNull(CPSol))
            {
                Parameters.Add("CPSol", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CPSol", DbType.String, CPSol));
            }
            if (F.Text.Input.IsNotNull(ColoniaSolicitante))
            {
                Parameters.Add("ColoniaSolicitante", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ColoniaSolicitante", DbType.String, ColoniaSolicitante));
            }
            if (F.Text.Input.IsNotNull(TipoVialidadSolicitanteID))
            {
                Parameters.Add("TipoVialidadSolicitanteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoVialidadSolicitanteID", DbType.Int32, TipoVialidadSolicitanteID));
            }
            if (F.Text.Input.IsNotNull(CalleSolicitante))
            {
                Parameters.Add("CalleSolicitante", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CalleSolicitante", DbType.String, CalleSolicitante));
            }
            if (F.Text.Input.IsNotNull(NumeroExteriorSolicitante))
            {
                Parameters.Add("NumeroExteriorSolicitante", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroExteriorSolicitante", DbType.String, NumeroExteriorSolicitante));
            }
            if (F.Text.Input.IsNotNull(NumeroInteriorSolicitante))
            {
                Parameters.Add("NumeroInteriorSolicitante", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroInteriorSolicitante", DbType.String, NumeroInteriorSolicitante));
            }
            if (F.Text.Input.IsNotNull(ReferenciaSolicitante))
            {
                Parameters.Add("ReferenciaSolicitante", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ReferenciaSolicitante", DbType.String, ReferenciaSolicitante));
            }
            if (F.Text.Input.IsNotNull(ModoConflicto))
            {
                Parameters.Add("ModoConflicto", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ModoConflicto", DbType.String, ModoConflicto));
            }
            if (F.Text.Input.IsNotNull(FechaConflicto))
            {
                Parameters.Add("FechaConflicto", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaConflicto", DbType.DateTime, FechaConflicto));
            }
            if (F.Text.Input.IsNotNull(LugarConflicto))
            {
                Parameters.Add("LugarConflicto", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@LugarConflicto", DbType.String, LugarConflicto));
            }
            if (F.Text.Input.IsNotNull(ClaveContraparte))
            {
                Parameters.Add("ClaveContraparte", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ClaveContraparte", DbType.String, ClaveContraparte));
            }
            if (F.Text.Input.IsNotNull(RazonSocialContraparte))
            {
                Parameters.Add("RazonSocialContraparte", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RazonSocialContraparte", DbType.String, RazonSocialContraparte));
            }
            if (F.Text.Input.IsNotNull(NombreComercialContraparte))
            {
                Parameters.Add("NombreComercialContraparte", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NombreComercialContraparte", DbType.String, NombreComercialContraparte));
            }
            if (F.Text.Input.IsNotNull(NombreContraparte))
            {
                Parameters.Add("NombreContraparte", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NombreContraparte", DbType.String, NombreContraparte));
            }
            if (F.Text.Input.IsNotNull(PrimerApellidoContraparte))
            {
                Parameters.Add("PrimerApellidoContraparte", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PrimerApellidoContraparte", DbType.String, PrimerApellidoContraparte));
            }
            if (F.Text.Input.IsNotNull(SegundoApellidoContraparte))
            {
                Parameters.Add("SegundoApellidoContraparte", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SegundoApellidoContraparte", DbType.String, SegundoApellidoContraparte));
            }
            if (F.Text.Input.IsNotNull(RamaEmpresaID))
            {
                Parameters.Add("RamaEmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RamaEmpresaID", DbType.Int16, RamaEmpresaID));
            }
            if (F.Text.Input.IsNotNull(GiroEmpresaID))
            {
                Parameters.Add("GiroEmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GiroEmpresaID", DbType.Int64, GiroEmpresaID));
            }
            if (F.Text.Input.IsNotNull(EntidadContraparteID))
            {
                Parameters.Add("EntidadContraparteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EntidadContraparteID", DbType.Int16, EntidadContraparteID));
            }
            if (F.Text.Input.IsNotNull(MunicipioContraparteID))
            {
                Parameters.Add("MunicipioContraparteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MunicipioContraparteID", DbType.Int16, MunicipioContraparteID));
            }
            if (F.Text.Input.IsNotNull(LocalidadContraparteID))
            {
                Parameters.Add("LocalidadContraparteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@LocalidadContraparteID", DbType.Int64, LocalidadContraparteID));
            }
            if (F.Text.Input.IsNotNull(CPContra))
            {
                Parameters.Add("CPContra", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CPContra", DbType.String, CPContra));
            }
            if (F.Text.Input.IsNotNull(ColoniaContraparte))
            {
                Parameters.Add("ColoniaContraparte", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ColoniaContraparte", DbType.String, ColoniaContraparte));
            }
            if (F.Text.Input.IsNotNull(TipoVialidadContraparteID))
            {
                Parameters.Add("TipoVialidadContraparteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoVialidadContraparteID", DbType.Int32, TipoVialidadContraparteID));
            }
            if (F.Text.Input.IsNotNull(CalleContraparte))
            {
                Parameters.Add("CalleContraparte", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CalleContraparte", DbType.String, CalleContraparte));
            }
            if (F.Text.Input.IsNotNull(NumeroExteriorContraparte))
            {
                Parameters.Add("NumeroExteriorContraparte", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroExteriorContraparte", DbType.String, NumeroExteriorContraparte));
            }
            if (F.Text.Input.IsNotNull(ReferenciaContraparte))
            {
                Parameters.Add("ReferenciaContraparte", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ReferenciaContraparte", DbType.String, ReferenciaContraparte));
            }
            if (F.Text.Input.IsNotNull(NumeroInteriorContraparte))
            {
                Parameters.Add("NumeroInteriorContraparte", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroInteriorContraparte", DbType.String, NumeroInteriorContraparte));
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
            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }
        }



        public void Prepare(object Accion, object SolicitudTemporalID, object UsuarioCaptura, object FechaCaptura)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
            if (F.Text.Input.IsNotNull(SolicitudTemporalID))
            {
                Parameters.Add("SolicitudTemporalID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudTemporalID", DbType.Int64, SolicitudTemporalID));
            }

            if (F.Text.Input.IsNotNull(UsuarioCaptura))
            {
                Parameters.Add("UsuarioCaptura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioCaptura", DbType.String, UsuarioCaptura));
            }

            if (F.Text.Input.IsNotNull(FechaCaptura))
            {
                Parameters.Add("FechaCaptura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaCaptura", DbType.String, FechaCaptura));
            }           

        }
    }
}
