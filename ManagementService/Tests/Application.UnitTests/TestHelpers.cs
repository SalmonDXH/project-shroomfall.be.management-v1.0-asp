using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using Application.Interface.Utility;
using Application.Service.IdentityService;
using Contract.Enum.IdentityDomain;
using Domain.IdentityDomain;
using Moq;

namespace Application.UnitTests
{
    // Shared mocks: a unit of work that hands out mocked repositories
    public class Fixture
    {
        public Mock<IUnitOfWork> Uow { get; } = new();
        public Mock<IUserRepository> Users { get; } = new();
        public Mock<IPlayerReportRepository> Reports { get; } = new();
        public Mock<IUserTransactionRepository> Transactions { get; } = new();
        public Mock<ICurrencyBundleDefinitionRepository> Bundles { get; } = new();
        public Mock<ITokenGenerator> TokenGenerator { get; } = new();

        public Fixture()
        {
            Uow.Setup(u => u.GetRepository<IUserRepository>()).Returns(Users.Object);
            Uow.Setup(u => u.GetRepository<IPlayerReportRepository>()).Returns(Reports.Object);
            Uow.Setup(u => u.GetRepository<IUserTransactionRepository>()).Returns(Transactions.Object);
            Uow.Setup(u => u.GetRepository<ICurrencyBundleDefinitionRepository>()).Returns(Bundles.Object);
            TokenGenerator.Setup(t => t.GenerateAccessToken(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns(("access-token", DateTime.UtcNow.AddMinutes(15)));
            TokenGenerator.Setup(t => t.GenerateRefreshToken())
                .Returns(("refresh-token", DateTime.UtcNow.AddDays(7)));
        }

        public TokenService TokenService => new(TokenGenerator.Object);

        public static User NewUser(string id = "u1", string name = "Alice", string? email = "alice@mail.com", string? password = "Secret@123", string? googleId = null)
            => new(id, name, Role.Player, password == null ? null : Password.Create(password), email, googleId);
    }
}
