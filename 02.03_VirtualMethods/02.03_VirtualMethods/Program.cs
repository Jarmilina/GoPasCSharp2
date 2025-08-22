// See https://aka.ms/new-console-template for more information
using _02._03_VirtualMethods;

Console.WriteLine("Hello, World!");

Animal[] animals = { new Dog(), new Cat(), new Dog(), new Cat() };

//foreach (Animal item in animals)
foreach (VirtualAnimal item in animals)
{
    Console.WriteLine(item.Sound());
    //if (item is Cat)
    //{
    //    Console.WriteLine(((Cat)item).Sound());
    //}
    //else if (item is Dog)
    //{
    //    Console.WriteLine(((Dog)item).Sound());
    //}
}