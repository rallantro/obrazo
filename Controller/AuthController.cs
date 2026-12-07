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
        private readonly AppDbContext Context;

        public AuthController(AppDbContext context)
        {
            Context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await Context.Users.FirstOrDefaultAsync(x => x.Name == request.Name);

            if (user is null || !PasswordService.VerifyPassword(request.Password, user.PasswordHash))
                return Unauthorized(new { message = "Usuário ou senha inválidos." });

            return Ok(new
            {
                message = "Login bem-sucedido!",
                token = TokenService.GerarToken(user)
            });
        }
    }
}