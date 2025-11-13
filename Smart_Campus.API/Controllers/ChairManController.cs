using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_Campus.Models.Admin;
using Smart_Campus.Models.AdmissionUsers;
using Smart_Campus.Services.Interfaces;
using System.Net;

namespace Smart_Campus.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Chairman")]
    public class ChairManController(IChariManServices chariManServices, IAdmissionServices admissionServices) : ControllerBase
    {
        private readonly IChariManServices _chariManServices = chariManServices;
        private readonly IAdmissionServices _admissionServices = admissionServices;
        [HttpPost("UpdateChairman")]
        public async Task<object> UpdateChairman(string UserId, UpdateChairman chairman)
        {
            return await _chariManServices.UpdateChariman(UserId, chairman);
        }
        [HttpPost("UpdateChairmanEF")]
        public async Task<object> UpdateChairmanEF(string UserId, UpdateChairman chairman)
        {
            return await _chariManServices.UpdateCharimanEF(UserId, chairman);
        }
        [HttpPost("CreateAdmissionUser")]
        public async Task<object> CreateAdmissionUser(AdmissionDTO chairman)
        {
            if (ModelState.IsValid)
            {
                return await _admissionServices.CreateAdmissionUser(chairman);
            }
            return new
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest),
                StatusMessage = "Please provide all the required fields"
            };
        }

        [HttpPost("DeleteAdmissionUser")]
        public async Task<object> DeleteAdmissionUser(string Id)
        {
            return await _admissionServices.DeleteAdmissionUser(Id);
        }
        [HttpPost("GetAllAdmissionUser")]
        public async Task<object> GetAllAdmissionUser(string ChairManId)
        {
            return await _admissionServices.GetAllAdmissionUser(ChairManId);
        }
    }
}
