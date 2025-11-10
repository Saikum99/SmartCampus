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
    public class AdminServices(AppDbContext appDbContext, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager) : IAdminServices
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly UserManager<IdentityUser> _userManager = userManager;
        private readonly RoleManager<IdentityRole> _roleManager = roleManager;
        public async Task<Status> CreateChariman(ChairManDTO chairManDTO)
        {
            IdentityUser user = new IdentityUser
            {
                UserName = chairManDTO.Email,
                Email = chairManDTO.Email,
                PhoneNumber = chairManDTO.PhoneNumber,
            };
            var res = await _userManager.CreateAsync(user, chairManDTO.Password);
            if (res.Succeeded)
            {
                IdentityRole role = new IdentityRole
                {
                    Name = "Chairman"
                };
                var RoleExists = await _roleManager.RoleExistsAsync(role.Name);
                if (!RoleExists)
                    await _roleManager.CreateAsync(role);
                await _userManager.AddToRoleAsync(user, "Chairman");
                ChairMan chairMan = new ChairMan
                {
                    UserId = user.Id,
                    FirstName = chairManDTO.FirstName,
                    LastName = chairManDTO.LastName,
                    Email = chairManDTO.Email,
                    PhoneNumber = chairManDTO.PhoneNumber,
                    CollegeName = chairManDTO.CollegeName,
                    CreatedOn = DateTime.UtcNow
                };
                await _appDbContext.ChairMans.AddAsync(chairMan);
                int IsCharimanSaved = await _appDbContext.SaveChangesAsync();
                if(IsCharimanSaved > 0)
                return new Status
                {
                    StatusCode = Convert.ToInt32(HttpStatusCode.OK),
                    StatusMessage = "Chairman Successfully created"
                };
            }                                                   
            return new Status
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest),
                StatusMessage = res.Errors?.Select(s => s.Description)?.FirstOrDefault()?.ToString()
            };
        }

        public  async Task<Status> DeleteChariman(string id)
        {
            IdentityUser? user = await _userManager.FindByIdAsync(id);
            if(user is not null)
            {
                var res = await _userManager.DeleteAsync(user);
                if (res.Succeeded)
                {
                    await _userManager.RemoveFromRoleAsync(user, "Chairman");
                    ChairMan chairMan = await _appDbContext.ChairMans.FirstAsync(c => c.UserId == id);
                    _appDbContext.ChairMans.Remove(chairMan);
                    int DeleteStatus = await _appDbContext.SaveChangesAsync();
                    if (DeleteStatus > 0)
                        return new Status
                        {
                            StatusCode = Convert.ToInt32(HttpStatusCode.OK),
                            StatusMessage = "Chairman Successfully deleted"
                        };
                }
                return new Status
                {
                    StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest),
                    StatusMessage = res.Errors?.Select(s => s.Description)?.FirstOrDefault()?.ToString()
                };
            }
            return new Status
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest),
                StatusMessage = "Chairman not found"
            };
        }
    }
}
