using Application.Interface.GrpcClient;
using Contract.Grpc.Currency;
using Domain.DomainException;
using Infrastructure.GrpcClient;
using Microsoft.Extensions.DependencyInjection;
using ResponseCode;

namespace Infrastructure.Configuration
{
    public static class GrpcConfiguration
    {
        #region Attributes
        #endregion

        #region Properties
        #endregion

        #region Methods
        public static IServiceCollection AddGrpcConfiguration(
            this IServiceCollection services)
        {
            // GRPC
            var gameGrpcUrl = Environment.GetEnvironmentVariable("GAME_GRPC_URL");
            if (string.IsNullOrWhiteSpace(gameGrpcUrl))
                throw new InternalException(
                    InfrastructureCode.GrpcConfigurationCode.GameGrpcUrlMissing,
                    "Critical infrastructure configuration missing. Environment variable 'GAME_GRPC_URL' was not found.");

            services.AddGrpcClient<CurrencyService.CurrencyServiceClient>(
                options => { options.Address = new Uri(gameGrpcUrl); });

            // CLIENT
            services.AddScoped<ICurrencyGrpcClient, CurrencyGrpcClient>();

            return services;
        }
        #endregion
    }
}