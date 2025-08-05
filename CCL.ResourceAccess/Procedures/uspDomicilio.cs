using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;
using Microsoft.SqlServer;

namespace CCL.ResourceAccess.Procedures
{
    public class uspDomicilio : spBase
    {
        public uspDomicilio()
        {
            base.Name = "uspDomicilio";
        }

        public void Prepare(object Accion, object DomicilioID, object EntidadID, object MunicipioID, object LocalidadID, object Calle, object TipoVialidadID,
           object CP, object Colonia, object EsNuevaColonia, object NumeroExterior, object NumeroInterior, object ReferenciaCalles, object Observaciones,
           object Latitud, object Longitud, object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = 0;
            if (F.Text.Input.IsNotNull(ResultID))
            {
                Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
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
            if (F.Text.Input.IsNotNull(EsNuevaColonia))
            {
                Parameters.Add("EsNuevaColonia", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EsNuevaColonia", DbType.Boolean, EsNuevaColonia));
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
            if (F.Text.Input.IsNotNull(Observaciones))
            {
                Parameters.Add("Observaciones", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Observaciones", DbType.String, Observaciones));
            }
            if (F.Text.Input.IsNotNull(Latitud))
            {
                Parameters.Add("Latitud", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Latitud", DbType.String , Latitud));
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

        //buscar domicilio
        public void Prepare(object Accion, object LocalidadID, object Calle, object TipoVialidadID,
      object CP, object Colonia,  object NumeroExterior, object NumeroInterior, object ReferenciaCalles, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = 0;
            if (F.Text.Input.IsNotNull(ResultID))
            {
                Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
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
           
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

        }


        public void Prepare(object Accion, object DomicilioID, object CP)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = 0;
            if (F.Text.Input.IsNotNull(ResultID))
            {
                Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
            }
            if (F.Text.Input.IsNotNull(DomicilioID))
            {
                Parameters.Add("DomicilioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DomicilioID", DbType.Int64, DomicilioID));
            }
            if (F.Text.Input.IsNotNull(CP))
            {
                Parameters.Add("CP", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CP", DbType.String, CP));
            }
        }


        public void Prepare(object Accion, object DomicilioID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = 0;
            if (F.Text.Input.IsNotNull(ResultID))
            {
                Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));
            }
            if (F.Text.Input.IsNotNull(DomicilioID))
            {
                Parameters.Add("DomicilioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DomicilioID", DbType.Int64, DomicilioID));
            }
        }


    }
}
