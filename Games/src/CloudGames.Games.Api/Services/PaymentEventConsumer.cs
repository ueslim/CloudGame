using System.Text;
using System.Text.Json;
using CloudGames.Games.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CloudGames.Games.Api.Services;

public class PaymentEventConsumer : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PaymentEventConsumer> _logger;
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly string _queueName;

    public PaymentEventConsumer(
        IServiceProvider serviceProvider,
        ILogger<PaymentEventConsumer> logger,
        IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;

        var hostName = configuration["RabbitMQ:HostName"] ?? "localhost";
        var port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672");
        var userName = configuration["RabbitMQ:UserName"] ?? "guest";
        var password = configuration["RabbitMQ:Password"] ?? "guest";
        _queueName = configuration["Queues:Payments"] ?? "payments-events";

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

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Consumidor de eventos de pagamento iniciado - aguardando eventos na fila");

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
                var eventData = JsonSerializer.Deserialize<PaymentApprovedEvent>(message);

                if (eventData != null)
                {
                    _logger.LogInformation(
                        "Evento recebido - Usuario: {UserId}, Jogo: {GameId}, Valor pago: {Amount}",
                        eventData.UserId, eventData.GameId, eventData.Amount);

                    using var scope = _serviceProvider.CreateScope();
                    var gameService = scope.ServiceProvider.GetRequiredService<IGameService>();

                    await gameService.RegisterPurchaseAsync(eventData.GameId, eventData.UserId.ToString(), eventData.Amount);

                    _logger.LogInformation(
                        "Jogo {GameId} adicionado à biblioteca do usuario {UserId} com valor {Amount}",
                        eventData.GameId, eventData.UserId, eventData.Amount);

                    _channel.BasicAck(deliveryTag: deliveryTag, multiple: false);
                }
                else
                {
                    _logger.LogWarning("Mensagem inválida, descartando");
                    _channel.BasicAck(deliveryTag: deliveryTag, multiple: false);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar evento");
                _channel.BasicNack(deliveryTag: deliveryTag, multiple: false, requeue: true);
            }
        };

        _channel.BasicConsume(queue: _queueName, autoAck: false, consumer: consumer);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
        }

        _logger.LogInformation("Consumidor de eventos de pagamento parado");
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }

    private class PaymentApprovedEvent
    {
        public Guid PaymentId { get; set; }
        public Guid UserId { get; set; }
        public Guid GameId { get; set; }
        public decimal Amount { get; set; }
    }
}