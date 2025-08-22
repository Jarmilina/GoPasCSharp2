using Lab07_05_Closure;

class Program
{
    static void Main(string[] arg)
    {
        int i = 0;
        if (true)
        {
            //Console.WriteLine(i);
            Console.WriteLine("i = " + i);
            Console.WriteLine("j = " + j);
        }
        MyDelegate d1 = delegate ()
        {
            i++;
            j++;
        };

        d1();
        Console.WriteLine("i = " + i);
        Console.WriteLine("j = " + j);

        MyClass.DoIt(d1);
        Console.WriteLine("i = " + i);
        Console.WriteLine("j = " + j);

        MyDelegate p1 = makePerson("Joe", "Doe");
        MyDelegate p2 = makePerson("Joe", "Bow");
        p1();
        p2();
    }

    static int j = 0;

    static MyAnotherDelegate makePerson = delegate (string FirstName, string LastName)
    {
        return delegate ()
                {
                    Console.WriteLine("{0} {1}", FirstName, LastName);
                };
    };
}


delegate void MyDelegate();
delegate MyDelegate MyAnotherDelegate(string FirstName, string LastName);

