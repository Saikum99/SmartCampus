using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Smart_Campus.Domain;
using Smart_Campus.Infrastructure.ApplicationDbContext;
using Smart_Campus.Models.Admin;
using Smart_Campus.Services.Interfaces;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Net;

namespace Smart_Campus.Services.Implementation
{
    public class ChariManServices(AppDbContext appDbContext, UserManager<IdentityUser> userManager) : IChariManServices
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly UserManager<IdentityUser> _userManager = userManager;
        public async Task<object> UpdateChariman(string UserId, UpdateChairman chairMan)
        {
            var parameters = new[]
            {
                new SqlParameter("@UserId", UserId),
                new SqlParameter("@FirstName", chairMan.FirstName?? SqlString.Null),
                new SqlParameter("@LastName", chairMan.LastName ?? SqlString.Null),
                new SqlParameter("@Email", chairMan.Email ?? SqlString.Null),
                new SqlParameter("@PhoneNumber", chairMan.PhoneNumber ?? SqlString.Null),
                new SqlParameter("@CollegeName", chairMan.CollegeName ?? SqlString.Null),
                new SqlParameter("@Operation", "Update")
            };
            int effecedRows = await _appDbContext.Database.ExecuteSqlRawAsync("EXEC ChairmanServices @UserId,@FirstName,@LastName,@Email,@PhoneNumber,@CollegeName,@Operation", parameters);
            if (effecedRows > 0)
            {
                return new
                {
                    StatusCode = Convert.ToInt32(HttpStatusCode.OK),
                    StatusMessage = "Chairman Successfully updated",
                };
            }
            return new
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest),
                StatusMessage = "Something went wrong"
            };

        }
        public async Task<object> UpdateCharimanEF(string UserId, UpdateChairman chairMan)
        {
            IdentityUser? user = await _userManager.FindByIdAsync(UserId);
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
