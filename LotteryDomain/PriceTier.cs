namespace LotteryDomain;

public readonly record struct PriceTier(string Name, decimal PoolPercentage, int Winners, decimal WinnersPercentage = 0m)
{
    // This is a good candidate for base class/interface with two derived classes like FixedWinnersTier and PercentageWinnersTier offering more extendability but until there are more cases and as the complexity is justified I prefer to keep it simple.
    public int GetWinnersCount(int totalTicketsSold)
    {
        if (Winners < 0)
            throw new ArgumentException($"Value cannot be negative", nameof(Winners));
        if (WinnersPercentage < 0)
            throw new ArgumentException($"Value cannot be negative", nameof(WinnersPercentage));

        if (Winners == 0 && WinnersPercentage == 0m)
            throw new ArgumentException($"{nameof(Winners)} and {nameof(WinnersPercentage)} cannot be both zero.");
        if (Winners > 0 && WinnersPercentage > 0m)
            throw new ArgumentException($"{nameof(Winners)} or {nameof(WinnersPercentage)} should be zero.");

        return WinnersPercentage > 0m
            ? (int)(totalTicketsSold * WinnersPercentage / 100m)
            : Winners;
    }
}