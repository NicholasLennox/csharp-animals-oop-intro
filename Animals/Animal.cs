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
public abstract class Animal // Abstract classes cant be instantiated, and allows you to have abstract members.
{
    // State
    public string Name { get; } // Changed to read-only style since it should be set once.

    // Constructor
    public Animal(string name)
    {
        Name = name;
    }

    // Behaviour

    // We choose not to have a default implementation for this method, so we mark it abstract. 
    public abstract void MakeSound();

    // Virtual means a method can be overridden. This provides a default implementation they can choose to do differently when extending.
    public virtual void Eat()
    {
        Console.WriteLine($"{Name} is eating");
    }
}
