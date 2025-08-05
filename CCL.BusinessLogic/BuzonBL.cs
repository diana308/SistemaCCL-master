using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.ResourceAccess;

namespace CCL.BusinessLogic
{
    public class BuzonBL : Buzon
    {

        public List<Buzon> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspBuzon spBu = new ResourceAccess.Procedures.uspBuzon();
            try
            {
                #region Consultar el listado de buzones


                
                spBu.UseTransaction = false;

                spBu.Prepare(tipo, null);  // listar buzones

                System.Data.DataSet ds = spBu.ToDataSet();

                List<Buzon> ListBuzones = new List<Buzon>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    //ListBuzones.Add(
                    Buzon B = new Buzon()
                    {
                        BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        PropietarioID = Guid.Parse(dr["PropietarioID"] != null && dr["PropietarioID"] != DBNull.Value ? dr["PropietarioID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        TipoPersonaID = Convert.ToInt64(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"] : 0),
                        Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"] : ""),
                        Contrasena = Convert.ToString(dr["Contrasena"] != null && dr["Contrasena"] != DBNull.Value ? dr["Contrasena"] : ""),
                        UsuarioID = Convert.ToInt64(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"] : 0),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),
                        FechaCreacion = Convert.ToDateTime(dr["FechaCreacion"] != null && dr["FechaCreacion"] != DBNull.Value ? dr["FechaCreacion"] : DateTime.MinValue),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        ActivoBool = dr["Activo"] != null && dr["Activo"] != DBNull.Value ?
                                        dr["Activo"].ToString() == "1" ? true : false : false,
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        Propietario = Convert.ToString(dr["Propietario"] != null && dr["Propietario"] != DBNull.Value ? dr["Propietario"] : ""),
                        CambioContrasena = Convert.ToBoolean(dr["CambioContrasena"] != null && dr["CambioContrasena"] != DBNull.Value ? dr["CambioContrasena"] : false),                    
                        DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0)
                    };
                    B.TipoSujeto = new TipoSujeto();
                    B.TipoSujeto.Nombre = Convert.ToString(dr["NombreTipoPersona"]);

                    ListBuzones.Add(B);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListBuzones;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                //if (tran != null)
                //{
                //    tran.Dispose();
                //    tran = null;
                //}
                if (spBu != null)
                {
                    spBu.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spBu.Dispose();
                }

            }


        }

        public Guid AddEntity(Buzon buzon)
        {
            bool result = false;
            Guid ResultID = Guid.Parse("00000000-0000-0000-0000-000000000000");
            ResourceAccess.Procedures.uspBuzon spBu = new ResourceAccess.Procedures.uspBuzon();

            if (buzon != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spBu.UseTransaction = false;
                    //spBu.ActiveTransaction = tran;
                    spBu.Prepare(action, null, buzon.PropietarioID, buzon.TipoPersonaID, buzon.Usuario, buzon.Contrasena, buzon.UsuarioID, buzon.Observaciones, DateTime.Now, buzon.Activo, buzon.UsuarioCaptura, DateTime.Now, buzon.UsuarioModifico, DateTime.Now);


                    spBu.Execute();
                    ResultID = Guid.Parse(spBu.Parameters["ResultID"].Value.ToString());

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
                    result = false;
                }
                finally
                {
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                    if (spBu != null)
                    {
                        spBu.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spBu.Dispose();
                    }

                }
            }

