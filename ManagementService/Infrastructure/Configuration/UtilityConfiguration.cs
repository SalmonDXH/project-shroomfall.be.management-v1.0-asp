using Application.Interface.Utility;
using Domain.DomainException;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Gmail.v1;
using Google.Apis.Services;
using Infrastructure.Utility;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PayOS;
using ResponseCode;

namespace Infrastructure.Configuration
{
    public static class UtilityConfiguration
    {
        #region Attributes
        #endregion

        #region Properties
        #endregion

        #region Methods
        public static IServiceCollection AddUtilityConfiguration(
            this IServiceCollection services)
        {
            // GOOGLE TOKEN VALIDATOR
            services.AddHttpClient<GoogleTokenValidator>();

            services.AddScoped<IGoogleTokenValidator, GoogleTokenValidator>(sp =>
            {
                var googleClientId = RequireEnv("GOOGLE_CLIENT_ID", InfrastructureCode.UtilityConfigurationCode.GoogleClientIdMissing);

                return new GoogleTokenValidator(googleClientId);
            });

            // PAYMENT SERVICE (PAYOS)
            services.AddSingleton<IPaymentService, PaymentService>(sp =>
            {
                var clientId = RequireEnv("PAYOS_CLIENT_ID", InfrastructureCode.UtilityConfigurationCode.PayOSClientIdMissing);
                var apiKey = RequireEnv("PAYOS_API_KEY", InfrastructureCode.UtilityConfigurationCode.PayOSApiKeyMissing);
                var checksumKey = RequireEnv("PAYOS_CHECKSUM_KEY", InfrastructureCode.UtilityConfigurationCode.PayOSChecksumKeyMissing);
                var returnUrl = RequireEnv("PAYOS_RETURN_URL", InfrastructureCode.UtilityConfigurationCode.PayOSReturnUrlMissing);
                var cancelUrl = RequireEnv("PAYOS_CANCEL_URL", InfrastructureCode.UtilityConfigurationCode.PayOSCancelUrlMissing);

                return new PaymentService(
                    new PayOSClient(clientId, apiKey, checksumKey),
                    returnUrl,
                    cancelUrl);
            });

            // JWT TOKEN GENERATOR
            services.AddSingleton<ITokenGenerator, TokenGenerator>(sp =>
                {
                    var jwtKey = RequireEnv("JWT_KEY", InfrastructureCode.UtilityConfigurationCode.JwtKeyMissing);
                    var issuer = RequireEnv("JWT_ISSUER", InfrastructureCode.UtilityConfigurationCode.JwtIssuerMissing);
                    var audience = RequireEnv("JWT_AUDIENCE", InfrastructureCode.UtilityConfigurationCode.JwtAudienceMissing);

                    return new TokenGenerator(jwtKey, issuer, audience);
                });

            // EMAIL SERVICE (GMAIL API, OAUTH REFRESH TOKEN OF THE SENDER ACCOUNT)
            services.AddSingleton<IEmailService, EmailService>(sp =>
            {
                var clientId = RequireEnv("GMAIL_CLIENT_ID", InfrastructureCode.UtilityConfigurationCode.GmailClientIdMissing);
                var clientSecret = RequireEnv("GMAIL_CLIENT_SECRET", InfrastructureCode.UtilityConfigurationCode.GmailClientSecretMissing);
                var refreshToken = RequireEnv("GMAIL_REFRESH_TOKEN", InfrastructureCode.UtilityConfigurationCode.GmailRefreshTokenMissing);
                var sender = RequireEnv("GMAIL_SENDER", InfrastructureCode.UtilityConfigurationCode.GmailSenderMissing);

                var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
                {
                    ClientSecrets = new ClientSecrets { ClientId = clientId, ClientSecret = clientSecret },
                    Scopes = new[] { GmailService.Scope.GmailSend }
                });

                // The library swaps the refresh token for access tokens on its own
                var credential = new UserCredential(flow, "me", new TokenResponse { RefreshToken = refreshToken });

                return new EmailService(
                    new GmailService(new BaseClientService.Initializer
                    {
                        HttpClientInitializer = credential,
                        ApplicationName = "Shroomfall"
                    }),
                    sender);
            });

            // DISCORD REPORT BOT (posts player reports, handles /report-resolve)
            var discordToken = RequireEnv("DISCORD_BOT_TOKEN", InfrastructureCode.UtilityConfigurationCode.DiscordBotTokenMissing);
            var discordGuildId = ulong.Parse(RequireEnv("DISCORD_GUILD_ID", InfrastructureCode.UtilityConfigurationCode.DiscordGuildIdMissing));
            var discordChannelId = ulong.Parse(RequireEnv("DISCORD_REPORT_CHANNEL_ID", InfrastructureCode.UtilityConfigurationCode.DiscordReportChannelIdMissing));

            services.AddSingleton(sp => new DiscordReportBot(
                sp.GetRequiredService<IServiceScopeFactory>(),
                sp.GetRequiredService<ILogger<DiscordReportBot>>(),
                discordToken,
                discordGuildId,
                discordChannelId));
            services.AddSingleton<IReportNotifier>(sp => sp.GetRequiredService<DiscordReportBot>());
            services.AddHostedService(sp => sp.GetRequiredService<DiscordReportBot>());

            return services;
        }
        #endregion

        private static string RequireEnv(
            string name,
            string code)
        {
            var value = Environment.GetEnvironmentVariable(name);
            if (string.IsNullOrWhiteSpace(value))
                throw new InternalException(
                    code,
                    $"Critical infrastructure configuration missing. Environment variable '{name}' was not found.");

            return value;
        }
    }
}