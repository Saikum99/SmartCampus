
using Smart_Campus.Models.Admin;
using Smart_Campus.Utilis;

namespace Smart_Campus.Services.Interfaces
{
    public interface IAdminServices
    {
        Task<Status> CreateChariman(ChairManDTO chairManDTO);
        Task<Status> DeleteChariman(string id);
    }
}
