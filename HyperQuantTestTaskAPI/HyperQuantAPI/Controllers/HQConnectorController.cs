using Microsoft.AspNetCore.Mvc;
using HyperQuant.Connector;
namespace HyperQuantAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class HQConnectorController : ControllerBase
{
    private readonly HyperQuantConnector connector;
    public HQConnectorController(HyperQuantConnector _connector)
    {
        connector = _connector;
    }
   [HttpGet("GetNewTrades")]
   public async Task<IActionResult> GetNewTradesAsync(string pair, int maxCount) 
   {
       try
       {
           var result  = await connector.GetNewTradesAsync(pair, maxCount);
           return Ok(result);
       }
       catch (Exception e)
       {
           return StatusCode(500, e.Message);
       }
       
   }
   [HttpGet("GetCandleSeries")]
   public async Task<IActionResult> GetCandleSeriesAsync(string pair, int periodInSec, DateTimeOffset? from, DateTimeOffset? to = null, long? count = 0) 
   {
       try
       {
           var result  = await connector.GetCandleSeriesAsync(pair, periodInSec, from, to, count);
           return Ok(result);
       }
       catch (Exception e)
       {
           return StatusCode(500, e.Message);
       }
   }
   [HttpGet("GetNewTickers")]
   public async Task<IActionResult> GetNewTickersAsync(string symbol) 
   {
       try
       {
           var result  = await connector.GetNewTickersAsync(symbol);
           return Ok(result);
       }
       catch (Exception e)
       {
           return StatusCode(500, e.Message);
       }
       
   }
}