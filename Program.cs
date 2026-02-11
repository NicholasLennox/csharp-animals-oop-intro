using oopanimals.Animals;
using OOPAnimals.Animals;

internal class Program
{
    private static void Main(string[] args)
    {
        // We have some more granularity modelled -> still limited (hint is in the names of the variables)
        Mammal dog = new("Goofy", true);
        Mammal shpinxCat = new("Cleo", false);

        Bird duck = new("Donald", 30);
        Bird eagle = new("Eagly", 80);

        // Mammals
        Console.WriteLine(dog.HasFur);
        dog.Eat();
        dog.MakeSound();
        shpinxCat.NurseYoung();

        // Birds
        Console.WriteLine(duck.WingSpanCm);
        duck.Eat();
        eagle.MakeSound();
        duck.MakeNest();
    }
}