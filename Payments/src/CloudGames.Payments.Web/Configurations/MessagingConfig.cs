using CloudGames.Payments.Infra.Outbox;
using CloudGames.Payments.Web.Services;

namespace CloudGames.Payments.Web.Configurations;

public static class MessagingConfig
{
    public static IServiceCollection AddPaymentsMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        // Registra o OutboxPublisher para publicar eventos automaticamente
        services.AddHostedService<OutboxPublisher>();
        services.AddHostedService<GameOutOfStockConsumer>();

        return services;
    }
}