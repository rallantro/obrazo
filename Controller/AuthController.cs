using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using obrazo.Data;
using obrazo.DTO;
using obrazo.Services;

namespace obrazo.Controller
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ITokenService _tokenService;

        public AuthController(AppDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Name == request.Name);

            if (user is null || !PasswordService.VerifyPassword(request.Password, user.PasswordHash))
                return Unauthorized(new { message = "Usuário ou senha inválidos." });

            return Ok(new
            {
                message = "Login bem-sucedido!",
                token = _tokenService.GenerateToken(user)
            });
        }
    }
}