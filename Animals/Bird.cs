using System;
using oopanimals.Animals;

namespace OOPAnimals.Animals;

public class Bird : Animal
{
    // Extended state
    public int WingSpanCm { get; }

    public Bird(string name, int wingspan) : base(name)
    {
        WingSpanCm = wingspan;
    }

    // Extended behaviour
    public void MakeNest()
    {
        Console.WriteLine($"{Name} is making a cozy nest");
    }

    // Overrides and implementations
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} squawks loudly");
    }
}
