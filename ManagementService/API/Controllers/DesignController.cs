using API.Helper;
using Application.Feature.Abstraction;
using Application.Feature.Design.Command;
using Contract.DTO.Abstraction;
using Contract.DTO.Definition.EntityDomain.Component;
using Contract.DTO.Definition.LocalizationDomain;
using Contract.DTO.Definition.MetaDomain;
using Contract.DTO.Definition.WorldDomain;
using Contract.DTO.Feature.Design.Command;
using Contract.Enum.IdentityDomain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignController : ControllerBase
    {
        #region Attributes
        private readonly IDispatcher dispatcher;
        #endregion

        #region Properties
        #endregion

        public DesignController(
            IDispatcher dispatcher)
        {
            this.dispatcher = dispatcher;
        }

        #region Methods
        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin) + "," + nameof(Role.GameMaster))]
        [HttpGet("currency-bundles")]
        public async Task<ActionResult<List<CurrencyBundleDefinitionDTO>>> GetAllCurrencyBundles()
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            var result = await dispatcher.Send<FetchCurrencyBundleDefinitionCommand, List<CurrencyBundleDefinitionDTO>>(
                new FetchCurrencyBundleDefinitionCommand(userId)
            );

            return Ok(result);
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin))]
        [HttpPost("currency-bundle")]
        public async Task<IActionResult> CreateCurrencyBundle(
            [FromBody] UpsertCurrencyBundleDefinitionDTO dto)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send<CreateCurrencyBundleDefinitionCommand>(
                new CreateCurrencyBundleDefinitionCommand(userId, dto)
            );

            return Ok();
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin))]
        [HttpPut("currency-bundle/{id}")]
        public async Task<IActionResult> UpdateCurrencyBundle(
            [FromRoute] string id,
            [FromBody] UpsertCurrencyBundleDefinitionDTO dto)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send<UpdateCurrencyBundleDefinitionCommand>(
                new UpdateCurrencyBundleDefinitionCommand(userId, id, dto)
            );

            return Ok();
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin))]
        [HttpDelete("currency-bundle/{id}")]
        public async Task<IActionResult> DeleteCurrencyBundle(
            [FromRoute] string id)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send<DeleteCurrencyBundleDefinitionCommand>(
                new DeleteCurrencyBundleDefinitionCommand(userId, id)
            );

            return Ok();
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin) + "," + nameof(Role.GameMaster))]
        [HttpGet("effects")]
        public async Task<ActionResult<PagedResponseDTO<EffectDefinitionDTO>>> GetAllEffects(
            [FromQuery] EffectDefinitionQueryDTO queries)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            var result = await dispatcher.Send<FetchEffectDefinitionCommand, PagedResponseDTO<EffectDefinitionDTO>>(
                new FetchEffectDefinitionCommand(userId, queries)
            );

            return Ok(result);
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin) + "," + nameof(Role.GameMaster))]
        [HttpGet("entities")]
        public async Task<ActionResult<PagedResponseDTO<EntityDefinitionDTO>>> GetAllEntities(
            [FromQuery] EntityDefinitionQueryDTO queries)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            var result = await dispatcher.Send<FetchEntityDefinitionCommand, PagedResponseDTO<EntityDefinitionDTO>>(
                new FetchEntityDefinitionCommand(userId, queries)
            );

            return Ok(result);
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin) + "," + nameof(Role.GameMaster))]
        [HttpGet("entities/{id}")]
        public async Task<ActionResult<EffectDefinitionDTO>> GetEntityDefinitionDetail(
            [FromRoute] string id)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            var result = await dispatcher.Send<FetchEntityDefinitionDetailCommand, EntityDefinitionDTO?>(
                new FetchEntityDefinitionDetailCommand(userId, id)
            );

            return Ok(result);
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin) + "," + nameof(Role.GameMaster))]
        [HttpGet("items")]
        public async Task<ActionResult<PagedResponseDTO<ItemDefinitionDTO>>> GetAllItems(
            [FromQuery] ItemDefinitionQueryDTO queries)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            var result = await dispatcher.Send<FetchItemDefinitionCommand, PagedResponseDTO<ItemDefinitionDTO>>(
                new FetchItemDefinitionCommand(userId, queries)
            );

            return Ok(result);
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin) + "," + nameof(Role.GameMaster))]
        [HttpGet("locales")]
        public async Task<ActionResult<List<LocaleDTO>>> GetAllLocales()
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            var result = await dispatcher.Send<FetchLocaleCommand, List<LocaleDTO>>(
                new FetchLocaleCommand(userId)
            );

            return Ok(result);
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin) + "," + nameof(Role.GameMaster))]
        [HttpGet("localization-entries")]
        public async Task<ActionResult<PagedResponseDTO<LocalizationEntryDTO>>> GetLocalizationEntries(
            [FromQuery] LocalizationEntryQueryDTO queries)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            var result = await dispatcher.Send<FetchLocalizationEntryCommand, PagedResponseDTO<LocalizationEntryDTO>>(
                new FetchLocalizationEntryCommand(userId, queries)
            );

            return Ok(result);
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin) + "," + nameof(Role.GameMaster))]
        [HttpGet("rooms")]
        public async Task<ActionResult<PagedResponseDTO<RoomDefinitionDTO>>> GetAllRooms(
            [FromQuery] RoomDefinitionQueryDTO queries)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            var result = await dispatcher.Send<FetchRoomDefinitionCommand, PagedResponseDTO<RoomDefinitionDTO>>(
                new FetchRoomDefinitionCommand(userId, queries)
            );

            return Ok(result);
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin) + "," + nameof(Role.GameMaster))]
        [HttpGet("runs")]
        public async Task<ActionResult<PagedResponseDTO<RunDefinitionDetailDTO>>> GetAllRuns(
            [FromQuery] RunDefinitionQueryDTO queries)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            var result = await dispatcher.Send<FetchRunDefinitionCommand, PagedResponseDTO<RunDefinitionDetailDTO>>(
                new FetchRunDefinitionCommand(userId, queries)
            );

            return Ok(result);
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin))]
        [HttpPost("effect-definition/upload")]
        public async Task<IActionResult> ImportEffectDefinitions(
            IFormFile file)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send<ImportEffectDefinitionCommand>(
                new ImportEffectDefinitionCommand(file)
            );

            return Ok();
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin))]
        [HttpPost("entity-definition/upload")]
        public async Task<IActionResult> ImportEntityDefinitions(
            IFormFile file)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send<ImportEntityDefinitionCommand>(
                new ImportEntityDefinitionCommand(file)
            );

            return Ok();
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin))]
        [HttpPost("item-definition/upload")]
        public async Task<IActionResult> ImportItemDefinitions(
            IFormFile file)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send<ImportItemDefinitionCommand>(
                new ImportItemDefinitionCommand(file)
            );

            return Ok();
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin))]
        [HttpPost("room-definition/upload")]
        public async Task<IActionResult> ImportRoomDefinition(
            IFormFile file)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send<ImportRoomDefinitionCommand>(
                new ImportRoomDefinitionCommand(file)
            );

            return Ok();
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin))]
        [HttpPost("run-definition/upload")]
        public async Task<IActionResult> ImportRunDefinition(
            IFormFile file)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send<ImportRunDefinitionCommand>(
                new ImportRunDefinitionCommand(file)
            );

            return Ok();
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin))]
        [HttpPost("localization-entry/{localeCode}/upload")]
        public async Task<IActionResult> ImportLocalizationEntries(
            [FromRoute] string localeCode,
            IFormFile file)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send<ImportLocalizationEntryCommand>(
                new ImportLocalizationEntryCommand(localeCode, file)
            );

            return Ok();
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin))]
        [HttpPost("definition")]
        public async Task<IActionResult> UpdateDefinition(
            [FromBody] UpdateDefinitionDTO dto)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send<UpdateDefinitionCommand>(
                new UpdateDefinitionCommand(userId, dto)
            );

            return Ok();
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin))]
        [HttpPost("localization-entry")]
        public async Task<IActionResult> UpdateLocalizationEntry(
            [FromBody] LocalizationEntryDTO updates)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send<UpdateLocalizationEntryCommand>(
                new UpdateLocalizationEntryCommand(userId, updates)
            );

            return Ok();
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin))]
        [HttpPost("effect-definition")]
        public async Task<IActionResult> UpsertEffectDefinition(
            [FromBody] EffectDefinitionDTO dto)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send<UpsertEffectDefinitionCommand>(
                new UpsertEffectDefinitionCommand(userId, dto)
            );

            return Ok();
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin))]
        [HttpPost("entity-definition")]
        public async Task<IActionResult> UpsertEntityDefinition(
            [FromBody] EntityDefinitionDTO dto)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send<UpsertEntityDefinitionCommand>(
                new UpsertEntityDefinitionCommand(userId, dto)
            );

            return Ok();
        }

        [Authorize(Roles = nameof(Role.Designer) + "," + nameof(Role.Admin))]
        [HttpPost("item-definition")]
        public async Task<IActionResult> UpsertItemDefinition(
            [FromBody] ItemDefinitionDTO dto)
        {
            var (userId, googleId, role) = ClaimReader.GetIdentity(User);

            await dispatcher.Send<UpsertItemDefinitionCommand>(
                new UpsertItemDefinitionCommand(userId, dto)
            );

            return Ok();
        }
        #endregion
    }
}