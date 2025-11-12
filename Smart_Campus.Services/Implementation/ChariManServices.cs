using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Smart_Campus.Domain;
using Smart_Campus.Infrastructure.ApplicationDbContext;
using Smart_Campus.Models.Admin;
using Smart_Campus.Services.Interfaces;
using System.Net;

namespace Smart_Campus.Services.Implementation
{
    public class ChariManServices(AppDbContext appDbContext, UserManager<IdentityUser> userManager) : IChariManServices
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly UserManager<IdentityUser> _userManager = userManager;
        public async Task<object> UpdateChariman(string Email, UpdateChairman chairMan)
        {
            IdentityUser? user = await _userManager.FindByEmailAsync(Email);
            if(user is not null)
            {
                user.PhoneNumber = chairMan.PhoneNumber;
                user.UserName = chairMan.FirstName + chairMan.LastName;
                user.Email = chairMan.Email;
                var res = await _userManager.UpdateAsync(user);
                if (res.Succeeded)
                {
                    ChairMan DBChairman = await _appDbContext.ChairMans.FirstAsync(s => s.UserId == user.Id);
                    DBChairman.FirstName = chairMan.FirstName ?? DBChairman.FirstName;
                    DBChairman.LastName = chairMan.LastName ?? DBChairman.LastName;
                    DBChairman.PhoneNumber = chairMan.PhoneNumber ?? DBChairman.PhoneNumber;
                    DBChairman.CollegeName = chairMan.CollegeName ?? DBChairman.CollegeName;
                    DBChairman.Email = chairMan.Email ?? DBChairman.Email;
                    _appDbContext.ChairMans.Update(DBChairman);
                    int status = await _appDbContext.SaveChangesAsync();
                    if (status > 0)
                    {
                        return new
                        {
                            StatusCode = Convert.ToInt32(HttpStatusCode.OK),
                            StatusMessage = "Chairman Successfully updated"
                        };
                    }
                };
                return new
                {
                    StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest),
                    StatusMessage = res.Errors?.Select(s => s.Description)?.FirstOrDefault()?.ToString()
                };
            }
            return new
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest),
                StatusMessage = "Chairman not found"
            };
        }
    }
}
