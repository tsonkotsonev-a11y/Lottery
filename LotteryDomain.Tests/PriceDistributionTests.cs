using LotteryDomain.Interfaces;
using NSubstitute;

namespace LotteryDomain.Tests
{
    public class PriceDistributionTests
    {
        [Fact]
        public void DrawWinnersForTier_FixedWinners_Success()
        {
            var randomGenerator = Substitute.For<IRandomGenerator>();
            randomGenerator.Next(Arg.Any<int>()).Returns(0, 1);
            var distribution = new PriceDistribution(randomGenerator);
            var priceTier = new PriceTier("TestTier", 50m, 2);

            int players = 5;
            List<Player> playerList;
            DrawContext context = PrepareData(players, 1, out playerList);

            WinsPerTier result = distribution.DrawWinnersForTier(priceTier, context);

            Assert.True(result.IsValid(players));

            Dictionary<Player, Win> expected = [];
            expected.Add(playerList[0], new Win(playerList[0], 1));
            expected.Add(playerList[1], new Win(playerList[1], 1));
            Assert.Equal(expected, result.WinsReport);

            // 50% of 50$ is 25$, 2 winning tickets for 12.5$
            Assert.Equal(12.5m, result.WinAmountPerTicket);
            Assert.Equal(25m, result.TotalWinAmount);
        }

        [Fact]
        public void DrawWinnersForTier_DrawnLastPlayerFirst_ResultIsSorted()
        {
            var randomGenerator = Substitute.For<IRandomGenerator>();
            randomGenerator.Next(Arg.Any<int>()).Returns(1, 4);
            var distribution = new PriceDistribution(randomGenerator);
            var priceTier = new PriceTier("TestTier", 50m, 2);

            int players = 5;
            List<Player> playerList;
            DrawContext context = PrepareData(players, 1, out playerList);

            WinsPerTier result = distribution.DrawWinnersForTier(priceTier, context);

            Assert.True(result.IsValid(players));

            Dictionary<Player, Win> expected = [];
            expected.Add(playerList[1], new Win(playerList[1], 1));
            expected.Add(playerList[4], new Win(playerList[4], 1));
            Assert.Equal(expected, result.WinsReport);

            // 50% of 50$ is 25$, 2 winning tickets for 12.5$
            Assert.Equal(12.5m, result.WinAmountPerTicket);
            Assert.Equal(25m, result.TotalWinAmount);
        }

        [Fact]
        public void DrawWinnersForTier_PercentageWinners_Success()
        {
            var randomGenerator = Substitute.For<IRandomGenerator>();
            randomGenerator.Next(Arg.Any<int>()).Returns(0, 1, 2);
            var distribution = new PriceDistribution(randomGenerator);
            PriceTier priceTier = new PriceTier("TestTier", 50m, 0, 60m);
            int players = 5;
            List<Player> playerList;
            DrawContext context = PrepareData(players, 1, out playerList);

            WinsPerTier result = distribution.DrawWinnersForTier(priceTier, context);

            Assert.True(result.IsValid(players));

            Dictionary<Player, Win> expected = [];
            expected.Add(playerList[0], new Win(playerList[0], 1));
            expected.Add(playerList[1], new Win(playerList[1], 1));
            expected.Add(playerList[2], new Win(playerList[2], 1));
            Assert.Equal(expected, result.WinsReport);

            // 50% of 50$ is 25$, 3 winning tickets for 8.33$ (rounded in House favor)
            Assert.Equal(8.33m, result.WinAmountPerTicket);
            Assert.Equal(24.99m, result.TotalWinAmount);
        }

        [Fact]
        public void DrawWinnersForTier_MultipleTicketsWinners_Success()
        {
            var randomGenerator = Substitute.For<IRandomGenerator>();
            randomGenerator.Next(Arg.Any<int>()).Returns(0, 1, 2, 3, 4);
            var distribution = new PriceDistribution(randomGenerator);
            PriceTier priceTier = new PriceTier("TestTier", 50m, 5, 0m);
            int tickets = 5;
            List<Player> playerList;
            DrawContext context = PrepareData(tickets, 3, out playerList);

            WinsPerTier result = distribution.DrawWinnersForTier(priceTier, context);

            Assert.True(result.IsValid(tickets));

            Dictionary<Player, Win> expected = [];
            expected.Add(playerList[0], new Win(playerList[0], 3));
            expected.Add(playerList[1], new Win(playerList[1], 2));
            Assert.Equal(expected, result.WinsReport);

            // 50% of 50$ is 25$, 5 winning tickets for 5$
            Assert.Equal(5m, result.WinAmountPerTicket);
            Assert.Equal(25m, result.TotalWinAmount);
        }

        private static DrawContext PrepareData(int tickets, int ticketsPerPlayer, out List<Player> playerList)
        {
            Dictionary<Player, int> ticketBlocks = [];
            playerList = [];
            for (int i = 0; i < tickets; i++)
            {
                Player player = new Player(i + 1, $"Player {i + 1}");
                playerList.Add(player);
                ticketBlocks.Add(player, ticketsPerPlayer);
            }
            // PricePool is 10$ per ticket
            return new DrawContext(ticketBlocks, tickets * 10, tickets);
        }
    }
}