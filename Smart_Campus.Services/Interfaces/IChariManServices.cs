using Smart_Campus.Models.Admin;

namespace Smart_Campus.Services.Interfaces
{
    public interface IChariManServices
    {
        Task<object> UpdateChariman(string UserId, UpdateChairman chairMan);
        Task<object> UpdateCharimanEF(string UserId, UpdateChairman chairMan);
    }
}
