using LotteryDomain.Interfaces;
using NSubstitute;

namespace LotteryDomain.Tests
{
    public class LotteryTests
    {
        [Fact]
        public void PurchaseTickets_TwoPlayers_BalancesAreUpdated()
        {
            Player player1, player2;
            Lottery lottery = PrepareSimpleLottery(out player1, out player2);

            lottery.PurchaseTickets(player1, 1);
            lottery.PurchaseTickets(player2, 2);

            Assert.Equal(9, player1.Balance);
            Assert.Equal(8, player2.Balance);
        }

        [Fact]
        public void DrawWinners_OneTicketWins_BalancesAreUpdated()
        {
            Player player1, player2;
            Lottery lottery = PrepareSimpleLottery(out player1, out player2);
            lottery.PurchaseTickets(player1, 1);
            lottery.PurchaseTickets(player2, 2);

            LotteryResult result = lottery.DrawWinners();

            Assert.Single(result.WinsPerTiers);
            // 3 Tickets purchased, Player 1 wins 50% - 1.5$ the rest is house profit
            Assert.Equal(1.5m, result.HouseProfit);
            WinsPerTier wins = result.WinsPerTiers.First();
            Assert.Equal(1.5m, wins.WinAmountPerTicket);
            Assert.Equal(1.5m, wins.TotalWinAmount);
            Dictionary<Player, Win> expectedDict = [];
            expectedDict.Add(player1, new Win(player1, 1));
            Assert.Equal(expectedDict, wins.WinsReport);
            Assert.Equal(10.5m, player1.Balance);
            Assert.Equal(8m, player2.Balance);
        }

        [Fact]
        public void DrawWinners_NoTickets_Exception()
        {
            Player player1, player2;
            Lottery lottery = PrepareSimpleLottery(out player1, out player2);
            Assert.Throws<InvalidOperationException>(lottery.DrawWinners);
        }

        [Fact]
        public void DrawWinners_SecondCall_Exception()
        {
            Player player1, player2;
            Lottery lottery = PrepareSimpleLottery(out player1, out player2);
            lottery.PurchaseTickets(player1, 1);
            lottery.PurchaseTickets(player2, 2);

            lottery.DrawWinners();
            Assert.Throws<InvalidOperationException>(lottery.DrawWinners);
        }

        [Fact]
        public void PurchaseTickets_AfterDrawWinners_Exception()
        {
            Player player1, player2;
            Lottery lottery = PrepareSimpleLottery(out player1, out player2);
            lottery.PurchaseTickets(player1, 1);
            lottery.PurchaseTickets(player2, 2);

            lottery.DrawWinners();
            Assert.Throws<InvalidOperationException>(() => lottery.PurchaseTickets(player1, 1));
        }

        [Fact]
        public void DrawWinners_ThreeTiers_Success()
        {
            // Arrange
            var appSettings = Substitute.For<IAppSettings>();
            List<PriceTier> priceTiers = [];
            priceTiers.Add(new PriceTier("Grand Pice", 50m, 1));
            priceTiers.Add(new PriceTier("Second Tier", 30m, 0, 10m));
            priceTiers.Add(new PriceTier("Third Tier", 10m, 0, 20m));
            appSettings.PriceTiers.Returns(priceTiers);
            appSettings.TicketPrice.Returns(1m);
            var randomGenerator = Substitute.For<IRandomGenerator>();
            randomGenerator.Next(Arg.Any<int>()).Returns(0, 4, 0, 3);
            Player player1 = new Player(1, "Player 1", 10);
            Player player2 = new Player(2, "Player 2", 10);
            var lottery = new Lottery(appSettings, randomGenerator); 
            lottery.PurchaseTickets(player1, 5);
            lottery.PurchaseTickets(player2, 5);

            // Act
            LotteryResult result = lottery.DrawWinners();

            // Assert
            Assert.Equal(3, result.WinsPerTiers.Count());
            // 10 Tickets purchased, Player 1 wins Grand price 5$, Player 2 wins Second tier (3$), Player 1 wins 2 tickets from Third tier (0.5$+0.5$)
            // Total prices - 9$, House profit - 1$
            Assert.Equal(1m, result.HouseProfit);
            WinsPerTier first = result.WinsPerTiers.First();
            WinsPerTier second = result.WinsPerTiers.Skip(1).First();
            WinsPerTier third = result.WinsPerTiers.Skip(2).First();

            Dictionary<Player, Win> expectedDict = [];
            expectedDict.Add(player1, new Win(player1, 1));
            Assert.Equal(expectedDict, first.WinsReport);
            Assert.Equal(priceTiers[0], first.Tier);
            Assert.Equal(5m, first.WinAmountPerTicket);

            expectedDict.Clear();
            expectedDict.Add(player2, new Win(player2, 1));
            Assert.Equal(expectedDict, second.WinsReport);
            Assert.Equal(priceTiers[1], second.Tier);
            Assert.Equal(3m, second.WinAmountPerTicket);

            expectedDict.Clear();
            expectedDict.Add(player1, new Win(player1, 2));
            Assert.Equal(expectedDict, third.WinsReport);
            Assert.Equal(priceTiers[2], third.Tier);
            Assert.Equal(0.5m, third.WinAmountPerTicket);
            Assert.Equal(1m, third.TotalWinAmount);

            Assert.Equal(11m, player1.Balance);
            Assert.Equal(8m, player2.Balance);
        }

        private static Lottery PrepareSimpleLottery(out Player player1, out Player player2)
        {
            var appSettings = Substitute.For<IAppSettings>();
            List<PriceTier> priceTiers = [];
            priceTiers.Add(new PriceTier("TestTier", 50m, 1));
            appSettings.PriceTiers.Returns(priceTiers);
            appSettings.TicketPrice.Returns(1m);
            var randomGenerator = Substitute.For<IRandomGenerator>();
            randomGenerator.Next(Arg.Any<int>()).Returns(0);
            player1 = new Player(1, "Player 1", 10);
            player2 = new Player(2, "Player 2", 10);
            return new Lottery(appSettings, randomGenerator);
        }
    }
}