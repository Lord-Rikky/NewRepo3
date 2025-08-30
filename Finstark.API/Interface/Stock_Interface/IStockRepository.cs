using Finstark.API.Data;
using Finstark.API.DTO;

namespace Finstark.API.Interface.Stock_Interface
{
    public interface IStockRepository
    {
        List<Stock> GetStock();
        Stock AddStock(CreateStockRequest createStockRequest);
        StockDto GetById(int id);
        void UpdateStock(int id, UpdateStockRequest updateStockRequest);
        void DeleteStock(int id);
    }
}
