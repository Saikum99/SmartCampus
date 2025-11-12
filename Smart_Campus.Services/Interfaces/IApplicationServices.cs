
namespace Smart_Campus.Services.Interfaces
{
    public interface IApplicationServices
    {
        Task<object> Login(string Email,string password);
        Task<object> ResetPassword(string Email, string OldPassword, string NewPassword);
        Task<object> ForgotPassword(string Email, string NewPassword);
    }
}
