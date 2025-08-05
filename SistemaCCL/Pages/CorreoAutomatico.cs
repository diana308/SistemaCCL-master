using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using CCL.BusinessEntities;
using CCL.BusinessLogic;

public class CorreoBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private Timer _timer;

    public CorreoBackgroundService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public override Task StartAsync(CancellationToken cancellationToken)
    {
        // Configura el temporizador para ejecutar la tarea todos los días a las 11:00 PM
        DateTime now = DateTime.Now;
        DateTime nextRunTime = new DateTime(now.Year, now.Month, now.Day, 21, 00, 0);
        if (now > nextRunTime)
        {
            nextRunTime = nextRunTime.AddDays(1);
        }
        //else
        //{
        //    Task.Delay(TimeSpan.FromMinutes(1), cancellationToken);
        //}
        var dueTime = nextRunTime - now;
        _timer = new Timer(DoWork, null, dueTime, TimeSpan.FromDays(1));

        return base.StartAsync(cancellationToken);
    }

    //protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    //{
    //    while (!stoppingToken.IsCancellationRequested)
    //    {
    //        DateTime now = DateTime.Now;

    //        // Verifica si es la hora exacta (11:00 PM)
    //        if (now.Hour == 23 && now.Minute == 0)
    //        {
    //            //agrega un día
    //            await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
    //            // Ejecuta la tarea
    //            await EnviarCorreo();
    //        }
    //        else
    //        {
    //            // Si no es la hora exacta, espera 1 minuto y vuelve a verificar
    //            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
    //        }
    //    }
    //}
    //public override Task StartAsync(CancellationToken cancellationToken)
    //{
    //    // Configura el temporizador para ejecutar la tarea todos los días a las 11:00 PM
    //    DateTime now = DateTime.Now;
    //    DateTime nextRunTime = new DateTime(now.Year, now.Month, now.Day, 14, 23, 0);
    //    if (now > nextRunTime)
    //    {
    //        nextRunTime = nextRunTime.AddDays(1);
    //    }
    //    var dueTime = nextRunTime - now;
    //    _timer = new Timer(DoWork, null, dueTime, TimeSpan.FromDays(1));

    //    return base.StartAsync(cancellationToken);
    //}


    //public override Task StartAsync(CancellationToken cancellationToken)
    //{
    //    // Configura el temporizador para ejecutar la tarea todos los días a las 11:00 PM
    //    DateTime now = DateTime.Now;
    //    DateTime nextRunTime = new DateTime(now.Year, now.Month, now.Day, 23, 0, 0);

    //    // Verifica si ya pasó la hora programada para hoy
    //    if (now > nextRunTime)
    //    {
    //        // Si ya pasó, programa la próxima ejecución para mañana a las 11:00 PM
    //        nextRunTime = nextRunTime.AddDays(1);
    //    }
    //    else /if (now.Hour == 14 && now.Minute > 48)/
    //    {
    //        // Si la hora actual es 11:xx PM, ajusta la próxima ejecución a 11:(xx+1) PM
    //        nextRunTime = nextRunTime.AddMinutes(1);
    //    }

    //    var dueTime = nextRunTime - now;
    //    _timer = new Timer(DoWork, null, dueTime, TimeSpan.FromDays(1));

    //    return base.StartAsync(cancellationToken);
    //}
    private void DoWork(object state)
    {
        Task.Run(async () => await EnviarCorreo());
    }


    private string ObtenerTelefono(string NumeroExpediente)
    {
        string sede = string.Empty;
        string[] Valores = NumeroExpediente.Split('/');

        if (Valores.Length > 0)
        {
            sede = Valores[2];
        }
        switch (sede)
        {
            case "LN":
                return "4776891877";
                break;
            case "GT":
                return "4736890201";
                break;
            case "IR":
                return "4626892335";
                break;
            case "CL":
                return "4616891263";
                break;
            case "PR":
                return "1234567890";
            default:
                return "0987654321";
                break;
        }

    }
    private async Task EnviarCorreo()
    {
        try
        {
            // Utiliza un ámbito para resolver el HttpClient
            using (var scope = _scopeFactory.CreateScope())
            {
                var httpClient = scope.ServiceProvider.GetRequiredService<HttpClient>();

                // Realiza la llamada HTTP para obtener datos
                HttpResponseMessage response = await httpClient.GetAsync("https://sistemaconciliaciongto.guanajuato.gob.mx/API.CCL/Solicitud/v1/GetConvenioNoPagadoHoy");

                if (response.IsSuccessStatusCode)
                {
                    // Lee el contenido de la respuesta como una lista de Solicitud
                    List<Solicitud> lstNoPagado = await response.Content.ReadFromJsonAsync<List<Solicitud>>();
                    if (lstNoPagado != null && lstNoPagado.Count > 0)
                    {
                        foreach (var nP in lstNoPagado)
                        {
                            if (nP.Ocupacion != null && nP.Ocupacion != string.Empty && nP.Ocupacion != "")
                            {
                                string telefono = string.Empty;
                                telefono = ObtenerTelefono(!string.IsNullOrEmpty(nP.NumeroExpediente) ? nP.NumeroExpediente : nP.NumeroExpediente);

                                CorreoBL CBL = new CorreoBL();

                                if (nP != null && nP.SedeCompetencia != null && nP.SedeCompetencia.SedeID > 0)
                                {
                                    switch (nP.SedeCompetencia.SedeID)
                                    {
                                        case 1:
                                            CBL.CorreoRemitente = "ccl.leon@guanajuato.gob.mx";
                                            CBL.PwdRemitente = "dkcbnbpmrmnhczbw";
                                            break;
                                        case 2:
                                            CBL.CorreoRemitente = "ccl.gto@guanajuato.gob.mx";
                                            CBL.PwdRemitente = "fubygefgkqulfguo";
                                            break;
                                        case 3:
                                            CBL.CorreoRemitente = "ccl.irapuato@guanajuato.gob.mx";
                                            CBL.PwdRemitente = "fedreyzpfpftnhwz";
                                            break;
                                        case 4:
                                            CBL.CorreoRemitente = "ccl.celaya@guanajuato.gob.mx";
                                            CBL.PwdRemitente = "gaacxeypvbjjuapi";
                                            break;
                                        case 5:
                                            CBL.CorreoRemitente = "dmolinama@guanajuato.gob.mx";
                                            CBL.PwdRemitente = "sfzrhfdouliraahv";
                                            break;
                                        default:
                                            CBL.CorreoRemitente = "";
                                            CBL.PwdRemitente = "";
                                            break;
                                    }
                                }

                                CBL.CorreoDestino = nP.Ocupacion;//"sagitario.corporation@gmail.com";
                                CBL.Asunto = "Seguimiento a pago de Convenio";//"Prueba: expediente: " + nP.NumeroExpediente+" | Patrón: " +nP.BreveNarracion + "| Correo: " + nP.Ocupacion;
                                CBL.Cuerpo = "A quien corresponda: <br>" +
                                              "Te recordamos que es muy importante, tanto para el trabajador como para el patrón, informarle a la Delegación Regional del Centro de Conciliación Laboral en el cual firmaste tu convenio, " +
                                              "<b>que se ha cumplido con lo pactado</b>, " +
                                              "porque al informarnos en tiempo y forma, se te otorgará un documento que brinda seguridad jurídica, por lo que al no tener conocimiento de esta situación, tu expediente <b>" + nP.NumeroExpediente + "</b> no tendrá este " +
                                              "documento de cumplimiento, lo cual implica que el convenio podrá ser ejecutado por medio de la vía judicial ante los Juzgados Laborales.<br>" +
                                              "Lo anterior con fundamento en los artículos 684-E fracción XIV, 939 segundo párrafo y 987 de la Ley Federal del Trabajo.<br><br>" +
                                              "<b>Por lo anterior se les invita a dar cumplimiento en tiempo y forma a su convenio laboral e informar de manera oportuna a la Delegación correspondiente.<br><br>" +
                                              "Si ya lo realizaste, haz caso omiso a este mensaje.<br><br>" +
                                              "Si tienes alguna duda comunícate al teléfono: " + telefono;
                                CBL.EnviarCorreo();
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"Error al obtener datos. Código: {response.StatusCode}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al enviar el correo: {ex.Message}");
        }
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        _timer?.Change(Timeout.Infinite, 0);
        return base.StopAsync(cancellationToken);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Implementa el método ExecuteAsync como se requiere en la clase base BackgroundService
        return Task.CompletedTask; // O puedes realizar tareas adicionales si es necesario
    }
}