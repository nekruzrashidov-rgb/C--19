namespace Main;

public class Accaunt2
{
    public string Name { get; set; } = string.Empty;
    public double Balance { get; set; }
    public Accaunt2(string name, double balance)
    {
        Name = name;
        Balance = balance;
    }

    public void Deposit(double amount)
    {
        Balance += amount;
    }

    public void WhithDraw(double amount)
    {
        if(amount > 0 && amount <= Balance)
        {
            Balance -= amount;
        }
    }

    public override string ToString()
    {
        return $"{Name}   : balance = {Balance}";
    }
}
