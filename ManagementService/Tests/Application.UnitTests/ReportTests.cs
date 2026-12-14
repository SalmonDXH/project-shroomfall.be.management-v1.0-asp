using Application.Feature.Report.Command;
using Application.Feature.Report.Handler;
using Application.Interface.GrpcClient;
using Application.Interface.Utility;
using Contract;
using Domain.DomainException;
using Domain.ModerationDomain;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Application.UnitTests
{
    public class UC19_CreatePlayerReport
    {
        private static readonly byte[] Png = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0 };
        private static readonly byte[] Jpg = { 0xFF, 0xD8, 0xFF, 0xE0 };
        private readonly Fixture f = new();
        private readonly Mock<IPlayerGrpcClient> grpc = new();
        private readonly Mock<IReportNotifier> notifier = new();
        private CreatePlayerReportHandler Sut => new(f.Uow.Object, grpc.Object, notifier.Object);

        public UC19_CreatePlayerReport()
        {
            grpc.Setup(g => g.GetPlayerOwnerAsync("p-target", It.IsAny<CancellationToken>())).ReturnsAsync("u2");
            f.Users.Setup(r => r.GetByIdAsync("u1")).ReturnsAsync(Fixture.NewUser("u1", "Alice"));
            f.Users.Setup(r => r.GetByIdAsync("u2")).ReturnsAsync(Fixture.NewUser("u2", "Bob", "bob@mail.com"));
            notifier.Setup(n => n.PostReportAsync(It.IsAny<PlayerReport>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<string>())).ReturnsAsync(42UL);
        }

        [Fact]
        public async Task UTCID01_N_ValidPngReport_SavesAndPostsToDiscord()
        {
            PlayerReport? saved = null;
            f.Reports.Setup(r => r.AddAsync(It.IsAny<PlayerReport>())).Callback<PlayerReport>(r => saved = r);
            await Sut.Handle(new CreatePlayerReportCommand("u1", "p-target", "Spamming chat", Png));
            Assert.NotNull(saved);
            Assert.Equal("u2", saved!.TargetUserID);
            Assert.Equal(42UL, saved.DiscordMessageID);
            notifier.Verify(n => n.PostReportAsync(It.IsAny<PlayerReport>(), "Alice", "Bob", Png, It.Is<string>(s => s.EndsWith(".png"))), Times.Once);
        }

        [Fact]
        public async Task UTCID02_N_ValidJpegReport_UsesJpgExtension()
        {
            await Sut.Handle(new CreatePlayerReportCommand("u1", "p-target", "Cheating", Jpg));
            notifier.Verify(n => n.PostReportAsync(It.IsAny<PlayerReport>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>(), It.Is<string>(s => s.EndsWith(".jpg"))), Times.Once);
        }

        [Fact]
        public async Task UTCID03_A_MissingImage_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new CreatePlayerReportCommand("u1", "p-target", "Cheating", Array.Empty<byte>())));
        }

        [Fact]
        public async Task UTCID04_B_ImageOverMaxBytes_ThrowsBadRequest()
        {
            var big = new byte[Constraint.MAX_IMAGE_BYTES + 1];
            Png.CopyTo(big, 0);
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new CreatePlayerReportCommand("u1", "p-target", "Cheating", big)));
        }

        [Fact]
        public async Task UTCID05_A_UnsupportedImageType_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new CreatePlayerReportCommand("u1", "p-target", "Cheating", new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 })));
        }

        [Fact]
        public async Task UTCID06_A_OfflineTargetPlayer_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFound>(() => Sut.Handle(new CreatePlayerReportCommand("u1", "p-offline", "Cheating", Png)));
        }

        [Fact]
        public async Task UTCID07_A_ReportingYourself_ThrowsBadRequest()
        {
            grpc.Setup(g => g.GetPlayerOwnerAsync("p-self", It.IsAny<CancellationToken>())).ReturnsAsync("u1");
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new CreatePlayerReportCommand("u1", "p-self", "Cheating", Png)));
        }

        [Fact]
        public async Task UTCID08_B_ThreePendingReports_ThrowsBadRequest()
        {
            f.Reports.Setup(r => r.CountPendingByReporterAsync("u1")).ReturnsAsync(Constraint.MAX_PENDING_REPORTS_PER_REPORTER);
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new CreatePlayerReportCommand("u1", "p-target", "Cheating", Png)));
            f.Reports.Verify(r => r.AddAsync(It.IsAny<PlayerReport>()), Times.Never);
        }

        [Fact]
        public async Task UTCID09_B_DescriptionOver1000Chars_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new CreatePlayerReportCommand("u1", "p-target", new string('x', PlayerReport.MaxDescriptionLength + 1), Png)));
        }

        [Fact]
        public async Task UTCID10_A_BlankDescription_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new CreatePlayerReportCommand("u1", "p-target", "   ", Png)));
        }
    }

    public class UC17_ResolvePlayerReport
    {
        private readonly Fixture f = new();
        private readonly Mock<IEmailService> email = new();
        private readonly Mock<IPlayerGrpcClient> grpc = new();
        private readonly PlayerReport report = new("u1", "u2", "p-target", "Cheating");
        private readonly Domain.IdentityDomain.User target = Fixture.NewUser("u2", "Bob", "bob@mail.com");
        private ResolvePlayerReportHandler Sut => new(f.Uow.Object, email.Object, grpc.Object, NullLogger<ResolvePlayerReportHandler>.Instance);

        public UC17_ResolvePlayerReport()
        {
            f.Reports.Setup(r => r.GetByIdAsync(7L)).ReturnsAsync(report);
            f.Users.Setup(r => r.GetByIdAsync("u1")).ReturnsAsync(Fixture.NewUser("u1", "Alice"));
            f.Users.Setup(r => r.GetByIdAsync("u2")).ReturnsAsync(target);
        }

        [Fact]
        public async Task UTCID01_N_Ban_DeactivatesKicksAndEmails()
        {
            await Sut.Handle(new ResolvePlayerReportCommand(7, true, "mod", "cheating"));
            Assert.Equal(PlayerReportStatus.Banned, report.Status);
            Assert.False(target.IsActive);
            grpc.Verify(g => g.KickPlayerAsync("u2", "cheating", It.IsAny<CancellationToken>()), Times.Once);
            email.Verify(e => e.SendAccountStatusAsync("bob@mail.com", "Bob", false, "cheating", It.IsAny<CancellationToken>()), Times.Once);
            email.Verify(e => e.SendReportResultAsync("alice@mail.com", "Alice", true, "cheating", It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UTCID02_N_Dismiss_KeepsTargetActive()
        {
            await Sut.Handle(new ResolvePlayerReportCommand(7, false, "mod", null));
            Assert.Equal(PlayerReportStatus.Dismissed, report.Status);
            Assert.True(target.IsActive);
            grpc.Verify(g => g.KickPlayerAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UTCID03_A_ReportNotFound_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFound>(() => Sut.Handle(new ResolvePlayerReportCommand(99, true, "mod", null)));
        }

        [Fact]
        public async Task UTCID04_A_AlreadyResolved_ThrowsBadRequest()
        {
            report.Resolve(false, "mod", null);
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new ResolvePlayerReportCommand(7, true, "mod", null)));
        }

        [Fact]
        public async Task UTCID05_B_NoteOver500Chars_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new ResolvePlayerReportCommand(7, true, "mod", new string('x', PlayerReport.MaxNoteLength + 1))));
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UTCID06_A_KickAndEmailFail_BanIsStillSaved()
        {
            grpc.Setup(g => g.KickPlayerAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("game down"));
            email.Setup(e => e.SendAccountStatusAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string?>(), It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("smtp down"));
            await Sut.Handle(new ResolvePlayerReportCommand(7, true, "mod", "cheating"));
            Assert.False(target.IsActive);
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }
    }

    public class UC18_SetPlayerActive
    {
        private readonly Fixture f = new();
        private readonly Mock<IEmailService> email = new();
        private readonly Mock<IPlayerGrpcClient> grpc = new();
        private readonly Domain.IdentityDomain.User target = Fixture.NewUser("u2", "Bob", "bob@mail.com");
        private SetPlayerActiveHandler Sut => new(f.Uow.Object, email.Object, grpc.Object, NullLogger<SetPlayerActiveHandler>.Instance);

        public UC18_SetPlayerActive() => f.Users.Setup(r => r.GetByIdAsync("u2")).ReturnsAsync(target);

        [Fact]
        public async Task UTCID01_N_Deactivate_KicksAndClearsRefreshToken()
        {
            target.SetRefreshToken("rt", DateTime.UtcNow.AddDays(1));
            await Sut.Handle(new SetPlayerActiveCommand("u2", false, "mod", "toxic"));
            Assert.False(target.IsActive);
            Assert.Null(target.RefreshToken);
            grpc.Verify(g => g.KickPlayerAsync("u2", "toxic", It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UTCID07_A_AdminChangesOwnStatus_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new SetPlayerActiveCommand("u2", false, "admin u2", null, "u2")));
            Assert.True(target.IsActive);
        }

        [Fact]
        public async Task UTCID08_N_AdminDeactivatesOtherUser_Works()
        {
            await Sut.Handle(new SetPlayerActiveCommand("u2", false, "admin u1", "spam", "u1"));
            Assert.False(target.IsActive);
        }

        [Fact]
        public async Task UTCID02_N_Activate_RestoresAccountWithoutKick()
        {
            target.Deactivate("toxic");
            await Sut.Handle(new SetPlayerActiveCommand("u2", true, "mod", null));
            Assert.True(target.IsActive);
            Assert.Null(target.DeactivationReason);
            grpc.Verify(g => g.KickPlayerAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UTCID03_A_UserNotFound_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFound>(() => Sut.Handle(new SetPlayerActiveCommand("ghost", false, "mod", null)));
        }

        [Fact]
        public async Task UTCID04_B_ReasonOver500Chars_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new SetPlayerActiveCommand("u2", false, "mod", new string('x', 501))));
            Assert.True(target.IsActive);
        }

        [Fact]
        public async Task UTCID05_A_EmailFails_StatusIsStillSaved()
        {
            email.Setup(e => e.SendAccountStatusAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string?>(), It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("smtp down"));
            await Sut.Handle(new SetPlayerActiveCommand("u2", false, "mod", "toxic"));
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }
    }
}
