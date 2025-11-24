using Dto = PracticeWebApi.Models.DTOs;
namespace PracticeWebApi.Interfaces.IServices
{
    public interface IAuthService
    {
        Task<Dto.AuthenticationResponseDto> ValidateUserAsync(string email, string password);
        Task<(bool Success,string Message)> RegisterAsync(Dto.RegisterDto registerDto);

        Task<string> GenerateJwtToken(string email, int userId);
    }
}
