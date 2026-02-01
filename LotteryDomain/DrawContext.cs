namespace LotteryDomain
{
    internal record DrawContext(IReadOnlyDictionary<Player, int> TicketBlocks, decimal PricePool, int InitialTicketsCount)
    {
        public int CurrentTicketsCount => TicketBlocks.Values.Sum();
    }
}