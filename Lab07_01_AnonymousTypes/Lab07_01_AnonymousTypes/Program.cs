
using System.Formats.Tar;

class Program
{
    //var emloyee3 = new { Firstname = "Karel", LastName = "Novak" };

    static void Main(string[] args)
    {
        var employee1 = new { Firstname = "Karel", LastName = "Novak" };

        //Console.WriteLine("{0} {1}", employee1.Firstname, employee1.LastName);

        ////employee1.Firstname = "Evam";

        //var employee2 = new { Firstname = "Karel", LastName = "Novak" };
        //Console.WriteLine(employee1.Equals(employee2));
        //Console.WriteLine(employee1.GetHashCode());

        //Console.WriteLine(employee1.GetType().ToString());
        //Console.WriteLine(employee2.GetType().ToString());

        //ShowEmployeeUsingReflection(employee1);
        ShowEmployeeUsingDynamicType(employee1);
        ShowEmployeeUsingGenerics(employee1);

        ShowEmployeeUsingReferenceTuple(new Tuple<string, string>(employee1.Firstname, employee1.LastName));
        ShowEmployeeUsingReferenceTuple(Tuple.Create(employee1.Firstname, employee1.LastName));

        //(string FirstName, string LastName) temp = (employee1.Firstname, employee1.LastName)
        //ShowEmployeeUsingValueTuple(temp);
        ShowEmployeeUsingValueTuple((employee1.Firstname, employee1.LastName));

        //List list = new System.Collections.Generic.List() { new { FirstName = "", LastName = "" } };
        //var list = new[] { 10, 20, 30 };
        //var list = new[] { "A", "B", "C" };
        //var list = new[] { new { FirstName = "", LastName = "" } };
        var list = new[] { new { FirstName = "", LastName = "" } }.ToList();

        list.Clear();

        list.Add(new { FirstName = "Karel", LastName = "Novak" });
        list.Add(new { FirstName = "Karel", LastName = "Novak" });

        foreach (var item in list)
        {
            Console.WriteLine("{0} {1}", item.FirstName, item.LastName);
        }


    }

    static void ShowEmployeeUsingReflection(object o)
    {
        //Console.WriteLine(o.FirstName);
        Console.WriteLine(o.GetType().GetProperty("FirstName").GetValue(o, null));
    }

    static void ShowEmployeeUsingDynamicType(dynamic employee)
    { 
        Console.WriteLine("{0} {1}", employee.Firstname, employee.LastName);
    }

    static void ShowEmployeeUsingGenerics(object o)
    {
        var employee1 = new { Firstname = "Karel", LastName = "Novak" };
        var e = Cast(employee1, o);
        Console.WriteLine("{0} {1}", e.Firstname, e.LastName);
    }

    static T Cast<T>(T Type, object o )
    {
        return (T)o;
    }

    static void ShowEmployeeUsingReferenceTuple(Tuple<string, string> e)
    {;
        Console.WriteLine("{0} {1}", e.Item1, e.Item2);
    }

    static void ShowEmployeeUsingValueTuple((string FName, string LName) e)
    {
        ;
        Console.WriteLine("{0} {1}", e.FName, e.LName);
    }
}

