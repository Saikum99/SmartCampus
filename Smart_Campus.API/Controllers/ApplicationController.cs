using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Smart_Campus.Services.Interfaces;
using Smart_Campus.Utilis;

namespace Smart_Campus.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationController(IApplicationServices applicationServices) : ControllerBase
    {
        private readonly IApplicationServices _applicationServices = applicationServices;
        [HttpPost]
        public async Task<Status> Login(string Email, string password)
        {
            return await _applicationServices.Login(Email, password);
        }
    }
}
