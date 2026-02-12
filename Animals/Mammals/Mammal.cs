using System;
using oopanimals.Animals;

namespace OOPAnimals.Animals;

/// <summary>
/// Base class for all mammals, extends animal
/// </summary>
public abstract class Mammal : Animal // Also change to abstract, since we wont make instances of mammals
{
    // Extended state
    public bool HasFur { get; }

    public Mammal(string name, bool hasFur) : base(name)
    {
        HasFur = hasFur;
    }


    // Extended behaviour
    public void NurseYoung()
    {
        Console.WriteLine($"{Name} is nursing their young");
    }


    // Overrides and impl
    public override void Eat()
    {
        Console.WriteLine($"{Name} is crunching away");
    }
}
