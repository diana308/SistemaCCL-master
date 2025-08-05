using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;
using CCL.BusinessLogic;

namespace CCL.BusinessLogic
{
    public class LocalidadBL : Localidad
    {
        public List<Localidad> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspLocalidad spLoc = new ResourceAccess.Procedures.uspLocalidad();

            try
            {
                #region Consultar el listado de Localidades 

                spLoc.UseTransaction = false;

                spLoc.Prepare(tipo, null);  // listar localidades

                System.Data.DataSet ds = spLoc.ToDataSet();

                List<Localidad> ListLoc = new List<Localidad>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListLoc.Add(
                        new Localidad()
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

        public Localidad[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspLocalidad spLoc = new ResourceAccess.Procedures.uspLocalidad();

            try
            {
                #region Consultar el listado de nombres de Localidades


                spLoc.UseTransaction = false;

                spLoc.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spLoc.ToDataSet();

                Localidad[] ListLoc = new Localidad[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {

                    ListLoc[i] =
                        new Localidad()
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
                if (spLoc != null)
                {
                    spLoc.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spLoc.Dispose();
                }
            }




        }

        public List<Localidad> GetLocalidadByEntMun(string entidadID, string municipioID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspLocalidad spLoc = new ResourceAccess.Procedures.uspLocalidad();


            try
            {
                #region Consultar las Localidades activa

                spLoc.UseTransaction = false;

                spLoc.Prepare(tipo, null, entidadID, municipioID);  // Buscar Localidad por Ent, Municipio

                System.Data.DataSet ds = spLoc.ToDataSet();
                List<Localidad> ListLoc = new List<Localidad>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListLoc.Add(
                        new Localidad()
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


        
        public Localidad GetLocalidadByNombre(string entidadID, string municipioID, string Nombre)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspLocalidad spLoc = new ResourceAccess.Procedures.uspLocalidad();


            try
            {
                #region Consultar las Localidades activa


                spLoc.UseTransaction = false;

                spLoc.Prepare(tipo, null,entidadID,municipioID, Nombre);  // Buscar Localidad por Ent, Municipio

                System.Data.DataSet ds = spLoc.ToDataSet();
                Localidad Loc = new Localidad();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Loc =
                        new Localidad()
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


        public Localidad[] GetLocalidadByEntMunArray(string entidadID, string municipioID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspLocalidad spLoc = new ResourceAccess.Procedures.uspLocalidad();


            try
            {
                #region Consultar las Localidades activa


                spLoc.UseTransaction = false;

                spLoc.Prepare(tipo, null, entidadID, municipioID);  // Buscar Localidad por Ent, Municipio

                System.Data.DataSet ds = spLoc.ToDataSet();

                Localidad[] ListLoc = new Localidad[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListLoc[i] =
                        new Localidad()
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

        public bool AddEntity(Localidad localidad)
        {
            bool result = false;
            ResourceAccess.Procedures.uspLocalidad spLoc = new ResourceAccess.Procedures.uspLocalidad();

            if (localidad != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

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
                    if (spLoc != null)
                    {
                        spLoc.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spLoc.Dispose();
                    }
                }
            }

            return result;
        }

        public bool UpdateEntity(Localidad localidad)
        {
            bool result = false;
            ResourceAccess.Procedures.uspLocalidad spLoc = new ResourceAccess.Procedures.uspLocalidad();

            if (localidad != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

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
                    if (spLoc != null)
                    {
                        spLoc.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spLoc.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(Localidad localidad)
        {
            bool result = false;
            ResourceAccess.Procedures.uspLocalidad spLoc = new ResourceAccess.Procedures.uspLocalidad();

            if (localidad != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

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
                    if (spLoc != null)
                    {
                        spLoc.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spLoc.Dispose();
                    }
                }
            }

            return result;
        }

    }
}
