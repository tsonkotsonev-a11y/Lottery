namespace LotteryDomain.Interfaces
{
    public interface IRandomGenerator
    {
        int Next(int maxExclusive);
        int Next(int minInclusive, int maxExclusive);
    }
}
