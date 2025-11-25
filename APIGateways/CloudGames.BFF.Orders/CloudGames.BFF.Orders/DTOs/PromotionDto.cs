namespace CloudGames.BFF.Orders.DTOs
{
    public class PromotionDto
    {
        public Guid Id { get; set; }
        public Guid GameId { get; set; }
        public decimal DiscountPercentage { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}