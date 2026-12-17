using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SalesRepresentative.Api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SalesRepresentative.Api.Controllers.Auth
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        // Stable user IDs for persistence context
        private const string AdminId = "admin-fixed-id-001";
        private const string UserId = "user-fixed-id-002";

        private static readonly Dictionary<string, (string Password, string Name, string UserId)> _users = new()
    {
        { "heitor.loureiro@consulting-for.edenred.com", ("admin123", "Administrador", AdminId) },
        { "user@ticket.com", ("user123", "Usuário Teste", UserId) }
    };

        private static readonly Dictionary<string, string> _confirmationCodes = new();

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (_users.TryGetValue(request.Email, out var user) && user.Password == request.Password)
            {
                var token = GenerateJwtToken(request.Email, user.Name, user.UserId);
                return Ok(
                        new { 
                            token, 
                            name = user.Name,
                            email = request.Email,
                            userId = user.UserId 
                        });
            }

            return Unauthorized("E-mail ou senha inválidos.");
        }

        [HttpPost("forgot-password")]
        public IActionResult ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            if (!_users.ContainsKey(request.Email))
                return BadRequest("Usuário não encontrado.");

            // Simulate sending an email with a code
            var code = new Random().Next(100000, 999999).ToString();
            _confirmationCodes[request.Email] = code;

            Console.WriteLine($"[EMAIL MOCK] Para: {request.Email} - Seu código é: {code}");

            return Ok("Código de recuperação enviado para o seu e-mail.");
        }

        [HttpPost("confirm-code")]
        public IActionResult ConfirmCode([FromBody] ConfirmCodeRequest request)
        {
            if (_confirmationCodes.TryGetValue(request.Email, out var code) && code == request.Code)
            {
                return Ok("Código verificado com sucesso.");
            }

            return BadRequest("Código inválido ou expirado.");
        }

        [HttpPost("reset-password")]
        public IActionResult ResetPassword([FromBody] ResetPasswordRequest request)
        {
            if (_confirmationCodes.TryGetValue(request.Email, out var code) && code == request.Code)
            {
                if (_users.TryGetValue(request.Email, out var user))
                {
                    _users[request.Email] = (request.NewPassword, user.Name, user.UserId);
                    _confirmationCodes.Remove(request.Email);
                    return Ok("Senha alterada com sucesso.");
                }
            }

            return BadRequest("Falha ao redefinir senha.");
        }

        private string GenerateJwtToken(string email, string name, string userId)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"] ?? "MinhaChaveSuperSecretaDePeloMenos32Caracteres!";
            var key = Encoding.ASCII.GetBytes(secretKey);

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Name, name),
                new Claim("userId", userId)
            }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key), 
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
