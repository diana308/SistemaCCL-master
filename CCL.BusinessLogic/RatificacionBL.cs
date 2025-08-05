using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.ResourceAccess;
namespace CCL.BusinessLogic
{
    public class RatificacionBL : Ratificacion
    {
        public List<Ratificacion> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspRatificacion spRa = new ResourceAccess.Procedures.uspRatificacion();
            try
            {
                #region Consultar el listado de Ratificacion
               

                spRa.UseTransaction = false;

                spRa.Prepare(tipo, null);  // listar buzones

                System.Data.DataSet ds = spRa.ToDataSet();

                List<Ratificacion> ListRatificacion = new List<Ratificacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListRatificacion.Add(
                        new Ratificacion()
                        {
                            RatificacionID = Guid.Parse(dr["RatificacionID"] != null && dr["RatificacionID"] != DBNull.Value ? dr["RatificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            FolioRatificacion = Convert.ToString(dr["FolioRatificacion"] != null && dr["FolioRatificacion"] != DBNull.Value ? dr["FolioRatificacion"] : ""),
                            NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : ""),
                            EmpleadoID = Guid.Parse(dr["EmpleadoID"] != null && dr["EmpleadoID"] != DBNull.Value ? dr["EmpleadoID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            PatronID = Guid.Parse(dr["PatronID"] != null && dr["PatronID"] != DBNull.Value ? dr["PatronID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            FechaPago = Convert.ToDateTime(dr["FechaPago"] != null && dr["FechaPago"] != DBNull.Value ? dr["FechaPago"] : DateTime.MinValue),
                            Monto = Convert.ToDouble(dr["Monto"] != null && dr["Monto"] != DBNull.Value ? dr["Monto"] : 0),
                            TipoPagoID = Convert.ToInt16(dr["TipoPagoID"] != null && dr["TipoPagoID"] != DBNull.Value ? dr["TipoPagoID"] : 0),
                            Cheque = Convert.ToString(dr["Cheque"] != null && dr["Cheque"] != DBNull.Value ? dr["Cheque"] : ""),
                            Cuenta = Convert.ToString(dr["Cuenta"] != null && dr["Cuenta"] != DBNull.Value ? dr["Cuenta"] : ""),
                            Banco = Convert.ToString(dr["Banco"] != null && dr["Banco"] != DBNull.Value ? dr["Banco"] : ""),
                            SedeCompetenciaID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"] : 0),
                            Objeto = Convert.ToString(dr["Objeto"] != null && dr["Objeto"] != DBNull.Value ? dr["Objeto"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : "01/01/1900 00:00:00"),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : "01/01/1900 00:00:00")
                        }
                    );
                }
                //ds.Tables[0].Rows[0].ItemArray
                #endregion
                return ListRatificacion;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spRa != null)
                {
                    spRa.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spRa.Dispose();
                }

            }
        }

