namespace LotteryDomain.Interfaces
{
    public interface IAppSettings
    {
        public IEnumerable<PriceTier> PriceTiers { get; }
        public decimal TicketPrice { get; }
        public decimal PlayersStartingBalance { get; }
    }
}
