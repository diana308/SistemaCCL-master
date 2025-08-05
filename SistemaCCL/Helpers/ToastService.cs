using Radzen;
using System;
using System.Threading.Tasks;

public class ToastService
{
    private readonly NotificationService _notificationService;

    public ToastService(NotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public void Show(NotificationSeverity severity, string message)
    {
        // Mostrar la notificación
        _notificationService.Notify(new NotificationMessage
        {
            Severity = severity,
            Summary = message,
            Duration = 5000 // Se cierra automáticamente después de 5 segundos
        });
    }
}
//using MatBlazor;
//using System;
//using System.Collections.Concurrent;
//using System.Threading.Tasks;

//public class ToastService
//{
//    private readonly IMatToaster _toaster;
//    private readonly ConcurrentDictionary<Guid, MatToast> _toasts = new();

//    public ToastService(IMatToaster toaster)
//    {
//        _toaster = toaster;
//    }

//    public void Show(NotificationSeverity type, string message)
//    {
//        // Crear un identificador único para el toast
//        var toastId = Guid.NewGuid();

//        // Agregar el toast al toaster y almacenar el identificador
//        var toast = _toaster.Add(message, type);

//        // Guardar el identificador en el diccionario para su eliminación posterior
//        _toasts.TryAdd(toastId, toast);

//        // Programar eliminación segura después de 5 segundos
//        Task.Delay(5000).ContinueWith(_ => SafeRemoveToast(toastId));
//    }

//    private void SafeRemoveToast(Guid toastId)
//    {
//        if (_toasts.TryRemove(toastId, out var toast) && toast != null)
//        {
//            _toaster.Remove(toast);
//        }
//    }
//}
