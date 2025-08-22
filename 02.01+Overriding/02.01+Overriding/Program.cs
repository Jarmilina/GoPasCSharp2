// See https://aka.ms/new-console-template for more information
using _02._01_Overriding;

Console.WriteLine("Hello, World!");

Fish fish = new Fish();
Cat cat = new Cat();
PersianCat persianCat = new PersianCat();
Console.WriteLine();

Console.WriteLine(fish.MakeSound());
Console.WriteLine(cat.MakeSound());
Console.WriteLine(persianCat.MakeSound());


//ex 7
Employee e1 = new Employee("Joe", "Doe");
Console.WriteLine($"ToString: {e1.ToString()}");
Console.WriteLine();

//Ex 8
Employee e2 = e1;
Console.WriteLine($"ReferenceEquals: { object.ReferenceEquals(e1, e2)}");
Console.WriteLine($"== : {e1==e2}");
Console.WriteLine();

Employee e3 = new Employee("Joe", "Doe");
Console.WriteLine($"ReferenceEquals: { object.ReferenceEquals(e1, e3)}");
Console.WriteLine($"== : {e1 == e3}");
Console.WriteLine($"Equals: {e1.Equals(e3)}");

Console.WriteLine(e1.GetHashCode());
Console.WriteLine(e3.GetHashCode());