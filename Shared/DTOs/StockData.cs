namespace Shared.DTOs
{
    public class StockData
    {

        public string Symbol { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public decimal Volume { get; set; }

        public DateTime Timestamp { get; set; }

        public decimal? High24h { get; set; }

        public decimal? Low24h { get; set; }

        public decimal? Change24h { get; set; }
    }
}
