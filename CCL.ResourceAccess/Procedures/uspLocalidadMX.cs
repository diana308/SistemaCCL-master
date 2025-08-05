using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspLocalidadMX : spBase
    {
        public uspLocalidadMX()
        {
            base.Name = "uspLocalidadMX";
        }

        public void Prepare(object Accion, object LocalidadID, object EntidadID, object MunicipioID, object TipoCobertura, object ClaveLocalidad, object NombreLocalidad,
           object PoblacionTotal, object VivienParticHabitadas, object NoDisponeAguaEntubada, object NoDisponenDrenaje, object NoDisponenEnergiaElec, object ConPisoTierra,
           object VivieParticHabitadasNOSanitario, object GradoMarginacion, object Estatus, object Iter2010, object CreaPosterior2010,
           object CoberturaPDZP, object Ambito, object GradoRezagoSocial,
           object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(LocalidadID))
            {
                Parameters.Add("LocalidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@LocalidadID", DbType.Int64, LocalidadID));
            }
            if (F.Text.Input.IsNotNull(EntidadID))
            {
                Parameters.Add("EntidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EntidadID", DbType.String, EntidadID));
            }
            if (F.Text.Input.IsNotNull(MunicipioID))
            {
                Parameters.Add("MunicipioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MunicipioID", DbType.String, MunicipioID));
            }

            if (F.Text.Input.IsNotNull(TipoCobertura))
            {
                Parameters.Add("TipoCobertura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoCobertura", DbType.String, TipoCobertura));
            }

            if (F.Text.Input.IsNotNull(ClaveLocalidad))
            {
                Parameters.Add("ClaveLocalidad", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ClaveLocalidad", DbType.String, ClaveLocalidad));
            }
            if (F.Text.Input.IsNotNull(NombreLocalidad))
            {
                Parameters.Add("NombreLocalidad", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NombreLocalidad", DbType.String, NombreLocalidad));
            }

            if (F.Text.Input.IsNotNull(PoblacionTotal))
            {
                Parameters.Add("PoblacionTotal", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PoblacionTotal", DbType.Int32, PoblacionTotal));
            }

            if (F.Text.Input.IsNotNull(VivienParticHabitadas))
            {
                Parameters.Add("VivienParticHabitadas", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@VivienParticHabitadas", DbType.Int32, VivienParticHabitadas));
            }

            if (F.Text.Input.IsNotNull(NoDisponeAguaEntubada))
            {
                Parameters.Add("NoDisponeAguaEntubada", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NoDisponeAguaEntubada", DbType.Int32, NoDisponeAguaEntubada));
            }

            if (F.Text.Input.IsNotNull(NoDisponenDrenaje))
            {
                Parameters.Add("NoDisponenDrenaje", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NoDisponenDrenaje", DbType.Int32, NoDisponenDrenaje));
            }

            if (F.Text.Input.IsNotNull(NoDisponenEnergiaElec))
            {
                Parameters.Add("NoDisponenEnergiaElec", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NoDisponenEnergiaElec", DbType.Int32, NoDisponenEnergiaElec));
            }

            if (F.Text.Input.IsNotNull(ConPisoTierra))
            {
                Parameters.Add("ConPisoTierra", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConPisoTierra", DbType.Int32, ConPisoTierra));
            }

            if (F.Text.Input.IsNotNull(VivieParticHabitadasNOSanitario))
            {
                Parameters.Add("VivieParticHabitadasNOSanitario", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@VivieParticHabitadasNOSanitario", DbType.Int32, VivieParticHabitadasNOSanitario));
            }

            if (F.Text.Input.IsNotNull(GradoMarginacion))
            {
                Parameters.Add("GradoMarginacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GradoMarginacion", DbType.String, GradoMarginacion));
            }

            if (F.Text.Input.IsNotNull(Estatus))
            {
                Parameters.Add("Estatus", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Estatus", DbType.String, Estatus));
            }

            if (F.Text.Input.IsNotNull(Iter2010))
            {
                Parameters.Add("Iter2010", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Iter2010", DbType.String, Iter2010));
            }

            if (F.Text.Input.IsNotNull(CreaPosterior2010))
            {
                Parameters.Add("CreaPosterior2010", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CreaPosterior2010", DbType.String, CreaPosterior2010));
            }

            if (F.Text.Input.IsNotNull(CoberturaPDZP))
            {
                Parameters.Add("CoberturaPDZP", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CoberturaPDZP", DbType.String, CoberturaPDZP));
            }
            if (F.Text.Input.IsNotNull(Ambito))
            {
                Parameters.Add("Ambito", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Ambito", DbType.String, Ambito));
            }
            if (F.Text.Input.IsNotNull(GradoRezagoSocial))
            {
                Parameters.Add("GradoRezagoSocial", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GradoRezagoSocial", DbType.String, GradoRezagoSocial));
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


        public void Prepare(object Accion, object LocalidadID, object EntidadID, object MunicipioID, object NombreLocalidad)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(LocalidadID))
            {
                Parameters.Add("LocalidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@LocalidadID", DbType.Int64, LocalidadID));
            }
            if (F.Text.Input.IsNotNull(EntidadID))
            {
                Parameters.Add("EntidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EntidadID", DbType.String, EntidadID));
            }
            if (F.Text.Input.IsNotNull(MunicipioID))
            {
                Parameters.Add("MunicipioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MunicipioID", DbType.String, MunicipioID));
            }

            if (F.Text.Input.IsNotNull(NombreLocalidad))
            {
                Parameters.Add("NombreLocalidad", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NombreLocalidad", DbType.String, NombreLocalidad));
            }
        }



        public void Prepare(object Accion, object LocalidadID, object EntidadID, object MunicipioID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(LocalidadID))
            {
                Parameters.Add("LocalidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@LocalidadID", DbType.Int64, LocalidadID));
            }
            if (F.Text.Input.IsNotNull(EntidadID))
            {
                Parameters.Add("EntidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EntidadID", DbType.String, EntidadID));
            }
            if (F.Text.Input.IsNotNull(MunicipioID))
            {
                Parameters.Add("MunicipioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MunicipioID", DbType.String, MunicipioID));
            }
        }

        public void Prepare(object Accion, object LocalidadID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            if (F.Text.Input.IsNotNull(LocalidadID))
            {
                Parameters.Add("LocalidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@LocalidadID", DbType.Int64, LocalidadID));
            }
        }

    }
}
