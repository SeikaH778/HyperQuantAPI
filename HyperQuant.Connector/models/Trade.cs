

namespace HyperQuant.Connector.models
{
    public class Trade
    {
        /// Валютная пара
        public string Pair { get; set; }
        /// Цена трейда
        public decimal Price { get; set; }
        /// Объем трейда
        public decimal Amount { get; set; }

        /// Направление (buy/sell)
        public string Side { get; set; }
        /// Время трейда
        public DateTimeOffset Time { get; set; }
        /// Id трейда
        public string Id { get; set; }

    }
}
