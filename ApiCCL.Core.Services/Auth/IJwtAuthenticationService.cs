using System.Threading.Tasks;
namespace ApiCCL.Core.Services.Auth
{
    public interface IJwtAuthenticationService
    {
       Task<string> Authenticate(string username, string password);
        string IsAuthenticated(string username);
    }
}
