using LotteryDomain.Interfaces;

namespace LotteryService
{
    public class RandomGenerator : IRandomGenerator
    {
        public int Next(int maxExclusive)
        {
            return Random.Shared.Next(maxExclusive);
        }

        public int Next(int minInclusive, int maxExclusive)
        {
            return Random.Shared.Next(minInclusive, maxExclusive);
        }
    }
}