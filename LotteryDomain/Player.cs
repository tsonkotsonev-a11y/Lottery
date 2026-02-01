namespace LotteryDomain;

public class Player(int id, string name, decimal initialBalance = 10m)
{
    public int Id { get; } = id;
    public string Name { get; } = name;
    public decimal Balance { get; set; } = initialBalance;
}