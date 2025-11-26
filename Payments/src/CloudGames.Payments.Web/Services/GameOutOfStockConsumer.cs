using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using CloudGames.Payments.Domain.Events;
using CloudGames.Payments.Domain.Repositories;
using System.Text.Json;

namespace CloudGames.Payments.Web.Services
{
    public class GameOutOfStockConsumer : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<GameOutOfStockConsumer> _logger;
        private readonly QueueClient _queueClient;

        public GameOutOfStockConsumer(
            IServiceProvider serviceProvider,
            ILogger<GameOutOfStockConsumer> logger,
            IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;

            var storageConn = configuration.GetConnectionString("Storage") ?? "UseDevelopmentStorage=true";
            var queueName = configuration["Queues:Games"] ?? "games-events";

            _queueClient = new QueueClient(storageConn, queueName, new QueueClientOptions
            {
                MessageEncoding = QueueMessageEncoding.Base64
            });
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

            // pequeno delay para garantir que a app subiu
            await Task.Delay(3000, stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await _queueClient.CreateIfNotExistsAsync(cancellationToken: stoppingToken);

                    QueueMessage[]? messages;
                    try
                    {
                        var response = await _queueClient.ReceiveMessagesAsync(
                            maxMessages: 10,
                            cancellationToken: stoppingToken);

                        messages = response.Value;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Erro ao receber mensagens da fila de games");
                        await Task.Delay(5000, stoppingToken);
                        continue;
                    }

                    if (messages == null || messages.Length == 0)
                    {
                        await Task.Delay(2000, stoppingToken);
                        continue;
                    }

                    foreach (var message in messages)
                    {
                        try
                        {
                            var eventData = message.Body.ToObjectFromJson<GameOutOfStockEvent>();

                            if (eventData == null)
                            {
                                _logger.LogWarning("Mensagem inválida recebida na fila de games. MessageId={MessageId}", message.MessageId);

                                await _queueClient.DeleteMessageAsync(message.MessageId, message.PopReceipt, stoppingToken);

                                continue;
                            }

                            //  GUARDA: só processa se tiver cara de GameOutOfStockEvent
                            if (eventData.TriedAt == default || eventData.GameId == Guid.Empty || string.IsNullOrWhiteSpace(eventData.UserId))
                            {
                                _logger.LogWarning(
                                    "Mensagem ignorada (não parece um GameOutOfStock válido). MessageId={MessageId}",
                                    message.MessageId);

                                await _queueClient.DeleteMessageAsync(
                                    message.MessageId,
                                    message.PopReceipt,
                                    stoppingToken);

                                continue;
                            }

                            using var scope = _serviceProvider.CreateScope();
                            var repo = scope.ServiceProvider.GetRequiredService<IPaymentRepository>();
                            var eventStore = scope.ServiceProvider.GetRequiredService<IEventStore>();

                            var userId = Guid.Parse(eventData.UserId);

                            // pega o último pagamento aprovado do usuário para esse jogo
                            var payment = await repo.GetLastApprovedPaymentAsync(
                                userId,
                                eventData.GameId,
                                stoppingToken);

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

                                _logger.LogInformation(
                                    "Pagamento {PaymentId} reembolsado por falta de estoque",
                                    payment.Id);
                            }
                            else
                            {
                                _logger.LogWarning(
                                    "Nenhum pagamento aprovado encontrado para UserId={UserId}, GameId={GameId}",
                                    eventData.UserId,
                                    eventData.GameId);
                            }

                            // ✅ sempre remove a mensagem, deu bom ou ruim
                            await _queueClient.DeleteMessageAsync(
                                message.MessageId,
                                message.PopReceipt,
                                stoppingToken);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(
                                ex,
                                "Erro ao processar GameOutOfStock. MessageId={MessageId}",
                                message.MessageId);

                            // mesmo com erro, remove para não entrar em loop infinito
                            await _queueClient.DeleteMessageAsync(
                                message.MessageId,
                                message.PopReceipt,
                                stoppingToken);
                        }
                    }

                    _logger.LogInformation(
                        "Processadas {Count} mensagem(ns) da fila de games",
                        messages.Length);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro no loop principal do GameOutOfStockConsumer");
                    await Task.Delay(5000, stoppingToken);
                }
            }

            _logger.LogInformation("Consumidor de eventos de games parado");
        }
    }
}