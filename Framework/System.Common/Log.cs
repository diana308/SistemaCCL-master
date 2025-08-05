using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;

namespace System.Common
{
    public class Log
    {
          
        /// <summary>
        /// Escribe el Log de errores indicado por ex
        /// </summary>
        /// <param name="ex"></param>
        public static void LogAnException(Exception ex){
            try
            {
                Logger log = new Logger();
                //log Error
                log.writeEventLog(new Entities.EventLog()
                {
                    Detalle = ex.StackTrace,
                    Mensaje = ex.Message,
                    Referencia1 = ex.Source,
                    TipoEvento = "Error"

                }
                );
                
            }
            catch (Exception ex1) {
                /* 20 enero 2016 error al sourceexists ("MAM.Web")  .. no existe
                string sSource = "MAM.Web";
                string  sLog = "Application";
                string sEvent = "unlogged: " + ex.Message;
                string sEvent2 = "unlogged cause: " + ex1.Message;

                if (!EventLog.SourceExists(sSource))
                    EventLog.CreateEventSource(sSource, sLog);


                EventLog.WriteEntry(sSource, sEvent);
                EventLog.WriteEntry(sSource, sEvent2);

                */
            }
        }


        /// <summary>
        /// Escribe el Log de errores indicado por ex, en la ruta especifícada
        /// </summary>
        /// <param name="ex"></param>
        public static void LogAnException(string dato, string seccion, string descripcion, string Path)
        {
            try
            {
                Logger log = new Logger();
                //log Error
                log.writeEventLog(new Entities.EventLog()
                {
                    Detalle = dato,
                    Mensaje = descripcion,
                    Referencia1 = seccion,
                    TipoEvento = "Error"

                },Path 
                );

            }
            catch (Exception ex1)
            {

                string sSource = "MAM.Web";
                string sLog = "Application";
                string sEvent = "unlogged: " + descripcion;
                string sEvent2 = "unlogged cause: " + ex1.Message;

                if (!EventLog.SourceExists(sSource))
                    EventLog.CreateEventSource(sSource, sLog);


                EventLog.WriteEntry(sSource, sEvent);
                EventLog.WriteEntry(sSource, sEvent2);


            }
        }


    }
}
