using LotteryDomain.Interfaces;

namespace LotteryDomain
{
    internal class PriceDistribution 
    {
        private readonly IRandomGenerator _randomGenerator;

        internal PriceDistribution(IRandomGenerator randomGenerator)
        {
            _randomGenerator = randomGenerator;
        }

        internal WinsPerTier DrawWinnersForTier(PriceTier tier, DrawContext context)
        {
            decimal tierPool = (tier.PoolPercentage / 100m) * context.PricePool;
            int winnersCount = tier.GetWinnersCount(context.InitialTicketsCount);
            if (winnersCount == 0)
            {
                // Empty result
                return new WinsPerTier(tier, 0);
            }
            // The win amount is rounded down to cents in House's favor
            decimal winAmountPerTicket = Math.Round(tierPool / winnersCount, 2, MidpointRounding.ToZero);
            var winsPerTier = new WinsPerTier(tier, winAmountPerTicket);
            int ticketsCount = context.CurrentTicketsCount;

            // We need unique and sorted winningIndexes
            SortedSet<int> winningIndexes = [];
            while (winningIndexes.Count < winnersCount)
            {
                int winningTicketIndex = _randomGenerator.Next(ticketsCount);
                winningIndexes.Add(winningTicketIndex);
            }

            foreach (int winningIndex in winningIndexes)
            {
                Player winningPlayer = GetBlockByTicketIndex(winningIndex, context.TicketBlocks);
                winsPerTier.AddWinningTicket(winningPlayer);
            }

            if (winsPerTier.IsValid(context.InitialTicketsCount) == false)
                throw new ApplicationException("Generated WinsPerTier is invalid");
            return winsPerTier;
        }

        private static Player GetBlockByTicketIndex(int ticketIndex, IReadOnlyDictionary<Player, int> ticketBlocks)
        {
            int currentIndex = 0;

            foreach (var block in ticketBlocks)
            {
                currentIndex += block.Value;
                if (ticketIndex < currentIndex)
                    return block.Key;
            }

            throw new InvalidOperationException("Ticket index out of range.");
        }
    }
}