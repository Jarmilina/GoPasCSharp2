using System.Runtime.CompilerServices;

//string text = "ABCDEFGH";
//Console.WriteLine(text[0]);
////Console.WriteLine(text[text.Length - 1]);
////Console.WriteLine(text[- 1]);
//Console.WriteLine(text[^1]);

////Index index1 = new Index(0, false);
////Index index2 = new Index(1, false);
////Index index3 = new Index(2, false);
//Index index1 = new Index(0, true);
//Index index2 = new Index(1, true);
//Index index3 = new Index(2, true);
////int length = 8;
//int length = text.Length;

//Console.WriteLine(index1.GetOffset(length));
//Console.WriteLine(index2.GetOffset(length));
//Console.WriteLine(index3.GetOffset(length));
////Console.WriteLine((new Index(2, true)).GetOffset(length));
//Console.WriteLine(text[^2]);
//Console.WriteLine(text[index3.GetOffset(text.Length)]);

string text = "ABCDEFGH";
//int start = 1;
//int end = 5;
//char[] list = GetSubArray(text.ToCharArray(), start, end);


//foreach (char item in list)
//{
//    Console.WriteLine(item);
//}

Range range = new Range(1, 5);
Console.WriteLine($"Start: {range.Start}");
Console.WriteLine($"End: {range.End}");

Console.WriteLine($"Range: {range}");

//Console.WriteLine(RuntimeHelpers.GetSubArray<char>(text.ToCharArray(), range));
//Console.WriteLine(text[range]);
//Console.WriteLine(text[new Range(1, 5)]);
Console.WriteLine(text[1..]);
Console.WriteLine(text[0..^1]);
Console.WriteLine(text[^2..^0]);

static char[] GetSubArray(char[] text, int start, int end)
    {
    char[] newArray = new char[end - start];

    for (int i = 0; i < newArray.Length; i++)
    {
        newArray[i] = text[i + start];
    }

    return newArray;
    }