using System.Data;
using System.Security.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using obrazo.Data;
using obrazo.DTO;
using obrazo.Models.Entities;
using obrazo.Services;
using obrazo.Services.Interfaces;

namespace obrazo.Controller
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Get()
        {
            var UserIdClaim = User.FindFirst("userID")?.Value;
            if (!int.TryParse(UserIdClaim, out int intID))
                return Unauthorized("O ID deve ser um número inteiro.");

            User user;
            try
            {
                user = await _userService.GetById(intID);
            }
            catch (KeyNotFoundException argument)
            {
                return Problem(
                    detail: argument.Message,
                    statusCode: StatusCodes.Status404NotFound
                );
            }
            return Ok(user.Name);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] RegisterRequest registerRequest)
        {
            User user;
            try
            {
                user = await _userService.Create(registerRequest);
            }
            catch (DuplicateNameException argument)
            {
                return Problem(
                    detail: argument.Message,
                    statusCode: StatusCodes.Status409Conflict
                );
            }
            catch (ArgumentException argument)
            {
                return Problem(
                    detail: argument.Message,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }
            return StatusCode(201, new { id = user.Id, name = user.Name });
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] ChangePasswordRequest changePasswordRequest)
        {
            var UserIdClaim = User.FindFirst("userID")?.Value;
            if (!int.TryParse(UserIdClaim, out int intID))
                return Unauthorized("O ID deve ser um número inteiro.");
            try
            {
                await _userService.ChangePassword(intID, changePasswordRequest);
            }
            catch (KeyNotFoundException argument)
            {
                return Problem(
                    detail: argument.Message,
                    statusCode: StatusCodes.Status404NotFound
                );
            }
            catch (InvalidCredentialException argument)
            {
                return Problem(
                    detail: argument.Message,
                    statusCode: StatusCodes.Status401Unauthorized
                );
            }
            catch (ArgumentException argument)
            {
                return Problem(
                    detail: argument.Message,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            return StatusCode(200, new { detail = "Senha alterada com sucesso!" });
        }

        [Authorize]
        [HttpDelete]
        public async Task<IActionResult> Delete()
        {
            var userIdClaim = User.FindFirst("userID")?.Value;
            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized("O ID deve ser um número inteiro.");
            try
            {
                await _userService.Delete(userId);
            }
            catch (KeyNotFoundException arg)
            {
                return Problem(
                    detail: arg.Message,
                    statusCode: StatusCodes.Status404NotFound
                );
            }
            catch (UnauthorizedAccessException arg)
            {
                return Problem(
                    detail: arg.Message,
                    statusCode: StatusCodes.Status403Forbidden
                );
            }
            return NoContent();
        }
    }
}