using Finstark.API.Data;
using Finstark.API.DTO;
using Finstark.API.Interface.Stock_Interface;

namespace Finstark.API.Respository
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDbContext _db;
        public StockRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Stock AddStock(CreateStockRequest createStockRequest)
        {
            var stock = new Stock()
            {

                CompanyName = createStockRequest.CompanyName,
                Price = createStockRequest.Price,
                Purchase = createStockRequest.Purchase,
                LastDividend = createStockRequest.LastDividend,
                Industry = createStockRequest.Industry,
                MarketCap = createStockRequest.MarketCap,
                Symbol = createStockRequest.Symbol
            };
            _db.Stocks.Add(stock);
            _db.SaveChanges();
            return stock;
        }

        public void DeleteStock(int id)
        {
            var stock = _db.Stocks.FirstOrDefault(x => x.Id == id); 
            if (stock != null)
            {
                throw new Exception("Id not found");
            }
            _db.Stocks.Remove(stock);
            _db.SaveChanges();
        }

        public StockDto GetById(int id)
        {
            var stock = _db.Stocks.FirstOrDefault(x => x.Id == id);
            if(stock == null)
            {
                throw new Exception("No Id found");
            }
            var stockdto = new StockDto()
            {
                CompanyName = stock.CompanyName,
                Price = stock.Price,
                Purchase = stock.Purchase,
                Industry = stock.Industry
            };
            return stockdto;
        }

        public List<Stock> GetStock()
        {
            var stock = _db.Stocks.ToList();
            return stock;
        }

        public void UpdateStock(int id, UpdateStockRequest updateStockRequest)
        {
            var stock = _db.Stocks.FirstOrDefault(n => n.Id == id);
            if(stock == null)
            {
                throw new Exception("Id not found");
            }
            stock.CompanyName = updateStockRequest.CompanyName;
            stock.Price = updateStockRequest.Price;
            stock.Purchase = updateStockRequest.Purchase;
            stock.LastDividend = updateStockRequest.LastDividend;
            stock.Industry = updateStockRequest.Industry;
            stock.MarketCap = updateStockRequest.MarketCap;
        }
    }
}
