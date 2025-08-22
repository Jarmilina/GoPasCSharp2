using System.Threading.Channels;

class Program
{
    static void Main(string[] arg)
    {
        List<string> list = new List<string>() { "Joe", "John", "Paul", "Joe", "John", "Paul" };
        //Console.WriteLine(CategorizeTemperature(29));
        //int temp = 36;
        //Console.WriteLine($"Temperature {temp} is {CategorizeTemperature(temp)}");
        //GetDistinctValues(list);
        foreach (var item in GetDistinctValues(list))
        {
            Console.WriteLine($"{item.Value}: {item.Count}");
        }
    }

    //static void GetDistinctValues(List<string> list)
    static List<Name> GetDistinctValues(List<string> list)
    {
        //var names = list.GroupBy(s => s)
        //    .Select(g => new
        //    {
        //        Value = g.Key,
        //        Count = g.Count()
        //    }).ToList();
        var names = list.GroupBy(s => s)
            .Select(g => new Name (
                g.Key,
                g.Count()
            )).ToList();


        //foreach (var item in names)
        //{
        //    Console.WriteLine($"{item.Value}: {item.Count}");
        //}
        return names;
    }


    //Ex Switch Expression Body
    static string CategorizeTemperature(int temp)
    {
        return temp switch
        {
            < 0 => "Freezing",
            <= 15 => "Cold",
            <= 25 => "Mild",
            <= 35 => "Warm",
            _ => "Hot"
        };
    }

    static string CategorizeTemperature1(int temp)
    {
        return temp switch
        {
            < 0 => "Freezing",
            <= 15 => "Cold",
            <= 25 => "Mild",
            <= 35 => "Warm",
            _ => "Hot"
        };
    }

    static string CategorizeTemperature2(int temp) => temp switch
    {
        < 0 => "Freezing",
        <= 15 => "Cold",
        <= 25 => "Mild",
        <= 35 => "Warm",
        _ => "Hot"
    };
}

record Name(string Value, int Count);