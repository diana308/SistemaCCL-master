using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.ResourceAccess;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class SalaBL : Sala
    {
        public List<Sala> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspSala spSa = new ResourceAccess.Procedures.uspSala();
            try
            {
                #region Consultar el listado de salas
                                
                spSa.UseTransaction = false;

                spSa.Prepare(tipo, null);  // listar salas

                System.Data.DataSet ds = spSa.ToDataSet();

                List<Sala> LstSala = new List<Sala>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Sala S = new Sala()
                    {
                        SalaID = Int16.Parse(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"].ToString() : "0"),
                        Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"].ToString() : "0"),
                        SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0"),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        Activo = dr["Activo"] != null && dr["Activo"] != DBNull.Value && dr["Activo"].ToString() != null ? dr["Activo"].ToString() == "1" ? true : false : false,

                    };

                    S.Conciliador = new Conciliador();
                    S.Conciliador.ConciliadorID = Int16.Parse(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"].ToString() : "0");
                    S.Conciliador.Nombre = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"].ToString() : "");
                    S.Conciliador.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    S.Conciliador.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");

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

        public Sala[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspSala spSa = new ResourceAccess.Procedures.uspSala();
            try
            {
                #region Consultar el listado de salas
                                
                spSa.UseTransaction = false;

                spSa.Prepare(tipo, null);  // listar salas

                System.Data.DataSet ds = spSa.ToDataSet();


                Sala[] LstS = new Sala[ds.Tables[0].Rows.Count];
                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Sala S =
                        new Sala()
                        {
                            SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : "0"),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : "0"),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = dr["Activo"] != null && dr["Activo"] != DBNull.Value && dr["Activo"].ToString() != "" ? dr["Activo"].ToString() == "1" ? true : false : false,

                        };

                    S.Conciliador = new Conciliador();
                    S.Conciliador.ConciliadorID = Int16.Parse(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"].ToString() : "0");
                    S.Conciliador.Nombre = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"].ToString() : "");
                    S.Conciliador.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    S.Conciliador.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");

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
        public List<Sala> GetCatalogBySedeTodo(string SedeID)
        {

            int tipo = (Int16)DBAction.BUSCAR_SEGUNDA;
            CCL.ResourceAccess.Procedures.uspSala spSa = new ResourceAccess.Procedures.uspSala();
            try
            {
                #region Consultar el listado de salas por sede


                spSa.UseTransaction = false;

                spSa.Prepare(tipo, Int16.Parse(SedeID), null);  // listar salas

                System.Data.DataSet ds = spSa.ToDataSet();


                List<Sala> LstS = new List<Sala>(); //new Sala[ds.Tables[0].Rows.Count];
                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Sala S =
                        new Sala()
                        {
                            SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : "0"),
                            Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : ""),
                            SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : "0"),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = dr["Activo"] != null && dr["Activo"] != DBNull.Value && dr["Activo"].ToString() != "" ? dr["Activo"].ToString() == "1" ? true : false : false,

                        };

                    S.Conciliador = new Conciliador();
                    S.Conciliador.ConciliadorID = Int16.Parse(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"].ToString() : "0");
                    S.Conciliador.Nombre = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"].ToString() : "");
                    S.Conciliador.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    S.Conciliador.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");

                    LstS.Add(S);
                    //i += 1;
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
        public List<Sala> GetCatalogBySede(string SedeID)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspSala spSa = new ResourceAccess.Procedures.uspSala();
            try
            {
                #region Consultar el listado de salas por sede

                
                spSa.UseTransaction = false;

                spSa.Prepare(tipo, Int16.Parse(SedeID), 1);  // listar salas

                System.Data.DataSet ds = spSa.ToDataSet();


                List<Sala> LstS = new List<Sala>(); //new Sala[ds.Tables[0].Rows.Count];
                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Sala S =
                        new Sala()
                        {
                            SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : "0"),
                            Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : ""),
                            SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : "0"),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = dr["Activo"] != null && dr["Activo"] != DBNull.Value && dr["Activo"].ToString() != "" ? dr["Activo"].ToString() == "1" ? true : false : false,

                        };

                    S.Conciliador = new Conciliador();
                    S.Conciliador.ConciliadorID = Int16.Parse(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"].ToString() : "0");
                    S.Conciliador.Nombre = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"].ToString() : "");
                    S.Conciliador.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    S.Conciliador.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");

                    LstS.Add(S);
                    //i += 1;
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

        //GetSalaBySalaID
        public Sala GetSalaBySalaID(string SalaID)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspSala spSa = new ResourceAccess.Procedures.uspSala();
            try
            {
                #region Consultar el listado de salas por sede


                spSa.UseTransaction = false;

                spSa.Prepare(tipo, Int16.Parse(SalaID),null, 1);  // listar salas

                System.Data.DataSet ds = spSa.ToDataSet();

                Sala S = new Sala();
                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    S =
                        new Sala()
                        {
                            SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : "0"),
                            Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : ""),
                            SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : "0"),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = dr["Activo"] != null && dr["Activo"] != DBNull.Value && dr["Activo"].ToString() != "" ? dr["Activo"].ToString() == "1" ? true : false : false,

                        };

                    S.Conciliador = new Conciliador();
                    S.Conciliador.ConciliadorID = Int16.Parse(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"].ToString() : "0");
                    S.Conciliador.Nombre = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"].ToString() : "");
                    S.Conciliador.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    S.Conciliador.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");

                    
                    //i += 1;
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return S;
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

        public Sala GetCatalogByConciliador(string UsuarioID)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspSala spSa = new ResourceAccess.Procedures.uspSala();
            try
            {
                #region Consultar el listado de salas por sede


                spSa.UseTransaction = false;

                spSa.Prepare(tipo, null, null, null, null, 1, Int64.Parse(UsuarioID));  // listar salas

                System.Data.DataSet ds = spSa.ToDataSet();

                Sala S = new Sala(); //new Sala[ds.Tables[0].Rows.Count];

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    S =
                        new Sala()
                        {
                            SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : "0"),
                            Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : ""),
                            SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : "0"),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = dr["Activo"] != null && dr["Activo"] != DBNull.Value && dr["Activo"].ToString() != "" ? dr["Activo"].ToString() == "1" ? true : false : false,

                        };

                    S.Conciliador = new Conciliador();
                    S.Conciliador.ConciliadorID = Int16.Parse(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"].ToString() : "0");
                    S.Conciliador.Nombre = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"].ToString() : "");
                    S.Conciliador.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    S.Conciliador.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return S;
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
        public List<Sala> GetCatalogBySedeUltima(string SedeID)
        {

            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            CCL.ResourceAccess.Procedures.uspSala spSa = new ResourceAccess.Procedures.uspSala();
            try
            {
                #region Consultar el listado de salas por sede

                
                spSa.UseTransaction = false;

                spSa.Prepare(tipo, Int16.Parse(SedeID), 1);  // listar salas

                System.Data.DataSet ds = spSa.ToDataSet();


                List<Sala> LstS = new List<Sala>(); //new Sala[ds.Tables[0].Rows.Count];
                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Sala S =
                        new Sala()
                        {
                            SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : "0"),
                            Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : ""),
                            SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : "0"),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = dr["Activo"] != null && dr["Activo"] != DBNull.Value && dr["Activo"].ToString() != "" ? dr["Activo"].ToString() == "1" ? true : false : false,

                        };

                    S.Conciliador = new Conciliador();
                    S.Conciliador.ConciliadorID = Int16.Parse(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"].ToString() : "0");
                    S.Conciliador.Nombre = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"].ToString() : "");
                    S.Conciliador.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    S.Conciliador.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");

                    LstS.Add(S);
                    //i += 1;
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


        public Sala GetCatalogBySalaSede(string SalaID, string SedeID)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspSala spSa = new ResourceAccess.Procedures.uspSala();
            try
            {
                #region Consultar el listado de salas por sede

                
                spSa.UseTransaction = false;

                spSa.Prepare(tipo,Int16.Parse( SalaID), Int16.Parse(SedeID), true);  // listar salas

                System.Data.DataSet ds = spSa.ToDataSet();


                Sala S = new Sala(); //new Sala[ds.Tables[0].Rows.Count];
           

                if(ds != null && ds.Tables != null && ds.Tables.Count >0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count >0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    S =
                        new Sala()
                        {
                            SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : "0"),
                            Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : ""),
                            SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : "0"),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = dr["Activo"] != null && dr["Activo"] != DBNull.Value && dr["Activo"].ToString() != "" ? dr["Activo"].ToString() == "1" ? true : false : false,

                        };

                    S.Conciliador = new Conciliador();
                    S.Conciliador.ConciliadorID = Int16.Parse(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"].ToString() : "0");
                    S.Conciliador.Nombre = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"].ToString() : "");
                    S.Conciliador.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    S.Conciliador.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return S;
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


        public bool AddEntity(Sala sala)
        {
            bool result = false;
            ResourceAccess.Procedures.uspSala spSala = new ResourceAccess.Procedures.uspSala();

            if (sala != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spSala.UseTransaction = false; //true;
                    //spSala.ActiveTransaction = tran;
                    spSala.Prepare(action, null, sala.Nombre, sala.SedeID,
                                    (sala.Conciliador != null ? sala.Conciliador.ConciliadorID : 0), sala.Ultima,
                                    sala.UsuarioCaptura, DateTime.Now, sala.UsuarioModifico, DateTime.Now, sala.Activo);

                    spSala.Execute();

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
                    if (spSala != null)
                    {
                        spSala.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spSala.Dispose();
                    }
                }
            }

            return result;
        }


        public bool UpdateEntity(Sala sala)
        {
            bool result = false;
            ResourceAccess.Procedures.uspSala spSala = new ResourceAccess.Procedures.uspSala();

            if (sala != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spSala.UseTransaction = false; //true;
                    //spSala.ActiveTransaction = tran;
                    spSala.Prepare(action, sala.SalaID, sala.Nombre, sala.SedeID,
                        (sala.Conciliador != null ? sala.Conciliador.ConciliadorID : 0), sala.Ultima, 
                        sala.UsuarioCaptura, DateTime.Now, sala.UsuarioModifico, DateTime.Now, sala.Activo);

                    spSala.Execute();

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
                    if (spSala != null)
                    {
                        spSala.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spSala.Dispose();
                    }
                }
            }

            return result;
        }

        public bool UpdateUltimaSala(Sala sala)
        {
            bool result = false;
            bool ultima = true;

            ResourceAccess.Procedures.uspSala spSala = new ResourceAccess.Procedures.uspSala();
            if (sala != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spSala.UseTransaction = false; //true;
                    //spSala.ActiveTransaction = tran;
                    spSala.Prepare(action, sala.SalaID, null, sala.SedeID,
                        null, ultima, null, null, sala.UsuarioModifico, DateTime.Now, sala.Activo);

                    spSala.Execute();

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
                    if (spSala != null)
                    {
                        spSala.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spSala.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(Sala sala)
        {
            bool result = false;

            ResourceAccess.Procedures.uspSala spS = new ResourceAccess.Procedures.uspSala();

            if (sala != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spS.UseTransaction = false; //true;
                    //spS.ActiveTransaction = tran;
                    spS.Prepare(action, sala.SalaID);

                    spS.Execute();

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
                    if (spS != null)
                    {
                        spS.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spS.Dispose();
                    }
                }
            }

            return result;
        }

    }
}
