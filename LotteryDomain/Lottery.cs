using LotteryDomain.Interfaces;

namespace LotteryDomain;

public class Lottery : ILottery
{
    private Dictionary<Player, int>? _ticketsBlocks;
    private readonly IAppSettings _appSettings;
    private readonly IRandomGenerator _randomGenerator;

    public decimal PricePool { get; private set; }
    public int TicketsCount => _ticketsBlocks!.Values.Sum();

    public Lottery(IAppSettings appSettings, IRandomGenerator randomGenerator)
    {
        _appSettings = appSettings;
        if (_appSettings.PriceTiers.Any() == false)
            throw new ArgumentException("At least one price tier must be defined.", nameof(appSettings));

        if (_appSettings.PriceTiers.Sum(x => x.PoolPercentage) > 100m)
            throw new ArgumentException("The sum of all price tiers percentages must be less or equal to 100.", nameof(appSettings));

        if (_appSettings.TicketPrice < 0)
            throw new ArgumentException("Ticket price should be positive.", nameof(appSettings));

        Reset();
        _randomGenerator = randomGenerator;
    }

    public void Reset()
    {
        _ticketsBlocks = new Dictionary<Player, int>(16);
        PricePool = 0m;
    }

    public bool PurchaseTickets(Player player, int numberOfTickets)
    {
        if (_ticketsBlocks == null)
            throw new InvalidOperationException("Winners have already been drawn.");

        decimal totalCost = _appSettings.TicketPrice * numberOfTickets;
        if (player.Balance < totalCost)
            return false;

        player.Balance -= totalCost;
        PricePool += totalCost;

        if (_ticketsBlocks.ContainsKey(player))
        {
            _ticketsBlocks[player] += numberOfTickets;
        }
        else
        {
            _ticketsBlocks.Add(player, numberOfTickets);
        }
        return true;
    }

    public LotteryResult DrawWinners()
    {
        if (_ticketsBlocks == null)
            throw new InvalidOperationException("Winners have already been drawn.");

        if (TicketsCount == 0)
            throw new InvalidOperationException("No tickets sold.");

        PriceDistribution tierDistribution = new(_randomGenerator);
        var context = new DrawContext(_ticketsBlocks, PricePool, TicketsCount);

        List<WinsPerTier> winsPerTierList = [];
        decimal totalPriceAmount = 0m;
        foreach (var tier in _appSettings.PriceTiers)
        {
            WinsPerTier winsPerTier = tierDistribution.DrawWinnersForTier(tier, context);
            winsPerTierList.Add(winsPerTier);
            totalPriceAmount += winsPerTier.TotalWinAmount;

            // Remove winning tickets from the tickets pool and give price to players
            foreach (Win win in winsPerTier.WinsReport.Values)
            {
                win.Player.Balance += win.WinningTickets * winsPerTier.WinAmountPerTicket;
                _ticketsBlocks[win.Player]--;
                if (_ticketsBlocks[win.Player] == 0)
                {
                    _ticketsBlocks.Remove(win.Player);
                }
            }
        }

        // Nullify _ticketsBlocks to avoid invalid state
        _ticketsBlocks = null;
        return new LotteryResult(PricePool - totalPriceAmount, winsPerTierList);
    }
}