using Microsoft.AspNetCore.SignalR;
using System.Collections.Generic;
using System.Threading.Tasks;
using CCL.Core.BusinessEntities;
using System;

namespace SistemaCCL.Hubs
{
    public class ServicioHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            try
            {
                await Clients.All.SendAsync("ReceiveMessage", user, message);
                RegistrarBitacora(null, "1, SendMessage, ServicioHub");
            }
            catch (Exception ex)
            {

                RegistrarBitacora(ex, "ReceiveMessage, ServicioHub");
            }
        }
        //public async Task ActualizaEstatusCita(List<Citas> lstC)
        //{
        //    await Clients.All.SendAsync("ActualizaEstatus", lstC);
        //}

        //

        public async Task EnviaEstatusCita(List<Citas> lstCitaD, List<Cita> lstCitaC)
        {
            if ((lstCitaD == null || lstCitaD.Count == 0) && (lstCitaC == null || lstCitaC.Count == 0))
            {
                //throw new ArgumentException("La lista de citas no puede estar vacía");
                RegistrarBitacora(null, "2, ReceiveUpdateStatus, ServicioHub: no hay citas para mostrar porque la lista esta vacia");
            }
            else
            {
                try
                {
                    await Clients.All.SendAsync("RecibeEstatusCita", lstCitaD, lstCitaC);
                    RegistrarBitacora(null, "2, SendAsync, ServicioHub");
                }
                catch (Exception ex)
                {
                    // Manejo de errores (logear el error, por ejemplo)
                    //throw new InvalidOperationException("Error al enviar el estatus de la cita", ex);

                    RegistrarBitacora(ex, "ServicioHub");
                }
            }
        }


        async Task<bool> RegistrarBitacora(Exception ex, string encabezado)
        {
            try
            {
                var l = new List<string>();

                l.Add("----Error detectado RatificarSolicitudEnLinea -------" + encabezado);
                l.Add("Fecha: " + DateTime.Now.ToString());
                l.Add(ex != null && ex.Message != String.Empty && ex.Message != "" && ex.Message != null ? ex.Message : "No hay error");
                l.Add(ex != null && ex.StackTrace != String.Empty && ex.StackTrace != "" && ex.StackTrace != null ? ex.StackTrace : "No hay error");
                if (!System.IO.Directory.Exists("C:\\Bitacoras\\"))
                {
                    System.IO.Directory.CreateDirectory("C:\\Bitacoras\\");

                }
                if (!System.IO.File.Exists("C:\\Bitacoras\\logSis.txt"))
                {
                    System.IO.File.Create("C:\\Bitacoras\\logSis.txt");
                }
                System.IO.File.AppendAllLines("C:\\Bitacoras\\logSis.txt", l);

            }
            catch { return false; }

            return true;
        }
    }
}


