namespace LotteryDomain;

public record LotteryResult(decimal HouseProfit, IEnumerable<WinsPerTier> WinsPerTiers); 