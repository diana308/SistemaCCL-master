using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class PersonaBL : Persona
    {
        public List<Persona> GetCatalog()
        {

            CCL.ResourceAccess.Procedures.uspPersona spTS = new ResourceAccess.Procedures.uspPersona();
            int tipo = (Int16)DBAction.SELECT;

            try
            {
                #region Consultar el listado de Personas activas

                
                spTS.UseTransaction = false;

                spTS.Prepare(tipo, null);  // listar personas

                System.Data.DataSet ds = spTS.ToDataSet();
                spTS.CloseConnection();
                List<Persona> ListTipS = new List<Persona>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Persona p = new Persona();

                    p.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    p.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    p.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    try
                    {
                        p.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");                        
                    }
                    catch { p.SegundoApellido = string.Empty; }

                    p.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");

                    p.Correo = Convert.ToString(dr["Correo"] != null && dr["Correo"] != DBNull.Value ? dr["Correo"].ToString() : "");
                    p.FechaNacimiento = dr["FechaNacimiento"] != null && dr["FechaNacimiento"] != DBNull.Value ? Convert.ToDateTime(dr["FechaNacimiento"].ToString()) : DateTime.MinValue;
                    p.GeneroID = Convert.ToInt16(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"].ToString() : "0");
                    p.NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacion"]);
                    p.TelefonoCel = Convert.ToString(dr["TelefonoCel"] != null && dr["TelefonoCel"] != DBNull.Value ? dr["TelefonoCel"] : "");
                    p.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");

                    p.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    p.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? Convert.ToDateTime(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    p.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    p.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? Convert.ToDateTime(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    p.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");

                    p.Escolaridad = new Escolaridad();
                    p.Escolaridad.EscolaridadID = Convert.ToInt16(dr["EscolaridadID"] != null && dr["EscolaridadID"] != DBNull.Value ? dr["EscolaridadID"] : "0");
                    p.Escolaridad.Nombre = Convert.ToString(dr["Escolaridad"] != null && dr["Escolaridad"] != DBNull.Value ? dr["Escolaridad"].ToString() : "");

                    // p.Nacionalidad.NacionalidadID = Convert.ToInt16(dr["NacionalidadID"] != null && dr["NacionalidadID"] != DBNull.Value ? dr["NacionalidadID"] : 0);
                    p.Ocupacion = new Ocupacion();
                    p.Ocupacion.OcupacionID = Convert.ToInt16(dr["OcupacionID"] != null && dr["OcupacionID"] != DBNull.Value ? dr["OcupacionID"].ToString() : "0");
                    p.Ocupacion.Nombre = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : "");

                    p.EstadoCivil = new EstadoCivil();
                    p.EstadoCivil.EstadoCivilID = Convert.ToInt16(dr["EstadoCivilID"] != null && dr["EstadoCivilID"] != DBNull.Value ? dr["EstadoCivilID"] : "0");
                    p.EstadoCivil.Nombre = Convert.ToString(dr["EstadoCivil"] != null && dr["EstadoCivil"] != DBNull.Value ? dr["EstadoCivil"].ToString() : "");

                    p.NombreOcupacion = Convert.ToString(dr["NombreOcupacion"] != null && dr["NombreOcupacion"] != DBNull.Value ? dr["NombreOcupacion"].ToString() : "");
                    p.GrupoVulnerable = new GrupoVulnerable();
                    p.GrupoVulnerable.GrupoVulnerableID = Convert.ToInt16(dr["GrupoVulnerableID"] != null && dr["GrupoVulnerableID"] != DBNull.Value ? dr["GrupoVulnerableID"].ToString() : "0");
                    p.GrupoVulnerable.Nombre = Convert.ToString(dr["Grupo"] != null && dr["Grupo"] != DBNull.Value ? dr["Grupo"].ToString() : "");

                    p.TipoIdentificacion = new TipoIdentificacion();
                    p.TipoIdentificacion.TipoIdentificacionID = Convert.ToInt16(dr["TipoIdentificacionID"] != null && dr["TipoIdentificacionID"] != DBNull.Value ? dr["TipoIdentificacionID"].ToString() : "0");
                    p.TipoIdentificacion.Nombre = Convert.ToString(dr["TipoIdentificacion"] != null && dr["TipoIdentificacion"] != DBNull.Value ? dr["TipoIdentificacion"].ToString() : "");


                    p.Nacionalidad = new Nacionalidad(Convert.ToInt16(dr["NacionalidadID"] != null && dr["NacionalidadID"] != DBNull.Value ? dr["NacionalidadID"] : 0),
                        Convert.ToString(dr["Nacionalidad"] != null && dr["Nacionalidad"] != DBNull.Value ? dr["Nacionalidad"] : ""));

                    p.NombreNacionalidad = Convert.ToString(dr["NombreNacionalidad"] != null && dr["NombreNacionalidad"] != DBNull.Value ? dr["NombreNacionalidad"] : "");
                    try
                    {
                        p.EsRepProcurador = Convert.ToBoolean(dr["EsRepProcurador"] != null && dr["EsRepProcurador"] != DBNull.Value ? dr["EsRepProcurador"].ToString() : "false");
                    }
                    catch { p.EsRepProcurador = false;  }
                    

                    p.Domicilio = new Domicilio();
                    p.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    p.Domicilio.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");
                    p.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    p.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    p.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"].ToString() : "");
                    p.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"].ToString() : "");
                    p.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"].ToString() : "");
                    p.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"].ToString() : "");
                    p.Domicilio.Localidad = new Localidad();
                    p.Domicilio.Localidad.LocalidadID = Convert.ToInt64(dr["LocalidadID"] != null && dr["LocalidadID"] != DBNull.Value ? dr["LocalidadID"].ToString() : "0");
                    p.Domicilio.TipoVialidad = new TipoVialidad();
                    p.Domicilio.TipoVialidad.TipoVialidadID = Convert.ToInt32(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "0");
                    p.Domicilio.CPVal = new CP();
                    p.Domicilio.CPVal.Codigo = p.Domicilio.CP;


                    p.Buzon = new Buzon();
                    p.Buzon.Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"].ToString() : "");
                   
                    ListTipS.Add(p);


                }

                #endregion

                return ListTipS;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                try
                {
                    var l = new List<string>();

                    l.Add("----Error detectado Persona-------");
                    l.Add(ex.Message);
                    l.Add(ex.StackTrace);
                    System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                }
                catch { }
                return null;

            }
            finally
            {
                if (spTS != null)
                {
                    spTS.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTS.Dispose();
                }

            }




        }

        public Persona[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspPersona spP = new ResourceAccess.Procedures.uspPersona();

            try
            {
                #region Consultar el listado de nombres de Persona


                
                spP.UseTransaction = false;

                spP.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spP.ToDataSet();
                spP.CloseConnection();
                Persona[] ListP = new Persona[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Persona p = new Persona();

                    p.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    p.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    p.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    try
                    {
                        p.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    }
                    catch { p.SegundoApellido = string.Empty; }
                    p.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                    p.Correo = Convert.ToString(dr["Correo"] != null && dr["Correo"] != DBNull.Value ? dr["Correo"].ToString() : "");
                    p.FechaNacimiento = dr["FechaNacimiento"] != null && dr["FechaNacimiento"] != DBNull.Value ? Convert.ToDateTime(dr["FechaNacimiento"].ToString()) : DateTime.MinValue;
                    p.GeneroID = Convert.ToInt16(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"].ToString() : "0");
                    p.NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacion"]);
                    p.TelefonoCel = Convert.ToString(dr["TelefonoCel"] != null && dr["TelefonoCel"] != DBNull.Value ? dr["TelefonoCel"] : "");
                    p.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");

                    p.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    p.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? Convert.ToDateTime(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    p.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    p.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? Convert.ToDateTime(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    p.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");

                    p.Escolaridad = new Escolaridad();
                    p.Escolaridad.EscolaridadID = Convert.ToInt16(dr["EscolaridadID"] != null && dr["EscolaridadID"] != DBNull.Value ? dr["EscolaridadID"] : "0");
                    p.Escolaridad.Nombre = Convert.ToString(dr["Escolaridad"] != null && dr["Escolaridad"] != DBNull.Value ? dr["Escolaridad"].ToString() : "");

                    // p.Nacionalidad.NacionalidadID = Convert.ToInt16(dr["NacionalidadID"] != null && dr["NacionalidadID"] != DBNull.Value ? dr["NacionalidadID"] : 0);
                    p.Ocupacion = new Ocupacion();
                    p.Ocupacion.OcupacionID = Convert.ToInt16(dr["OcupacionID"] != null && dr["OcupacionID"] != DBNull.Value ? dr["OcupacionID"].ToString() : "0");
                    p.Ocupacion.Nombre = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : "");

                    p.EstadoCivil = new EstadoCivil();
                    p.EstadoCivil.EstadoCivilID = Convert.ToInt16(dr["EstadoCivilID"] != null && dr["EstadoCivilID"] != DBNull.Value ? dr["EstadoCivilID"] : "0");
                    p.EstadoCivil.Nombre = Convert.ToString(dr["EstadoCivil"] != null && dr["EstadoCivil"] != DBNull.Value ? dr["EstadoCivil"].ToString() : "");

                    p.NombreOcupacion = Convert.ToString(dr["NombreOcupacion"] != null && dr["NombreOcupacion"] != DBNull.Value ? dr["NombreOcupacion"].ToString() : "");
                    p.GrupoVulnerable = new GrupoVulnerable();
                    p.GrupoVulnerable.GrupoVulnerableID = Convert.ToInt16(dr["GrupoVulnerableID"] != null && dr["GrupoVulnerableID"] != DBNull.Value ? dr["GrupoVulnerableID"].ToString() : "0");
                    p.GrupoVulnerable.Nombre = Convert.ToString(dr["Grupo"] != null && dr["Grupo"] != DBNull.Value ? dr["Grupo"].ToString() : "");

                    p.TipoIdentificacion = new TipoIdentificacion();
                    p.TipoIdentificacion.TipoIdentificacionID = Convert.ToInt16(dr["TipoIdentificacionID"] != null && dr["TipoIdentificacionID"] != DBNull.Value ? dr["TipoIdentificacionID"].ToString() : "0");
                    p.TipoIdentificacion.Nombre = Convert.ToString(dr["TipoIdentificacion"] != null && dr["TipoIdentificacion"] != DBNull.Value ? dr["TipoIdentificacion"].ToString() : "");

                    p.Nacionalidad = new Nacionalidad(Convert.ToInt16(dr["NacionalidadID"] != null && dr["NacionalidadID"] != DBNull.Value ? dr["NacionalidadID"] : 0),
                        Convert.ToString(dr["Nacionalidad"] != null && dr["Nacionalidad"] != DBNull.Value ? dr["Nacionalidad"] : ""));


                    p.NombreNacionalidad = Convert.ToString(dr["NombreNacionalidad"] != null && dr["NombreNacionalidad"] != DBNull.Value ? dr["NombreNacionalidad"] : "");
                    try
                    {
                        p.EsRepProcurador = Convert.ToBoolean(dr["EsRepProcurador"] != null && dr["EsRepProcurador"] != DBNull.Value ? dr["EsRepProcurador"].ToString() : "false");
                    }
                    catch { p.EsRepProcurador = false; }

                    p.Domicilio = new Domicilio();
                    p.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    p.Domicilio.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");
                    p.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    p.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    p.Domicilio.ColoniaCapturada = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    p.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"].ToString() : "");
                    p.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"].ToString() : "");
                    p.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"].ToString() : "");
                    p.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"].ToString() : "");

                    p.Domicilio.Entidad = new Entidad();
                    p.Domicilio.Entidad.EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : "");
                    p.Domicilio.Entidad.Nombre = Convert.ToString(dr["Entidad"] != null && dr["Entidad"] != DBNull.Value ? dr["Entidad"].ToString() : "");

                    p.Domicilio.Municipio = new Municipio();
                    p.Domicilio.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "");
                    p.Domicilio.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"].ToString() : "");

                    p.Domicilio.Localidad = new Localidad();
                    p.Domicilio.Localidad.LocalidadID = Convert.ToInt64(dr["LocalidadID"] != null && dr["LocalidadID"] != DBNull.Value ? dr["LocalidadID"].ToString() : "0");
                    p.Domicilio.Localidad.NombreLocalidad = Convert.ToString(dr["Localidad"] != null && dr["Localidad"] != DBNull.Value ? dr["Localidad"].ToString() : "");

                    p.Domicilio.TipoVialidad = new TipoVialidad();
                    p.Domicilio.TipoVialidad.TipoVialidadID = Convert.ToInt32(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "0");
                    p.Domicilio.TipoVialidad.Nombre = Convert.ToString(dr["TipoVialidad"] != null && dr["TipoVialidad"] != DBNull.Value ? dr["TipoVialidad"].ToString() : "");

                    p.Domicilio.CPVal = new CP();
                    p.Domicilio.CPVal.Codigo = p.Domicilio.CP;
                    p.Domicilio.CPVal.Asenta = p.Domicilio.Colonia;
                    

                    ListP[i] = p;

                    i += 1;


                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListP;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                try
                {
                    var l = new List<string>();

                    l.Add("----Error detectado Persona-------");
                    l.Add(ex.Message);
                    l.Add(ex.StackTrace);
                    System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                }
                catch { }
                return null;

            }
            finally
            {
                if (spP != null)
                {
                    spP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spP.Dispose();
                }

            }

        }

        public Persona GetPersonaByCURP(string CURP)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            Persona Per = new Persona();
            CCL.ResourceAccess.Procedures.uspPersona spP = new ResourceAccess.Procedures.uspPersona();
            try
            {
                #region Consultar la Persona activas

                
                spP.UseTransaction = false;
                spP.Prepare(tipo, null, CURP);  // listar personas

                System.Data.DataSet ds = spP.ToDataSet();

                spP.CloseConnection();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Persona p = new Persona();

                    p.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    p.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    p.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    try
                    {
                        p.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    }catch { p.SegundoApellido = string.Empty; }
                    
                    p.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                    p.Correo = Convert.ToString(dr["Correo"] != null && dr["Correo"] != DBNull.Value ? dr["Correo"].ToString() : "");
                    p.FechaNacimiento = dr["FechaNacimiento"] != null && dr["FechaNacimiento"] != DBNull.Value ? Convert.ToDateTime(dr["FechaNacimiento"].ToString()) : DateTime.MinValue;
                    p.GeneroID = Convert.ToInt16(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"].ToString() : "0");
                    p.NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacion"]);
                    p.TelefonoCel = Convert.ToString(dr["TelefonoCel"] != null && dr["TelefonoCel"] != DBNull.Value ? dr["TelefonoCel"] : "");
                    p.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");

                    p.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    p.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? Convert.ToDateTime(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    p.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    p.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? Convert.ToDateTime(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    p.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");


                    p.Escolaridad = new Escolaridad();
                    p.Escolaridad.EscolaridadID = Convert.ToInt16(dr["EscolaridadID"] != null && dr["EscolaridadID"] != DBNull.Value ? dr["EscolaridadID"] : "0");
                    p.Escolaridad.Nombre = Convert.ToString(dr["Escolaridad"] != null && dr["Escolaridad"] != DBNull.Value ? dr["Escolaridad"].ToString() : "");

                    // p.Nacionalidad.NacionalidadID = Convert.ToInt16(dr["NacionalidadID"] != null && dr["NacionalidadID"] != DBNull.Value ? dr["NacionalidadID"] : 0);
                    p.Ocupacion = new Ocupacion();
                    p.Ocupacion.OcupacionID = Convert.ToInt16(dr["OcupacionID"] != null && dr["OcupacionID"] != DBNull.Value ? dr["OcupacionID"].ToString() : "0");
                    p.Ocupacion.Nombre = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : "");

                    p.EstadoCivil = new EstadoCivil();
                    p.EstadoCivil.EstadoCivilID = Convert.ToInt16(dr["EstadoCivilID"] != null && dr["EstadoCivilID"] != DBNull.Value ? dr["EstadoCivilID"] : "0");
                    p.EstadoCivil.Nombre = Convert.ToString(dr["EstadoCivil"] != null && dr["EstadoCivil"] != DBNull.Value ? dr["EstadoCivil"].ToString() : "");

                    p.NombreOcupacion = Convert.ToString(dr["NombreOcupacion"] != null && dr["NombreOcupacion"] != DBNull.Value ? dr["NombreOcupacion"].ToString() : "");
                    p.GrupoVulnerable = new GrupoVulnerable();
                    p.GrupoVulnerable.GrupoVulnerableID = Convert.ToInt16(dr["GrupoVulnerableID"] != null && dr["GrupoVulnerableID"] != DBNull.Value ? dr["GrupoVulnerableID"].ToString() : "0");
                    p.GrupoVulnerable.Nombre = Convert.ToString(dr["Grupo"] != null && dr["Grupo"] != DBNull.Value ? dr["Grupo"].ToString() : "");

                    p.TipoIdentificacion = new TipoIdentificacion();
                    p.TipoIdentificacion.TipoIdentificacionID = Convert.ToInt16(dr["TipoIdentificacionID"] != null && dr["TipoIdentificacionID"] != DBNull.Value ? dr["TipoIdentificacionID"].ToString() : "0");
                    p.TipoIdentificacion.Nombre = Convert.ToString(dr["TipoIdentificacion"] != null && dr["TipoIdentificacion"] != DBNull.Value ? dr["TipoIdentificacion"].ToString() : "");


                    p.Nacionalidad = new Nacionalidad(Convert.ToInt16(dr["NacionalidadID"] != null && dr["NacionalidadID"] != DBNull.Value ? dr["NacionalidadID"] : 0),
                        Convert.ToString(dr["Nacionalidad"] != null && dr["Nacionalidad"] != DBNull.Value ? dr["Nacionalidad"] : ""));

                    p.NombreNacionalidad = Convert.ToString(dr["NombreNacionalidad"] != null && dr["NombreNacionalidad"] != DBNull.Value ? dr["NombreNacionalidad"] : "");

                    try
                    {
                        p.EsRepProcurador = Convert.ToBoolean(dr["EsRepProcurador"] != null && dr["EsRepProcurador"] != DBNull.Value ? dr["EsRepProcurador"].ToString() : "false");
                    }
                    catch { p.EsRepProcurador = false; }

                    p.Domicilio = new Domicilio();
                    p.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    p.Domicilio.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");
                    p.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    p.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    p.Domicilio.ColoniaCapturada = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    p.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"].ToString() : "");
                    p.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"].ToString() : "");
                    p.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"].ToString() : "");
                    p.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"].ToString() : "");

                    //9 de marzo 2022
                    //Asignar representante para Persona si esta lo tiene
                    
                    p.Representante = new Representante();
                    p.Representante.Nombre = "";
                    p.Representante.PrimerApellido  = "";
                    p.Representante.SegundoApellido = "";
                    p.Representante.Personalidad = new Personalidad();
                    p.Representante.Personalidad.Nombre = "";   
         
                    Per = p;

                }

                #endregion

                return Per;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                try
                {
                    var l = new List<string>();

                    l.Add("----Error detectado Persona-------");
                    l.Add(ex.Message);
                    l.Add(ex.StackTrace);
                    System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                }
                catch { }
                return null;

            }
            finally
            {
                if (spP != null)
                {
                    spP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spP.Dispose();
                }

            }



        }


        //GetPersonaByNombre(string Nombre, string PrimerApellido, string SegundoApellido));
        public List<Persona> GetPersonaByNombre(string Nombre, string PrimerApellido, string SegundoApellido)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            //Persona Per = new Persona();
            CCL.ResourceAccess.Procedures.uspPersona spP = new ResourceAccess.Procedures.uspPersona();
            try
            {
                #region Consultar la Persona activas
                                
                spP.UseTransaction = false;
                spP.Prepare(tipo, (Nombre != "_" ? Nombre : null), 
                                  (PrimerApellido != "_" ?  PrimerApellido  : null), 
                                  (SegundoApellido != "_" ? SegundoApellido: null) );  // listar personas

                System.Data.DataSet ds = spP.ToDataSet();
                spP.CloseConnection();
                List<Persona> ListP = new List<Persona>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Persona p = new Persona();

                    p.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    p.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    p.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    try
                    {
                        p.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    }
                    catch { p.SegundoApellido = string.Empty; }

                    p.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                    p.Correo = Convert.ToString(dr["Correo"] != null && dr["Correo"] != DBNull.Value ? dr["Correo"].ToString() : "");
                    p.FechaNacimiento = dr["FechaNacimiento"] != null && dr["FechaNacimiento"] != DBNull.Value ? Convert.ToDateTime(dr["FechaNacimiento"].ToString()) : DateTime.MinValue;
                    p.GeneroID = Convert.ToInt16(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"].ToString() : "0");
                    p.NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacion"]);
                    p.TelefonoCel = Convert.ToString(dr["TelefonoCel"] != null && dr["TelefonoCel"] != DBNull.Value ? dr["TelefonoCel"] : "");
                    p.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");

                    p.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    p.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? Convert.ToDateTime(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    p.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    p.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? Convert.ToDateTime(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    p.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");


                    p.Escolaridad = new Escolaridad();
                    p.Escolaridad.EscolaridadID = Convert.ToInt16(dr["EscolaridadID"] != null && dr["EscolaridadID"] != DBNull.Value ? dr["EscolaridadID"] : "0");
                    p.Escolaridad.Nombre = Convert.ToString(dr["Escolaridad"] != null && dr["Escolaridad"] != DBNull.Value ? dr["Escolaridad"].ToString() : "");

                    // p.Nacionalidad.NacionalidadID = Convert.ToInt16(dr["NacionalidadID"] != null && dr["NacionalidadID"] != DBNull.Value ? dr["NacionalidadID"] : 0);
                    p.Ocupacion = new Ocupacion();
                    p.Ocupacion.OcupacionID = Convert.ToInt16(dr["OcupacionID"] != null && dr["OcupacionID"] != DBNull.Value ? dr["OcupacionID"].ToString() : "0");
                    p.Ocupacion.Nombre = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : "");

                    p.EstadoCivil = new EstadoCivil();
                    p.EstadoCivil.EstadoCivilID = Convert.ToInt16(dr["EstadoCivilID"] != null && dr["EstadoCivilID"] != DBNull.Value ? dr["EstadoCivilID"] : "0");
                    p.EstadoCivil.Nombre = Convert.ToString(dr["EstadoCivil"] != null && dr["EstadoCivil"] != DBNull.Value ? dr["EstadoCivil"].ToString() : "");

                    p.NombreOcupacion = Convert.ToString(dr["NombreOcupacion"] != null && dr["NombreOcupacion"] != DBNull.Value ? dr["NombreOcupacion"].ToString() : "");
                    p.GrupoVulnerable = new GrupoVulnerable();
                    p.GrupoVulnerable.GrupoVulnerableID = Convert.ToInt16(dr["GrupoVulnerableID"] != null && dr["GrupoVulnerableID"] != DBNull.Value ? dr["GrupoVulnerableID"].ToString() : "0");
                    p.GrupoVulnerable.Nombre = Convert.ToString(dr["Grupo"] != null && dr["Grupo"] != DBNull.Value ? dr["Grupo"].ToString() : "");

                    p.TipoIdentificacion = new TipoIdentificacion();
                    p.TipoIdentificacion.TipoIdentificacionID = Convert.ToInt16(dr["TipoIdentificacionID"] != null && dr["TipoIdentificacionID"] != DBNull.Value ? dr["TipoIdentificacionID"].ToString() : "0");
                    p.TipoIdentificacion.Nombre = Convert.ToString(dr["TipoIdentificacion"] != null && dr["TipoIdentificacion"] != DBNull.Value ? dr["TipoIdentificacion"].ToString() : "");


                    p.Nacionalidad = new Nacionalidad(Convert.ToInt16(dr["NacionalidadID"] != null && dr["NacionalidadID"] != DBNull.Value ? dr["NacionalidadID"] : 0),
                        Convert.ToString(dr["Nacionalidad"] != null && dr["Nacionalidad"] != DBNull.Value ? dr["Nacionalidad"] : ""));
                    p.NombreNacionalidad = Convert.ToString(dr["NombreNacionalidad"] != null && dr["NombreNacionalidad"] != DBNull.Value ? dr["NombreNacionalidad"] : "");

                    try
                    {
                        p.EsRepProcurador = Convert.ToBoolean(dr["EsRepProcurador"] != null && dr["EsRepProcurador"] != DBNull.Value ? dr["EsRepProcurador"].ToString() : "false");
                    }
                    catch { p.EsRepProcurador = false; }

                    p.Domicilio = new Domicilio();
                    p.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    p.Domicilio.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");
                    p.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    p.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    p.Domicilio.ColoniaCapturada = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    p.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"].ToString() : "");
                    p.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"].ToString() : "");
                    p.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"].ToString() : "");
                    p.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"].ToString() : "");
                    //Per = p;

                    ListP.Add(p);

                }

                #endregion

                return ListP;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                try
                {
                    var l = new List<string>();

                    l.Add("----Error detectado Persona-------");
                    l.Add(ex.Message);
                    l.Add(ex.StackTrace);
                    System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                }
                catch { }
                return null;

            }
            finally
            {
                if (spP != null)
                {
                    spP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spP.Dispose();
                }

            }

        }


        public List<Persona> GetPersonaByCURPNombre(string CURP, string Nombre, string PrimerApellido, string SegundoApellido)
        {
            int tipo = (Int16)DBAction.BUSCAR_SEGUNDA;
            //Persona Per = new Persona();
            CCL.ResourceAccess.Procedures.uspPersona spP = new ResourceAccess.Procedures.uspPersona();
            try
            {
                #region Consultar la Persona activas

                spP.UseTransaction = false;
                spP.Prepare(tipo, (CURP != "_" ? CURP : null),
                                  (Nombre != "_" ? Nombre : null),
                                  (PrimerApellido != "_" ? PrimerApellido : null),
                                  (SegundoApellido != "_" ? SegundoApellido : null));  // listar personas

                System.Data.DataSet ds = spP.ToDataSet();
                spP.CloseConnection();
                List<Persona> ListP = new List<Persona>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Persona p = new Persona();

                    p.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    p.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    p.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    try
                    {
                        p.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    }
                    catch { p.SegundoApellido = string.Empty; }

                    p.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                    p.Correo = Convert.ToString(dr["Correo"] != null && dr["Correo"] != DBNull.Value ? dr["Correo"].ToString() : "");
                    p.FechaNacimiento = dr["FechaNacimiento"] != null && dr["FechaNacimiento"] != DBNull.Value ? Convert.ToDateTime(dr["FechaNacimiento"].ToString()) : DateTime.MinValue;
                    p.GeneroID = Convert.ToInt16(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"].ToString() : "0");
                    p.NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacion"]);
                    p.TelefonoCel = Convert.ToString(dr["TelefonoCel"] != null && dr["TelefonoCel"] != DBNull.Value ? dr["TelefonoCel"] : "");
                    p.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");

                    p.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    p.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? Convert.ToDateTime(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    p.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    p.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? Convert.ToDateTime(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    p.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");


                    p.Escolaridad = new Escolaridad();
                    p.Escolaridad.EscolaridadID = Convert.ToInt16(dr["EscolaridadID"] != null && dr["EscolaridadID"] != DBNull.Value ? dr["EscolaridadID"] : "0");
                    p.Escolaridad.Nombre = Convert.ToString(dr["Escolaridad"] != null && dr["Escolaridad"] != DBNull.Value ? dr["Escolaridad"].ToString() : "");

                    // p.Nacionalidad.NacionalidadID = Convert.ToInt16(dr["NacionalidadID"] != null && dr["NacionalidadID"] != DBNull.Value ? dr["NacionalidadID"] : 0);
                    p.Ocupacion = new Ocupacion();
                    p.Ocupacion.OcupacionID = Convert.ToInt16(dr["OcupacionID"] != null && dr["OcupacionID"] != DBNull.Value ? dr["OcupacionID"].ToString() : "0");
                    p.Ocupacion.Nombre = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : "");

                    p.EstadoCivil = new EstadoCivil();
                    p.EstadoCivil.EstadoCivilID = Convert.ToInt16(dr["EstadoCivilID"] != null && dr["EstadoCivilID"] != DBNull.Value ? dr["EstadoCivilID"] : "0");
                    p.EstadoCivil.Nombre = Convert.ToString(dr["EstadoCivil"] != null && dr["EstadoCivil"] != DBNull.Value ? dr["EstadoCivil"].ToString() : "");

                    p.NombreOcupacion = Convert.ToString(dr["NombreOcupacion"] != null && dr["NombreOcupacion"] != DBNull.Value ? dr["NombreOcupacion"].ToString() : "");
                    p.GrupoVulnerable = new GrupoVulnerable();
                    p.GrupoVulnerable.GrupoVulnerableID = Convert.ToInt16(dr["GrupoVulnerableID"] != null && dr["GrupoVulnerableID"] != DBNull.Value ? dr["GrupoVulnerableID"].ToString() : "0");
                    p.GrupoVulnerable.Nombre = Convert.ToString(dr["Grupo"] != null && dr["Grupo"] != DBNull.Value ? dr["Grupo"].ToString() : "");

                    p.TipoIdentificacion = new TipoIdentificacion();
                    p.TipoIdentificacion.TipoIdentificacionID = Convert.ToInt16(dr["TipoIdentificacionID"] != null && dr["TipoIdentificacionID"] != DBNull.Value ? dr["TipoIdentificacionID"].ToString() : "0");
                    p.TipoIdentificacion.Nombre = Convert.ToString(dr["TipoIdentificacion"] != null && dr["TipoIdentificacion"] != DBNull.Value ? dr["TipoIdentificacion"].ToString() : "");


                    p.Nacionalidad = new Nacionalidad(Convert.ToInt16(dr["NacionalidadID"] != null && dr["NacionalidadID"] != DBNull.Value ? dr["NacionalidadID"] : 0),
                        Convert.ToString(dr["Nacionalidad"] != null && dr["Nacionalidad"] != DBNull.Value ? dr["Nacionalidad"] : ""));
                    p.NombreNacionalidad = Convert.ToString(dr["NombreNacionalidad"] != null && dr["NombreNacionalidad"] != DBNull.Value ? dr["NombreNacionalidad"] : "");

                    try
                    {
                        p.EsRepProcurador = Convert.ToBoolean(dr["EsRepProcurador"] != null && dr["EsRepProcurador"] != DBNull.Value ? dr["EsRepProcurador"].ToString() : "false");
                    }
                    catch { p.EsRepProcurador = false; }

                    p.Domicilio = new Domicilio();
                    p.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    p.Domicilio.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");
                    p.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    p.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    p.Domicilio.ColoniaCapturada = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    p.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"].ToString() : "");
                    p.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"].ToString() : "");
                    p.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"].ToString() : "");
                    p.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"].ToString() : "");
                    p.Domicilio.ReferenciaCalles = Convert.ToString(dr["ReferenciaCalles"] != null && dr["ReferenciaCalles"] != DBNull.Value ? dr["ReferenciaCalles"].ToString() : "");

                    p.Domicilio.TipoVialidad = new TipoVialidad();
                    p.Domicilio.TipoVialidad.TipoVialidadID = Convert.ToInt16(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"] : "0");
                    //Per = p;

                    ListP.Add(p);

                }

                #endregion

                return ListP;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                try
                {
                    var l = new List<string>();

                    l.Add("----Error detectado Persona-------");
                    l.Add(ex.Message);
                    l.Add(ex.StackTrace);
                    System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                }
                catch { }
                return null;

            }
            finally
            {
                if (spP != null)
                {
                    spP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spP.Dispose();
                }

            }

        }


        public Persona GetPersonaByPersonaID(string PersonaID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            Persona Per = new Persona();
            CCL.ResourceAccess.Procedures.uspPersona spP = new ResourceAccess.Procedures.uspPersona();
            try
            {
                #region Consultar la Persona activas


                spP.UseTransaction = false;
                spP.Prepare(tipo, Guid.Parse(PersonaID),null);  // listar personas

                System.Data.DataSet ds = spP.ToDataSet();

                spP.CloseConnection();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Persona p = new Persona();

                    p.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    p.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    p.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    try
                    {
                        p.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    }catch { p.SegundoApellido = ""; }                    
                    p.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                    p.Correo = Convert.ToString(dr["Correo"] != null && dr["Correo"] != DBNull.Value ? dr["Correo"].ToString() : "");
                    p.FechaNacimiento = dr["FechaNacimiento"] != null && dr["FechaNacimiento"] != DBNull.Value ? Convert.ToDateTime(dr["FechaNacimiento"].ToString()) : DateTime.MinValue;
                    p.GeneroID = Convert.ToInt16(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"].ToString() : "0");
                    p.NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacion"]);
                    p.TelefonoCel = Convert.ToString(dr["TelefonoCel"] != null && dr["TelefonoCel"] != DBNull.Value ? dr["TelefonoCel"] : "");
                    p.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");

                    p.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    p.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? Convert.ToDateTime(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    p.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    p.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? Convert.ToDateTime(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    p.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");


                    p.Escolaridad = new Escolaridad();
                    p.Escolaridad.EscolaridadID = Convert.ToInt16(dr["EscolaridadID"] != null && dr["EscolaridadID"] != DBNull.Value ? dr["EscolaridadID"] : "0");
                    p.Escolaridad.Nombre = Convert.ToString(dr["Escolaridad"] != null && dr["Escolaridad"] != DBNull.Value ? dr["Escolaridad"].ToString() : "");

                    // p.Nacionalidad.NacionalidadID = Convert.ToInt16(dr["NacionalidadID"] != null && dr["NacionalidadID"] != DBNull.Value ? dr["NacionalidadID"] : 0);
                    p.Ocupacion = new Ocupacion();
                    p.Ocupacion.OcupacionID = Convert.ToInt16(dr["OcupacionID"] != null && dr["OcupacionID"] != DBNull.Value ? dr["OcupacionID"].ToString() : "0");
                    p.Ocupacion.Nombre = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : "");

                    p.EstadoCivil = new EstadoCivil();
                    p.EstadoCivil.EstadoCivilID = Convert.ToInt16(dr["EstadoCivilID"] != null && dr["EstadoCivilID"] != DBNull.Value ? dr["EstadoCivilID"] : "0");
                    p.EstadoCivil.Nombre = Convert.ToString(dr["EstadoCivil"] != null && dr["EstadoCivil"] != DBNull.Value ? dr["EstadoCivil"].ToString() : "");

                    p.NombreOcupacion = Convert.ToString(dr["NombreOcupacion"] != null && dr["NombreOcupacion"] != DBNull.Value ? dr["NombreOcupacion"].ToString() : "");
                    p.GrupoVulnerable = new GrupoVulnerable();
                    p.GrupoVulnerable.GrupoVulnerableID = Convert.ToInt16(dr["GrupoVulnerableID"] != null && dr["GrupoVulnerableID"] != DBNull.Value ? dr["GrupoVulnerableID"].ToString() : "0");
                    p.GrupoVulnerable.Nombre = Convert.ToString(dr["Grupo"] != null && dr["Grupo"] != DBNull.Value ? dr["Grupo"].ToString() : "");

                    p.TipoIdentificacion = new TipoIdentificacion();
                    p.TipoIdentificacion.TipoIdentificacionID = Convert.ToInt16(dr["TipoIdentificacionID"] != null && dr["TipoIdentificacionID"] != DBNull.Value ? dr["TipoIdentificacionID"].ToString() : "0");
                    p.TipoIdentificacion.Nombre = Convert.ToString(dr["TipoIdentificacion"] != null && dr["TipoIdentificacion"] != DBNull.Value ? dr["TipoIdentificacion"].ToString() : "");


                    p.Nacionalidad = new Nacionalidad(Convert.ToInt16(dr["NacionalidadID"] != null && dr["NacionalidadID"] != DBNull.Value ? dr["NacionalidadID"] : 0),
                        Convert.ToString(dr["Nacionalidad"] != null && dr["Nacionalidad"] != DBNull.Value ? dr["Nacionalidad"] : ""));

                    p.NombreNacionalidad = Convert.ToString(dr["NombreNacionalidad"] != null && dr["NombreNacionalidad"] != DBNull.Value ? dr["NombreNacionalidad"] : "");

                    try
                    {
                        p.EsRepProcurador = Convert.ToBoolean(dr["EsRepProcurador"] != null && dr["EsRepProcurador"] != DBNull.Value ? dr["EsRepProcurador"].ToString() : "false");
                    }
                    catch { p.EsRepProcurador = false; }

                    p.Domicilio = new Domicilio();
                    p.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    p.Domicilio.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");
                    p.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    p.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    p.Domicilio.ColoniaCapturada = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    p.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"].ToString() : "");
                    try
                    {
                        p.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"].ToString() : "");
                    }
                    catch { p.Domicilio.NumeroInterior = ""; }
                    
                    p.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"].ToString() : "");
                    p.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"].ToString() : "");
                    Per = p;

                }

                #endregion

                return Per;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                try
                {
                    var l = new List<string>();

                    l.Add("----Error detectado Persona-------");
                    l.Add(ex.Message);
                    l.Add(ex.StackTrace);
                    System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                }
                catch { }
                return null;

            }
            finally
            {
                if (spP != null)
                {
                    spP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spP.Dispose();
                }

            }




        }


        public Persona GetPersonaByID(string ID)
        {
            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            Persona Per = new Persona();
            CCL.ResourceAccess.Procedures.uspPersona spP = new ResourceAccess.Procedures.uspPersona();
            try
            {
                #region Consultar la Persona activas


                spP.UseTransaction = false;
                spP.Prepare(tipo, Guid.Parse(ID), null);  // listar personas

                System.Data.DataSet ds = spP.ToDataSet();
                spP.CloseConnection();


                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Persona p = new Persona();

                    p.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    p.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    p.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    try
                    {
                        p.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    }
                    catch { p.SegundoApellido = ""; }
                    
                    p.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                    p.Correo = Convert.ToString(dr["Correo"] != null && dr["Correo"] != DBNull.Value ? dr["Correo"].ToString() : "");
                    p.FechaNacimiento = dr["FechaNacimiento"] != null && dr["FechaNacimiento"] != DBNull.Value ? Convert.ToDateTime(dr["FechaNacimiento"].ToString()) : DateTime.MinValue;
                    p.GeneroID = Convert.ToInt16(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"].ToString() : "0");
                    p.NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacion"]);
                    p.TelefonoCel = Convert.ToString(dr["TelefonoCel"] != null && dr["TelefonoCel"] != DBNull.Value ? dr["TelefonoCel"] : "");
                    p.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");

                    try
                    {
                        p.EsRepProcurador = Convert.ToBoolean(dr["EsRepProcurador"] != null && dr["EsRepProcurador"] != DBNull.Value ? dr["EsRepProcurador"].ToString() : "false");
                    }
                    catch { p.EsRepProcurador = false; }

                    p.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    p.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? Convert.ToDateTime(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    p.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    p.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? Convert.ToDateTime(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    p.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");
                    Per = p;

                }

                #endregion

                return Per;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                try
                {
                    var l = new List<string>();

                    l.Add("----Error detectado Persona-------");
                    l.Add(ex.Message);
                    l.Add(ex.StackTrace);
                    System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                }
                catch { }
                return null;

            }
            finally
            {
                if (spP != null)
                {
                    spP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spP.Dispose();
                }

            }




        }
        public Guid AddEntity(Persona persona)
        {
            bool result = false;
            Guid ResultID = Guid.Parse("00000000-0000-0000-0000-000000000000");
            ResourceAccess.Procedures.uspPersona spP = new ResourceAccess.Procedures.uspPersona();
            if (persona != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spP.UseTransaction = false;
                    //spP.ActiveTransaction = tran;
                    spP.Prepare(action, ResultID, null, persona.Nombre, persona.PrimerApellido, persona.SegundoApellido, persona.CURP,
                        persona.FechaNacimiento, persona.NumeroIdentificacion,
                        persona.TipoIdentificacion != null ? persona.TipoIdentificacion.TipoIdentificacionID : 0,
                        persona.GeneroID,
                        persona.Escolaridad != null ? persona.Escolaridad.EscolaridadID : 0,
                        persona.Nacionalidad != null ? persona.Nacionalidad.NacionalidadID : 0,
                        persona.NombreNacionalidad != null ? persona.NombreNacionalidad : string.Empty,
                        persona.Ocupacion != null ? persona.Ocupacion.OcupacionID : 0,
                        persona.NombreOcupacion != null ? persona.NombreOcupacion : "",
                        persona.EstadoCivil != null ? persona.EstadoCivil.EstadoCivilID : 0,
                        persona.GrupoVulnerable != null ? persona.GrupoVulnerable.GrupoVulnerableID : 0,
                        persona.Correo, persona.TelefonoCel, persona.UsuarioID, persona.EsRepProcurador,
                        persona.UsuarioCaptura, persona.FechaCaptura, persona.UsuarioModifico, persona.FechaModifico, persona.Activo);

                    spP.Execute();

                    ResultID = Guid.Parse(spP.Parameters["ResultID"].Value.ToString());
                    spP.CloseConnection();

                    //tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {
                    //if (tran != null)
                    //{
                    //    tran.Rollback();
                    //}

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    try
                    {
                        var l = new List<string>();

                        l.Add("----Error detectado Persona-------");
                        l.Add(ex.Message);
                        l.Add(ex.StackTrace);
                        System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                    }
                    catch { }
                    result = false;
                }
                finally
                {
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                    if (spP != null)
                    {
                        spP.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spP.Dispose();
                    }

                }
            }

            return ResultID;
        }


        public bool UpdateEntity(Persona persona)
        {
            bool result = false;
            Guid ResultID = Guid.NewGuid();
            ResourceAccess.Procedures.uspPersona spP = new ResourceAccess.Procedures.uspPersona();

            if (persona != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spP.UseTransaction = false;
                    //spP.ActiveTransaction = tran;
                    spP.Prepare(action, ResultID, persona.PersonaID, persona.Nombre, persona.PrimerApellido, persona.SegundoApellido, persona.CURP,
                        persona.FechaNacimiento, persona.NumeroIdentificacion,
                        persona.TipoIdentificacion != null ? persona.TipoIdentificacion.TipoIdentificacionID : 0,
                        persona.GeneroID,
                        persona.Escolaridad != null ? persona.Escolaridad.EscolaridadID : 0,
                        persona.Nacionalidad != null ? persona.Nacionalidad.NacionalidadID : 0,
                        persona.NombreNacionalidad != null ? persona.NombreNacionalidad : string.Empty,
                        persona.Ocupacion != null ? persona.Ocupacion.OcupacionID : 0,
                        persona.NombreOcupacion != null ? persona.NombreOcupacion : "",
                        persona.EstadoCivil != null ? persona.EstadoCivil.EstadoCivilID : 0,
                        persona.GrupoVulnerable != null ? persona.GrupoVulnerable.GrupoVulnerableID : 0,
                        persona.Correo, persona.TelefonoCel, persona.UsuarioID, persona.EsRepProcurador,
                        persona.UsuarioCaptura, persona.FechaCaptura, persona.UsuarioModifico, persona.FechaModifico, persona.Activo);

                    spP.Execute();

                    //tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {
                    //if (tran != null)
                    //{
                    //    tran.Rollback();
                    //}

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    try
                    {
                        var l = new List<string>();

                        l.Add("----Error detectado Persona-------");
                        l.Add(ex.Message);
                        l.Add(ex.StackTrace);
                        System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                    }
                    catch { }
                    result = false;
                }
                finally
                {
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                    if (spP != null)
                    {
                        spP.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spP.Dispose();
                    }

                }
            }

            return result;
        }

        public bool DeleteLogicEntity(Persona persona)
        {
            bool result = false;
            ResourceAccess.Procedures.uspPersona spP = new ResourceAccess.Procedures.uspPersona();

            if (persona != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spP.UseTransaction = false;
                    //spP.ActiveTransaction = tran;
                    spP.Prepare(action, persona.PersonaID);

                    spP.Execute();
                    spP.CloseConnection();                    //tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {
                    //if (tran != null)
                    //{
                    //    tran.Rollback();
                    //}

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    result = false;
                }
                finally
                {
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                    if (spP != null)
                    {
                        spP.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spP.Dispose();
                    }

                }
            }

            return result;
        }

        public Guid AddEntityPer(Persona persona)
        {
            bool result = false;
            Guid ResultID = Guid.NewGuid();
            ResourceAccess.Procedures.uspPersona spP = new ResourceAccess.Procedures.uspPersona();
            if (persona != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spP.UseTransaction = false;
                    //spP.ActiveTransaction = tran;
                    spP.Prepare(action, ResultID, null, persona.Nombre, persona.PrimerApellido, persona.SegundoApellido, persona.CURP,
                        persona.FechaNacimiento, persona.NumeroIdentificacion,
                        persona.TipoIdentificacion != null ? persona.TipoIdentificacion.TipoIdentificacionID : 0,
                        persona.GeneroID,
                        persona.Escolaridad != null ? persona.Escolaridad.EscolaridadID : 0,
                        persona.Nacionalidad != null ? persona.Nacionalidad.NacionalidadID : 0,
                        persona.Ocupacion != null ? persona.Ocupacion.OcupacionID : 0,
                        persona.NombreOcupacion != null ? persona.NombreOcupacion : "",
                        persona.GrupoVulnerable != null ? persona.GrupoVulnerable.GrupoVulnerableID : 0,
                        persona.Correo, persona.TelefonoCel, persona.UsuarioID, persona.EsRepProcurador,
                        persona.UsuarioCaptura, persona.FechaCaptura, persona.Activo);

                    spP.Execute();

                    ResultID = Guid.Parse(spP.Parameters["ResultID"].Value.ToString());
                    spP.CloseConnection();

                    //tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {
                    ////if (tran != null)
                    ////{
                    ////    tran.Rollback();
                    ////}

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    result = false;
                }
                finally
                {
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                    if (spP != null)
                    {
                        spP.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spP.Dispose();
                    }

                }
            }

            return ResultID;
        }


    }
}

