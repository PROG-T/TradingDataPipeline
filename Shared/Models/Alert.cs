
namespace Shared.Models
{
    public class Alert
    {
        public int Id { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string AlertType { get; set; } = string.Empty; // PRICE_ABOVE, PRICE_BELOW
        public decimal TargetValue { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? TriggeredAt { get; set; }
    }
}
