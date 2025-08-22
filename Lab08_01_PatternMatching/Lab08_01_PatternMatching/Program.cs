using Lab08_01_PatternMatching;
using System.Diagnostics.CodeAnalysis;
using System.Security.AccessControl;

class Program
{
    static void Main(string[] arg)
    {
        MakeAnimalSound(new Dog());
        MakeAnimalSound(new Cat());
        MakeAnimalSound(new Cat() { Color = "White"});
        MakeAnimalSound(null);
    }
    static void MakeAnimalSound(Animal animal)
    {
        ////if (animal is Dog)
        ////{
        ////    Dog dog = (Dog)animal;
        ////    dog.Woof();
        ////}
        ////else if (animal is Cat)
        ////{
        ////    Cat cat = (Cat)animal;
        ////    cat.Meow();
        ////}
        //if (animal is Dog dog)
        //{
        //    dog.Woof();
        //}
        //else if (animal is Cat cat)
        //{
        //    cat.Meow();
        //}
        //else
        //{
        //    //cat.Meow();
        //    //dog.Woof();
        //    //cat = new Cat();
        //    //dog = new Dog();
        //    Console.WriteLine("Unknown animal");
        //}
        //switch (animal.GetType().Name)
        //{
        //    case "Dog":
        //        Dog dog = (Dog)animal;
        //        dog.Woof();
        //        break;
        //    case "Cat":
        //        Cat cat = (Cat)animal;
        //        cat.Meow();
        //        break;
        //}

        //switch (animal.GetType().Name)
        //{
        //    case nameof(Dog):
        //        Dog dog = (Dog)animal;
        //        dog.Woof();
        //        break;
        //    case nameof(Cat):
        //        Cat cat = (Cat)animal;
        //        cat.Meow();
        //        break;

        switch (animal)
        {
            case Dog dog:
                dog.Woof();
                break;
            case Cat cat when (cat.Color == "White"):
                Console.WriteLine("I am white as snow.");
                cat.Meow();
                break;
            case Cat cat:
                cat.Meow();
                break;
            default:
                Console.WriteLine("Unknown animal");
                break;
            case null:
                Console.WriteLine("Animal is missing");
                break;
        }
    }
}