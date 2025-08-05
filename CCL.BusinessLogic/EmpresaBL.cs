using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;
using CCL.BusinessLogic;

namespace CCL.BusinessLogic
{
    //EmpresaBL
    public class EmpresaBL : Empresa
    {
        public List<Empresa> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspEmpresa spEmp = new ResourceAccess.Procedures.uspEmpresa();
            try
            {
                #region Consultar el listado de Empresas activas

                
                spEmp.UseTransaction = false;

                spEmp.Prepare(tipo, null);  // listar empresa

                System.Data.DataSet ds = spEmp.ToDataSet();

                List<Empresa> ListEmp = new List<Empresa>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Empresa Emp = new Empresa()
                    {
                        EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : ""),
                        RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : ""),
                        NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"] : ""),
                        
                        UsuarioID = Convert.ToInt16(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"].ToString() : "0"),
                        Correo = Convert.ToString(dr["Correo"] != null && dr["Correo"] != DBNull.Value ? dr["Correo"].ToString() : ""),
                        
                        Telefono = Convert.ToString(dr["Telefono"] != null && dr["Telefono"] != DBNull.Value ? dr["Telefono"].ToString() : ""),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : ""),
                        FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : ""),
                        FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0")

                    };

                    Emp.RegimenJuridico = new RegimenJuridico();
                    Emp.RegimenJuridico.RegimenJuridicoID = Convert.ToInt16(dr["RegimenJuridicoID"] != null && dr["RegimenJuridicoID"] != DBNull.Value ? dr["RegimenJuridicoID"].ToString() : "0");
                    Emp.RegimenJuridico.Nombre = Convert.ToString(dr["RegimenJuridico"] != null && dr["RegimenJuridico"] != DBNull.Value ? dr["RegimenJuridico"].ToString() : "");

                    Emp.RamaEmpresa = new RamaEmpresa();
                    Emp.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"].ToString() : "0");
                    Emp.RamaEmpresa.Nombre = Convert.ToString(dr["RamaEmpresa"] != null && dr["RamaEmpresa"] != DBNull.Value ? dr["RamaEmpresa"].ToString() : "");

                    Emp.GiroEmpresa = new GiroEmpresa();
                    Emp.GiroEmpresa.GiroEmpresaID = Convert.ToInt32(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"].ToString() : "0");
                    Emp.GiroEmpresa.Nombre = Convert.ToString(dr["GiroEmpresa"] != null && dr["GiroEmpresa"] != DBNull.Value ? dr["GiroEmpresa"].ToString() : "");

                    Emp.Buzon = new Buzon();
                    Emp.Buzon.Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"].ToString() : "");
                    Emp.Digitalizacion = new Digitalizacion();
                    Emp.Digitalizacion.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");

                    Emp.Domicilio = new Domicilio();
                    Emp.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    Emp.Domicilio.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");
                    Emp.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    Emp.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    Emp.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"].ToString() : "");
                    Emp.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"].ToString() : "");
                    Emp.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"].ToString() : "");
                    Emp.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"].ToString() : "");

                    Emp.Domicilio.Entidad = new Entidad();
                    Emp.Domicilio.Municipio = new Municipio();
                    Emp.Domicilio.Localidad = new Localidad();
                    Emp.Domicilio.TipoVialidad = new TipoVialidad();

                    Emp.Domicilio.Entidad.EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : "");
                    Emp.Domicilio.Entidad.Nombre = Convert.ToString(dr["Entidad"] != null && dr["Entidad"] != DBNull.Value ? dr["Entidad"].ToString() : "");

                    Emp.Domicilio.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "");
                    Emp.Domicilio.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"].ToString() : "");

                    //Empresas que pudieran no tener domicilio
                    try
                    {
                        Emp.Domicilio.Localidad.LocalidadID = Convert.ToInt64(dr["LocalidadID"] != null && dr["LocalidadID"] != DBNull.Value ? dr["LocalidadID"].ToString() : "");
                        Emp.Domicilio.Localidad.NombreLocalidad = Convert.ToString(dr["Localidad"] != null && dr["Localidad"] != DBNull.Value ? dr["Localidad"].ToString() : "");

                        Emp.Domicilio.TipoVialidad.TipoVialidadID = Convert.ToInt32(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "");
                        Emp.Domicilio.TipoVialidad.Nombre = Convert.ToString(dr["TipoVialidad"] != null && dr["TipoVialidad"] != DBNull.Value ? dr["TipoVialidad"].ToString() : "");

                        Emp.Domicilio.CPVal = new CP();
                        Emp.Domicilio.CPVal.Codigo = Emp.Domicilio.CP;
                        Emp.Domicilio.CPVal.Asenta = Emp.Domicilio.Colonia;
                    }
                    catch { }

                    ListEmp.Add(Emp) ;
                }

                #endregion

                return ListEmp;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spEmp != null)
                {
                    spEmp.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spEmp.Dispose();
                }

            }

        }

        public Empresa[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspEmpresa spEmp = new ResourceAccess.Procedures.uspEmpresa();
            try
            {
                #region Consultar el listado de nombres de Empresa
                                
                spEmp.UseTransaction = false;

                spEmp.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spEmp.ToDataSet();

                Empresa[] ListE = new Empresa[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {

                    Empresa E =
                        new Empresa()
                        {
                            EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : ""),
                            RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : ""),
                            NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"] : ""),
                            UsuarioID = Convert.ToInt16(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"].ToString() : "0"),
                            Correo = Convert.ToString(dr["Correo"] != null && dr["Correo"] != DBNull.Value ? dr["Correo"].ToString() : ""),

                            Telefono = Convert.ToString(dr["Telefono"] != null && dr["Telefono"] != DBNull.Value ? dr["Telefono"].ToString() : ""),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : ""),
                            FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : ""),
                            FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0")
                        };

                    E.RegimenJuridico = new RegimenJuridico();
                    E.RegimenJuridico.RegimenJuridicoID = Convert.ToInt16(dr["RegimenJuridicoID"] != null && dr["RegimenJuridicoID"] != DBNull.Value ? dr["RegimenJuridicoID"].ToString() : "0");
                    E.RegimenJuridico.Nombre = Convert.ToString(dr["RegimenJuridico"] != null && dr["RegimenJuridico"] != DBNull.Value ? dr["RegimenJuridico"].ToString() : "");

                    E.RamaEmpresa = new RamaEmpresa();
                    E.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"].ToString() : "0");
                    E.RamaEmpresa.Nombre = Convert.ToString(dr["RamaEmpresa"] != null && dr["RamaEmpresa"] != DBNull.Value ? dr["RamaEmpresa"].ToString() : "");

                    E.GiroEmpresa = new GiroEmpresa();
                    E.GiroEmpresa.GiroEmpresaID = Convert.ToInt32(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"].ToString() : "0");
                    E.GiroEmpresa.Nombre = Convert.ToString(dr["GiroEmpresa"] != null && dr["GiroEmpresa"] != DBNull.Value ? dr["GiroEmpresa"].ToString() : "");


                    E.Domicilio = new Domicilio();
                    E.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    E.Domicilio.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");
                    E.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    E.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    E.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"].ToString() : "");
                    E.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"].ToString() : "");
                    E.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"].ToString() : "");
                    E.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"].ToString() : "");

                    E.Domicilio.Entidad = new Entidad();
                    E.Domicilio.Municipio = new Municipio();
                    E.Domicilio.Localidad = new Localidad();
                    E.Domicilio.TipoVialidad = new TipoVialidad();

                    E.Domicilio.Entidad.EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : "");
                    E.Domicilio.Entidad.Nombre = Convert.ToString(dr["Entidad"] != null && dr["Entidad"] != DBNull.Value ? dr["Entidad"].ToString() : "");

                    E.Domicilio.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "");
                    E.Domicilio.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"].ToString() : "");

                    //Empresas que pudieran no tener domicilio
                    try
                    {
                        E.Domicilio.Localidad.LocalidadID = Convert.ToInt64(dr["LocalidadID"] != null && dr["LocalidadID"] != DBNull.Value ? dr["LocalidadID"].ToString() : "");
                        E.Domicilio.Localidad.NombreLocalidad = Convert.ToString(dr["Localidad"] != null && dr["Localidad"] != DBNull.Value ? dr["Localidad"].ToString() : "");

                        E.Domicilio.TipoVialidad.TipoVialidadID = Convert.ToInt32(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "");
                        E.Domicilio.TipoVialidad.Nombre = Convert.ToString(dr["TipoVialidad"] != null && dr["TipoVialidad"] != DBNull.Value ? dr["TipoVialidad"].ToString() : "");

                        E.Domicilio.CPVal = new CP();
                        E.Domicilio.CPVal.Codigo = E.Domicilio.CP;
                        E.Domicilio.CPVal.Asenta = E.Domicilio.Colonia;
                    }
                    catch  { }



                    ListE[i] = E;
                    i += 1;

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListE;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spEmp != null)
                {
                    spEmp.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spEmp.Dispose();
                }

            }




        }

        public Empresa GetEmpresaByRFC(string RFC)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            Empresa Emp = new Empresa();
            CCL.ResourceAccess.Procedures.uspEmpresa spEmp = new ResourceAccess.Procedures.uspEmpresa();
            try
            {
                #region Consultar la Empresa activa
                                
                spEmp.UseTransaction = false;

                spEmp.Prepare(tipo, null, RFC.Replace('_','&'));  // Buscar EMPRESA por RFC

                System.Data.DataSet ds = spEmp.ToDataSet();


                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Emp =
                        new Empresa()
                        {
                            EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : ""),
                            RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : ""),
                            NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"] : ""),                            
                            UsuarioID = Convert.ToInt16(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"] : "0"),
                            Correo = Convert.ToString(dr["Correo"]),
                            
                            Telefono = Convert.ToString(dr["Telefono"] != null && dr["Telefono"] != DBNull.Value ? dr["Telefono"] : ""),

                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"]),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"]),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"]),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"]),
                            Activo = Convert.ToInt16(dr["Activo"])
                        };

                    Emp.RegimenJuridico = new RegimenJuridico();
                    Emp.RegimenJuridico.RegimenJuridicoID = Convert.ToInt16(dr["RegimenJuridicoID"] != null && dr["RegimenJuridicoID"] != DBNull.Value ? dr["RegimenJuridicoID"].ToString() : "0");
                    Emp.RegimenJuridico.Nombre = Convert.ToString(dr["RegimenJuridico"] != null && dr["RegimenJuridico"] != DBNull.Value ? dr["RegimenJuridico"].ToString() : "");

                    Emp.RamaEmpresa = new RamaEmpresa();
                    Emp.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"].ToString() : "0");
                    Emp.RamaEmpresa.Nombre = Convert.ToString(dr["RamaEmpresa"] != null && dr["RamaEmpresa"] != DBNull.Value ? dr["RamaEmpresa"].ToString() : "");

                    Emp.GiroEmpresa = new GiroEmpresa();
                    Emp.GiroEmpresa.GiroEmpresaID = Convert.ToInt32(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"].ToString() : "0");
                    Emp.GiroEmpresa.Nombre = Convert.ToString(dr["GiroEmpresa"] != null && dr["GiroEmpresa"] != DBNull.Value ? dr["GiroEmpresa"].ToString() : "");

                    Emp.Domicilio = new Domicilio();
                    Emp.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"] : "0");
                    Emp.Domicilio.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"] : "");
                    Emp.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"] : "");
                    Emp.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"] : "");
                    Emp.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"] : "");
                    Emp.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    Emp.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");
                
                }

                #endregion

                return Emp;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spEmp != null)
                {
                    spEmp.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spEmp.Dispose();
                }

            }




        }


        public Empresa[] GetEmpresaByNombre(string RFC, string Razon, string Nombre)
        {
            int tipo = (Int16)DBAction.BUSCAR_SEGUNDA;
            CCL.ResourceAccess.Procedures.uspEmpresa spEmp = new ResourceAccess.Procedures.uspEmpresa();

            try
            {
                #region Consultar la Empresa activa


                spEmp.UseTransaction = false;

                spEmp.Prepare(tipo, (RFC != "_" ? RFC.Replace("-", "&") : null), 
                        (Razon != "_" ? Razon.Replace("-", "&") : null),
                        (Nombre != "_" ? Nombre.Replace("-", "&") : null));  // Buscar EMPRESA por RFC

                System.Data.DataSet ds = spEmp.ToDataSet();

                Empresa[] ListE = new Empresa[ds.Tables[0].Rows.Count];
                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Empresa Emp =
                        new Empresa()
                        {
                            EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : ""),
                            RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : ""),
                            NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"] : ""),
                            UsuarioID = Convert.ToInt16(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"] : "0"),
                            Correo = Convert.ToString(dr["Correo"]),

                            Telefono = Convert.ToString(dr["Telefono"] != null && dr["Telefono"] != DBNull.Value ? dr["Telefono"] : ""),

                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"]),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"]),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"]),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"]),
                            Activo = Convert.ToInt16(dr["Activo"])
                        };

                    Emp.RegimenJuridico = new RegimenJuridico();
                    Emp.RegimenJuridico.RegimenJuridicoID = Convert.ToInt16(dr["RegimenJuridicoID"] != null && dr["RegimenJuridicoID"] != DBNull.Value ? dr["RegimenJuridicoID"].ToString() : "0");
                    Emp.RegimenJuridico.Nombre = Convert.ToString(dr["RegimenJuridico"] != null && dr["RegimenJuridico"] != DBNull.Value ? dr["RegimenJuridico"].ToString() : "");

                    Emp.RamaEmpresa = new RamaEmpresa();
                    Emp.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"].ToString() : "0");
                    Emp.RamaEmpresa.Nombre = Convert.ToString(dr["RamaEmpresa"] != null && dr["RamaEmpresa"] != DBNull.Value ? dr["RamaEmpresa"].ToString() : "");

                    Emp.GiroEmpresa = new GiroEmpresa();
                    Emp.GiroEmpresa.GiroEmpresaID = Convert.ToInt32(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"].ToString() : "0");
                    Emp.GiroEmpresa.Nombre = Convert.ToString(dr["GiroEmpresa"] != null && dr["GiroEmpresa"] != DBNull.Value ? dr["GiroEmpresa"].ToString() : "");

                    Emp.Domicilio = new Domicilio();
                    Emp.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"] : "0");
                    Emp.Domicilio.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"] : "");
                    Emp.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"] : "");
                    Emp.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"] : "");
                    Emp.Domicilio.ColoniaCapturada = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    Emp.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"] : "");
                    Emp.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"] : "");
                    Emp.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    Emp.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");
                    Emp.Domicilio.ReferenciaCalles = Convert.ToString(dr["ReferenciaCalles"] != null && dr["ReferenciaCalles"] != DBNull.Value ? dr["ReferenciaCalles"] : "");

                    Emp.Domicilio.TipoVialidad = new TipoVialidad();
                    Emp.Domicilio.TipoVialidad.TipoVialidadID = Convert.ToInt16(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"] : "0");

                    ListE[i] = Emp;
                    i += 1;
                }

                #endregion

                return ListE;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spEmp != null)
                {
                    spEmp.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spEmp.Dispose();
                }

            }




        }



        //Get By ID

        public Empresa GetEmpresaByID(string ID)
        {
            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            Empresa Emp = new Empresa();
            CCL.ResourceAccess.Procedures.uspEmpresa spEmp = new ResourceAccess.Procedures.uspEmpresa();
            try
            {
                #region Consultar la Empresa activa
                                
                spEmp.UseTransaction = false;

                spEmp.Prepare(tipo, Guid.Parse(ID), null);  // Buscar EMPRESA por RFC

                System.Data.DataSet ds = spEmp.ToDataSet();


                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Emp =
                        new Empresa()
                        {
                            EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : ""),
                            RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : ""),
                            NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"] : ""),                            
                            UsuarioID = Convert.ToInt16(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"] : "0"),
                            Correo = Convert.ToString(dr["Correo"]),
                            
                            Telefono = Convert.ToString(dr["Telefono"] != null && dr["Telefono"] != DBNull.Value ? dr["Telefono"] : ""),

                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"]),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"]),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"]),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"]),
                            Activo = Convert.ToInt16(dr["Activo"])
                        };

                    Emp.RegimenJuridico = new RegimenJuridico();
                    Emp.RegimenJuridico.RegimenJuridicoID = Convert.ToInt16(dr["RegimenJuridicoID"] != null && dr["RegimenJuridicoID"] != DBNull.Value ? dr["RegimenJuridicoID"].ToString() : "0");
                    Emp.RegimenJuridico.Nombre = Convert.ToString(dr["RegimenJuridico"] != null && dr["RegimenJuridico"] != DBNull.Value ? dr["RegimenJuridico"].ToString() : "");

                    Emp.RamaEmpresa = new RamaEmpresa();
                    Emp.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"].ToString() : "0");
                    Emp.RamaEmpresa.Nombre = Convert.ToString(dr["RamaEmpresa"] != null && dr["RamaEmpresa"] != DBNull.Value ? dr["RamaEmpresa"].ToString() : "");

                    Emp.GiroEmpresa = new GiroEmpresa();
                    Emp.GiroEmpresa.GiroEmpresaID = Convert.ToInt32(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"].ToString() : "0");
                    Emp.GiroEmpresa.Nombre = Convert.ToString(dr["GiroEmpresa"] != null && dr["GiroEmpresa"] != DBNull.Value ? dr["GiroEmpresa"].ToString() : "");

                }

                #endregion

                return Emp;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spEmp != null)
                {
                    spEmp.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spEmp.Dispose();
                }

            }




        }

        public Guid AddEntity(Empresa empresa)
        {
            bool result = false;
            Guid ResultID = Guid.Parse("00000000-0000-0000-0000-000000000000");
            ResourceAccess.Procedures.uspEmpresa spEmp = new ResourceAccess.Procedures.uspEmpresa();
            if (empresa != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spEmp.UseTransaction = true;
                    spEmp.ActiveTransaction = tran;
                    spEmp.Prepare( action, null, empresa.RFC, empresa.RazonSocial, empresa.NombreComercial, 
                        (empresa.RegimenJuridico != null ?  empresa.RegimenJuridico.RegimenJuridicoID : 0),
                        empresa.UsuarioID,
                        empresa.RamaEmpresa != null ? empresa.RamaEmpresa.RamaEmpresaID : 0, 
                        empresa.GiroEmpresa != null ? empresa.GiroEmpresa.GiroEmpresaID : 0, 
                        empresa.Correo, empresa.Telefono,                      
                        empresa.UsuarioCaptura, empresa.FechaCaptura, empresa.UsuarioModifico,
                        empresa.FechaModifico, empresa.Activo);

                    spEmp.Execute();

                    ResultID = Guid.Parse(spEmp.Parameters["ResultID"].Value.ToString());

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
                    if (spEmp != null)
                    {
                        spEmp.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spEmp.Dispose();
                    }

                }
            }

            return ResultID;
        }

        public bool UpdateEntity(Empresa empresa)
        {
            bool result = false;
            ResourceAccess.Procedures.uspEmpresa spEmp = new ResourceAccess.Procedures.uspEmpresa();
            if (empresa != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spEmp.UseTransaction = true;
                    spEmp.ActiveTransaction = tran;
                    spEmp.Prepare(action, empresa.EmpresaID, empresa.RFC, empresa.RazonSocial, empresa.NombreComercial,
                        (empresa.RegimenJuridico != null ? empresa.RegimenJuridico.RegimenJuridicoID : 0), 
                        empresa.UsuarioID,
                        empresa.RamaEmpresa != null ? empresa.RamaEmpresa.RamaEmpresaID : 0,
                        empresa.GiroEmpresa != null ? empresa.GiroEmpresa.GiroEmpresaID : 0,
                        empresa.Correo, empresa.Telefono,
                        
                        empresa.UsuarioCaptura, empresa.FechaCaptura, empresa.UsuarioModifico,
                        empresa.FechaModifico, empresa.Activo);

                    spEmp.Execute();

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
                    if (spEmp != null)
                    {
                        spEmp.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spEmp.Dispose();
                    }

                }
            }

            return result;
        }

        public bool DeleteLogicEntity(Empresa empresa)
        {
            bool result = false;
            ResourceAccess.Procedures.uspEmpresa spEmp = new ResourceAccess.Procedures.uspEmpresa();
            if (empresa != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spEmp.UseTransaction = true;
                    spEmp.ActiveTransaction = tran;
                    spEmp.Prepare(action, empresa.EmpresaID);

                    spEmp.Execute();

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
                    if (spEmp != null)
                    {
                        spEmp.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spEmp.Dispose();
                    }

                }
            }

            return result;
        }

    }
}
