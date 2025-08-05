using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class PrecapturaSolicitudBL
    {

        public Solicitud GetPrecapturaSolicitudByID(string SolicitudID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspPrecapturaSolicitud spS = new ResourceAccess.Procedures.uspPrecapturaSolicitud();

            try
            {
                #region Consultar la Solicitud


                spS.UseTransaction = false;

                spS.Prepare(tipo, Guid.Parse(SolicitudID));  // CONSULTAR solicitud

                System.Data.DataSet ds = spS.ToDataSet();
                spS.CloseConnection();

                Solicitud S = new Solicitud();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    S = new Solicitud()
                    {
                        SolicitudID = Guid.Parse(dr["PrecapturaSolicitudID"] != null && dr["PrecapturaSolicitudID"] != DBNull.Value ? dr["PrecapturaSolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        FolioSolicitud = Convert.ToString(dr["FolioSolicitud"] != null && dr["FolioSolicitud"] != DBNull.Value ? dr["FolioSolicitud"].ToString() : ""),
                        NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"].ToString() : ""),
                        FechaHoraSolicitud = dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaHoraSolicitud"].ToString()) : DateTime.MinValue,
                        FechaConflicto = dr["FechaConflicto"] != null && dr["FechaConflicto"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaConflicto"].ToString()) : DateTime.MinValue,
                        ModoConflicto = Convert.ToString(dr["ModoConflicto"] != null && dr["ModoConflicto"] != DBNull.Value ? dr["ModoConflicto"].ToString() : ""),
                        LugarConflicto = Convert.ToString(dr["LugarConflicto"] != null && dr["LugarConflicto"] != DBNull.Value ? dr["LugarConflicto"].ToString() : ""),
                        Ocupacion = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : ""),
                        EsCompetenciaCentro = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"].ToString() : "0"),
                        SePresentaronAmbos = bool.Parse(dr["SePresentaronAmbos"] != null && dr["SePresentaronAmbos"] != DBNull.Value ? dr["SePresentaronAmbos"].ToString() : "false"),
                        SolicitanteEntregaCitatorio = bool.Parse(dr["SolicitanteEntregaCitatorio"] != null && dr["SolicitanteEntregaCitatorio"] != DBNull.Value ? dr["SolicitanteEntregaCitatorio"].ToString() : "false"),
                        EsCasoExcepcion = bool.Parse(dr["EsCasoExcepcion"] != null && dr["EsCasoExcepcion"] != DBNull.Value ? dr["EsCasoExcepcion"].ToString() : "false"),
                        MotivoNoCompetencia = Convert.ToString(dr["MotivoNoCompetencia"] != null && dr["MotivoNoCompetencia"] != DBNull.Value ? dr["MotivoNoCompetencia"].ToString() : ""),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : ""),
                        FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : ""),
                        FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                        Activo = Convert.ToInt16(dr["Activo"])
                    };

                    S.TipoConflicto = new TipoConflicto();
                    S.TipoConflicto.TipoConflictoID = Convert.ToInt16(dr["TipoConflictoID"] != null && dr["TipoConflictoID"] != DBNull.Value ? dr["TipoConflictoID"].ToString() : "0");
                    S.TipoConflicto.Nombre = Convert.ToString(dr["TipoConflicto"] != null && dr["TipoConflicto"] != DBNull.Value ? dr["TipoConflicto"].ToString() : "");

                    S.Excepcion = new Excepcion();
                    S.Excepcion.ExcepcionID = Convert.ToInt16(dr["ExcepcionID"] != null && dr["ExcepcionID"] != DBNull.Value ? dr["ExcepcionID"].ToString() : "0");
                    S.Excepcion.Nombre = Convert.ToString(dr["Excepcion"] != null && dr["Excepcion"] != DBNull.Value ? dr["Excepcion"].ToString() : "");


                    S.EstatusSolicitud = new EstatusSolicitud();
                    S.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"].ToString() : "0");
                    S.EstatusSolicitud.Nombre = Convert.ToString(dr["EstatusSolicitud"] != null && dr["EstatusSolicitud"] != DBNull.Value ? dr["EstatusSolicitud"].ToString() : "");

                    S.SedeOrigen = new Sede();
                    S.SedeOrigen.SedeID = Convert.ToInt16(dr["SedeOrigenID"] != null && dr["SedeOrigenID"] != DBNull.Value ? dr["SedeOrigenID"].ToString() : "0");

                    S.SedeCompetencia = new Sede();
                    S.SedeCompetencia.SedeID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"].ToString() : "0");
                    S.SedeCompetencia.Nombre = dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"].ToString() : "";

                    S.Solicitantes = new List<Solicitante>();
                    Solicitante Soli = new Solicitante();

                    Soli.SolicitanteID = Guid.Parse(dr["PrecapturaSolicitanteID"] != null && dr["PrecapturaSolicitanteID"] != DBNull.Value ? dr["PrecapturaSolicitanteID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    Soli.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                    Soli.EsEmpleado = Convert.ToInt16(dr["EsEmpleado"] != null && dr["EsEmpleado"] != DBNull.Value ? dr["EsEmpleado"].ToString() : "0");

                    Soli.Domicilio = new Domicilio();
                    Soli.Domicilio.DomicilioID = Convert.ToInt64(dr["PrecapturaDomicilioID"] != null && dr["PrecapturaDomicilioID"] != DBNull.Value ? dr["PrecapturaDomicilioID"].ToString() : "0");
                    Soli.Domicilio.CP = Convert.ToString(dr["CPSolicitante"] != null && dr["CPSolicitante"] != DBNull.Value ? dr["CPSolicitante"].ToString() : "");
                    Soli.Domicilio.Calle = Convert.ToString(dr["CalleSolicitante"] != null && dr["CalleSolicitante"] != DBNull.Value ? dr["CalleSolicitante"].ToString() : "");

                    Soli.Domicilio.Colonia = Convert.ToString(dr["ColoniaSolicitante"] != null && dr["ColoniaSolicitante"] != DBNull.Value ? dr["ColoniaSolicitante"].ToString() : "");
                    Soli.Domicilio.ColoniaCapturada = Convert.ToString(dr["ColoniaSolicitante"] != null && dr["ColoniaSolicitante"] != DBNull.Value ? dr["ColoniaSolicitante"].ToString() : "");
                    Soli.Domicilio.NumeroExterior = Convert.ToString(dr["NumExtSolicitante"] != null && dr["NumExtSolicitante"] != DBNull.Value ? dr["NumExtSolicitante"].ToString() : "");
                    Soli.Domicilio.NumeroInterior = Convert.ToString(dr["NumIntSolicitante"] != null && dr["NumIntSolicitante"] != DBNull.Value ? dr["NumIntSolicitante"].ToString() : "");

                    Soli.Domicilio.ReferenciaCalles = Convert.ToString(dr["ReferenciaSolicitante"] != null && dr["ReferenciaSolicitante"] != DBNull.Value ? dr["ReferenciaSolicitante"].ToString() : "");
                    Soli.Domicilio.Entidad = new Entidad();
                    Soli.Domicilio.Entidad.EntidadID = Convert.ToString(dr["EntidadIDSolicitante"] != null && dr["EntidadIDSolicitante"] != DBNull.Value ? dr["EntidadIDSolicitante"].ToString() : "");
                    Soli.Domicilio.Entidad.Nombre = Convert.ToString(dr["EntidadSolicitante"] != null && dr["EntidadSolicitante"] != DBNull.Value ? dr["EntidadSolicitante"].ToString() : "");
                    Soli.Domicilio.Municipio = new Municipio();
                    Soli.Domicilio.Municipio.MunicipioID = Convert.ToString(dr["MunicipioIDSolicitante"] != null && dr["MunicipioIDSolicitante"] != DBNull.Value ? dr["MunicipioIDSolicitante"].ToString() : "");
                    Soli.Domicilio.Municipio.Nombre = Convert.ToString(dr["MunicipioSolicitante"] != null && dr["MunicipioSolicitante"] != DBNull.Value ? dr["MunicipioSolicitante"].ToString() : "");
                    Soli.Domicilio.TipoVialidad = new TipoVialidad();
                    Soli.Domicilio.TipoVialidad.TipoVialidadID = int.Parse(dr["TipoVialIDSolicitante"] != null && dr["TipoVialIDSolicitante"] != DBNull.Value ? dr["TipoVialIDSolicitante"].ToString() : "0");
                    Soli.Domicilio.TipoVialidad.Nombre = Convert.ToString(dr["TipoVialSolicitante"] != null && dr["TipoVialSolicitante"] != DBNull.Value ? dr["TipoVialSolicitante"].ToString() : "");


                    Soli.Persona = new Persona();
                    Soli.Persona.PersonaID = dr["PrecapturaPersonaID"] != null && dr["PrecapturaPersonaID"] != DBNull.Value ? Guid.Parse(dr["PrecapturaPersonaID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000");
                    Soli.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                    Soli.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    Soli.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    Soli.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    Soli.Persona.Correo = Convert.ToString(dr["CorreoPersona"] != null && dr["CorreoPersona"] != DBNull.Value ? dr["CorreoPersona"].ToString() : "");
                    Soli.Persona.TelefonoCel = Convert.ToString(dr["TelefonoPersona"] != null && dr["TelefonoPersona"] != DBNull.Value ? dr["TelefonoPersona"].ToString() : "");
                    Soli.Persona.NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacion"] != null && dr["NumeroIdentificacion"] != DBNull.Value ? dr["NumeroIdentificacion"].ToString() : "");

                    Soli.Persona.GeneroID = Convert.ToInt16(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"].ToString() : "0");

                    Soli.Persona.GrupoVulnerable = new GrupoVulnerable();
                    Soli.Persona.GrupoVulnerable.GrupoVulnerableID = Convert.ToInt16(dr["GrupoVulnerableID"] != null && dr["GrupoVulnerableID"] != DBNull.Value ? dr["GrupoVulnerableID"].ToString() : "0");
                    Soli.Persona.GrupoVulnerable.Nombre = Convert.ToString(dr["GrupoVulnerable"] != null && dr["GrupoVulnerable"] != DBNull.Value ? dr["GrupoVulnerable"].ToString() : "0");

                    Soli.Persona.Nacionalidad = new Nacionalidad();
                    Soli.Persona.Nacionalidad.NacionalidadID = Convert.ToInt16(dr["NacionalidadID"] != null && dr["NacionalidadID"] != DBNull.Value ? dr["NacionalidadID"].ToString() : "0");
                    Soli.Persona.Nacionalidad.Nombre = Convert.ToString(dr["Nacionalidad"] != null && dr["Nacionalidad"] != DBNull.Value ? dr["Nacionalidad"].ToString() : "");

                    Soli.Persona.Escolaridad = new Escolaridad();
                    Soli.Persona.Escolaridad.EscolaridadID = Convert.ToInt16(dr["EscolaridadID"] != null && dr["EscolaridadID"] != DBNull.Value ? dr["EscolaridadID"].ToString() : "0");
                    Soli.Persona.Escolaridad.Nombre = Convert.ToString(dr["Escolaridad"] != null && dr["Escolaridad"] != DBNull.Value ? dr["Escolaridad"].ToString() : "");

                    Soli.Persona.EstadoCivil = new EstadoCivil();
                    Soli.Persona.EstadoCivil.EstadoCivilID = Convert.ToInt16(dr["EstadoCivilID"] != null && dr["EstadoCivilID"] != DBNull.Value ? dr["EstadoCivilID"].ToString() : "0");
                    Soli.Persona.EstadoCivil.Nombre = Convert.ToString(dr["EstadoCivil"] != null && dr["EstadoCivil"] != DBNull.Value ? dr["EstadoCivil"].ToString() : "");

                    Soli.Persona.NombreOcupacion = Convert.ToString(dr["NombreOcupacion"] != null && dr["NombreOcupacion"] != DBNull.Value ? dr["NombreOcupacion"].ToString() : "");

                    Soli.Persona.TipoIdentificacion = new TipoIdentificacion();
                    Soli.Persona.TipoIdentificacion.TipoIdentificacionID = Convert.ToInt16(dr["TipoIdentificacionID"] != null && dr["TipoIdentificacionID"] != DBNull.Value ? dr["TipoIdentificacionID"].ToString() : "0");
                    Soli.Persona.TipoIdentificacion.Nombre = Convert.ToString(dr["TipoIdentificacion"] != null && dr["TipoIdentificacion"] != DBNull.Value ? dr["TipoIdentificacion"].ToString() : "");

                    Soli.Persona.Domicilio = new Domicilio();
                    Soli.Persona.Domicilio.DomicilioID = Convert.ToInt64(dr["PrecapturaDomicilioIDPersona"] != null && dr["PrecapturaDomicilioIDPersona"] != DBNull.Value ? dr["PrecapturaDomicilioIDPersona"].ToString() : "0");
                    Soli.Persona.Domicilio.CP = Convert.ToString(dr["CPPersona"] != null && dr["CPPersona"] != DBNull.Value ? dr["CPPersona"].ToString() : "");
                    Soli.Persona.Domicilio.CPVal = new CP();
                    Soli.Persona.Domicilio.CPVal.CodPos = Convert.ToString(dr["CPPersona"] != null && dr["CPPersona"] != DBNull.Value ? dr["CPPersona"].ToString() : "");
                    Soli.Persona.Domicilio.CPVal.Asenta = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    Soli.Persona.Domicilio.TipoVialidad = new TipoVialidad();
                    Soli.Persona.Domicilio.TipoVialidad.TipoVialidadID = Convert.ToInt32(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "0");
                    Soli.Persona.Domicilio.Calle = Convert.ToString(dr["CallePersona"] != null && dr["CallePersona"] != DBNull.Value ? dr["CallePersona"].ToString() : "");
                    Soli.Persona.Domicilio.Colonia = Convert.ToString(dr["ColoniaPersona"] != null && dr["ColoniaPersona"] != DBNull.Value ? dr["ColoniaPersona"].ToString() : "");
                    Soli.Persona.Domicilio.ColoniaCapturada = Convert.ToString(dr["ColoniaPersona"] != null && dr["ColoniaPersona"] != DBNull.Value ? dr["ColoniaPersona"].ToString() : "");
                    Soli.Persona.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExteriorPersona"] != null && dr["NumeroExteriorPersona"] != DBNull.Value ? dr["NumeroExteriorPersona"].ToString() : "");
                    Soli.Persona.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroInteriorPersona"] != null && dr["NumeroInteriorPersona"] != DBNull.Value ? dr["NumeroInteriorPersona"].ToString() : "");
                    Soli.Persona.Domicilio.ReferenciaCalles = Convert.ToString(dr["ReferenciaCallesPersona"] != null && dr["ReferenciaCallesPersona"] != DBNull.Value ? dr["ReferenciaCallesPersona"].ToString() : "");

                    Soli.Persona.Domicilio.Municipio = new Municipio();
                    Soli.Persona.Domicilio.Municipio.MunicipioID = Convert.ToString(dr["MunicipioIDPersona"] != null && dr["MunicipioIDPersona"] != DBNull.Value ? dr["MunicipioIDPersona"].ToString() : "");
                    Soli.Persona.Domicilio.Municipio.Nombre = Convert.ToString(dr["MunicipioNomPersona"] != null && dr["MunicipioNomPersona"] != DBNull.Value ? dr["MunicipioNomPersona"].ToString() : "");


                    Soli.Persona.Domicilio.Entidad = new Entidad();
                    Soli.Persona.Domicilio.Entidad.EntidadID = Convert.ToString(dr["EntidadIDPersona"] != null && dr["EntidadIDPersona"] != DBNull.Value ? dr["EntidadIDPersona"].ToString() : "");
                    Soli.Persona.Domicilio.Entidad.Nombre = Convert.ToString(dr["EntidadNomPersona"] != null && dr["EntidadNomPersona"] != DBNull.Value ? dr["EntidadNomPersona"].ToString() : "");

                    Soli.Persona.Domicilio.TipoVialidad = new TipoVialidad();
                    Soli.Persona.Domicilio.TipoVialidad.TipoVialidadID = int.Parse(dr["TipoVialidadIDPersona"] != null && dr["TipoVialidadIDPersona"] != DBNull.Value ? dr["TipoVialidadIDPersona"].ToString() : "0");
                    Soli.Persona.Domicilio.TipoVialidad.Nombre = Convert.ToString(dr["TipoVialidadPersona"] != null && dr["TipoVialidadPersona"] != DBNull.Value ? dr["TipoVialidadPersona"].ToString() : "");


                    Soli.Persona.Buzon = new Buzon();

                    try
                    {
                        if (Soli.TipoPersonaID == (Int16)DBTipoPersona.FISICA)
                        {
                            Soli.Persona.Buzon.Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"].ToString() : "");
                            Soli.Persona.Buzon.Contrasena = Convert.ToString(dr["Contrasena"] != null && dr["Contrasena"] != DBNull.Value ? dr["Contrasena"].ToString() : "");
                        }
                    }
                    catch (Exception ex) { }


                    Soli.Empresa = new Empresa();
                    Soli.Empresa.EmpresaID = dr["PrecapturaEmpresaID"] != null && dr["PrecapturaEmpresaID"] != DBNull.Value ? Guid.Parse(dr["PrecapturaEmpresaID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000");
                    Soli.Empresa.NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"].ToString() : "");
                    Soli.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");
                    Soli.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                    Soli.Empresa.Correo = Convert.ToString(dr["CorreoEmpresa"] != null && dr["CorreoEmpresa"] != DBNull.Value ? dr["CorreoEmpresa"].ToString() : "");
                    Soli.Empresa.Telefono = Convert.ToString(dr["TelefonoEmpresa"] != null && dr["TelefonoEmpresa"] != DBNull.Value ? dr["TelefonoEmpresa"].ToString() : "");
                    Soli.Empresa.RegimenJuridico = new RegimenJuridico();
                    Soli.Empresa.RegimenJuridico.RegimenJuridicoID = Int64.Parse(dr["RegimenJuridicoID"] != null && dr["RegimenJuridicoID"] != DBNull.Value ? dr["RegimenJuridicoID"].ToString() : "0");
                    Soli.Empresa.RegimenJuridico.Nombre = Convert.ToString(dr["RegimenJuridico"] != null && dr["RegimenJuridico"] != DBNull.Value ? dr["RegimenJuridico"].ToString() : "");
                    Soli.Empresa.RamaEmpresa = new RamaEmpresa();
                    Soli.Empresa.RamaEmpresa.RamaEmpresaID = Int16.Parse(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"].ToString() : "0");
                    Soli.Empresa.RamaEmpresa.Nombre = Convert.ToString(dr["RamaEmpresa"] != null && dr["RamaEmpresa"] != DBNull.Value ? dr["RamaEmpresa"].ToString() : "");
                    Soli.Empresa.GiroEmpresa = new GiroEmpresa();
                    Soli.Empresa.GiroEmpresa.GiroEmpresaID = Int16.Parse(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"].ToString() : "0");
                    Soli.Empresa.GiroEmpresa.Nombre = Convert.ToString(dr["GiroEmpresa"] != null && dr["GiroEmpresa"] != DBNull.Value ? dr["GiroEmpresa"].ToString() : "");

                    Soli.Empresa.Domicilio = new Domicilio();
                    Soli.Empresa.Domicilio.DomicilioID = Convert.ToInt64(dr["PrecapturaDomicilioIDEmpresa"] != null && dr["PrecapturaDomicilioIDEmpresa"] != DBNull.Value ? dr["PrecapturaDomicilioIDEmpresa"].ToString() : "0");
                    Soli.Empresa.Domicilio.CP = Convert.ToString(dr["CPEmpresa"] != null && dr["CPEmpresa"] != DBNull.Value ? dr["CPEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.CPVal = new CP();
                    Soli.Empresa.Domicilio.CPVal.CodPos = Convert.ToString(dr["CPEmpresa"] != null && dr["CPEmpresa"] != DBNull.Value ? dr["CPEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.CPVal.Asenta = Convert.ToString(dr["ColoniaEmpresa"] != null && dr["ColoniaEmpresa"] != DBNull.Value ? dr["ColoniaEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.TipoVialidad = new TipoVialidad();
                    Soli.Empresa.Domicilio.TipoVialidad.TipoVialidadID = Convert.ToInt32(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "0");

                    /*cargar domicilio completo de la empresa*/
                    Soli.Empresa.Domicilio.Calle = Convert.ToString(dr["CalleEmpresa"] != null && dr["CalleEmpresa"] != DBNull.Value ? dr["CalleEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.Colonia = Convert.ToString(dr["ColoniaEmpresa"] != null && dr["ColoniaEmpresa"] != DBNull.Value ? dr["ColoniaEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.ColoniaCapturada = Convert.ToString(dr["ColoniaEmpresa"] != null && dr["ColoniaEmpresa"] != DBNull.Value ? dr["ColoniaEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExteriorEmpresa"] != null && dr["NumeroExteriorEmpresa"] != DBNull.Value ? dr["NumeroExteriorEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInteriorEmpresa"] != null && dr["NumeroInteriorEmpresa"] != DBNull.Value ? dr["NumeroInteriorEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.ReferenciaCalles = Convert.ToString(dr["ReferenciaCallesEmpresa"] != null && dr["ReferenciaCallesEmpresa"] != DBNull.Value ? dr["ReferenciaCallesEmpresa"].ToString() : "");

                    Soli.Empresa.Domicilio.Municipio = new Municipio();
                    Soli.Empresa.Domicilio.Municipio.MunicipioID = Convert.ToString(dr["MunicipioIDEmpresa"] != null && dr["MunicipioIDEmpresa"] != DBNull.Value ? dr["MunicipioIDEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.Municipio.Nombre = Convert.ToString(dr["MunicipioNomEmpresa"] != null && dr["MunicipioNomEmpresa"] != DBNull.Value ? dr["EntidadNomEmpresa"].ToString() : "");


                    Soli.Empresa.Domicilio.Entidad = new Entidad();
                    Soli.Empresa.Domicilio.Entidad.EntidadID = Convert.ToString(dr["EntidadIDEmpresa"] != null && dr["EntidadIDEmpresa"] != DBNull.Value ? dr["EntidadIDEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.Entidad.Nombre = Convert.ToString(dr["EntidadNomEmpresa"] != null && dr["EntidadNomEmpresa"] != DBNull.Value ? dr["EntidadNomPersona"].ToString() : "");

                    Soli.Empresa.Domicilio.TipoVialidad = new TipoVialidad();
                    Soli.Empresa.Domicilio.TipoVialidad.TipoVialidadID = int.Parse(dr["TipoVialidadIDEmpresa"] != null && dr["TipoVialidadIDEmpresa"] != DBNull.Value ? dr["TipoVialidadIDEmpresa"].ToString() : "0");
                    Soli.Empresa.Domicilio.TipoVialidad.Nombre = Convert.ToString(dr["TipoVialidadEmpresa"] != null && dr["TipoVialidadEmpresa"] != DBNull.Value ? dr["TipoVialidadEmpresa"].ToString() : "");
                    /*cargar domicilio completo de la empresa*/

                    Soli.Empresa.Representante = new Representante();
                    Soli.Empresa.Representante.Nombre = Convert.ToString(dr["RepresentanteNomEmpresa"] != null && dr["RepresentanteNomEmpresa"] != DBNull.Value ? dr["RepresentanteNomEmpresa"].ToString() : "");
                    Soli.Empresa.Representante.PrimerApellido = Convert.ToString(dr["RepresentantePApeEmpresa"] != null && dr["RepresentantePApeEmpresa"] != DBNull.Value ? dr["RepresentantePApeEmpresa"].ToString() : "");
                    Soli.Empresa.Representante.SegundoApellido = Convert.ToString(dr["RepresentanteSApeEmpresa"] != null && dr["RepresentanteSApeEmpresa"] != DBNull.Value ? dr["RepresentanteSApeEmpresa"].ToString() : "");
                    Soli.Empresa.Representante.NombreCompleto = Soli.Empresa.Representante.Nombre + " " + Soli.Empresa.Representante.PrimerApellido;
                    Soli.Empresa.Representante.Personalidad = new Personalidad();
                    Soli.Empresa.Representante.Personalidad.PersonalidadID = Int16.Parse(dr["PersonalidadIDEmpresa"] != null && dr["PersonalidadIDEmpresa"] != DBNull.Value ? dr["PersonalidadIDEmpresa"].ToString() : "0");
                    Soli.Empresa.Representante.Personalidad.Nombre = Convert.ToString(dr["PersonalidadEmpresa"] != null && dr["PersonalidadEmpresa"] != DBNull.Value ? dr["PersonalidadEmpresa"].ToString() : "0");


                    Soli.Empresa.Buzon = new Buzon();

                    try
                    {
                        if (Soli.TipoPersonaID == (Int16)DBTipoPersona.MORAL)
                        {
                            Soli.Empresa.Buzon.Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"].ToString() : "");
                            Soli.Persona.Buzon.Contrasena = Convert.ToString(dr["Contrasena"] != null && dr["Contrasena"] != DBNull.Value ? dr["Contrasena"].ToString() : "");
                        }
                    }
                    catch (Exception ex)
                    {

                    }


                    S.Solicitantes.Add(Soli);

                    //Obtener Contrapartes
                    S.Contrapartes = new List<Contraparte>();
                    //Obtener el listado de contrapartes después de obtener la solicitud

                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return S;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                try
                {
                    var l = new List<string>();

                    l.Add("----Error detectado -------");
                    l.Add(ex.Message);
                    l.Add(ex.StackTrace);
                    System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                }
                catch { }
                return null;

            }
            finally
            {
                if (spS != null)
                {
                    spS.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spS.Dispose();
                }

            }




        }

    }
}


