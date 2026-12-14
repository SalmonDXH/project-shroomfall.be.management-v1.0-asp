using Application.Feature.Identity.Command;
using Application.Feature.Identity.Handler;
using Contract.DTO.Feature.Identity.Command;
using Contract.Enum.IdentityDomain;
using Domain.DomainException;
using Domain.IdentityDomain;
using Google.Apis.Auth;
using Moq;
using Xunit;

namespace Application.UnitTests
{
    public class UC02_Register
    {
        private readonly Fixture f = new();
        private RegisterHandler Sut => new(f.Uow.Object, f.TokenService);

        [Fact]
        public async Task UTCID01_N_ValidEmailPasswordName_ReturnsTokenAndSavesUser()
        {
            var token = await Sut.Handle(new RegisterCommand(new RegisterDTO { Email = "bob@mail.com", Password = "Secret@123", Name = "Bob" }));
            Assert.Equal("access-token", token.AccessToken);
            f.Users.Verify(r => r.AddAsync(It.Is<User>(u => u.Email == "bob@mail.com" && u.Name == "Bob")), Times.Once);
            f.Uow.Verify(u => u.CommitAsync(), Times.Once);
        }

        [Fact]
        public async Task UTCID02_N_MixedCaseEmail_IsStoredLowercaseTrimmed()
        {
            await Sut.Handle(new RegisterCommand(new RegisterDTO { Email = "  Bob@Mail.COM ", Password = "Secret@123", Name = "Bob" }));
            f.Users.Verify(r => r.AddAsync(It.Is<User>(u => u.Email == "bob@mail.com")), Times.Once);
        }