        //Get by Sede
        public List<Ratificacion> GetCatalogBySede(String sede)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspRatificacion spRa = new ResourceAccess.Procedures.uspRatificacion();
            try
            {
                #region Consultar el listado de Ratificacion

                

                spRa.UseTransaction = false;

                spRa.Prepare(tipo, Convert.ToInt16(sede), 1);  // listar buzones

                System.Data.DataSet ds = spRa.ToDataSet();

                List<Ratificacion> ListRatificacion = new List<Ratificacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    //ListRatificacion.Add(

                    Ratificacion Rat = new Ratificacion()
                    //new Ratificacion()
                    {
                        RatificacionID = Guid.Parse(dr["RatificacionID"] != null && dr["RatificacionID"] != DBNull.Value ? dr["RatificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        FolioRatificacion = Convert.ToString(dr["FolioRatificacion"] != null && dr["FolioRatificacion"] != DBNull.Value ? dr["FolioRatificacion"] : ""),
                        NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : ""),
                        EmpleadoID = Guid.Parse(dr["EmpleadoID"] != null && dr["EmpleadoID"] != DBNull.Value ? dr["EmpleadoID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        PatronID = Guid.Parse(dr["PatronID"] != null && dr["PatronID"] != DBNull.Value ? dr["PatronID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        FechaPago = Convert.ToDateTime(dr["FechaPago"] != null && dr["FechaPago"] != DBNull.Value ? dr["FechaPago"] : DateTime.MinValue),
                        Monto = Convert.ToDouble(dr["Monto"] != null && dr["Monto"] != DBNull.Value ? dr["Monto"] : 0),
                        TipoPagoID = Convert.ToInt16(dr["TipoPagoID"] != null && dr["TipoPagoID"] != DBNull.Value ? dr["TipoPagoID"] : 0),
                        Cheque = Convert.ToString(dr["Cheque"] != null && dr["Cheque"] != DBNull.Value ? dr["Cheque"] : ""),
                        Cuenta = Convert.ToString(dr["Cuenta"] != null && dr["Cuenta"] != DBNull.Value ? dr["Cuenta"] : ""),
                        Banco = Convert.ToString(dr["Banco"] != null && dr["Banco"] != DBNull.Value ? dr["Banco"] : ""),
                        SedeCompetenciaID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"] : 0),
                        Objeto = Convert.ToString(dr["Objeto"] != null && dr["Objeto"] != DBNull.Value ? dr["Objeto"] : ""),
                        Especifique = Convert.ToString(dr["Especifique"] != null && dr["Especifique"] != DBNull.Value ? dr["Especifique"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : "01/01/1900 00:00:00"),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : "01/01/1900 00:00:00"),                  //};
                        TipoPersonaEmpleado = Convert.ToInt16(dr["TipoPersonaEmpleado"] != null && dr["TipoPersonaEmpleado"] != DBNull.Value ? dr["TipoPersonaEmpleado"] : 0),
                        TipoPersonaPatron = Convert.ToInt16(dr["TipoPersonaPatron"] != null && dr["TipoPersonaPatron"] != DBNull.Value ? dr["TipoPersonaPatron"] : 0),
                        Procuraduria = Convert.ToBoolean(dr["Procuraduria"] != null && dr["Procuraduria"] != DBNull.Value ? dr["Procuraduria"] : false)
                    };                                                                                                                                                                  //Rat.Persona.PersonaID = Guid.Parse(dr["PersonaIDEmpleado"] != null && dr["PersonaIDEmpleado"] != DBNull.Value ? dr["PersonaIDEmpleado"].ToString() : "00000000-0000-0000-0000-000000000000");


                    Rat.PersonaEmpleado = new Persona();
                    Rat.PersonaEmpleado.PersonaID = Guid.Parse(dr["PersonaIDEmpleado"] != null && dr["PersonaIDEmpleado"] != DBNull.Value ? dr["PersonaIDEmpleado"].ToString() : "00000000-0000-0000-0000-000000000000");
                    Rat.PersonaEmpleado.Nombre = Convert.ToString(dr["NombrePersonaEmpleado"] != null && dr["NombrePersonaEmpleado"] != DBNull.Value ? dr["NombrePersonaEmpleado"] : "");
                    Rat.PersonaEmpleado.PrimerApellido = Convert.ToString(dr["PrimerApellidoEmpleado"] != null && dr["PrimerApellidoEmpleado"] != DBNull.Value ? dr["PrimerApellidoEmpleado"] : "");
                    Rat.PersonaEmpleado.SegundoApellido = Convert.ToString(dr["SegundoApellidoEmpleado"] != null && dr["SegundoApellidoEmpleado"] != DBNull.Value ? dr["SegundoApellidoEmpleado"] : "");

                    Rat.EmpresaEmpleado = new Empresa();
                    Rat.EmpresaEmpleado.EmpresaID = Guid.Parse(dr["EmpresaIDEmpleado"] != null && dr["EmpresaIDEmpleado"] != DBNull.Value ? dr["EmpresaIDEmpleado"].ToString() : "00000000-0000-0000-0000-000000000000");
                    Rat.EmpresaEmpleado.NombreComercial = Convert.ToString(dr["NombreComercialEmpleado"] != null && dr["NombreComercialEmpleado"] != DBNull.Value ? dr["NombreComercialEmpleado"] : "");

                    Rat.PersonaPatron = new Persona();
                    Rat.PersonaPatron.PersonaID = Guid.Parse(dr["PersonaIDPatron"] != null && dr["PersonaIDPatron"] != DBNull.Value ? dr["PersonaIDPatron"].ToString() : "00000000-0000-0000-0000-000000000000");
                    Rat.PersonaPatron.Nombre = Convert.ToString(dr["NombrePersonaPatron"] != null && dr["NombrePersonaPatron"] != DBNull.Value ? dr["NombrePersonaPatron"] : "");
                    Rat.PersonaPatron.PrimerApellido = Convert.ToString(dr["PrimerApellidoPatron"] != null && dr["PrimerApellidoPatron"] != DBNull.Value ? dr["PrimerApellidoPatron"] : "");
                    Rat.PersonaPatron.SegundoApellido = Convert.ToString(dr["SegundoApellidoPatron"] != null && dr["SegundoApellidoPatron"] != DBNull.Value ? dr["SegundoApellidoPatron"] : "");

                    Rat.EmpresaPatron = new Empresa();
                    Rat.EmpresaPatron.EmpresaID = Guid.Parse(dr["EmpresaIDPatron"] != null && dr["EmpresaIDPatron"] != DBNull.Value ? dr["EmpresaIDPatron"].ToString() : "00000000-0000-0000-0000-000000000000");
                    Rat.EmpresaPatron.NombreComercial = Convert.ToString(dr["NombreComercialPatron"] != null && dr["NombreComercialPatron"] != DBNull.Value ? dr["NombreComercialPatron"] : "");
                   
                    Rat.TipoPago = new TipoPago();
                    Rat.TipoPago.Nombre = Convert.ToString(dr["NombreTipoPago"] != null && dr["NombreTipoPago"] != DBNull.Value ? dr["NombreTipoPago"] : "");

                    ListRatificacion.Add(Rat);
                }
                #endregion
                return ListRatificacion;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spRa != null)
                {
                    spRa.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spRa.Dispose();
                }

            }
        }

