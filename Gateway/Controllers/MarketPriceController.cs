using Microsoft.AspNetCore.Mvc;
using Gateway.Models;

namespace Gateway.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MarketPriceController : ControllerBase
{
    [HttpGet]
    public IActionResult GetCurrentPrice([FromQuery] GetPriceQueryOperationModel request)
    {
        return Ok($"Вы запросили цену для {request.PairName} на бирже {request.ExchangeName}");
    }
}