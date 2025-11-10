
using Smart_Campus.Utilis;

namespace Smart_Campus.Services.Interfaces
{
    public interface IApplicationServices
    {
        Task<Status> Login(string Email,string password);
        Task<Status> Logout();
    }
}
