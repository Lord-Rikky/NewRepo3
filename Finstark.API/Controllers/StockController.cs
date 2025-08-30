using Finstark.API.Data;
using Finstark.API.DTO;
using Finstark.API.Interface.Stock_Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Finstark.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : ControllerBase
    {
        public readonly IStockRepository _stockRepository;
        public StockController(IStockRepository stockRepository)
        {
            _stockRepository = stockRepository;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var stock = _stockRepository.GetStock();
            return Ok(stock);
        }

        [HttpPost]
        public IActionResult Post([FromBody] CreateStockRequest createStockRequest)
        {
            var stock = _stockRepository.AddStock(createStockRequest);
            return Ok(stock);
        }

        [HttpGet("{id}")]
        public IActionResult Get([FromRoute]int id)
        {
            var check = _stockRepository.GetById(id);
            return Ok(check);
        }

        [HttpPut("{id}")]
        public IActionResult Updatestock([FromRoute] int id, [FromBody] UpdateStockRequest updateStockRequest)
        {
            _stockRepository.UpdateStock(id, updateStockRequest);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Deletestock([FromRoute] int id)
        {
            _stockRepository.DeleteStock(id);
            return NoContent();
        }
    }
}
