namespace LotteryDomain.Interfaces
{
    public interface ILottery
    {
        void Reset();
        bool PurchaseTickets(Player player, int numberOfTickets);
        LotteryResult DrawWinners();
        int TicketsCount { get; }
        decimal PricePool { get; }
    }
}