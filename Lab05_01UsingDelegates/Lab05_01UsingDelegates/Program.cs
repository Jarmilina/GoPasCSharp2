
MyDelegate a;
d = new MyDelegate(Sum);
Sum = d(30, 40)

int sum = Sum(10, 20);
Console.WriteLine($"Sum: {sum}");

internal delegate int MyDelegate(int a, int b);


static int Sum(int a, int b)
{
    return a + b;
}