namespace Main;

public class Account
{
    public double Balance { get; set; }
    public Account(double balance)
    {
        Balance = balance;
    }
    public void Depossit(double amount)
    {
        Balance += amount;
    }
    public double GetBalance()
    {
        return Balance;
    }
}
