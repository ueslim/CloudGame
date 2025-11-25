namespace CloudGames.BFF.Orders.DTOs
{
    public class InitiatePaymentRequestDto
    {
        public Guid GameId { get; set; }
        public Decimal Amount { get; set; }
    }
}