using CloudGames.Payments.Domain.Events;
using CloudGames.Payments.Domain.Repositories;
using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CloudGames.Payments.Web.Services
{
    public class GameOutOfStockConsumer : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<GameOutOfStockConsumer> _logger;
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly string _queueName;

        public GameOutOfStockConsumer(
            IServiceProvider serviceProvider,
            ILogger<GameOutOfStockConsumer> logger,
            IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;

            var hostName = configuration["RabbitMQ:HostName"] ?? "localhost";
            var port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672");
            var userName = configuration["RabbitMQ:UserName"] ?? "guest";
            var password = configuration["RabbitMQ:Password"] ?? "guest";
            _queueName = configuration["Queues:Games"] ?? "games-events";

            var factory = new ConnectionFactory
            {
                HostName = hostName,
                Port = port,
                UserName = userName,
                Password = password
            };
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
        }

        // DTO do evento esperado na fila
        private class GameOutOfStockEvent
        {
            public Guid GameId { get; set; }
            public string UserId { get; set; } = default!;
            public decimal Price { get; set; }
            public DateTime TriedAt { get; set; }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Consumidor de eventos GameOutOfStock iniciado - aguardando eventos na fila");

            await Task.Delay(3000, stoppingToken);

            _channel.QueueDeclare(queue: _queueName, durable: true, exclusive: false, autoDelete: false, arguments: null);

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                var deliveryTag = ea.DeliveryTag;

                try
                {
                    var eventData = JsonSerializer.Deserialize<GameOutOfStockEvent>(message);

                    if (eventData == null || eventData.TriedAt == default || eventData.GameId == Guid.Empty || string.IsNullOrWhiteSpace(eventData.UserId))
                    {
                        _logger.LogWarning("Mensagem inválida ou ignorada");
                        _channel.BasicAck(deliveryTag: deliveryTag, multiple: false);
                        return;
                    }

                    using var scope = _serviceProvider.CreateScope();
                    var repo = scope.ServiceProvider.GetRequiredService<IPaymentRepository>();
                    var eventStore = scope.ServiceProvider.GetRequiredService<IEventStore>();

                    var userId = Guid.Parse(eventData.UserId);

                    var payment = await repo.GetLastApprovedPaymentAsync(userId, eventData.GameId, stoppingToken);

                    if (payment != null)
                    {
                        payment.Refund("Produto sem estoque");

                        foreach (var domainEvent in payment.DomainEvents)
                        {
                            var type = domainEvent.GetType().Name;
                            var data = JsonSerializer.Serialize(domainEvent);

                            await eventStore.AppendAsync(new StoredEvent
                            {
                                AggregateId = payment.Id,
                                Type = type,
                                Data = data,
                                OccurredOn = DateTime.UtcNow
                            }, stoppingToken);
                        }

                        payment.ClearDomainEvents();
                        await repo.UpdateAsync(payment, stoppingToken);
                        await repo.SaveChangesAsync(stoppingToken);

                        _logger.LogInformation("Pagamento {PaymentId} reembolsado por falta de estoque", payment.Id);
                    }
                    else
                    {
                        _logger.LogWarning("Nenhum pagamento aprovado encontrado para UserId={UserId}, GameId={GameId}", eventData.UserId, eventData.GameId);
                    }

                    _channel.BasicAck(deliveryTag: deliveryTag, multiple: false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao processar GameOutOfStock");
                    _channel.BasicNack(deliveryTag: deliveryTag, multiple: false, requeue: true);
                }
            };

            _channel.BasicConsume(queue: _queueName, autoAck: false, consumer: consumer);

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }

            _logger.LogInformation("Consumidor de eventos de games parado");
        }

        public override void Dispose()
        {
            _channel?.Close();
            _connection?.Close();
            _channel?.Dispose();
            _connection?.Dispose();
            base.Dispose();
        }
    }
}