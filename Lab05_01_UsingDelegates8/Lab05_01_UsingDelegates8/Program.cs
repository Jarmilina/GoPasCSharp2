namespace UsingDelegates
{
    internal delegate int MyDelegate(int a, int b);
    internal delegate void MyAnotherDelegate();

    class Program
    {
        private static int Sum(int a, int b)
        {
            return a + b;
        }

        //private static short Max(short a, short b)
        private static int Max(int a, int b)
        {
            return (a > b) ? a : b;
        }

        private static void DoSomething()
        {
            Console.WriteLine("Doing something");
        }

        private static void DoSomethingElse()
        {
            Console.WriteLine("Doing something else");
        }

        static void Main(string[] args)
        {
            int sum = Sum(10, 20);
            Console.WriteLine($"Sum: {sum}");

            MyDelegate d;
            //d = new MyDelegate(Sum);
            d = Sum;
            sum = d(30, 40);
            Console.WriteLine($"Sum: {sum}");

            //d = new MyDelegate(Max);
            d = Max;
            Console.WriteLine(d(10, 20));

            MyAnotherDelegate d2 = new MyAnotherDelegate(DoSomething);
            d2();

            //d2 = (MyAnotherDelegate)MyAnotherDelegate.Combine(
            //    new MyAnotherDelegate(DoSomething), 
            //    new MyAnotherDelegate(DoSomethingElse));
            //d2();
            d2 = new MyAnotherDelegate(DoSomething);
            d2 += new MyAnotherDelegate(DoSomethingElse);
            d2();

            foreach (MyAnotherDelegate item in d2.GetInvocationList())
            {
                item();
            }
        }
    }
}



