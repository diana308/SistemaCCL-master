using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.ResourceAccess;

namespace CCL.BusinessLogic
{
    public class UsuarioBL : Usuario
    {

        public List<Usuario> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspUsuario spUsu = new ResourceAccess.Procedures.uspUsuario();
            try
            {
                #region Consultar el listado de usuarios


                
                spUsu.UseTransaction = false;

                spUsu.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spUsu.ToDataSet();

                List<Usuario> ListUsuarios = new List<Usuario>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Usuario U =
                        new Usuario()
                        {
                            UsuarioID = Convert.ToInt64(dr["UsuarioID"]),
                            Correo = Convert.ToString(dr["Correo"]),
                            Usr = Convert.ToString(dr["Usr"]),
                            Nombre = Convert.ToString(dr["Nombre"]),
                            PrimerApellido = Convert.ToString(dr["PrimerApellido"]),
                            SegundoApellido = Convert.ToString(dr["SegundoApellido"]),
                            Psw = Convert.ToString(dr["Psw"]),
                            SedeID = Convert.ToInt32(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                        };

                    U.Rol = new Rol();
                    U.Rol.RolID = Convert.ToInt32(dr["RolID"] != null && dr["RolID"] != DBNull.Value ? dr["RolID"] : 0);
                    U.Rol.Nombre = Convert.ToString(dr["NombreRol"] != null && dr["NombreRol"] != DBNull.Value ? dr["NombreRol"] : "");
                    U.Sede = new Sede();
                    U.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    U.Sede.Nombre = Convert.ToString(dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"] : "");

                    ListUsuarios.Add(U);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListUsuarios;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spUsu != null)
                {
                    spUsu.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spUsu.Dispose();
                }

            }




        }


        public Usuario[] GetCatValue()
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspUsuario spUsu = new ResourceAccess.Procedures.uspUsuario();
            try
            {
                #region Consultar el listado de usuarios


                
                spUsu.UseTransaction = false;

                spUsu.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spUsu.ToDataSet();


                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {

                    Usuario[] ListUsuarios = new Usuario[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Usuario U =
                        new Usuario()
                        {
                            UsuarioID = Convert.ToInt64(dr["UsuarioID"]),
                            Correo = Convert.ToString(dr["Correo"]),
                            Usr = Convert.ToString(dr["Usr"]),
                            Nombre = Convert.ToString(dr["Nombre"]),
                            PrimerApellido = Convert.ToString(dr["PrimerApellido"]),
                            SegundoApellido = Convert.ToString(dr["SegundoApellido"]),
                            Psw = Convert.ToString(dr["Psw"]),
                            SedeID = Convert.ToInt32(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0),                            
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                        };

                        U.Rol = new Rol();
                        U.Rol.RolID = Convert.ToInt32(dr["RolID"] != null && dr["RolID"] != DBNull.Value ? dr["RolID"] : 0);
                        U.Rol.Nombre = Convert.ToString(dr["NombreRol"] != null && dr["NombreRol"] != DBNull.Value ? dr["NombreRol"] : "");
                        U.Sede = new Sede();
                        U.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                        U.Sede.Nombre = Convert.ToString(dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"] : "");

                        ListUsuarios[i] = U;
                        i += 1;
                    }

                    return ListUsuarios;
                }

                else
                {
                    return null;
                }

                #endregion

            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spUsu != null)
                {
                    spUsu.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spUsu.Dispose();
                }

            }




        }


        public bool AddEntity(Usuario user)
        {
            bool result = false;

            ResourceAccess.Procedures.uspUsuario spUsu = new ResourceAccess.Procedures.uspUsuario();

            if (user != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spUsu.UseTransaction = true;
                    spUsu.ActiveTransaction = tran;
                    spUsu.Prepare(action, null, user.Correo, user.Usr, user.Nombre, user.PrimerApellido, user.SegundoApellido, user.Psw, 
                        user.Rol != null ? user.Rol.RolID : 0 , 
                        user.SedeID, user.UsuarioCaptura, DateTime.Now, user.UsuarioModifico, DateTime.Now, user.Activo);


                    spUsu.Execute();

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
                    if (spUsu != null)
                    {
                        spUsu.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spUsu.Dispose();
                    }
                }
            }

