namespace LotteryDomain.Tests
{
    public class PriceTierTests
    {
        [Fact]
        public void GetWinnersCount_FixedWinnersCount_Success()
        {
            var tier = new PriceTier("TestTier", 10m, 2, 0);

            int result = tier.GetWinnersCount(10);

            Assert.Equal(2, result);
        }

        [Fact]
        public void GetWinnersCount_PercentageWinnersCount_Success()
        {
            var tier = new PriceTier("TestTier", 10m, 0, 30m);

            int result = tier.GetWinnersCount(11);

            Assert.Equal(3, result);
        }

        [Fact]
        public void GetWinnersCount_BothZero_Exception()
        {
            var tier = new PriceTier("TestTier", 10m, 0, 0m);

            Assert.Throws<ArgumentException>(() => tier.GetWinnersCount(10));
        }

        [Fact]
        public void GetWinnersCount_BothPositive_Exception()
        {
            var tier = new PriceTier("TestTier", 10m, 1, 8m);

            Assert.Throws<ArgumentException>(() => tier.GetWinnersCount(10));
        }

        [Theory]
        [InlineData(-1, 1)]
        [InlineData(1, -0.1)]
        [InlineData(-3, -5)]
        public void GetWinnersCount_Negative_Exception(int winners, decimal winnersPercentage)
        {
            var tier = new PriceTier("TestTier", 10m, winners, winnersPercentage);

            Assert.Throws<ArgumentException>(() => tier.GetWinnersCount(10));
        }
    }
}
