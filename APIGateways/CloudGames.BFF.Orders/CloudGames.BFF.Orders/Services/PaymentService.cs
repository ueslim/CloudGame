using CloudGames.BFF.Orders.DTOs;
using CloudGames.BFF.Orders.Settings;
using Microsoft.Extensions.Options;

namespace CloudGames.BFF.Orders.Services
{
    public interface IPaymentService
    {
        public Task<PaymentResponseDto> Initiate(InitiatePaymentRequestDto dto, string? userId);
    }

    public class PaymentService : Service, IPaymentService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(HttpClient httpClient, IOptions<AppServicesSettings> settings, ILogger<PaymentService> logger)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(settings.Value.PaymentUrl);
            _logger = logger;
        }

        public async Task<PaymentResponseDto> Initiate(InitiatePaymentRequestDto dto, string? userId)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto));

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/payments")
            {
                Content = GetContent(dto)
            };

            if (!string.IsNullOrWhiteSpace(userId))
                request.Headers.Add("userId", userId);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Erro ao iniciar pagamento. Status: {Status}", response.StatusCode);
                throw new HttpRequestException($"Falha ao iniciar pagamento. StatusCode: {response.StatusCode}");
            }

            return await DeserializeResponseObject<PaymentResponseDto>(response);
        }
    }
}