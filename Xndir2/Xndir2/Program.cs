using System;

public class Animal
{
    public string Name { get; set; }
    public virtual void Speak()
    {
        Console.WriteLine("Animal sound");
    }
}

public class Dog : Animal
{
    public override void Speak()
    {
        Console.WriteLine("Woof!");
    }
}

public class Cat : Animal
{
    public override void Speak()
    {
        Console.WriteLine("Meow!");
    }
}

public class Cow : Animal
{
    public override void Speak()
    {
        Console.WriteLine("Moo!");
    }
}

class Program
{
    static void Main()
    {
        Animal[] value = {
            new Dog() { Name = "Sharik" },
            new Cat() { Name = "Kosha" },
            new Cow() { Name = "Caxik" }
        };

        foreach (var tar in value)
        {
            Console.WriteLine(tar.Name + ":");
            tar.Speak();
        }
    }
}
