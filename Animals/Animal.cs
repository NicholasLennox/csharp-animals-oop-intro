using System;

namespace oopanimals.Animals;

/*
    GOAL: Create an OOP model of animals.
*/

/// <summary>
/// Basic abstraction of an animal. 
/// 
/// Has a name, eats, and can make a sound.
/// </summary>
public class Animal
{
    // State
    public string Name { get; set; }

    // Constructor
    public Animal(string name)
    {
        Name = name;
    }

    // Behaviour
    public string MakeSound()
    {
        return $"{Name} makes a sound"; // Quite limited at this level of abstraction
    }

    public string Eat()
    {
        return $"{Name} is eating";
    }
}
