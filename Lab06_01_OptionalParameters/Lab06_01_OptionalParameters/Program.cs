static int Calculate(int a, int b, int c, int d)
//static int Calculate(int a, int b, int c, int d = 0)
//static int Calculate(int a, int b = 0, int c = 0, int d = 0)
//static int Calculate(int a = 0, int b = 0, int c = 0, int d = 0)
{
    return a + b - c - d;
}

static int Calculate(int a, int b, int c)
{
    return a + b - c;
}

//Console.WriteLine(Calculate(10, 20, 30, 40));
//Console.WriteLine(Calculate(a: 10, b: 20, c: 30, d: 40));
//Console.WriteLine(Calculate(d: 40, c: 30, a: 10, b: 20));
Console.WriteLine(Calculate(10, 20, 30));
Console.WriteLine(Calculate(10, 20, 30, 40));
//Console.WriteLine(Calculate(10, d: 30));
//Console.WriteLine(Calculate(d: 30, 10));