

namespace Shared.Events
{
    public class TechnicalIndicatorCalculated
    {
        public string Symbol { get; set; } = string.Empty;
        public string IndicatorType { get; set; } = string.Empty;
        public decimal Value { get; set; }
        public DateTime Timestamp { get; set; }
        public int Period { get; set; }
    }
}
