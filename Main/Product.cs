namespace Main;

public class Product
{
    public string Name { get; set; } = string.Empty;
    public double Price { get; set; }
    public int Quantity { get; set; }
    public Product(string name, double price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }
    public string PrintProduct()
    {
        return $"Nomi mahsulot :   {Name}\nNarxash :         {Price}\nMiqdor :          {Quantity}pcs";
    }
}
