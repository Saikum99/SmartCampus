using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_Campus.Models.Admin;
using Smart_Campus.Services.Interfaces;
using System.Net;

namespace Smart_Campus.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="Admin")]
    public class AdminController(IAdminServices adminServices) : ControllerBase
    {
        private readonly IAdminServices _adminServices = adminServices;
        [HttpPost("CreateChariman")]
        public async Task<object> CreateChairman(ChairManDTO chairManDTO)
        {
            if (ModelState.IsValid)
            {
                return await _adminServices.CreateChariman(chairManDTO);
            }
            return new
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest),
                StatusMessage = "Please provide all the required fields"
            };
        }
        [HttpPost("DeleteChariman")]
        public async Task<object> DeleteChariman(string Id)
        {
            if (Id is not null)
            {
                return await _adminServices.DeleteChariman(Id);
            }
            return new
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest),
                StatusMessage = "Please provide Id to delete"
            };
        }
    }
}
