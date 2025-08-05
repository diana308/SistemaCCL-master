using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class ContraparteBL : Contraparte
    {
        public List<Contraparte> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspContraparte spC = new ResourceAccess.Procedures.uspContraparte();
            try
            {
                #region Consultar el listado de Contraparte

                spC.UseTransaction = false;

                spC.Prepare(tipo, null, null);  // listar 

                System.Data.DataSet ds = spC.ToDataSet();
                spC.CloseConnection();
                List<Contraparte> ListC = new List<Contraparte>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Contraparte c = new Contraparte();

                    c.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    c.ContraparteID = Int64.Parse(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value ? dr["ContraparteID"].ToString() : "0");
                    c.TipoPersona = new TipoSujeto();
                    c.TipoPersona.TipoSujetoID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                    c.TipoPersona.Nombre = Convert.ToString(dr["NombreTipoPersona"] != null && dr["NombreTipoPersona"] != DBNull.Value ? dr["NombreTipoPersona"].ToString() : "");
                    c.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    c.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");
                    c.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    c.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    c.EsFuente = dr["EsFuente"] != null && dr["EsFuente"] != DBNull.Value ? Convert.ToBoolean(dr["EsFuente"].ToString()) : false;

                    c.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    c.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    c.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    c.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    c.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : "0");

                    c.RamaEmpresa = new RamaEmpresa();
                    c.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"].ToString() : "0");

                    c.GiroEmpresa = new GiroEmpresa();
                    c.GiroEmpresa.GiroEmpresaID = Convert.ToInt32(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"].ToString() : "0");
                    c.GiroObservaciones = Convert.ToString(dr["GiroObservaciones"] != null && dr["GiroObservaciones"] != DBNull.Value ? dr["GiroObservaciones"].ToString() : "");

                    c.Domicilio = new Domicilio();
                    c.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");

                    ListC.Add(c);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListC;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spC != null)
                {
                    spC.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spC.Dispose();
                }

            }




        }

        public Contraparte[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspContraparte spC = new ResourceAccess.Procedures.uspContraparte();
            try
            {
                #region Consultar el listado de Contraparte

                spC.UseTransaction = false;

                spC.Prepare(tipo, null, null);  // listar Contraparte

                System.Data.DataSet ds = spC.ToDataSet();
                spC.CloseConnection();
                Contraparte[] ListCont = new Contraparte[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {

                    Contraparte c = new Contraparte();

                    c.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    c.ContraparteID = Int64.Parse(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value ? dr["ContraparteID"].ToString() : "0");
                    c.TipoPersona = new TipoSujeto();
                    c.TipoPersona.TipoSujetoID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                    c.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    c.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");
                    c.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    c.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    c.EsFuente = dr["EsFuente"] != null && dr["EsFuente"] != DBNull.Value ? Convert.ToBoolean(dr["EsFuente"].ToString()) : false;

                    c.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    c.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    c.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    c.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    c.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : "0");

                    c.RamaEmpresa = new RamaEmpresa();
                    c.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"].ToString() : "0");

                    c.GiroEmpresa = new GiroEmpresa();
                    c.GiroEmpresa.GiroEmpresaID = Convert.ToInt32(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"].ToString() : "0");
                    c.GiroObservaciones = Convert.ToString(dr["GiroObservaciones"] != null && dr["GiroObservaciones"] != DBNull.Value ? dr["GiroObservaciones"].ToString() : "");

                    c.Domicilio = new Domicilio();
                    c.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");


                    ListCont[i] = c;
                    i += 1;

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListCont;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spC != null)
                {
                    spC.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spC.Dispose();
                }

            }




        }


        public List<Contraparte> GetCatalogContraparteBySolID(string SolicitudID)
        {
            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            CCL.ResourceAccess.Procedures.uspContraparte spC = new ResourceAccess.Procedures.uspContraparte();
            try
            {
                #region Consultar las Contrapartes de la Solicitud

                spC.UseTransaction = false;

                spC.Prepare(tipo, null, Guid.Parse(SolicitudID));  // CONSULTAR 

                System.Data.DataSet ds = spC.ToDataSet();
                spC.CloseConnection();
                List<Contraparte> ListC = new List<Contraparte>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Contraparte c = new Contraparte();

                    c.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    c.ContraparteValidadoID = Guid.Parse(dr["ContraparteValidadoID"] != null && dr["ContraparteValidadoID"] != DBNull.Value ? dr["ContraparteValidadoID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    c.ContraparteID = Int64.Parse(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value ? dr["ContraparteID"].ToString() : "0");
                    c.DomicilioValidadoID = Int64.Parse(dr["DomicilioValidadoID"] != null && dr["DomicilioValidadoID"] != DBNull.Value ? dr["DomicilioValidadoID"].ToString() : "0");
                    c.TipoPersona = new TipoSujeto();
                    c.TipoPersona.TipoSujetoID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                    c.TipoPersona.Nombre = Convert.ToString(dr["NombreTipoPersona"] != null && dr["NombreTipoPersona"] != DBNull.Value ? dr["NombreTipoPersona"].ToString() : "");

                    c.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    c.Clave = Convert.ToString(dr["Clave"] != null && dr["Clave"] != DBNull.Value ? dr["Clave"].ToString() : "");
                    c.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");

                    c.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    c.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    c.EsFuente = dr["EsFuente"] != null && dr["EsFuente"] != DBNull.Value ? Convert.ToBoolean(dr["EsFuente"].ToString()) : false;

                    //en nueva solicitud es opcional el rfc o curp por lo que se toma el nombre de la razon social, y para personas el nombre y apellidos
                    c.NombreCompleto = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");
                    if (c.TipoPersona.TipoSujetoID == 1 && c.ContraparteValidadoID.ToString() == "00000000-0000-0000-0000-000000000000")
                    {
                        c.NombreCompleto = c.Nombre + " " + c.PrimerApellido + " " + c.SegundoApellido;
                    }
                    if (c.TipoPersona.TipoSujetoID == 2 && c.ContraparteValidadoID.ToString() == "00000000-0000-0000-0000-000000000000")
                    {
                        c.NombreCompleto = c.Nombre;
                    }

                    c.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    c.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    c.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    c.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    c.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : "0");

                    c.RamaEmpresa = new RamaEmpresa();
                    c.RamaEmpresa.RamaEmpresaID = Int16.Parse(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"].ToString() : "0");
                    c.RamaEmpresa.Nombre = Convert.ToString(dr["Rama"] != null && dr["Rama"] != DBNull.Value ? dr["Rama"].ToString() : "");


                    c.GiroEmpresa = new GiroEmpresa();
                    c.GiroEmpresa.GiroEmpresaID = Int16.Parse(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"].ToString() : "0");
                    c.GiroEmpresa.Nombre = Convert.ToString(dr["Giro"] != null && dr["Giro"] != DBNull.Value ? dr["Giro"].ToString() : "");
                    c.GiroObservaciones = Convert.ToString(dr["GiroObservaciones"] != null && dr["GiroObservaciones"] != DBNull.Value ? dr["GiroObservaciones"].ToString() : "");

                    c.Domicilio = new Domicilio();
                    c.Domicilio.DomicilioID = Int64.Parse(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    c.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    c.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"].ToString() : "");
                    c.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"].ToString() : "");
                    c.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    c.Domicilio.ColoniaCapturada = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    c.Domicilio.EsNuevaColonia = Boolean.Parse(dr["EsNuevaColonia"] != null && dr["EsNuevaColonia"] != DBNull.Value ? dr["EsNuevaColonia"].ToString() : "false");

                    c.Domicilio.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");
                    c.Domicilio.Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"].ToString() : "");
                    c.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"].ToString() : "");
                    c.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"].ToString() : "");
                    c.Domicilio.ReferenciaCalles = Convert.ToString(dr["ReferenciaCalles"] != null && dr["ReferenciaCalles"] != DBNull.Value ? dr["ReferenciaCalles"].ToString() : "");
                    c.Domicilio.Entidad = new Entidad();
                    c.Domicilio.Entidad.Nombre = Convert.ToString(dr["NombreEntidad"] != null && dr["NombreEntidad"] != DBNull.Value ? dr["NombreEntidad"].ToString() : "");
                    c.Domicilio.Localidad = new Localidad();
                    c.Domicilio.Localidad.NombreLocalidad = Convert.ToString(dr["NombreLocalidad"] != null && dr["NombreLocalidad"] != DBNull.Value ? dr["NombreLocalidad"].ToString() : "");
                    c.Domicilio.Municipio = new Municipio();
                    c.Domicilio.Municipio.Nombre = Convert.ToString(dr["NombreMunicipio"] != null && dr["NombreMunicipio"] != DBNull.Value ? dr["NombreMunicipio"].ToString() : "");
                    c.Domicilio.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "");

                    c.Domicilio.TipoVialidad = new TipoVialidad();
                    c.Domicilio.TipoVialidad.TipoVialidadID = Int16.Parse(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "0");
                    c.Domicilio.TipoVialidad.Nombre = Convert.ToString(dr["TipoVialidad"] != null && dr["TipoVialidad"] != DBNull.Value ? dr["TipoVialidad"].ToString() : "");

                    c.Domicilio.CPVal = new CP();
                    c.Domicilio.CPVal.Asenta = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    c.Domicilio.CPVal.CodPos = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");
                    c.Domicilio.CPVal.Codigo = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");

                    c.Buzon = new Buzon();
                    c.Buzon.PropietarioID = Guid.Parse(dr["PropietarioID"] != null && dr["PropietarioID"] != DBNull.Value ? dr["PropietarioID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    c.Buzon.Activo = Int16.Parse(dr["ActivoBuzon"] != null && dr["ActivoBuzon"] != DBNull.Value ? dr["ActivoBuzon"].ToString() : "0");
                    c.Buzon.DigitalizacionID = Int64.Parse(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"].ToString() : "0");

                    c.Digitalizacion = new Digitalizacion();
                    c.Digitalizacion.Nombre = Convert.ToString(dr["NombreDigitalizacion"] != null && dr["NombreDigitalizacion"] != DBNull.Value ? dr["NombreDigitalizacion"].ToString() : "");
                    c.Digitalizacion.NumeroExpediente = Convert.ToString(dr["NumeroExpedienteDigitalizacion"] != null && dr["NumeroExpedienteDigitalizacion"] != DBNull.Value ? dr["NumeroExpedienteDigitalizacion"].ToString() : "");

                    c.Solicitud = new Solicitud();
                    c.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");


                    //No estan definidos los ID de catalogo hasta la primer audiencia
                    c.Empresa = new Empresa();
                    c.Persona = new Persona();

                    try
                    {

                        c.Empresa.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        c.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                        c.Empresa.RazonSocial = Convert.ToString(dr["RazonSocialEmpresa"] != null && dr["RazonSocialEmpresa"] != DBNull.Value ? dr["RazonSocialEmpresa"].ToString() : "");
                        c.Empresa.NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"].ToString() : "");
                        c.Empresa.Representante = new Representante();
                        RepresentanteSolicitudBL RBL = new RepresentanteSolicitudBL();
                        RepresentanteSolicitud RS = RBL.GetRepBySolicitudID(c.SolicitudID.ToString(), c.Empresa.EmpresaID.ToString(), 1);
                        c.Empresa.Representante = RS.Representante;
                        //.Nombre = Convert.ToString(dr["RepresentanteNombre"] != null && dr["RepresentanteNombre"] != DBNull.Value ? dr["RepresentanteNombre"].ToString() : "");
                        //c.Empresa.Representante.PrimerApellido = Convert.ToString(dr["RepresentantePrimerApellido"] != null && dr["RepresentantePrimerApellido"] != DBNull.Value ? dr["RepresentantePrimerApellido"].ToString() : "");
                        //c.Empresa.Representante.SegundoApellido = Convert.ToString(dr["RepresentanteSegundoApellido"] != null && dr["RepresentanteSegundoApellido"] != DBNull.Value ? dr["RepresentanteSegundoApellido"].ToString() : "");

                        c.Empresa.Domicilio = new Domicilio();
                        DomicilioBL DBL = new DomicilioBL();
                        c.Empresa.Domicilio = DBL.GetDomicilioByID(c.DomicilioValidadoID);
                        if (c.ContraparteValidadoID.ToString() != "00000000-0000-0000-0000-000000000000" && c.TipoPersona.TipoSujetoID == 2)
                        {
                            c.NombreCompleto =  c.Empresa.RazonSocial; //c.Empresa.NombreComercial + " " +
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                    try
                    {
                        c.Persona.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        c.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                        c.Persona.Nombre = Convert.ToString(dr["NombrePersona"] != null && dr["NombrePersona"] != DBNull.Value ? dr["NombrePersona"].ToString() : "");
                        c.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellidoPersona"] != null && dr["PrimerApellidoPersona"] != DBNull.Value ? dr["PrimerApellidoPersona"].ToString() : "");
                        try { c.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellidoPersona"] != null && dr["SegundoApellidoPersona"] != DBNull.Value ? dr["SegundoApellidoPersona"].ToString() : ""); }
                        catch { }

                        //9 de marzo 2022
                        //Asignar representante para Persona si esta lo tiene
                        try
                        {
                            c.Persona.Representante = new Representante();
                            RepresentanteSolicitudBL RBL = new RepresentanteSolicitudBL();
                            RepresentanteSolicitud RS = RBL.GetRepBySolicitudID(c.SolicitudID.ToString(), c.Persona.PersonaID.ToString(), 1);
                            c.Persona.Representante = RS.Representante;
                        }
                        catch  { }


                        c.Persona.Domicilio = new Domicilio();
                        DomicilioBL DBL = new DomicilioBL();
                        c.Persona.Domicilio = DBL.GetDomicilioByID(c.DomicilioValidadoID);
                        if (c.ContraparteValidadoID.ToString() != "00000000-0000-0000-0000-000000000000" && c.TipoPersona.TipoSujetoID == 1)
                        {
                            c.NombreCompleto = c.Persona.Nombre + " " + c.Persona.PrimerApellido + " " + c.Persona.SegundoApellido;
                        }
                    }
                    catch (Exception e)
                    { }

                    ListC.Add(c);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListC;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spC != null)
                {
                    spC.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spC.Dispose();
                }

            }





        }

        public Int64 AddEntity(Contraparte contraparte)
        {

            Int64 ResultID = Int64.Parse("0");
            ResourceAccess.Procedures.uspContraparte spC = new ResourceAccess.Procedures.uspContraparte();
            if (contraparte != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    Int16 ramaID = 0;
                    ramaID = contraparte.RamaEmpresa.RamaEmpresaID;

                    int giroID = 0;
                    giroID = contraparte.GiroEmpresa != null ? contraparte.GiroEmpresa.GiroEmpresaID : 0;

                    Int64 DomID = 0;
                    DomID = contraparte.Domicilio != null ? contraparte.Domicilio.DomicilioID : 0;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();


                    spC.UseTransaction = true;
                    spC.ActiveTransaction = tran;
                    spC.Prepare(action, null, contraparte.SolicitudID, contraparte.TipoPersona.TipoSujetoID,
                        contraparte.Clave, contraparte.Nombre, contraparte.RazonSocial, contraparte.PrimerApellido, contraparte.SegundoApellido,
                        contraparte.EsFuente, ramaID, giroID, contraparte.GiroObservaciones, contraparte.EsEmpleado, DomID,
                        contraparte.Domicilio != null && contraparte.Domicilio.Entidad != null ? contraparte.Domicilio.Entidad.EntidadID : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.Municipio != null ? contraparte.Domicilio.Municipio.MunicipioID : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.Localidad != null ? contraparte.Domicilio.Localidad.LocalidadID : 0,
                        contraparte.Domicilio != null && contraparte.Domicilio.Calle != null ? contraparte.Domicilio.Calle : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.TipoVialidad != null ? contraparte.Domicilio.TipoVialidad.TipoVialidadID : 0,
                        contraparte.Domicilio != null && contraparte.Domicilio.CP != null ? contraparte.Domicilio.CP : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.Colonia != null ? contraparte.Domicilio.Colonia : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.NumeroExterior != null ? contraparte.Domicilio.NumeroExterior : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.NumeroInterior != null ? contraparte.Domicilio.NumeroInterior : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.ReferenciaCalles != null ? contraparte.Domicilio.ReferenciaCalles : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.Latitud != null ? contraparte.Domicilio.Latitud : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.Longitud != null ? contraparte.Domicilio.Longitud : string.Empty,
                        contraparte.UsuarioCaptura, contraparte.FechaCaptura,
                        contraparte.UsuarioModifico, contraparte.FechaModifico, contraparte.Activo);

                    spC.Execute();

                    ResultID = spC.Parameters["ResultID"].Value.ToString() != "" ?
                        Int64.Parse(spC.Parameters["ResultID"].Value.ToString()) : ResultID;

                    tran.Commit();

                }
                catch (Exception ex)
                {
                    if (tran != null)
                    {
                        tran.Rollback();
                    }

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);

                }
                finally
                {
                    if (tran != null)
                    {
                        tran.Dispose();
                        tran = null;
                    }
                    if (spC != null)
                    {
                        spC.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spC.Dispose();
                    }

                }
            }

            return ResultID;
        }

        public bool UpdateEntity(Contraparte contraparte)
        {
            bool result = false;
            ResourceAccess.Procedures.uspContraparte spC = new ResourceAccess.Procedures.uspContraparte();

            if (contraparte != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    Int16 ramaID = 0;
                    ramaID = contraparte.RamaEmpresa.RamaEmpresaID;

                    int giroID = 0;
                    giroID = contraparte.GiroEmpresa != null ? contraparte.GiroEmpresa.GiroEmpresaID : 0;

                    Int64 DomID = 0;
                    DomID = contraparte.Domicilio != null ? contraparte.Domicilio.DomicilioID : 0;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();


                    spC.UseTransaction = true;
                    spC.ActiveTransaction = tran;
                    spC.Prepare(action, contraparte.ContraparteID, contraparte.SolicitudID, contraparte.TipoPersona.TipoSujetoID,
                        contraparte.Clave, contraparte.Nombre, contraparte.RazonSocial, contraparte.PrimerApellido,
                        contraparte.SegundoApellido,
                        contraparte.EsFuente, ramaID, giroID, contraparte.GiroObservaciones, contraparte.EsEmpleado, DomID,
                        contraparte.Domicilio != null && contraparte.Domicilio.Entidad != null ? contraparte.Domicilio.Entidad.EntidadID : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.Municipio != null ? contraparte.Domicilio.Municipio.MunicipioID : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.Localidad != null ? contraparte.Domicilio.Localidad.LocalidadID : 0,
                        contraparte.Domicilio != null && contraparte.Domicilio.Calle != null ? contraparte.Domicilio.Calle : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.TipoVialidad != null ? contraparte.Domicilio.TipoVialidad.TipoVialidadID : 0,
                        contraparte.Domicilio != null && contraparte.Domicilio.CP != null ? contraparte.Domicilio.CP : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.Colonia != null ? contraparte.Domicilio.Colonia : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.NumeroExterior != null ? contraparte.Domicilio.NumeroExterior : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.NumeroInterior != null ? contraparte.Domicilio.NumeroInterior : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.ReferenciaCalles != null ? contraparte.Domicilio.ReferenciaCalles : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.Latitud != null ? contraparte.Domicilio.Latitud : string.Empty,
                        contraparte.Domicilio != null && contraparte.Domicilio.Longitud != null ? contraparte.Domicilio.Longitud : string.Empty,

                         contraparte.UsuarioCaptura, contraparte.FechaCaptura,
                        contraparte.UsuarioModifico, contraparte.FechaModifico, contraparte.Activo);

                    spC.Execute();

                    tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {
                    if (tran != null)
                    {
                        tran.Rollback();
                    }

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    result = false;
                }
                finally
                {
                    if (tran != null)
                    {
                        tran.Dispose();
                        tran = null;
                    }
                    if (spC != null)
                    {
                        spC.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spC.Dispose();
                    }

                }
            }

            return result;
        }

        public bool DeleteLogicEntity(Contraparte contraparte)
        {
            bool result = false;
            ResourceAccess.Procedures.uspContraparte spC = new ResourceAccess.Procedures.uspContraparte();

            if (contraparte != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();


                    spC.UseTransaction = true;
                    spC.ActiveTransaction = tran;
                    spC.Prepare(action, contraparte.ContraparteID, null);

                    spC.Execute();

                    tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {
                    if (tran != null)
                    {
                        tran.Rollback();
                    }

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    result = false;
                }
                finally
                {
                    if (tran != null)
                    {
                        tran.Dispose();
                        tran = null;
                    }
                    if (spC != null)
                    {
                        spC.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spC.Dispose();
                    }

                }
            }

            return result;
        }


        public bool UpdateEntityContraparteValidadoID(Contraparte contraparte)
        {
            bool result = false;
            ResourceAccess.Procedures.uspContraparte spC = new ResourceAccess.Procedures.uspContraparte();
            if (contraparte != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spC.UseTransaction = true;
                    spC.ActiveTransaction = tran;
                    spC.Prepare(action,
                                contraparte.ContraparteID,
                                contraparte.ContraparteValidadoID,
                                contraparte.DomicilioValidadoID,
                                contraparte.TipoPersona.TipoSujetoID,
                                contraparte.UsuarioModifico,
                                DateTime.Now,
                                contraparte.Activo);

                    spC.Execute();

                    tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {
                    if (tran != null)
                    {
                        tran.Rollback();
                    }

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    result = false;
                }
                finally
                {
                    if (tran != null)
                    {
                        tran.Dispose();
                        tran = null;
                    }
                    if (spC != null)
                    {
                        spC.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spC.Dispose();

                    }

                }
            }

            return result;
        }
    }
}