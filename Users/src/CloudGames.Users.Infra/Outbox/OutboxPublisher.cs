using System.Text.Json;
using CloudGames.Users.Infra.Messaging;
using CloudGames.Users.Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CloudGames.Users.Infra.Outbox;

public class OutboxPublisher : BackgroundService
{
    private readonly IServiceProvider _provider;
    private readonly ILogger<OutboxPublisher> _logger;
    private readonly RabbitMQHelper _rabbitMQ;
    private readonly string _queueName;

    public OutboxPublisher(IServiceProvider provider, ILogger<OutboxPublisher> logger, IConfiguration configuration, ILoggerFactory loggerFactory)
    {
        _provider = provider;
        _logger = logger;
        
        var hostName = configuration["RabbitMQ:HostName"] ?? "localhost";
        var port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672");
        var userName = configuration["RabbitMQ:UserName"] ?? "guest";
        var password = configuration["RabbitMQ:Password"] ?? "guest";
        
        var rabbitMQLogger = loggerFactory.CreateLogger<CloudGames.Users.Infra.Messaging.RabbitMQHelper>();
        _rabbitMQ = new RabbitMQHelper(hostName, port, userName, password, rabbitMQLogger);
        _queueName = configuration["Queues:Users"] ?? "users-events";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            _logger.LogInformation("OutboxPublisher starting - attempting to connect to RabbitMQ");
            _rabbitMQ.EnsureQueueExists(_queueName);
            _logger.LogInformation("OutboxPublisher successfully connected to RabbitMQ");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "OutboxPublisher failed to connect to RabbitMQ. Ensure RabbitMQ is running. Publisher will continue but messages will accumulate in the outbox.");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _provider.CreateScope();
                var outbox = scope.ServiceProvider.GetRequiredService<OutboxContext>();
                var pending = await outbox.OutboxMessages
                    .Where(o => o.ProcessedAt == null)
                    .OrderBy(o => o.OccurredAt)
                    .Take(50)
                    .ToListAsync(stoppingToken);

                foreach (var msg in pending)
                {
                    _rabbitMQ.Publish(_queueName, JsonSerializer.Serialize(new { msg.Type, msg.Payload }));
                    msg.ProcessedAt = DateTime.UtcNow;
                }
                if (pending.Count > 0)
                {
                    await outbox.SaveChangesAsync(stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Outbox publishing failed");
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }

    public override void Dispose()
    {
        _rabbitMQ?.Dispose();
        base.Dispose();
    }
}

