using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PracticeWebApi.Interfaces.IManagers;
using PracticeWebApi.Interfaces.IServices;
using Dto = PracticeWebApi.Models.DTOs;
namespace PracticeWebApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _config;
        private readonly IEmployeeManager _manager;
        public AuthService(IConfiguration config, IEmployeeManager manager)
        {
            _config = config;
            _manager = manager;
        }
        public async Task<Dto.AuthenticationResponseDto> ValidateUserAsync(string email, string password) => await _manager.ValidateUserAsync(email, password);

        public async Task<(bool Success, string Message)> RegisterAsync(Dto.RegisterDto registerDto)
        {

            var result = await _manager.RegisterAsync(registerDto);
            if (!result)
                return (false, "Registration failed. Email may already exist.");
            return (true, "Registration successful.");

        }
        public async Task<string> GenerateJwtToken(string email, int userId)
        {
            var claims = new[]

                {
                    new Claim(JwtRegisteredClaimNames.Sub,email),
                    new Claim("UserId",userId.ToString()),
                    new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
                };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                        issuer: _config["Jwt:Issuer"],
                        audience: _config["Jwt:Audience"],
                        claims: claims,
                        expires: DateTime.UtcNow.AddHours(1),
                        signingCredentials: creds
                    );
            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
