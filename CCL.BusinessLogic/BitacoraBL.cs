using System;
using CCL.BusinessEntities;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class BitacoraBL : Bitacora
    {
        public List<Bitacora> GetCatalogBySede(Int16 SedeID)
        {
            CCL.ResourceAccess.Procedures.uspBitacora spB = new ResourceAccess.Procedures.uspBitacora();
            int tipo = (Int16)DBAction.BUSCAR;

            try
            {
                #region Consultar el listado de bitacora 
                                
                spB.UseTransaction = false;

                spB.Prepare(tipo,null, SedeID);  // listar bitacora buzones

                System.Data.DataSet ds = spB.ToDataSet();

                List<Bitacora> ListBitacora = new List<Bitacora>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Bitacora B =
                        new Bitacora()
                        {
                            BitacoraID = Int64.Parse(dr["BitacoraID"] != null && dr["BitacoraID"] != DBNull.Value ? dr["BitacoraID"].ToString() : "0"),
                            PaginaVisitada = Convert.ToString(dr["PaginaVisitada"] != null && dr["PaginaVisitada"] != DBNull.Value ? dr["PaginaVisitada"] : ""),
                            Fecha = Convert.ToDateTime(dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? dr["Fecha"] : DateTime.MinValue),
                            Usuario = dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"].ToString()  : "",
                            Observaciones = dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"].ToString() : "",
                            SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0"),

                        };

                    
                    B.Solicitud = new Solicitud();
                    B.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.Solicitud.NumeroExpediente = dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"].ToString() : "";
                    
                    ListBitacora.Add(B);

                }



                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListBitacora;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spB != null)
                {
                    spB.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spB.Dispose();
                }
            }

        }

        public bool AddEntity(Bitacora bitacora)
        {
            bool result = false;
            ResourceAccess.Procedures.uspBitacora spB = new ResourceAccess.Procedures.uspBitacora();
            System.Data.SqlClient.SqlTransaction tran = null;

            if (bitacora != null)
            {
                
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spB.UseTransaction = false;
                    //spB.ActiveTransaction = tran;
                    spB.Prepare(action, null, bitacora.Fecha, bitacora.PaginaVisitada,
                        bitacora.Solicitud != null ? bitacora.Solicitud.SolicitudID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                        bitacora.Usuario,
                        bitacora.Observaciones,
                        bitacora.SedeID
                       );

                    spB.Execute();

                    //tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {
                    

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    result = false;
                }
                finally
                {
                    
                }
            }

            return result;
        }

        public bool UpdateEntity(Bitacora bitacora)
        {
            bool result = false;

            if (bitacora != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    ResourceAccess.Procedures.uspBitacora spB = new ResourceAccess.Procedures.uspBitacora();
                    spB.UseTransaction = false;
                    //spB.ActiveTransaction = tran;
                    spB.Prepare(action, bitacora.BitacoraID, bitacora.Fecha, bitacora.PaginaVisitada,
                        bitacora.Solicitud != null ? bitacora.Solicitud.SolicitudID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                        bitacora.Usuario,
                        bitacora.Observaciones,
                        bitacora.SedeID
                       );

                    spB.Execute();

                    //tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    result = false;
                }
                finally
                {                    
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(Bitacora bitacora)
        {
            bool result = false;
            if (bitacora != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    ResourceAccess.Procedures.uspBitacora spB = new ResourceAccess.Procedures.uspBitacora();
                    spB.UseTransaction = false;   // true;
                    //spA.ActiveTransaction = tran;
                    spB.Prepare(action, bitacora.BitacoraID);
                    spB.Execute();
                    
                    result = true;
                }
                catch (Exception ex)
                {
                   
                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    result = false;
                }
                finally
                {
                    
                }
            }
            return result;
        }


    }
}
