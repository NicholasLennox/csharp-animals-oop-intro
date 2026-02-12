using System;

namespace OOPAnimals.Animals.Mammals
{
    public class Dog : Mammal // Dog IS A mammal, which IS A animal -> create a CHAIN of inheritance.
    {
        // Extended state
        public string Breed { get; }

        public Dog(string name, string breed, bool hasFur) : base(name, hasFur)
        {
            Breed = breed;
        }

        // Extended behaviour
        public void Play()
        {
            Console.WriteLine($"{Name} plays with a ball!");
        }

        // Overrides and impl
        public override void Eat()
        {
            Console.WriteLine($"{Name} slobbers all over the food");
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} barks prefusely");
        }
    }
}
