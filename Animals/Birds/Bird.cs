using System;
using oopanimals.Animals;

namespace OOPAnimals.Animals;

/// <summary>
/// Base class for all birds, extends animal
/// </summary>
public abstract class Bird : Animal // Becomes abstract, we dont want to create instances on birds anymore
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
