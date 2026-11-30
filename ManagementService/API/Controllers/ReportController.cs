using API.Helper;
using Application.Feature.Abstraction;
using Application.Feature.Report.Command;
using Application.Feature.Report.Handler;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        #region Attributes
        private readonly IDispatcher dispatcher;
        #endregion

        #region Properties
        #endregion

        public ReportController(
            IDispatcher dispatcher)
        {
            this.dispatcher = dispatcher;
        }

        #region Methods
        [Authorize]
        [HttpPost]
        [RequestSizeLimit(CreatePlayerReportHandler.MaxImageBytes + 64 * 1024)]
        public async Task<ActionResult<long>> CreatePlayerReport(
            [FromForm] string description,
            [FromForm] string targetPlayerInstanceId,
            IFormFile image)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            using var buffer = new MemoryStream();
            await image.CopyToAsync(buffer);

            var reportId = await dispatcher.Send<CreatePlayerReportCommand, long>(
                new CreatePlayerReportCommand(userId, targetPlayerInstanceId, description, buffer.ToArray())
            );

            return Ok(reportId);
        }
        #endregion
    }
}