        [Fact]
        public async Task UTCID03_A_EmptyEmail_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new RegisterCommand(new RegisterDTO { Email = "", Password = "Secret@123", Name = "Bob" })));
        }

        [Fact]
        public async Task UTCID04_A_EmailAlreadyExists_ThrowsBadRequest()
        {
            f.Users.Setup(r => r.GetByEmailAsync("bob@mail.com")).ReturnsAsync(Fixture.NewUser(email: "bob@mail.com"));
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new RegisterCommand(new RegisterDTO { Email = "bob@mail.com", Password = "Secret@123", Name = "Bob" })));
            f.Users.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task UTCID05_A_EmptyPassword_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new RegisterCommand(new RegisterDTO { Email = "bob@mail.com", Password = "", Name = "Bob" })));
        }

        [Fact]
        public async Task UTCID06_B_EmptyName_DefaultsToPlayer()
        {
            await Sut.Handle(new RegisterCommand(new RegisterDTO { Email = "bob@mail.com", Password = "Secret@123", Name = "" }));
            f.Users.Verify(r => r.AddAsync(It.Is<User>(u => u.Name == "Player")), Times.Once);
        }
    }

    public class UC01_Login
    {
        private readonly Fixture f = new();
        private LoginHandler Sut => new(f.Uow.Object, f.TokenService);

        [Fact]
        public async Task UTCID01_N_CorrectCredentials_ReturnsToken()
        {
            var user = Fixture.NewUser();
            f.Users.Setup(r => r.GetByEmailAsync("alice@mail.com")).ReturnsAsync(user);
            var token = await Sut.Handle(new LoginCommand(new LoginDTO { Email = "alice@mail.com", Password = "Secret@123" }));
            Assert.Equal("refresh-token", token.RefreshToken);
            Assert.Equal("refresh-token", user.RefreshToken);
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UTCID02_N_UppercaseEmail_FindsUserByLowercase()
        {
            f.Users.Setup(r => r.GetByEmailAsync("alice@mail.com")).ReturnsAsync(Fixture.NewUser());
            var token = await Sut.Handle(new LoginCommand(new LoginDTO { Email = "ALICE@mail.com", Password = "Secret@123" }));
            Assert.NotNull(token.AccessToken);
        }

        [Fact]
        public async Task UTCID03_A_EmptyEmail_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new LoginCommand(new LoginDTO { Email = " ", Password = "Secret@123" })));
        }

        [Fact]
        public async Task UTCID04_A_EmptyPassword_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new LoginCommand(new LoginDTO { Email = "alice@mail.com", Password = "" })));
        }

        [Fact]
        public async Task UTCID05_A_UnknownEmail_ThrowsUnauthorized()
        {
            await Assert.ThrowsAsync<Unauthorized>(() => Sut.Handle(new LoginCommand(new LoginDTO { Email = "ghost@mail.com", Password = "Secret@123" })));
        }

        [Fact]
        public async Task UTCID06_A_WrongPassword_ThrowsUnauthorized()
        {
            f.Users.Setup(r => r.GetByEmailAsync("alice@mail.com")).ReturnsAsync(Fixture.NewUser());
            await Assert.ThrowsAsync<Unauthorized>(() => Sut.Handle(new LoginCommand(new LoginDTO { Email = "alice@mail.com", Password = "wrong" })));
        }

        [Fact]
        public async Task UTCID07_A_DeactivatedAccount_ThrowsUnauthorized()
        {
            var user = Fixture.NewUser();
            user.Deactivate("cheating");
            f.Users.Setup(r => r.GetByEmailAsync("alice@mail.com")).ReturnsAsync(user);
            await Assert.ThrowsAsync<Unauthorized>(() => Sut.Handle(new LoginCommand(new LoginDTO { Email = "alice@mail.com", Password = "Secret@123" })));
        }

        [Fact]
        public async Task UTCID08_A_GoogleOnlyAccount_ThrowsUnauthorized()
        {
            f.Users.Setup(r => r.GetByEmailAsync("alice@mail.com")).ReturnsAsync(Fixture.NewUser(password: null, googleId: "g-1"));
            await Assert.ThrowsAsync<Unauthorized>(() => Sut.Handle(new LoginCommand(new LoginDTO { Email = "alice@mail.com", Password = "Secret@123" })));
        }
    }

    public class UC01_RefreshToken
    {
        private readonly Fixture f = new();
        private RefreshTokenHandler Sut => new(f.Uow.Object, f.TokenService);

        [Fact]
        public async Task UTCID01_N_ValidRefreshToken_ReturnsNewToken()
        {
            var user = Fixture.NewUser();
            user.SetRefreshToken("old", DateTime.UtcNow.AddDays(1));
            f.Users.Setup(r => r.GetByRefreshTokenAsync("old")).ReturnsAsync(user);
            var token = await Sut.Handle(new RefreshTokenCommand(new RefreshTokenDTO { RefreshToken = "old" }));
            Assert.Equal("refresh-token", token.RefreshToken);
            Assert.Equal("refresh-token", user.RefreshToken);
        }

        [Fact]
        public async Task UTCID02_A_EmptyRefreshToken_ThrowsUnauthorized()
        {
            await Assert.ThrowsAsync<Unauthorized>(() => Sut.Handle(new RefreshTokenCommand(new RefreshTokenDTO { RefreshToken = "" })));
            f.Users.Verify(r => r.GetByRefreshTokenAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task UTCID03_A_UnknownRefreshToken_ThrowsUnauthorized()
        {
            await Assert.ThrowsAsync<Unauthorized>(() => Sut.Handle(new RefreshTokenCommand(new RefreshTokenDTO { RefreshToken = "nope" })));
        }

        [Fact]
        public async Task UTCID04_B_ExpiredRefreshToken_ThrowsUnauthorized()
        {
            var user = Fixture.NewUser();
            user.SetRefreshToken("old", DateTime.UtcNow.AddSeconds(-1));
            f.Users.Setup(r => r.GetByRefreshTokenAsync("old")).ReturnsAsync(user);
            await Assert.ThrowsAsync<Unauthorized>(() => Sut.Handle(new RefreshTokenCommand(new RefreshTokenDTO { RefreshToken = "old" })));
        }
    }

    public class UC03_GoogleAuth
    {
        private readonly Fixture f = new();
        private readonly Mock<Application.Interface.Utility.IGoogleTokenValidator> google = new();
        private GoogleAuthHandler Sut => new(f.Uow.Object, google.Object, f.TokenService);

        [Fact]
        public async Task UTCID01_N_NewGoogleUser_CreatesAccount()
        {
            google.Setup(g => g.ValidateTokenAsync("id-token")).ReturnsAsync(new GoogleJsonWebSignature.Payload { Subject = "g-1", Name = "Gina" });
            var token = await Sut.Handle(new GoogleAuthCommand(new GoogleAuthDTO { IdToken = "id-token" }));
            Assert.Equal("access-token", token.AccessToken);
            f.Users.Verify(r => r.AddAsync(It.Is<User>(u => u.GoogleID == "g-1" && u.Name == "Gina")), Times.Once);
            f.Uow.Verify(u => u.CommitAsync(), Times.Once);
        }

        [Fact]
        public async Task UTCID02_N_ExistingGoogleUser_SignsInWithoutCreating()
        {
            google.Setup(g => g.ValidateTokenAsync("id-token")).ReturnsAsync(new GoogleJsonWebSignature.Payload { Subject = "g-1" });
            f.Users.Setup(r => r.GetByGoogleIdAsync("g-1")).ReturnsAsync(Fixture.NewUser(password: null, email: null, googleId: "g-1"));
            await Sut.Handle(new GoogleAuthCommand(new GoogleAuthDTO { IdToken = "id-token" }));
            f.Users.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Never);
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UTCID03_B_PayloadWithoutName_DefaultsToPlayer()
        {
            google.Setup(g => g.ValidateTokenAsync("id-token")).ReturnsAsync(new GoogleJsonWebSignature.Payload { Subject = "g-2" });
            await Sut.Handle(new GoogleAuthCommand(new GoogleAuthDTO { IdToken = "id-token" }));
            f.Users.Verify(r => r.AddAsync(It.Is<User>(u => u.Name == "Player")), Times.Once);
        }

        [Fact]
        public async Task UTCID04_A_EmptyIdToken_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new GoogleAuthCommand(new GoogleAuthDTO { IdToken = "" })));
        }

        [Fact]
        public async Task UTCID05_A_InvalidGoogleToken_ThrowsUnauthorized()
        {
            google.Setup(g => g.ValidateTokenAsync("bad")).ReturnsAsync((GoogleJsonWebSignature.Payload?)null);
            await Assert.ThrowsAsync<Unauthorized>(() => Sut.Handle(new GoogleAuthCommand(new GoogleAuthDTO { IdToken = "bad" })));
        }

        [Fact]
        public async Task UTCID06_A_DeactivatedGoogleUser_ThrowsUnauthorized()
        {
            var user = Fixture.NewUser(password: null, email: null, googleId: "g-1");
            user.Deactivate(null);
            google.Setup(g => g.ValidateTokenAsync("id-token")).ReturnsAsync(new GoogleJsonWebSignature.Payload { Subject = "g-1" });
            f.Users.Setup(r => r.GetByGoogleIdAsync("g-1")).ReturnsAsync(user);
            await Assert.ThrowsAsync<Unauthorized>(() => Sut.Handle(new GoogleAuthCommand(new GoogleAuthDTO { IdToken = "id-token" })));
        }
    }

    public class UC04_UpdateProfile
    {
        private readonly Fixture f = new();
        private UpdateProfileHandler Sut => new(f.Uow.Object);

        [Fact]
        public async Task UTCID01_N_ValidFields_UpdatesProfile()
        {
            var user = Fixture.NewUser();
            f.Users.Setup(r => r.GetByIdAsync("u1")).ReturnsAsync(user);
            await Sut.Handle(new UpdateProfileCommand("u1", new UpdateProfileDTO { Name = "Alicia", Gender = "Female", Dob = new DateTime(2003, 5, 1) }));
            Assert.Equal("Alicia", user.Name);
            Assert.Equal("Female", user.Gender);
            Assert.Equal(new DateTime(2003, 5, 1), user.Dob);
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UTCID02_N_NullFields_KeepsCurrentValues()
        {
            var user = Fixture.NewUser();
            f.Users.Setup(r => r.GetByIdAsync("u1")).ReturnsAsync(user);
            await Sut.Handle(new UpdateProfileCommand("u1", new UpdateProfileDTO { Name = null, Gender = null, Dob = null }));
            Assert.Equal("Alice", user.Name);
        }

        [Fact]
        public async Task UTCID03_A_UserNotFound_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFound>(() => Sut.Handle(new UpdateProfileCommand("ghost", new UpdateProfileDTO { Name = "X" })));
        }

        [Fact]
        public async Task UTCID04_A_BlankName_ThrowsBadRequest()
        {
            f.Users.Setup(r => r.GetByIdAsync("u1")).ReturnsAsync(Fixture.NewUser());
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new UpdateProfileCommand("u1", new UpdateProfileDTO { Name = "  ", Gender = null })));
        }

        [Fact]
        public async Task UTCID05_B_DefaultDob_ThrowsBadRequest()
        {
            f.Users.Setup(r => r.GetByIdAsync("u1")).ReturnsAsync(Fixture.NewUser());
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new UpdateProfileCommand("u1", new UpdateProfileDTO { Name = null, Gender = null, Dob = default(DateTime) })));
        }

        [Fact]
        public async Task UTCID06_B_DefaultDtoEmptyStrings_ThrowsBadRequest()
        {
            f.Users.Setup(r => r.GetByIdAsync("u1")).ReturnsAsync(Fixture.NewUser());
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new UpdateProfileCommand("u1", new UpdateProfileDTO())));
        }
    }

    public class UC05_ChangePassword
    {
        private readonly Fixture f = new();
        private ChangePasswordHandler Sut => new(f.Uow.Object);

        private Task Change(string current, string next) =>
            Sut.Handle(new ChangePasswordCommand("u1", new ChangePasswordDTO { CurrentPassword = current, NewPassword = next }));

        [Fact]
        public async Task UTCID01_N_CorrectCurrent_ChangesPasswordAndSaves()
        {
            var user = Fixture.NewUser();
            f.Users.Setup(r => r.GetByIdAsync("u1")).ReturnsAsync(user);
            await Change("Secret@123", "NewSecret@456");
            user.VerifyPassword("NewSecret@456");
            Assert.Throws<Unauthorized>(() => user.VerifyPassword("Secret@123"));
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UTCID02_A_WrongCurrent_ThrowsBadRequest()
        {
            f.Users.Setup(r => r.GetByIdAsync("u1")).ReturnsAsync(Fixture.NewUser());
            await Assert.ThrowsAsync<BadRequest>(() => Change("wrong", "NewSecret@456"));
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UTCID03_A_SameAsCurrent_ThrowsBadRequest()
        {
            f.Users.Setup(r => r.GetByIdAsync("u1")).ReturnsAsync(Fixture.NewUser());
            await Assert.ThrowsAsync<BadRequest>(() => Change("Secret@123", "Secret@123"));
        }

        [Fact]
        public async Task UTCID04_A_EmptyNew_ThrowsBadRequest()
        {
            f.Users.Setup(r => r.GetByIdAsync("u1")).ReturnsAsync(Fixture.NewUser());
            await Assert.ThrowsAsync<BadRequest>(() => Change("Secret@123", " "));
        }

        [Fact]
        public async Task UTCID05_A_GoogleOnlyAccount_ThrowsBadRequest()
        {
            f.Users.Setup(r => r.GetByIdAsync("u1")).ReturnsAsync(Fixture.NewUser(password: null, googleId: "g-1"));
            await Assert.ThrowsAsync<BadRequest>(() => Change("Secret@123", "NewSecret@456"));
        }

        [Fact]
        public async Task UTCID06_A_UserNotFound_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFound>(() => Change("Secret@123", "NewSecret@456"));
        }
    }

    public class UC22_ManageUser
    {
        private readonly Fixture f = new();
        private readonly User target = Fixture.NewUser("u2", "Bob", "bob@mail.com");
        private UpdateUserRoleHandler RoleSut => new(f.Uow.Object);
        private FetchUsersHandler FetchSut => new(f.Uow.Object);

        public UC22_ManageUser() => f.Users.Setup(r => r.GetByIdAsync("u2")).ReturnsAsync(target);

        [Fact]
        public async Task UTCID01_N_ChangeRole_UpdatesRoleAndDropsRefreshToken()
        {
            target.SetRefreshToken("rt", DateTime.UtcNow.AddDays(1));
            await RoleSut.Handle(new UpdateUserRoleCommand("admin", "u2", Role.Designer));
            Assert.Equal(Role.Designer, target.Role);
            Assert.Null(target.RefreshToken);
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UTCID02_A_ChangeOwnRole_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => RoleSut.Handle(new UpdateUserRoleCommand("u2", "u2", Role.Player)));
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UTCID03_A_UndefinedRole_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => RoleSut.Handle(new UpdateUserRoleCommand("admin", "u2", (Role)99)));
        }

        [Fact]
        public async Task UTCID04_A_UserNotFound_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFound>(() => RoleSut.Handle(new UpdateUserRoleCommand("admin", "ghost", Role.Player)));
        }

        [Fact]
        public async Task UTCID05_N_FetchUsers_MapsWithoutSecretsAndClampsPaging()
        {
            var google = Fixture.NewUser("u3", "Gina", null, password: null, googleId: "g-1");
            f.Users.Setup(r => r.GetPagedUsersAsync("bo", null, true, 1, 100))
                .ReturnsAsync((new[] { target, google }, 2));

            var page = await FetchSut.Handle(new FetchUsersCommand(new UserQueryDTO { SearchTerm = "bo", IsActive = true, PageNumber = 0, PageSize = 1000 }));

            Assert.Equal(2, page.TotalCount);
            Assert.Equal(100, page.PageSize);
            Assert.True(page.Items[0].HasPassword);
            Assert.False(page.Items[1].HasPassword);
            Assert.True(page.Items[1].HasGoogle);
        }
    }
}
