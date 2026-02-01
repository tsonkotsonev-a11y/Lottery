namespace LotteryDomain;

public class WinsPerTier
{
    private readonly Dictionary<Player, Win> _winsReport;

    public IReadOnlyDictionary<Player, Win> WinsReport => _winsReport;
    public PriceTier Tier { get; }
    public decimal WinAmountPerTicket { get; }
    public decimal TotalWinAmount => WinAmountPerTicket * _winsReport.Values.Sum(x => x.WinningTickets);

    public WinsPerTier(PriceTier tier, decimal winAmountPerTicket)
    {
        Tier = tier;
        WinAmountPerTicket = winAmountPerTicket;
        _winsReport = [];
    }

    internal void AddWinningTicket(Player player)
    {
        if (_winsReport.ContainsKey(player))
        {
            var existingReport = _winsReport[player];
            // I don't expect a lot of winning tickets per player, so I preffer immutability over small performance gain
            Win updatedReport = existingReport with { WinningTickets = existingReport.WinningTickets + 1 };
            _winsReport[player] = updatedReport;
        }
        else
        {
            var newReport = new Win(player, 1);
            _winsReport[player] = newReport;
        }
    }

    public bool IsValid(int totalTickets) => WinsReport.Sum(x => x.Value.WinningTickets) == Tier.GetWinnersCount(totalTickets);

    public override string ToString()
    {
        if (WinsReport.Count == 0)
            return $"* {Tier.Name}: No winners";

        string playerPostfix = WinsReport.Count == 1 ? string.Empty : "s";
        string winPostfix = WinsReport.Count == 1 ? "s" : string.Empty;
        
        return $"* {Tier.Name}: Player{playerPostfix} {string.Join(", ", WinsReport.Values)} win{winPostfix} {WinAmountPerTicket:C} per winning ticket!";
    }
}