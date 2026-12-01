using Application.Feature.Abstraction;
using Application.Feature.Report.Command;
using Application.Interface.Utility;
using Discord;
using Discord.WebSocket;
using Domain.DomainException;
using Domain.ModerationDomain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ResponseCode;

namespace Infrastructure.Utility
{
    public class DiscordReportBot : BackgroundService, IReportNotifier
    {
        #region Attributes
        private const string ResolveCommandName = "report-resolve";
        private const string StatusCommandName = "player-status";

        private readonly DiscordSocketClient client = new(new DiscordSocketConfig { GatewayIntents = GatewayIntents.Guilds });
        private readonly IServiceScopeFactory scopeFactory;
        private readonly ILogger<DiscordReportBot> logger;
        private readonly string token;
        private readonly ulong guildId;
        private readonly ulong reportChannelId;
        #endregion

        #region Properties
        #endregion

        public DiscordReportBot(
            IServiceScopeFactory scopeFactory,
            ILogger<DiscordReportBot> logger,
            string token,
            ulong guildId,
            ulong reportChannelId)
        {
            this.scopeFactory = scopeFactory;
            this.logger = logger;
            this.token = token;
            this.guildId = guildId;
            this.reportChannelId = reportChannelId;
        }

        #region Methods
        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            client.Log += message =>
            {
                logger.LogInformation("Discord: {Message}", message.ToString());
                return Task.CompletedTask;
            };
            client.Ready += RegisterCommandAsync;
            // Run off the gateway thread: resolving sends emails and can take longer than Discord's handler budget
            client.SlashCommandExecuted += command =>
            {
                _ = Task.Run(() => HandleSlashCommandAsync(command));
                return Task.CompletedTask;
            };

            await client.LoginAsync(TokenType.Bot, token);
            await client.StartAsync();

            try
            {
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException) { }

            await client.StopAsync();
        }

        public async Task<ulong> PostReportAsync(
            PlayerReport report,
            string reporterName,
            string targetName,
            byte[] image,
            string imageFileName)
        {
            if (client.ConnectionState != ConnectionState.Connected)
                throw new InternalException(
                    InfrastructureCode.DiscordReportBotCode.NotReady,
                    $"Report '{report.ID}' saved but not posted. The Discord bot is not connected.");

            if (client.GetChannel(reportChannelId) is not IMessageChannel channel)
                throw new InternalException(
                    InfrastructureCode.DiscordReportBotCode.ChannelNotFound,
                    $"Report '{report.ID}' saved but not posted. Discord channel '{reportChannelId}' was not found or is not a text channel.");

            var embed = new EmbedBuilder()
                .WithTitle($"Player report #{report.ID}")
                .WithDescription(report.Description)
                .AddField("Reporter", $"{reporterName} (`{report.ReporterUserID}`)")
                .AddField("Reported player", $"{targetName} (`{report.TargetUserID}`)")
                .AddField("Player instance", $"`{report.TargetPlayerInstanceID}`")
                .WithImageUrl($"attachment://{imageFileName}")
                .WithColor(Color.Orange)
                .WithTimestamp(report.CreatedAt)
                .Build();

            try
            {
                using var stream = new MemoryStream(image);
                var message = await channel.SendFileAsync(
                    new FileAttachment(stream, imageFileName),
                    text: $"Resolve with `/{ResolveCommandName} report-id:{report.ID} action:ban|dismiss`",
                    embed: embed,
                    allowedMentions: AllowedMentions.None); // the description is player text: no @everyone pings

                return message.Id;
            }
            catch (Exception ex)
            {
                throw new InternalException(
                    InfrastructureCode.DiscordReportBotCode.PostFailed,
                    $"Report '{report.ID}' saved but not posted to Discord: {ex.Message}");
            }
        }

