using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Smart_Campus.Domain;
using Smart_Campus.Infrastructure.ApplicationDbContext;
using Smart_Campus.Models.Admin;
using Smart_Campus.Services.Interfaces;
using Smart_Campus.Utilis;
using System.Net;

namespace Smart_Campus.Services.Implementation
{
    public class ChariManServices(AppDbContext appDbContext, UserManager<IdentityUser> userManager) : IChariManServices
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly UserManager<IdentityUser> _userManager = userManager;
        public async Task<Status> UpdateChariman(UpdateChairman chairMan)
        {
            IdentityUser? user = await _userManager.FindByEmailAsync(chairMan.Email);
            if(user is not null)
            {
                user.PhoneNumber = chairMan.PhoneNumber;
                var res = await _userManager.UpdateAsync(user);
                if (res.Succeeded)
                {
                    ChairMan DBChairman = await _appDbContext.ChairMans.FirstAsync(s => s.UserId == user.Id);
                    DBChairman.FirstName = chairMan.FirstName;
                    DBChairman.LastName = chairMan.LastName;
                    DBChairman.PhoneNumber = chairMan.PhoneNumber;
                    DBChairman.CollegeName = chairMan.CollegeName;
                    _appDbContext.ChairMans.Update(DBChairman);
                    int status = await _appDbContext.SaveChangesAsync();
                    if (status > 0)
                    {
                        return new Status
                        {
                            StatusCode = Convert.ToInt32(HttpStatusCode.OK),
                            StatusMessage = "Chairman Successfully updated"
                        };
                    }
                };
                return new Status
                {
                    StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest),
                    StatusMessage = res.Errors?.Select(s => s.Description)?.FirstOrDefault()?.ToString()
                };
            }
            return new Status
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest),
                StatusMessage = "User not found"
            };
        }
    }
}
