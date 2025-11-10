using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Smart_Campus.Services.Interfaces;
using Smart_Campus.Utilis;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace Smart_Campus.Services.Implementation
{
    public class ApplicationServices(IConfiguration config,SignInManager<IdentityUser> signinManager,UserManager<IdentityUser> userManager) : IApplicationServices
    {
        private readonly SignInManager<IdentityUser> _signinManager = signinManager;
        private readonly UserManager<IdentityUser> _userManager = userManager;
        private readonly IConfiguration _config = config;

        public async Task<Status> Login(string Email, string password)
        {
            var res = await _signinManager.PasswordSignInAsync(Email, password,false,false);
            if (res.Succeeded)
            {
                IdentityUser? user =await _userManager.FindByEmailAsync(Email);
                var role = await _userManager.GetRolesAsync(user);
                var jwtSettings = _config.GetSection("JwtSettings");
                var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]));
                var creds = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Email, Email),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(ClaimTypes.Role, role.FirstOrDefault())
                };
                var token = new JwtSecurityToken(
                    issuer: jwtSettings["Issuer"],
                    audience: jwtSettings["Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiryMinutes"])),
                    signingCredentials: creds
                );
                return new Status
                {
                    StatusCode = Convert.ToInt32(HttpStatusCode.OK),
                    StatusMessage = "Successfully LoginedIn",
                    AccessToken = new JwtSecurityTokenHandler().WriteToken(token)
                };
            }
            return new Status
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest),
                StatusMessage = "Invalid credientials"
            };
        }

        public async Task<Status> Logout()
        {
            await _signinManager.SignOutAsync();
            return new Status
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.OK),
                StatusMessage = "Logged out Successfully"
            };
        }
    }
}
