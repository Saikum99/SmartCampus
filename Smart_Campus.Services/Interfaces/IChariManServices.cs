
using Smart_Campus.Models.Admin;
using Smart_Campus.Utilis;

namespace Smart_Campus.Services.Interfaces
{
    public interface IChariManServices
    {
        Task<Status> UpdateChariman(UpdateChairman chairMan);
    }
}
