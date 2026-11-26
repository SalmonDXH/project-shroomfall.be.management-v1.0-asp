using Application.Interface.Utility;
using Domain.DomainException;
using Infrastructure.Utility;
using Microsoft.Extensions.DependencyInjection;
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