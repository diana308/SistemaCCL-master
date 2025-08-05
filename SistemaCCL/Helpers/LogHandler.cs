using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CCL.BusinessEntities;
using CCL.BusinessLogic;

namespace SistemaCCL.Helpers
{
    public class LogHandler
    {
        public static Bitacora AddLog(string Observaciones, string Pagina, string SedeID, string SolicitudID, string Usuario)
        {
            Bitacora B = new Bitacora();
            try
            {

                BitacoraBL BBL = new BitacoraBL();
                

                B.Fecha = DateTime.Now;
                B.Observaciones = Observaciones;
                B.PaginaVisitada = Pagina;
                B.SedeID = Int16.Parse(SedeID != null && SedeID != "" ? SedeID : "0");
                B.Solicitud = new Solicitud();
                B.Solicitud.SolicitudID = Guid.Parse(SolicitudID);
                B.Usuario = Usuario;
                               

            }
            catch(Exception ex) { Console.WriteLine("LogHandler: " + ex.Message ); }
            return B;

        }

        //public static List<Bitacora> GetLog(string SedeID)
        //{
        //    BitacoraBL BBL = new BitacoraBL();
        //    List<Bitacora> lstLog = new List<Bitacora>();

        //    lstLog = BBL.GetCatalogBySede (Int16.Parse(SedeID));

        //    return lstLog;
        //}

    }
}
