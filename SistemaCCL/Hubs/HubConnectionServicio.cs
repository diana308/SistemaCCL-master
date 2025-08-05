using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Threading.Tasks;
using CCL.Core.BusinessEntities;
using System;

public class HubConnectionService
{
    private HubConnection _hubConnection;
    private readonly IServiceProvider _serviceProvider;

    [Inject]
    protected NavigationManager NavigationManager { get; set; }

    public HubConnectionService(IServiceProvider serviceProvider)
    {
        try
        {
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
            RegistrarBitacora(null, "1, IServiceProvider, HubConnection");
        }
        catch (Exception ex)
        {

            RegistrarBitacora(ex, "IServiceProvider, HubConnection");
        }
    }


    //public HubConnection HubConnection
    //{

    //    get
    //    {
    //        if (_hubConnection == null || (_hubConnection != null && _hubConnection.ConnectionId == null))
    //        {
    //            try
    //            {
    //                var navigationManager = _serviceProvider.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>();
    //                _hubConnection = new HubConnectionBuilder()
    //                    .WithUrl(navigationManager.ToAbsoluteUri("/servicioHub"))
    //                    .Build();
    //                _hubConnection.StartAsync().Wait(); // Considerar usar manejo asincrónico adecuado según contexto
    //            }
    //            catch(Exception ex)
    //            {

    //            }
    //        }
    //        return _hubConnection;
    //    }
    //}

    public HubConnection HubConnection
    {

        get
        {
            try
            {
                if (_hubConnection == null)
                {
                    var navigationManager = _serviceProvider.GetRequiredService<NavigationManager>();

                    _hubConnection = new HubConnectionBuilder()
                .WithUrl(navigationManager.ToAbsoluteUri("/servicioHub"))
                .Build();

                    //var navigationManager = _serviceProvider.GetRequiredService<NavigationManager>();
                    //_hubConnection = new HubConnectionBuilder()
                    //    .WithUrl(navigationManager.ToAbsoluteUri("/servicioHub"))
                    //    .Build();

                    // Manejo de eventos de conexión
                    _hubConnection.Closed += async (error) =>
                    {
                        Console.WriteLine($"Conexión al Hub cerrada: {error?.Message}");
                        await Task.Delay(new Random().Next(0, 5) * 1000);
                        await _hubConnection.StartAsync();
                    };

                    // Inicia la conexión al Hub
                    _hubConnection.StartAsync().ContinueWith(task =>
                    {
                        if (task.IsFaulted)
                        {
                            Console.WriteLine($"Error al iniciar la conexión al Hub: {task.Exception.GetBaseException().Message}");
                        }
                        else
                        {
                            Console.WriteLine("Conexión al Hub establecida correctamente");
                        }
                    }).Wait(); // Espera sincrónicamente para iniciar la conexión
                }
                else if (_hubConnection.State == HubConnectionState.Disconnected)
                {
                    // Si la conexión está desconectada, intenta volver a conectarse
                    _hubConnection.StartAsync().Wait();
                    RegistrarBitacora(null, "2, HubConnection, HubConnection");
                }

                return _hubConnection;
            }
            catch (Exception ex)
            {

                RegistrarBitacora(ex, "HubConnection, HubConnection");
                return _hubConnection;
            }
        }
    }

    private NavigationManager GetNavigationManager()
    {
        try
        {
            return _serviceProvider.GetRequiredService<NavigationManager>();
            RegistrarBitacora(null, "3, GetNavigationManager, HubConnection");
        }
        catch (Exception ex)
        {
            RegistrarBitacora(ex, "GetNavigationManager, HubConnection");
            return _serviceProvider.GetRequiredService<NavigationManager>();
        }
    }

    public async Task SendMessage(string user, string message)
    {
        try
        {
            RegistrarBitacora(null, "4, SendMessage, HubConnection");
            await HubConnection.SendAsync("ReceiveMessage", user, message);
        }
        catch (Exception ex)
        {
            RegistrarBitacora(ex, "SendMessage, HubConnection");
        }
    }
    //public async Task ActualizaEstatusCita(List<Citas> lstC)
    //{
    //    await Clients.All.SendAsync("ActualizaEstatus", lstC);
    //}

    //

    public async Task ActualizaEstatusCita(List<Citas> lstC)
    {
        if (lstC == null || lstC.Count == 0)
        {
            //throw new ArgumentException("La lista de citas no puede estar vacía");
        }

        try
        {
            await HubConnection.SendAsync("ReceiveUpdateStatus", lstC);
            RegistrarBitacora(null, "5, ActualizaEstatusCita, HubConnection");
        }
        catch (Exception ex)
        {
            RegistrarBitacora(ex, "ActualizaEstatusCita, HubConnection");
            // Manejo de errores (logear el error, por ejemplo)
            //throw new InvalidOperationException("Error al enviar el estatus de la cita", ex);
        }
    }


    async Task<bool> RegistrarBitacora(Exception ex, string encabezado)
    {
        try
        {
            var l = new List<string>();

            l.Add("----Error detectado -------" + encabezado);
            l.Add("Fecha: " + DateTime.Now.ToString());
            l.Add(ex != null && ex.Message != String.Empty && ex.Message != "" && ex.Message != null ? ex.Message : "No hay error" );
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