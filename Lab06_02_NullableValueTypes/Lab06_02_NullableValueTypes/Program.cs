//int i = null;
//System.Nullable<int> i = null;
using System.Text;

//int? i = null;

////i = i + 1; //null
//i = i.Value + 1;

//if (i.HasValue)
//{
//    i = i.Value + 1;
//}

//StringBuilder sb = MakeStringBuilder("abc");
//StringBuilder sb = MakeStringBuilder("");
//int length = sb.Length;
//int length;

//if (sb != null)
//{
//	length = sb.Length;
//}
//else
//{
//	length = 0;
//}

//int? length = sb?.Length;


//Console.WriteLine(length);
//Console.WriteLine(length ?? 0);

//i = i.GetValueOrDefault() + 1;
//i = i ?? (i.Value + 1);
//i = (i ?? 1) + 1;

//string[] list = { "abc" };
//string[] list = { null };
////Console.WriteLine(list[0].Length);
//Console.WriteLine(list?[0]?.Length ?? 0);

//static StringBuilder MakeStringBuilder(string s)
//{
//	if (!string.IsNullOrEmpty(s))
//	{
//		return new StringBuilder(s);
//	}
//	return null;
//}

//List<int> list = PrepareList(new List<int>());
List<int> list = PrepareList();

foreach (int item in list)
//foreach (int item in list ?? System.Linq.Enumerable.Empty<int>())
{
    Console.WriteLine(item);
}

static List<int> PrepareList (List<int> list = null)
{
    //if (list == null)
    //{
    //    list = new List<int>();
    //}
    list ??= new List<int>();

	//list.Add(10);
	//list.Add(20);
	//list.Add(30);
    list?.Add(10);
    list?.Add(20);
    list?.Add(30);
    return list;
}