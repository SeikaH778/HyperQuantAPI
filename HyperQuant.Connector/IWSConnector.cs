using HyperQuant.Connector.models;

namespace ConnectorTest
{
    public interface IWSConnector
    {
        event Action<Trade> NewBuyTrade;
        event Action<Trade> NewSellTrade;
        Task SubscribeTrades(string pair, int maxCount = 100);
        Task UnsubscribeTrades(string pair, CancellationToken cancellationToken);

        event Action<Candle> CandleSeriesProcessing;
        Task SubscribeCandles(string pair, int periodInSec, DateTimeOffset? from = null, DateTimeOffset? to = null, long? count = 0);
        Task UnsubscribeCandles(string pair);

    }
}
