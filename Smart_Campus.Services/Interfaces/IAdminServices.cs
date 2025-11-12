using Smart_Campus.Models.Admin;

namespace Smart_Campus.Services.Interfaces
{
    public interface IAdminServices
    {
        Task<object> CreateChariman(ChairManDTO chairManDTO);
        Task<object> DeleteChariman(string id);
    }
}
