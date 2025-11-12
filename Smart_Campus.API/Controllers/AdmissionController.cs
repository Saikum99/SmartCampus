using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_Campus.Models.AdmissionUsers;
using Smart_Campus.Services.Interfaces;
using System.Net;

namespace Smart_Campus.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "AdmissionUser")]
    public class AdmissionController(IAdmissionServices admissionServices) : ControllerBase
    {
        private readonly IAdmissionServices _admissionServices = admissionServices;
        
        [HttpPost("UpdateAdmissionUser")]
        public async Task<object> UpdateAdmissionUser(string Email, UpdateAdmissionUser chairman)
        {
            return await _admissionServices.UpdateAdmissionUser(Email, chairman);
        }
    }
}