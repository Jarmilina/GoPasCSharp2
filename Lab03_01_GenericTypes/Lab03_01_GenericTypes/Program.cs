using Lab03_01_GenericTypes;
using GT = Lab03_01_GenericTypes;

//GT.Stack stack = new GT.Stack();
GT.Stack<int> stackOfIntegers = new GT.Stack<int>();
GT.Stack<string> stackOfStrings = new GT.Stack<string>();

//stack.Push(1);
//stack.Push(2);
//stack.Push(3);
//stack.Push((object)1);
//stack.Push((object)2);
//stack.Push((object)3);
stackOfIntegers.Push(1);
stackOfIntegers.Push(2);
stackOfIntegers.Push(3);

stackOfStrings.Push("A");
stackOfStrings.Push("B");
stackOfStrings.Push("C");

//Console.WriteLine(stack.Pop());
//Console.WriteLine(stack.Pop());
//Console.WriteLine(stack.Pop());
//Console.WriteLine((int)stack.Pop());
//Console.WriteLine((int)stack.Pop());
//Console.WriteLine((int)stack.Pop());
Console.WriteLine(stackOfIntegers.Pop());
Console.WriteLine(stackOfIntegers.Pop());
Console.WriteLine(stackOfIntegers.Pop());

Console.WriteLine(stackOfStrings.Pop());
Console.WriteLine(stackOfStrings.Pop());
Console.WriteLine(stackOfStrings.Pop());

//stack.Push(1);
//stack.Push("2");
//stack.Push(new int[] { 1, 2, 3 });
//stackOfIntegers.Push(1);
//stackOfIntegers.Push("2");
//stackOfIntegers.Push(new int[] { 1, 2, 3 });
//stackOfStrings.Push(1);
//stackOfStrings.Push("2");
//stackOfStrings.Push(new int[] { 1, 2, 3 });

MyClass<int> mc = new MyClass<int>();
Console.WriteLine(mc.GetValue());


MyClass<string> mcs = new MyClass<string>();
Console.WriteLine(mcs.GetValue());

MyClass<int> mci = new MyClass<int>();
Console.WriteLine(mci.GetValue());