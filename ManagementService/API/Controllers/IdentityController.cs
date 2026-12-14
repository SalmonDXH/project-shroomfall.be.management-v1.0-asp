using API.Helper;
using Application.Feature.Abstraction;
using Application.Feature.Identity.Command;
using Contract.DTO.Feature.Identity.Command;
using Contract.DTO.Feature.Identity.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IdentityController : ControllerBase
    {
        #region Attributes
        private readonly IDispatcher dispatcher;
        #endregion

        #region Properties
        #endregion

        public IdentityController(
            IDispatcher dispatcher)
        {
            this.dispatcher = dispatcher;
        }

        #region Methods
        [AllowAnonymous]
        [HttpPost("google")]
        public async Task<IActionResult> GoogleAuth(
            [FromBody] GoogleAuthDTO dto)
        {
            var result = await dispatcher.Send<GoogleAuthCommand, TokenDTO>(
                new GoogleAuthCommand(dto)
            );

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterDTO dto)
        {
            var result = await dispatcher.Send<RegisterCommand, TokenDTO>(
                new RegisterCommand(dto)
            );

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDTO dto)
        {
            var result = await dispatcher.Send<LoginCommand, TokenDTO>(
                new LoginCommand(dto)
            );

            return Ok(result);
        }

        // Anonymous: the access token may already be expired; the refresh token identifies the user
        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken(
            [FromBody] RefreshTokenDTO dto)
        {
            var result = await dispatcher.Send<RefreshTokenCommand, TokenDTO>(
                new RefreshTokenCommand(dto)
            );

            return Ok(result);
        }

        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile(
            [FromBody] UpdateProfileDTO dto)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send<UpdateProfileCommand>(
                new UpdateProfileCommand(userId, dto)
            );

            return NoContent();
        }

        [Authorize]
        [HttpPut("password")]
        public async Task<IActionResult> ChangePassword(
            [FromBody] ChangePasswordDTO dto)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send<ChangePasswordCommand>(
                new ChangePasswordCommand(userId, dto)
            );

            return NoContent();
        }
        #endregion
    }
}
