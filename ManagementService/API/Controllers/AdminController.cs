using API.Helper;
using Application.Feature.Abstraction;
using Application.Feature.Identity.Command;
using Application.Feature.Report.Command;
using Contract.DTO.Abstraction;
using Contract.DTO.Feature.Identity.Command;
using Contract.DTO.Feature.Identity.Response;
using Contract.Enum.IdentityDomain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(Role.Admin))]
    public class AdminController : ControllerBase
    {
        #region Attributes
        private readonly IDispatcher dispatcher;
        #endregion

        #region Properties
        #endregion

        public AdminController(
            IDispatcher dispatcher)
        {
            this.dispatcher = dispatcher;
        }

        #region Methods
        [HttpGet("users")]
        public async Task<ActionResult<PagedResponseDTO<UserSummaryDTO>>> GetUsers(
            [FromQuery] UserQueryDTO queries)
        {
            var result = await dispatcher.Send<FetchUsersCommand, PagedResponseDTO<UserSummaryDTO>>(
                new FetchUsersCommand(queries)
            );

            return Ok(result);
        }

        [HttpPut("users/{id}/role")]
        public async Task<IActionResult> UpdateUserRole(
            string id,
            [FromBody] UpdateUserRoleDTO dto)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send(
                new UpdateUserRoleCommand(userId, id, dto.Role)
            );

            return NoContent();
        }

        [HttpPut("users/{id}/status")]
        public async Task<IActionResult> UpdateUserStatus(
            string id,
            [FromBody] UpdateUserStatusDTO dto)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            // Same flow as the Discord moderation command: kicks the player and emails them
            await dispatcher.Send(
                new SetPlayerActiveCommand(id, dto.IsActive, $"admin {userId}", dto.Reason, userId)
            );

            return NoContent();
        }
        #endregion
    }
}
