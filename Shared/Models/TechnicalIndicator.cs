
namespace Shared.Models
{
    public class TechnicalIndicator
    {
        public int Id { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string IndicatorType { get; set; } = string.Empty; // SMA, EMA, RSI
        public decimal Value { get; set; }
        public DateTime Timestamp { get; set; }
        public int Period { get; set; }
    }
}
