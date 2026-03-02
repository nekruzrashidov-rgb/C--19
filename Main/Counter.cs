namespace Main;

public class Counter
{
    public int Value { get; set; }
    public Counter(int value)
    {
        Value = value;
    }
    
    public void Decrement(int amount)
    {
        if(Value > 0)
        {
            System.Console.WriteLine(Value - amount);
        }
        else
        {
            System.Console.WriteLine(Value);    
        }
    }
    public void Reset()
    {
        Value = 0;
    } 
}
