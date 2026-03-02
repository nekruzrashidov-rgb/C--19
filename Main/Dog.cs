namespace Main;

public class Dog
{
    public string Name { get; set; } = string.Empty;
    public string Breed { get; set; } = string.Empty;
    public int Age { get; set; }
    public Dog(string name, string breed, int age)
    {
        Name = name;
        Breed = breed;
        Age = age;
    }
    public string GetInfo()
    {
        return $"Nom :        {Name}\nPoroda :     {Breed}\nSinu sol :   {Age}";
    }
}
