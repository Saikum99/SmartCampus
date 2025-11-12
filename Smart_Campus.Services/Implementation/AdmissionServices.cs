using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Smart_Campus.Domain;
using Smart_Campus.Infrastructure.ApplicationDbContext;
using Smart_Campus.Models.AdmissionUsers;
using Smart_Campus.Services.Interfaces;
using System.Net;

namespace Smart_Campus.Services.Implementation
{
    public class AdmissionServices(AppDbContext appDbContext, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager) : IAdmissionServices
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly UserManager<IdentityUser> _userManager = userManager;
        private readonly RoleManager<IdentityRole> _roleManager = roleManager;
        public async Task<object> CreateAdmissionUser(AdmissionDTO admission)
        {
            IdentityUser user = new IdentityUser
            {
                UserName = admission.FirstName + admission.LastName,
                Email = admission.Email,
                PhoneNumber = admission.PhoneNumber,
            };
            var res = await _userManager.CreateAsync(user, admission.Password ?? "");
            if (res.Succeeded)
            {
                IdentityRole role = new IdentityRole
                {
                    Name = "AdmissionUser"
                };
                var RoleExists = await _roleManager.RoleExistsAsync(role.Name);
                if (!RoleExists)
                    await _roleManager.CreateAsync(role);
                await _userManager.AddToRoleAsync(user, "AdmissionUser");
                AdmissionUser admissionUser = new AdmissionUser
                {
                    UserId = user.Id,
                    FirstName = admission.FirstName,
                    LastName = admission.LastName,
                    CreatedOn = DateTime.UtcNow,
                    ChairManId = admission.ChairmanId
                };
                await _appDbContext.AdmissionUsers.AddAsync(admissionUser);
                int IsAdmissionUserSaved = await _appDbContext.SaveChangesAsync();
                if (IsAdmissionUserSaved > 0)
                    return new
                    {
                        StatusCode = Convert.ToInt32(HttpStatusCode.OK),
                        StatusMessage = "AdmissionUser Successfully created"
                    };
            }
            return new
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest),
                StatusMessage = res.Errors?.Select(s => s.Description)?.FirstOrDefault()?.ToString()
            };
        }

        public async Task<object> DeleteAdmissionUser(string id)
        {
            IdentityUser? user = await _userManager.FindByIdAsync(id);
            if (user is not null)
            {
                var res = await _userManager.DeleteAsync(user);
                if (res.Succeeded)
                {
                    await _userManager.RemoveFromRoleAsync(user, "AdmissionUser");
                    AdmissionUser admissionUser = await _appDbContext.AdmissionUsers.FirstAsync(c => c.UserId == id);
                    _appDbContext.AdmissionUsers.Remove(admissionUser);
                    int DeleteStatus = await _appDbContext.SaveChangesAsync();
                    if (DeleteStatus > 0)
                        return new
                        {
                            StatusCode = Convert.ToInt32(HttpStatusCode.OK),
                            StatusMessage = "AdmissionUser Successfully deleted"
                        };
                }
                return new
                {
                    StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest),
                    StatusMessage = res.Errors?.Select(s => s.Description)?.FirstOrDefault()?.ToString()
                };
            }
            return new
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest),
                StatusMessage = "AdmissionUser not found"
            };
        }

        public async Task<object> GetAllAdmissionUser(string chairmanId)
        {
            var res = await _appDbContext.AdmissionUsers.Where(u => u.ChairManId == chairmanId).Select(s => new
            {
                userId = s.UserId,
                firstName = s.FirstName,
                lastName = s.LastName,
                email = _appDbContext.Users.Where(i => i.Id == chairmanId).Select(s => s.Email),
                phoneNumber = _appDbContext.Users.Where(i => i.Id == chairmanId).Select(s => s.PhoneNumber),
                createdOn = s.CreatedOn
            }).ToListAsync();
            return new 
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.OK),
                StatusMessage = "AdmissionUser Successfully deleted",
                Data = res
            };
        }

        public async Task<object> UpdateAdmissionUser(string Email, UpdateAdmissionUser admissionUser)
        {
            IdentityUser? user = await _userManager.FindByEmailAsync(Email);
            if (user is not null)
            {
                user.PhoneNumber = admissionUser.PhoneNumber;
                user.UserName = admissionUser.FirstName + admissionUser.LastName;
                user.Email = admissionUser.Email;
                var res = await _userManager.UpdateAsync(user);
                if (res.Succeeded)
                {
                    ChairMan DBChairman = await _appDbContext.ChairMans.FirstAsync(s => s.UserId == user.Id);
                    DBChairman.FirstName = admissionUser.FirstName ?? DBChairman.FirstName;
                    DBChairman.LastName = admissionUser.LastName ?? DBChairman.LastName;
                    DBChairman.PhoneNumber = admissionUser.PhoneNumber ?? DBChairman.PhoneNumber;
                    DBChairman.Email = admissionUser.Email ?? DBChairman.Email;
                    _appDbContext.ChairMans.Update(DBChairman);
                    int status = await _appDbContext.SaveChangesAsync();
                    if (status > 0)
                    {
                        return new
                        {
                            StatusCode = Convert.ToInt32(HttpStatusCode.OK),
                            StatusMessage = "AdmissionUser Successfully updated"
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
                StatusMessage = "AdmissionUser not found"
            };
        }
    }
}
