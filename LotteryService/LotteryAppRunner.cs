using LotteryDomain;
using LotteryDomain.Interfaces;
using System.Globalization;

namespace LotteryService
{
    public class LotteryAppRunner
    {
        private readonly IAppSettings _appSettings;
        private readonly IRandomGenerator _randomGenerator;
        private readonly Func<ILottery> _lotteryFactory;
        private const int cpuPlayersTicketsLoan = 5;

        private readonly List<Player> _cpuPlayers;

        public LotteryAppRunner(IAppSettings settings, IRandomGenerator randomGenerator, Func<ILottery> lotteryFactory)
        {
            _appSettings = settings;
            if (_appSettings.PlayersStartingBalance <= 0)
                throw new ArgumentException("Players starting balance should be positive.");

            _randomGenerator = randomGenerator;
            _lotteryFactory = lotteryFactory;
            _cpuPlayers = new List<Player>(14);
        }

        public void Run()
        {
            // Setting culture to enforce $ currency sign
            CultureInfo.CurrentCulture = new CultureInfo("en-US");

            Player player1 = new Player(1, "Player 1", _appSettings.PlayersStartingBalance);
            bool firstTime = true;
            Console.WriteLine($"Welcome to the Bede Lottery, {player1.Name}!");

            while (player1.Balance >= _appSettings.TicketPrice)
            {
                ShowPlayerBalance(player1, firstTime);
                firstTime = false;

                ILottery lottery = _lotteryFactory();

                int numberOfTickets = PromptAndPurchaseTickets(player1, lottery);

                // Generate CPU players
                int cpuPlayersCount = _randomGenerator.Next(9, 15);
                GenerateCpuPlayers(cpuPlayersCount);
                for (int i = 0; i < cpuPlayersCount; i++)
                {
                    Player cpuPlayer = _cpuPlayers[i];
                    decimal cpuPlayerBalance = cpuPlayer.Balance;
                    if (cpuPlayerBalance < _appSettings.TicketPrice)
                    {
                        // Give cpuPlayer loan. As future improvement this may be changed to replacing with new player, tracking loans / etc. 
                        cpuPlayerBalance = _appSettings.TicketPrice * cpuPlayersTicketsLoan;
                        cpuPlayer.Balance = cpuPlayerBalance;
                    }
                    int maximum = Math.Min(10, (int)(cpuPlayerBalance / _appSettings.TicketPrice));
                    int cpuTickets = _randomGenerator.Next(1, maximum + 1);
                    lottery.PurchaseTickets(cpuPlayer, cpuTickets);
                }

                LotteryResult result = lottery.DrawWinners();
                ShowResults(cpuPlayersCount, result);
            }
            ShowGameEnd();
        }

        private int PromptAndPurchaseTickets(Player player1, ILottery lottery)
        {
            int numberOfTickets;
            do
            {
                Console.WriteLine($"Ticket price: {_appSettings.TicketPrice:C} each");
                Console.WriteLine();
                Console.WriteLine($"How many tickets would you like to purchase {player1.Name}? (maximum is 10)");
                string tickets = Console.ReadLine() ?? "0";
                int.TryParse(tickets, out numberOfTickets);
                if (numberOfTickets > 0)
                {
                    if (numberOfTickets <= 10)
                    {
                        if (lottery.PurchaseTickets(player1, numberOfTickets) == false)
                            Console.WriteLine("You do not have enough balance to purchase that many tickets.");
                    }
                    else
                    {
                        Console.WriteLine("Maximum tickets is 10!");
                    }
                }
            }
            while (lottery.TicketsCount == 0);
            return numberOfTickets;
        }

        private static void ShowGameEnd()
        {
            Console.WriteLine("Your balance is too low!");
            Console.WriteLine("Press Enter to exit.");
            Console.ReadLine();
        }

        private void GenerateCpuPlayers(int count)
        {
            // Generate additional players if needed
            for (int i = Math.Max(0, _cpuPlayers.Count); i < count; i++)
            {
                // Cpu players start from Player2
                int index = i + 2;
                Player cpuPlayer = new Player(index, $"Player {index}", _appSettings.PlayersStartingBalance);
                _cpuPlayers.Add(cpuPlayer);
            }
        }

        private static void ShowResults(int cpuPlayersCount, LotteryResult result)
        {
            Console.WriteLine();
            Console.WriteLine($"{cpuPlayersCount} other CPU players purchased tickets.");
            Console.WriteLine();
            Console.WriteLine("Ticket Draw Results:");

            foreach (var winsPerTier in result.WinsPerTiers)
                Console.WriteLine(winsPerTier);

            Console.WriteLine();
            Console.WriteLine("Congratulations to the winners!");
            Console.WriteLine();
            Console.WriteLine($"House Profit: {result.HouseProfit:C}");
        }

        private static void ShowPlayerBalance(Player player1, bool firstTime)
        {
            Console.WriteLine();
            Console.WriteLine($"Your {(firstTime ? "starting " : string.Empty)}balance is: {player1.Balance:C}");
        }
    }
}