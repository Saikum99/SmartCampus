using Microsoft.AspNetCore.Mvc;
using Smart_Campus.Services.Interfaces;

namespace Smart_Campus.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationController(IApplicationServices applicationServices) : ControllerBase
    {
        private readonly IApplicationServices _applicationServices = applicationServices;
        [HttpPost("Login")]
        public async Task<object> Login(string Email, string password)
        {
            return await _applicationServices.Login(Email, password);
        }
        [HttpPost("ResetPassword")]
        public async Task<object> ResetPassword(string Email, string OldPassword, string NewPassword)
        {
            return await _applicationServices.ResetPassword(Email, OldPassword, NewPassword);
        }
        [HttpPost("ForgotPassword")]
        public async Task<object> ForgotPassword(string Email, string NewPassword)
        {
            return await _applicationServices.ForgotPassword(Email, NewPassword);
        }
    }
}
