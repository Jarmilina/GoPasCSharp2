//System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
//Console.WriteLine("Working...");
//sw.Start();

////int[] list = new int[1];
////System.Collections.ArrayList list = new System.Collections.ArrayList();
//System.Collections.Generic.List<int> list = new System.Collections.Generic.List<int>();

//for (int i = 0; i < 100000; i++)
//{

//    list.Add(0);
//}

//sw.Stop();
//Console.WriteLine("Done");
//Console.WriteLine(sw.ElapsedMilliseconds + "ms");

//Queue<string> queue = new Queue<string>();

//queue.Enqueue("A");
//queue.Enqueue("B");
//queue.Enqueue("C");
//queue.Enqueue("D");
//queue.Enqueue("E");

//Console.WriteLine(queue.Dequeue());
//Console.WriteLine(queue.Dequeue());

//Console.WriteLine(queue.Peek());

//foreach (string item in queue)
//{
//    Console.WriteLine(item);
//}

using Lab03_02_ArrayAndCollections;

Stack<string> stack = new Stack<string>();

stack.Push("A");
stack.Push("B");
stack.Push("C");
stack.Push("D");
stack.Push("E");

Console.WriteLine(stack.Pop());
Console.WriteLine(stack.Pop());

Console.WriteLine(stack.Peek());

foreach (string item in stack)
{
    Console.WriteLine(item);
}

Dictionary<TrainingID, string> list = new Dictionary<TrainingID, string>();

list.Add(new TrainingID("GOC", 2124), "C Language - Programming I");
list.Add(new TrainingID("GOC", 2125), "C Language - Programming II");
list.Add(new TrainingID("GOC", 311), "ADO.NET");

Console.WriteLine(list[new TrainingID("GOC", 2125)]);