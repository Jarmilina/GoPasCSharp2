
//object[] result = (object[])GetData();
//Tuple<int, string, bool> result = (object[])GetData();
//Tuple<int, string, bool> result = GetData();
Tuple<int, string, bool> result = (Tuple<int, string, bool>)GetData();
//Console.WriteLine((int)result[0]);
//Console.WriteLine((string)result[1]);
//Console.WriteLine((bool)result[2]);
Console.WriteLine(result.Item1);
Console.WriteLine(result.Item2);
Console.WriteLine(result.Item3);

//ValueTuple<int, string, bool> result2 = GetOtherData();
//(int, string, bool) result2 = GetOtherData();
var result2 = GetOtherData();
//Console.WriteLine(result2.Item1);
//Console.WriteLine(result2.Item2);
//Console.WriteLine(result2.Item3);
Console.WriteLine(result2.Id);
Console.WriteLine(result2.Name);
Console.WriteLine(result2.IsMember);


static object GetData()
//static Tuple<int, string, bool> GetData()
{
    int id = 10;
    string name = "Joe";
    bool isMemmber = true;

    //return new object[] { id, name, isMemmber };
    return new Tuple<int, string, bool>(id, name, isMemmber);
}

//static ValueTuple<int, string, bool> GetOtherData()
//static (int, string, bool) GetOtherData()
static (int Id, string Name, bool IsMember) GetOtherData()
{
    return (10, "Hello", true);
}
