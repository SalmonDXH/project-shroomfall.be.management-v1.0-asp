using API.Helper;
using Application.Feature.Abstraction;
using Application.Feature.Payment.Command;
using Contract.DTO.Definition.MetaDomain;
using Contract.DTO.Feature.Payment.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        #region Attributes
        private readonly IDispatcher dispatcher;
        #endregion

        #region Properties
        #endregion

        public PaymentController(
            IDispatcher dispatcher)
        {
            this.dispatcher = dispatcher;
        }

        #region Methods
        [Authorize]
        [HttpGet("currency-bundles")]
        public async Task<ActionResult<List<CurrencyBundleDefinitionDTO>>> GetActiveCurrencyBundles()
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            var result = await dispatcher.Send<FetchActiveCurrencyBundleCommand, List<CurrencyBundleDefinitionDTO>>(
                new FetchActiveCurrencyBundleCommand(userId)
            );

            return Ok(result);
        }

        [Authorize]
        [HttpPost("currency-bundle/{id}/buy")]
        public async Task<ActionResult<CurrencyBundlePaymentDTO>> BuyCurrencyBundle(
            [FromRoute] string id)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            var result = await dispatcher.Send<BuyCurrencyBundleCommand, CurrencyBundlePaymentDTO>(
                new BuyCurrencyBundleCommand(userId, id)
            );

            return Ok(result);
        }

        // Called by payOS, not by players: the payload signature is the authentication.
        [AllowAnonymous]
        [HttpPost("webhook")]
        public async Task<IActionResult> HandlePaymentWebhook()
        {
            using var reader = new StreamReader(Request.Body);
            var rawBody = await reader.ReadToEndAsync();

            await dispatcher.Send<HandlePaymentWebhookCommand>(
                new HandlePaymentWebhookCommand(rawBody)
            );

            return Ok();
        }
        #endregion
    }
}