            return result;
        }

        /*
        public Usuario GetEntityByID(Int64 EntityID)
        {
            throw new NotImplementedException();
        }

        */

        public bool UpdateEntity(Usuario user)
        {
            bool result = false;

            if (user != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;

                ResourceAccess.Procedures.uspUsuario spUsu = new ResourceAccess.Procedures.uspUsuario();

                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spUsu.UseTransaction = true;
                    spUsu.ActiveTransaction = tran;

                    if (user.Psw != string.Empty)
                    {
                        spUsu.Prepare(action, user.UsuarioID, user.Correo, user.Usr, user.Nombre, user.PrimerApellido, user.SegundoApellido, user.Psw,
                            user.Rol != null ? user.Rol.RolID : 0,
                            user.SedeID, user.Token, user.UsuarioCaptura, DateTime.Now, user.UsuarioModifico, DateTime.Now, user.Activo);
                    }
                    else
                    {
                        spUsu.Prepare(action, user.UsuarioID, user.Correo, user.Usr, user.Nombre, user.PrimerApellido, user.SegundoApellido, null,
                            user.Rol != null ? user.Rol.RolID : 0,
                            user.SedeID, user.UsuarioCaptura, DateTime.Now, user.UsuarioModifico, DateTime.Now, user.Activo);
                    }


                    spUsu.Execute();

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
                    if (spUsu != null)
                    {
                        spUsu.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spUsu.Dispose();
                    }
                }
            }

            return result;
        }

        public bool UpdateToken(Usuario user)
        {
            bool result = false;
            ResourceAccess.Procedures.uspUsuario spUsu = new ResourceAccess.Procedures.uspUsuario();
            if (user != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spUsu.UseTransaction = true;
                    spUsu.ActiveTransaction = tran;

                    spUsu.Prepare(action, user.UsuarioID, user.Correo, user.Token, user.FechaVigencia);


                    spUsu.Execute();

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
                    if (spUsu != null)
                    {
                        spUsu.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spUsu.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(Usuario user)
        {
            bool result = false;
            ResourceAccess.Procedures.uspUsuario spUsu = new ResourceAccess.Procedures.uspUsuario();

            if (user != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spUsu.UseTransaction = true;
                    spUsu.ActiveTransaction = tran;
                    spUsu.Prepare(action, user.UsuarioID);

                    spUsu.Execute();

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
                    if (spUsu != null)
                    {
                        spUsu.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spUsu.Dispose();
                    }
                }
            }

            return result;
        }

        public Usuario GetEntityByNamePsw(string Usr, string Psw)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspUsuario spUsu = new ResourceAccess.Procedures.uspUsuario();

            try
            {
                #region Consultar el usuario buscado

                
                spUsu.UseTransaction = false;

                spUsu.Prepare(tipo, null, null, Usr, Psw, null, 1);  // listar usuarios

                System.Data.DataSet ds = spUsu.ToDataSet();

                Usuario U = null;

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {

                    System.Data.DataRow dr;

                    dr = ds.Tables[0].Rows[0];

                    //System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    U = new Usuario();
                    {
                        U.UsuarioID = Convert.ToInt64(dr["UsuarioID"]);
                        U.Nombre = Convert.ToString(dr["Nombre"]);
                        U.PrimerApellido = Convert.ToString(dr["PrimerApellido"]);
                        U.SegundoApellido = Convert.ToString(dr["SegundoApellido"]);
                        U.Correo = Convert.ToString(dr["Correo"]);
                        U.Usr = Convert.ToString(dr["Usr"]);
                        U.Psw = Convert.ToString(dr["Psw"]);
                        U.SedeID = Convert.ToInt32(dr["SedeID"]);  
                        U.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"]);
                        U.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"]);
                        U.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"]);
                        U.FechaModifico = Convert.ToDateTime(dr["FechaModifico"]);
                        U.Activo = Convert.ToInt16(dr["Activo"]);
                    };

                    U.Rol = new Rol();
                    U.Rol.RolID = Convert.ToInt32(dr["RolID"]);
                    U.Rol.Nombre = Convert.ToString(dr["NombreRol"]);
                    U.Sede = new Sede();
                    U.Sede.Abreviatura = Convert.ToString(dr["Abreviatura"] != null && dr["Abreviatura"] != DBNull.Value ? dr["Abreviatura"] : "");
                    U.Sede.Nombre = Convert.ToString(dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"] : "");
                    U.Sede.SedeID = Int16.Parse (dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");
                    //ds.Tables[0].Rows[0].ItemArray
                    #endregion
                }
                return U;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spUsu != null)
                {
                    spUsu.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spUsu.Dispose();
                }
            }


        }


        public Usuario GetEntityByMail(string Mail)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            try
            {
                #region Consultar el usuario buscado

                CCL.ResourceAccess.Procedures.uspUsuario spUsu = new ResourceAccess.Procedures.uspUsuario();
                spUsu.UseTransaction = false;
                Mail = Mail.Replace(";", ".");
                spUsu.Prepare(tipo, null, Mail);  // listar usuarios

                System.Data.DataSet ds = spUsu.ToDataSet();

                Usuario U = null;

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    U = new Usuario();
                    System.Data.DataRow dr;

                    dr = ds.Tables[0].Rows[0];

                    U.UsuarioID = Convert.ToInt64(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"].ToString() : "0");
                    U.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                    U.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                    U.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                    U.Correo = Convert.ToString(dr["Correo"] != null && dr["Correo"] != DBNull.Value ? dr["Correo"] : "");
                    U.Usr = Convert.ToString(dr["Usr"] != null && dr["Usr"] != DBNull.Value ? dr["Usr"] : "");
                    U.Psw = Convert.ToString( dr["Psw"] != null && dr["Psw"] != DBNull.Value ? dr["Psw"] : "");
                    U.SedeID = Convert.ToInt32(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : "");

                    UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue);
                    UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue);
                    Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0);

                    U.Rol = new Rol();
                    U.Rol.RolID = Convert.ToInt32(dr["RolID"]);
                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return U;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {

            }


        }


        public Usuario GetEntityByToken(string Token)
        {

            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;

            try
            {
                #region Consultar el usuario buscado por token

                CCL.ResourceAccess.Procedures.uspUsuario spUsu = new ResourceAccess.Procedures.uspUsuario();
                spUsu.UseTransaction = false;

                spUsu.Prepare(tipo, null, null, Token, null);  // listar usuarios

                System.Data.DataSet ds = spUsu.ToDataSet();

                Usuario U = null;

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    U = new Usuario();
                    System.Data.DataRow dr;

                    dr = ds.Tables[0].Rows[0];

                    U.UsuarioID = Convert.ToInt64(dr["UsuarioID"]);
                    U.Correo = Convert.ToString(dr["Correo"]);
                    U.Usr = Convert.ToString(dr["Usr"]);
                    U.Psw = Convert.ToString(dr["Psw"]);
                    U.SedeID = Convert.ToInt32(dr["SedeID"]);                    
                    U.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"]);
                    U.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"]);
                    U.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"]);
                    U.FechaModifico = Convert.ToDateTime(dr["FechaModifico"]);
                    U.Activo = Convert.ToInt16(dr["Activo"]);

                    U.Rol = new Rol();
                    U.Rol.RolID = Convert.ToInt32(dr["RolID"]);
                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return U;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {

            }


        }


        public List<Usuario> GetEntityByRolID(string SedeID, string RolID, string Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            try
            {
                #region Consultar el usuario buscado por rol

                CCL.ResourceAccess.Procedures.uspUsuario spUsu = new ResourceAccess.Procedures.uspUsuario();
                spUsu.UseTransaction = false;

                spUsu.Prepare(tipo, Int16.Parse(SedeID), Int16.Parse(RolID), Int16.Parse(Activo));  // listar 

                System.Data.DataSet ds = spUsu.ToDataSet();

                
                List<Usuario> ListUsuarios = new List<Usuario>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Usuario U = new Usuario();
                    
                    U.UsuarioID = Convert.ToInt64(dr["UsuarioID"]);
                    U.Correo = Convert.ToString(dr["Correo"]);
                    U.Usr = Convert.ToString(dr["Usr"]);
                    U.Psw = Convert.ToString(dr["Psw"]);
                    U.ConfirmPsw = Convert.ToString(dr["Psw"]);
                    U.SedeID = Convert.ToInt32(dr["SedeID"]);                    
                    U.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"]);
                    U.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"]);
                    U.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"]);
                    U.FechaModifico = Convert.ToDateTime(dr["FechaModifico"]);
                    U.Activo = Convert.ToInt16(dr["Activo"]);

                    U.Rol = new Rol();
                    U.Rol.RolID = Convert.ToInt32(dr["RolID"]);

                    ListUsuarios.Add(U);
                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListUsuarios;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {

            }


        }

        
          public Usuario[] GetUsuarioArrayBySede(string SedeID,  string Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            try
            {
                #region Consultar el usuario buscado por rol

                CCL.ResourceAccess.Procedures.uspUsuario spUsu = new ResourceAccess.Procedures.uspUsuario();
                spUsu.UseTransaction = false;

                spUsu.Prepare(tipo, Int16.Parse(SedeID), null, Int16.Parse(Activo));  // listar 

                System.Data.DataSet ds = spUsu.ToDataSet();

                Usuario[] ListUsuarios = null;

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    ListUsuarios = new Usuario[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Usuario U = new Usuario();

                        U.UsuarioID = Convert.ToInt64(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"] : "0");
                        U.Correo = Convert.ToString(dr["Correo"] != null && dr["Correo"] != DBNull.Value ? dr["Correo"] : string.Empty);
                        U.Usr = Convert.ToString(dr["Usr"] != null && dr["Usr"] != DBNull.Value ? dr["Usr"] : string.Empty);
                        U.Psw = Convert.ToString(dr["Psw"] != null && dr["Psw"] != DBNull.Value ? dr["Psw"] : string.Empty);
                        U.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ?  dr["Nombre"] : string.Empty);
                        U.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : string.Empty);
                        U.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : string.Empty);
                        U.NombreCompleto = U.Nombre + " " + U.PrimerApellido + " " + U.SegundoApellido;
                        U.ConfirmPsw = Convert.ToString(dr["Psw"] != null && dr["Psw"] != DBNull.Value ? dr["Psw"] : string.Empty);
                        U.SedeID = Convert.ToInt32(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : "0");
                        U.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : string.Empty);
                        U.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue);
                        U.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : string.Empty);
                        U.FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue);
                        U.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");

                        U.Rol = new Rol();
                        U.Rol.RolID = Convert.ToInt32(dr["RolID"] != null && dr["RolID"] != DBNull.Value ? dr["RolID"] : 0);
                        U.Rol.Nombre = Convert.ToString(dr["NombreRol"] != null && dr["NombreRol"] != DBNull.Value ? dr["NombreRol"] : "");
                        U.Sede = new Sede();
                        U.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                        U.Sede.Nombre = Convert.ToString(dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"] : "");

                        ListUsuarios[i] = U;
                        i += 1;
                    }

                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListUsuarios;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {

            }


        }


        public Usuario[] GetUsuarioArrayByRol(string SedeID, string RolID, string Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            try
            {
                #region Consultar el usuario buscado por rol

                CCL.ResourceAccess.Procedures.uspUsuario spUsu = new ResourceAccess.Procedures.uspUsuario();
                spUsu.UseTransaction = false;

                spUsu.Prepare(tipo, Int16.Parse(SedeID), Int16.Parse(RolID), Int16.Parse(Activo));  // listar 

                System.Data.DataSet ds = spUsu.ToDataSet();

                Usuario[] ListUsuarios = null;

                if (ds != null && ds.Tables != null && ds.Tables.Count >0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count >0)
                {
                    ListUsuarios = new Usuario[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Usuario U = new Usuario();

                        U.UsuarioID = Convert.ToInt64(dr["UsuarioID"]);
                        U.Correo = Convert.ToString(dr["Correo"]);
                        U.Usr = Convert.ToString(dr["Usr"]);
                        U.Psw = Convert.ToString(dr["Psw"]);
                        U.ConfirmPsw = Convert.ToString(dr["Psw"]);
                        U.SedeID = Convert.ToInt32(dr["SedeID"]);                        
                        U.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"]);
                        U.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"]);
                        U.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"]);
                        U.FechaModifico = Convert.ToDateTime(dr["FechaModifico"]);
                        U.Activo = Convert.ToInt16(dr["Activo"]);

                        U.Rol = new Rol();
                        U.Rol.RolID = Convert.ToInt32(dr["RolID"]);

                        ListUsuarios[i] = U;
                        i += 1;
                    }

                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListUsuarios;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {

            }


        }


        /// <summary>
        /// OBTENER el nombre de usuario por ID para notificacion
        /// </summary>
        /// <param name="UsuarioID"></param>
        /// <returns></returns>
        public Usuario GetEntityByID(string UsuarioID)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            try
            {
                #region Consultar el usuario buscado por id

                CCL.ResourceAccess.Procedures.uspUsuario spUsu = new ResourceAccess.Procedures.uspUsuario();
                spUsu.UseTransaction = false;

                spUsu.Prepare(tipo, Int16.Parse(UsuarioID), null);  // listar 

                System.Data.DataSet ds = spUsu.ToDataSet();

                Usuario U = new Usuario();

                if (ds != null && ds.Tables != null && ds.Tables.Count >0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count >0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];                             

                    U.UsuarioID = Convert.ToInt64(dr["UsuarioID"]);
                    U.Correo = Convert.ToString(dr["Correo"]);
                    U.Usr = Convert.ToString(dr["Usr"]);
                    U.Psw = Convert.ToString(dr["Psw"]);
                    U.ConfirmPsw = Convert.ToString(dr["Psw"]);
                    U.SedeID = Convert.ToInt32(dr["SedeID"]);
                    
                    U.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"]);
                    U.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"]);
                    U.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"]);
                    U.FechaModifico = Convert.ToDateTime(dr["FechaModifico"]);
                    U.Activo = Convert.ToInt16(dr["Activo"]);

                    U.Rol = new Rol();
                    U.Rol.RolID = Convert.ToInt32(dr["RolID"]);
                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return U;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {

            }


        }

    }
}
