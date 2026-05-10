using HyperQuant.Connector.models;
namespace HyperQuant.Connector;

public interface IRestConnector
{
    Task<IEnumerable<Trade>> GetNewTradesAsync(string pair, int maxCount);
    Task <Ticker> GetNewTickersAsync(string symbol);
    Task<IEnumerable<Candle>> GetCandleSeriesAsync(string pair, int periodInSec, DateTimeOffset? from, DateTimeOffset? to = null, long? count = 0);
}