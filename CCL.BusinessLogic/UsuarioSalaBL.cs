using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class UsuarioSalaBL : UsuarioSala
    {
        public List<UsuarioSala> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspUsuarioSala spSa = new ResourceAccess.Procedures.uspUsuarioSala();
            try
            {
                #region Consultar el listado de usuario sala


                
                spSa.UseTransaction = false;

                spSa.Prepare(tipo, null);  // listar usuario sala

                System.Data.DataSet ds = spSa.ToDataSet();

                List<UsuarioSala> LstSala = new List<UsuarioSala>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    UsuarioSala S = new UsuarioSala()
                    {
                        UsuarioSalaID = Int16.Parse(dr["UsuarioSalaID"] != null && dr["UsuarioSalaID"] != DBNull.Value ? dr["UsuarioSalaID"].ToString() : "0"),

                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        Activo = Int16.Parse(dr["Activo"] != null && dr["Activo"] != DBNull.Value && dr["Activo"].ToString() != null ? dr["Activo"].ToString() : "0"),  // == "1" ? true : false

                    };

                    S.Usuario = new Usuario();
                    S.Usuario.UsuarioID = Int16.Parse(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"].ToString() : "0");
                    S.Usuario.Nombre = Convert.ToString(dr["Nombre"]);
                    S.Usuario.PrimerApellido = Convert.ToString(dr["PrimerApellido"]);
                    S.Usuario.SegundoApellido = Convert.ToString(dr["SegundoApellido"]);
                    S.Usuario.NombreCompleto = S.Usuario.Nombre + " " + S.Usuario.PrimerApellido + " " + S.Usuario.SegundoApellido;
                    S.Usuario.Usr = dr["Usr"] != null && dr["Usr"] != DBNull.Value ? dr["Usr"].ToString() : "";
                    S.Usuario.Rol = new Rol();
                    S.Usuario.Rol.RolID = Int32.Parse(dr["RolID"] != null && dr["RolID"] != DBNull.Value ? dr["RolID"].ToString() : "0");
                    S.Usuario.Rol.Nombre = Convert.ToString(dr["Rol"] != null && dr["Rol"] != DBNull.Value ? dr["Rol"].ToString() : "");

                    S.Usuario.Sede = new Sede();
                    S.Usuario.Sede.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");
                    S.Usuario.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");
                    
                    S.Sala = new Sala();
                    S.Sala.SalaID = Int16.Parse(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"].ToString() : "0");
                    S.Sala.Nombre = dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"].ToString() : "";
                    S.Sala.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");
                    
                    
                    LstSala.Add(S);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return LstSala;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spSa != null)
                {
                    spSa.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spSa.Dispose();
                }

            }




        }

        public UsuarioSala[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspUsuarioSala spSa = new ResourceAccess.Procedures.uspUsuarioSala();
            try
            {
                #region Consultar el listado de salas


                
                spSa.UseTransaction = false;

                spSa.Prepare(tipo, null);  // listar usuario salas

                System.Data.DataSet ds = spSa.ToDataSet();


                UsuarioSala[] LstS = new UsuarioSala[ds.Tables[0].Rows.Count];
                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    UsuarioSala S = new UsuarioSala()
                    {
                        UsuarioSalaID = Int16.Parse(dr["UsuarioSalaID"] != null && dr["UsuarioSalaID"] != DBNull.Value ? dr["UsuarioSalaID"].ToString() : "0"),

                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        Activo = Int16.Parse(dr["Activo"] != null && dr["Activo"] != DBNull.Value && dr["Activo"].ToString() != null ? dr["Activo"].ToString() : "0"),  // == "1" ? true : false

                    };

                    S.Usuario = new Usuario();
                    S.Usuario.UsuarioID = Int16.Parse(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"].ToString() : "0");
                    S.Usuario.Nombre = Convert.ToString(dr["Nombre"]);
                    S.Usuario.PrimerApellido = Convert.ToString(dr["PrimerApellido"]);
                    S.Usuario.SegundoApellido = Convert.ToString(dr["SegundoApellido"]);
                    S.Usuario.NombreCompleto = S.Usuario.Nombre + " " + S.Usuario.PrimerApellido + " " + S.Usuario.SegundoApellido;
                    S.Usuario.Usr = dr["Usr"] != null && dr["Usr"] != DBNull.Value ? dr["Usr"].ToString() : "";
                    S.Usuario.Rol = new Rol();
                    S.Usuario.Rol.RolID = Int32.Parse(dr["RolID"] != null && dr["RolID"] != DBNull.Value ? dr["RolID"].ToString() : "0");
                    S.Usuario.Rol.Nombre = Convert.ToString(dr["Rol"] != null && dr["Rol"] != DBNull.Value ? dr["Rol"].ToString() : "");

                    S.Sala = new Sala();
                    S.Sala.SalaID = Int16.Parse(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"].ToString() : "0");
                    S.Sala.Nombre = dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"].ToString() : "";


                    LstS[i] = S;

                    i += 1;
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return LstS;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spSa != null)
                {
                    spSa.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spSa.Dispose();
                }

            }


        }

        public UsuarioSala[] GetCatalogByUsr(string Usr)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            CCL.ResourceAccess.Procedures.uspUsuarioSala spSa = new ResourceAccess.Procedures.uspUsuarioSala();

            try
            {
                #region Consultar el listado de salas por usuario

                spSa.UseTransaction = false;

                spSa.Prepare(tipo, 1, Usr.Replace("-","."));  // listar usuario salas

                System.Data.DataSet ds = spSa.ToDataSet();


                UsuarioSala[] LstS = new UsuarioSala[ds.Tables[0].Rows.Count];
                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    UsuarioSala S = new UsuarioSala()
                    {
                        UsuarioSalaID = Int16.Parse(dr["UsuarioSalaID"] != null && dr["UsuarioSalaID"] != DBNull.Value ? dr["UsuarioSalaID"].ToString() : "0"),

                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        Activo = Int16.Parse(dr["Activo"] != null && dr["Activo"] != DBNull.Value && dr["Activo"].ToString() != null ? dr["Activo"].ToString() : "0"),  // == "1" ? true : false

                    };

                    S.Usuario = new Usuario();
                    S.Usuario.UsuarioID = Int16.Parse(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"].ToString() : "0");
                    S.Usuario.Usr = dr["Usr"] != null && dr["Usr"] != DBNull.Value ? dr["Usr"].ToString() : "";
                    S.Usuario.Rol = new Rol();
                    S.Usuario.Rol.RolID = Int32.Parse(dr["RolID"] != null && dr["RolID"] != DBNull.Value ? dr["RolID"].ToString() : "0");
                    S.Usuario.Rol.Nombre = Convert.ToString(dr["Rol"] != null && dr["Rol"] != DBNull.Value ? dr["Rol"].ToString() : "");

                    S.Sala = new Sala();
                    S.Sala.SalaID = Int16.Parse(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"].ToString() : "0");
                    S.Sala.Nombre = dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"].ToString() : "";


                    LstS[i] = S;

                    i += 1;
                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return LstS;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spSa != null)
                {
                    spSa.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spSa.Dispose();
                }
            }


        }

        public UsuarioSala[] GetCatalogBySede(string SedeID, Int16 Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspUsuarioSala spSa = new ResourceAccess.Procedures.uspUsuarioSala();

            try
            {
                #region Consultar el listado de usuario salas por sede

             
                spSa.UseTransaction = false;

                spSa.Prepare(tipo,null, Int16.Parse(SedeID), null, Activo);  // listar usuario salas

                System.Data.DataSet ds = spSa.ToDataSet();


                UsuarioSala[] LstS = new UsuarioSala[ds.Tables[0].Rows.Count];
                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    UsuarioSala S = new UsuarioSala()
                    {
                        UsuarioSalaID = Int16.Parse(dr["UsuarioSalaID"] != null && dr["UsuarioSalaID"] != DBNull.Value ? dr["UsuarioSalaID"].ToString() : "0"),

                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        Activo = Int16.Parse(dr["Activo"] != null && dr["Activo"] != DBNull.Value && dr["Activo"].ToString() != null ? dr["Activo"].ToString() : "0"),  // == "1" ? true : false

                    };

                    S.Usuario = new Usuario();
                    S.Usuario.UsuarioID = Int16.Parse(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"].ToString() : "0");
                    S.Usuario.Usr = dr["Usr"] != null && dr["Usr"] != DBNull.Value ? dr["Usr"].ToString() : "";
                    S.Usuario.Rol = new Rol();
                    S.Usuario.Rol.RolID = Int32.Parse(dr["RolID"] != null && dr["RolID"] != DBNull.Value ? dr["RolID"].ToString() : "0");
                    S.Usuario.Rol.Nombre = Convert.ToString(dr["Rol"] != null && dr["Rol"] != DBNull.Value ? dr["Rol"].ToString() : "");


                    S.Usuario.Sede = new Sede();
                    S.Usuario.Sede.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");
                    S.Usuario.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");

                    S.Sala = new Sala();
                    S.Sala.SalaID = Int16.Parse(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"].ToString() : "0");
                    S.Sala.Nombre = dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"].ToString() : "";
                    S.Sala.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");


                    LstS[i] = S;

                    i += 1;
                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return LstS;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spSa != null)
                {
                    spSa.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spSa.Dispose();
                }
            }


        }

        public UsuarioSala[] GetCatalogBySedeUsr(string Usr, string SedeID, Int16 Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            CCL.ResourceAccess.Procedures.uspUsuarioSala spSa = new ResourceAccess.Procedures.uspUsuarioSala();

            try
            {
                #region Consultar el listado de usuario salas por sede

                spSa.UseTransaction = false;
                
                Usr = Usr.Replace(";", ".");

                spSa.Prepare(tipo, null, Int16.Parse(SedeID), Usr, Activo);  // listar usuario salas

                System.Data.DataSet ds = spSa.ToDataSet();


                UsuarioSala[] LstS = new UsuarioSala[ds.Tables[0].Rows.Count];
                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    UsuarioSala S = new UsuarioSala()
                    {
                        UsuarioSalaID = Int16.Parse(dr["UsuarioSalaID"] != null && dr["UsuarioSalaID"] != DBNull.Value ? dr["UsuarioSalaID"].ToString() : "0"),

                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        Activo = Int16.Parse(dr["Activo"] != null && dr["Activo"] != DBNull.Value && dr["Activo"].ToString() != null ? dr["Activo"].ToString() : "0"),  // == "1" ? true : false

                    };

                    S.Usuario = new Usuario();
                    S.Usuario.UsuarioID = Int16.Parse(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"].ToString() : "0");
                    S.Usuario.Usr = dr["Usr"] != null && dr["Usr"] != DBNull.Value ? dr["Usr"].ToString() : "";
                    S.Usuario.Nombre = Convert.ToString(dr["Nombre"]);
                    S.Usuario.PrimerApellido = Convert.ToString(dr["PrimerApellido"]);
                    S.Usuario.SegundoApellido = Convert.ToString(dr["SegundoApellido"]);
                    S.Usuario.NombreCompleto = S.Usuario.Nombre + " " + S.Usuario.PrimerApellido + " " + S.Usuario.SegundoApellido;

                    S.Usuario.Rol = new Rol();
                    S.Usuario.Rol.RolID = Int32.Parse(dr["RolID"] != null && dr["RolID"] != DBNull.Value ? dr["RolID"].ToString() : "0");
                    S.Usuario.Rol.Nombre = Convert.ToString(dr["Rol"] != null && dr["Rol"] != DBNull.Value ? dr["Rol"].ToString() : "");


                    S.Usuario.Sede = new Sede();
                    S.Usuario.Sede.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");
                    S.Usuario.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");

                    S.Sala = new Sala();
                    S.Sala.SalaID = Int16.Parse(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"].ToString() : "0");
                    S.Sala.Nombre = dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"].ToString() : "";
                    S.Sala.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");


                    LstS[i] = S;

                    i += 1;
                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return LstS;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spSa != null)
                {
                    spSa.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spSa.Dispose();
                }
            }


        }

        public bool AddEntity(UsuarioSala usuariosala)
        {
            bool result = false;
            ResourceAccess.Procedures.uspUsuarioSala spUSala = new ResourceAccess.Procedures.uspUsuarioSala();

            if (usuariosala != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                   
                    spUSala.UseTransaction = false; //true;
                    //spSala.ActiveTransaction = tran;
                    spUSala.Prepare(action, null,
                        usuariosala.Usuario != null ? usuariosala.Usuario.UsuarioID : 0,
                        usuariosala.Sala != null ? usuariosala.Sala.SalaID : 0,
                        usuariosala.UsuarioCaptura, DateTime.Now, usuariosala.UsuarioModifico, DateTime.Now, usuariosala.Activo);

                    spUSala.Execute();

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
                    if (spUSala != null)
                    {
                        spUSala.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spUSala.Dispose();
                    }
                }
            }

            return result;
        }


        public bool UpdateEntity(UsuarioSala usuariosala)
        {
            bool result = false;
            ResourceAccess.Procedures.uspUsuarioSala spUSala = new ResourceAccess.Procedures.uspUsuarioSala();

            if (usuariosala != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

          
                    spUSala.UseTransaction = false; //true;
                    //spSala.ActiveTransaction = tran;
                    spUSala.Prepare(action, usuariosala.UsuarioSalaID,
                        usuariosala.Usuario != null ? usuariosala.Usuario.UsuarioID : 0,
                        usuariosala.Sala != null ? usuariosala.Sala.SalaID : 0,
                        usuariosala.UsuarioCaptura, DateTime.Now, usuariosala.UsuarioModifico, DateTime.Now, usuariosala.Activo);

                    spUSala.Execute();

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
                    if (spUSala != null)
                    {
                        spUSala.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spUSala.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(UsuarioSala usuariosala)
        {
            bool result = false;
            ResourceAccess.Procedures.uspUsuarioSala spUS = new ResourceAccess.Procedures.uspUsuarioSala();

            if (usuariosala != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spUS.UseTransaction = false; //true;
                    //spS.ActiveTransaction = tran;
                    spUS.Prepare(action, 0, usuariosala.UsuarioSalaID, usuariosala.UsuarioModifico );

                    spUS.Execute();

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
                    if (spUS != null)
                    {
                        spUS.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spUS.Dispose();
                    }
                }
            }

            return result;
        }

    }
}
