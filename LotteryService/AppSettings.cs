using LotteryDomain;
using LotteryDomain.Interfaces;

namespace LotteryService
{
    public class AppSettings : IAppSettings
    {
        public required IEnumerable<PriceTier> PriceTiers { get; set; }
        public decimal TicketPrice { get; set;  }
        public decimal PlayersStartingBalance { get; set; }
    }
}
