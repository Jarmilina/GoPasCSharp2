#nullable enable

//List<string> list = new List<string>();
List<string?> list = new List<string?>();

AddItem(list, "A");
AddItem(list, "B");
AddItem(list, "C");
//AddItem(list, null);

foreach (string? item in list)
{
    //Console.WriteLine(item.ToLower());
    Console.WriteLine(item?.ToLower());
    //#nullable disable
    //    string s = item;
    //#nullable enable
    string s = item!;
    Console.WriteLine(s.ToLower());
}

static void AddItem(List<string> list, string newValue)
{
    list.Add(newValue);
}