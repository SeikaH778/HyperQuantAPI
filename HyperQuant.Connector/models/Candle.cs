

namespace HyperQuant.Connector.models
{
    public class Candle
    {
        /// Валютная пара
        public string Pair { get; set; }

        /// Цена открытия
        public decimal OpenPrice { get; set; }
        /// Максимальная цена
        public decimal HighPrice { get; set; }

        /// Минимальная цена
        public decimal LowPrice { get; set; }

        /// Цена закрытия
        public decimal ClosePrice { get; set; }
        
        /// Partial (Общая сумма сделок)
        public decimal TotalPrice { get; set; }

        /// Partial (Общий объем)
        public decimal TotalVolume { get; set; }

        
        /// Время
        public DateTimeOffset OpenTime { get; set; }

    }
}
