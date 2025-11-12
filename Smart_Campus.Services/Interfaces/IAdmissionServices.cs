using Smart_Campus.Models.AdmissionUsers;

namespace Smart_Campus.Services.Interfaces
{
    public interface IAdmissionServices
    {
        Task<object> CreateAdmissionUser(AdmissionDTO admission);
        Task<object> UpdateAdmissionUser(string Email, UpdateAdmissionUser admissionUser);
        Task<object> DeleteAdmissionUser(string id);
        Task<object> GetAllAdmissionUser(string chairmanId);
    }
}