            return ResultID;
        }

        /*
        public Usuario GetEntityByID(Int64 EntityID)
        {
            throw new NotImplementedException();
        }

        */

        public bool UpdateEntity(Buzon buzon)
        {
            bool result = false;
            ResourceAccess.Procedures.uspBuzon spBu = new ResourceAccess.Procedures.uspBuzon();
            System.Data.SqlClient.SqlTransaction tran = null;

            if (buzon != null)
            {
                
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spBu.UseTransaction = true;
                    spBu.ActiveTransaction = tran;
                    spBu.Prepare(action, buzon.BuzonID, buzon.Usuario, buzon.Contrasena, buzon.UsuarioID, buzon.Observaciones, buzon.Activo, buzon.UsuarioModifico, DateTime.Now, buzon.DigitalizacionID);

                    spBu.Execute();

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
                    if (spBu != null)
                    {
                        spBu.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spBu.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(Buzon buzon)
        {
            bool result = false;
            ResourceAccess.Procedures.uspBuzon spBu = new ResourceAccess.Procedures.uspBuzon();
            if (buzon != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spBu.UseTransaction = false;
                    //spBu.ActiveTransaction = tran;
                    spBu.Prepare(action, buzon.BuzonID, UsuarioModifico, DateTime.Now);

                    spBu.Execute();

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
                    result = false;
                }
                finally
                {
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                    if (spBu != null)
                    {
                        spBu.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spBu.Dispose();
                    }

                }
            }

            return result;
        }

        public Buzon GetEntityByLogin(string Usuario, string Contrasena)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspBuzon spBu = new ResourceAccess.Procedures.uspBuzon();
            try
            {
                #region Consultar el buzon buscado

                
                spBu.UseTransaction = false;

                spBu.Prepare(tipo, null, null, Usuario.Replace('_','&'), Contrasena, null);  // listar buzones

                System.Data.DataSet ds = spBu.ToDataSet();

                Buzon B = new Buzon();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    // B = new Buzon();
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];
                    B.CambioContrasena = Convert.ToBoolean(dr["CambioContrasena"] != null && dr["CambioContrasena"] != DBNull.Value ? dr["CambioContrasena"] : false);
                    B.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"].ToString() : "0");

                    B.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.PropietarioID = Guid.Parse(dr["PropietarioID"] != null && dr["PropietarioID"] != DBNull.Value ? dr["PropietarioID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.TipoPersonaID = Convert.ToInt64(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"] : 0);
                    B.Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"] : "");
                    B.Contrasena = Convert.ToString(dr["Contrasena"] != null && dr["Contrasena"] != DBNull.Value ? dr["Contrasena"] : "");
                    B.UsuarioID = Convert.ToInt64(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"] : 0);
                    B.Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : "");
                    B.FechaCreacion = Convert.ToDateTime(dr["FechaCreacion"] != null && dr["FechaCreacion"] != DBNull.Value ? dr["FechaCreacion"] : DateTime.MinValue);
                    B.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0);
                    B.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    B.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue);
                    B.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    B.FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue);
                    if (B.TipoPersonaID == 1)
                    {
                        B.Persona = new Persona();
                        B.Persona.Nombre = Convert.ToString(dr["NombrePersona"]);
                        B.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"]);
                        B.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"]);
                        B.Persona.Correo = Convert.ToString(dr["CorreoPersona"]);
                    }
                    else
                    {
                        B.Empresa = new Empresa();
                        B.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"]);
                        B.Empresa.RegimenJuridico = new RegimenJuridico();
                        B.Empresa.RegimenJuridico.RegimenJuridicoID = Convert.ToInt16(dr["RegimenJuridicoID"]);
                        B.Empresa.Correo = Convert.ToString(dr["CorreoEmpresa"]);
                        B.RegimenJuridico = new RegimenJuridico();
                        B.RegimenJuridico.Nombre = Convert.ToString(dr["NombreRegimenJuridico"]);
                    }

                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return B;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                //if (tran != null)
                //{
                //    tran.Dispose();
                //    tran = null;
                //}
                if (spBu != null)
                {
                    spBu.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spBu.Dispose();
                }

            }


        }

        public Buzon GetEntityByPropietario(string PropietarioID)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspBuzon spBu = new ResourceAccess.Procedures.uspBuzon();
            try
            {
                #region Consultar el buzon buscado


                spBu.UseTransaction = false;

                spBu.Prepare(tipo, Guid.Parse(PropietarioID), null, null, null, null);  // listar buzones

                System.Data.DataSet ds = spBu.ToDataSet();

                Buzon B = new Buzon();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    // B = new Buzon();
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    B.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.PropietarioID = Guid.Parse(dr["PropietarioID"] != null && dr["PropietarioID"] != DBNull.Value ? dr["PropietarioID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.TipoPersonaID = Convert.ToInt64(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"] : 0);
                    B.Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"] : "");
                    B.Contrasena = Convert.ToString(dr["Contrasena"] != null && dr["Contrasena"] != DBNull.Value ? dr["Contrasena"] : "");
                    B.UsuarioID = Convert.ToInt64(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"] : 0);
                    B.Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : "");
                    B.FechaCreacion = Convert.ToDateTime(dr["FechaCreacion"] != null && dr["FechaCreacion"] != DBNull.Value ? dr["FechaCreacion"] : DateTime.MinValue);
                    B.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0);
                    B.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    B.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue);
                    B.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    B.FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue);
                    B.CambioContrasena = Convert.ToBoolean(dr["CambioContrasena"] != null && dr["CambioContrasena"] != DBNull.Value ? dr["CambioContrasena"] : false);
                    if (B.TipoPersonaID == 1)
                    {
                        B.Persona = new Persona();
                        B.Persona.Nombre = Convert.ToString(dr["NombrePersona"]);
                        B.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"]);
                        B.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"]);
                        B.Persona.Correo = Convert.ToString(dr["CorreoPersona"]);
                    }
                    else
                    {
                        B.Empresa = new Empresa();
                        B.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"]);
                        B.Empresa.RegimenJuridico = new RegimenJuridico();
                        B.Empresa.RegimenJuridico.RegimenJuridicoID = Convert.ToInt16(dr["RegimenJuridicoID"]);
                        B.Empresa.Correo = Convert.ToString(dr["CorreoEmpresa"]);
                        B.RegimenJuridico = new RegimenJuridico();
                        B.RegimenJuridico.Nombre = Convert.ToString(dr["NombreRegimenJuridico"]);
                    }

                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return B;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                //if (tran != null)
                //{
                //    tran.Dispose();
                //    tran = null;
                //}
                if (spBu != null)
                {
                    spBu.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spBu.Dispose();
                }

            }


        }

        public Buzon GetEntityByUsuario(string Usuario)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspBuzon spBu = new ResourceAccess.Procedures.uspBuzon();
            try
            {
                #region Consultar el buzon buscado


                spBu.UseTransaction = false;

                spBu.Prepare(tipo, null, null, Usuario.Replace('_', '&'), null, null);  // listar buzones

                System.Data.DataSet ds = spBu.ToDataSet();

                Buzon B = new Buzon();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    // B = new Buzon();
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];
                    B.CambioContrasena = Convert.ToBoolean(dr["CambioContrasena"] != null && dr["CambioContrasena"] != DBNull.Value ? dr["CambioContrasena"] : false);

                    B.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.PropietarioID = Guid.Parse(dr["PropietarioID"] != null && dr["PropietarioID"] != DBNull.Value ? dr["PropietarioID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.TipoPersonaID = Convert.ToInt64(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"] : 0);
                    B.Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"] : "");
                    B.Contrasena = Convert.ToString(dr["Contrasena"] != null && dr["Contrasena"] != DBNull.Value ? dr["Contrasena"] : "");
                    B.UsuarioID = Convert.ToInt64(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"] : 0);
                    B.Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : "");
                    B.FechaCreacion = Convert.ToDateTime(dr["FechaCreacion"] != null && dr["FechaCreacion"] != DBNull.Value ? dr["FechaCreacion"] : DateTime.MinValue);
                    B.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0);
                    B.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    B.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue);
                    B.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    B.FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue);
                    B.CambioContrasena = Convert.ToBoolean(dr["CambioContrasena"] != null && dr["CambioContrasena"] != DBNull.Value ? dr["CambioContrasena"] : false);
                    if (B.TipoPersonaID == 1)
                    {
                        B.Persona = new Persona();
                        B.Persona.Nombre = Convert.ToString(dr["NombrePersona"]);
                        B.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"]);
                        B.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"]);
                        B.Persona.Correo = Convert.ToString(dr["CorreoPersona"]);
                    }
                    else
                    {
                        B.Empresa = new Empresa();
                        B.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"]);
                        B.Empresa.RegimenJuridico = new RegimenJuridico();
                        B.Empresa.RegimenJuridico.RegimenJuridicoID = Convert.ToInt16(dr["RegimenJuridicoID"]);
                        B.Empresa.Correo = Convert.ToString(dr["CorreoEmpresa"]);
                        B.RegimenJuridico = new RegimenJuridico();
                        B.RegimenJuridico.Nombre = Convert.ToString(dr["NombreRegimenJuridico"]);
                    }

                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return B;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                //if (tran != null)
                //{
                //    tran.Dispose();
                //    tran = null;
                //}
                if (spBu != null)
                {
                    spBu.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spBu.Dispose();
                }

            }




        }

        public Buzon GetEntityByID(string BuzonID)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspBuzon spBu = new ResourceAccess.Procedures.uspBuzon();
            try
            {
                #region Consultar el usuario buscado


                spBu.UseTransaction = false;
                spBu.Prepare(tipo, Guid.Parse(BuzonID),null, null);  //  ID

                System.Data.DataSet ds = spBu.ToDataSet();

                Buzon B = new Buzon();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    B = new Buzon();
                    System.Data.DataRow dr;

                    dr = ds.Tables[0].Rows[0];

                    B.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.PropietarioID = Guid.Parse(dr["PropietarioID"] != null && dr["PropietarioID"] != DBNull.Value ? dr["PropietarioID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.TipoPersonaID = Convert.ToInt64(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                    B.Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"] : "");
                    B.Contrasena = Convert.ToString(dr["Contrasena"] != null && dr["Contrasena"] != DBNull.Value ? dr["Contrasena"] : "");
                    B.UsuarioID = Convert.ToInt64(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"].ToString() : "0");
                    B.Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : "");
                    B.FechaCreacion = Convert.ToDateTime(dr["FechaCreacion"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue);
                    B.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");
                    B.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    B.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue);
                    B.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    B.FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue);
                    B.CambioContrasena = Convert.ToBoolean(dr["CambioContrasena"] != null && dr["CambioContrasena"] != DBNull.Value ? dr["CambioContrasena"] : false);
                    B.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"].ToString() : "0");
                    
                    if (B.TipoPersonaID == 1)
                    {
                        B.Persona = new Persona();
                        B.Persona.Nombre = Convert.ToString(dr["NombrePersona"] != null && dr["NombrePersona"] != DBNull.Value ? dr["NombrePersona"] : "");
                        B.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        B.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        B.Persona.Correo = Convert.ToString(dr["CorreoPersona"] != null && dr["CorreoPersona"] != DBNull.Value ? dr["CorreoPersona"] : "");
                    }
                    else
                    {
                        B.Empresa = new Empresa();
                        B.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");
                        B.Empresa.RegimenJuridico = new RegimenJuridico();
                        B.Empresa.RegimenJuridico.RegimenJuridicoID = Convert.ToInt16(dr["RegimenJuridicoID"] != null && dr["RegimenJuridicoID"] != DBNull.Value ? dr["RegimenJuridicoID"].ToString() : "0");
                        B.Empresa.Correo = Convert.ToString(dr["CorreoEmpresa"] != null && dr["CorreoEmpresa"] != DBNull.Value ? dr["CorreoEmpresa"] : "");
                        B.RegimenJuridico = new RegimenJuridico();
                        B.RegimenJuridico.Nombre = Convert.ToString(dr["NombreRegimenJuridico"] != null && dr["NombreRegimenJuridico"] != DBNull.Value ? dr["NombreRegimenJuridico"] : "");
                    }
                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return B;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                //if (tran != null)
                //{
                //    tran.Dispose();
                //    tran = null;
                //}
                if (spBu != null)
                {
                    spBu.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spBu.Dispose();
                }

            }


        }

        public Buzon GetEntityByToken(string Token)
        {

            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            CCL.ResourceAccess.Procedures.uspBuzon spBu = new ResourceAccess.Procedures.uspBuzon();
            try
            {
                #region Consultar el usuario buscado por token

                
                spBu.UseTransaction = false;

                spBu.Prepare(tipo, null, null, Token, null);  // listar usuarios

                System.Data.DataSet ds = spBu.ToDataSet();

                Buzon B = null;

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    B = new Buzon();
                    System.Data.DataRow dr;

                    dr = ds.Tables[0].Rows[0];

                    B.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.PropietarioID = Guid.Parse(dr["PropietarioID"] != null && dr["PropietarioID"] != DBNull.Value ? dr["PropietarioID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.TipoPersonaID = Convert.ToInt64(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"] : 0);
                    B.Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"] : "");
                    B.Contrasena = Convert.ToString(dr["Contrasena"] != null && dr["Contrasena"] != DBNull.Value ? dr["Contrasena"] : "");
                    B.UsuarioID = Convert.ToInt64(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"] : 0);
                    B.Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : "");
                    B.FechaCreacion = Convert.ToDateTime(dr["FechaCreacion"] != null && dr["FechaCreacion"] != DBNull.Value ? dr["FechaCreacion"] : DateTime.MinValue);
                    B.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0);
                    B.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    B.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue);
                    B.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    B.FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue);
                    B.Token = Convert.ToString(dr["Token"] != null && dr["Token"] != DBNull.Value ? dr["Token"] : "");
                    B.FechaVigencia = Convert.ToDateTime(dr["FechaVigencia"] != null && dr["FechaVigencia"] != DBNull.Value ? dr["FechaVigencia"] : DateTime.MinValue);
                    if (B.TipoPersonaID == 1)
                    {
                        B.Persona = new Persona();
                        B.Persona.Nombre = Convert.ToString(dr["NombrePersona"] != null && dr["NombrePersona"] != DBNull.Value ? dr["NombrePersona"] : "");
                        B.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        B.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        B.Persona.Correo = Convert.ToString(dr["CorreoPersona"] != null && dr["CorreoPersona"] != DBNull.Value ? dr["CorreoPersona"] : "");
                    }
                    else
                    {
                        B.Empresa = new Empresa();
                        B.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");
                        B.Empresa.RegimenJuridico = new RegimenJuridico();
                        B.Empresa.RegimenJuridico.RegimenJuridicoID = Convert.ToInt16(dr["RegimenJuridicoID"] != null && dr["RegimenJuridicoID"] != DBNull.Value ? dr["RegimenJuridicoID"] : 0);
                        B.Empresa.Correo = Convert.ToString(dr["CorreoEmpresa"] != null && dr["CorreoEmpresa"] != DBNull.Value ? dr["CorreoEmpresa"] : "");
                        B.RegimenJuridico = new RegimenJuridico();
                        B.RegimenJuridico.Nombre = Convert.ToString(dr["NombreRegimenJuridico"] != null && dr["NombreRegimenJuridico"] != DBNull.Value ? dr["NombreRegimenJuridico"] : "");
                    }
                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return B;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                //if (tran != null)
                //{
                //    tran.Dispose();
                //    tran = null;
                //}
                if (spBu != null)
                {
                    spBu.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spBu.Dispose();
                }

            }


        }
        public bool UpdateToken(Buzon buzon)
        {
            bool result = false;
            ResourceAccess.Procedures.uspBuzon spBuz = new ResourceAccess.Procedures.uspBuzon();
            System.Data.SqlClient.SqlTransaction tran = null;

            if (buzon != null)
            {
                
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spBuz.UseTransaction = true;
                    spBuz.ActiveTransaction = tran;

                    spBuz.Prepare(action, buzon.BuzonID, buzon.Token, buzon.FechaVigencia, buzon.UsuarioModifico.Replace('_','&'), DateTime.Now);


                    spBuz.Execute();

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
                    if (spBuz != null)
                    {
                        spBuz.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spBuz.Dispose();
                    }
                }
            }

            return result;
        }
        public bool UpdateContrasena(Buzon buzon)
        {
            bool result = false;
            ResourceAccess.Procedures.uspBuzon spBuz = new ResourceAccess.Procedures.uspBuzon();
            System.Data.SqlClient.SqlTransaction tran = null;

            if (buzon != null)
            {
                
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spBuz.UseTransaction = true;
                    spBuz.ActiveTransaction = tran;

                    spBuz.Prepare(action, buzon.BuzonID, buzon.Usuario.Replace('_','&'), buzon.Contrasena, buzon.UsuarioModifico, DateTime.Now, buzon.Token, buzon.FechaVigencia, buzon.CambioContrasena);


                    spBuz.Execute();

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
                    if (spBuz != null)
                    {
                        spBuz.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spBuz.Dispose();
                    }
                }
            }

            return result;
        }

        public string GenerarContrasena(string Clave, string Nombre, string PrimerApellido,
            string SegundoApellido, Int16 TipoPersona, out string psw)
        {
            string contrasena = "";
            string Mes, Dia;
            string Anio;

            psw = "";

            // Reemplazo de caracteres en la clave
            Clave = Clave.Replace('_', '&');

            if (TipoPersona == 1)
            {
                // clave es CURP
                if (Clave.Length >= 10)  // Verificamos que la longitud de la clave sea suficiente
                {
                    Anio = Clave.Substring(4, 2);
                    Mes = Clave.Substring(6, 2);
                    Dia = Clave.Substring(8, 2);

                    // Asegurarse de que los valores de Mes y Dia sean válidos
                    string mm = Mes.Length == 1 ? "0" + Mes.ToString() : Mes.Length == 0 ? "00" : Mes.ToString();
                    string dd = Dia.Length == 1 ? "0" + Dia.ToString() : Dia.Length == 0 ? "00" : Dia.ToString();

                    contrasena = mm + dd;

                    // Verificamos si los valores de Nombre y PrimerApellido tienen al menos 1 carácter
                    if (Nombre.Length > 0)
                    {
                        contrasena += Nombre.Substring(0, 1).ToUpper();
                    }
                    if (PrimerApellido.Length > 0)
                    {
                        contrasena += PrimerApellido.Substring(0, 1).ToLower();
                    }

                    // Verificamos si SegundoApellido es válido
                    if (!string.IsNullOrEmpty(SegundoApellido) && SegundoApellido.Trim().Length > 0)
                    {
                        contrasena += SegundoApellido.Substring(0, 1).ToLower();
                    }
                    else
                    {
                        contrasena += "X"; // Si SegundoApellido es nulo o vacío, agregamos una "X"
                    }

                    contrasena = contrasena + GeneraCaracter(true) + GeneraCaracter(true) + GeneraCaracter(false) + GeneraCaracter(false);
                }
                else
                {
                    // Si la clave no tiene la longitud esperada, se lanza una excepción o se maneja de otra manera
                    throw new ArgumentException("La clave proporcionada no tiene la longitud suficiente para ser un CURP válido.");
                }
            }
            else if (TipoPersona == 2)
            {
                // clave es RFC
                if (Clave.Length >= 10)  // Verificamos que la longitud de la clave sea suficiente
                {
                    Anio = Clave.Substring(3, 2);
                    Mes = Clave.Substring(5, 2);
                    Dia = Clave.Substring(7, 2);

                    string mm = Mes.Length == 1 ? "0" + Mes.ToString() : Mes.Length == 0 ? "00" : Mes.ToString();
                    string dd = Dia.Length == 1 ? "0" + Dia.ToString() : Dia.Length == 0 ? "00" : Dia.ToString();

                    contrasena = mm + dd;

                    // Verificamos si el nombre tiene suficientes caracteres
                    if (Nombre.Length >= 3)
                    {
                        contrasena += Nombre.Substring(0, 1).ToUpper();
                        contrasena += Nombre.Substring(1, 1).ToLower();
                        contrasena += Nombre.Substring(2, 1).ToLower();
                    }

                    contrasena = contrasena + GeneraCaracter(true) + GeneraCaracter(true) + GeneraCaracter(false) + GeneraCaracter(false);
                }
                else
                {
                    // Si la clave no tiene la longitud esperada, se lanza una excepción o se maneja de otra manera
                    throw new ArgumentException("La clave proporcionada no tiene la longitud suficiente para ser un RFC válido.");
                }
            }

            // Verificamos si la contraseña fue generada correctamente
            if (!string.IsNullOrEmpty(contrasena) && contrasena.Length > 1)
            {
                psw = contrasena;
                contrasena = CCL.BusinessLogic.Encrypt.GetSHA256(contrasena); // Encriptación de la contraseña
            }

            return contrasena;
            //old
            //string contrasena = "";
            //string Mes, Dia;
            //string Anio;

            //psw = "";

            //Clave = Clave.Replace('_', '&');

            //if (TipoPersona == 1)
            //{
            //    // clave es CURP
            //    if (Clave.Length >= 10)  // Verificamos que la longitud de la clave sea suficiente
            //    {
            //        //clave es CURP
            //        Anio = Clave.Substring(4, 2);
            //        Mes = Clave.Substring(6, 2);
            //        Dia = Clave.Substring(8, 2);

            //        string mm = Mes.Length == 1 ? "0" + Mes.ToString() :
            //                    Mes.Length == 0 ? "00" : Mes.ToString();

            //        string dd = Dia.Length == 1 ? "0" + Dia.ToString() :
            //                    Dia.Length == 0 ? "00" : Dia.ToString();

            //        contrasena = mm + dd + Nombre.Substring(0, 1).ToUpper() + PrimerApellido.Substring(0, 1).ToLower() +
            //            (SegundoApellido != null && SegundoApellido.Trim() != string.Empty ? SegundoApellido.Substring(0, 1).ToLower() : "X");


            //        contrasena = contrasena + GeneraCaracter(true) + GeneraCaracter(true) + GeneraCaracter(false) + GeneraCaracter(false);
            //    }
            //}
            //if (TipoPersona == 2)
            //{
            //    //clave es RFC
            //    Anio = Clave.Substring(3, 2);
            //    Mes = Clave.Substring(5, 2);
            //    Dia = Clave.Substring(7, 2);

            //    string mm = Mes.ToString().Length == 1 ? "0" + Mes.ToString() :
            //                Mes.ToString().Length == 0 ? "00" : Mes.ToString();
            //    string dd = Dia.ToString().Length == 1 ? "0" + Dia.ToString() :
            //                Dia.ToString().Length == 0 ? "00" : Dia.ToString();

            //    contrasena = mm + dd + Nombre.Substring(0, 1).ToUpper() + Nombre.Substring(1, 1).ToLower() +
            //        Nombre.Substring(2, 1).ToLower();

            //    contrasena = contrasena + GeneraCaracter(true) + GeneraCaracter(true) + GeneraCaracter(false) + GeneraCaracter(false);

            //}

            //if (contrasena != null && contrasena.Length > 1)
            //{
            //    psw = contrasena;
            //    contrasena = CCL.BusinessLogic.Encrypt.GetSHA256(contrasena);
            //}


            //return contrasena;
        }

        public Buzon GenerarBuzon(Int16 TipoPersonaID, Persona Per, Empresa Emp, string UsuModifico)
        {
            BuzonBL B = new BuzonBL();
            string Psw = "";
            string NombreUsuario = TipoPersonaID.ToString() != string.Empty && TipoPersonaID == 1 ? Per.CURP : Emp.RFC;

            string Clave = TipoPersonaID.ToString() != string.Empty && TipoPersonaID == 1 ? Per.CURP : Emp.RFC;
            string Nombre = NombreUsuario;
            string PApellido = TipoPersonaID.ToString() != string.Empty && TipoPersonaID == 1 ? Per.PrimerApellido : "";
            string SApellido = TipoPersonaID.ToString() != string.Empty && TipoPersonaID == 1 ? Per.SegundoApellido : "";

            B.Contrasena = B.GenerarContrasena(Clave, Nombre, PApellido, SApellido, TipoPersonaID, out Psw);
            B.Psw = Psw;
            B.Usuario = TipoPersonaID.ToString() != string.Empty && TipoPersonaID == 1 ? Per.CURP : Emp.RFC;
            B.FechaCaptura = DateTime.Now;
            B.FechaModifico = DateTime.Now;
            B.UsuarioCaptura = UsuModifico;
            B.UsuarioModifico = UsuModifico;
            B.Activo = 1;
            B.TipoPersonaID = TipoPersonaID.ToString() != string.Empty ? TipoPersonaID : 0;
            B.PropietarioID = B.TipoPersonaID == 1 ? Per.PersonaID : Emp.EmpresaID;

            return B;
        }

        private string GeneraCaracter(bool GeneraLetra)
        {

            Random rand = new Random();
            string caracter = "";



            if (GeneraLetra)
            {
                int numero = rand.Next(26);

                char letra = (char)(((int)'A') + numero);
                caracter = letra.ToString();
            }
            else
            {
                int numero = rand.Next(10);
                caracter = numero.ToString();
            }

            return caracter;

        }
    }
}