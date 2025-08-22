using Lab_07_02_AnonymousMethods;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        //int[] list = { 10, 20, 30, 40 };
        //ListArray(list);
        //ListArrayDelegate d = new ListArrayDelegate(ListArray);
        //d(new int[] { 10, 20, 30, 40 });
        //ListArrayDelegate d;
        //d = delegate (int[] list)
        //{
        //    foreach (int item in list)
        //    {
        //        Console.WriteLine(item);
        //    }
        //};
        //d(new int[] { 10, 20, 30, 40 });
        Array.ForEach<int>(new int[] { 10, 20, 30, 40 }, delegate (int item) { Console.WriteLine(item); });
        //int[] list = Array.FindAll<int>(new int[] { 10, 20, 30}, delegate (int item) { return item > 20; });
        //int[] list = Array.FindAll<int>(new int[] { 10, 20, 30}, (int item) => { return item > 20; });
        //int[] list = Array.FindAll<int>(new int[] { 10, 20, 30}, (item) => ( item > 20));
        int[] list = Array.FindAll<int>(new int[] { 10, 20, 30}, item => item > 20);
        Array.ForEach<int>(list, delegate (int item) { Console.WriteLine(item); });
        ShowResult(10, 20, new IntDelegate(Sum));
        ShowResult(10, 20, new IntDelegate(Multiply));
        //ShowResult(10, 20, (a, b) => a + b);
        //ShowResult(10, 20, (a, b) => a - b);
        //ShowResult(10, 20, (a, b) => a * b);
        //ShowResult(10, 20, (a, b) => a / b);
        ShowResult("A", "B", (a, b) => a + b + ".");
        ShowResult("A", "B", (a, b) => a + b);
        ShowResult(DateTime.Now, 14, (a, b) => a.AddDays(b));

        Employee e = new Employee(1, "Paul");
        //e.ID = 2;

    }
    delegate void ListArrayDelegate(int[] list);
    delegate int IntDelegate(int a, int b);

    //static void ListArray(int[] list)
    //{
    //    foreach (int item in list)
    //    {
    //        Console.WriteLine(item);
    //    }
    //}

    static int Sum(int a, int b)
    {
        return a + b;
    }

    static int Multiply(int a, int b)
    {
        return a * b;
    }

    static void ShowResult(int a, int b, IntDelegate d)
    {
        Console.WriteLine(d(a,b));
    }

    static void ShowResult(int a, int b, Func<int, int, int> d)
    {
        Console.WriteLine(d(a, b));
    }

    static void ShowResult(string a, string b, Func<string, string, string> d)
    {
        Console.WriteLine(d(a, b));
    }

    static void ShowResult(DateTime a, int b, Func<DateTime, int, DateTime> d)
    {
        Console.WriteLine(d(a, b));
    }
}



