using oopanimals.Animals;

internal class Program
{
    private static void Main(string[] args)
    {
        // Cant really differentiate between types of animals well
        Animal duck = new Animal("Donald");
        Animal dog = new Animal("Goofy");

        // All kinds of animals behave the same
        Console.WriteLine(duck.Name);
        Console.WriteLine(duck.Eat());
        Console.WriteLine(duck.MakeSound());

        Console.WriteLine(dog.Name);
        Console.WriteLine(dog.Eat());
        Console.WriteLine(dog.MakeSound());

        /*
            We need a better model. Lets look to break up our animal types a bit more. 
            We can go as deep as we wish, but lets start at a single level.

                 Animal
                /      \
             Mammal   Bird

            This lets us create some variation in our different animals.
            We share members (properties, fields, methods) through a concept called INHERITANCE
        */
    }
}