using System;
using oopanimals.Animals;

namespace OOPAnimals.Animals;

/// <summary>
/// Extension of animal to model the mammal class 
/// </summary>
public class Mammal : Animal // We say: A mammal IS-A Animal (this is what is meant by inheritance)
{
    // Any extra state we want mammals to have
    public bool HasFur { get; }

    public Mammal(string name, bool hasFur) : base(name)
    {
        HasFur = hasFur;
    }

    // Any extra behaviour we want mammals to have
    public void NurseYoung()
    {
        Console.WriteLine($"{Name} is nursing their young");
    }

    // We can also override (change) methods from the parent class (Animal)
    public override void Eat()
    {
        Console.WriteLine($"{Name} is crunching away");
    }


    // We need to implement any abstract methods from the parent
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} is making a slapping noise with their lips");
    }
}
