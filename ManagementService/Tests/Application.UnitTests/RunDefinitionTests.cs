using Application.Feature.Design.Handler;
using Contract.DTO.Definition.WorldDomain;
using Domain.DomainException;
using Xunit;

namespace ManagementUnitTests
{
    public class RunDefinitionTests
    {
        private static List<RunLevelDTO> Levels(params int[] numbers) =>
            numbers.Select(n => new RunLevelDTO { LevelNumber = n, RoomDefinitionID = $"room_{n}" }).ToList();

        [Fact]
        public void Levels_OneToN_WithSeveralRoomsOnALevel_AreValid()
        {
            ImportRunDefinitionHandler.ValidateLevels(Levels(1, 2, 2, 3));
        }

        [Theory]
        [InlineData(new int[0])]
        [InlineData(new[] { 1, 3 })]    // gap
        [InlineData(new[] { 2, 3 })]    // does not start at 1
        [InlineData(new[] { 0, 1, 2 })] // level 0
        public void Levels_WithGapsOrWrongStart_AreRejected(int[] numbers)
        {
            Assert.Throws<BadRequest>(() => ImportRunDefinitionHandler.ValidateLevels(Levels(numbers)));
        }
    }
}
