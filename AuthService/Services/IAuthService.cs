using AuthService.Common;
using AuthService.DTO;

public interface IAuthService
{
    Task<ApiResponse> Register(RegisterDto dto);
    Task<ApiResponse> Login(LoginDto dto);
}
