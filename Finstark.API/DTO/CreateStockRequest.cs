namespace Finstark.API.DTO
{
    public class CreateStockRequest
    {
        public string Symbol { get; set; }

        public string CompanyName { get; set; }

        public decimal Price { get; set; }

        public decimal Purchase { get; set; }

        public decimal LastDividend { get; set; }

        public string Industry { get; set; }

        public long MarketCap { get; set; }
    }
}
