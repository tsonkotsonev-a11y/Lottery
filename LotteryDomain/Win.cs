namespace LotteryDomain;

public readonly record struct Win(Player Player, int WinningTickets)
{
    public override string ToString()
    {
        return $"{Player.Id}({WinningTickets})";
    }
}
