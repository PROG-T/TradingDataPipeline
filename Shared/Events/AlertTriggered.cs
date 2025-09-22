

namespace Shared.Events
{
    public class AlertTriggered
    {
        public int AlertId { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string AlertType { get; set; } = string.Empty;
        public decimal TargetValue { get; set; }
        public decimal CurrentValue { get; set; }
        public DateTime TriggeredAt { get; set; }
    }
}
