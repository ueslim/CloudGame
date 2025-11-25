using CloudGames.BFF.Orders.DTOs;
using CloudGames.BFF.Orders.Services;
using Microsoft.AspNetCore.Mvc;

namespace CloudGames.BFF.Orders.Controllers;

[ApiController]
[Route("bff/api/orders")]
public class OrderController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly ICatalogService _catalogService;
    private readonly ILogger<OrderController> _logger;

    public OrderController(IPaymentService paymentService, ICatalogService catalogService, ILogger<OrderController> logger)
    {
        _paymentService = paymentService;
        _catalogService = catalogService;
        _logger = logger;
    }

    /// <summary>
    /// Compra um jogo para o usuário (inicia processo de pagamento)
    /// </summary>
    [HttpPost("{id}/purchase")]
    public async Task<IActionResult> Buy(Guid id, [FromHeader] string? userId)
    {
        userId ??= "dev-user-001";

        var game = await _catalogService.GetById(id);

        if (game == null)
        {
            _logger.LogWarning("Jogo {GameId} não encontrado para compra", id);
            return NotFound(new { mensagem = "Jogo não encontrado" });
        }

        var amount = game.PromotionalPrice ?? game.Price ?? 0;

        var request = new InitiatePaymentRequestDto
        {
            GameId = id,
            Amount = amount
        };

        try
        {
            var result = await _paymentService.Initiate(request, userId);

            _logger.LogInformation("Pagamento iniciado. UserId={UserId}, GameId={GameId}, Amount={Amount}, PaymentId={PaymentId}", userId, id, amount, result.PaymentId);

            return Ok(new { result.PaymentId });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex,
                "Erro ao chamar API de Pagamentos. UserId={UserId}, GameId={GameId}",
                userId, id);

            return StatusCode(502, new { mensagem = "Falha ao se comunicar com o serviço de pagamentos" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Erro inesperado ao processar compra. UserId={UserId}, GameId={GameId}",
                userId, id);

            return StatusCode(500, new { mensagem = "Erro interno ao processar compra" });
        }
    }
}