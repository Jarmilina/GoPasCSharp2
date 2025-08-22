using Lab07_03_Linq;
//using System;
//using System.Collections.Generic;
//using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        int id = 1;
        List<Training> trainings = new List<Training>()
        {
            new Training("Programming C#"),
            new Training("ASP.NET Security"),
            new Training("ASP.NET MVC"),
            new Training("Programming JavaScript"),
        };

        foreach (Training item in trainings)
        {
            Console.WriteLine(item.Name);
        }

        Console.WriteLine("...............");

        foreach (Training item in trainings.Where(t => t.Name.Contains("ASP")))
        {
            Console.WriteLine(item.Name);
        }

        Console.WriteLine("...............");

        foreach (Training item in trainings.Where(t => t.Name.Contains("ASP")).OrderBy(t => t.Name))
        {
            Console.WriteLine(item.Name);
        }

        Console.WriteLine("...............");

        foreach (Training item in trainings
            .Where(t => t.Name.Contains("ASP"))
            .OrderByDescending(t => t.Name))
        {
            Console.WriteLine(item.Name);
        }

        Console.WriteLine("...............");

        foreach (string item in trainings
            .Where(t => t.Name.Contains("ASP"))
            .OrderByDescending(t => t.Name)
            .Select(t => t.Name))
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("...............");

        foreach (var item in trainings
            .Where(t => t.Name.Contains("ASP"))
            .OrderByDescending(t => t.Name)
            .Select(t => t.Name))
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("...............");

        //var result = trainings
        //    .Where(t => t.Name.Contains("ASP"))
        //    .OrderByDescending(t => t.Name)
        //    .Select(t => t.Name);
        //foreach (var item in result)
        //{
        //    Console.WriteLine(item);
        //}

        //Console.WriteLine("...............");

        //var result = trainings
        //    .Where(t => t.Name.Contains("ASP"))
        //    .OrderByDescending(t => t.Name)
        //    .Select(t => new { id = id++, TrainingName = t.Name.ToUpper() });

        //foreach (var item in result)
        //{
        //    Console.WriteLine($"Id: {item.id}, Name: {item.TrainingName}");
        //}

        Console.WriteLine("...............");

        var result = from t in trainings
                     where t.Name.Contains("ASP")
                     orderby t.Name descending
                     select new { id = id++, TrainingName = t.Name.ToUpper() };

        foreach (var item in result)
        {
            Console.WriteLine($"Id: {item.id}, Name: {item.TrainingName}");
        }

        Console.WriteLine("...............");

        var resultList = result.ToList();
        Console.WriteLine($"Id: {resultList[0].TrainingName}");

        resultList.ForEach(t => Console.WriteLine($"Id: {t.id}, Name: {t.TrainingName}"));

        var items = new[] { 1M, 2M, 3M, 4M };

        Array.ForEach(items.Select(item => 10 * item).ToArray(), x => Console.WriteLine("Number: " + x));

        //var MyItems = items.Select(item => 10 * item).ToArray();
        var MyItems = (from item in items where item > 2 select 10 *item).ToArray();
        Array.ForEach(MyItems, number => Console.WriteLine("Number: " + number));
    }
}