        //Get By RatificacionID
        public Ratificacion GetCatalogByID(string ID)
        {
            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            CCL.ResourceAccess.Procedures.uspRatificacion spRa = new ResourceAccess.Procedures.uspRatificacion();
            try
            {
                #region Consultar el listado de Ratificacion

                
                spRa.UseTransaction = false;

                spRa.PrepareByID(tipo, Guid.Parse(ID), 1);  // 

                System.Data.DataSet ds = spRa.ToDataSet();

                Ratificacion Rat = new Ratificacion();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    Rat = new Ratificacion()
                    {
                        RatificacionID = Guid.Parse(dr["RatificacionID"] != null && dr["RatificacionID"] != DBNull.Value ? dr["RatificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        FolioRatificacion = Convert.ToString(dr["FolioRatificacion"] != null && dr["FolioRatificacion"] != DBNull.Value ? dr["FolioRatificacion"] : ""),
                        NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : ""),
                        EmpleadoID = Guid.Parse(dr["EmpleadoID"] != null && dr["EmpleadoID"] != DBNull.Value ? dr["EmpleadoID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        PatronID = Guid.Parse(dr["PatronID"] != null && dr["PatronID"] != DBNull.Value ? dr["PatronID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        FechaPago = Convert.ToDateTime(dr["FechaPago"] != null && dr["FechaPago"] != DBNull.Value ? dr["FechaPago"] : DateTime.MinValue),
                        Monto = Convert.ToDouble(dr["Monto"] != null && dr["Monto"] != DBNull.Value ? dr["Monto"] : 0),
                        TipoPagoID = Convert.ToInt16(dr["TipoPagoID"] != null && dr["TipoPagoID"] != DBNull.Value ? dr["TipoPagoID"] : 0),
                        Cheque = Convert.ToString(dr["Cheque"] != null && dr["Cheque"] != DBNull.Value ? dr["Cheque"] : ""),
                        Cuenta = Convert.ToString(dr["Cuenta"] != null && dr["Cuenta"] != DBNull.Value ? dr["Cuenta"] : ""),
                        Banco = Convert.ToString(dr["Banco"] != null && dr["Banco"] != DBNull.Value ? dr["Banco"] : ""),
                        SedeCompetenciaID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"] : 0),
                        Objeto = Convert.ToString(dr["Objeto"] != null && dr["Objeto"] != DBNull.Value ? dr["Objeto"] : ""),
                        Especifique = Convert.ToString(dr["Especifique"] != null && dr["Especifique"] != DBNull.Value ? dr["Especifique"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : "01/01/1900 00:00:00"),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : "01/01/1900 00:00:00"),
                        TipoPersonaEmpleado = Convert.ToInt16(dr["TipoPersonaEmpleado"] != null && dr["TipoPersonaEmpleado"] != DBNull.Value ? dr["TipoPersonaEmpleado"] : 0),
                        TipoPersonaPatron = Convert.ToInt16(dr["TipoPersonaPatron"] != null && dr["TipoPersonaPatron"] != DBNull.Value ? dr["TipoPersonaPatron"] : 0),
                        Procuraduria = Convert.ToBoolean(dr["Procuraduria"] != null && dr["Procuraduria"] != DBNull.Value ? dr["Procuraduria"] : false),
                        GiroObservaciones = Convert.ToString(dr["GiroObservaciones"] != null && dr["GiroObservaciones"] != DBNull.Value ? dr["GiroObservaciones"] : "")

                    };

                    Rat.PersonaEmpleado = new Persona();
                    Rat.PersonaEmpleado.PersonaID = Guid.Parse(dr["PersonaIDEmpleado"] != null && dr["PersonaIDEmpleado"] != DBNull.Value ? dr["PersonaIDEmpleado"].ToString() : "00000000-0000-0000-0000-000000000000");
                    Rat.PersonaEmpleado.CURP = Convert.ToString(dr["CURPEmpleado"] != null && dr["CURPEmpleado"] != DBNull.Value ? dr["CURPEmpleado"] : "");
                    Rat.PersonaEmpleado.Nombre = Convert.ToString(dr["NombrePersonaEmpleado"] != null && dr["NombrePersonaEmpleado"] != DBNull.Value ? dr["NombrePersonaEmpleado"] : "");
                    Rat.PersonaEmpleado.PrimerApellido = Convert.ToString(dr["PrimerApellidoEmpleado"] != null && dr["PrimerApellidoEmpleado"] != DBNull.Value ? dr["PrimerApellidoEmpleado"] : "");
                    Rat.PersonaEmpleado.SegundoApellido = Convert.ToString(dr["SegundoApellidoEmpleado"] != null && dr["SegundoApellidoEmpleado"] != DBNull.Value ? dr["SegundoApellidoEmpleado"] : "");
                    Rat.PersonaEmpleado.NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacionEmpleado"] != null && dr["NumeroIdentificacionEmpleado"] != DBNull.Value ? dr["NumeroIdentificacionEmpleado"] : "");

                    Rat.EmpresaEmpleado = new Empresa();
                    Rat.EmpresaEmpleado.EmpresaID = Guid.Parse(dr["EmpresaIDEmpleado"] != null && dr["EmpresaIDEmpleado"] != DBNull.Value ? dr["EmpresaIDEmpleado"].ToString() : "00000000-0000-0000-0000-000000000000");
                    Rat.EmpresaEmpleado.RFC = Convert.ToString(dr["RFCEmpleado"] != null && dr["RFCEmpleado"] != DBNull.Value ? dr["RFCEmpleado"] : "");
                    Rat.EmpresaEmpleado.NombreComercial = Convert.ToString(dr["NombreComercialEmpleado"] != null && dr["NombreComercialEmpleado"] != DBNull.Value ? dr["NombreComercialEmpleado"] : "");
                    Rat.EmpresaEmpleado.RazonSocial = Convert.ToString(dr["RazonSocialEmpleado"] != null && dr["RazonSocialEmpleado"] != DBNull.Value ? dr["RazonSocialEmpleado"] : "");

                    Rat.PersonaPatron = new Persona();
                    Rat.PersonaPatron.PersonaID = Guid.Parse(dr["PersonaIDPatron"] != null && dr["PersonaIDPatron"] != DBNull.Value ? dr["PersonaIDPatron"].ToString() : "00000000-0000-0000-0000-000000000000");
                    Rat.PersonaPatron.CURP = Convert.ToString(dr["CURPPatron"] != null && dr["CURPPatron"] != DBNull.Value ? dr["CURPPatron"] : "");
                    Rat.PersonaPatron.Nombre = Convert.ToString(dr["NombrePersonaPatron"] != null && dr["NombrePersonaPatron"] != DBNull.Value ? dr["NombrePersonaPatron"] : "");
                    Rat.PersonaPatron.PrimerApellido = Convert.ToString(dr["PrimerApellidoPatron"] != null && dr["PrimerApellidoPatron"] != DBNull.Value ? dr["PrimerApellidoPatron"] : "");
                    Rat.PersonaPatron.SegundoApellido = Convert.ToString(dr["SegundoApellidoPatron"] != null && dr["SegundoApellidoPatron"] != DBNull.Value ? dr["SegundoApellidoPatron"] : "");
                    Rat.PersonaPatron.NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacionPatron"] != null && dr["NumeroIdentificacionPatron"] != DBNull.Value ? dr["NumeroIdentificacionPatron"] : "");

                    Rat.EmpresaPatron = new Empresa();
                    Rat.EmpresaPatron.EmpresaID = Guid.Parse(dr["EmpresaIDPatron"] != null && dr["EmpresaIDPatron"] != DBNull.Value ? dr["EmpresaIDPatron"].ToString() : "00000000-0000-0000-0000-000000000000");
                    Rat.EmpresaPatron.RFC = Convert.ToString(dr["RFCPatron"] != null && dr["RFCPatron"] != DBNull.Value ? dr["RFCPatron"] : "");
                    Rat.EmpresaPatron.NombreComercial = Convert.ToString(dr["NombreComercialPatron"] != null && dr["NombreComercialPatron"] != DBNull.Value ? dr["NombreComercialPatron"] : "");
                    Rat.EmpresaPatron.RazonSocial = Convert.ToString(dr["RazonSocialPatron"] != null && dr["RazonSocialPatron"] != DBNull.Value ? dr["RazonSocialPatron"] : "");


                    Rat.TipoPago = new TipoPago();
                    Rat.TipoPago.TipoPagoID = Convert.ToInt16(dr["TipoPagoID"] != null && dr["TipoPagoID"] != DBNull.Value ? dr["TipoPagoID"] : 0);
                    Rat.TipoPago.Nombre = Convert.ToString(dr["NombreTipoPago"] != null && dr["NombreTipoPago"] != DBNull.Value ? dr["NombreTipoPago"] : "");

                    Rat.RamaEmpresa = new RamaEmpresa();
                    Rat.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"] : 0);
                    Rat.RamaEmpresa.Nombre = Convert.ToString(dr["NombreRamaEmpresa"] != null && dr["NombreRamaEmpresa"] != DBNull.Value ? dr["NombreRamaEmpresa"] : "");

                    Rat.GiroEmpresa = new GiroEmpresa();
                    Rat.GiroEmpresa.GiroEmpresaID = Convert.ToInt32(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"] : 0);
                    Rat.GiroEmpresa.Nombre = Convert.ToString(dr["NombreGiroEmpresa"] != null && dr["NombreGiroEmpresa"] != DBNull.Value ? dr["NombreGiroEmpresa"] : "");


                    Rat.Conciliador = new Conciliador();
                    Rat.Conciliador.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0);
                    Rat.Conciliador.NombreCompleto = Convert.ToString(dr["NombreCompleto"] != null && dr["NombreCompleto"] != DBNull.Value ? dr["NombreCompleto"] : "");

                }
                #endregion
                return Rat;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spRa != null)
                {
                    spRa.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spRa.Dispose();
                }

            }
        }

        public Ratificacion[] GetRatificacionBuscar(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string SedeCompetenciaID, string Tipo)
        {
            int tipo = (Int16)DBAction.BUSCAR_TERCERA;

            CCL.ResourceAccess.Procedures.uspRatificacion spR = new ResourceAccess.Procedures.uspRatificacion();

            try
            {
                #region Consultar el listado 
                DateTime FechaInicio = new DateTime(Int16.Parse(AnioInicio), Int16.Parse(MesInicio), Int16.Parse(DiaInicio), 0, 0, 1);
                DateTime FechaFin = new DateTime(Int16.Parse(AnioFin), Int16.Parse(MesFin), Int16.Parse(DiaFin), 23, 59, 59);
                SedeCompetenciaID = SedeCompetenciaID != "0" ? SedeCompetenciaID : null;
                spR.UseTransaction = false;
                spR.Prepare(tipo, Convert.ToDateTime(FechaInicio), Convert.ToDateTime(FechaFin), SedeCompetenciaID, Convert.ToInt16(Tipo));
                System.Data.DataSet ds = spR.ToDataSet();
                spR.CloseConnection();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Ratificacion[] ListR = new Ratificacion[ds.Tables[0].Rows.Count];
                    int i = 0;
                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Ratificacion R = new Ratificacion()
                        {
                            RatificacionID = Guid.Parse(dr["RatificacionID"] != null && dr["RatificacionID"] != DBNull.Value ? dr["RatificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            FolioRatificacion = Convert.ToString(dr["FolioRatificacion"] != null && dr["FolioRatificacion"] != DBNull.Value ? dr["FolioRatificacion"] : ""),
                            NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : ""),
                            EmpleadoID = Guid.Parse(dr["EmpleadoID"] != null && dr["EmpleadoID"] != DBNull.Value ? dr["EmpleadoID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            PatronID = Guid.Parse(dr["PatronID"] != null && dr["PatronID"] != DBNull.Value ? dr["PatronID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            FechaPago = Convert.ToDateTime(dr["FechaPago"] != null && dr["FechaPago"] != DBNull.Value ? dr["FechaPago"] : DateTime.MinValue),
                            Monto = Convert.ToDouble(dr["Monto"] != null && dr["Monto"] != DBNull.Value ? dr["Monto"] : 0),
                            TipoPagoID = Convert.ToInt16(dr["TipoPagoID"] != null && dr["TipoPagoID"] != DBNull.Value ? dr["TipoPagoID"] : 0),
                            Cheque = Convert.ToString(dr["Cheque"] != null && dr["Cheque"] != DBNull.Value ? dr["Cheque"] : ""),
                            Cuenta = Convert.ToString(dr["Cuenta"] != null && dr["Cuenta"] != DBNull.Value ? dr["Cuenta"] : ""),
                            Banco = Convert.ToString(dr["Banco"] != null && dr["Banco"] != DBNull.Value ? dr["Banco"] : ""),
                            SedeCompetenciaID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"] : 0),
                            Objeto = Convert.ToString(dr["Objeto"] != null && dr["Objeto"] != DBNull.Value ? dr["Objeto"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : "01/01/1900 00:00:00"),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : "01/01/1900 00:00:00"),
                            TipoPersonaEmpleado = Convert.ToInt16(dr["TipoPersonaEmpleado"] != null && dr["TipoPersonaEmpleado"] != DBNull.Value ? dr["TipoPersonaEmpleado"] : 0),
                            TipoPersonaPatron = Convert.ToInt16(dr["TipoPersonaPatron"] != null && dr["TipoPersonaPatron"] != DBNull.Value ? dr["TipoPersonaPatron"] : 0),
                            Procuraduria = Convert.ToBoolean(dr["Procuraduria"] != null && dr["Procuraduria"] != DBNull.Value ? dr["Procuraduria"] : false),
                            Hombre = Convert.ToInt16(dr["Hombre"] != null && dr["Hombre"] != DBNull.Value ? dr["Hombre"] : 0),
                            Mujer = Convert.ToInt16(dr["Mujer"] != null && dr["Mujer"] != DBNull.Value ? dr["Mujer"] : 0),
                            Otro = Convert.ToInt16(dr["Otro"] != null && dr["Otro"] != DBNull.Value ? dr["Otro"] : 0),
                            UsrCaptura = Convert.ToString(dr["UsrCaptura"] != null && dr["UsrCaptura"] != DBNull.Value ? dr["UsrCaptura"] : ""),
                            UsrModifico = Convert.ToString(dr["UsrModifico"] != null && dr["UsrModifico"] != DBNull.Value ? dr["UsrModifico"] : ""),
                            EnLinea = Convert.ToBoolean(dr["EnLinea"] != null && dr["EnLinea"] != DBNull.Value ? dr["EnLinea"] : false),

                        };
                        try
                        {
                            R.PersonaEmpleado = new Persona();
                            R.PersonaEmpleado.PersonaID = Guid.Parse(dr["PersonaIDEmpleado"] != null && dr["PersonaIDEmpleado"] != DBNull.Value ? dr["PersonaIDEmpleado"].ToString() : "00000000-0000-0000-0000-000000000000");
                            R.PersonaEmpleado.CURP = Convert.ToString(dr["CURPEmpleado"] != null && dr["CURPEmpleado"] != DBNull.Value ? dr["CURPEmpleado"] : "");
                            R.PersonaEmpleado.Nombre = Convert.ToString(dr["NombrePersonaEmpleado"] != null && dr["NombrePersonaEmpleado"] != DBNull.Value ? dr["NombrePersonaEmpleado"] : "");
                            R.PersonaEmpleado.PrimerApellido = Convert.ToString(dr["PrimerApellidoEmpleado"] != null && dr["PrimerApellidoEmpleado"] != DBNull.Value ? dr["PrimerApellidoEmpleado"] : "");
                            R.PersonaEmpleado.SegundoApellido = Convert.ToString(dr["SegundoApellidoEmpleado"] != null && dr["SegundoApellidoEmpleado"] != DBNull.Value ? dr["SegundoApellidoEmpleado"] : "");
                            R.PersonaEmpleado.NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacionEmpleado"] != null && dr["NumeroIdentificacionEmpleado"] != DBNull.Value ? dr["NumeroIdentificacionEmpleado"] : "");

                            R.EmpresaEmpleado = new Empresa();
                            R.EmpresaEmpleado.EmpresaID = Guid.Parse(dr["EmpresaIDEmpleado"] != null && dr["EmpresaIDEmpleado"] != DBNull.Value ? dr["EmpresaIDEmpleado"].ToString() : "00000000-0000-0000-0000-000000000000");
                            R.EmpresaEmpleado.RFC = Convert.ToString(dr["RFCEmpleado"] != null && dr["RFCEmpleado"] != DBNull.Value ? dr["RFCEmpleado"] : "");
                            R.EmpresaEmpleado.NombreComercial = Convert.ToString(dr["NombreComercialEmpleado"] != null && dr["NombreComercialEmpleado"] != DBNull.Value ? dr["NombreComercialEmpleado"] : "");
                            R.EmpresaEmpleado.RazonSocial = Convert.ToString(dr["RazonSocialEmpleado"] != null && dr["RazonSocialEmpleado"] != DBNull.Value ? dr["RazonSocialEmpleado"] : "");

                            R.PersonaPatron = new Persona();
                            R.PersonaPatron.PersonaID = Guid.Parse(dr["PersonaIDPatron"] != null && dr["PersonaIDPatron"] != DBNull.Value ? dr["PersonaIDPatron"].ToString() : "00000000-0000-0000-0000-000000000000");
                            R.PersonaPatron.CURP = Convert.ToString(dr["CURPPatron"] != null && dr["CURPPatron"] != DBNull.Value ? dr["CURPPatron"] : "");
                            R.PersonaPatron.Nombre = Convert.ToString(dr["NombrePersonaPatron"] != null && dr["NombrePersonaPatron"] != DBNull.Value ? dr["NombrePersonaPatron"] : "");
                            R.PersonaPatron.PrimerApellido = Convert.ToString(dr["PrimerApellidoPatron"] != null && dr["PrimerApellidoPatron"] != DBNull.Value ? dr["PrimerApellidoPatron"] : "");
                            R.PersonaPatron.SegundoApellido = Convert.ToString(dr["SegundoApellidoPatron"] != null && dr["SegundoApellidoPatron"] != DBNull.Value ? dr["SegundoApellidoPatron"] : "");
                            R.PersonaPatron.NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacionPatron"] != null && dr["NumeroIdentificacionPatron"] != DBNull.Value ? dr["NumeroIdentificacionPatron"] : "");

                            R.EmpresaPatron = new Empresa();
                            R.EmpresaPatron.EmpresaID = Guid.Parse(dr["EmpresaIDPatron"] != null && dr["EmpresaIDPatron"] != DBNull.Value ? dr["EmpresaIDPatron"].ToString() : "00000000-0000-0000-0000-000000000000");
                            R.EmpresaPatron.RFC = Convert.ToString(dr["RFCPatron"] != null && dr["RFCPatron"] != DBNull.Value ? dr["RFCPatron"] : "");
                            R.EmpresaPatron.NombreComercial = Convert.ToString(dr["NombreComercialPatron"] != null && dr["NombreComercialPatron"] != DBNull.Value ? dr["NombreComercialPatron"] : "");
                            R.EmpresaPatron.RazonSocial = Convert.ToString(dr["RazonSocialPatron"] != null && dr["RazonSocialPatron"] != DBNull.Value ? dr["RazonSocialPatron"] : "");

                            R.TipoPago = new TipoPago();
                            R.TipoPago.TipoPagoID = Convert.ToInt16(dr["TipoPagoID"] != null && dr["TipoPagoID"] != DBNull.Value ? dr["TipoPagoID"] : 0);
                            R.TipoPago.Nombre = Convert.ToString(dr["NombreTipoPago"] != null && dr["NombreTipoPago"] != DBNull.Value ? dr["NombreTipoPago"] : "");
                           
                            R.Sede = new Sede();
                            R.Sede.SedeID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"] : 0);
                            R.Sede.Nombre = Convert.ToString(dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"] : "");

                            R.Conciliador = new Conciliador();
                            R.Conciliador.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0);
                            R.Conciliador.NombreCompleto = Convert.ToString(dr["NombreCompleto"] != null && dr["NombreCompleto"] != DBNull.Value ? dr["NombreCompleto"] : "");
                        }
                        catch (Exception ex)
                        {
                        }
                        ListR[i] = R;
                        i += 1;
                    }
                    #endregion
                    return ListR;
                }
                return null;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spR != null)
                {
                    spR.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spR.Dispose();
                }
            }
        }


        //public Ratificacion[] GetRatificacionBySedeMesAnio(string SedeCompetenciaID, string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin,  string EmpleadoCURP, string EmpleadoNombre, string EmpleadoPrimerApellido, string EmpleadoSegundoApellido, string PatronCurpRfc, string PatronNombre, string NumeroExp, string Tipo)
        
        public Ratificacion[] GetRatificacionBySedeMesAnio(string SedeCompetenciaID, string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin,  string EmpleadoCURP, string EmpleadoNombre, string EmpleadoPrimerApellido, string EmpleadoSegundoApellido, string PatronCurpRfc, string PatronNombre, string NumeroExp, string Tipo)
        {
            int tipo = (Int16)DBAction.BUSCAR_QUINTA;

            CCL.ResourceAccess.Procedures.uspRatificacion spR = new ResourceAccess.Procedures.uspRatificacion();
            DateTime FechaCaptura = new DateTime();
            DateTime FechaInicio = new DateTime();
            DateTime FechaFin = new DateTime();
            try
            {
                SedeCompetenciaID = SedeCompetenciaID != "0" ? SedeCompetenciaID : null;
                #region Consultar el listado              
                if (Tipo != null && Tipo != string.Empty && Tipo != "" && Tipo == "1")
                {
                    FechaInicio = new DateTime(Int16.Parse(AnioInicio), Int16.Parse(MesInicio), Int16.Parse(DiaInicio), 0, 0, 1);
                    FechaFin = new DateTime(Int16.Parse(AnioFin), Int16.Parse(MesFin), Int16.Parse(DiaFin), 23, 59, 59);
                }
                if (Tipo != null && Tipo != string.Empty && Tipo != "" && Tipo == "3")
                {
                    FechaCaptura = Convert.ToInt16(AnioInicio) > 0 && Convert.ToInt16(MesInicio) > 0 ? new DateTime(Convert.ToInt16(AnioInicio), Convert.ToInt16(MesInicio), 1, 0, 0, 1) : DateTime.MinValue;
                }
                string CURPEmpleado = EmpleadoCURP != null && EmpleadoCURP != "" && EmpleadoCURP != string.Empty && EmpleadoCURP != "_" ? EmpleadoCURP : null;
                string NombreEmpleado = EmpleadoNombre != null && EmpleadoNombre != "" && EmpleadoNombre != string.Empty && EmpleadoNombre != "_" ? EmpleadoNombre : null;
                string PrimerApellidoEmpleado = EmpleadoPrimerApellido != null && EmpleadoPrimerApellido != "" && EmpleadoPrimerApellido != string.Empty && EmpleadoPrimerApellido != "_" ? EmpleadoPrimerApellido : null;
                string SegundoApellidoEmpleado = EmpleadoSegundoApellido != null && EmpleadoSegundoApellido != "" && EmpleadoSegundoApellido != string.Empty && EmpleadoSegundoApellido != "_" ? EmpleadoSegundoApellido : null;
                string RFCCURPPatron = PatronCurpRfc != null && PatronCurpRfc != "" && PatronCurpRfc != string.Empty && PatronCurpRfc != "_" ? PatronCurpRfc : null;
                string NombrePatron = PatronNombre != null && PatronNombre != "" && PatronNombre != string.Empty && PatronNombre != "_" ? PatronNombre : null;
                string NumeroExpediente = NumeroExp != null && NumeroExp != "" && NumeroExp != string.Empty && NumeroExp != "_" ? NumeroExp.Replace("_","/") : null;


                spR.UseTransaction = false;
                if(FechaCaptura > DateTime.MinValue)
                    spR.Prepare(tipo, SedeCompetenciaID, FechaCaptura, null, null, CURPEmpleado, NombreEmpleado, PrimerApellidoEmpleado, SegundoApellidoEmpleado, RFCCURPPatron, NombrePatron, NumeroExpediente, Tipo);
                else if(FechaInicio > DateTime.MinValue && FechaFin > DateTime.MinValue)
                    spR.Prepare(tipo, SedeCompetenciaID, null, FechaInicio, FechaFin, CURPEmpleado, NombreEmpleado, PrimerApellidoEmpleado, SegundoApellidoEmpleado, RFCCURPPatron, NombrePatron, NumeroExpediente, Tipo);
                else
                    spR.Prepare(tipo, SedeCompetenciaID, null, null, null, CURPEmpleado, NombreEmpleado, PrimerApellidoEmpleado, SegundoApellidoEmpleado, RFCCURPPatron, NombrePatron, NumeroExpediente, 1);

                System.Data.DataSet ds = spR.ToDataSet();
                spR.CloseConnection();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Ratificacion[] ListR = new Ratificacion[ds.Tables[0].Rows.Count];
                    int i = 0;
                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Ratificacion R = new Ratificacion()
                        {
                            RatificacionID = Guid.Parse(dr["RatificacionID"] != null && dr["RatificacionID"] != DBNull.Value ? dr["RatificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            FolioRatificacion = Convert.ToString(dr["FolioRatificacion"] != null && dr["FolioRatificacion"] != DBNull.Value ? dr["FolioRatificacion"] : ""),
                            NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : ""),
                            EmpleadoID = Guid.Parse(dr["EmpleadoID"] != null && dr["EmpleadoID"] != DBNull.Value ? dr["EmpleadoID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            PatronID = Guid.Parse(dr["PatronID"] != null && dr["PatronID"] != DBNull.Value ? dr["PatronID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            FechaPago = Convert.ToDateTime(dr["FechaPago"] != null && dr["FechaPago"] != DBNull.Value ? dr["FechaPago"] : DateTime.MinValue),
                            Monto = Convert.ToDouble(dr["MontoTotalPorRatificacion"] != null && dr["MontoTotalPorRatificacion"] != DBNull.Value ? dr["MontoTotalPorRatificacion"] : 0),
                            TipoPagoID = Convert.ToInt16(dr["TipoPagoID"] != null && dr["TipoPagoID"] != DBNull.Value ? dr["TipoPagoID"] : 0),
                            Cheque = Convert.ToString(dr["Cheque"] != null && dr["Cheque"] != DBNull.Value ? dr["Cheque"] : ""),
                            Cuenta = Convert.ToString(dr["Cuenta"] != null && dr["Cuenta"] != DBNull.Value ? dr["Cuenta"] : ""),
                            Banco = Convert.ToString(dr["Banco"] != null && dr["Banco"] != DBNull.Value ? dr["Banco"] : ""),
                            SedeCompetenciaID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"] : 0),
                            //Objeto = Convert.ToString(dr["Objeto"] != null && dr["Objeto"] != DBNull.Value ? dr["Objeto"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UCaptura"] != null && dr["UCaptura"] != DBNull.Value ? dr["UCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UModifico"] != null && dr["UModifico"] != DBNull.Value ? dr["UModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : "01/01/1900 00:00:00"),
                            TipoPersonaEmpleado = Convert.ToInt16(dr["TipoPersonaEmpleado"] != null && dr["TipoPersonaEmpleado"] != DBNull.Value ? dr["TipoPersonaEmpleado"] : 0),
                            TipoPersonaPatron = Convert.ToInt16(dr["TipoPersonaPatron"] != null && dr["TipoPersonaPatron"] != DBNull.Value ? dr["TipoPersonaPatron"] : 0),
                            Procuraduria = Convert.ToBoolean(dr["Procuraduria"] != null && dr["Procuraduria"] != DBNull.Value ? dr["Procuraduria"] : false),
                            Hombre = Convert.ToInt16(dr["Hombre"] != null && dr["Hombre"] != DBNull.Value ? dr["Hombre"] : 0),
                            Mujer = Convert.ToInt16(dr["Mujer"] != null && dr["Mujer"] != DBNull.Value ? dr["Mujer"] : 0),
                            Otro = Convert.ToInt16(dr["Otro"] != null && dr["Otro"] != DBNull.Value ? dr["Otro"] : 0),
                            UsrCaptura = Convert.ToString(dr["Trabajador"] != null && dr["Trabajador"] != DBNull.Value ? dr["Trabajador"] : ""),
                            UsrModifico = Convert.ToString(dr["NombrePatron"] != null && dr["NombrePatron"] != DBNull.Value ? dr["NombrePatron"] : ""),
                            Pagado = Convert.ToBoolean(dr["Pagado"] != null && dr["Pagado"] != DBNull.Value ? dr["Pagado"] : false),
                            RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"] : 0),
                            GiroEmpresaID = Convert.ToInt32(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"] : 0),
                            ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0),
                            EmpleadoDomicilioID = Convert.ToInt64(dr["EmpleadoDomicilioID"] != null && dr["EmpleadoDomicilioID"] != DBNull.Value ? dr["EmpleadoDomicilioID"] : 0),
                            PatronDomicilioID = Convert.ToInt64(dr["PatronDomicilioID"] != null && dr["PatronDomicilioID"] != DBNull.Value ? dr["PatronDomicilioID"] : 0),

                        };
                        //try
                        //{
                        //    R.PersonaEmpleado = new Persona();
                        //    R.PersonaEmpleado.PersonaID = Guid.Parse(dr["PersonaIDEmpleado"] != null && dr["PersonaIDEmpleado"] != DBNull.Value ? dr["PersonaIDEmpleado"].ToString() : "00000000-0000-0000-0000-000000000000");
                        //    R.PersonaEmpleado.CURP = Convert.ToString(dr["CURPEmpleado"] != null && dr["CURPEmpleado"] != DBNull.Value ? dr["CURPEmpleado"] : "");
                        //    R.PersonaEmpleado.Nombre = Convert.ToString(dr["NombrePersonaEmpleado"] != null && dr["NombrePersonaEmpleado"] != DBNull.Value ? dr["NombrePersonaEmpleado"] : "");
                        //    R.PersonaEmpleado.PrimerApellido = Convert.ToString(dr["PrimerApellidoEmpleado"] != null && dr["PrimerApellidoEmpleado"] != DBNull.Value ? dr["PrimerApellidoEmpleado"] : "");
                        //    R.PersonaEmpleado.SegundoApellido = Convert.ToString(dr["SegundoApellidoEmpleado"] != null && dr["SegundoApellidoEmpleado"] != DBNull.Value ? dr["SegundoApellidoEmpleado"] : "");
                        //    R.PersonaEmpleado.NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacionEmpleado"] != null && dr["NumeroIdentificacionEmpleado"] != DBNull.Value ? dr["NumeroIdentificacionEmpleado"] : "");

                        //    R.EmpresaEmpleado = new Empresa();
                        //    R.EmpresaEmpleado.EmpresaID = Guid.Parse(dr["EmpresaIDEmpleado"] != null && dr["EmpresaIDEmpleado"] != DBNull.Value ? dr["EmpresaIDEmpleado"].ToString() : "00000000-0000-0000-0000-000000000000");
                        //    R.EmpresaEmpleado.RFC = Convert.ToString(dr["RFCEmpleado"] != null && dr["RFCEmpleado"] != DBNull.Value ? dr["RFCEmpleado"] : "");
                        //    R.EmpresaEmpleado.NombreComercial = Convert.ToString(dr["NombreComercialEmpleado"] != null && dr["NombreComercialEmpleado"] != DBNull.Value ? dr["NombreComercialEmpleado"] : "");
                        //    R.EmpresaEmpleado.RazonSocial = Convert.ToString(dr["RazonSocialEmpleado"] != null && dr["RazonSocialEmpleado"] != DBNull.Value ? dr["RazonSocialEmpleado"] : "");

                        R.Conciliador = new Conciliador();
                        R.Conciliador.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0);
                        R.Conciliador.Nombre = Convert.ToString(dr["NombreConciliador"] != null && dr["NombreConciliador"] != DBNull.Value ? dr["NombreConciliador"] : "");
                        R.Conciliador.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        R.Conciliador.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        
                        //    R.EmpresaPatron = new Empresa();
                        //    R.EmpresaPatron.EmpresaID = Guid.Parse(dr["EmpresaIDPatron"] != null && dr["EmpresaIDPatron"] != DBNull.Value ? dr["EmpresaIDPatron"].ToString() : "00000000-0000-0000-0000-000000000000");
                        //    R.EmpresaPatron.RFC = Convert.ToString(dr["RFCPatron"] != null && dr["RFCPatron"] != DBNull.Value ? dr["RFCPatron"] : "");
                        //    R.EmpresaPatron.NombreComercial = Convert.ToString(dr["NombreComercialPatron"] != null && dr["NombreComercialPatron"] != DBNull.Value ? dr["NombreComercialPatron"] : "");
                        //    R.EmpresaPatron.RazonSocial = Convert.ToString(dr["RazonSocialPatron"] != null && dr["RazonSocialPatron"] != DBNull.Value ? dr["RazonSocialPatron"] : "");

                        //    R.TipoPago = new TipoPago();
                        //    R.TipoPago.TipoPagoID = Convert.ToInt16(dr["TipoPagoID"] != null && dr["TipoPagoID"] != DBNull.Value ? dr["TipoPagoID"] : 0);
                        //    R.TipoPago.Nombre = Convert.ToString(dr["NombreTipoPago"] != null && dr["NombreTipoPago"] != DBNull.Value ? dr["NombreTipoPago"] : "");

                        R.Sede = new Sede();
                        R.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                        R.Sede.Nombre = Convert.ToString(dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"] : "");


                        R.UCaptura = new Usuario();
                        R.UCaptura.NombreCompleto =  Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                        //}
                        //catch (Exception ex)
                        //{
                        //}
                        ListR[i] = R;
                        i += 1;
                    }
                    #endregion
                    return ListR;
                }
                return null;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spR != null)
                {
                    spR.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spR.Dispose();
                }
            }
        }

        public Ratificacion AddEntity(Ratificacion ratificacion)
        {
            Ratificacion rat = new Ratificacion();
            Guid RatID = Guid.Parse("00000000-0000-0000-0000-000000000000"); // Guid.NewGuid(); 
            string Exp = "";
            ResourceAccess.Procedures.uspRatificacion spRa = new ResourceAccess.Procedures.uspRatificacion();
            //bool result = false;

            if (ratificacion != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spRa.UseTransaction = true;
                    spRa.ActiveTransaction = tran;
                    spRa.Prepare(
                        action,
                        null,
                        ratificacion.FolioRatificacion,
                        ratificacion.NumeroExpediente,
                        ratificacion.EmpleadoID,
                        ratificacion.PatronID,
                        ratificacion.FechaPago,
                        ratificacion.Monto,
                        ratificacion.TipoPagoID,
                        ratificacion.Cheque,
                        ratificacion.Cuenta,
                        ratificacion.Banco,
                        ratificacion.SedeCompetenciaID,
                        ratificacion.Objeto,
                        ratificacion.Activo,
                        ratificacion.UsuarioCaptura,
                        DateTime.Now,
                        ratificacion.UsuarioModifico,
                        DateTime.Now,
                        ratificacion.TipoPersonaEmpleado,
                        ratificacion.TipoPersonaPatron,
                        ratificacion.Especifique,
                        ratificacion.Procuraduria,
                        ratificacion.RamaEmpresaID != null ? ratificacion.RamaEmpresaID : 0,
                        ratificacion.GiroEmpresaID != null ? ratificacion.GiroEmpresaID : 0,
                        ratificacion.GiroObservaciones,
                        ratificacion.ConciliadorID != null ? ratificacion.ConciliadorID : 0,
                        ratificacion.RepresentanteEmpleadoID != null ? ratificacion.RepresentanteEmpleadoID : 0,
                        ratificacion.EmpleadoDomicilioID != null ? ratificacion.EmpleadoDomicilioID : 0,
                        ratificacion.PatronDomicilioID != null ? ratificacion.PatronDomicilioID : 0,
                        ratificacion.Pagado

                        );

                    spRa.Execute();
                    Exp = spRa.Parameters["Exp"].Value.ToString() != "" ?
                      spRa.Parameters["Exp"].Value.ToString() : Exp;
                    RatID = spRa.Parameters["RatID"].Value.ToString() != "" ?
                       Guid.Parse(spRa.Parameters["RatID"].Value.ToString()) : RatID;


                    rat.RatificacionID = RatID;
                    rat.NumeroExpediente = Exp;

                    tran.Commit();

                    //result = true;
                }
                catch (Exception ex)
                {
                    if (tran != null)
                    {
                        tran.Rollback();
                    }
                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    //result = false;
                }
                finally
                {
                    if (tran != null)
                    {
                        tran.Dispose();
                        tran = null;
                    }
                    if (spRa != null)
                    {
                        spRa.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spRa.Dispose();
                    }
                }
            }
            return rat;
        }
        public bool UpdateEntity(Ratificacion ratificacion)
        {
            bool result = false;
            ResourceAccess.Procedures.uspRatificacion spRa = new ResourceAccess.Procedures.uspRatificacion();

            if (ratificacion != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spRa.UseTransaction = true;
                    spRa.ActiveTransaction = tran;
                    spRa.Prepare(
                         action,
                        ratificacion.RatificacionID,
                        ratificacion.FolioRatificacion,
                        ratificacion.NumeroExpediente,
                        ratificacion.EmpleadoID,
                        ratificacion.PatronID,
                        //ratificacion.FechaPago,
                        ratificacion.Monto,
                        ratificacion.TipoPagoID,
                        ratificacion.Cheque,
                        ratificacion.Cuenta,
                        ratificacion.Banco,
                        ratificacion.SedeCompetenciaID,
                        ratificacion.Objeto,
                        ratificacion.Activo,
                        ratificacion.UsuarioModifico,
                        ratificacion.FechaModifico,
                        ratificacion.TipoPersonaEmpleado,
                        ratificacion.TipoPersonaPatron,
                        ratificacion.Pagado
                   );

                    spRa.Execute();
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
                    if (spRa != null)
                    {
                        spRa.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spRa.Dispose();
                    }
                }
            }
            return result;
        }
        public bool DeleteLogicEntity(Ratificacion ratificacion)
        {
            bool result = false;
            ResourceAccess.Procedures.uspRatificacion spRa = new ResourceAccess.Procedures.uspRatificacion();

            if (ratificacion != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spRa.UseTransaction = true;
                    spRa.ActiveTransaction = tran;
                    spRa.Prepare(action, ratificacion.RatificacionID, UsuarioModifico, DateTime.Now);

                    spRa.Execute();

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
                    if (spRa != null)
                    {
                        spRa.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spRa.Dispose();
                    }
                }
            }
            return result;
        }
    }
}