        private async Task RegisterCommandAsync()
        {
            var command = new SlashCommandBuilder()
                .WithName(ResolveCommandName)
                .WithDescription("Resolve a player report")
                // Discord hides the command from members without Ban Members; checked again on use
                .WithDefaultMemberPermissions(GuildPermission.BanMembers)
                .AddOption("report-id", ApplicationCommandOptionType.Integer, "Report number from the report post", isRequired: true)
                .AddOption(new SlashCommandOptionBuilder()
                    .WithName("action")
                    .WithDescription("Ban the reported player, or dismiss the report")
                    .WithType(ApplicationCommandOptionType.String)
                    .WithRequired(true)
                    .AddChoice("ban", "ban")
                    .AddChoice("dismiss", "dismiss"))
                .AddOption("note", ApplicationCommandOptionType.String, "Reason shown to both players in the emails", isRequired: false)
                .Build();

            var statusCommand = new SlashCommandBuilder()
                .WithName(StatusCommandName)
                .WithDescription("Activate or deactivate a player account without a report")
                .WithDefaultMemberPermissions(GuildPermission.BanMembers)
                .AddOption("user-id", ApplicationCommandOptionType.String, "Player user ID", isRequired: true)
                .AddOption(new SlashCommandOptionBuilder()
                    .WithName("action")
                    .WithDescription("Activate or deactivate the account")
                    .WithType(ApplicationCommandOptionType.String)
                    .WithRequired(true)
                    .AddChoice("activate", "activate")
                    .AddChoice("deactivate", "deactivate"))
                .AddOption("note", ApplicationCommandOptionType.String, "Reason shown to the player in the email", isRequired: false)
                .Build();

            foreach (var cmd in new[] { command, statusCommand })
            {
                try
                {
                    // Creating a command with an existing name overwrites it, so this is safe on every reconnect
                    await client.GetGuild(guildId).CreateApplicationCommandAsync(cmd);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Discord: registering /{Command} in guild {GuildId} failed.", cmd.Name.Value, guildId);
                }
            }
        }

        private async Task HandleSlashCommandAsync(
            SocketSlashCommand command)
        {
            if (command.CommandName != ResolveCommandName && command.CommandName != StatusCommandName)
                return;

            try
            {
                if (command.GuildId != guildId || command.User is not SocketGuildUser { GuildPermissions.BanMembers: true } moderator)
                {
                    await command.RespondAsync("You need the Ban Members permission to use this command.", ephemeral: true);
                    return;
                }

                await command.DeferAsync();

                var options = command.Data.Options.ToDictionary(o => o.Name, o => o.Value);
                var note = options.GetValueOrDefault("note") as string;

                using var scope = scopeFactory.CreateScope();
                var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

                if (command.CommandName == StatusCommandName)
                {
                    var userId = (string)options["user-id"];
                    var isActive = (string)options["action"] == "activate";
                    await dispatcher.Send(new SetPlayerActiveCommand(userId, isActive, moderator.Username, note));

                    await command.FollowupAsync(
                        $"Player `{userId}` **{(isActive ? "activated" : "deactivated")}** by {moderator.Mention}. Email sent to the player.",
                        allowedMentions: AllowedMentions.None);
                    return;
                }

                var reportId = (long)options["report-id"];
                var isBan = (string)options["action"] == "ban";
                await dispatcher.Send(new ResolvePlayerReportCommand(reportId, isBan, moderator.Username, note));

                await command.FollowupAsync(
                    $"Report #{reportId} resolved by {moderator.Mention}: **{(isBan ? "player banned" : "dismissed")}**. Emails sent to the players.",
                    allowedMentions: AllowedMentions.None);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Discord: /{Command} failed.", command.CommandName);
                var reply = $"Could not run /{command.CommandName}: {ex.Message}";
                if (command.HasResponded)
                    await command.FollowupAsync(reply, ephemeral: true);
                else
                    await command.RespondAsync(reply, ephemeral: true);
            }
        }
        #endregion
    }
}