using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CCL.BusinessLogic
{
    public class RepresentanteBL : Representante
    {
        public List<Representante> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspRepresentante spR = new ResourceAccess.Procedures.uspRepresentante();

            try
            {
                #region Consultar el listado de representantes


                spR.UseTransaction = false;

                spR.Prepare(tipo, null,null);  // listar Representante

                System.Data.DataSet ds = spR.ToDataSet();

                List<Representante> ListRepresentante = new List<Representante>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListRepresentante.Add(
                        new Representante()
                        {
                            RepresentanteID = Convert.ToInt16(dr["RepresentanteID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : ""),
                            SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        }


                    );
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListRepresentante;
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

        public Representante[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspRepresentante spR = new ResourceAccess.Procedures.uspRepresentante();

            try
            {
                #region Consultar el listado de Representante


                spR.UseTransaction = false;

                spR.Prepare(tipo, null,null);  // listar Representante

                System.Data.DataSet ds = spR.ToDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    Representante[] ListRepresentante = new Representante[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Representante E = new Representante()
                        {
                            RepresentanteID = Convert.ToInt16(dr["RepresentanteID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : ""),
                            SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        };

                        ListRepresentante[i] = E;
                        i += 1;
                    }

                    return ListRepresentante;
                }
                //ds.Tables[0].Rows[0].ItemArray
                #endregion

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

        public Representante[] GetCatalogBySede(Int16 SedeID, Int16 Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspRepresentante spR = new ResourceAccess.Procedures.uspRepresentante();

            try
            {
                #region Consultar el listado de Representante


                spR.UseTransaction = false;

                spR.Prepare(tipo, null, null, null, null, null, SedeID, null, null, null, null, null, Activo, null, null, null);  // listar Representante

                System.Data.DataSet ds = spR.ToDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    Representante[] ListRepresentante = new Representante[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Representante R = new Representante()
                        {
                            RepresentanteID = Convert.ToInt16(dr["RepresentanteID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : ""),
                            SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        };


                        R.NombreCompleto = R.Nombre + " " + R.PrimerApellido + " " + R.SegundoApellido;

                        ListRepresentante[i] = R;
                        i += 1;
                    }

                    return ListRepresentante;
                }
                //ds.Tables[0].Rows[0].ItemArray
                #endregion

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

        public Representante[] GetCatalogBySedeEmp(String EmpresaID, Int16 SedeID, Int16 Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspRepresentante spR = new ResourceAccess.Procedures.uspRepresentante();

            try
            {
                #region Consultar el listado de Representante

                spR.UseTransaction = false;

                spR.Prepare(tipo, SedeID, Guid.Parse( EmpresaID), Activo, null, null);  // listar Representante

                System.Data.DataSet ds = spR.ToDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    Representante[] ListRepresentante = new Representante[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Representante R = new Representante()
                        {
                            RepresentanteID = Convert.ToInt64(dr["RepresentanteID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : ""),
                            SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacion"] != null && dr["NumeroIdentificacion"] != DBNull.Value ? dr["NumeroIdentificacion"] : ""),

                        };

                        R.NombreCompleto = R.Nombre + " " + R.PrimerApellido + " " + R.SegundoApellido;

                        R.Sede = new Sede();
                        R.Personalidad = new Personalidad();

                        R.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                        R.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");

                        R.Personalidad.PersonalidadID = Convert.ToInt16(dr["PersonalidadID"] != null && dr["PersonalidadID"] != DBNull.Value ? dr["PersonalidadID"] : 0);
                        R.Personalidad.Nombre = Convert.ToString(dr["Personalidad"] != null && dr["Personalidad"] != DBNull.Value ? dr["Personalidad"] : "");

                        R.TipoIdentificacion = new TipoIdentificacion();
                        R.TipoIdentificacion.TipoIdentificacionID = Convert.ToInt16(dr["TipoIdentificacionID"] != null && dr["TipoIdentificacionID"] != DBNull.Value ? dr["TipoIdentificacionID"] : 0);
                        R.TipoIdentificacion.Nombre = Convert.ToString(dr["NombreTipoIdentificacion"] != null && dr["NombreTipoIdentificacion"] != DBNull.Value ? dr["NombreTipoIdentificacion"] : "");

                        R.LstRepresentanteAcredita = new RepresentanteAcredita[] { };
               
                        ListRepresentante[i] = R;
                        i += 1;
                    }

                    return ListRepresentante;
                }
                //ds.Tables[0].Rows[0].ItemArray
                #endregion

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

        public Representante GetCatalogByRepresentanteID(string RepresentanteID)
        {
            int tipo = (int)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspRepresentante spR = new CCL.ResourceAccess.Procedures.uspRepresentante();

            try
            {
                #region Consultar el Representante

                spR.UseTransaction = false;

                spR.Prepare(tipo, long.Parse(RepresentanteID), 1, null, null);  // listar Representante

                System.Data.DataSet ds = spR.ToDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];  // Obtener la primera fila

                    Representante R = new Representante()
                    {
                        RepresentanteID = Convert.ToInt64(dr["RepresentanteID"]),
                        Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                        PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : ""),
                        SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacion"] != null && dr["NumeroIdentificacion"] != DBNull.Value ? dr["NumeroIdentificacion"] : ""),
                        Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : "")
                    };

                    R.NombreCompleto = R.Nombre + " " + R.PrimerApellido + " " + R.SegundoApellido;

                    R.Sede = new Sede
                    {
                        SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0),
                        Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "")
                    };

                    R.Personalidad = new Personalidad
                    {
                        PersonalidadID = Convert.ToInt16(dr["PersonalidadID"] != null && dr["PersonalidadID"] != DBNull.Value ? dr["PersonalidadID"] : 0),
                        Nombre = Convert.ToString(dr["Personalidad"] != null && dr["Personalidad"] != DBNull.Value ? dr["Personalidad"] : "")
                    };

                    R.TipoIdentificacion = new TipoIdentificacion
                    {
                        TipoIdentificacionID = Convert.ToInt16(dr["TipoIdentificacionID"] != null && dr["TipoIdentificacionID"] != DBNull.Value ? dr["TipoIdentificacionID"] : 0),
                        Nombre = Convert.ToString(dr["NombreTipoIdentificacion"] != null && dr["NombreTipoIdentificacion"] != DBNull.Value ? dr["NombreTipoIdentificacion"] : "")
                    };

                    R.LstRepresentanteAcredita = new RepresentanteAcredita[] { };

                    return R;
                }
                #endregion

                return null;
            }
            catch (Exception ex)
            {
                // Bitacora de errores XML
                // System.Common.Log.LogAnException(ex);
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


        public Int64 AddEntity(Representante representante)
        {
            representante.Observacion = representante.Observacion == "_" ? null : representante.Observacion;
            Int64 result = 0;
            ResourceAccess.Procedures.uspRepresentante spR = new ResourceAccess.Procedures.uspRepresentante();

            if (representante != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spR.UseTransaction = false;
                    //spR.ActiveTransaction = tran;
                    spR.Prepare(action, null, representante.Nombre, representante.PrimerApellido, representante.SegundoApellido,
                        representante.Personalidad != null ? representante.Personalidad.PersonalidadID : 0,
                        representante.Sede != null ? representante.Sede.SedeID : 0,
                        representante.Empresa != null ? representante.Empresa.EmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                        representante.UsuarioCaptura, DateTime.Now, representante.UsuarioModifico,
                        DateTime.Now, representante.Activo, representante.TipoIdentificacion.TipoIdentificacionID, representante.NumeroIdentificacion, representante.Observacion);

                    spR.Execute();
                    //tran.Commit();
                    result = Int64.Parse(spR.Parameters["ResultID"].Value.ToString());
                }
                catch (Exception ex)
                {
                    //if (tran != null)
                    //{
                    //    tran.Rollback();
                    //}
                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    result = 0;
                }
                finally
                {
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                    if (spR != null)
                    {
                        spR.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spR.Dispose();
                    }
                }
            }
            return result;
        }


        public bool UpdateEntity(Representante representante)
        {
            bool result = false;
            ResourceAccess.Procedures.uspRepresentante spE = new ResourceAccess.Procedures.uspRepresentante();

            if (representante != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    spE.UseTransaction = false;

                    spE.Prepare(action, representante.RepresentanteID, representante.Nombre, representante.PrimerApellido,
                        representante.SegundoApellido,
                        representante.Personalidad != null ? representante.Personalidad.PersonalidadID : 0,
                        representante.Sede != null ? representante.Sede.SedeID : 0,
                        representante.Empresa != null ? representante.Empresa.EmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                        null, null, representante.UsuarioModifico, DateTime.Now, representante.Activo, representante.TipoIdentificacion.TipoIdentificacionID, representante.NumeroIdentificacion, representante.Observacion);

                    spE.Execute();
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
                    if (spE != null)
                    {
                        spE.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spE.Dispose();
                    }
                }
            }
            return result;
        }
        public bool DeleteLogicEntity(Representante representante)
        {
            bool result = false;
            ResourceAccess.Procedures.uspRepresentante spR = new ResourceAccess.Procedures.uspRepresentante();

            if (representante != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spR.UseTransaction = false;
                    //spR.ActiveTransaction = tran;
                    spR.Prepare(action, representante.RepresentanteID, representante.Activo, representante.UsuarioModifico, DateTime.Now);
                    spR.Execute();
                    //tran.Commit();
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
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                    if (spR != null)
                    {
                        spR.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spR.Dispose();
                    }
                }
            }
            return result;
        }
    }
}
