using Application.Feature;
using Application.Feature.Abstraction;
using Application.Feature.Design.Command;
using Application.Feature.Design.Handler;
using Application.Feature.Identity.Command;
using Application.Feature.Identity.Handler;
using Application.Feature.Payment.Command;
using Application.Feature.Payment.Handler;
using Application.Feature.Report.Command;
using Application.Feature.Report.Handler;
using Contract.DTO.Abstraction;
using Contract.DTO.Definition.EntityDomain.Component;
using Contract.DTO.Definition.LocalizationDomain;
using Contract.DTO.Definition.MetaDomain;
using Contract.DTO.Definition.WorldDomain;
using Contract.DTO.Feature.Identity.Response;
using Contract.DTO.Feature.Payment.Response;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Configuration
{
    public static class FeatureConfiguration
    {
        #region Attributes
        #endregion

        #region Properties
        #endregion

        #region Methods
        public static IServiceCollection AddFeatureConfiguration(
            this IServiceCollection services)
        {
            // CORE FEATURE
            services.AddScoped<IDispatcher, Dispatcher>();

            // DESIGN FEATURE
            services.AddScoped<IHandler<CreateCurrencyBundleDefinitionCommand>, CreateCurrencyBundleDefinitionHandler>();
            services.AddScoped<IHandler<DeleteCurrencyBundleDefinitionCommand>, DeleteCurrencyBundleDefinitionHandler>();
            services.AddScoped<IHandler<FetchCurrencyBundleDefinitionCommand, List<CurrencyBundleDefinitionDTO>>, FetchCurrencyBundleDefinitionHandler>();
            services.AddScoped<IHandler<FetchDefinitionVersionCommand, long>, FetchDefinitionVersionHandler>();
            services.AddScoped<IHandler<FetchEffectDefinitionCommand, PagedResponseDTO<EffectDefinitionDTO>>, FetchEffectDefinitionHandler>();
            services.AddScoped<IHandler<FetchEntityDefinitionCommand, PagedResponseDTO<EntityDefinitionDTO>>, FetchEntityDefinitionHandler>();
            services.AddScoped<IHandler<FetchEntityDefinitionDetailCommand, EntityDefinitionDTO>, FetchEntityDefinitionDetailHandler>();
            services.AddScoped<IHandler<FetchItemDefinitionCommand, PagedResponseDTO<ItemDefinitionDTO>>, FetchItemDefinitionHandler>();
            services.AddScoped<IHandler<FetchLocaleCommand, List<LocaleDTO>>, FetchLocaleHandler>();
            services.AddScoped<IHandler<FetchLocalizationEntryCommand, PagedResponseDTO<LocalizationEntryDTO>>, FetchLocalizationEntryHandler>();
            services.AddScoped<IHandler<FetchRoomDefinitionCommand, PagedResponseDTO<RoomDefinitionDTO>>, FetchRoomDefinitionHandler>();
            services.AddScoped<IHandler<FetchRunDefinitionCommand, PagedResponseDTO<RunDefinitionDetailDTO>>, FetchRunDefinitionHandler>();
            services.AddScoped<IHandler<ImportEffectDefinitionCommand>, ImportEffectDefinitionHandler>();
            services.AddScoped<IHandler<ImportEntityDefinitionCommand>, ImportEntityDefinitionHandler>();
            services.AddScoped<IHandler<ImportItemDefinitionCommand>, ImportItemDefinitionHandler>();
            services.AddScoped<IHandler<ImportLocalizationEntryCommand>, ImportLocalizationEntryHandler>();
            services.AddScoped<IHandler<ImportRoomDefinitionCommand>, ImportRoomDefinitionHandler>();
            services.AddScoped<IHandler<ImportRunDefinitionCommand>, ImportRunDefinitionHandler>();
            services.AddScoped<IHandler<RequestDefinitionCacheCommand>, RequestDefinitionCacheHandler>();
            services.AddScoped<IHandler<UpdateCurrencyBundleDefinitionCommand>, UpdateCurrencyBundleDefinitionHandler>();
            services.AddScoped<IHandler<UpdateDefinitionCommand>, UpdateDefinitionHandler>();
            services.AddScoped<IHandler<UpdateLocalizationEntryCommand>, UpdateLocalizationEntryHandler>();
            services.AddScoped<IHandler<UpsertEffectDefinitionCommand>, UpsertEffectDefinitionHandler>();
            services.AddScoped<IHandler<UpsertEntityDefinitionCommand>, UpsertEntityDefinitionHandler>();
            services.AddScoped<IHandler<UpsertItemDefinitionCommand>, UpsertItemDefinitionHandler>();

            // IDENTITY FEATURE
            services.AddScoped<IHandler<GoogleAuthCommand, TokenDTO>, GoogleAuthHandler>();
            services.AddScoped<IHandler<LoginCommand, TokenDTO>, LoginHandler>();
            services.AddScoped<IHandler<RefreshTokenCommand, TokenDTO>, RefreshTokenHandler>();
            services.AddScoped<IHandler<RegisterCommand, TokenDTO>, RegisterHandler>();
            services.AddScoped<IHandler<UpdateProfileCommand>, UpdateProfileHandler>();
            services.AddScoped<IHandler<ChangePasswordCommand>, ChangePasswordHandler>();
            services.AddScoped<IHandler<FetchUsersCommand, PagedResponseDTO<UserSummaryDTO>>, FetchUsersHandler>();
            services.AddScoped<IHandler<UpdateUserRoleCommand>, UpdateUserRoleHandler>();

            // PAYMENT FEATURE
            services.AddScoped<IHandler<BuyCurrencyBundleCommand, CurrencyBundlePaymentDTO>, BuyCurrencyBundleHandler>();
            services.AddScoped<IHandler<FetchActiveCurrencyBundleCommand, List<CurrencyBundleDefinitionDTO>>, FetchActiveCurrencyBundleHandler>();
            services.AddScoped<IHandler<HandlePaymentWebhookCommand>, HandlePaymentWebhookHandler>();

            // REPORT FEATURE
            services.AddScoped<IHandler<CreatePlayerReportCommand, long>, CreatePlayerReportHandler>();
            services.AddScoped<IHandler<ResolvePlayerReportCommand>, ResolvePlayerReportHandler>();
            services.AddScoped<IHandler<SetPlayerActiveCommand>, SetPlayerActiveHandler>();

            return services;
        }
        #endregion
    }
}