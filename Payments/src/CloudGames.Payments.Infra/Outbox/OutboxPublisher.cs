using CloudGames.Payments.Infra.Messaging;
using CloudGames.Payments.Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CloudGames.Payments.Infra.Outbox;

public class OutboxPublisher : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<OutboxPublisher> _logger;
    private readonly RabbitMQHelper _rabbitMQ;
    private readonly string _queueName;

    public OutboxPublisher(IServiceProvider services, ILogger<OutboxPublisher> logger, IConfiguration configuration, ILoggerFactory loggerFactory)
    {
        _services = services;
        _logger = logger;

        var hostName = configuration["RabbitMQ:HostName"] ?? "localhost";
        var port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672");
        var userName = configuration["RabbitMQ:UserName"] ?? "guest";
        var password = configuration["RabbitMQ:Password"] ?? "guest";
        
        var rabbitMQLogger = loggerFactory.CreateLogger<CloudGames.Payments.Infra.Messaging.RabbitMQHelper>();
        _rabbitMQ = new RabbitMQHelper(hostName, port, userName, password, rabbitMQLogger);
        _queueName = configuration["Queues:Payments"] ?? "payments-events";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();
                var pending = await db.OutboxMessages
                    .Where(x => x.ProcessedAt == null)
                    .OrderBy(x => x.OccurredAt)
                    .Take(20)
                    .ToListAsync(stoppingToken);

                if (pending.Count == 0)
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                    continue;
                }

                _rabbitMQ.EnsureQueueExists(_queueName);

                foreach (var msg in pending)
                {
                    try
                    {
                        if (msg.Type == "PaymentApproved")
                        {
                            _rabbitMQ.Publish(_queueName, msg.Payload);
                        }

                        msg.ProcessedAt = DateTime.UtcNow;
                    }
                    catch (Exception ex)
                    {
                        msg.AttemptCount += 1;
                        _logger.LogError(ex, "Falha ao publicar mensagem outbox {Id}", msg.Id);
                    }
                }

                await db.SaveChangesAsync(stoppingToken);
            }
            catch (TaskCanceledException)
            {
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OutboxPublisher loop error");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    public override void Dispose()
    {
        _rabbitMQ?.Dispose();
        base.Dispose();
    }
}