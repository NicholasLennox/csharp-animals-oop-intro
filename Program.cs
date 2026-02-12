using oopanimals.Animals;
using OOPAnimals.Animals;
using OOPAnimals.Animals.Birds;
using OOPAnimals.Animals.Mammals;

internal class Program
{
    private static void Main(string[] args)
    {
        Eagle eagly = new Eagle("Eagly", 100, true);
        Dog pluto = new Dog("Pluto", "Disney Special", true);

        // See how our functionality is split over multiple classes -> this is the issue with multiple levels of inheritance.
        eagly.MakeSound(); // From animal 
        eagly.MakeNest(); // From bird
        eagly.DiveBomb(); // From eagle

        pluto.MakeSound(); // From animal
        pluto.NurseYoung(); // From mammal
        pluto.Play(); // From dog

        // Introduction to polymorphic types
        List<Animal> animals = new List<Animal>();
        animals.Add(eagly); // An eagle IS A animal
        animals.Add(pluto); // A dog IS A animal

        foreach (Animal animal in animals)
        {
            // Inside this scope, the objects are treated as Animals
            // This means, only what is on Animal is accessible
            animal.MakeSound();
            animal.Eat();
            // animal.Play(); // -> Doesnt work, Play is a method on Dog, not Animal 
        }


    }
}