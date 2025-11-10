using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Smart_Campus.Models.Admin;
using Smart_Campus.Services.Interfaces;
using Smart_Campus.Utilis;
using System.Threading.Tasks;

namespace Smart_Campus.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChairManController(IChariManServices chariManServices) : ControllerBase
    {
        private readonly IChariManServices _chariManServices = chariManServices;
        [HttpPost]
        public async Task<Status> UpdateChairman(UpdateChairman chairman)
        {
            return await _chariManServices.UpdateChariman(chairman);
        }
    }
}
