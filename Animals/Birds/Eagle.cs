using System;

namespace OOPAnimals.Animals.Birds
{
    public class Eagle : Bird
    {
        // Extended state
        public bool IsBald { get; }

        public Eagle(string name, int wingspan, bool isBald) : base(name, wingspan)
        {
            IsBald = isBald;
        }

        // Extended behaviour
        public void DiveBomb()
        {
            Console.WriteLine($"{Name} swoops up and dives the life out of something");
        }

        // Overrides and impl
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} makes a sound unlike what you've heard in the movies because thats a redtail hawk");
        }

        public override void Eat()
        {
            base.Eat();
            Console.WriteLine($"{Name} then promptly throws up");
        }
    }
}
