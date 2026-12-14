using Application.Feature.Abstraction;
using Application.Feature.Design.Command;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using Contract.DTO.Definition.WorldDomain;
using Contract.Enum.WorldDomain;
using Domain.DomainException;
using Domain.WorldDomain;
using ResponseCode;
using System.Text.Json;

namespace Application.Feature.Design.Handler
{
    public class RunDefinitionPayload
    {
        public RunDefinitionDTO Run { get; set; } = new RunDefinitionDTO();
        public List<RunLevelDTO> Levels { get; set; } = new List<RunLevelDTO>();
    }

    public class ImportRunDefinitionHandler : IHandler<ImportRunDefinitionCommand>
    {
        #region Attributes
        private readonly IUnitOfWork uow;
        #endregion

        #region Properties
        #endregion

        public ImportRunDefinitionHandler(
            IUnitOfWork uow)
        {
            this.uow = uow;
        }

        #region Methods
        public async Task Handle(
            ImportRunDefinitionCommand command)
        {
            if (command.File == null || command.File.Length == 0)
                throw new BadRequest(
                    ApplicationCode.DesignHandlerCode.RunFilePayloadEmpty,
                    "The uploaded run definition file is null or empty.");

            RunDefinitionPayload? payload;
            try
            {
                using var stream = command.File.OpenReadStream();
                payload = await JsonSerializer.DeserializeAsync<RunDefinitionPayload>(
                    stream,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (JsonException ex)
            {
                throw new BadRequest(
                    ApplicationCode.DesignHandlerCode.RunFileInvalidJson,
                    $"Failed to deserialize JSON stream due to formatting errors: {ex.Message}");
            }

            if (payload?.Run == null || string.IsNullOrWhiteSpace(payload.Run.Id))
                throw new BadRequest(
                    ApplicationCode.DesignHandlerCode.RunFileSchemaParseFailed,
                    "The file is missing the 'Run' object or its 'Id'.");

            var runId = payload.Run.Id.Trim();
            ValidateLevels(payload.Levels);

            var roomRepository = uow.GetRepository<IRoomDefinitionRepository>();
            foreach (var roomId in payload.Levels.Select(x => x.RoomDefinitionID).Distinct())
            {
                var room = await roomRepository.GetByIdAsync(roomId);
                if (room == null || room.Type != RoomType.TeamSpace)
                    throw new BadRequest(
                        ApplicationCode.DesignHandlerCode.RunRoomInvalid,
                        $"Room '{roomId}' does not exist or is not a {nameof(RoomType.TeamSpace)} room.");
            }

            var runRepository = uow.GetRepository<IRunDefinitionRepository>();
            await uow.BeginTransactionAsync();

            if (await runRepository.GetByIdAsync(runId) == null)
                await runRepository.AddAsync(new RunDefinition(runId));

            await runRepository.ReplaceLevelsAsync(
                runId,
                payload.Levels
                    .DistinctBy(x => (x.LevelNumber, x.RoomDefinitionID))
                    .Select(x => new RunLevel(runId, x.LevelNumber, x.RoomDefinitionID))
                    .ToList());

            await uow.CommitAsync();
        }

        public static void ValidateLevels(
            IReadOnlyCollection<RunLevelDTO> levels)
        {
            // Levels 1..N, each with at least one room, no gaps
            var numbers = levels.Select(x => x.LevelNumber).Distinct().OrderBy(x => x).ToList();
            bool contiguous = numbers.Count > 0 && numbers.Select((n, i) => n == i + 1).All(ok => ok);

            if (!contiguous || levels.Any(x => string.IsNullOrWhiteSpace(x.RoomDefinitionID)))
                throw new BadRequest(
                    ApplicationCode.DesignHandlerCode.RunLevelsInvalid,
                    $"Run levels must be numbered 1..N with no gaps and name a room each; got [{string.Join(", ", numbers)}].");
        }
        #endregion
    }
}
