using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspPersona : spBase
    {
        public uspPersona()
        {
            base.Name = "uspPersona";
        }

        
        public void Prepare(object Accion, object PersonaID)
        {
            object ResultID = null;

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }


            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID));


            if (F.Text.Input.IsNotNull(PersonaID))
            {
                Parameters.Add("PersonaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PersonaID", DbType.Int64, PersonaID));
            }
        }


        public void Prepare(object Accion, object PersonaID, object CURP)
        {
            object ResultID = null;

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID));


            if (F.Text.Input.IsNotNull(PersonaID))
            {
                Parameters.Add("PersonaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PersonaID", DbType.Guid, PersonaID));
            }
            if (F.Text.Input.IsNotNull(CURP))
            {
                Parameters.Add("CURP", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CURP", DbType.String, CURP));
            }
        }


        public void Prepare(object Accion, object CURP, object Nombre, object PrimerApellido, object SegundoApellido)
        {
            object ResultID = null;

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID));

            if (F.Text.Input.IsNotNull(CURP))
            {
                Parameters.Add("CURP", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CURP", DbType.String, CURP));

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
        }


        public void Prepare(object Accion, object Nombre, object PrimerApellido, object SegundoApellido)
        {
            object ResultID = null;

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID));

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
        }

        public void Prepare(object Accion, object ResultID, object PersonaID, object Nombre, object PrimerApellido, object SegundoApellido, object CURP, object FechaNacimiento,
      object NumeroIdentificacion, object TipoIdentificacionID, object GeneroID, object EscolaridadID, object NacionalidadID, object OcupacionID,
      object NombreOcupacion, object GrupoVulnerableID, object Correo, object TelefonoCel, object UsuarioID, object EsRepProcurador,
      object UsuarioCaptura, object FechaCaptura, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(PersonaID))
            {
                Parameters.Add("PersonaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PersonaID", DbType.Guid, PersonaID));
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
            if (F.Text.Input.IsNotNull(CURP))
            {
                Parameters.Add("CURP", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CURP", DbType.String, CURP));
            }
            if (F.Text.Input.IsNotNull(FechaNacimiento))
            {
                Parameters.Add("FechaNacimiento", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaNacimiento", DbType.DateTime, FechaNacimiento));
            }
            if (F.Text.Input.IsNotNull(NumeroIdentificacion))
            {
                Parameters.Add("NumeroIdentificacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroIdentificacion", DbType.String, NumeroIdentificacion));
            }
            if (F.Text.Input.IsNotNull(TipoIdentificacionID))
            {
                Parameters.Add("TipoIdentificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoIdentificacionID", DbType.Int16, TipoIdentificacionID));
            }
            if (F.Text.Input.IsNotNull(GeneroID))
            {
                Parameters.Add("GeneroID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GeneroID", DbType.Int16, GeneroID));
            }
            if (F.Text.Input.IsNotNull(EscolaridadID))
            {
                Parameters.Add("EscolaridadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EscolaridadID", DbType.Int16, EscolaridadID));
            }
            if (F.Text.Input.IsNotNull(NacionalidadID))
            {
                Parameters.Add("NacionalidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NacionalidadID", DbType.Int16, NacionalidadID));
            }
            if (F.Text.Input.IsNotNull(OcupacionID))
            {
                Parameters.Add("OcupacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@OcupacionID", DbType.Int16, OcupacionID));
            }
            if (F.Text.Input.IsNotNull(NombreOcupacion))
            {
                Parameters.Add("NombreOcupacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NombreOcupacion", DbType.String, NombreOcupacion));
            }
            if (F.Text.Input.IsNotNull(GrupoVulnerableID))
            {
                Parameters.Add("GrupoVulnerableID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GrupoVulnerableID", DbType.Int16, GrupoVulnerableID));
            }
            if (F.Text.Input.IsNotNull(Correo))
            {
                Parameters.Add("Correo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Correo", DbType.String, Correo));
            }

            //if (F.Text.Input.IsNotNull(TelefonoFijo))
            //{
            //    Parameters.Add("TelefonoFijo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TelefonoFijo", DbType.String, TelefonoFijo));
            //}
            if (F.Text.Input.IsNotNull(TelefonoCel))
            {
                Parameters.Add("TelefonoCel", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TelefonoCel", DbType.String, TelefonoCel));
            }
            if (F.Text.Input.IsNotNull(UsuarioID))
            {
                Parameters.Add("UsuarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioID", DbType.Int64, UsuarioID));
            }

            if (F.Text.Input.IsNotNull(EsRepProcurador))
            {
                Parameters.Add("EsRepProcurador", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EsRepProcurador", DbType.Boolean, EsRepProcurador));
            }

            if (F.Text.Input.IsNotNull(UsuarioCaptura))
            {
                Parameters.Add("UsuarioCaptura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioCaptura", DbType.String, UsuarioCaptura));
            }
            if (F.Text.Input.IsNotNull(FechaCaptura))
            {
                Parameters.Add("FechaCaptura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaCaptura", DbType.DateTime, FechaCaptura));
            }


            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

        }


        public void Prepare(object Accion, object ResultID, object PersonaID, object Nombre, object PrimerApellido, object SegundoApellido, object CURP, object FechaNacimiento,
           object NumeroIdentificacion, object TipoIdentificacionID, object GeneroID, object EscolaridadID, object NacionalidadID, object Nacionalidad, object OcupacionID,
           object NombreOcupacion, object EstadoCivilID, object GrupoVulnerableID, object Correo, object TelefonoCel, object UsuarioID, object EsRepProcurador,
           object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Guid, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(PersonaID))
            {
                Parameters.Add("PersonaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PersonaID", DbType.Guid, PersonaID));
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
            if (F.Text.Input.IsNotNull(CURP))
            {
                Parameters.Add("CURP", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CURP", DbType.String, CURP));
            }
            if (F.Text.Input.IsNotNull(FechaNacimiento))
            {
                Parameters.Add("FechaNacimiento", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaNacimiento", DbType.DateTime, FechaNacimiento));
            }
            if (F.Text.Input.IsNotNull(NumeroIdentificacion))
            {
                Parameters.Add("NumeroIdentificacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroIdentificacion", DbType.String, NumeroIdentificacion));
            }
            if (F.Text.Input.IsNotNull(TipoIdentificacionID))
            {
                Parameters.Add("TipoIdentificacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoIdentificacionID", DbType.Int16, TipoIdentificacionID));
            }
            if (F.Text.Input.IsNotNull(GeneroID))
            {
                Parameters.Add("GeneroID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GeneroID", DbType.Int16, GeneroID));
            }
            if (F.Text.Input.IsNotNull(EscolaridadID))
            {
                Parameters.Add("EscolaridadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EscolaridadID", DbType.Int16, EscolaridadID));
            }
            if (F.Text.Input.IsNotNull(NacionalidadID))
            {
                Parameters.Add("NacionalidadID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NacionalidadID", DbType.Int16, NacionalidadID));
            }
            if (F.Text.Input.IsNotNull(Nacionalidad))
            {
                Parameters.Add("Nacionalidad", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Nacionalidad", DbType.String, Nacionalidad));
            }
            if (F.Text.Input.IsNotNull(OcupacionID))
            {
                Parameters.Add("OcupacionID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@OcupacionID", DbType.Int16, OcupacionID));
            }
            if (F.Text.Input.IsNotNull(NombreOcupacion))
            {
                Parameters.Add("NombreOcupacion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NombreOcupacion", DbType.String, NombreOcupacion));
            }
            if (F.Text.Input.IsNotNull(EstadoCivilID))
            {
                Parameters.Add("EstadoCivilID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EstadoCivilID", DbType.Int16, EstadoCivilID));
            }
            if (F.Text.Input.IsNotNull(GrupoVulnerableID))
            {
                Parameters.Add("GrupoVulnerableID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@GrupoVulnerableID", DbType.Int16, GrupoVulnerableID));
            }
            if (F.Text.Input.IsNotNull(Correo))
            {
                Parameters.Add("Correo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Correo", DbType.String, Correo));
            }

            //if (F.Text.Input.IsNotNull(TelefonoFijo))
            //{
            //    Parameters.Add("TelefonoFijo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TelefonoFijo", DbType.String, TelefonoFijo));
            //}
            if (F.Text.Input.IsNotNull(TelefonoCel))
            {
                Parameters.Add("TelefonoCel", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TelefonoCel", DbType.String, TelefonoCel));
            }

            //if (F.Text.Input.IsNotNull(DomicilioID))
            //{
            //    Parameters.Add("DomicilioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@DomicilioID", DbType.Int64, DomicilioID));
            //}
            if (F.Text.Input.IsNotNull(UsuarioID))
            {
                Parameters.Add("UsuarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioID", DbType.Int64, UsuarioID));
            }

            if (F.Text.Input.IsNotNull(EsRepProcurador))
            {
                Parameters.Add("EsRepProcurador", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EsRepProcurador", DbType.Boolean, EsRepProcurador));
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


    
    }

}
