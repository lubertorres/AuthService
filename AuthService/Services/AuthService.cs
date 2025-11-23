using AuthService.Common;
using AuthService.Data;
using AuthService.DTO;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthService.Services
{
    public class AuthService : IAuthService
    {
        private readonly AuthDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(AuthDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<ApiResponse> Register(RegisterDto dto)
        {
            try
            {
                await _context.Database.OpenConnectionAsync();

                using var cmd = _context.Database.GetDbConnection().CreateCommand();
                cmd.CommandText = "auth.sp_auth_registrar_usuario";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@Nombre", dto.Nombre));
                cmd.Parameters.Add(new SqlParameter("@Email", dto.Email));
                cmd.Parameters.Add(new SqlParameter("@PasswordHash", BCrypt.Net.BCrypt.HashPassword(dto.Password)));

                var result = await cmd.ExecuteScalarAsync();
                Console.WriteLine(result);

                string mensaje = result?.ToString() ?? "Error desconocido";

                if (!mensaje.Contains("correctamente"))
                    return ApiResponse.Error(mensaje, 1, 400);

                var token = GenerateToken(dto.Email);

                return ApiResponse.Ok(mensaje, new { token });
            }
            catch (Exception ex)
            {
                return ApiResponse.Error(ex.Message, 999, 500);
            }
            finally
            {
                await _context.Database.CloseConnectionAsync();
            }
        }

        public async Task<ApiResponse> Login(LoginDto dto)
        {
            try
            {
                await _context.Database.OpenConnectionAsync();

                using var cmd = _context.Database.GetDbConnection().CreateCommand();
                cmd.CommandText = "auth.sp_auth_login_usuario";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@email", dto.Email));

                using var reader = await cmd.ExecuteReaderAsync();

                if (!reader.Read())
                    return ApiResponse.Error("Usuario no encontrado.", 1, 404);

                string passwordHash = reader["passwordHash"].ToString();
                string mensaje = reader["mensaje"].ToString();

                if (mensaje != "OK")
                    return ApiResponse.Error(mensaje, 1, 400);

                if (!BCrypt.Net.BCrypt.Verify(dto.Password, passwordHash))
                    return ApiResponse.Error("Contraseña incorrecta.", 1, 400);

                var token = GenerateToken(dto.Email);

                return ApiResponse.Ok("Login exitoso", new { token });
            }
            catch (Exception ex)
            {
                return ApiResponse.Error(ex.Message, 999, 500);
            }
            finally
            {
                await _context.Database.CloseConnectionAsync();
            }
        }

        private string GenerateToken(string email)
        {
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Email, email),
            };

            var token = new JwtSecurityToken(
                expires: DateTime.UtcNow.AddHours(4),
                claims: claims,
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
