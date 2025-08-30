namespace Finstark.API.Data
{
    public class Stock
    {
        public int Id { get; set; }

        public string Symbol { get; set; }

        public string CompanyName { get; set; }

        public decimal Price { get; set; }

        public decimal Purchase { get; set; }

        public decimal LastDividend { get; set; }

        public string Industry { get; set; }

        public long MarketCap { get; set; }

        public List<Comment> Comment { get; set; } = new List<Comment>();
    }
}
