using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;
using CCL.BusinessLogic;

namespace CCL.BusinessLogic
{
    public class LocalidadMXBL : LocalidadMX
    {
        public List<LocalidadMX> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;


            CCL.ResourceAccess.Procedures.uspLocalidadMX spLoc = new ResourceAccess.Procedures.uspLocalidadMX();
            try
            {
                #region Consultar el listado de Localidades 

                
                spLoc.UseTransaction = false;

                spLoc.Prepare(tipo, null);  // listar localidades

                System.Data.DataSet ds = spLoc.ToDataSet();

                List<LocalidadMX> ListLoc = new List<LocalidadMX>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListLoc.Add(
                        new LocalidadMX()
                        {
                            LocalidadID = Int64.Parse(dr["LocalidadID"] != null && dr["LocalidadID"] != DBNull.Value ? dr["LocalidadID"].ToString() : "0"),
                            EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : ""),
                            MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : ""),
                            ClaveLocalidad = Convert.ToString(dr["ClaveLocalidad"] != null && dr["ClaveLocalidad"] != DBNull.Value ? dr["ClaveLocalidad"].ToString() : ""),
                            /*
                            TipoCobertura = Convert.ToString(dr["TipoCobertura"] != null && dr["TipoCobertura"] != DBNull.Value ? dr["TipoCobertura"].ToString() : ""),
                            NombreLocalidad = Convert.ToString(dr["NombreLocalidad"] != null && dr["NombreLocalidad"] != DBNull.Value ? dr["NombreLocalidad"].ToString() : ""),
                            PoblacionTotal = Convert.ToInt32(dr["PoblacionTotal"] != null && dr["PoblacionTotal"] != DBNull.Value ? dr["PoblacionTotal"].ToString() : "0"),
                            VivienParticHabitadas = Convert.ToInt32(dr["VivienParticHabitadas"] != null && dr["VivienParticHabitadas"] != DBNull.Value ? dr["VivienParticHabitadas"].ToString() : "0"),
                            NoDisponeAguaEntubada = Convert.ToInt32(dr["NoDisponeAguaEntubada"] != null && dr["NoDisponeAguaEntubada"] != DBNull.Value ? dr["NoDisponeAguaEntubada"].ToString() : "0"),
                            */
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : ""),
                            FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : ""),
                            FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0")
                        }
                    );
                }

                #endregion

                return ListLoc;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spLoc != null)
                {
                    spLoc.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spLoc.Dispose();
                }
            }

        }

        public LocalidadMX[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;

            CCL.ResourceAccess.Procedures.uspLocalidadMX spEmp = new ResourceAccess.Procedures.uspLocalidadMX();
            try
            {
                #region Consultar el listado de nombres de Localidades


                spEmp.UseTransaction = false;

                spEmp.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spEmp.ToDataSet();

                LocalidadMX[] ListLoc = new LocalidadMX[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {

                    ListLoc[i] =
                        new LocalidadMX()
                        {
                            LocalidadID = Int64.Parse(dr["LocalidadID"] != null && dr["LocalidadID"] != DBNull.Value ? dr["LocalidadID"].ToString() : "0"),
                            EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : ""),
                            MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : ""),
                            ClaveLocalidad = Convert.ToString(dr["ClaveLocalidad"] != null && dr["ClaveLocalidad"] != DBNull.Value ? dr["ClaveLocalidad"].ToString() : ""),
                            /*
                            TipoCobertura = Convert.ToString(dr["TipoCobertura"] != null && dr["TipoCobertura"] != DBNull.Value ? dr["TipoCobertura"].ToString() : ""),
                            NombreLocalidad = Convert.ToString(dr["NombreLocalidad"] != null && dr["NombreLocalidad"] != DBNull.Value ? dr["NombreLocalidad"].ToString() : ""),
                            PoblacionTotal = Convert.ToInt32(dr["PoblacionTotal"] != null && dr["PoblacionTotal"] != DBNull.Value ? dr["PoblacionTotal"].ToString() : "0"),
                            VivienParticHabitadas = Convert.ToInt32(dr["VivienParticHabitadas"] != null && dr["VivienParticHabitadas"] != DBNull.Value ? dr["VivienParticHabitadas"].ToString() : "0"),
                            NoDisponeAguaEntubada = Convert.ToInt32(dr["NoDisponeAguaEntubada"] != null && dr["NoDisponeAguaEntubada"] != DBNull.Value ? dr["NoDisponeAguaEntubada"].ToString() : "0"),
                            */
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : ""),
                            FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : ""),
                            FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0")
                        };
                    i += 1;

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListLoc;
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

        public List<LocalidadMX> GetLocalidadByEntMun(string entidadID, string municipioID)
        {
            int tipo = (Int16)DBAction.BUSCAR;

            CCL.ResourceAccess.Procedures.uspLocalidadMX spLoc = new ResourceAccess.Procedures.uspLocalidadMX();
            try
            {
                #region Consultar las Localidades activa


               
                spLoc.UseTransaction = false;

                spLoc.Prepare(tipo, null, entidadID, municipioID);  // Buscar Localidad por Ent, Municipio

                System.Data.DataSet ds = spLoc.ToDataSet();
                List<LocalidadMX> ListLoc = new List<LocalidadMX>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListLoc.Add(
                        new LocalidadMX()
                        {
                            LocalidadID = Int64.Parse(dr["LocalidadID"] != null && dr["LocalidadID"] != DBNull.Value ? dr["LocalidadID"].ToString() : "0"),
                            EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : ""),
                            MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : ""),
                            ClaveLocalidad = Convert.ToString(dr["ClaveLocalidad"] != null && dr["ClaveLocalidad"] != DBNull.Value ? dr["ClaveLocalidad"].ToString() : ""),
                            /*
                            TipoCobertura = Convert.ToString(dr["TipoCobertura"] != null && dr["TipoCobertura"] != DBNull.Value ? dr["TipoCobertura"].ToString() : ""),
                            NombreLocalidad = Convert.ToString(dr["NombreLocalidad"] != null && dr["NombreLocalidad"] != DBNull.Value ? dr["NombreLocalidad"].ToString() : ""),
                            PoblacionTotal = Convert.ToInt32(dr["PoblacionTotal"] != null && dr["PoblacionTotal"] != DBNull.Value ? dr["PoblacionTotal"].ToString() : "0"),
                            VivienParticHabitadas = Convert.ToInt32(dr["VivienParticHabitadas"] != null && dr["VivienParticHabitadas"] != DBNull.Value ? dr["VivienParticHabitadas"].ToString() : "0"),
                            NoDisponeAguaEntubada = Convert.ToInt32(dr["NoDisponeAguaEntubada"] != null && dr["NoDisponeAguaEntubada"] != DBNull.Value ? dr["NoDisponeAguaEntubada"].ToString() : "0"),
                            */
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : ""),
                            FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : ""),
                            FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0")
                        }
                    );

                }

                #endregion

                return ListLoc;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spLoc != null)
                {
                    spLoc.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spLoc.Dispose();
                }
            }




        }



        public LocalidadMX GetLocalidadByNombre(string entidadID, string municipioID, string Nombre)
        {
            int tipo = (Int16)DBAction.BUSCAR;


            CCL.ResourceAccess.Procedures.uspLocalidadMX spLoc = new ResourceAccess.Procedures.uspLocalidadMX();
            try
            {
                #region Consultar las Localidades activa


                spLoc.UseTransaction = false;

                spLoc.Prepare(tipo, null, entidadID, municipioID, Nombre);  // Buscar Localidad por Ent, Municipio

                System.Data.DataSet ds = spLoc.ToDataSet();
                LocalidadMX Loc = new LocalidadMX();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Loc =
                        new LocalidadMX()
                        {
                            LocalidadID = Int64.Parse(dr["LocalidadID"] != null && dr["LocalidadID"] != DBNull.Value ? dr["LocalidadID"].ToString() : "0"),
                            EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : ""),
                            MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : ""),
                            ClaveLocalidad = Convert.ToString(dr["ClaveLocalidad"] != null && dr["ClaveLocalidad"] != DBNull.Value ? dr["ClaveLocalidad"].ToString() : ""),
                            /*
                            TipoCobertura = Convert.ToString(dr["TipoCobertura"] != null && dr["TipoCobertura"] != DBNull.Value ? dr["TipoCobertura"].ToString() : ""),
                            NombreLocalidad = Convert.ToString(dr["NombreLocalidad"] != null && dr["NombreLocalidad"] != DBNull.Value ? dr["NombreLocalidad"].ToString() : ""),
                            PoblacionTotal = Convert.ToInt32(dr["PoblacionTotal"] != null && dr["PoblacionTotal"] != DBNull.Value ? dr["PoblacionTotal"].ToString() : "0"),
                            VivienParticHabitadas = Convert.ToInt32(dr["VivienParticHabitadas"] != null && dr["VivienParticHabitadas"] != DBNull.Value ? dr["VivienParticHabitadas"].ToString() : "0"),
                            NoDisponeAguaEntubada = Convert.ToInt32(dr["NoDisponeAguaEntubada"] != null && dr["NoDisponeAguaEntubada"] != DBNull.Value ? dr["NoDisponeAguaEntubada"].ToString() : "0"),
                            */
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : ""),
                            FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : ""),
                            FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0")
                        };


                }

                #endregion

                return Loc;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spLoc != null)
                {
                    spLoc.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spLoc.Dispose();
                }
            }




        }


        public LocalidadMX[] GetLocalidadByEntMunArray(string entidadID, string municipioID)
        {
            int tipo = (Int16)DBAction.BUSCAR;


            CCL.ResourceAccess.Procedures.uspLocalidadMX spLoc = new ResourceAccess.Procedures.uspLocalidadMX();
            try
            {
                #region Consultar las Localidades activa


                spLoc.UseTransaction = false;

                spLoc.Prepare(tipo, null, entidadID, municipioID);  // Buscar Localidad por Ent, Municipio

                System.Data.DataSet ds = spLoc.ToDataSet();

                LocalidadMX[] ListLoc = new LocalidadMX[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListLoc[i] =
                        new LocalidadMX()
                        {
                            LocalidadID = Int64.Parse(dr["LocalidadID"] != null && dr["LocalidadID"] != DBNull.Value ? dr["LocalidadID"].ToString() : "0"),
                            EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : ""),
                            MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : ""),
                            //ClaveLocalidad = Convert.ToString(dr["ClaveLocalidad"] != null && dr["ClaveLocalidad"] != DBNull.Value ? dr["ClaveLocalidad"].ToString() : ""),
                            //TipoCobertura = Convert.ToString(dr["TipoCobertura"] != null && dr["TipoCobertura"] != DBNull.Value ? dr["TipoCobertura"].ToString() : ""),
                            NombreLocalidad = Convert.ToString(dr["NombreLocalidad"] != null && dr["NombreLocalidad"] != DBNull.Value ? dr["NombreLocalidad"].ToString() : ""),
                            //PoblacionTotal = Convert.ToInt32(dr["PoblacionTotal"] != null && dr["PoblacionTotal"] != DBNull.Value ? dr["PoblacionTotal"].ToString() : "0"),
                            //VivienParticHabitadas = Convert.ToInt32(dr["VivienParticHabitadas"] != null && dr["VivienParticHabitadas"] != DBNull.Value ? dr["VivienParticHabitadas"].ToString() : "0"),
                            //NoDisponeAguaEntubada = Convert.ToInt32(dr["NoDisponeAguaEntubada"] != null && dr["NoDisponeAguaEntubada"] != DBNull.Value ? dr["NoDisponeAguaEntubada"].ToString() : "0"),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : ""),
                            FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : ""),
                            FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0")
                        };

                    i += 1;
                }

                #endregion

                return ListLoc;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spLoc != null)
                {
                    spLoc.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spLoc.Dispose();
                }
            }




        }

        public bool AddEntity(LocalidadMX localidad)
        {
            bool result = false;

            if (localidad != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    ResourceAccess.Procedures.uspLocalidadMX spLoc = new ResourceAccess.Procedures.uspLocalidadMX();
                    spLoc.UseTransaction = true;
                    spLoc.ActiveTransaction = tran;
                    spLoc.Prepare(action, null, localidad.EntidadID, localidad.MunicipioID, localidad.TipoCobertura, localidad.ClaveLocalidad,
                        localidad.NombreLocalidad, localidad.PoblacionTotal, localidad.VivienParticHabitadas, localidad.NoDisponeAguaEntubada,

                        localidad.NoDisponenDrenaje, localidad.NoDisponenEnergiaElec, localidad.ConPisoTierra,
                        localidad.VivieParticHabitadasNOSanitario, localidad.GradoMarginacion, localidad.Estatus, localidad.Iter2010,
                        localidad.CreaPosterior2010, localidad.CoberturaPDZP, localidad.Ambito, localidad.GradoRezagoSocial,
                        localidad.UsuarioCaptura, localidad.FechaCaptura, localidad.UsuarioModifico,
                        localidad.FechaModifico, localidad.Activo);

                    spLoc.Execute();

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
                }
            }

            return result;
        }

        public bool UpdateEntity(LocalidadMX localidad)
        {
            bool result = false;

            if (localidad != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    ResourceAccess.Procedures.uspLocalidadMX spLoc = new ResourceAccess.Procedures.uspLocalidadMX();
                    spLoc.UseTransaction = true;
                    spLoc.ActiveTransaction = tran;
                    spLoc.Prepare(action, null, localidad.EntidadID, localidad.MunicipioID, localidad.TipoCobertura, localidad.ClaveLocalidad,
                        localidad.NombreLocalidad, localidad.PoblacionTotal, localidad.VivienParticHabitadas, localidad.NoDisponeAguaEntubada,

                        localidad.NoDisponenDrenaje, localidad.NoDisponenEnergiaElec, localidad.ConPisoTierra,
                        localidad.VivieParticHabitadasNOSanitario, localidad.GradoMarginacion, localidad.Estatus, localidad.Iter2010,
                        localidad.CreaPosterior2010, localidad.CoberturaPDZP, localidad.Ambito, localidad.GradoRezagoSocial,
                        localidad.UsuarioCaptura, localidad.FechaCaptura, localidad.UsuarioModifico,
                        localidad.FechaModifico, localidad.Activo);

                    spLoc.Execute();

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
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(LocalidadMX localidad)
        {
            bool result = false;

            if (localidad != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    ResourceAccess.Procedures.uspLocalidadMX spLoc = new ResourceAccess.Procedures.uspLocalidadMX();
                    spLoc.UseTransaction = true;
                    spLoc.ActiveTransaction = tran;
                    spLoc.Prepare(action, localidad.LocalidadID);

                    spLoc.Execute();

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
                }
            }

            return result;
        }

    }
}
