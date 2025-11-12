using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Smart_Campus.Infrastructure.ApplicationDbContext;
using Smart_Campus.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace Smart_Campus.Services.Implementation
{
    public class ApplicationServices(IConfiguration config, AppDbContext appDbContext, UserManager<IdentityUser> userManager) : IApplicationServices
    {
        //private readonly SignInManager<IdentityUser> _signinManager = signinManager;
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly UserManager<IdentityUser> _userManager = userManager;
        private readonly IConfiguration _config = config;

        public async Task<object> Login(string Email, string password)
        {
            var userWithRole = await _appDbContext.Users.Where(u => u.Email == Email).Select(s => new
            {
                user = s,
                Roles = _appDbContext.UserRoles.Where(r => r.UserId == s.Id).Join(_appDbContext.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name).ToList(),
            }).FirstOrDefaultAsync();
            var res = await _userManager.CheckPasswordAsync(userWithRole.user, password);
            if (res)
            {
                var jwtSettings = _config.GetSection("JwtSettings");
                var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]));
                var creds = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

                var claims = new List<Claim>
                {
                    new Claim("UserId", userWithRole.user.Id ?? ""),
                    new Claim(JwtRegisteredClaimNames.Name, userWithRole.user.UserName ?? ""),
                    new Claim(JwtRegisteredClaimNames.Email, Email),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                };
                foreach (var role in userWithRole.Roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role ?? ""));
                }
                var token = new JwtSecurityToken(
                    issuer: jwtSettings["Issuer"],
                    audience: jwtSettings["Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiryMinutes"])),
                    signingCredentials: creds
                );
                return new
                {
                    StatusCode = Convert.ToInt32(HttpStatusCode.OK),
                    StatusMessage = "LogIn Successfull",
                    AccessToken = new JwtSecurityTokenHandler().WriteToken(token)
                };
            }
            return new
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest),
                StatusMessage = "Invalid credientials"
            };
        }

        public async Task<object> ResetPassword(string Email, string OldPassword, string NewPassword)
        {
            IdentityUser? user = await _userManager.FindByEmailAsync(Email);
            if (user is not null)
            {
                var res = await _userManager.ChangePasswordAsync(user, OldPassword, NewPassword);
                if (res.Succeeded)
                {
                    return new
                    {
                        StatusCode = Convert.ToInt32(HttpStatusCode.OK),
                        StatusMessage = "Password Reseted Successfully"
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
                StatusMessage = "User not found"
            };
        }
        public async Task<object> ForgotPassword(string Email,string NewPassword)
        {
            IdentityUser? user = await _userManager.FindByEmailAsync(Email);
            if (user is not null)
            {
                string Token =await _userManager.GeneratePasswordResetTokenAsync(user);
                var res = await _userManager.ResetPasswordAsync(user, Token, NewPassword);
                if (res.Succeeded)
                {
                    return new
                    {
                        StatusCode = Convert.ToInt32(HttpStatusCode.OK),
                        StatusMessage = "Password Reseted Successfully"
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
                StatusMessage = "User not found"
            };
        }
    }
}
