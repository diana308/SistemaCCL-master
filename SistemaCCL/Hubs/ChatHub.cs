using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace SistemaCCL.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
        public async Task ActualizaEstatusCita()
        {
            await Clients.All.SendAsync("ActualizaEstatus");
        }
    }
}
